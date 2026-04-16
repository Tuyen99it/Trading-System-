using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using TradeApp.Configuration;
using TradeApp.Routers;

namespace TradeApp.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TelegramController : ControllerBase
    {
        private readonly TelegramChatTypeRouter _telegramRouter;
        private readonly ITelegramBotClient _botClient;
        private readonly BotConfiguration _botConfig;

        public TelegramController(TelegramChatTypeRouter telegramRouter, ITelegramBotClient botClient, IOptions<BotConfiguration> botConfig)
        {
            _telegramRouter = telegramRouter;
            _botClient = botClient;
            _botConfig = botConfig.Value;
        }
        [AllowAnonymous]
        [HttpPost("update")]
        public async Task<IActionResult> TelegramUpdateAsync([FromBody] Update update)
        {

            try
            {
                Console.WriteLine("Telegram work well");
                if (update == null)
                {
                    Console.WriteLine("Update is null");
                    return Ok("Update data is null");
                }
                Console.WriteLine("Start to router");
                var isResult = await _telegramRouter.RouteAsync(update);
                if (!isResult) return StatusCode(500, "Server can not handle update data");
                return Ok("Executed update successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Ok(ex.Message);
            }


        }   
        [HttpPost("set-telegram-webhook")]
        public async Task<IActionResult> SetTelegramWebhookAsync()
        {
            var webhookUrl = $"{_botConfig.ServerDomain}/api/telegram/update";
            await _botClient.SetWebhook(webhookUrl);
            Console.WriteLine("Set webhook successfully");
            return Ok(new
            {
                message = "Webhook set successfully",
                webhook = webhookUrl
            });

        }
       
        [HttpGet("get-webhook-info")]
        public async Task<IActionResult> GetTelegramWebhookInfoAsync()
        {

            var infor = await _botClient.GetWebhookInfo();
            Console.WriteLine("Get webhook info successfully");
            return Ok(infor);

        }
       
        [HttpPost("disable-telegram-webhook")]
        public async Task<IActionResult> DisableTelegramWebhookAsync()
        {
            Console.WriteLine("Attempting to disable Telegram webhook");
            await _botClient.DeleteWebhook();
            Console.WriteLine("Disable webhook successfully");

            return Ok(new
            {
                message = "Webhook disabled successfully"
            });
        }
    }
}