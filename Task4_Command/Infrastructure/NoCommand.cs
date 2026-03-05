using Task4_Command.Application;

namespace Task4_Command.Infrastructure
{
    public class NoCommand : ICommand
    {
        public void Execute() { }
        public void Undo()    { }
    }
}
