using Microsoft.AspNetCore.Mvc;
using TradeApp.Dtos;
using TradeApp.Interface;
using TradeApp.Models;
using TradeApp.Routers;
namespace TradeApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MT5Controller : ControllerBase
    {
        private readonly IMT5Execution _mt5ExecutionService;
        private readonly IPosition _positionService;
        public MT5Controller(IMT5Execution mT5Execution,IPosition positionServer)
        {
            _mt5ExecutionService = mT5Execution;
            _positionService=positionServer;
        }

        [HttpGet("/execute-trade-signal/{connectionid}")]
        public async Task<IActionResult> ExecuteTradeSignalAsync(Guid connectionid)
        {
            int limit = 10;
            if (connectionid == Guid.Empty) return BadRequest("ConnectId can not be null");
            // validate AppUser by AppUserId
            bool isValidated = await _mt5ExecutionService.ValidateConnectionIdAsync(connectionid);
            if (!isValidated) return NotFound($"ConnectId {connectionid} not found");
            List<TradeCommandModel> pendingTradeCommands = await _mt5ExecutionService.GetPendingTradeCommandsByTradeAccountIdAsync(connectionid, limit);
            if (pendingTradeCommands == null || pendingTradeCommands.Count == 0) return Ok(new List<TradeCommandDto>());
            var tradeCommadsDto = new List<TradeCommandDto>();
            foreach (var command in pendingTradeCommands)
            {
                tradeCommadsDto.Add(new TradeCommandDto
                {
                    Id = command.Id,
                    TradeAccountId = command.TradeAccountId,
                    Type = command.Type,
                    Symbol = command.Symbol,
                    Side = command.Side,
                    OrderType = command.OrderType,
                    StopLoss = command.StopLoss,
                    Trail = command.Trail,
                    Risk = command.Risk,
                    TradeType = command.TradeType,
                    TakeProfits = command.TakeProfits

                });
            }
            return Ok(tradeCommadsDto);
        }
        
        [HttpGet("/update-status/{connectionid}/{status}")]
        public async Task<IActionResult> UpdateTradeCommandStatusAsync([FromRoute]Guid connectionid,[FromRoute]string status)
        {
            var existingTradeCommand=await _mt5ExecutionService.GetTradeCommandByIdAsync(connectionid);
            if(existingTradeCommand==null) return NotFound("TradeCommand Id is not found");
            Status statusOj=_mt5ExecutionService.ParseStringToStatus(status);
            var isUpdate= await _mt5ExecutionService.UpdateTradeCommandStatusAsync(existingTradeCommand,statusOj);
            if(!isUpdate) return StatusCode(500,"Internal server error");
            return Ok("Update successfull");
        }
        [HttpGet("/executed-trade/")]
        public async Task<IActionResult> UpdateTradeCommandStatusAsync([FromForm] PositionDto dto)
        {
            if(dto==null) return BadRequest("Position data is null");
            var position=new PositionModel
            {
                TradeAccountId=dto.TradeAccountId,
                TradeCommandId=dto.TradeCommandId,
                PartialCloses=dto.PartialCloses,
                Closes=dto.Closes
            };
            var createdPosition=await _positionService.CreatePositionAsync(position);
            if(createdPosition==null) return StatusCode(500,"Can not create new Position");
            return Ok("-->Create position successfull");
            
        }

        

    }
}