using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics2025
{
    public class Utilities
    {
        public void print<T>(T value)
        {
            Console.WriteLine(value);
        }
    }
}
