using System;
using System.Threading.Tasks;
using Websocket.Client;
using Newtonsoft.Json;
using KimiDerivTrader.Models;

namespace KimiDerivTrader.Services
{
    public class DerivWebSocketService
    {
        private readonly string _wsUrl;
        private readonly string _symbol;
        private readonly Func<string, Task> _onMessageCallback;

        public DerivWebSocketService(string wsUrl, string symbol, Func<string, Task> onMessageCallback)
        {
            _wsUrl = wsUrl;
            _symbol = symbol;
            _onMessageCallback = onMessageCallback;
        }

        public async Task ConnectAndSubscribe()
        {
            using var ws = new WebsocketClient(new Uri(_wsUrl));
            ws.MessageReceived.Subscribe(async msg => 
            {
                if (msg.Text != null)
                {
                    await _onMessageCallback(msg.Text);
                }
            });
            
            await ws.Start();

            var sub = JsonConvert.SerializeObject(new
            {
                ticks_history = _symbol,
                style = "candles",
                granularity = 60,
                count = 500,
                subscribe = 1
            });
            
            ws.Send(sub);
            Console.WriteLine($"Subscribed to {_symbol}");
            await Task.Delay(-1); // run forever
        }
    }
}