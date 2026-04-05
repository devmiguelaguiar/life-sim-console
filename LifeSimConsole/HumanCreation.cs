using Bogus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static Bogus.DataSets.Name;

namespace LifeSimConsole
{
    internal class HumanCreation
    {
        public static List<Human> HumansCreation(int amount)
        {
            List<Human> humans = new List<Human>();
            Faker faker = new Faker();
            Random random = new Random();

            for (int i = 0; i < amount; i++)
            {
                int strength = random.Next(1,11);
                int fertility = random.Next(1, 11);
                int gene = random.Next(1, 3);
                string name;
                


                if (gene == 1)
                {
                    name = faker.Name.FirstName(Gender.Male);
                    Man man = new Man(strength, name);
                    Console.WriteLine($"Um homem chamado {name} com força {strength} foi criado");
                    man.genetics = Genetics.CreateGenetics(man);
                    Genetics.GenerateGeneticAttributes(man);
                    humans.Add(man);
                    
                }
                else
                {
                    name = faker.Name.FirstName(Gender.Female);
                    Woman woman = new Woman(name,fertility);
                    Console.WriteLine($"Uma mulher chamada {name} com fertilidade {fertility} foi criada");
                    woman.genetics = Genetics.CreateGenetics(woman);
                    Genetics.GenerateGeneticAttributes(woman);
                    humans.Add(woman);

                }


                



            }
            return humans;


        }
    }
}
