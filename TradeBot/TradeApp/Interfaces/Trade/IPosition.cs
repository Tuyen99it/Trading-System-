using TradeApp.Models;
namespace TradeApp.Interface
{
    public interface IPosition
    {
        Task<List<PositionModel>> GetAllPositionAsync();
        Task<List<PositionModel>> GetPositionsByTradeAccountIdAsync(Guid tradeAccountId);
        Task<List<PositionModel>> GetPositionsByTradeCommandIdAsync(Guid tradeAccountId);
        Task<PositionModel?> GetPositionByIdAsync(Guid id);
        Task<PositionModel> CreatePositionAsync(PositionModel model);

        Task<PositionModel> PerDeletePositionAsync(PositionModel model);

    }

}