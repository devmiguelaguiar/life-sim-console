using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LifeSimConsole
{
    internal class Genetics
    {
        public static Random random = new Random();
        public static string CreateGenetics(Human human)
        {

            string[] fertility = { "ff", "FF", "Ff" };
            string[] health = { "vv", "VV", "Vv" };
            string[] speed = { "aa", "AA", "Aa" };
            string[] intellect = { "ii","II","Ii"};
            string[] strength = { "bb", "BB", "Bb" };

            string genetics = "";

            genetics = (health[random.Next(health.Length)]) + (speed[random.Next(speed.Length)]) + (intellect[random.Next(intellect.Length)]);

            if(human is Man)
            {
                genetics += strength[random.Next(strength.Length)];
            }
            else
            {
                genetics += fertility[random.Next(strength.Length)];
            }

            Console.WriteLine($"O Codigo Genetico do humano {human.name} é {genetics}");

            return genetics;

        }
        public static string InheritGenetics(Man dad, Woman mom, Human son)
        {
            string geneticsDad = dad.genetics;
            string geneticsMom = mom.genetics;
            string genetics = "";
            string lastgeneDad = geneticsDad.Substring(geneticsDad.Length - 2);
            string lastgeneMom = geneticsMom.Substring(geneticsMom.Length - 2);

            for (int i = 0; i < geneticsDad.Length-2; i += 2) 
            {
                char geneFromDad = geneticsDad[i + random.Next(2)];
                char geneFromMom = geneticsMom[i + random.Next(2)];
                if(char.IsLower(geneFromDad) && char.IsUpper(geneFromMom))
                {
                    char temp = geneFromDad;
                    geneFromDad = geneFromMom;
                    geneFromMom = temp;
                }
                genetics += geneFromDad;
                genetics += geneFromMom;
            }
            if(son is Man)
            {
                genetics += lastgeneDad;
            }
            else
            {
                genetics += lastgeneMom;
            }
            Console.WriteLine($"O Codigo genetico do humano é: {genetics}");

            return genetics;
        }
        public static void GenerateGeneticAttributes(Human human) 
        {
            var genetics = human.genetics;

            if (genetics.Contains("VV"))
            {
                human.health =  random.Next(1,100);
            }
            else if (genetics.Contains("Vv"))
            {
                human.health = random.Next(1,50);
            }
            else
            {
                human.health = random.Next(1,25);
            }

            human.intellect = GeneticAtributes(genetics, "I", "i");
            human.speed = GeneticAtributes(genetics, "A", "a");

            if(human is Man man)
            {
                man.strength = GeneticAtributes(genetics, "B", "b");
                Console.WriteLine($"Força:{man.strength}");
            }
            else if(human is Woman woman)
            {
                woman.fertility = GeneticAtributes(genetics, "F", "f");
                Console.WriteLine($"Fertilidade:{woman.fertility}");
            }

            Console.WriteLine(human.health);
            Console.WriteLine(human.speed);
            Console.WriteLine(human.intellect);








        }
        public static int GeneticAtributes(string genetics, string dominant, string recessive) 
        {
            if (genetics.Contains(dominant + dominant))
            {
                return random.Next(1,11);
            }
            else if (genetics.Contains(dominant + recessive))
            {
                return random.Next(1,6);
            }
            else
            {
                return random.Next(1, 3);
            }

        }



    }
}
