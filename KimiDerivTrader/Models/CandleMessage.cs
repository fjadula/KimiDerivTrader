using System.Collections.Generic;

namespace KimiDerivTrader.Models
{
    public class CandleMessage
    {
        public List<CandleData> Candles { get; set; } = new();
    }
}