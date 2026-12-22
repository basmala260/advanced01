using System.Security.Cryptography.X509Certificates;

namespace advanced01
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            /* #region question1
             /*
              * is a class accept different reference type 
              * use it when different reference type share the same methods,properties instead of writing
              * class for each type write one class for all

             #endregion*/

            /*#region question3
             /*
              * multi type parameters is sending more than one  type for class
              * act with different types
            #endregion*/

            /*
             * #region question4
             *
             * method handles different types with one implementation.
            #endregion
            */

            /*
             * #region question6
            /*
             * generic interface allow implementing classes with different type

            #endregion region
            */

            /*
             * #region question7
             *
             * struct prevent reference type accept only value type
             * 
            #endregion
            */

            /*
             * #region question8
            /*
             * class prevent value type accept only reference type
              #endregion
             */
            /*
             #region question9
             /*
              * force implement parameterless constructor

             #endregion
            */

            /*
             * #region question10
            /*
             * force implement interface only

            #endregion
            */

            /*
            #region question11
            /*
             * requires to inherit from base class
            #endregion
            */

            /*
             * #region question12
            /*
             * applies more than one constraint on a type
\
            #endregion
            */
            /*
            #region question13
            /*
            * return default of type null for reference ttype,0 for value type

            #endregion
            */


        }
        /*
         * #region question4
        static void swap<T>(ref T a,ref T b)
        {
            T x = a;
            a = b;
            b = x;
        }
        #endregion
        */

        /*
         * #region question5
        static T FindMax<T>(T[] array) where T : IComparable<T>
        {
            T max = array[0];

            foreach (T element in array)
            {
                if (element.CompareTo(max) > 0)
                {
                    max = element;
                }
            }
            return max;
        }
        #endregion
        */

        /*
          #region question7
         //swap function accept struct only
         public static void Swap<T>(ref T a, ref T b) where T : struct
         {
             T temp = a;
             a = b;
             b = temp;
         }
         #endregion
        */

        /*
        #region question8
        public static void Swap<T>(ref T a, ref T b) where T : class
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion
        */

        /*
         #region question9
        public static T Get<T>() where T : new()
        {
            return new T();
        }
        #endregion
        */

        /*
         * #region question10
        public static void Swap<T>(ref T a, ref T b) where T : IComparable<T>
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion
        */

        /*
        #region question11
        public static void PrintName<T>(T item) where T : Person
        {
            Console.WriteLine(item.Name);
        }
        #endregion
        */

        /*
        #region question12
        public static void Swap<T>(ref T a, ref T b) where T : class,IComparable<T>
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion
        */
        #region question14
        public static T SafeList<T>(List<T> list, int index)
        {
            if (list == null || index < 0 || index >= list.Count)
                return default;

            return list[index];
        }
        #endregion

    }

}



