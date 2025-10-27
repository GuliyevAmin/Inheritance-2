using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_2.Methods
{
    internal class Dog : Animal
    {
        public string Breed { get; set; }
        public Dog(string name, int age, string sound, string breed) : base(name, age, sound)
        {
            if (string.IsNullOrWhiteSpace(breed))
            {
                Console.WriteLine("Breed cannot be empty or whitespace.");
            }
            Breed = breed;
        }
        public void GetInfo()
        {
            Console.WriteLine($"Name Dog: {Name}, Age: {Age}, Sound: {Sound}, Breed: {Breed}");
        }
    }
}
