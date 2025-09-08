using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto5
{
    class Program
    {
        static void Main(string[] args)
        {
            double nota,desc, monpen, mondes, desc2;
            int elenco;
            Console.WriteLine("ingrese el promedio: ");
            nota = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el monto de pension: ");
            monpen = double.Parse(Console.ReadLine());
            Console.WriteLine("pertence a algun elenco: " + "\n1.si \n2.no");
            elenco = int.Parse(Console.ReadLine());
                if (nota >= 16 && nota <= 20)
            {
                desc = monpen * 0.20;
            }
            else
                desc = 0;
            if (elenco == 1)
                desc2 = (monpen - desc) * 0.05;
            else
                desc2 = 0;
                    mondes = desc + desc2;
            Console.WriteLine("monto descuento: " + mondes);
            Console.ReadKey();
        }
    }
}
