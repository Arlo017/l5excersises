using System;
using System.Collections.Generic;

namespace sav.l5
{
    class Register
    {
        private AnimalsContainer AllAnimals;

        public Register()
        {
            AllAnimals = new AnimalsContainer();
        }
        public Register(AnimalsContainer animals)
        {
            AllAnimals = new AnimalsContainer();

            for (int i = 0; i < animals.count; i++)
            {
                this.AllAnimals.Add(animals.Get(i));
            }
        }
        public void Add(Animal animal)
        {
            AllAnimals.Add(animal);
        }
        public Animal ReturnByIndex(int animal)
        {
            Animal animals = this.AllAnimals.Get(animal);
            return animals;
        }
        public int CountByGender(Gender gender)
        {
            int count = 0;
            for (int i = 0; i < AllAnimals.count; i++)
            {
                Animal animal = AllAnimals.Get(i);
                if (animal.Gender.Equals(gender))
                {
                    count++;
                }
            }
            return count;
        }
        public AnimalsContainer FilterByBreed(string breed)
        {
            AnimalsContainer filtered = new AnimalsContainer();
            for (int i = 0; i < this.AllAnimals.count; i++)
            {
                Animal animal = this.AllAnimals.Get(i);
                if (animal.breed.Equals(breed))
                {
                    filtered.Add(animal);
                }
            }
            return filtered;
        }
        public Animal FindOldestAnimal()
        {
            return this.FindOldestAnimal(this.AllAnimals);
        }
        public Animal FindOldestAnimal(string breed)
        {
            AnimalsContainer filtered = FilterByBreed(breed);
            return this.FindOldestAnimal(filtered);
        }
        private Animal FindOldestAnimal(AnimalsContainer animals)
        {
            Animal oldest = animals.Get(0);
            for (int i = 1; i < animals.count; i++)
            {
                Animal animal = animals.Get(i);
                if (DateTime.Compare(oldest.BirthDate, animal.BirthDate) > 0)
                {
                    oldest = animals.Get(i);
                }
            }
            return oldest;
        }
        private Animal FindAnimalByID(int ID)
        {
            for (int i = 0; i < AllAnimals.count; i++)
            {
                Animal animals = AllAnimals.Get(i);
                if (animals.ID == ID)
                {
                    return animals;
                }
            }
            return null;
        }
        public void UpdateVaccinationsInfo(List<Vaccination> vaccinations)
        {
            foreach (Vaccination vacc in vaccinations)
            {
                Animal animal = this.FindAnimalByID(vacc.AnimalID);
                if (vacc > animal.LastVaccinationDate)
                {
                    animal.LastVaccinationDate = vacc.Date;
                }
            }
        }
        public AnimalsContainer FilterByVaccinationExpired()
        {
            AnimalsContainer Filtter = new AnimalsContainer();
            for (int i = 0; i < this.AllAnimals.count; i++)
            {
                Animal animal = AllAnimals.Get(i);
                if (animal.RequiresVaccination)
                {
                    Filtter.Add(animal);
                }
            }
            return Filtter;
        }
        public bool contains(Animal animal)
        {
            return AllAnimals.contains(animal);
        }
        public bool Contains(Animal animal)
        {
            return AllAnimals.contains(animal);
        }
        public int CountAgresiveDogs()
        {
            int count = 0;
            for (int i = 0; i < this.AllAnimals.count; i++)
            {
                Animal animal = this.AllAnimals.Get(i);
                if (animal is Dog && (animal as Dog).Aggresive)
                {
                    count++;
                }
            }
            return count;
        }
    }
}