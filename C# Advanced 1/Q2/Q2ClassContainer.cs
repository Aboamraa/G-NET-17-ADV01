using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced_1.Q2
{
    internal class Container<T>
    {
        List<T> container = new List<T>();

        public Container(List<T> container)
        {
            this.container = container;
        }
        public Container()
        {
        }

        public void Add(T item)
        {
            container.Add(item);
        }
        public T getContainer(int index)
        {
            if (index < 0 || index >= container.Count)
                throw new IndexOutOfRangeException("Index is out of range.");
            return container[index];
        }
    }
}
