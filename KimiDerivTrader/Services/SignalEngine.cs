using System;
using System.Collections.Generic;
using System.Linq;
using KimiDerivTrader.Models;

namespace KimiDerivTrader.Services
{
    public static class SignalEngine
    {
        private static DateTime _lastSignalTime = DateTime.MinValue;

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
            bool barrierPutOk = last.Close - dailyR <= 0 && last.Close >= dailyR - atr1h;

            bool aboveEMA = last.Close > ema20;
            bool bullSlope = slope > 0.0002;
            bool nearSupport = System.Math.Abs(last.Close - dailyS) <= 0.8 * atr1h;
            bool barrierCallOk = dailyS - last.Close <= 0 && last.Close <= dailyS + atr1h;

            Signal? signal = null;

            // PUT logic
            if (belowEMA && bearSlope && nearResist && barrierPutOk)
            {
                signal = new Signal
                {
                    Direction = PutCall.Put,
                    EntrySpot = last.Close,
                    Barrier = dailyR - 0.3 * atr1h,
                    ATR = atr1h,
                    Score = 0.62
                };
            }
            // CALL logic (mirror)
            else if (aboveEMA && bullSlope && nearSupport && barrierCallOk)
            {
                signal = new Signal
                {
                    Direction = PutCall.Call,
                    EntrySpot = last.Close,
                    Barrier = dailyS + 0.3 * atr1h,
                    ATR = atr1h,
                    Score = 0.62
                };
            }

            // Apply throttling
            if (signal != null)
            {
                if (DateTime.UtcNow - _lastSignalTime < TimeSpan.FromMinutes(120))
                {
                    return null; // Throttle signal
                }
                _lastSignalTime = DateTime.UtcNow;
            }

            return signal;
        }
    }
}