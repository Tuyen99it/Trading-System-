1. Create Blazor app with Authentication/Authorization
- dotnet new blazor -n TradeApp --auth Individual
2. Use In-Memory Database
- Install neccesary pakage:
dotnet add package Microsoft.EntityFrameworkCore.InMemory
- Change DBcontext to In-Memory DB
Program.cs
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("TradeAppDB") // use InMemory for simplicity
   // options.UseSqlite(connectionString)
    );
Data/ApplicationDbContext.cs
add:
 protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase("TradeAppDB");
    }
- Command to work with EntityFrameworkCore
+ Install EF cli tool: dotnet tool install --global dotnet-ef
+ update EF cli tool: dotnet tool update --global dotnet-ef
+ verity : dotnet ef --version
+ add migration: dotnet ef migrations add InitialCreate
+ Remove last migration (not applied): dotnet ef migrations remove
+ Update database: dotnet ef database update
+ Update to specific migration: dotnet ef database update InitialCreate
+ Drop database: dotnet ef database drop
+ Drop database With force: dotnet ef database drop --force
+ Working with multiple projects: 
. Specify startup project:
dotnet ef migrations add Init \
  --project DataProject \
  --startup-project ApiProject
. Specify DbContext:
dotnet ef migrations add Init --context AppDbContext
+ Reverse Engineering (Database → Code):
. Scaffold DbContext & Models:
dotnet ef dbcontext scaffold \
  "Server=.;Database=MyDb;Trusted_Connection=True" \
  Microsoft.EntityFrameworkCore.SqlServer \
  -o Models
. With options:
--schema dbo
--table Products
--data-annotations
--force
--no-pluralize
- EF Core runtime commands (IN CODE)
+ Create:
_db.Products.Add(product);
await _db.SaveChangesAsync();
+ Read:
var list = await _db.Products.ToListAsync();
var one = await _db.Products.FindAsync(id);
+ Update:
_db.Products.Update(product);
await _db.SaveChangesAsync();
+ Delete:
_db.Products.Remove(product);
await _db.SaveChangesAsync();
- Querying (LINQ):
+ Filter: _db.Products.Where(x => x.Price > 100)
+ Projection: _db.Products.Select(x => new { x.Name, x.Price })
+ Order / Paging: _db.Products.OrderBy(x => x.Name).Skip(10).Take(10)
- Performance APIs: No tracking (READ ONLY): _db.Products.AsNoTracking()
- Include (Eager loading): _db.Orders.Include(o => o.Items)
- Model configuration (Fluent API): 
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Product>(e =>
    {
        e.HasKey(x => x.Id);
        e.Property(x => x.Name).HasMaxLength(200);
        e.HasIndex(x => x.Name).IsUnique();
    });
}
-  Seeding data: 
modelBuilder.Entity<Product>().HasData(
    new Product { Id = 1, Name = "Book", Price = 10 }
);
- Apply:
dotnet ef migrations add SeedData
dotnet ef database update
- Logging & Debugging: 
options
    .EnableSensitiveDataLogging()
    .LogTo(Console.WriteLine);
3 Create UserManagement 
- Create ApplicationUserModel
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
}
- Add to DbContext: // no need because we use directly
- Run migrations:
dotnet ef migrations add AddApplicationUser
dotnet ef database update
- Create CRUD pages
Components/UserManagement
+ Create
+ Read
+ Update
+ Delete
4. Create TradeAccountManagement
- Create TradeAccountModel
+ Id (key Guid)
+ UserId ( many-1)
+ AccountName 
+ TelegramChannelId
+ WebhookUrlConnection
+ MT5UrlConnection
+ IsActive
+ CreateAt
+ UpdateAt
+ IsTelegramConnected { get; set; }
+ bool IsMT5Connected { get; set; }
+ LastWebhookReceivedAt 
+ LastMT5PingAt 
- TradeAccount with User is many-one relationship
1. Create TradeAccountModel
Models/TradeAccountModel
- Create relationship with ApplicationUser
ApplicationUser:
public class ApplicationUser : IdentityUser
{
     // One user → many trade accounts
    public ICollection<TradeAccount> TradeAccounts { get; set; }
        = new List<TradeAccount>();
}
- Config relationship
