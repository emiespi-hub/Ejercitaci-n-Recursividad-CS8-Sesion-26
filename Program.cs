using System;
using System.Data.Common;
// espacio nombres 
// Emiliano Espinoza 331-08
namespace CS6
{
    class Program
    {
        static void Main(string []args)
        {
            //Sesion 25: Introduccion a la Recursividad 
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
                Console.WriteLine($"Factorial: {producto}");
            }
            // Recursividad: Cualidad de recursivos.
            // Recursivo: [Algo] que se contiene a si mismo un numero indefinido de veces.
            // Funcion recursiva: Funcion que se contiene a si misma.
            // Sintaxis: Funcion Recursiva 
            /*
              tipo_dato_devuelto indentificador_funcion(parametros)
              {
                  caso base 
                  caso recursivo
              }
            */
            // Ejemplo 1: Funcion recursiva 
            int Factorial(int n) // Parametro n y tipo de dato int
            {
                if( n == 0) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    return n * Factorial(n - 1);

                }
                
            }
            Console.WriteLine($"Factorial: {Factorial(5)}");
            // Sesion : 26 CS8 Ejercitación, Función recursiva 
            int m = 8; 
            // Definicion
            int FuncionR(int m, int i)
            {
                if (i == 1)// caso base
                {
                    return 1; 
                }
                else // caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FuncionR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FuncionR(m, i - 1);
                    }
                }
            }
            Console.WriteLine($"Devolucion: {FuncionR(m, m)}");
            // Sesion 27:
            int a = 8, b = 9;
            int FuncionS(int a, int b)
            {
                if (a == 0 && b == 0)
                {
                    return 0;
                }
                else // caso base 
                {
                    if (a > 0)
                    {
                        return a +FuncionS(a-1, b);
                    }
                    else
                    {
                        return b + FuncionS(a, b - 1);
                    }
                }
            }
            Console.WriteLine($"Devolucion: {FuncionS(a, b)}");
        }   // Sesion 27: Escribir las invocaciones, devaluciones, y evaluciones para obtener la devolucion impresa.
            int NumeroPerfecto(int n, int p)
        {
            if (n -1 == 1)
            {
                return n - 1;
            }
            else
            {
                if (p % (n - 1) == 0)
                {
                    return (n - 1) + NumeroPerfecto(n - 1,p);

                }
                else
                {
                    return (n - n) + NumeroPerfecto(n - 1, p);
                }
                
              
            }
        }
        
        
    }
}
