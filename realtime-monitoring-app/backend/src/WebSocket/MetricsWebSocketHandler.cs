using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace RealtimeMonitoringApp.WebSocket
{
    public class MetricsWebSocketHandler : Hub
    {
        private readonly IHubContext<MetricsWebSocketHandler> _hubContext;

        public MetricsWebSocketHandler(IHubContext<MetricsWebSocketHandler> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendMetricsUpdate(string cpuUsage, string ramUsage)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveMetricsUpdate", cpuUsage, ramUsage);
        }
    }
}