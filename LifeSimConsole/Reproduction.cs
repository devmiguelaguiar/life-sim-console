using Bogus;
using Bogus.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Bogus.DataSets.Name;


namespace LifeSimConsole
{
    internal class Reproduction
    {

        public static Human reproduction(Man m, Woman w) 
        {

            Faker faker = new Faker("pt_BR");
            
            Random rnd = new Random();
            int gene = rnd.Next(1,3);

            if (gene == 1) 
            {
                string name = faker.Name.FirstName(Gender.Male);
                Man son = new Man(m.strength,name);
                Console.WriteLine($"nasceu um garoto chamado:{son.name}");
                son.genetics = Genetics.InheritGenetics(m, w,son);
                Genetics.GenerateGeneticAttributes(son);
                return son;
            }
            else
            {
                string name = faker.Name.FirstName(Gender.Female);
                Woman son = new Woman(name,w.fertility);
                Console.WriteLine($"nasceu uma garota chamada:{son.name}");
                son.genetics = Genetics.InheritGenetics(m, w,son);
                Genetics.GenerateGeneticAttributes(son);
                return son;
            }






        }
    }
}
