using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{

    class ProductOutOfStockException : Exception
    {
        public string ProductName { get; }
        public int AvailableQuantity { get; }

        public ProductOutOfStockException(string productName, int availableQuantity)
            : base($"Товар \"{productName}\" закончился! Осталось: {availableQuantity}")
        {
            ProductName = productName;
            AvailableQuantity = availableQuantity;
        }
    }

    

}