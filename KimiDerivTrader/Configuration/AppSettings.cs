namespace KimiDerivTrader.Configuration
{
    public class AppSettings
    {
        public DerivSettings Deriv { get; set; } = new();
        public TelegramSettings Telegram { get; set; } = new();
        public SignalSettings SignalSettings { get; set; } = new();
    }

    public class DerivSettings
    {
        public string AppId { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string WebSocketUrl { get; set; } = string.Empty;
    }

    public class TelegramSettings
    {
        public string BotToken { get; set; } = string.Empty;
        public string PublicChannelId { get; set; } = string.Empty;
        public string PrivateChannelId { get; set; } = string.Empty;
    }

    public class SignalSettings
    {
        public string Symbol { get; set; } = string.Empty;
        public double MaxATRMultiple { get; set; }
        public double MinATRMultiple { get; set; }
        public double MinConfidence { get; set; }
        public int ThrottleMinutes { get; set; }
    }
}