using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessDemo_1
{
    // consuming members of a class from non-child class (using object or instance of the class.)
    class Three
    {
        static void Main()
        {
            Program p = new Program();
            //p.test1(); cannot access private method from non-child class
            p.Test2();
            //p.test3(); cannot access protected method from non-child class
            p.Test4();
            p.Test5();


        }
    }
}
