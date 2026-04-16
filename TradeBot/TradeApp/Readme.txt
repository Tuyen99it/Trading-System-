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
2. Create CRUD blazor pages
5. Telegram bot.
5.1 Telegram webhook
- Telegram webhook can not send directly message to local network → request a ngrok opens a temporary public door for your house. (Accepts incoming POSTs from subnets 149.154.160.0/20 and 91.108.4.0/22 on port 443, 80, 88, or 8443. is real - internet ip)

5.2 Telegram functions:
+ Telegram bot
. Navigate to Trading Channel
. Give Permission when someone want to use chatbot
. Remove member in the trading channel
+ Trading Channel
. Navigation to other channels
. Send trade command
. Receive trade result
5.3 setup Telegram bot
- Important knowledge:
. Marvin's Marvellous Guide to All Things Webhook: https://core.telegram.org/bots/webhooks
. Getting updates: https://core.telegram.org/bots/api#getting-updates
. setWebhook: https://core.telegram.org/bots/api#setwebhook
. getWebhookInfo: https://core.telegram.org/bots/api#getwebhookinfo
-   Setup infrastruture
. Install TelegramBot package: dotnet add package Telegram.Bot --version 22.8.1
. Config TelegramBot: appsettings.jsong
"BotConfiguration": {
    "BotToken": "{BotToken}",
    "HostAddress": "https://mydomain.com"
}
- Install Ngrok:
Ngrok gives you the opportunity to access your local machine from a temporary subdomain provided by ngrok. 
This domain can later send to the telegram API as URL for the webhook. 
Install ngrok from this page: https://ngrok.com/download/windows 
Add your authtoken: ngrok config add-authtoken <token>
Get Authtoken at: https://dashboard.ngrok.com/
Start run ngrok: ngrok http 5095
Get ngrok url:  https://7218b74264e6.ngrok-free.app/Home
5.4 Build Telegram Controller
- Create config data:
 "BotConfiguration": {
    "BotToken": "YOUR_BOT_TOKEN",
    "BotWebhookUrl": "https://your.public.host/bot",
    "SecretToken": "SOME-SECRET-STRING"
  }
- Create BotConfiguration Model.
public class BotConfiguration
{
    public string BotToken { get; init; } = default!;
    public Uri BotWebhookUrl { get; init; } = default!;
    public string SecretToken { get; init; } = default!;
}
- Register BotService in DI
// Setup bot configuration
var botConfigSection = builder.Configuration.GetSection("BotConfiguration");
builder.Services.Configure<BotConfiguration>(botConfigSection);
builder.Services.AddHttpClient("tgwebhook").RemoveAllLoggers().AddTypedClient<ITelegramBotClient>(
    httpClient => new TelegramBotClient(botConfigSection.Get<BotConfiguration>()!.BotToken, httpClient));
