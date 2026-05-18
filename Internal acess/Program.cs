using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Internal_acess
{
    class myclass
    {
        internal int a;

        public myclass()
        {
            a = 10;
        }
        public void dispaly()
        {
            Console.WriteLine("value of a is"+a);
             
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            obj.dispaly();
        }
    }
}
