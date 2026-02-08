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
namespace TradeApp.Services
{
    public class TradeCommandService
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly BotConfiguration _botConfig;

        public TradeCommandService(ApplicationDbContext dbContext, IOptions<BotConfiguration> config)
        {
            _dbContext = dbContext;
            _botConfig = config.Value;

        }
        private static readonly Regex TpRegex = new(@"^TP\s*\d+\s*:\s*(?<price>[\d.]+)\s*\(\s*(?<percent>\d+)\s*%\s*\)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);


        public TradeCommandModel Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new Exception("Empty trade command");


            var lines = text
                        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                        .Select(l => l.Trim())
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .ToList();

            if (!Normalize(lines[0]).Equals("#TRADE"))
                throw new Exception("Invalid trade command header");



            var trade = new TradeCommandModel();
            foreach (var rawLine in lines.Skip(1))
            {
                var line = rawLine.Trim();

                // ---- TP lines (case-insensitive)
                if (Normalize(line).StartsWith("TP"))
                {
                    var match = TpRegex.Match(line);
                    if (!match.Success)
                        throw new Exception($"Invalid TP format: {rawLine}");

                    trade.TakeProfits.Add(new TakeProfitModel
                    {
                        Price = decimal.Parse(
                            match.Groups["price"].Value,
                            CultureInfo.InvariantCulture),

                        Percent = int.Parse(match.Groups["percent"].Value)
                    });

                    continue;
                }

                // ---- KEY : VALUE lines
                var parts = line.Split(':', 2, StringSplitOptions.TrimEntries);
                if (parts.Length != 2)
                    continue;

                var key = Normalize(parts[0]);
                var value = parts[1].Trim();

                switch (key)
                {
                    case "SYMBOL":
                        trade.Symbol = value.ToUpperInvariant();
                        break;

                    case "SIDE":
                        if (!Enum.TryParse<TradeSide>(value, true, out var side))
                            throw new Exception($"Invalid SIDE value: {value}");
                        trade.Side = side;
                        break;

                    case "SL":
                    case "STOPLOSS":
                        trade.StopLoss = decimal.Parse(value, CultureInfo.InvariantCulture);
                        break;

                    case "TRAIL":
                        if (!Enum.TryParse<TrailMode>(value, true, out var trail))
                            trade.Trail = TrailMode.NONE;
                        else
                            trade.Trail = trail;
                        break;

                    case "RISK":
                        trade.Risk = decimal.Parse(value, CultureInfo.InvariantCulture);
                        break;
                }
            }

            return trade;
        }
        public async Task<TradeCommandModel?> GetTradeCommandAsyncById(Guid Id)
        {
            if (Id == null)
            {
                throw new NullReferenceException("TradeCommandId can not null");
            }
            return await _dbContext.TradeCommands.Where(tc => tc.Id == Id).FirstOrDefaultAsync();


        }
        public async Task<TradeCommandModel> CreateTradeCommandAsync(TradeCommandModel model)
        {
            if (model == null) throw new Exception(" TradeCommand can not  be null");
            model = await ValidateTradeCommandAsync(model);
            model?.TradeStatuses?.Add(new TradeStatus()
            {
                Id = Guid.NewGuid(),
                Status = Status.CREATED,
                Time = DateTime.UtcNow
            });
            _dbContext.TradeCommands?.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        public async Task<TradeCommandModel> UpdateTradeCommandAsync(TradeCommandModel model)
        {

            var existingTradeCommand = await _dbContext.TradeCommands.Where(tc => tc.Id == model.Id).FirstOrDefaultAsync();
            existingTradeCommand = model;
            existingTradeCommand?.TradeStatuses?.Add(new TradeStatus
            {
                Id = Guid.NewGuid(),
                Status = Status.UPDATE,
                Time = DateTime.UtcNow
            });
            _dbContext.TradeCommands.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        public async Task<TradeCommandModel> DeleteTradeCommandAsync(TradeCommandModel model)
        {

            var existingTradeCommand = await _dbContext.TradeCommands.Where(tc => tc.Id == model.Id).FirstOrDefaultAsync();

            _dbContext.TradeCommands.Remove(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<TradeCommandModel> ValidateTradeCommandAsync(TradeCommandModel trade)
        {

            var defaultTradeCommnad = await GetDefaultTradeCommandByAppTradeAccountAsync(trade.TradingAccountId);
            if (defaultTradeCommnad == null) throw new Exception($"Default tradcommand of {trade.TradingAccountId} is not existing");
            if (string.IsNullOrWhiteSpace(trade.Symbol))
                throw new Exception("Symbol is required");

            if (!trade.TakeProfits.Any())
                throw new Exception("At least one TP is required");

            if (trade.TakeProfits.Sum(x => x.Percent) != 100)
                throw new Exception("Total TP percent must be 100%");

            if (trade.StopLoss <= 0)
                throw new Exception("Invalid Stop Loss");

            if (trade.Risk == 0)
            {
                trade.Risk = defaultTradeCommnad.Risk;
            }
            return trade;
        }
        private static string? Normalize(string? text)
        {
            if (string.IsNullOrEmpty(text)) throw new NullReferenceException("Tex can not null");
            return text?.Trim()?.ToUpperInvariant();
        }
        private async Task<TradeCommandModel?> GetDefaultTradeCommandByAppTradeAccountAsync(Guid tradeAccountId)
        {
            if (tradeAccountId == Guid.Empty) throw new NullReferenceException("TradeAccountId can not null");
            return await _dbContext.TradeCommands.Where(tc => (tc.TradingAccountId == tradeAccountId) && (tc.TradeType == TradeType.DEFAULT)).FirstOrDefaultAsync();
        }
        public async Task<TradeCommandModel> AddTradeCommandStatusAsync(TradeCommandModel model, TradeStatus status)
        {

            var existingTradeCommand = await _dbContext.TradeCommands.Where(tc => tc.Id == model.Id).FirstOrDefaultAsync();
            existingTradeCommand?.TradeStatuses?.Add(new TradeStatus
            {
                Id = Guid.NewGuid(),
                Status = status.Status,
                Time = DateTime.UtcNow
            });
            _dbContext.TradeCommands.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        public async Task<TradeStatus> UpdateTradeCommandStatusAsync( TradeStatus status)
        {
            if(status ==null) throw new Exception("Status is not null");
            var existingStatus= await _dbContext.TradeStatus.Where(ts=>ts.Id==status.Id).FirstOrDefaultAsync();
            if (existingStatus==null) throw new Exception(" Status is not existing");
            existingStatus=status;
            _dbContext.TradeStatus.Update(existingStatus);
            await _dbContext.SaveChangesAsync();
            return existingStatus;
            
        }
        public async Task<TradeStatus> DeleteTradeCommandStatusAsync( TradeStatus status)
        {
            if(status ==null) throw new Exception("Status is not null");
            var existingStatus= await _dbContext.TradeStatus.Where(ts=>ts.Id==status.Id).FirstOrDefaultAsync();
            if (existingStatus==null) throw new Exception(" Status is not existing");
            existingStatus=status;
            _dbContext.TradeStatus.Remove(existingStatus);
            await _dbContext.SaveChangesAsync();
            return existingStatus;
            
        }

    }
}