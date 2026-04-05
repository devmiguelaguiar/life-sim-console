using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LifeSimConsole
{
    internal class Battle
    {
        private static Random random = new Random();

        public static Human BattleForFemale(Man man1, Man man2, Woman woman, List<Human> humans)
        {
            List<Man> men = humans.OfType<Man>().ToList();

            if (men.Count < 2)
            {
                Console.WriteLine("A Batalha não pode ocorrer por falta de humanos");
            }
            else
            {
                Console.WriteLine($"{man1.name} vai batalhar com {man2.name} para se reproduzir com {woman.name}");
                while (man1.health > 0 && man2.health > 0)
                {
                    int manOneDamage = random.Next(1, 10) + man1.strength;
                    int manTwoDamage = random.Next(1, 10) + man2.strength;

                    man1.health -= manTwoDamage;
                    man2.health -= manOneDamage;


                }


                if (man1.health <= 0 && man2.health <= 0)
                {
                    Console.WriteLine("Os dois morreram em batalha e não houve reprodução");
                    humans.Remove(man1);
                    humans.Remove(man2);
                    return null;


                }
                else if (man1.health <= 0)
                {
                    Console.WriteLine($"O {man2.name} venceu e se reproduziu com {woman.name}");
                    humans.Remove(man1);
                    return Reproduction.reproduction(man2, woman);
                }
                else if (man2.health <= 0)
                {
                    Console.WriteLine($"O {man1.name} venceu e se reproduziu com {woman.name}");
                    humans.Remove(man2);
                    return Reproduction.reproduction(man1, woman);
                }
            }
            return null;




        }
    }
}
