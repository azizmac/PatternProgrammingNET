namespace Task2_Observer.Application
{
    public interface IObserver
    {
        string Username { get; }
        void Update(string sender, string message);
    }
}
