using System;

namespace sav.l5
{
    public class GuineaPig : Animal
    {
        public GuineaPig(int id, string name, string breed, DateTime birthDate,
           Gender gender) : base(id, name, breed, birthDate, gender)
        {
        }
        public override bool RequiresVaccination
        {
            get
            {
                return false;
            }
        }
    }
}
