using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraDeNotas_AULA01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int nota1, nota2, pim;

            Console.WriteLine("Digite a sua primeira nota: ");
            nota1 = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Digite a sua segunda nota: ");
            nota2 = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Digite a sua nota do PIM: ");
            pim = Convert.ToInt16(Console.ReadLine());

            int media = ((nota1 * 40) + (nota2 * 40) + (pim * 20)) / 100;

            if (media >= 7)
            {
                Console.WriteLine("Pessoa Aprovada");
            }
            else
            {
                Console.WriteLine("Pessoa Reprovada");
            }

            Console.WriteLine($"A sua média calculada foi: {media}");
        }
    }
}
