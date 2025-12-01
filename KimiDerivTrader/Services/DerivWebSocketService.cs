using System;
using System.Threading.Tasks;
using Websocket.Client;
using Newtonsoft.Json;
using Serilog;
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
            var ws = new WebsocketClient(new Uri(_wsUrl))
            {
                ReconnectTimeout = TimeSpan.FromSeconds(30)
            };

            ws.ReconnectionHappened.Subscribe(info =>
            {
                Log.Warning("WebSocket reconnection happened: {Type}", info.Type);
                
                // Resubscribe after reconnection
                var sub = JsonConvert.SerializeObject(new
                {
                    ticks_history = _symbol,
                    style = "candles",
                    granularity = 60,
                    count = 500,
                    subscribe = 1
                });
                ws.Send(sub);
                Log.Information("Resubscribed to {Symbol} after reconnection", _symbol);
            });

            ws.DisconnectionHappened.Subscribe(info =>
            {
                Log.Error("WebSocket disconnected: {Type}, Reason: {Reason}", info.Type, info.CloseStatus);
            });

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
            Log.Information("Subscribed to {Symbol}", _symbol);
            
            await Task.Delay(-1); // run forever
        }
    }
}