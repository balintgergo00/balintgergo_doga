using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace balintgergo_doga
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double vizsgaremek;
            double szakmai;
            double interaktiv;

            for (int i = 1; i < 3; i++)
            {
                Console.WriteLine($"{i}. tanuló:");
                Console.Write("Adja meg a vizsgaremekre kapott pontjait: ");
                vizsgaremek = double.Parse(Console.ReadLine());
                Console.Write("Adja meg a szakmai vizsgára kapott pontjait: ");
                szakmai = double.Parse(Console.ReadLine());
                Console.Write("Adja meg a interaktív vizsgára kapott pontjait: ");
                interaktiv = double.Parse(Console.ReadLine());

                if (vizsgaremek < 55*0.4 || szakmai < 65 * 0.4 || interaktiv < 40 * 0.4)
                {
                    Console.WriteLine("A vizsgajegyed: 1");
                }
                else
                {
                    double elertmaxpont = vizsgaremek + szakmai + interaktiv;
                    if (elertmaxpont < 64)
                        Console.WriteLine("A vizsgajegy: 1");
                    else if (elertmaxpont > 63 && elertmaxpont < 80)
                        Console.WriteLine("A vizsgajegy: 2");
                    else if (elertmaxpont > 79 && elertmaxpont < 96)
                        Console.WriteLine("A vizsgajegy: 3");
                    else if (elertmaxpont > 95 && elertmaxpont < 128)
                        Console.WriteLine("A vizsgajegy: 4");
                    else if (elertmaxpont > 127 && elertmaxpont < 161)
                        Console.WriteLine("A vizsgajegy: 5");
                    else Console.WriteLine("Nem ,egfelelő bemenet");
                }
            }   
        }
    }
}
