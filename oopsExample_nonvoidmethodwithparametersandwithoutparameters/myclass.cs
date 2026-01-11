using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_nonvoidmethodwithparametersandwithoutparameters
{
    internal class myclass
    {
     //except void return type remaing all datatypes must and should return the value.
        public int Add(int a, int b)   // non void method with parameters
        {//this is int return type method.it should return int value only
            int c = a + b;
            return c;
        }
      
        public string Uppercase()  //non void method  without parameters
        {//this is string return type method.it should return string value only.
            string s = "hyderabad";
            string s1 = s.ToUpper();
            return s1;
        }
    }
}

