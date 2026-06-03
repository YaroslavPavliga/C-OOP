namespace Task1
{
    public delegate string TextOperation(string text);
    public class Program
    {
        public static void Main(string[] args)
        {
            string inputFile = "textPD21.txt";
            string outputFile = "resultPD21.txt";

            ProcessFile(inputFile, outputFile, GetUppercase);
            ProcessFile(inputFile, outputFile, GetCharCount);
            ProcessFile(inputFile, outputFile, GetWordCount);
        }

        public static string GetUppercase(string text)
        {
            return text.ToUpper();
        }

        public static string GetCharCount(string text)
        {
            return $"Chars: {text.Length}";
        }

        public static string GetWordCount(string text)
        {
            string[] words = text.Split(' ');
            return $"Words: {words.Length}";
        }

        public static void ProcessFile(string inputFile, string outputFile, TextOperation operation)
        {
            using (StreamReader reader = new StreamReader(inputFile))
            using (StreamWriter writer = new StreamWriter(outputFile, true))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string result = operation(line);
                    writer.WriteLine(result);
                }
            }

        }
    }
}
