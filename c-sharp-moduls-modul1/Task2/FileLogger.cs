namespace Task2
{
    public class FileLogger
    {
        public string logPath;
        public FileLogger(string path, MessagePublisher publisher)
        {
            logPath = path;
            publisher.MessageSent += GetLog;
        }

        public void GetLog(string message)
        {
            using (StreamWriter writer = new StreamWriter(logPath, true))
            {
                writer.WriteLine($"[{DateTime.Now}] {message}");
            }
        }
    }
}
