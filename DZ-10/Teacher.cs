using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_10
{
    public class Teacher : IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }

        public string GetDescription()
        {
            return $"Преподаватель: {Name}, {Age} лет, {Department}";
        }
    }
}
