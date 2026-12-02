namespace sav.l5
{
    internal class AnimalsContainer
    {
        private Animal[] animals;
        public int count { get; private set; }
        private int capacity;
        public AnimalsContainer(int capacity = 16)
        {
            this.capacity = capacity;
            this.animals = new Animal[capacity];
        }
        private void EnsureCapacity(int MinimumCapacity)
        {
            if (MinimumCapacity > this.capacity)
            {
                Animal[] temp = new Animal[MinimumCapacity];
                for (int i = 0; i < this.count; i++)
                {
                    temp[i] = this.animals[i];
                }
                this.capacity = MinimumCapacity;
                this.animals = temp;
            }
        }
        public void Add(Animal animal)
        {
            if (this.count == capacity)
            {
                EnsureCapacity(this.capacity * 2);
            }
            this.animals[this.count++] = animal;
        }
        public Animal Get(int index)
        {
            return this.animals[index];
        }
        public void put(int index, Animal animal)
        {
            this.animals[index] = animal;
        }
        public void Insert(int index, Animal animal)
        {
            if (this.count == capacity)
            {
                EnsureCapacity(this.capacity * 2);
            }
            for (int i = this.count; i > index; i--)
            {
                this.animals[i] = this.animals[i - 1];
            }
            this.animals[index] = animal;
            count++;
        }
        public void RemoweAt(int index)
        {
            for (int i = index; i < this.count - 1; i++)
            {
                this.animals[i] = this.animals[i + 1];
            }
            this.count--;
            animals[count] = null;
        }
        public void Remowe(Animal animal)
        {
            for (int i = 0; i < this.count; i++)
            {
                if (this.animals[i].ID == animal.ID)
                {
                    RemoweAt(i);
                    return;
                }
            }
        }
        public bool contains(Animal animal)
        {
            for (int i = 0; i < this.count; i++)
            {
                if (this.animals[i].Equals(animal))
                {
                    return true;
                }
            }
            return false;
        }
        public void sort(AnimalsComparator comparator)
        {
            bool flag = true;
            while (flag)
            {
                flag = false;
                for (int i = 0; i < this.count - 1; i++)
                {
                    Animal a = this.animals[i];
                    Animal b = this.animals[i + 1];
                    if (comparator.Compare(a, b) > 0)
                    {
                        this.animals[i] = b;
                        this.animals[i + 1] = a;
                        flag = true;
                    }
                }
            }
        }
        public void sort()
        {
            sort(new AnimalsComparator());
        }
        public AnimalsContainer(AnimalsContainer container) : this()
        {
            for (int i = 0; i < container.count; i++)
            {
                this.Add(container.Get(i));
            }
        }
        public AnimalsContainer Intersect(AnimalsContainer other)
        {
            AnimalsContainer result = new AnimalsContainer();
            for (int i = 0; i < this.count; i++)
            {
                Animal current = this.animals[i];
                if (other.contains(current))
                {
                    result.Add(current);
                }
            }
            return result;
        }
    }
}