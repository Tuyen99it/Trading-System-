↑TradeApp System
1. Project Structure
1.1 Diagram System operation
Login process:
Trade process:
Home→ (Not login) 
TelegramBot → (Webhoob) → Webapp ( TelegramController) → TextHandle →TradeCommand → TradeCommandBuffer (Channels)← (MT5Controller)←(GetRequest)←MT5s
TradeView/Indicator (Webhook) → Webapp ( TradeController) ↑ 
TestingTradeDashboard (Post)→     ↑
