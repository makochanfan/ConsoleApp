using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class NotEnoughMoneyException : Exception
    {
        public decimal Balance { get; }
        public decimal Required { get; }

        public NotEnoughMoneyException(decimal balance, decimal required)
            : base($"Недостаточно средств! Баланс: {balance}, нужно: {required}")
        {
            Balance = balance;
            Required = required;
        }
    }

    class WrongPinException : Exception
    {
        public int AttemptsLeft { get; }

        public WrongPinException(int attemptsLeft)
            : base($"Неверный PIN! Осталось попыток: {attemptsLeft}")
        {
            AttemptsLeft = attemptsLeft;
        }
    }
}