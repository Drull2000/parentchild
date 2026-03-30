using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 3)
        {
            int a = int.Parse(args[0]);
            int b = int.Parse(args[1]);
            string op = args[2];

            int result = op switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => a / b,
                _ => 0
            };

            Console.WriteLine($"Result: {result}");
        }
        else if (args.Length == 2)
        {
            string path = args[0];
            string word = args[1];

            if (File.Exists(path))
            {
                string text = File.ReadAllText(path);
                int count = text.Split(word).Length - 1;
                Console.WriteLine($"Count: {count}");
            }
            else
            {
                Console.WriteLine("File not found");
            }
        }
        else
        {
            Console.WriteLine("Child process running...");
        }
    }
}
