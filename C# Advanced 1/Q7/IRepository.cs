using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced_1.Q7
{
    internal interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        T GetById(int id);
        List<T> GetAll();
    }
}
