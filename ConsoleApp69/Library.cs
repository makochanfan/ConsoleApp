using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class Library
    {
        private string takenBook = null;
        private string currentReader = null;

        public void TakeBook(string bookName, string reader)
        {
            if (takenBook == bookName)
            {
                throw new BookAlreadyTakenException(bookName, currentReader);
            }
            takenBook = bookName;
            currentReader = reader;
            Console.WriteLine($"{reader} берет \"{bookName}\"");
        }

        public void ReturnBook(string bookName)
        {
            if (takenBook == bookName)
            {
                Console.WriteLine($"{currentReader} возвращает книгу");
                takenBook = null;
                currentReader = null;
            }
        }

        public void RunDemo()
        {
            Console.WriteLine("\nЗАДАНИЕ 5\n");

            try
            {
                Console.WriteLine("Даша берет \"Отцы и дети\"");
                TakeBook("Отцы и дети", "Даша");
            }
            catch (BookAlreadyTakenException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Дима пытается взять \"Отцы и дети\"");
                TakeBook("Отцы и дети", "Дима");
            }
            catch (BookAlreadyTakenException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Дима возвращает книгу");
            ReturnBook("Отцы и дети");
            Console.WriteLine("Теперь можно брать");

            try
            {
                Console.WriteLine("Дима берет \"Отцы и дети\"");
                TakeBook("Отцы и дети", "Дима");
            }
            catch (BookAlreadyTakenException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}