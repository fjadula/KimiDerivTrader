using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;
using Serilog;
using Serilog.Events;
using Newtonsoft.Json;
using KimiDerivTrader.Configuration;
using KimiDerivTrader.Models;
using KimiDerivTrader.Services;

namespace KimiDerivTrader
{
    internal class Program
    {
        private static IConfigurationRoot? _config;
        private static AppSettings? _appSettings;
        private static TelegramNotificationService? _telegramService;

        private static async Task Main()
        {
            _config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _appSettings = new AppSettings();
            _config.Bind(_appSettings);

            Console.WriteLine("V-75 Signal Bot starting…");
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File("logs/signals-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            _telegramService = new TelegramNotificationService(
                _appSettings.Telegram.BotToken,
                _appSettings.Telegram.PublicChannelId
            );

            await ConnectDeriv();
        }

        private static async Task ConnectDeriv()
        {
            if (_appSettings == null)
            {
                Log.Error("AppSettings not initialized");
                return;
            }

            var derivService = new DerivWebSocketService(
                _appSettings.Deriv.WebSocketUrl,
                _appSettings.SignalSettings.Symbol,
                OnCandle
            );

            await derivService.ConnectAndSubscribe();
        }

        private static async Task OnCandle(string json)
        {
            if (_appSettings == null || _telegramService == null) return;

            var msg = JsonConvert.DeserializeObject<CandleMessage>(json);
            if (msg?.Candles == null) return;

            var candles = msg.Candles.Select(c => new Candle
            {
                Time = c.Epoch,
                Close = c.Close
            }).OrderBy(x => x.Time).ToList();

            var signal = SignalEngine.Evaluate(candles, _appSettings.SignalSettings.Symbol);
            if (signal == null) return;

            await _telegramService.SendSignalAsync(signal, _appSettings.SignalSettings.Symbol);
        }
    }
}