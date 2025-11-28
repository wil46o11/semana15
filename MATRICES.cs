using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIBLIOTECA15
{
    public class MATRICES
    {
        int[,] matriznumeros = new int[10, 10];
        int[,] matriznumeros2 = new int[10, 10];
        int[] vectornumeros= new int[10];
        
        public void insertar()
        {
            for (int i = 0; i < matriznumeros.GetLength(0); i++) {
                for (int j = 0; j < matriznumeros.GetLength(1); j++) {
                    if (i == j)
                    {
                        matriznumeros[i, j] = 1;
                    }

                }
            }
        }
        public void mostrar() {
            for (int i = 0; i < matriznumeros.GetLength(0); i++)
            {
                for (int j = 0; j < matriznumeros.GetLength(1); j++)
                {
                    if (i == j)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(matriznumeros[i, j] + " ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write(matriznumeros[i, j] + " ");
                    }
                }
                Console.WriteLine();
            }
        }
        
    }
}
