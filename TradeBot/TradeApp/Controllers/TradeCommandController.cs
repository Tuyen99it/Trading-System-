using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Options;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using TradeApp.Configuration;
using TradeApp.Dtos;
using TradeApp.Interface;
using TradeApp.Models;
using TradeApp.Routers;
namespace TradeApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TradeCommandController : ControllerBase
    {
        private readonly ITradeCommand _tradeCommandService;
        private readonly ITradeAccount _tradeAccountService;
        public TradeCommandController(ITradeCommand tradeCommandService, ITradeAccount tradeAccountService)
        {
            _tradeCommandService = tradeCommandService;
            _tradeAccountService = tradeAccountService;
        }

        [HttpPost("tradeview/{id?}")]
        public async Task<IActionResult> TradeViewAsync([FromForm] TradeCommandDto dto, Guid id)
        {
            if (id == Guid.Empty) return BadRequest("ConnectId can not be null");
            // validate AppUser by AppUserId
            var existingTradeAccount = await _tradeAccountService.GetTradeAccountByIdAsync(id);
            if (existingTradeAccount == null) return BadRequest("Account is not be authorized");
            var newTradeCommand = new TradeCommandModel
            {
                Id = Guid.NewGuid(),
                TradeAccountId = existingTradeAccount.Id,
                Type = CommandType.TradingView,
                Symbol = dto.Symbol,
                Side = dto.Side,
                OrderType = dto.OrderType,
                StopLoss = dto.StopLoss,
                Trail = dto.Trail,
                Risk = dto.Risk,
                TradeType = dto.TradeType,
                CurrentStatus = Status.CREATED,
                TradeStatuses = new List<TradeStatusModel>
                {
                    new TradeStatusModel
                    {
                        Id=Guid.NewGuid(),
                        Status=Status.CREATED,
                        Time=DateTime.UtcNow,
                    }
                }


            };
           var createdTradeCommand=await _tradeCommandService.CreateTradeCommandAsync(newTradeCommand);
            if (createdTradeCommand == null)
            {
                Console.WriteLine("-->Can not create TradeCommand");
                return StatusCode(500,"Server can not execute this request");
            }
            return Ok("Your trade command have sent to System");

        }
        [HttpPost("manual/{id?}")]
        public async Task<IActionResult> TradeCommandAsync([FromForm] TradeCommandDto dto, Guid id)
        {
            if (id == Guid.Empty) return BadRequest("ConnectId can not be null");
            // validate AppUser by AppUserId
            var existingTradeAccount = await _tradeAccountService.GetTradeAccountByIdAsync(id);
            if (existingTradeAccount == null) return BadRequest("Account is not be authorized");
            var newTradeCommand = new TradeCommandModel
            {
                Id = Guid.NewGuid(),
                TradeAccountId = existingTradeAccount.Id,
                Type = CommandType.Manual,
                Symbol = dto.Symbol,
                Side = dto.Side,
                OrderType = dto.OrderType,
                StopLoss = dto.StopLoss,
                Trail = dto.Trail,
                Risk = dto.Risk,
                TradeType = dto.TradeType,
                CurrentStatus = Status.CREATED,
                TradeStatuses = new List<TradeStatusModel>
                {
                    new TradeStatusModel
                    {
                        Id=Guid.NewGuid(),
                        Status=Status.CREATED,
                        Time=DateTime.UtcNow,
                    }
                }


            };
           var createdTradeCommand=await _tradeCommandService.CreateTradeCommandAsync(newTradeCommand);
            if (createdTradeCommand == null)
            {
                Console.WriteLine("-->Can not create TradeCommand");
                return StatusCode(500,"Server can not execute this request");
            }
            return Ok("Your trade command have sent to System");

        }
        
    }
}