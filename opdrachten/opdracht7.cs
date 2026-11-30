using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace main
{
    public class opdracht7
    {
        public void Start()
        {
            int damageChoice;

            Console.WriteLine("how much damage you want to deal and repeat. The boss has 100HP (choose 20 or lower)");
            int.TryParse(Console.ReadLine(), out damageChoice);

            while (damageChoice > 20 || damageChoice <= 0)
            {
                Console.WriteLine("please put a input equal or lower then 20. Or higher then 0 ");
                int.TryParse(Console.ReadLine(), out damageChoice);
            }

            int bossHp = 100;

            while (bossHp > 0)
            {
                bossHp -= damageChoice;

                if (bossHp < 0)
                {
                    bossHp = 0;
                }

                Console.WriteLine($"the boss has {bossHp}Hp left");

                if (bossHp <= 0)
                {
                    Console.WriteLine("the boss has 0 Hp left. You won");
                }
            }
        }
    }
}