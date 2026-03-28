using C__Advanced_1.Q14;

namespace C__Advanced_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /*
             * Generic class is the class that can work with any data type
             * 
             * it is used instead of creating multiple classes for different data types
             */
            #endregion

            #region Q3
            /*
             * its the class that has more than one type parameter two or more
             */
            #endregion
            #region Q4
            /*
             * Generic Method is the method that can work with any data type
             */
            //int a = 5, b = 10;
            //Swap(ref a, ref b);
            //#endregion
            //#region Q5
            //Console.WriteLine(FindMax(new List<int> { 1, 2, 3, 4, 5 }));
            #endregion
            #region Q6
            /*
             * Generic interface is the interface that can work with any data type or entity
             */
            #endregion
            #region Q7
            // struct constraint is that the generic type must be a value type (struct)
            #endregion
            #region Q8
            // class constraint is that the generic type must be a reference type (class)
            #endregion
            #region Q9
            //new constraint is that the generic type must have a parameter less constructor (new())
            #endregion
            #region Q10
            // Interface constraint is that the generic type must implement a specific interface
            #endregion
            #region Q11
            // base class constraint is that the generic type must inherit from a specific base class
            #endregion
            #region Q12
            #endregion
            #region Q13
            // default keyword is used to return the default value of the type
            #endregion
            #region Q14
            //SafeList<int> safeList = new SafeList<int>();
            //safeList.Add(1);
            //safeList.Add(2);
            //Console.WriteLine(safeList.Get(0)); // Output: 1
            //Console.WriteLine(safeList.Get(5)); // Output: default (index out of range)
            #endregion
            #region Q15
            /*
             * Covariance is the ability to use a more derived type than originally specified.
             * the out keyword is used in generic type parameters to indicate that the type parameter can be substituted with a more derived type
             */
            #endregion
            #region Q16
            /*
             * Contravariance is the ability to use a less derived type than originally specified
             * the in keyword is used in generic type parameters to indicate that the type parameter can be substituted with a less derived type
             */
            #endregion
            #region Q17
            /*
             * Covariance allows you to use a more derived type than originally specified,
             * contravariance allows you to use a less derived type than originally specified.
             */
            #endregion
            #region Q18
            // static members in generic class are share per type parameter (if we changed the type the static member will reset)
            #endregion
            #region Q19
            // to inherit from a generic class we need to specify the type parameter when declare the derived class
            #endregion



        }
        #region Q4
        public static void Swap<T>(ref T val1, ref T val2)
        {
            T temp = val1;
            val1 = val2;
            val2 = temp;
        }
        #endregion

        #region Q5
        public static T? FindMax<T>(List<T> list) where T : IComparable<T>
        {
            if (list == null || list.Count == 0)
            {
                Console.WriteLine("List is empty");
                return default;
            }
            T max = list[0];
            foreach (T t in list)
            {
                if (t.CompareTo(max) > 0)
                    max = t;
            }
            return max;

        }

        #endregion
    }
}
