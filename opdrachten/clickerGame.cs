  using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace main
{
    internal class clickerGame
    {
        int counter;
        int tries;
        bool endProgram = false;
        public void Start()
        {
            Console.WriteLine("type 'start' to start the clicker game");
            string start = Console.ReadLine().ToLower();

            while (start != "start")
            {
                Console.WriteLine("funny are we? now please type start");
                start = Console.ReadLine().ToLower();
                
                if (endProgram) {
                    break;
                }
            }

            if (start == "start")
            {
                for (int i = 3; i >= 1; i--)
                {
                    Console.WriteLine($"starting in {i}");
                    Thread.Sleep(1000);
                }
                Console.WriteLine("START!!");
                DateTime endTime = DateTime.Now.AddSeconds(5);

                while (DateTime.Now < endTime)
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo key = Console.ReadKey(true);

                        if (key.Key == ConsoleKey.Spacebar)
                        {
                            counter++;

                            Console.WriteLine($"Pressed {counter} times");
                        }
                    }

                }
                if (counter < 20)
                {
                    Console.WriteLine($"game is over your score: {counter}. a bit low try harder next time");
                }
                else if (counter > 20 && counter <= 50)
                {
                    Console.WriteLine($"game is over your score: {counter}. great job");
                }
                else if (counter > 50)
                {
                    Console.WriteLine($"game is over your score: {counter}. HOLY you are a gamer aren't you? ");
                }
                Thread.Sleep(3000);
            }
        }
    }
}
