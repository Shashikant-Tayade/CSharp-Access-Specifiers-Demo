using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessDemo_1;

namespace AccessDemo_2
{
    // Consuming members of a class from different project.
    class Four : AccessDemo_1.Program
    {
        static void Main(string[] args)
        {
            Four f = new Four();
            //f.Test1(); // private members are not accessible outsite class and outside project.
            //f.Test2(); // internal members are accesible from child as well as non child classes but only
                         // within same project and not outside of the project.
            f.Test3();
            f.Test4();
            f.Test5();

        }
    }
}
