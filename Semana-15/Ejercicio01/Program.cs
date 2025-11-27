using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valor_1, nro_filas, nro_columnas, suma = 0, mayor = 0;
            double promedio;
            // Arreglo bidimensional con valores fijos
            int[,] n = new int[3, 4] { {12, 10, 18, 12},
                                      {13, 14, 18, 8},
                                      {14, 15, 18, 10} };
            int menor = n[0,0];
            // Extraemos el valor de la fila 2 columna 3
            valor_1 = n[2, 3];
            Console.WriteLine(valor_1);

            // n.GetLength(0) retorna el nro de filas
            nro_filas = n.GetLength(0);
            // n.GetLength(1) retorna el nro de columnas
            nro_columnas = n.GetLength(1);

            Console.WriteLine($"Nro de filas: {nro_filas}");
            Console.WriteLine($"Nro de columnas: {nro_columnas}\n");

            // Recorremos el arreglo
            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                // Recorre las columnas por cada fila
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    Console.Write(n[fila, columna] + "\t");
                }
                // Terminó el recorrido de una fila
                Console.WriteLine();
            }

            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    // Calculamos el mayor
                    suma += n[fila, columna];

                    // Calculamos el mayor
                    if (n[fila,columna] > mayor)
                        mayor = n[fila,columna];

                    // Calculamos el menor
                    if (n[fila, columna] < menor)
                        menor = n[fila, columna];
                }
            }
            promedio = 1.0*suma/n.Length;

            Console.WriteLine($"\nSuma: {suma}");
            Console.WriteLine($"Promedio: {promedio}");
            Console.WriteLine($"Mayor: {mayor}");
            Console.WriteLine($"Menor: {menor}");

        }
    }
}
