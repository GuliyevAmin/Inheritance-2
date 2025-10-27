using Inheritance_2.Methods;

class Program
{
    static void Main(string[] args)
    {
        Animal[] animals = new Animal[6]
        {
                new Dog("Layka", 3, "Hav-hav", "Alman Çoban iti"),
                new Dog("Buddy", 2, "Vuf-vuf", "Labrador"),
                new Cat("Misty", 1, "Miyav", "Ağ"),
                new Cat("Luna", 4, "Miyav", "Qara"),
                new Bird("Lili", 1, "Cik-cik", 12.5),
                new Bird("Sky", 2, "Civ-civ", 18.2)
        };

        foreach (var animal in animals)
        {
            animal.GetInfo();
            Console.WriteLine("=============");
        }
    }
}