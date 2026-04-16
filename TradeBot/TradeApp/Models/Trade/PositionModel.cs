

namespace TradeApp.Models
{

    public class PositionModel
    {

        public Guid Id { get; set; }

        public Guid TradeAccountId { get; set; } = default!;
        public TradeAccountModel TradeAccount { get; set; } = default!;
        public Guid TradeCommandId {get;set;}=default!;
        public TradeCommandModel TradeCommand {get;set;}=default!;
       
        public ICollection<PositionPartialCloseModel> PartialCloses { get; set; } = new List<PositionPartialCloseModel>();
        public ICollection<PositionCloseModel>Closes {get;set;}=new List<PositionCloseModel>();

    }
}