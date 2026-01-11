using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_nonvoidmethodwithparametersandwithoutparameters
{
    internal class Program
    {
        static void Main(string[] args)
        {//mc is the object name.you can give any name here
            myclass mc = new myclass();//object creation 
            Console.WriteLine("enter first number:");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("enter second number:");
            int y = int.Parse(Console.ReadLine());
            int z = mc.Add(x, y);
            Console.WriteLine("Addition result is:" + z);
            string k = mc.Uppercase();
            Console.WriteLine("uppercase string is:" + k);
            Console.ReadLine();
        }
    }
}
/*output:

enter first number:
10
enter second number:
20
Addition result is:30
uppercase string is:HYDERABAD
*/
