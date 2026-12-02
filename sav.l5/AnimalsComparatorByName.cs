namespace sav.l5
{
    public class AnimalsComparatorByName : AnimalsComparator
    {
        public override int Compare(Animal a, Animal b)
        {
            int result = a.name.CompareTo(b.name);
            if (result == 0)
            {
                return a.ID.CompareTo(b.ID);
            }
            return result;
        }
    }
}
