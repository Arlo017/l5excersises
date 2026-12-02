using System;

namespace sav.l5
{
    class Vaccination
    {
        public int AnimalID { get; set; }
        public DateTime Date { get; set; }

        public Vaccination(int AnimalID, DateTime Date)
        {
            this.AnimalID = AnimalID;
            this.Date = Date;
        }
        public static bool operator <(Vaccination vaccination, DateTime date)
        {
            return vaccination.Date.CompareTo(date) < 0;
        }
        public static bool operator >(Vaccination vaccination, DateTime date)
        {
            return vaccination.Date.CompareTo(date) > 0;
        }
    }
}
