using Task4_Command.Application;
using Task4_Command.Domain;

namespace Task4_Command.Infrastructure
{
    public class FanHighCommand : ICommand
    {
        CeilingFan _fan;
        FanSpeed _prevSpeed;
        public FanHighCommand(CeilingFan f) { _fan = f; }
        public void Execute() { _prevSpeed = _fan.Speed; _fan.SetSpeed(FanSpeed.High); }
        public void Undo()    => _fan.SetSpeed(_prevSpeed);
    }
}
