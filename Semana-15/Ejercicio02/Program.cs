using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] n = new int[3, 4] { {12, 10, 18, 12},
                                      {13, 14, 18, 8},
                                      {14, 15, 18, 10} };
            int suma = 0;
            // Mostrar la suma de elementos por cada fila
            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                suma = 0;
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    suma += n[fila, columna];
                }
                // Imprimir la suma que corresponde a la fila 0
                Console.WriteLine($"Suma fila {fila}: {suma}");
            }
        }
    }
}
