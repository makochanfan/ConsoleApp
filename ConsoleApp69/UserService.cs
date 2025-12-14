using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class UserService
    {
        private string[] existingLogins = { "admin", "user1" };

        public void Register(string login, string password)
        {

            if (password.Length < 6)
            {
                throw new WeakPasswordException();
            }


            foreach (string existingLogin in existingLogins)
            {
                if (existingLogin == login)
                {
                    throw new LoginAlreadyExistsException(login);
                }
            }

            Console.WriteLine($"Успешная регистрация: {login}");
        }

        public void RunDemo()
        {
            Console.WriteLine("\nЗАДАНИЕ 3\n");

            try
            {
                Console.WriteLine("Регистрация: admin, 123");
                Register("admin", "123");
            }
            catch (WeakPasswordException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (LoginAlreadyExistsException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Регистрация: user1, secret123");
                Register("user1", "secret123");
            }
            catch (WeakPasswordException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (LoginAlreadyExistsException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Регистрация: newuser, strongpass");
                Register("newuser", "strongpass");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
    