using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto2
{
    class Program
    {
        static void Main(string[] args)
        {
            double desc, consumo, imp, monpagar, mondes;
            //entrada
            Console.WriteLine("ingrese el consumo: ");
            consumo = double.Parse(Console.ReadLine());
            if (consumo >= 0 && consumo <= 100)
            {
                desc = 0.10 * consumo;
                imp = (consumo - desc) * 0.18;
            }
            else //impuesto del 18%
            {
                desc = 0.20 * consumo;
                imp = (consumo - desc) * 0.18;
            }
            monpagar = consumo - (desc + imp);
            mondes = desc + imp;
            Console.WriteLine("\nmonto descuento: " + mondes 
                              "\ndescuento      : " +desc +
                              "\nmonto pagar    : " +monpagar);
        }
    }
}
