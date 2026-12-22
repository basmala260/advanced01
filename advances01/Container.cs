using System;
using System.Collections.Generic;
using System.Text;

namespace advanced01
{
    internal class Container<T>
    {
        private T[] items = new T[10];
        int count = 0;

        public void add(T item)
        {
            if(count<10)
            items[count++] = item;
        }

        public T get(T name)
        {
            foreach (T item in items)
            {
                if (item!= null && item.Equals(name))
                {
                    return item;
                }
            }
            return default;

        }
    }
}
