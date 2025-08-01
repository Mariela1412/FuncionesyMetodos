using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Funciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*//variables 
            int opcion;
            decimal r; //Almacena el valor devuelto de resta
            decimal num1Ar, num2Ar;

            {
                Console.WriteLine("1. Sumar: ");
                Console.WriteLine("2. Restar: ");
                Console.WriteLine("3. Multiplicar: ");
                Console.WriteLine("4. Division");
                Console.WriteLine("5. Salir");
                //Pedimos una opcion

                Console.WriteLine("Elige una opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

            }
            while ((opcion < 1) || (opcion > 4)) ;
            //hacer la operacion según la opción elegida

            switch (opcion)
            {
                case 1:
                    Sumar();
                    break;
                case 2:
                    r = Restar(); //Asinamos el valor devuelto por "Return"
                    //Mostramos el resultado, con la informacion que contiene "r"
                    Console.WriteLine("El resultado de la resta es:{0} ", r);
                    break;
                case 3:
                    Console.WriteLine("Introduce el primer numero: ");
                    num1Ar = Convert.ToDecimal(Console.ReadLine());

                    Console.WriteLine("Introduce el segundo numero: ");
                    num2Ar = Convert.ToDecimal(Console.ReadLine());

                    //Invocamos al metodo
                    Multiplicar(num1Ar, num2Ar);
                    break;

                case 4:
                    Console.WriteLine("Introduce el primer numero: ");
                    num1Ar = Convert.ToDecimal(Console.ReadLine());

                    Console.WriteLine("Introduce el segundo numero: ");
                    num2Ar = Convert.ToDecimal(Console.ReadLine());

                    r = Dividir(num1Ar, num2Ar);
                    Console.WriteLine("El resultado de la división es:{0} ", r);
                    break;
                default:
                        Console.WriteLine("Esta opción no es válida.");
                        break;
                    
            }
        }while (opcion != 4);

        //[modificador] [tipo] [Nombre] [parametros]
        static void Sumar()
        {
            //Variables del metodo sumar ()
            decimal num1, num2, resultado;
            Console.WriteLine("Introduce el primer numero: ");
            num1 = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Introduce el segundo numero: ");
            num2 = Convert.ToDecimal(Console.ReadLine());

            resultado = num1 + num2;
            //Mostramos el resultado
            Console.WriteLine("{0} + {1} = {2}", num1, num2, resultado);
        }
        static decimal Restar()
        {
            //Variables del metodo Restar ()
            decimal num1, num2, resultado;

            Console.WriteLine("Introduce el primer numero: ");
            num1 = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Introduce el segundo numero: ");
            num2 = Convert.ToDecimal(Console.ReadLine());

            //Operacion 
            resultado = num1 - num2;

            //Devolvemos un tipo al autor de llamado 
            return resultado;
        }

        static void Multiplicar(decimal num1Pa, decimal num2Pa)
        {
            //Declaracion de variables
            decimal resultado;

            //Multiplicacion con los valores que mandan los arguementos
            resultado = num1Pa * num2Pa;

            //Mostramos el resultado
            Console.WriteLine("{0} * {1} = {2}", num1Pa, num2Pa, resultado);
        }

        //[modificador] [tipo] [Nombre] [parametros]
        static decimal Dividir(decimal num1Pa, decimal num2Pa)
        {
            //Variable 
            decimal resultado;
            if (num2Pa != 0)
            {
                //Division con los valores que mandaron los argumentos
                resultado = num1Pa / num2Pa;
            }
            else
            {
                Console.WriteLine("No es prosible dividir entre cero");
                resultado = 0;
            }
            return resultado;*/




            int opcion;

            do
            {
                Console.WriteLine("1. Calcular area del círculo");
                Console.WriteLine("2. Calcular area del rectangulo");
                Console.WriteLine("3. Calcular area del triangulo");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("\nIngrese el radio del circulo: ");
                        double radio = double.Parse(Console.ReadLine());
                        double areaCirculo = CalcularAreaCirculo(radio);
                        Console.WriteLine($"Área del círculo: {areaCirculo:F2}");
                        break;

                    case 2:
                        Console.Write("\nIngrese la base del rectangulo: ");
                        double baseRect = double.Parse(Console.ReadLine());
                        Console.Write("Ingrese la altura del rectangulo: ");
                        double alturaRect = double.Parse(Console.ReadLine());
                        CalcularAreaRectangulo(baseRect, alturaRect);
                        break;

                    case 3:
                        CalcularAreaTriangulo();
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }

            } while (opcion != 4);
        }

        static double CalcularAreaCirculo(double r)
        {
            return Math.PI * r * r;
        }

        static void CalcularAreaRectangulo(double b, double h)
        {
            double area = b * h;
            Console.WriteLine($"Área del rectángulo: {area:F2}");
        }

        static void CalcularAreaTriangulo()
        {
            Console.Write("\nIngrese la base del triángulo: ");
            double baseTri = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la altura del triángulo: ");
            double alturaTri = double.Parse(Console.ReadLine());

            double area = (baseTri * alturaTri) / 2;
            Console.WriteLine($"Área del triángulo: {area:F2}");

        }

    }
}
