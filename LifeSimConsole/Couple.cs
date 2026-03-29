using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LifeSimConsole
{
    internal class Couple
    {
        public static (Man man,Woman woman) GetRandomCouple(List<Human> humans)
        {
            Random random = new Random();
            List<Man> men = humans.OfType<Man>().ToList();
            List<Woman> women = humans.OfType<Woman>().ToList();


            if (men.Count == 0 || women.Count == 0)
            {
                Console.WriteLine("Você não tem humanos suficiente");
            }

            Man randomMan = men[random.Next(0, men.Count)];
            Woman randomWoman = women[random.Next(0, women.Count)];

            return (randomMan, randomWoman);


        }

    }
}
