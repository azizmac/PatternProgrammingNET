using Task4_Command.Application;
using Task4_Command.Domain;

namespace Task4_Command.Infrastructure
{
    public class LightOffCommand : ICommand
    {
        Light _light;
        public LightOffCommand(Light l) { _light = l; }
        public void Execute() => _light.Off();
        public void Undo()    => _light.On();
    }
}
