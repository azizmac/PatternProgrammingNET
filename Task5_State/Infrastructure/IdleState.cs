using System;
using Task5_State.Application;
using Task5_State.Domain;

namespace Task5_State.Infrastructure
{
    public class IdleState : IMonsterState
    {
        public string StateName => "Idle (ожидание)";
        public void HandlePlayerSpotted(Monster m) { Console.WriteLine("Замечен игрок!"); m.SetState(new ChaseState()); }
        public void HandlePlayerLost(Monster m)    => Console.WriteLine("Игрок и так не найден");
        public void HandlePlayerClose(Monster m)   { Console.WriteLine("Игрок слишком близко!"); m.SetState(new AttackState()); }
        public void HandlePlayerFar(Monster m)     => Console.WriteLine("Начинаю патрулировать"); // можно → Patrol
        public void HandleKilled(Monster m)        => m.SetState(new DeadState());
        public void HandlePatrolTick(Monster m)    { Console.WriteLine("Стою на месте..."); m.SetState(new PatrolState()); }
    }
}
