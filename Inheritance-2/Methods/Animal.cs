using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_2.Methods
{
    internal class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Sound { get; set; }
        public Animal(string name, int age, string sound)
        {
                
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty or whitespace.");
            }
            if (age < 0)
            {
                Console.WriteLine("Age cannot be negative.");
            }
            if (string.IsNullOrWhiteSpace(sound))
            {
                Console.WriteLine("Sound cannot be empty or whitespace.");
            }
            Name = name;
            Age = age;
            Sound = sound;
        }
        public void GetInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Sound: {Sound}");
        }

    }
}
