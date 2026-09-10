using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics2025
{
    public class Box <T> // where T : class/BaseClass/Struct
    {
        private T content;
        public void Add(T item)
        {
            content = item;
        }
        public T Get()
        {
            return content;
        }

    }
}
