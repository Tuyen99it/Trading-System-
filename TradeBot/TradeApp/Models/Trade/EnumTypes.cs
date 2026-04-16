namespace TradeApp.Models
{

    public enum Timeframe
    {
        M1,
        M3,
        M5,
        M15,
        M30,
        H1,
        H2,
        H4,
        D1,
        W1
    }
    public enum UTCTimezone
    {
        Honolulu = -10,
        Los_Angeles = -8,
        Denver = -7,
        Chicago = -6,
        New_York = -5,
        Caracas = -4,
        Buenos_Aires = -3,
        Azores = -1,
        London = 0,
        Berlin = 1,
        Athens = 2,
        Moscow = 3,
        Dubai = 4,
        Karachi = 5,
        Dhaka = 6,
        Bangkok = 7,
        Hong_Kong = 8,
        Tokyo = 9,
        Sydney = 10,
        Noumea = 11,
        Auckland = 12
    }
    public enum ColorTheme
    {
        Light,
        Dark
    }
    public enum BarStyle
    {
        Bars=0,
        Candles=1,
        Line=2
    }
    


}