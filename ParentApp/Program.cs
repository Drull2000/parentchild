using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("1 - Wait child");
        Console.WriteLine("2 - Kill child");
        Console.WriteLine("3 - Calc args");
        Console.WriteLine("4 - Search word");

        var choice = Console.ReadLine();

        Process p = new Process();
        p.StartInfo.FileName = "ChildApp.exe";

        switch (choice)
        {
            case "1":
                p.Start();
                p.WaitForExit();
                Console.WriteLine("Exit code: " + p.ExitCode);
                break;

            case "2":
                p.Start();
                Console.WriteLine("Press key to kill...");
                Console.ReadKey();
                p.Kill();
                Console.WriteLine("Killed");
                break;

            case "3":
                p.StartInfo.Arguments = "7 3 +";
                p.Start();
                p.WaitForExit();
                break;

            case "4":
                p.StartInfo.Arguments = "test.txt bicycle";
                p.Start();
                p.WaitForExit();
                break;
        }
    }
}
