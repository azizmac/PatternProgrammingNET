using System;
using Task5_State.Application;
using Task5_State.Domain;

namespace Task5_State.Infrastructure
{
    public class DeadState : IMonsterState
    {
        public string StateName => "Dead (мёртв)";
        public void HandlePlayerSpotted(Monster m) => Console.WriteLine("...");
        public void HandlePlayerLost(Monster m)    => Console.WriteLine("...");
        public void HandlePlayerClose(Monster m)   => Console.WriteLine("...");
        public void HandlePlayerFar(Monster m)     => Console.WriteLine("...");
        public void HandleKilled(Monster m)        => Console.WriteLine("Уже мёртв");
        public void HandlePatrolTick(Monster m)    => Console.WriteLine("Мёртв");
    }
}
