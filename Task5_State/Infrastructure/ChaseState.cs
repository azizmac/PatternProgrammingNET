using System;
using Task5_State.Application;
using Task5_State.Domain;

namespace Task5_State.Infrastructure
{
    public class ChaseState : IMonsterState
    {
        public string StateName => "Chase (преследование)";
        public void HandlePlayerSpotted(Monster m) => Console.WriteLine("Продолжаю преследование!");
        public void HandlePlayerLost(Monster m)    { Console.WriteLine("Потерял игрока, возвращаюсь к патрулю"); m.SetState(new PatrolState()); }
        public void HandlePlayerClose(Monster m)   { Console.WriteLine("Догнал! Атакую!"); m.SetState(new AttackState()); }
        public void HandlePlayerFar(Monster m)     => Console.WriteLine("Игрок убегает, продолжаю бежать...");
        public void HandleKilled(Monster m)        => m.SetState(new DeadState());
        public void HandlePatrolTick(Monster m)    => Console.WriteLine("Бегу за игроком...");
    }
}
