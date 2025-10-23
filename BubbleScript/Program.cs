using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BubbleScript
{
    public static class Program
    {
        static void Main()
        {
            Console.WriteLine("BubbleScript Programming Language started. Type \"help\" to get the commands. - Version 1.0");
            while (true)
            {
                Console.Write("BubbleScript> ");
                string input = Console.ReadLine();
                string[] command = input.Split(' ');
                if (command.Length > 0)
                {
                    if (command[0] == "exit")
                    {
                        Environment.Exit(0);
                    }
                    else if (command[0] == "help")
                    {
                        Console.WriteLine("Available commands:");
                        BarLib2.HelpKit.ShowCommand("help", "Shows this menu.");
                        BarLib2.HelpKit.ShowCommand("beep", "Beeps with default C# duartion.");
                        BarLib2.HelpKit.ShowCommand("cursebeep", "Makes a Curse Beep (No time argument, then does 100 milisecond curse beep)");
                        BarLib2.HelpKit.ShowCommand("exit", "Exits BubbleScript.");
                        BarLib2.HelpKit.ShowCommand("clear/cls", "Clears the console.");
                        BarLib2.HelpKit.ShowCommand("print/echo", "Prints whatever is after");
                    }
                    else if (command[0] == "beep")
                    {
                        Console.Beep();
                    }
                    else if (command[0] == "cursebeep")
                    {
                        if (command.Length > 1 && int.TryParse(command[1], out int duration))
                        {
                            Console.Beep(1000, duration);
                        }
                        else
                        {
                            Console.Beep(1000, 100);
                        }
                    }
                    else if (command[0] == "clear" || command[0] == "cls")
                    {
                        Console.Clear();
                    }
                    else if (command[0] == "print" || command[0] == "echo")
                    {
                        string output = string.Join(" ", command.Skip(1));
                        if (command.Length > 1)
                        {   
                            Console.WriteLine(output);
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Input can't be empty!");
                            Console.ResetColor();
                        }
                    }
                    // SECTION: Else what? -- DESCRIPTION AT THE NEXT COMMENT -- MUST BE AT END OF THIS LOOP FOR NO CONFUSION
                    /*
                     * Well, you have a REPL.
                     * And you wan't something like this to run if the result is invalid (not in command list):
                     * Console.WriteLine("Invalid command!");
                     * Well, to do this, you need this:
                     * else {
                     *  Console.WriteLine("Invalid command!");
                     * }
                     */
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid command!");
                        Console.ResetColor();
                    }
                }
            }
        }
    }
}
