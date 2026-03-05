using System;
using System.Collections.Generic;
using Task2_Observer.Application;
using Task2_Observer.Domain;

namespace Task2_Observer.Infrastructure
{
    public class ChatBot : IObserver
    {
        public string Username { get; }
        private ChatRoom _room;
        private Dictionary<string, string> _responses;

        public ChatBot(string name, ChatRoom room)
        {
            Username = name;
            _room = room;
            _responses = new Dictionary<string, string>
            {
                { "привет", "Привет! Я бот, чем могу помочь?" },
                { "помощь", "Доступные команды: привет, время, помощь" },
                { "время", $"Текущее время: {DateTime.Now:HH:mm}" }
            };
        }

        public void Update(string sender, string message)
        {
            string lower = message.ToLower();
            foreach (var kv in _responses)
            {
                if (lower.Contains(kv.Key))
                {
                    Console.WriteLine($"  [{Username}] автоответ на \"{kv.Key}\"");
                    _room.SendMessage(Username, kv.Value);
                    return;
                }
            }
        }

        public void Join() => _room.Subscribe(this);
    }
}
