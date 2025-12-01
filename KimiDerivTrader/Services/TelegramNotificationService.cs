using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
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

            await _botClient.SendTextMessageAsync(
                chatId: _chatId,
                text: text,
                parseMode: ParseMode.Markdown
            );
            
            System.Console.WriteLine($"SENT: {text}");
        }
    }
}