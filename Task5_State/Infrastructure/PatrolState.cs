using System;
using Task5_State.Application;
using Task5_State.Domain;

namespace Task5_State.Infrastructure
{
    public class PatrolState : IMonsterState
    {
        public string StateName => "Patrol (патруль)";
        public void HandlePlayerSpotted(Monster m) { Console.WriteLine("Вижу игрока! Преследую!"); m.SetState(new ChaseState()); }
        public void HandlePlayerLost(Monster m)    => Console.WriteLine("Игрок не найден, продолжаю патруль");
        public void HandlePlayerClose(Monster m)   { Console.WriteLine("Игрок рядом — атакую!"); m.SetState(new AttackState()); }
        public void HandlePlayerFar(Monster m)     => Console.WriteLine("Патрулирую территорию...");
        public void HandleKilled(Monster m)        => m.SetState(new DeadState());
        public void HandlePatrolTick(Monster m)    => Console.WriteLine("Шагаю по маршруту...");
    }
}
