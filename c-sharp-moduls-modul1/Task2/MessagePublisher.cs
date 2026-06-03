namespace Task2
{
    public class MessagePublisher
    {
        public delegate void MyEventHandler(string message);
        public event MyEventHandler? MessageSent;

        public void Send(string message)
        {
            MessageSent?.Invoke(message);
        }
    }
}
