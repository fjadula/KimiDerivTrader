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
            var ema = agg.Skip(agg.Count - n).Average(x => x.Close);
            var prev = agg.Skip(agg.Count - n - 1).Take(n).Average(x => x.Close);
            return (ema, (ema - prev) / (minutes * n));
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