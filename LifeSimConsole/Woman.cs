using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LifeSimConsole
{
    internal class Woman : Human
    {
        public int fertility {  get; set; }
        public int health;

        public Woman(string name, int fertility)
        {
            this.name = name;
            this.fertility = fertility;
            this.health = fertility * 2;
        }

    }
}
