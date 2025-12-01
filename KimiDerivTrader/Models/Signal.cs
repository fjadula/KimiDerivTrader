namespace KimiDerivTrader.Models
{
    public class Signal
    {
        public required PutCall Direction { get; set; }
        public required double EntrySpot { get; set; }
        public required double Barrier { get; set; }
        public required double ATR { get; set; }
        public required double Score { get; set; }
    }
}