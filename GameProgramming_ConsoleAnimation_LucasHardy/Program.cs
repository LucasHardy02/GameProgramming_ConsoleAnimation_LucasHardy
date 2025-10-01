using System;
using System.Threading;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProgramming_ConsoleAnimation_LucasHardy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine("       ");

           while (true)
            {


                for (int x = 7, y = 0; x < 30; x++)
                {
                    Console.CursorVisible = false;
                    Console.SetCursorPosition(x, y);
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.Write(" ");

                    if (x >= 7)
                    {
                        Console.SetCursorPosition(x - 7, y);
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.Write(" ");

                    }

                    Thread.Sleep(100);

                }

                for (int x = 23, y = 0; x > 0; x--)
                {
                    Console.CursorVisible = false;
                    Console.SetCursorPosition(x, y);
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.Write(" ");

                    if (x <= 23)
                    {
                        Console.SetCursorPosition(x + 7, y);
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.Write(" ");

                    }

                    Thread.Sleep(100);
                }
            }
            

            Console.ReadKey();
        }
    }
}
