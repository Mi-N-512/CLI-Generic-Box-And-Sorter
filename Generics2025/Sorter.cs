using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics2025
{
    class Sorter
    {
        public static void BubbleSort<T>(T[] array) where T : IComparable<T>
        {
            int n = array.Length;
            for (int i = 0; i < n-1; i++)
            {
                for (int j = 0;j < n-1 ; j++)
                {
                    if (array[j].CompareTo(array[j+1])>0)
                    {
                        T temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
        }

        public static void PrintArray<T>(T[] array)
        {
            foreach(T item in array)
            {
                Console.WriteLine(item + " ");
            }
            Console.WriteLine();
        }
    }
}
