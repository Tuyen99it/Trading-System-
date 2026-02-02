using Microsoft.AspNetCore.Mvc;
using Telegram.Bot;
using Telegram.Bot.Types;
using Microsoft.Extensions.Options;
using TradeApp.Configuration;
namespace TradeApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TelegramController : ControllerBase
    {
        private readonly ITelegramBotClient _botClient;
        private readonly BotConfiguration _botConfig;
        public TelegramController(ITelegramBotClient botClient, IOptions<BotConfiguration> botConfig)
        {
            _botClient=botClient;
            _botConfig=botConfig.Value;
        }
        [HttpPost("webhook")]
        public async Task<IActionResult> PostAsync ([FromBody] Update update,CancellationToken ct)
        {
            if(Request.Headers["X-Telegram-Bot-Api-Secret-Token"] != _botConfig.SecretToken)
            {
                return Unauthorized();
            }
            try
            {
                // Excecute bot logic here
            }
            catch(Exception ex)
            {
                // Handle exception
            }
            return Ok();
        }

    }
}