using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_10
{
    public class Magazine : IPrintable
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public int IssueNumber { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"Журнал: '{Name}', категория: {Category}, номер: {IssueNumber}");
        }
    }
}
