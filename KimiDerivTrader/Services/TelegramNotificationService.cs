using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using KimiDerivTrader.Models;

namespace KimiDerivTrader.Services
{
    public class TelegramNotificationService
    {
        private readonly TelegramBotClient _bot;
        private readonly string _channelId;

        public TelegramNotificationService(string botToken, string channelId)
        {
            _bot = new TelegramBotClient(botToken);
            _channelId = channelId;
        }

        public async Task SendSignalAsync(Signal signal, string symbol)
        {
            var msg = $"🔔 **{signal.Direction.ToString().ToUpper()} Signal**\n" +
                      $"Symbol: {symbol}\n" +
                      $"Entry: {signal.EntrySpot:F2}\n" +
                      $"Barrier: {signal.Barrier:F2}\n" +
                      $"ATR: {signal.ATR:F4}\n" +
                      $"Score: {signal.Score:P0}";

            var request = new Telegram.Bot.Requests.SendMessageRequest
            {
                ChatId = new ChatId(_channelId),
                Text = msg,
                ParseMode = ParseMode.Markdown
            };

            await _bot.SendRequest(request);
        }

        public async Task SendEarlyExitWarningAsync(string reason)
        {
            var msg = $"⚠️ **EARLY EXIT WARNING**\n{reason}";

            var request = new Telegram.Bot.Requests.SendMessageRequest
            {
                ChatId = new ChatId(_channelId),
                Text = msg,
                ParseMode = ParseMode.Markdown
            };

            await _bot.SendRequest(request);
        }
    }
}