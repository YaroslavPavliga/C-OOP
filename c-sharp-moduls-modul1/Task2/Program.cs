namespace Task2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string logFile = "logPD21.txt";

            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger(logFile, publisher);

            Console.WriteLine("Write 4 lines of text\n");

            for(int i = 0; i < 4; i++)
            {
                string userInput = Console.ReadLine();
                publisher.Send(userInput);
            }
        }
    }
}
