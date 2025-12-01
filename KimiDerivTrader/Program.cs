using Microsoft.Extensions.Configuration;
using Serilog;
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
        private static Signal? _activeSignal;
        private static List<Candle> _latestCandles = new();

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

            // Start early-exit monitor
            _ = Task.Run(async () => await MonitorEarlyExit());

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

            // Store latest candles for early-exit monitor
            _latestCandles = candles;

            var signal = SignalEngine.Evaluate(candles, _appSettings.SignalSettings.Symbol);
            if (signal == null) return;

            _activeSignal = signal;
            await _telegramService.SendSignalAsync(signal, _appSettings.SignalSettings.Symbol);
        }

        private static async Task MonitorEarlyExit()
        {
            while (true)
            {
                await Task.Delay(TimeSpan.FromSeconds(15));

                if (_activeSignal == null || _latestCandles.Count == 0 || _appSettings == null || _telegramService == null)
                    continue;

                var last = _latestCandles.Last();
                bool earlyExit = false;
                string reason = "";

                if (_activeSignal.Direction == PutCall.Put)
                {
                    // Check if price moves against PUT (price goes UP past barrier)
                    if (last.Close >= _activeSignal.Barrier)
                    {
                        earlyExit = true;
                        reason = $"PUT signal invalidated: Price {last.Close:F2} crossed barrier {_activeSignal.Barrier:F2}";
                    }
                }
                else if (_activeSignal.Direction == PutCall.Call)
                {
                    // Check if price moves against CALL (price goes DOWN past barrier)
                    if (last.Close <= _activeSignal.Barrier)
                    {
                        earlyExit = true;
                        reason = $"CALL signal invalidated: Price {last.Close:F2} crossed barrier {_activeSignal.Barrier:F2}";
                    }
                }

                if (earlyExit)
                {
                    Log.Warning("Early exit detected: {Reason}", reason);
                    await _telegramService.SendEarlyExitWarningAsync(reason);
                    _activeSignal = null; // Clear active signal
                }
            }
        }
    }
}