using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamProjectVar3
{
    internal class Person
    {
        string name;
        string secondName;
        DateTime birthDate;
        public string Name { get => name; set { if (string.IsNullOrEmpty(value)) throw new Exception("name cant be null or empty"); name = value; } }
        public string SecondName { get => secondName; set { if (string.IsNullOrEmpty(value)) throw new Exception("second name cant be null or empty"); secondName = value; } }
        public DateTime BirthDate { get => birthDate; set { if (value > DateTime.Now || value < DateTime.Now.AddYears(-100)) throw new Exception("birth date cant be " + value.ToString()); birthDate = value; } }
        public int BirthYear { get => birthDate.Year; set { if (value + birthDate.Year > DateTime.Now || value + birthDate.Year < 1926) throw new Exception("you cant change birth year by " + value.ToString()); BirthDate.AddYears(value); } }
    }
}
