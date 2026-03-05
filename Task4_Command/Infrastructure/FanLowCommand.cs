using Task4_Command.Application;
using Task4_Command.Domain;

namespace Task4_Command.Infrastructure
{
    public class FanLowCommand : ICommand
    {
        CeilingFan _fan;
        FanSpeed _prevSpeed;
        public FanLowCommand(CeilingFan f) { _fan = f; }
        public void Execute() { _prevSpeed = _fan.Speed; _fan.SetSpeed(FanSpeed.Low); }
        public void Undo()    => _fan.SetSpeed(_prevSpeed);
    }
}
