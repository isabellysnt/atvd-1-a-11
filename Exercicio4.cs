using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    using System;

    public class Exercicio4
    {
        public static void Executar()
        {
            Console.Write("Digite o início: ");
            int inicio = int.Parse(Console.ReadLine());

            Console.Write("Digite o fim: ");
            int fim = int.Parse(Console.ReadLine());

            int soma = 0;

            for (int i = inicio; i <= fim; i++)
            {
                soma += i;
            }

            Console.WriteLine("Soma total: " + soma);
        }
    }
}
