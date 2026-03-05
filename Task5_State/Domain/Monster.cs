using System;
using Task5_State.Application;

namespace Task5_State.Domain
{
    public class Monster
    {
        private IMonsterState _state;
        public string Name { get; }
        public int Health { get; set; } = 100;

        public Monster(string name, IMonsterState initialState)
        {
            Name = name;
            _state = initialState;
            Console.WriteLine($"  Монстр [{Name}] создан. Состояние: {_state.StateName}");
        }

        public void SetState(IMonsterState newState)
        {
            Console.WriteLine($"  [{Name}] {_state.StateName} → {newState.StateName}");
            _state = newState;
        }

        public string CurrentState => _state.StateName;

        public void PlayerSpotted()  { Console.Write($"  [{Name}] ИГРОК_ЗАМЕЧЕН → "); _state.HandlePlayerSpotted(this); }
        public void PlayerLost()     { Console.Write($"  [{Name}] ИГРОК_ПОТЕРЯН → "); _state.HandlePlayerLost(this); }
        public void PlayerClose()    { Console.Write($"  [{Name}] ИГРОК_БЛИЗКО → "); _state.HandlePlayerClose(this); }
        public void PlayerFar()      { Console.Write($"  [{Name}] ИГРОК_ДАЛЕКО → "); _state.HandlePlayerFar(this); }
        public void Killed()         { Console.Write($"  [{Name}] УБИТ → "); _state.HandleKilled(this); }
        public void Tick()           { Console.Write($"  [{Name}] ТИК({_state.StateName}) → "); _state.HandlePatrolTick(this); }
    }
}
