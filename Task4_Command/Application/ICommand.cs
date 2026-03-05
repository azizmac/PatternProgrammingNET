namespace Task4_Command.Application
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}
