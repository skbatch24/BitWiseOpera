using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitWiseOpera
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Hello added new line
            Console.WriteLine("Enter a number");
            int a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a number");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a number");
            int c = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Value of a is {0}", a);
            Console.WriteLine("Value of b is {0}", b);
            Console.WriteLine("value of c is {0}", c);
            Console.WriteLine("a&b is {0}", a & b);
            Console.WriteLine("a|c is {0}", a | b);
            Console.WriteLine("a<<1 is {0}", a << 1);
            Console.WriteLine("a>>1 is {0}",a>>1);


          
        }
    }
}
