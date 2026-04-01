using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    using System;

    public class Exercicio10
    {
        public static void Executar()
        {
            int a = 0;
            int b = 1;

            Console.WriteLine(a);
            Console.WriteLine(b);

            for (int i = 3; i <= 15; i++)
            {
                int c = a + b;

                Console.WriteLine(c);

                a = b;
                b = c;
            }
        }
    }
}
