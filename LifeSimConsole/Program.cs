using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LifeSimConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Human> humans = new List<Human>();
            Console.WriteLine("Quantos humanos você quer?");
            int amount = Convert.ToInt32(Console.ReadLine());
            humans = HumanCreation.HumansCreation(amount);
            var couple = Couple.GetRandomCouple(humans);
            var treeHumans = Couple.GetRandomThree(humans);
            Console.WriteLine("Esses são os seus humanos:");


            foreach (Human human in humans) 
            {
                Console.WriteLine(human.name);
            }



            while (true) 
            {
                Console.WriteLine("Deseja reproduzi-los?");
                string question = Console.ReadLine();
                if(question == "sim")
                {
                    Human newHuman = Battle.BattleForFemale(treeHumans.man1, treeHumans.man2, treeHumans.woman, humans);

                    humans.Add(newHuman);
                    Console.WriteLine("Aqui está sua lista de humanos:");
                    foreach (Human h in humans)
                    {
                        if (h is Man)
                        {
                            Console.WriteLine($"O nome dele é {h.name}, e ele é um homem");
                        }
                        else
                        {
                            Console.WriteLine($"O nome dela é {h.name}, e ela é uma mulher");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Usuario escolheu não reproduzir");
                }


            }



        }
    }
}
