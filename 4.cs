using System;

namespace MatrixOperationsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int[,] matrixA = new int[2, 2];
            int[,] matrixB = new int[2, 2];
            int[,] result = new int[2, 2];

            Console.WriteLine("=== ВВЕДЕННЯ МАТРИЦІ А ===");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    matrixA[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("\n=== ВВЕДЕННЯ МАТРИЦІ В ===");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"B[{i},{j}] = ");
                    matrixB[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("\nМатриця А:");
            PrintMatrix(matrixA);
            Console.WriteLine("Матриця В:");
            PrintMatrix(matrixB);
            Console.Write("\nВведіть число для множення матриці А: ");
            int number = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    result[i, j] = matrixA[i, j] * number;
                }
            }

            Console.WriteLine($"\nРезультат множення матриці А на {number}:");
            PrintMatrix(result);
            for (int i = 0; i < 2; i++)
            {

                for (int j = 0; j < 2; j++)
                {
                    result[i, j] = matrixA[i, j] + matrixB[i, j];
                }

            }

            Console.WriteLine("\nРезультат додавання матриць (А + В):");
            PrintMatrix(result);
            result[0, 0] = (matrixA[0, 0] * matrixB[0, 0]) + (matrixA[0, 1] * matrixB[1, 0]);
            result[0, 1] = (matrixA[0, 0] * matrixB[0, 1]) + (matrixA[0, 1] * matrixB[1, 1]);
            result[1, 0] = (matrixA[1, 0] * matrixB[0, 0]) + (matrixA[1, 1] * matrixB[1, 0]);
            result[1, 1] = (matrixA[1, 0] * matrixB[0, 1]) + (matrixA[1, 1] * matrixB[1, 1]);
            Console.WriteLine("\nРезультат добутку матриць (А * В):");
            PrintMatrix(result);
            Console.ReadLine();
        }

        static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}