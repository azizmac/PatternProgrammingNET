using System;
using System.Collections.Generic;
using Task2_Observer.Application;
using Task2_Observer.Domain;

namespace Task2_Observer.Infrastructure
{
    public class ChatUser : IObserver
    {
        public string Username { get; }
        private List<string> _inbox = new List<string>();
        private ChatRoom _room;

        public ChatUser(string username, ChatRoom room)
        {
            Username = username;
            _room = room;
        }

        public void Update(string sender, string message)
        {
            string msg = $"[{DateTime.Now:HH:mm}] {sender}: {message}";
            _inbox.Add(msg);
            Console.WriteLine($"  [{Username}] получил от {sender}: \"{message}\"");
        }

        public void Send(string message) => _room.SendMessage(Username, message);
        public void Join() => _room.Subscribe(this);
        public void Leave() => _room.Unsubscribe(this);

        public void ShowInbox()
        {
            Console.WriteLine($"\n  📬 Входящие [{Username}]: {_inbox.Count} сообщений");
            foreach (var m in _inbox) Console.WriteLine($"    {m}");
        }
    }
}
