using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto1
{
    class Program
    {
        static void Main(string[] args)
        {
            int edad;
            string resul;
            //entrada
            Console.WriteLine("ingrese la edad: ");
            edad = int.Parse(Console.ReadLine());
            if (edad >= 0) ;
            {
                if (edad >= 0 && edad < 18)
                    resul = "usted es menor de edad";
                else
                    resul = "usted es mayor de edad";
                Console.WriteLine(resul);
            }else
                Console.WriteLine("la edad es negativa");
                Console.ReadKey();
        }
    }
}
