using System;

namespace FootballStats
{
    // Safe input: each method repeats until the answer is valid.
    // "static" means we call it on the class, without creating an object.
    public static class InputHelper
    {
        public static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                // null means the input stream was closed (Ctrl+Z / Ctrl+D).
                if (input == null)
                    Environment.Exit(0);
                input = input.Trim();
                if (input != "")
                    return input;
                Console.WriteLine("This field cannot be empty.");
            }
        }

        public static int ReadNumber(string message, int min, int max)
        {
            while (true)
            {
                string input = ReadText(message);
                int number;
                // TryParse returns false instead of crashing on "abc".
                if (int.TryParse(input, out number) && number >= min && number <= max)
                    return number;
                Console.WriteLine($"Enter a whole number from {min} to {max}.");
            }
        }
    }
}
