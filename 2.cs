using System;

namespace MatrixMinMaxSumApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int size = 5;
            int[,] matrix = new int[size, size];
            Random rand = new Random();
            Console.WriteLine("=== ЗГЕНЕРОВАНА МАТРИЦЯ 5х5 ===");

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    matrix[i, j] = rand.Next(-100, 101);
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            int minVal = matrix[0, 0];
            int maxVal = matrix[0, 0];
            int minPos = 0;
            int maxPos = 0;

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    int currentPos = i * size + j;

                    if (matrix[i, j] < minVal)
                    {
                        minVal = matrix[i, j];
                        minPos = currentPos;
                    }

                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxPos = currentPos;
                    }
                }
            }

            Console.WriteLine($"\nМінімум: {minVal} (позиція {minPos})");
            Console.WriteLine($"Максимум: {maxVal} (позиція {maxPos})");
            int startPos = minPos;
            int endPos = maxPos;

            if (startPos > endPos)
            {
                int temp = startPos;
                startPos = endPos;
                endPos = temp;
            }

            int sum = 0;
            Console.WriteLine("\nЕлементи, що увійшли в суму:");

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    int currentPos = i * size + j;

                    if (currentPos > startPos && currentPos < endPos)
                    {
                        Console.Write(matrix[i, j] + " ");
                        sum += matrix[i, j];
                    }
                }
            }

            Console.WriteLine($"\n\nСума елементів між мін і макс: {sum}");
            Console.ReadLine();
        }
    }
}