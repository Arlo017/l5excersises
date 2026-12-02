using System;
using System.Collections.Generic;

namespace sav.l5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AnimalsContainer allAnimals = InOutUtils.ReadAnimals(@"Animals.csv");
            AnimalsContainer originalAnimals = new AnimalsContainer(allAnimals);
            Register register = new Register(allAnimals);
            InOutUtils.printAnimals("Pradiniai gyvunai", originalAnimals);
            Console.WriteLine();
            allAnimals.sort(new AnimalsComparatorByName());
            InOutUtils.printAnimals("Sukurti gyvunai", allAnimals);
            Console.WriteLine();
            InOutUtils.printAnimals("Visi gyvunai pagal varda", allAnimals);
            Console.WriteLine();
            allAnimals.sort(new AnimalsComporatorByBirthDate());
            InOutUtils.printAnimals("Visi gyvunai pagal gimimo data", allAnimals);
            List<Vaccination> vaccinations = InOutUtils.ReadVaccinations(@"Vaccinations.csv");
            register.UpdateVaccinationsInfo(vaccinations);
            AnimalsContainer requiresVaccination = register.FilterByVaccinationExpired();
            InOutUtils.printAnimals("Reikia skiepyti (Visos veisles)", requiresVaccination);
            Console.WriteLine();
            Console.WriteLine("Agresyvių šunų kiekis: {0}", register.CountAgresiveDogs());
            Console.WriteLine();
            Console.WriteLine("Kokios veislės šunis atrinkti?");
            string selectedBreed = Console.ReadLine();
            AnimalsContainer Filtered = register.FilterByBreed(selectedBreed);
            InOutUtils.printAnimals("Reikia skiepyti(" + selectedBreed + ")",
                requiresVaccination.Intersect(Filtered));
        }
    }
}
