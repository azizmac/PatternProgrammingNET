using Task5_State.Domain;

namespace Task5_State.Application
{
    public interface IMonsterState
    {
        void HandlePlayerSpotted(Monster monster);
        void HandlePlayerLost(Monster monster);
        void HandlePlayerClose(Monster monster);
        void HandlePlayerFar(Monster monster);
        void HandleKilled(Monster monster);
        void HandlePatrolTick(Monster monster);
        string StateName { get; }
    }
}
