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
            Console.WriteLine("Diga o nome do homem primeiro");
            string nameM = Console.ReadLine();
            Console.WriteLine("Diga o nome da mulher agora");
            string nameW = Console.ReadLine();
            Random random = new Random();

            int strength = random.Next(1, 10);
            int fertility = random.Next(1, 10);
            Man newMan = new Man(strength, nameM);
            Woman newWoman = new Woman(nameW, fertility);

            Console.WriteLine($"Você criou um homem chamado {nameM}, e uma mulher chamada {nameW}");
            Console.WriteLine("Status dos seus humanos são:");
            Console.WriteLine($"Força do Homem: {newMan.strength}, Fertilidade da Mulher: {newWoman.fertility}");

            while (true) 
            {
                Console.WriteLine("Deseja reproduzi-los?");
                string question = Console.ReadLine();
                if(question == "sim")
                {
                    Human newHuman = Reproduction.reproduction(newMan, newWoman);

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
