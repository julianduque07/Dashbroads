using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace RealTimeDashboard.Hubs
{
    public class MetricHub : Hub
    {
        public async Task NotifyMetricsUpdated()
        {
            await Clients.All.SendAsync("UpdateDashboard");
        }
    }
}
