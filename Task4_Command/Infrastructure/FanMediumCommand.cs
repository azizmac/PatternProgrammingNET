using Task4_Command.Application;
using Task4_Command.Domain;

namespace Task4_Command.Infrastructure
{
    public class FanMediumCommand : ICommand
    {
        CeilingFan _fan;
        FanSpeed _prevSpeed;
        public FanMediumCommand(CeilingFan f) { _fan = f; }
        public void Execute() { _prevSpeed = _fan.Speed; _fan.SetSpeed(FanSpeed.Medium); }
        public void Undo()    => _fan.SetSpeed(_prevSpeed);
    }
}
