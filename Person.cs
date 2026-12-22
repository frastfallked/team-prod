using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamProjectVar3
{
    public class Person
    {
        string name;
        string secondName;
        DateTime birthDate;
        public string Name { get => name; set { if (string.IsNullOrEmpty(value)) throw new Exception("name cant be null or empty"); name = value; } }
        public string SecondName { get => secondName; set { if (string.IsNullOrEmpty(value)) throw new Exception("second name cant be null or empty"); secondName = value; } }
        public DateTime BirthDate { get => birthDate; set { if (value > DateTime.Now || value < DateTime.Now.AddYears(-100)) throw new Exception("birth date cant be " + value.ToString()); birthDate = value; } }
        public int BirthYear
        {
            get => birthDate.Year;
            set => BirthDate = birthDate.AddYears(value - birthDate.Year);
        }
        public Person(string name, string secondName, DateTime birthDate)
        {
            Name = name;
            SecondName = secondName;
            BirthDate = birthDate;
        }
        public Person() : this("Иван", "Иванов", new DateTime(2000, 1, 1)) { }
        public override string ToString() => $"{Name}, {SecondName}, {BirthDate}, {BirthYear}";
        public virtual string ToShortString() => $"{Name}, {SecondName}";
    
    }
}
