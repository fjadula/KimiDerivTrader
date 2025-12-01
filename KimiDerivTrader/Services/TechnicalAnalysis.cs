using System.Collections.Generic;
using System.Linq;
using KimiDerivTrader.Models;

namespace KimiDerivTrader.Services
{
    public static class TechnicalAnalysis
    {
        public static (double value, double slope) EMA20_Slope(List<Candle> c, int minutes)
        {
            int n = 20;
            var agg = Aggregate(c, minutes);
            
            // Calculate real EMA (not SMA)
            var ema = CalculateEMA(agg.Select(x => x.Close).ToList(), n);
            var emaValues = ema.TakeLast(2).ToList();
            
            if (emaValues.Count < 2)
                return (0, 0);
            
            double currentEMA = emaValues[1];
            double previousEMA = emaValues[0];
            
            return (currentEMA, (currentEMA - previousEMA) / (minutes * n));
        }

        private static List<double> CalculateEMA(List<double> prices, int period)
        {
            if (prices.Count < period)
                return new List<double>();

            var ema = new List<double>();
            double multiplier = 2.0 / (period + 1);
            
            // First EMA value is SMA
            double sma = prices.Take(period).Average();
            ema.Add(sma);
            
            // Calculate EMA for remaining values
            for (int i = period; i < prices.Count; i++)
            {
                double currentEMA = (prices[i] - ema.Last()) * multiplier + ema.Last();
                ema.Add(currentEMA);
            }
            
            return ema;
        }

        public static double ATR(List<Candle> c, int minutes, int period)
        {
            var agg = Aggregate(c, minutes);
            double sum = 0;
            for (int i = agg.Count - period; i < agg.Count; i++)
                sum += System.Math.Abs(agg[i].Close - agg[i - 1].Close);
            return sum / period;
        }

        public static double NearestDailyResistance(List<Candle> c)
        {
            var agg = Aggregate(c, 240); // 4-h high as proxy
            return agg.Max(x => x.Close);
        }

        public static double NearestDailySupport(List<Candle> c)
        {
            var agg = Aggregate(c, 240);
            return agg.Min(x => x.Close);
        }

        private static List<Candle> Aggregate(List<Candle> src, int minutes)
        {
            long seg = minutes * 60;
            return src.GroupBy(x => x.Time / seg * seg)
                      .Select(g => new Candle { Time = g.Key, Close = g.Last().Close })
                      .ToList();
        }
    }
}