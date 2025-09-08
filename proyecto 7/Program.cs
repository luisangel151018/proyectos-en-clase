using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_7
{
    class Program
    {
        static void Main(string[] args)
        {
            int edad, servicio;
            double pagmen, desc=0, monpag, incre=0;
            Console.WriteLine("ingrese su edad: ");
            edad = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese su pago mensual: ");
            pagmen = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el servicio: " +
                              "\n1.comidas" + "\n2. sauna" + "\n3. hospedaje");
            servicio = int.Parse(Console.ReadLine());
            switch (servicio)
            {
                case 1: incre = pagmen * 0.05;break;
                case 2: incre = pagmen * 0.07;break;
                case 3: incre = pagmen * 0.09;break;
                default:
                    Console.WriteLine("ingrese una opcion valida");break;
            }
            if (servicio == 1 || servicio == 2 || servicio == 3)
            {
                if (edad > 60)
                    desc = pagmen - (pagmen + incre);
                monpag = pagmen + incre - desc;
                Console.WriteLine("incremento: " + incre + "\nmonto final: " + monpag);
            }
        }
    }
}
