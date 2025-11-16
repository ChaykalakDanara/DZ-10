using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_10
{
    public class Book : IPrintable
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"Книга: '{Title}', автор: {Author}, год: {Year}");
        }
    }
}
