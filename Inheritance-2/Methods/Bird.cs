using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_2.Methods
{
    internal class Bird : Animal
    {
        public double WingLength { get; set; }
        public Bird(string name, int age, string sound, double wingLength) : base(name,age,sound)
        {
            if(wingLength < 0)
            {
                Console.WriteLine("Wing Length cannot be negative.");
            }
            WingLength = wingLength;
        }
        public void GetInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Sound: {Sound}, Wing Length: {WingLength}");
        }
    }
}
