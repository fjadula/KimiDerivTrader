// KimiDerivTrader  –  single-file starter
// dotnet add package Telegram.Bot  Newtonsoft.Json  Websocket.Client

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Telegram.Bot;
using Newtonsoft.Json;
using Websocket.Client;

namespace KimiDerivTrader
{
    internal class Program
    {
        // ========== CONFIG – change only here ======================================
        private const string DERIV_API = "wss://ws.binaryws.com/websockets/v3?app_id=1089";
        private const string TG_TOKEN = "5612018794:AAEK-NFkKnJKWcqiJYephH8l9zQpHOWVZxw";
        private const string TG_CHAT = "-1001683823292";      // or chat_id
        private const string SYMBOL = "R_75";                // raw symbol
        // ============================================================================

        private static readonly TelegramBotClient bot = new(TG_TOKEN);
        private static readonly HttpClient http = new();

        private static async Task Main()
        {
            Console.WriteLine("V-75 Signal Bot starting…");
            await ConnectDeriv();
            Console.ReadKey();
        }

        private static async Task ConnectDeriv()
        {
            using var ws = new WebsocketClient(new Uri(DERIV_API));
            ws.MessageReceived.Subscribe(msg => OnCandle(msg.Text));
            await ws.Start();

            var sub = JsonConvert.SerializeObject(new
            {
                ticks_history = SYMBOL,
                style = "candles",
                granularity = 60,
                count = 500,
                subscribe = 1
            });
            ws.Send(sub);
            Console.WriteLine($"Subscribed to {SYMBOL}");
            await Task.Delay(-1); // run forever
        }

        private static async Task OnCandle(string json)
        {
            var msg = JsonConvert.DeserializeObject<CandleMessage>(json);
            if (msg?.Candles == null) return;

            var candles = msg.Candles.Select(c => new Candle
            {
                Time = c.Epoch,
                Close = c.Close
            }).OrderBy(x => x.Time).ToList();

            var signal = Engine.Evaluate(candles, SYMBOL);
            if (signal == null) return;

            string pretty = AssetNameCleaner.CleanAssetName(SYMBOL);
            string text = signal.Direction == PutCall.Put
                ? $"🔴 *{pretty} PUT SIGNAL* 🔴\n"
                : $"🟢 *{pretty} CALL SIGNAL* 🟢\n";

            text += $"Entry spot: {signal.EntrySpot:F1}\n" +
                    $"Barrier   : {signal.Barrier:F1}\n" +
                    $"Expiry    : 1 hour\n" +
                    $"ATR(1h)   : {signal.ATR:F1}\n" +
                    $"Confidence: {signal.Score:P0}";

            await bot.SendRequest(
                new Telegram.Bot.Requests.SendMessageRequest
                {
                    ChatId = TG_CHAT,
                    Text = text,
                    ParseMode = Telegram.Bot.Types.Enums.ParseMode.Markdown
                }
            );
            Console.WriteLine($"SENT: {text}");
        }
    }

    // ====================== RULE ENGINE ==========================================
    public enum PutCall { Put, Call }

    public static class Engine
    {
        public static Signal Evaluate(List<Candle> candles, string symbol)
        {
            var (ema20, slope) = TA.EMA20_Slope(candles, 15);
            var atr1h = TA.ATR(candles, 60, 14);
            var last = candles.Last();
            var dailyR = TA.NearestDailyResistance(candles);
            var dailyS = TA.NearestDailySupport(candles);

            bool belowEMA = last.Close < ema20;
            bool bearSlope = slope < -0.0002;
            bool nearResist = Math.Abs(last.Close - dailyR) <= 0.8 * atr1h;
            bool barrierPutOk = last.Close - dailyR <= 0 && last.Close >= dailyR - atr1h; // inside 0-1 ATR below R

            bool aboveEMA = last.Close > ema20;
            bool bullSlope = slope > 0.0002;
            bool nearSupport = Math.Abs(last.Close - dailyS) <= 0.8 * atr1h;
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

    // ====================== TA HELPERS ===========================================
    public static class TA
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
                sum += Math.Abs(agg[i].Close - agg[i - 1].Close);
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

    // ====================== DATA MODELS ==========================================
    public class Candle
    {
        public long Time;
        public double Close;
    }

    public class CandleMessage
    {
        public List<CandleData> Candles { get; set; }
    }

    public class CandleData
    {
        public long Epoch { get; set; }
        public double Close { get; set; }
    }

    public class Signal
    {
        public PutCall Direction;
        public double EntrySpot;
        public double Barrier;
        public double ATR;
        public double Score;
    }
}