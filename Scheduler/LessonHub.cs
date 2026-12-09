using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler
{
    public class LessonHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("Connected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }
        // Метод, который можно вызвать с клиента (Postman)
        public async Task Echo(string message)
        {
            await Clients.Caller.SendAsync("ReceiveMessage", message);

        }
    }
}
