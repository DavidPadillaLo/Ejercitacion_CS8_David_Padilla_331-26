using System;

namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sesion 25: Introduccion a la recursividad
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
                  Caso Base 
                  Caso Recursivo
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
            
            // Sesion 26: Funciones recursivas
            // Ejemplo funcion recursiva; Potencia
            int Funcion(int a, int b)
            {
                if (b == 0)
                {
                    return 1;
                }
                else
                {
                    return a*Funcion(a, b-1);
                }
            }
            Console.WriteLine($"Devolucion: {Funcion(3, 4)}");
            /*
            Invaciones          Devoluciones            Evaluaciones
            Funcion(3,4)        3 * Funcion(3,3)       3 * (27) = 81
            Funcion(3,3)        3 * Funcion(3,2)       3 * (9) = 27
            Funcion(3,2)        3 * Funcion(3,1)       3 * (3) = 9
            Funcion(3,1)        3 * Funcion(3,0)       3 * (1) = 3
            Funcion(3,0)        1                     1   
            */

            // Sesion 27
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
            /*
            Invaciones          Devoluciones            Evaluaciones
            FuncionS(8, 9)      8 + FuncionS(7, 9)      81
            FuncionS(7, 9)      7 + FuncionS(6, 9)      73
            FuncionS(6, 9)      6 + FuncionS(5, 9)      66
            FuncionS(5, 9)      5 + FuncionS(4, 9)      60
            FuncionS(4, 9)      4 + FuncionS(3, 9)      55
            FuncionS(3, 9)      3 + FuncionS(2, 9)      51
            FuncionS(2, 9)      2 + FuncionS(1, 9)      48
            FuncionS(1, 9)      1 + FuncionS(0, 9)      46
            FuncionS(0, 9)      9 + FuncionS(0, 8)      45
            FuncionS(0, 8)      8 + FuncionS(0, 7)      36
            FuncionS(0, 7)      7 + FuncionS(0, 6)      28
            FuncionS(0, 6)      6 + FuncionS(0, 5)      21
            FuncionS(0, 5)      5 + FuncionS(0, 4)      15
            FuncionS(0, 4)      4 + FuncionS(0, 3)      10
            FuncionS(0, 3)      3 + FuncionS(0, 2)      6
            FuncionS(0, 2)      2 + FuncionS(0, 1)      3
            FuncionS(0, 1)      1 + FuncionS(0, 0)      1
            FuncionS(0, 0)      0
            */
                

            // Ejemplo 2:
            int m = 8;
            int FuncionR(int m, int i)
            {
                if (i == 0) // Caso Base
                {
                    return 1;
                }
                else // Caso Recursivo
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

            /*
            Invaciones          Devoluciones            Evaluaciones
            Funcion(8, 8)       1 + Funcion(8, 7)       1 + (4) = 5
            Funcion(8, 7)       0 + Funcion(8, 6)       0 + (4) = 4
            Funcion(8, 6)       0 + Funcion(8, 5)       0 + (4) = 4
            Funcion(8, 5)       1 + Funcion(8, 4)       0 + (4) = 4
            Funcion(8, 4)       1 + Funcion(8, 3)       1 + (3) = 4
            Funcion(8, 3)       0 + Funcion(8, 2)       0 + (3) = 3
            Funcion(8, 2)       1 + Funcion(8, 1)       1 + (2) = 3 
            Funcion(8, 1)       1 + Funcion(8, 0)       1 + 1 = 2
            Funcion(8, 0)       1          
            */

            // Proyecto: 
            int NumeroPerfecto(int n, int p)
            {
                if ((n - 1 == 1))
                {
                    return 1;
                }
                else
                {
                    if (p % (n-1) == 0)
                    {
                        return (n - 1) + NumeroPerfecto(n - 1, p);
                    }
                    else
                    {
                        return (n - n) + NumeroPerfecto(n - 1, p);
                    }
                }
            }

            Console.WriteLine($"Devolucion: {NumeroPerfecto(28,28)}");
            /*
            Invocaciones        Devoluciones        Evaluaciones
            NP(28,28)           0 + NP(27,28)       28
            NP(27,28)           0 + NP(26,28)       28
            NP(26,28)           0 + NP(25,28)       28
            NP(25,28)           0 + NP(24,28)       28
            NP(24,28)           0 + NP(23,28)       28
            NP(23,28)           0 + NP(22,28)       28
            NP(22,28)           0 + NP(21,28)       28
            NP(21,28)           0 + NP(20,28)       28
            NP(20,28)           0 + NP(19,28)       28
            NP(19,28)           0 + NP(18,28)       28
            NP(18,28)           0 + NP(17,28)       28
            NP(17,28)           0 + NP(16,28)       28
            NP(16,28)           0 + NP(15,28)       28
            NP(15,28)           14 + NP(14,28)      28 
            NP(14,28)           0 + NP(13,28)       14
            NP(13,28)           0 + NP(12,28)       14
            NP(12,28)           0 + NP(11,28)       14
            NP(11,28)           0 + NP(10,28)       14
            NP(10,28)           0 + NP(9,28)        14
            NP(9,28)            0 + NP(8,28)        14     
            NP(8,28)            7 + NP(7,28)        14
            NP(7,28)            0 + NP(6,28)        7
            NP(6,28)            0 + NP(5,28)        7
            NP(5,28)            4 + NP(4,28)        7
            NP(4,28)            0 + NP(3,28)        3
            NP(3,28)            2 + NP(2,28)        3
            NP(2,28)            1
            */

        }
    }
}