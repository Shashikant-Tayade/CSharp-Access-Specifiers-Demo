using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessDemo_1
{
    // consuming members of a class from child class

    class Two : Program
    {
        static void Main()
        {
            Two t = new Two();
            /*t.Test1()*/
            ; // private members of a class are not accessible in child class also.
            t.Test2();
            t.Test3();
            t.Test4();
            t.Test5();
            Console.ReadLine();


        }
    }
}
