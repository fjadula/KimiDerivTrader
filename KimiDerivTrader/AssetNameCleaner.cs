public static class AssetNameCleaner
{
    private static readonly Dictionary<string, string> AssetNameMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // Volatility Indices (1-second tick)
        ["1HZ10V"] = "Volatility 10 (1s) Index",
        ["VOLATILITY_10_1S"] = "Volatility 10 (1s) Index",
        ["1HZ25V"] = "Volatility 25 (1s) Index",
        ["VOLATILITY_25_1S"] = "Volatility 25 (1s) Index",
        ["1HZ50V"] = "Volatility 50 (1s) Index",
        ["VOLATILITY_50_1S"] = "Volatility 50 (1s) Index",
        ["1HZ75V"] = "Volatility 75 (1s) Index",
        ["VOLATILITY_75_1S"] = "Volatility 75 (1s) Index",
        ["1HZ90V"] = "Volatility 90 (1s) Index",
        ["1HZ100V"] = "Volatility 100 (1s) Index",
        ["VOLATILITY_100_1S"] = "Volatility 100 (1s) Index",
        ["1HZ150V"] = "Volatility 150 (1s) Index",
        ["VOLATILITY_150_1S"] = "Volatility 150 (1s) Index",
        ["1HZ200V"] = "Volatility 200 (1s) Index",
        ["VOLATILITY_200_1S"] = "Volatility 200 (1s) Index",
        ["1HZ250V"] = "Volatility 250 (1s) Index",
        ["VOLATILITY_250_1S"] = "Volatility 250 (1s) Index",
        ["1HZ300V"] = "Volatility 300 (1s) Index",
        ["VOLATILITY_300_1S"] = "Volatility 300 (1s) Index",

        // Volatility Indices (standard tick)
        ["R_10"] = "Volatility 10 Index",
        ["VOLATILITY_10"] = "Volatility 10 Index",
        ["R_25"] = "Volatility 25 Index",
        ["VOLATILITY_25"] = "Volatility 25 Index",
        ["R_50"] = "Volatility 50 Index",
        ["VOLATILITY_50"] = "Volatility 50 Index",
        ["R_75"] = "Volatility 75 Index",
        ["VOLATILITY_75"] = "Volatility 75 Index",
        ["R_100"] = "Volatility 100 Index",
        ["VOLATILITY_100"] = "Volatility 100 Index",

        // Crash/Boom Indices
        ["CRASH300N"] = "Crash 300 Index",
        ["CRASH500"] = "Crash 500 Index",
        ["CRASH_500"] = "Crash 500 Index",
        ["CRASH1000"] = "Crash 1000 Index",
        ["CRASH_1000"] = "Crash 1000 Index",
        ["BOOM300N"] = "Boom 300 Index",
        ["BOOM500"] = "Boom 500 Index",
        ["BOOM_500"] = "Boom 500 Index",
        ["BOOM1000"] = "Boom 1000 Index",
        ["BOOM_1000"] = "Boom 1000 Index",

        // Step Index
        ["stpRNG"] = "Step Index",
        ["STEP_INDEX"] = "Step Index",

        // Jump Indices
        ["JD10"] = "Jump 10 Index",
        ["JUMP_10"] = "Jump 10 Index",
        ["JD25"] = "Jump 25 Index",
        ["JUMP_25"] = "Jump 25 Index",
        ["JD50"] = "Jump 50 Index",
        ["JUMP_50"] = "Jump 50 Index",
        ["JD75"] = "Jump 75 Index",
        ["JUMP_75"] = "Jump 75 Index",
        ["JD100"] = "Jump 100 Index",
        ["JUMP_100"] = "Jump 100 Index",

        // Bear/Bull Market Indices
        ["RDBEAR"] = "Bear Market Index",
        ["BEAR_MARKET"] = "Bear Market Index",
        ["RDBULL"] = "Bull Market Index",
        ["BULL_MARKET"] = "Bull Market Index",

        // Major Forex Pairs
        ["frxEURUSD"] = "EUR/USD",
        ["frxGBPUSD"] = "GBP/USD",
        ["frxUSDJPY"] = "USD/JPY",
        ["frxAUDUSD"] = "AUD/USD",
        ["frxUSDCAD"] = "USD/CAD",
        ["frxUSDCHF"] = "USD/CHF",
        ["frxNZDUSD"] = "NZD/USD",

        // Minor Forex Pairs
        ["frxEURGBP"] = "EUR/GBP",
        ["frxEURJPY"] = "EUR/JPY",
        ["frxEURAUD"] = "EUR/AUD",
        ["frxEURCAD"] = "EUR/CAD",
        ["frxEURCHF"] = "EUR/CHF",
        ["frxEURNZD"] = "EUR/NZD",
        ["frxGBPJPY"] = "GBP/JPY",
        ["frxGBPAUD"] = "GBP/AUD",
        ["frxGBPCHF"] = "GBP/CHF",
        ["frxAUDJPY"] = "AUD/JPY",
        ["frxAUDCAD"] = "AUD/CAD",
        ["frxAUDCHF"] = "AUD/CHF",
        ["frxAUDNZD"] = "AUD/NZD",
        ["frxNZDJPY"] = "NZD/JPY",
        ["frxCADJPY"] = "CAD/JPY",
        ["frxCHFJPY"] = "CHF/JPY",

        // Exotic Forex Pairs
        ["frxUSDMXN"] = "USD/MXN",
        ["frxUSDNOK"] = "USD/NOK",
        ["frxUSDSEK"] = "USD/SEK",
        ["frxUSDPLN"] = "USD/PLN",
        ["frxUSDTRY"] = "USD/TRY",
        ["frxUSDZAR"] = "USD/ZAR",

        // Commodities - Metals
        ["frxXAUUSD"] = "Gold/USD",
        ["frxXAGUSD"] = "Silver/USD",
        ["frxXPTUSD"] = "Platinum/USD",
        ["frxXPDUSD"] = "Palladium/USD",

        // Commodities - Energy
        ["frxBROUSD"] = "Brent Crude Oil",
        ["frxWTIOUSD"] = "WTI Crude Oil",

        // Stock Indices
        ["OTC_AS51"] = "Australia 200",
        ["OTC_AEX"] = "Netherlands 25",
        ["OTC_FCHI"] = "France 40",
        ["OTC_FTSE"] = "UK 100",
        ["OTC_GDAXI"] = "Germany 40",
        ["OTC_HSI"] = "Hong Kong 50",
        ["OTC_IBEX35"] = "Spain 35",
        ["OTC_N225"] = "Japan 225",
        ["OTC_NDX"] = "US Tech 100",
        ["OTC_SPC"] = "US 500",
        ["OTC_SSMI"] = "Swiss 20",
        ["OTC_SX5E"] = "Euro 50",
        ["OTC_DJI"] = "Wall Street 30",

        // Cryptocurrencies
        ["cryBTCUSD"] = "Bitcoin",
        ["cryETHUSD"] = "Ethereum",
        ["cryLTCUSD"] = "Litecoin",
        ["cryBCHUSD"] = "Bitcoin Cash",
        ["cryXRPUSD"] = "Ripple",
        ["cryDSHUSD"] = "Dash",
        ["cryEOSUSD"] = "EOS",
        ["cryBNBUSD"] = "Binance Coin",
        ["cryADAUSD"] = "Cardano",
        ["cryDOTUSD"] = "Polkadot",
        ["cryLINKUSD"] = "Chainlink",
        ["cryUNIUSD"] = "Uniswap",
        ["cryXLMUSD"] = "Stellar",
        ["cryMATICUSD"] = "Polygon",
        ["crySOLUSD"] = "Solana",

        // Basket Indices
        ["WLDAUD"] = "AUD Basket",
        ["WLDEUR"] = "EUR Basket",
        ["WLDGBP"] = "GBP Basket",
        ["WLDUSD"] = "USD Basket",
        ["WLDXAU"] = "Gold Basket",

        // Range Break Indices
        ["RDBULL"] = "Range Break Bull",
        ["RDBEAR"] = "Range Break Bear"
    };

        public static string CleanAssetName(string rawName)
        {
            if (string.IsNullOrWhiteSpace(rawName))
                return rawName;

        return AssetNameMap.TryGetValue(rawName, out var cleaned)
            ? cleaned
            : rawName;
    }
}