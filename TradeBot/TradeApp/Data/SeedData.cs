using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot.Types;
using TradeApp.Models;
namespace TradeApp.Data
{
    public class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, string testUserPw)
        {
            using (var context = new ApplicationDbContext(serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                var isRoleSeeded = await SeedRoles(serviceProvider);
                if (!isRoleSeeded)
                {
                    Console.WriteLine("Failed to seed roles, seeding users skipped.");
                    return;
                }
                var supperaAminID = await EnsureUser(serviceProvider, testUserPw, "admin@gmail.com");
                await EnsureRole(serviceProvider, supperaAminID, "SupperAdmin");// add supper admin role to admin user

            }

        }
        private static async Task<bool> SeedRoles(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetService<RoleManager<IdentityRole>>();

            if (roleManager == null)
            {
                throw new Exception("roleManager null");
            }

            if (roleManager.Roles.Any())
            {
                Console.WriteLine("Roles already exist, skipping seeding.");
                return true;// DB has been seeded
            }
            var roles = new List<IdentityRole>()
            {
                new IdentityRole{Name="SupperAdmin"},
                new IdentityRole{Name="Admin"},
                new IdentityRole{Name="User"},

            };
            foreach (var role in roles)
            {
                await roleManager.CreateAsync(role);
            }
            Console.WriteLine("Roles seeded successfully.");
            return true;
        }
        private static async Task<string> EnsureUser(IServiceProvider serviceProvider,
                                                string testUserPw, string UserName)
        {
            var userManager = serviceProvider.GetService<UserManager<IdentityUser>>();
            if (userManager == null)
            {
                throw new Exception ("userManager is null");
            }
            var user = await userManager.FindByNameAsync(UserName);
            if (user == null)
            {
                user = new IdentityUser
                {
                    UserName = UserName,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user, testUserPw);
            }

            if (user == null)
            {
                throw new Exception("The password is probably not strong enough!");
            }

            return user.Id;
        }
        private static async Task<IdentityResult> EnsureRole(IServiceProvider serviceProvider,
                                                                  string uid, string role)
        {
            var roleManager = serviceProvider.GetService<RoleManager<IdentityRole>>();

            if (roleManager == null)
            {
                throw new Exception("roleManager null");
            }

            IdentityResult IR;
            if (!await roleManager.RoleExistsAsync(role))
            {
                IR = await roleManager.CreateAsync(new IdentityRole(role));
            }

            var userManager = serviceProvider.GetService<UserManager<IdentityUser>>();

            if (userManager == null)
            {
               throw new Exception("userManager is null");
            }

            var user = await userManager.FindByIdAsync(uid);

            if (user == null)
            {
                throw new Exception("The testUserPw password was probably not strong enough!");
            }

            IR = await userManager.AddToRoleAsync(user, role);

            return IR;

        }
        
    }
}