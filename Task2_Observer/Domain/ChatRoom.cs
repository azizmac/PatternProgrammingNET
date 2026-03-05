using System;
using System.Collections.Generic;
using Task2_Observer.Application;

namespace Task2_Observer.Domain
{
    public class ChatRoom : ISubject
    {
        public string RoomName { get; }
        private List<IObserver> _subscribers = new List<IObserver>();
        private List<string> _history = new List<string>();

        public ChatRoom(string name) { RoomName = name; }

        public void Subscribe(IObserver observer)
        {
            if (!_subscribers.Contains(observer))
            {
                _subscribers.Add(observer);
                Console.WriteLine($"  [{observer.Username}] вошёл в чат «{RoomName}»");
                NotifyAll("СИСТЕМА", $"{observer.Username} присоединился к чату");
            }
        }

        public void Unsubscribe(IObserver observer)
        {
            _subscribers.Remove(observer);
            Console.WriteLine($"  [{observer.Username}] покинул чат «{RoomName}»");
            NotifyAll("СИСТЕМА", $"{observer.Username} покинул чат");
        }

        public void NotifyAll(string sender, string message)
        {
            string formatted = $"[{DateTime.Now:HH:mm}] {sender}: {message}";
            _history.Add(formatted);
            foreach (var sub in _subscribers)
            {
                if (sub.Username != sender) // не слать самому себе
                    sub.Update(sender, message);
            }
        }

        public void SendMessage(string senderName, string message)
        {
            Console.WriteLine($"\n  {senderName} отправляет: \"{message}\"");
            NotifyAll(senderName, message);
        }

        public void ShowHistory()
        {
            Console.WriteLine($"\n  История чата «{RoomName}»:");
            foreach (var msg in _history)
                Console.WriteLine($"    {msg}");
        }
    }
}
