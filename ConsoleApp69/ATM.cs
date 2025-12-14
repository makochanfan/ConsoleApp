using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class ATM
    {
        private decimal balance = 500;
        private int correctPin = 1234;
        private int attemptsLeft = 3;
        private bool isBlocked = false;

        public void Withdraw(decimal amount)
        {
            if (amount > balance)
            {
                throw new NotEnoughMoneyException(balance, amount);
            }
            balance -= amount;
            Console.WriteLine($"Снято {amount}. Новый баланс: {balance}");
        }

        public void EnterPin(int pin)
        {
            if (isBlocked)
            {
                Console.WriteLine("Карта заблокирована!");
                return;
            }

            if (pin == correctPin)
            {
                Console.WriteLine("PIN верный!");
                attemptsLeft = 3;
                return;
            }

            attemptsLeft--;
            if (attemptsLeft > 0)
            {
                throw new WrongPinException(attemptsLeft);
            }
            else
            {
                isBlocked = true;
                Console.WriteLine("Карта заблокирована!");
            }
        }

        public void RunDemo()
        {
            Console.WriteLine("\nЗАДАНИЕ 1\n");
            Console.WriteLine($"Баланс: {balance}");

            try
            {
                Console.WriteLine("Снимаем 1000...");
                Withdraw(1000);
            }
            catch (NotEnoughMoneyException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Ввод PIN: 0000");
                EnterPin(0000);
            }
            catch (WrongPinException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Ввод PIN: 1111");
                EnterPin(1111);
            }
            catch (WrongPinException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Ввод PIN: 9999");
                EnterPin(9999);
            }
            catch (WrongPinException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
