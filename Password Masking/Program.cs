using System;
using System.Threading;

namespace Password_Masking
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string password = "sanbeda";
            string pass = "";
            int attempts = 0;

            while (true)
            {
                Console.Write("Enter password: ");

                ConsoleKey key;
                do
                {
                    var keyInfo = Console.ReadKey(true);
                    key = keyInfo.Key;

                    if (key == ConsoleKey.Backspace && pass.Length > 0)
                    {
                        Console.Write("\b \b");
                
                    }
                    else if (!char.IsControl(keyInfo.KeyChar))
                    {
                        Console.Write("*");
                        pass += keyInfo.KeyChar;
                    }
                } while (key != ConsoleKey.Enter);

                if (pass == password)
                {
                    Console.WriteLine("\n\nLogin Successful!");
                    break;
                }
                else
                {
                    attempts++;
                    if (attempts < 3 && attempts > 0)
                    {
                        Console.WriteLine("\n\nIncorrect Password! Try Again");
                    }
                    else if (attempts == 3)
                    {
                        Console.WriteLine("\n\nIncorrect Password!");
                        Thread.Sleep(500);
                        Console.WriteLine("You have reached the maximum number of attempts");
                        Thread.Sleep(1000);
                        Console.WriteLine("Exiting Program");
                        Console.ReadLine();
                        return;
                    }
                }
            }

            Console.ReadLine();
        }
    }
}
