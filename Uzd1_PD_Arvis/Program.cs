
namespace Uzd1_PD_Arvis
{
    class Program
    {
        static void Main()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "log.txt");
            string outPath = Path.Combine(AppContext.BaseDirectory, "errors.txt");

            if (!File.Exists(path))
            {
                Console.WriteLine($"Fails {path} nav atrasts.");
                return;
            }

            string[] lines = File.ReadAllLines(path);

            int infoCount = 0;
            int warningCount = 0;
            int errorCount = 0;

            string longestMessage = "";
            List<string> errorLines = new List<string>();
            Dictionary<string, int> messageCounts = new Dictionary<string, int>();

            int LineCount = 0;

            //Atrod info, warning, error skaitu, un atrod garāko ziņu
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                LineCount++;

                string[] parts = line.Split(':', 2);
                if (parts.Length < 2) continue;

                string trimmed = parts[0].Trim();
                string message = parts[1].Trim();

                switch (trimmed)
                {
                    case "INFO":
                        infoCount++;
                        break;

                    case "WARNING":
                        warningCount++;
                        break;

                    case "ERROR":
                        errorCount++;
                        errorLines.Add(line);
                        break;
                }

                if (message.Length > longestMessage.Length) longestMessage = message;
                if (messageCounts.ContainsKey(message)) messageCounts[message]++;
                else messageCounts[message] = 1;
            }

            Console.WriteLine($"Rindu: skaits {LineCount}");
            Console.WriteLine($"INFO: skaits {infoCount}");
            Console.WriteLine($"WARNING: skaits {warningCount}");
            Console.WriteLine($"ERROR: skaits {errorCount}");
            Console.WriteLine($"Garākā: ziņa  {longestMessage}");

            // Atrod un izvada visbiežāk sastopamo ziņojumu.
            if (messageCounts.Count > 0)
            {
                string mostCommonMessage = "";
                int highestCount = 0;

                foreach (KeyValuePair<string, int> item in messageCounts)
                {
                    if (item.Value > highestCount)
                    {
                        mostCommonMessage = item.Key;
                        highestCount = item.Value;
                    }
                }

                Console.WriteLine($"Biežākais ziņojums: {mostCommonMessage} ({highestCount} reizes)");
            }
            else
            {
                Console.WriteLine("Nav Ziņu");
            }

            File.WriteAllLines(outPath, errorLines);
        }
    }
}