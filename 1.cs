using System;

namespace ArraysApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            double[] A = new double[5];
            double[,] B = new double[3, 4];
            Random rand = new Random();

            Console.WriteLine("=== ЗАПОВНЕННЯ МАСИВУ А ===");

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"Введіть елемент A[{i}]: ");
                A[i] = Convert.ToDouble(Console.ReadLine());
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    B[i, j] = Math.Round(rand.NextDouble() * 10, 1);
                }
            }

            Console.WriteLine("\n=== МАСИВ А ===");

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write(A[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("\n=== МАСИВ В ===");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write(B[i, j] + "\t");
                }
                Console.WriteLine();
            }

            double max = A[0];
            double min = A[0];
            double totalSum = 0;
            double totalProduct = 1;
            double evenSumA = 0;
            double oddColumnsSumB = 0;

            for (int i = 0; i < A.Length; i++)
            {
                totalSum += A[i];
                totalProduct *= A[i];

                if (A[i] > max) max = A[i];
                if (A[i] < min) min = A[i];
                if (A[i] % 2 == 0)
                {
                    evenSumA += A[i];
                }
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    totalSum += B[i, j];
                    totalProduct *= B[i, j];

                    if (B[i, j] > max) max = B[i, j];
                    if (B[i, j] < min) min = B[i, j];
                    if (j % 2 != 0)
                    {
                        oddColumnsSumB += B[i, j];
                    }
                }
            }

            Console.WriteLine("\n=== РЕЗУЛЬТАТИ РОЗРАХУНКІВ ===");
            Console.WriteLine($"Загальний максимальний елемент: {max}");
            Console.WriteLine($"Загальний мінімальний елемент: {min}");
            Console.WriteLine($"Загальна сума всіх елементів: {Math.Round(totalSum, 2)}");
            Console.WriteLine($"Загальний добуток усіх елементів: {totalProduct}");
            Console.WriteLine($"Сума парних елементів масиву А: {evenSumA}");
            Console.WriteLine($"Сума елементів непарних стовпців масиву В: {Math.Round(oddColumnsSumB, 2)}");

            Console.ReadLine();
        }
    }
}