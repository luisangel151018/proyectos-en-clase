using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto6
{
    class Program
    {
        static void Main(string[] args)
        {
            double resul=0, num1, num2;
            int opera;
            //entrada
            Console.WriteLine("ingrese el primer numero: ");
            num1 = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el segundo numero: ");
            num2 = double.Parse(Console.ReadLine());
            Console.WriteLine("indique la operacion: " +
                              "\n1. suma " + "\n2. resta" +
                              "\n3. multiplicacion" + "\n4.division");
            opera = int.Parse(Console.ReadLine());
            switch (opera) {
                case 1://+
                    resul = num1 + num2;break;
                case 2://-
                    resul = num1 - num2;break;
                case 3://*
                    resul = num1 * num2;break;
                case 4:// /
                    if (num2 != 0)
                        resul = num1 / num2;break;
                default:
                    Console.WriteLine("el numero ingresado es invalido");break;
                      
            }
            if(opera==1 || opera==2 || opera==3 || opera==4)
            Console.WriteLine("el resultado es: " + resul);
            Console.ReadKey();
                              
      
        }
    }
}
