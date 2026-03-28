using C__Advanced_1.Q7;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced_1.Q10
{
    internal class InterfaceConstraint<T> where T : IRepository<T>
    {
        
    }
}
