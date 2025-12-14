using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class HeroIsDeadException : Exception
    {
        public int FinalHealth { get; }

        public HeroIsDeadException(int finalHealth)
            : base($"Герой погиб! Здоровье стало {finalHealth}")
        {
            FinalHealth = finalHealth;
        }
    }

   


}
