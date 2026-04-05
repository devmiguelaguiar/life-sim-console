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
                    Console.Clear();
                    var treeHumans = Couple.GetRandomThree(humans);
                    Human newHuman = Battle.BattleForFemale(treeHumans.man1, treeHumans.man2, treeHumans.woman, humans);

                    humans.Add(newHuman);
                    Console.WriteLine("Aqui está sua lista de humanos:");
                    foreach (Human h in humans.Where(h => h != null))
                    {
                        if (h is Man)
                        {
                            Console.WriteLine($"{h.name}(Homem)");
                        }
                        else
                        {
                            Console.WriteLine($"{h.name}(Mulher)");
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
