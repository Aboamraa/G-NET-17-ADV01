using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C__Advanced_1.Q2;
using C__Advanced_1.Q3;
using C__Advanced_1.Q7;
namespace C__Advanced_1.Q12
{
    internal class MultipleConstraints<TKey, TValue> where TValue : Pair<int, string>, new()
        where TKey : Container<int>
    {

    }
}
