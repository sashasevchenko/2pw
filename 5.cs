using System;

namespace ArithmeticExpressionApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть арифметичний вираз (наприклад, 10+5-3): ");
            string input = Console.ReadLine();
            input = input.Replace(" ", "");
            string[] numberStrings = input.Split('+', '-');
            string[] operations = input.Split(new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' }, StringSplitOptions.RemoveEmptyEntries);

            int result = Convert.ToInt32(numberStrings[0]);

            for (int i = 0; i < operations.Length; i++)
            {
                int nextNumber = Convert.ToInt32(numberStrings[i + 1]);

                if (operations[i] == "+")
                {
                    result += nextNumber;
                }

                else if (operations[i] == "-")
                {
                    result -= nextNumber;
                }
            }

            Console.WriteLine($"Результат обчислення: {result}");
            Console.ReadLine();
        }
    }
}