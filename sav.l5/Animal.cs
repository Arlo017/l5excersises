using System;

namespace sav.l5
{
    public abstract class Animal
    {
        public int ID { get; set; }
        public string name { get; set; }
        public string breed { get; set; }
        public DateTime BirthDate { get; set; }
        public Gender Gender { get; set; }
        public DateTime LastVaccinationDate { get; set; }
        public int age
        {
            get
            {
                DateTime today = DateTime.Today;
                int age = today.Year - this.BirthDate.Year;
                if (this.BirthDate.Date > today.AddYears(-age))
                {
                    age--;
                }
                return age;
            }
        }
        public abstract bool RequiresVaccination { get; }
        public Animal(int iD, string name, string breed, DateTime birthDate, Gender gender)
        {
            ID = iD;
            this.name = name;
            this.breed = breed;
            BirthDate = birthDate;
            Gender = gender;
        }
        public override bool Equals(object other)
        {
            return this.ID == ((Animal)other).ID;
        }
        public override int GetHashCode()
        {
            return this.ID.GetHashCode();
        }
        public int CompareTo(Animal other)
        {
            int result = this.breed.CompareTo(other.breed);
            if (result == 0)
            {
                return this.Gender.CompareTo(other.Gender);
            }
            return result;
        }
    }
}
