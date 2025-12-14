using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class Store
    {
        private int iphoneStock = 0;

        public void Buy(string productName, int quantity)
        {
            if (productName == "iPhone" && quantity > iphoneStock)
            {
                throw new ProductOutOfStockException(productName, iphoneStock);
            }
            Console.WriteLine($"Куплено {quantity} шт. товара \"{productName}\"");
        }

        public void RunDemo()
        {
            Console.WriteLine("\nЗАДАНИЕ 2\n");
            try
            {
                Console.WriteLine("Покупаем iPhone — 2 шт.");
                Buy("iPhone", 2);
            }
            catch (ProductOutOfStockException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
