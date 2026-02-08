using Microsoft.AspNetCore.Mvc;
using Telegram.Bot;
using Telegram.Bot.Types;
using Microsoft.Extensions.Options;
using TradeApp.Configuration;
using TradeApp.Services;
using TradeApp.Models;
using TradeApp.Dtos;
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
        public TradeController(ITelegramBotClient botClient, IOptions<BotConfiguration> botConfig,TelegramHandleService tHandleService, TradingViewHandleService tradingViewHandleService, TradeAccountService tradeAccountService)
        {
            _botClient = botClient;
            _botConfig = botConfig.Value;
            _tHandleService=tHandleService;
            _tradingViewHandleService=tradingViewHandleService;
            _tradeAccountService=tradeAccountService;
        }
        [HttpPost("telegram")]
        public async Task<IActionResult> TelegramPostAsync([FromBody] Update update, CancellationToken ct)
        {
            if (Request.Headers["X-Telegram-Bot-Api-Secret-Token"] != _botConfig.SecretToken)
            {
                return Unauthorized();
            }
            try
            {
                // Excecute bot logic here
               await _tHandleService.HandleUpdateAsync(update,ct);
            }
            catch (Exception ex)
            {
                // Handle exception
                Console.WriteLine($" Telegram handle exception: "+ex.Message);
            }
            return Ok("Handle Telegram command successfull");
        }
        [HttpGet("telegram")]
        public async Task<IActionResult> GetAsync()
        {
            return Ok(new { Text = "Test API" });
        }
         [HttpPost("tradeview/{id:guid}")]
        public async Task<IActionResult> TradingViewPostAsync( [FromRoute] Guid tradingAccountId, [FromForm] TradeCommandDto model, CancellationToken ct)
        {
            // get tradeAccountFrom TradeAccountId
            if(tradingAccountId==Guid.Empty ) throw new Exception("Tradeing Account can not be null or empty");
            var existingTradingAccount=await _tradeAccountService.GetTradeAccountByIdAsync(tradingAccountId);
            if (existingTradingAccount == null) throw new Exception($" Trading Account  Id {tradingAccountId} not existing");
           var createdTradeCommand=await _tradingViewHandleService.CreateTradeCommandFromTradeCommandDtoAsync(model,existingTradingAccount.Id);
            if (createdTradeCommand == null)
            {
                return Conflict("Trade Command can not be created");
            }

          // execute TradeView Command
            return Ok(createdTradeCommand);
        }


    }
}