namespace Task2_Observer.Application
{
    public interface ISubject
    {
        void Subscribe(IObserver observer);
        void Unsubscribe(IObserver observer);
        void NotifyAll(string sender, string message);
    }
}