- Config API Controller
+ Register controllers: builder.Services.AddControllers();
+ Map controllers: app.MapControllers();
5.5 Create TelegramController
when invite a new Chat and in private chatroon::
{
  "update_id": 123456789,
  "message": {
    "message_id": 1,
    "from": {
      "id": 987654321,
      "is_bot": false,
      "first_name": "Tuyen",
      "username": "tuyennguyen",
      "language_code": "en"
    },
    "chat": {
      "id": 987654321,
      "first_name": "Tuyen",
      "username": "tuyennguyen",
      "type": "private"
    },
    "date": 1700000000,
    "text": "/start"
  }
}
- Normal chat::
{
  "update_id": 123456800,
  "message": {
    "message_id": 15,
    "from": {
      "id": 987654321,
      "is_bot": false,
      "first_name": "Tuyen",
      "username": "tuyennguyen",
      "language_code": "en"
    },
    "chat": {
      "id": 987654321,
      "first_name": "Tuyen",
      "username": "tuyennguyen",
      "type": "private"
    },
    "date": 1700000100,
    "text": "hello bot"
  }
}
- when Chatbot is invited to Channel
{
  "update_id": 987654321,
  "my_chat_member": {
    "chat": {
      "id": -1005566778899,
      "title": "Trading Signals Channel",
      "type": "channel"
    },
    "from": {
      "id": 123456789,
      "is_bot": false,
      "first_name": "Admin",
      "username": "channeladmin"
    },
    "date": 1700001000,
    "old_chat_member": {
      "user": {
        "id": 999888777,
        "is_bot": true,
        "first_name": "MyTradeBot",
        "username": "my_trade_bot"
      },
      "status": "left"
    },
    "new_chat_member": {
      "user": {
        "id": 999888777,
        "is_bot": true,
        "first_name": "MyTradeBot",
        "username": "my_trade_bot"
      },
      "status": "administrator"
    }
  }
}
- To remove user in channel, chat have to have administrator auth
- Chat can not remove user that added previous
- One critical setting (don’t miss this)
. Your bot must enable this in BotFather:/setprivacy → Disable
. And your webhook must allow:allowed_updates = ["message", "my_chat_member"]
- Channel content:
{
  "update_id": 1122334455,
  "channel_post": {
    "message_id": 120,
    "chat": {
      "id": -1007788990011,
      "title": "Trading Signals Channel",
      "type": "channel"
    },
    "date": 1700002000,
    "text": "🚀 New EURUSD signal\nBuy @ 1.0840\nSL 1.0810\nTP 1.0900"
  }
}	
- Create a inlineKeyboardButton
{
  "chat_id": 123456789,
  "text": "@username requested to use bot",
  "reply_markup": {
    "inline_keyboard": [
      [
        {
          "text": "✅ Approve",
          "callback_data": "approve:987654321"
        },
        {
          "text": "❌ Reject",
          "callback_data": "reject:987654321"
        }
      ]
    ]
  }
}
- Data after click inlineKeyboardButton
{
  "update_id": 123456790,
  "callback_query": {
    "id": "4382bfdwdsb323b2",
    "from": {
      "id": 11111111,
      "is_bot": false,
      "first_name": "Admin",
      "username": "admin_user"
    },
    "message": {
      "message_id": 45,
      "chat": {
        "id": -100987654321,
        "type": "channel"
      },
      "text": "@username requested to use bot"
    },
    "data": "approve:987654321"
  }
}
-
- Authorization
The sample contains the following authorization handlers:

ContactIsOwnerAuthorizationHandler: Ensures that a user can only edit their data.
ContactManagerAuthorizationHandler: Allows managers to approve or reject contacts.
ContactAdministratorsAuthorizationHandler: Allows administrators to approve or reject contacts and to edit/delete contacts.
* fix telegram webhook issue:
{"url":"https://41a2-113-189-185-78.ngrok-free.app/api/update","has_custom_certificate":false,"pending_update_count":6,"ip_address":"3.125.209.94","last_error_date":1773847771,"last_error_message":"Wrong response from the webhook: 502 Bad Gateway","last_synchronization_error_date":1773807561,"max_connections":40,"allowed_updates":null}

6. Authentication
- Blaser and API server can not auhtomatically forward cookie/JWT token between, so Blaser can not access to api when use "Authorine"
- To access api data, have to config auto forward cookie/JWT token at server
Solution: Enable cookie forwarding
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri("https://localhost:5095/");
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    return new HttpClientHandler
    {
        UseCookies = true,
        CookieContainer = new CookieContainer()
    };
});
at blaser side:
@inject IHttpClientFactory Factory
var http = Factory.CreateClient("Api");
await http.GetAsync("api/telegram/get-webhook-info");
7. Get Symbol from MT5 
1. Fetch ALL symbols from MT5 (Best free method)

You need to use the MetaTrader5 Manager/Terminal API (via DLL or bridge).

🔹 Option A: Using MetaTrader5 .NET wrapper (popular approach)
Install package
dotnet add package MetaTrader5
C# Code: Get all symbols