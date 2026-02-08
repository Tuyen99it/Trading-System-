using TradeApp.Models;
using TradeApp.Data;
using TradeApp.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.AspNetCore.Identity;
using System.Globalization;
using System.Text.RegularExpressions;
using TradeApp.Dtos;
namespace TradeApp.Services
{
    public class TradingViewHandleService
    {
        private readonly TelegramChannelService _tChannelService ;
        private readonly TradeCommandService _tradeCommandService;
        public TradingViewHandleService ( TelegramChannelService tChannelService , TradeCommandService tradeCommandService){
            _tChannelService=tChannelService;
            _tradeCommandService=tradeCommandService;
        }
        public async Task<TradeCommandModel> CreateTradeCommandFromTradeCommandDtoAsync(TradeCommandDto dto,Guid tradingAccountId)
        {
            if(dto==null) throw new Exception("TradeCommand Dto can not be null");
            var newTradeCommand=new TradeCommandModel()
            {
                Id=Guid.NewGuid(),
                TradingAccountId=tradingAccountId,
                Symbol=dto.Symbol,
                Side=dto.Side,
                StopLoss=dto.StopLoss,
                Trail=dto.Trail,
                TradeType=TradeType.TRADINGVIEW,
                TradeStatuses=new List<TradeStatus>(),
                TakeProfits=dto.TakeProfits
                
            };
            newTradeCommand.TradeStatuses.Add(new TradeStatus()
            {
                Id=Guid.NewGuid(),
                Status=Status.CREATED,
                Time=DateTime.UtcNow
            });
            newTradeCommand=await _tradeCommandService.ValidateTradeCommandAsync(newTradeCommand);
            var createdTradeCommand=await _tradeCommandService.CreateTradeCommandAsync(newTradeCommand);
            if(createdTradeCommand==null) throw new Exception("Can not create tradeCommand for tradingViewService");
            return createdTradeCommand;
        }
    }
}