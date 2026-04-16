using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using TradeApp.Components;
using TradeApp.Components.Account;
using TradeApp.Data;
using TradeApp.Models;
using TradeApp.Configuration;
using TradeApp.Services;
using Telegram.Bot;
using Microsoft.AspNetCore.Authorization;
using TradeApp.Routers;
using TradeApp.Interface;
using System.Net;
using Microsoft.AspNetCore.Components;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
// inject router
builder.Services.AddScoped<TelegramChatTypeRouter>();
builder.Services.AddScoped<ITelegramChatTypesHandler, PrivateChatHandler>();
builder.Services.AddScoped<ITelegramChatTypesHandler, ChannelHandler>();
// inject telegram services
builder.Services.AddScoped<ITelegramUser, TelegramUserService>();
builder.Services.AddScoped<ITelegramChannel, TelegramChannelService>();

builder.Services.AddScoped<ITradeCommand, TradeCommandService>();

// register Dipendency Injections to Projects
builder.Services.AddScoped<TradeAccountService>();

// Inject IHttpContextAccessor → to get root url
builder.Services.AddHttpContextAccessor();
// Setup bot configuration
var botConfigSection = builder.Configuration.GetSection("BotConfiguration");
builder.Services.Configure<BotConfiguration>(botConfigSection);
builder.Services.AddHttpClient("tgwebhook").RemoveAllLoggers().AddTypedClient<ITelegramBotClient>(
    httpClient => new TelegramBotClient(botConfigSection.Get<BotConfiguration>()!.BotToken, httpClient));

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();
// add TradeAccountConfig
builder.Services.Configure<TradeAccountConfig>(builder.Configuration.GetSection("TradeAccountConfig"));
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)
    // options.UseInMemoryDatabase("TradeAppDB") // use InMemory for simplicity
    //                                           // options.UseSqlite(connectionString)
    );
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddRoles<IdentityRole>() //Add Role services to Identity
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
//Solution: Enable cookie forwarding
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri("http://localhost:5095/");
});
builder.Services.AddScoped(sp =>
{
    var nav = sp.GetRequiredService<NavigationManager>();
    return new HttpClient
    {
        BaseAddress = new Uri(nav.BaseUri)
    };
});

var app = builder.Build();
//Create test account
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();



    var testUserPw = builder.Configuration.GetValue<string>("SeedUserPW") ?? "Test@1234";
    await SeedData.Initialize(services, testUserPw);
    var result = await SeedData.SeedSymbolsData(services);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStaticFiles();   // VERY IMPORTANT
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // MISSING
app.UseAuthorization();  // MISSING
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();
app.MapControllers(); // API Controllers
app.Run();
