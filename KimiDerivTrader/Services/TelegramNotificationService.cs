using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Requests; // Add this using directive
using KimiDerivTrader.Models;

namespace KimiDerivTrader.Services
{
    public class TelegramNotificationService
    {
        private readonly TelegramBotClient _botClient;
        private readonly string _chatId;

        public TelegramNotificationService(string botToken, string chatId)
        {
            _botClient = new TelegramBotClient(botToken);
            _chatId = chatId;
        }

        public async Task SendSignalAsync(Signal signal, string symbol)
        {
            string pretty = AssetNameCleaner.CleanAssetName(symbol);
            string text = signal.Direction == PutCall.Put
                ? $"🔴 *{pretty} PUT SIGNAL* 🔴\n"
                : $"🟢 *{pretty} CALL SIGNAL* 🟢\n";

            text += $"Entry spot: {signal.EntrySpot:F1}\n" +
                    $"Barrier   : {signal.Barrier:F1}\n" +
                    $"Expiry    : 1 hour\n" +
                    $"ATR(1h)   : {signal.ATR:F1}\n" +
                    $"Confidence: {signal.Score:P0}";

            var request = new SendMessageRequest
            {
                ChatId = new Telegram.Bot.Types.ChatId(_chatId),
                Text = text,
                ParseMode = ParseMode.Markdown
            };
            await _botClient.SendRequest(request);

            System.Console.WriteLine($"SENT: {text}");
        }
    }
}