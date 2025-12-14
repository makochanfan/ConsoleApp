using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class LoginAlreadyExistsException : Exception
    {
        public string Login { get; }

        public LoginAlreadyExistsException(string login)
            : base($"Логин {login} уже занят!")
        {
            Login = login;
        }
    }

    class WeakPasswordException : Exception
    {
        public WeakPasswordException()
            : base("Слабый пароль! Минимум 6 символов")
        {
        }
    }
}
    


