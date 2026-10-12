using Microsoft.AspNetCore.SignalR;

namespace learning_signalir.Hubs;

public class ChatHub: Hub
{
    public async Task RegisterUser(string username)
    {
        Context.Items["UserName"] = username;

        await Groups.AddToGroupAsync(Context.ConnectionId, username);
        Console.WriteLine($"{username} has been added by connteion ID: {Context.ConnectionId}");

        await Clients.Caller.SendAsync("ReceiveMessage", "System", $"User: {username} is registerd successfully.");
    }

    public async Task SendMessage(string receiver, string message)
    {
        var sender = Context.Items["UserName"]?.ToString();

        if(sender == null)
        {
            await Clients.Caller.SendAsync("ReceiveMessage", "System", $"you must register user before sending message.");
            return;
        }

        Console.WriteLine($"Sender: {sender} | Receiver: {receiver} | Message: {message}");
        await Clients.Group(receiver).SendAsync("ReceiveMessage", sender, message);
    }
}