using System.Collections.Generic;
using System.Linq;
using KimiDerivTrader.Models;

namespace KimiDerivTrader.Services
{
    public static class SignalEngine
    {
        public static Signal? Evaluate(List<Candle> candles, string symbol)
        {
            var (ema20, slope) = TechnicalAnalysis.EMA20_Slope(candles, 15);
            var atr1h = TechnicalAnalysis.ATR(candles, 60, 14);
            var last = candles.Last();
            var dailyR = TechnicalAnalysis.NearestDailyResistance(candles);
            var dailyS = TechnicalAnalysis.NearestDailySupport(candles);

            bool belowEMA = last.Close < ema20;
            bool bearSlope = slope < -0.0002;
            bool nearResist = System.Math.Abs(last.Close - dailyR) <= 0.8 * atr1h;
            bool barrierPutOk = last.Close - dailyR <= 0 && last.Close >= dailyR - atr1h; // inside 0-1 ATR below R

            bool aboveEMA = last.Close > ema20;
            bool bullSlope = slope > 0.0002;
            bool nearSupport = System.Math.Abs(last.Close - dailyS) <= 0.8 * atr1h;
            bool barrierCallOk = dailyS - last.Close <= 0 && last.Close <= dailyS + atr1h; // inside 0-1 ATR above S

            // PUT logic
            if (belowEMA && bearSlope && nearResist && barrierPutOk)
            {
                return new Signal
                {
                    Direction = PutCall.Put,
                    EntrySpot = last.Close,
                    Barrier = dailyR - 0.3 * atr1h, // tight
                    ATR = atr1h,
                    Score = 0.62
                };
            }

            // CALL logic (mirror)
            if (aboveEMA && bullSlope && nearSupport && barrierCallOk)
            {
                return new Signal
                {
                    Direction = PutCall.Call,
                    EntrySpot = last.Close,
                    Barrier = dailyS + 0.3 * atr1h,
                    ATR = atr1h,
                    Score = 0.62
                };
            }

            return null;
        }
    }
}