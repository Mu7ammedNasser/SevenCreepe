using Microsoft.AspNetCore.SignalR;

namespace SevenCrepee.Presentaion.Hubs
{
    public class OrderHub : Hub
    {
        // This Hub can be used to notify the admin dashboard about new orders.
        // No explicit methods needed here if we only push from server to clients.
    }
}
