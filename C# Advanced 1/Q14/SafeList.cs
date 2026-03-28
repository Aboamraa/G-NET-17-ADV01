using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced_1.Q14
{
    internal class SafeList<T>
    {
        private readonly List<T> _List;
        public IReadOnlyList<T> List => _List.AsReadOnly();
        public SafeList()
        {
            _List = new List<T>();
        }

        public void Add(T item) => _List.Add(item);

        public bool Remove(T item) => _List.Remove(item);
        public T Get(int index)
        {
            if (index >= _List.Count() || index < 0)
            {
                Console.WriteLine("** Index Out of Range **");
                return default;
            }
            return _List[index];
        }
        public bool Update(int index, T newValue)
        {
            if (index >= _List.Count() || index < 0)
            {
                Console.WriteLine("** Index Out of Range **");
                return false;
            }
            _List[index] = newValue;
            return true;
        }
        public bool Update(T oldValue, T newValue)
        {
            for (int i = 0; i < _List.Count(); i++)
            {
                if (_List[i].Equals(oldValue))
                {
                    _List[i] = newValue;
                    return true;
                }
            }
            Console.WriteLine("Old Value does not exist");
            return false;
        }


    }
}
