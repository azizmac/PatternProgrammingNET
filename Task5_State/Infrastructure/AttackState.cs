using System;
using Task5_State.Application;
using Task5_State.Domain;

namespace Task5_State.Infrastructure
{
    public class AttackState : IMonsterState
    {
        public string StateName => "Attack (атака)";
        public void HandlePlayerSpotted(Monster m) => Console.WriteLine("Вижу цель — атакую!");
        public void HandlePlayerLost(Monster m)    { Console.WriteLine("Цель потеряна!"); m.SetState(new PatrolState()); }
        public void HandlePlayerClose(Monster m)   => Console.WriteLine("УДАР! Бью врага!");
        public void HandlePlayerFar(Monster m)     { Console.WriteLine("Игрок убежал — преследую!"); m.SetState(new ChaseState()); }
        public void HandleKilled(Monster m)        => m.SetState(new DeadState());
        public void HandlePatrolTick(Monster m)    => Console.WriteLine("Атакую снова!");
    }
}
