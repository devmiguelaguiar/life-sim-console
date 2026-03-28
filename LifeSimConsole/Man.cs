using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LifeSimConsole
{
    internal class Man : Human
    {
        public int strength { get; set;  }
        public int health;

        public Man(int strength, string name)
        {
            this.strength = strength;
            this.health = strength * 8;
            this.name = name;


        }
    }
}
