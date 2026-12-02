using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace sav.l5
{
    static class InOutUtils
    {

        public static AnimalsContainer ReadAnimals(string fileName)
        {
            AnimalsContainer animals = new AnimalsContainer();
            string[] Lines = File.ReadAllLines(fileName, Encoding.UTF8);
            foreach (string line in Lines)
            {
                string[] Values = line.Split(';');
                string type = Values[0];
                int id = int.Parse(Values[1]);
                string name = Values[2];
                string breed = Values[3];
                DateTime birthdate = DateTime.Parse(Values[4]);

                Gender gender;
                Enum.TryParse(Values[5], out gender);

                switch (type)
                {
                    case "DOG":
                        bool aggresive = bool.Parse(Values[6]);
                        Dog dog = new Dog(id, name, breed, birthdate, gender, aggresive);
                        animals.Add(dog);
                        break;
                    case "CAT":
                        Cat cat = new Cat(id, name, breed, birthdate, gender);
                        animals.Add(cat);
                        break;
                    case "GUINEAPIG":
                        GuineaPig pig = new GuineaPig(id, name, breed, birthdate, gender);
                        animals.Add(pig);
                        break;
                    default:
                        break;
                }

            }
            return animals;
        }
        public static void printAnimals(string label, AnimalsContainer animals)
        {
            Console.WriteLine(new string('-', 89));
            Console.WriteLine("| {0,-73} |", label);
            Console.WriteLine(new string('-', 89));
            Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-15:yy-MM-dd} | {4,-8} | {5,-9} |",
             "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis", "Agresyvus?");
            Console.WriteLine(new string('-', 89));
            for (int i = 0; i < animals.count; i++)
            {
                Animal animal = animals.Get(i);
                string agresive = "";
                if (animal is Dog)
                {
                    agresive = (animal as Dog).Aggresive.ToString();
                }
                Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-15:yy-MM-dd} | {4,-8} | {5,-9} |",
                animal.ID, animal.name, animal.breed, animal.BirthDate, animal.Gender, agresive);
            }
            Console.WriteLine(new string('-', 89));
        }
        public static List<Vaccination> ReadVaccinations(string fileName)
        {
            List<Vaccination> vaccinations = new List<Vaccination>();
            string[] lines = File.ReadAllLines(fileName);
            foreach (string line in lines)
            {
                string[] values = line.Split(';');
                int id = int.Parse(values[0]);
                DateTime VaccinationDate = DateTime.Parse(values[1]);

                Vaccination vaccination = new Vaccination(id, VaccinationDate);
                vaccinations.Add(vaccination);
            }
            return vaccinations;
        }
    }

}
