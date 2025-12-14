using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class Game
    {
        private int health = 100;

        public void TakeDamage(int damage)
        {
            health -= damage;
            if (health <= 0)
            {
                throw new HeroIsDeadException(health);
            }
            Console.WriteLine($"Получено урона: {damage}. Здоровье: {health}");
        }

        public void RunDemo()
        {
            Console.WriteLine("\nЗАДАНИЕ 4\n");
            Console.WriteLine($"Здоровье: {health}");

            try
            {
                Console.WriteLine("Получаем урон: 150");
                TakeDamage(150);
            }
            catch (HeroIsDeadException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
