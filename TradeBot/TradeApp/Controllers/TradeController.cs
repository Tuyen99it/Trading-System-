using Microsoft.AspNetCore.Mvc;
using Telegram.Bot;
using Telegram.Bot.Types;
using Microsoft.Extensions.Options;
using TradeApp.Configuration;
using TradeApp.Services;
using TradeApp.Models;
using TradeApp.Dtos;
using Microsoft.EntityFrameworkCore.Design;
using System.Text.Json.Nodes;
using System.Text.Json;
namespace TradeApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TradeController : ControllerBase
    {
        private readonly ITelegramBotClient _botClient;
        private readonly BotConfiguration _botConfig;
        private readonly TelegramHandleService _tHandleService;
        private readonly TradingViewHandleService _tradingViewHandleService;
        private readonly TradeAccountService _tradeAccountService;
        private readonly TradeCommandService _tradeCommandService;
        public TradeController(ITelegramBotClient botClient,
                                IOptions<BotConfiguration> botConfig,
                                TelegramHandleService tHandleService,
                                TradingViewHandleService tradingViewHandleService,
                                TradeAccountService tradeAccountService,
                                TradeCommandService tradeCommandService)
        {
            _botClient = botClient;
            _botConfig = botConfig.Value;
            _tHandleService = tHandleService;
            _tradingViewHandleService = tradingViewHandleService;
            _tradeAccountService = tradeAccountService;
            _tradeCommandService = tradeCommandService;
        }
        [HttpGet("setWebhook")]
        public async Task<string> SetWebHook(CancellationToken ct)
        {
            var webhookUrl = _botConfig.BotWebhookUrl.AbsoluteUri;
            await _botClient.SetWebhook(webhookUrl, allowedUpdates: [], secretToken: _botConfig.SecretToken, cancellationToken: ct);
            return $"Webhook set to {webhookUrl}";
        }

        [HttpPost("telegram")]
        public async Task<IActionResult> TelegramPostAsync([FromBody] Update update, CancellationToken ct)
        {
            Console.WriteLine(JsonSerializer.Serialize(update));
            if (Request.Headers["X-Telegram-Bot-Api-Secret-Token"] != _botConfig.SecretToken)
            {
                return Unauthorized();
            }


            // Excecute bot logic here
            await _tHandleService.HandleUpdateAsync(update, ct);

            return Ok("Handle Telegram command successfull");
        }
        [HttpGet("telegram")]
        public async Task<IActionResult> TelegramGetAsync()
        {
            return Ok(new { Text = "Test API" });
        }
        [HttpPost("tradeview/{tradingAccountId:guid}")]
        public async Task<IActionResult> TradingViewPostAsync([FromRoute] Guid tradingAccountId, [FromForm] TradeCommandDto model, CancellationToken ct)
        {
            // get tradeAccountFrom TradeAccountId
            if (tradingAccountId == Guid.Empty) throw new Exception("Tradeing Account can not be null or empty");
            var existingTradingAccount = await _tradeAccountService.GetTradeAccountByIdAsync(tradingAccountId);
            if (existingTradingAccount == null) throw new Exception($" Trading Account  Id {tradingAccountId} not existing");
            var createdTradeCommand = await _tradingViewHandleService.CreateTradeCommandFromTradeCommandDtoAsync(model, existingTradingAccount.Id);
            if (createdTradeCommand == null)
            {
                return Conflict("Trade Command can not be created");
            }

            // execute TradeView Command
            return Ok(createdTradeCommand);
        }
        [HttpGet("mt5connection/{tradeAccountId:guid}")]
        public async Task<IActionResult> MT5ConnectionGetAsync(Guid tradeAccountId)
        {
            // get tradeAccountFrom TradeAccountId
            if (tradeAccountId == Guid.Empty) throw new Exception("Tradeing Account can not be null or empty");
            var existingTradingAccount = await _tradeAccountService.GetTradeAccountByIdAsync(tradeAccountId);
            if (existingTradingAccount == null) throw new Exception($" Trading Account  Id {tradeAccountId} not existing");
            // get tradeCommand not execute
            var excuteTradeCommand = await _tradeCommandService.GetTradeCommandIsPendingByTradeAccountIdAsync(tradeAccountId);
            if (excuteTradeCommand == null)
            {
                return NotFound("There is no pending trade command");
            }
            excuteTradeCommand.CurrentStatus = Status.MT5ONGOING;
            var newStatus = new TradeStatus()
            {
                Id = Guid.NewGuid(),
                Status = Status.MT5ONGOING,
                Time = DateTime.UtcNow
            };
            var tradeCommandOnGoing = await _tradeCommandService.AddTradeCommandStatusAsync(excuteTradeCommand, newStatus);
            if (excuteTradeCommand == null)
            {
                return Conflict(" Can not update strade status");
            }

            // ✅ THIS returns JSON
            return Ok(tradeCommandOnGoing);
        }
        [HttpGet("status")]
        public async Task<IActionResult> StatusGetAsync([FromQuery] Guid tradeCommandId, [FromQuery] Status status)
        {
            // get tradeAccountFrom TradeAccountId
            if (tradeCommandId == Guid.Empty) throw new Exception("Tradeing Account can not be null or empty");


            var existingTradeCommand = await _tradeCommandService.GetTradeCommandByIdAsync(tradeCommandId);
            if (existingTradeCommand == null)
            {
                return NotFound("Can not find Trade command from TradeCommandId");
            }
            var newstatus = new TradeStatus()
            {
                Id = Guid.NewGuid(),
                Status = status,
                Time = DateTime.UtcNow

            };

            var updateTradeCommand = await _tradeCommandService.AddTradeCommandStatusAsync(existingTradeCommand, newstatus);
            if (existingTradeCommand == null)
            {

                return Conflict("Can not update status for Trade command ");
            }

            // ✅ THIS returns JSON
            return Ok(updateTradeCommand);
        }


    }
}