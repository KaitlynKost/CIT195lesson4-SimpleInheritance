using System;

namespace Inheritance
{

    // base class
    class Animal
    {
        public string name;

        // constructor
        public Animal()
        {
            name = "";

        }
        //parameterized constructor
        public Animal(string name)
        {
            this.name = name;
        }

        public void display()
        {
            Console.WriteLine($"I am an animal, my name is {name}\n");
        }

    }

    // derived class of Animal 
    class Cat : Animal
    {
        public int Age; 
        public string Breed;
        public string eyeColor;
        public Cat()
            :base()
        {
            this.Age = 0;
            this.Breed = "";
            this.eyeColor = "";
        }
        public Cat(string name, int Age, string Breed, string eyeColor)
            :base(name)
        {
            this.Age = Age;
            this.Breed = Breed;
            this.eyeColor = eyeColor;
        }
        public void displayInfo()
        {
            Console.WriteLine($"===| {name}'s information |===\nSpecies: Cat\nName: {name}\nAge: {Age}\nBreed: {Breed}\nEye color: {eyeColor}\n");
        }
    }

    class Bird : Animal
    {
        public int birthYear;
        public string Color;
        public string birdType;
        public Bird()
            :base()
        {
            this.birthYear = 0;
            this.Color = "";
            this.birdType = "";
        }
        public Bird(string name, int birthYear, string Color, string birdType)
            :base(name)
        {
            this.birthYear = birthYear;
            this.Color = Color;
            this.birdType = birdType;
        }
        public void displayInfo()
        {
            Console.WriteLine($"===| {name}'s information |===\nSpecies: Bird\nName: {name}\nBirth year: {birthYear}\nColor: {Color}\nBird type: {birdType}\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // object of base class
            Animal myPet = new Animal();
            myPet.name = "Sparky";
            myPet.display();

            // derived class object using default constructor
            Cat catOne = new Cat();
            catOne.name = "Mr. Whiskers";
            catOne.Age = 7;
            catOne.Breed = "Persian";
            catOne.eyeColor = "Blue";
            catOne.displayInfo();

            Bird birdOne = new Bird();
            birdOne.name = "Woodstock";
            birdOne.birthYear = 1966;
            birdOne.Color = "Yellow";
            birdOne.birdType = "Unknown";
            birdOne.displayInfo();

            //derived class object using parameterized constructor
            Cat catTwo = new Cat("Mrs. Whiskers", 11, "Sphynx", "Green");
            catTwo.displayInfo();

            Bird birdTwo = new Bird("birdy", 2026, "Black", "Crow");
            birdTwo.displayInfo();
        }

    }
}