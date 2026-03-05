using Task4_Command.Application;
using Task4_Command.Domain;

namespace Task4_Command.Infrastructure
{
    public class LightOnCommand : ICommand
    {
        Light _light;
        public LightOnCommand(Light l) { _light = l; }
        public void Execute() => _light.On();
        public void Undo()    => _light.Off();
    }
}
