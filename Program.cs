using System;
namespace CS8
{
    class Program
    {
        // Funcion principal
        static void Main(string[]args)
        {
            // Sesion 25: Introduccion a la recursividad
            int producto = 1;
            // Inicializacion
            int i = 4;
            while (i >= 1) // Expresion: T
            {
                producto *= i;
                i -= 1;
            }
            Console.WriteLine($"Factorial: {producto}");
            // Recursividad: Cualidad de recursivo.
            // Recursivo: [Algo] que se contiene a si mismo un numero indefinido de veces.
            // Funcion recursiva: Funcion que se contiene a si misma.
            // Sintaxis: Funcion recursiva
            /*
            tipo_dato_devuelto identificador_funcion (parametros)
            {
                caso base
                caso recursivo
            }
            */
            // Ejemplo 1: Funcion recursiva
            int Factorial (int n)
            {
                if (n == 1) // caso base
                {
                    return 1;
                }
                else // caso recursivo
                {
                    return n * Factorial (n - 1);
                }
            // n! = n (n -1)!
            // 1! = 1
            // 0! = 1
            }
            Console.WriteLine($"Factorial: {Factorial(4)}");
            /* 
            Invocaciones     Devoluciones         Evaluaciones
            Factorial (5)    5 * Factorial (4)    5 * 24 = 120 // resultado el de la primera linea
            Factorial (4)    4 * Factorial (3)    4 * 6 = 24
            Factorial (3)    3 * Factorial (2)    3 * 2 = 6
            Factorial (2)    2 * Factorial (1)    2 * 1 = 2
            Factorial (1)    1 * Factorial (0)    1 * 1 = 1
            Factorial (0)           1                  1       // caso base            

            */
            int funcion (int a, int b)
            {
                // caso base
                if (b == 0)
                {
                    return 1;
                }
                // caso recursivo
                else
                {
                    return a * funcion (a, b-1);
                }
            }
            Console.WriteLine($"Devolucion: {funcion(3, 4)}");
            /*
            Invocaciones    Devoluciones        Evaluaciones
            funcion(3, 4)   3 * funcion(3, 3)   3 * 3 * 3 * 3 = 81
            funcion(3, 3)   3 * funcion(3, 2)   3 * 3 * 3  = 27 
            funcion(3, 2)   3 * funcion(3, 1)   3 * 3  = 9
            funcion(3, 1)   3 * funcion(3, 0)   3 * 1 = 3
            funcion(3, 0)           1           1
            */
            // Sesion 27: Funciones recursivas
            // Marcel 331-12
            int m = 8;
            // Definicion
            int FuncionR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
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
            // Invocacion e impresion
            Console.WriteLine($"Devolucion: {FuncionR(m, m)}");
            /*
            Invocaciones    Devoluciones Evaluaciones 
            FuncionR(8, 8)  1 + (8, 7)   1 + 3 = 4 
            FuncionR(8, 7)  0 + (8, 6)   0 + 3 = 3
            FuncionR(8, 6)  0 + (8, 5)   0 + 3 = 3
            FuncionR(8, 5)  0 + (8, 4)   0 + 3 = 3
            FuncionR(8, 4)  1 + (8, 3)   1 + 2 = 3
            FuncionR(8, 3)  0 + (8, 2)   0 + 2 = 2
            FuncionR(8, 2)  1 + (8, 1)   1 + 1 = 2  
            FuncionR(8, 1)       1           1
            */
        }
    }
}