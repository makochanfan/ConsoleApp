using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp69
{
    class BookAlreadyTakenException : Exception
    {
        public string BookName { get; }
        public string ReaderName { get; }

        public BookAlreadyTakenException(string bookName, string readerName)
            : base($"Книга \"{bookName}\" уже у {readerName}!")
        {
            BookName = bookName;
            ReaderName = readerName;
        }
    }

  
    }


