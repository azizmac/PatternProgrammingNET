// ЗАДАНИЕ 2: Паттерн Observer — чат

using System;
using Task2_Observer.Domain;
using Task2_Observer.Infrastructure;

namespace Task2_Observer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Паттерн OBSERVER: чат\n");

            var room = new ChatRoom("Общий");

            var alice = new ChatUser("Алиса", room);
            var bob = new ChatUser("Боб", room);
            var charlie = new ChatUser("Чарли", room);
            var bot = new ChatBot("HelpBot", room);

            bot.Join();
            alice.Join();
            bob.Join();

            Console.WriteLine("\nОбщение в чате:");
            alice.Send("Привет всем!");
            bob.Send("Привет, Алиса!");
            alice.Send("Помощь"); // бот ответит

            Console.WriteLine("\nЧарли присоединяется к чату");
            charlie.Join();
            charlie.Send("Всем привет, я новенький!");

            Console.WriteLine("\nБоб покидает чат");
            bob.Leave();
            alice.Send("Боб, ты здесь?");

            alice.ShowInbox();
            room.ShowHistory();
        }
    }
}
