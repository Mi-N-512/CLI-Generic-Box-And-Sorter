using System.Net;

namespace Generics2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Generic classes
            Box<int> intbox = new Box<int>();
            intbox.Add(100);
            Console.WriteLine(intbox.Get());

            Box<string> stringBox = new Box<string>();
            stringBox.Add("Hello");
            Console.WriteLine(stringBox.Get());

            //Generic methods
            Utilities utils = new Utilities();
            utils.print<int>(100);
            utils.print<string>("Hello");

            int[] intArray = { 37, 4, 2, 3, 4, 56, 75, 99, 67, 4, 578865, 3423565, 767, 6221 };
            Console.WriteLine("Original interger array");
            Sorter.PrintArray(intArray);
            Sorter.BubbleSort(intArray);
            Console.WriteLine("Sorted array is : ");
            Sorter.PrintArray(intArray);

            string[] stringArray = { "Joe", "Mk", "Sbhjbry", "sbhjbry", "jorkienf", "brfreeend" };
            Console.WriteLine("Original string");
            Sorter.PrintArray(stringArray);
            Sorter.BubbleSort(stringArray);
            Console.WriteLine("Sorted array for the string : ");
            Sorter.PrintArray(stringArray);
        }
    }
}
    
