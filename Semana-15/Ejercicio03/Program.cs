using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int canAprobados = 0, canDesaprobados = 0;
            // Arreglo de 3 filas y 4 columnas sin valores iniciales
            int[,] n = new int[3,4];
            // Llenamos el arreglo con aleatorios de 0 a 20
            for(int fila = 0;  fila < n.GetLength(0); fila++)
            {
                for(int columna = 0; columna < n.GetLength(1); columna++)
                {
                    n[fila, columna] = rnd.Next(0,21);
                }
            }
            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    Console.Write(n[fila, columna]+"\t");
                }
                Console.WriteLine();
            }
            // Mostrar la cantidad de aprobados y desaprobados
            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    if (n[fila,columna] >= 12)
                        canAprobados++;
                    else
                        canDesaprobados++;
                }
                // Terminó el recorrido de una fila
                Console.WriteLine($"\nAprobados fila {fila}: {canAprobados}");
                Console.WriteLine($"Desaprobados fila {fila}: {canDesaprobados}\n");
                canAprobados = 0;
                canDesaprobados = 0;
            }
        }
    }
}
