using Microsoft.AspNetCore.SignalR;

namespace LearningService.Hubs;

public class LiveLessonHub : Hub
{
    public async Task SendQuestion(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveQuestion", user, message);
    }
}