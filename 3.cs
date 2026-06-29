using System;

namespace CaesarCipherApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string upperAlphabet = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
            string lowerAlphabet = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя";

            Console.Write("Введіть текст українською мовою: ");
            string text = Console.ReadLine();

            Console.Write("Введіть крок зсуву (наприклад, 3): ");
            int key = Convert.ToInt32(Console.ReadLine());
            key = key % 33;
            string encryptedText = "";

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                int upperIndex = upperAlphabet.IndexOf(ch);
                int lowerIndex = lowerAlphabet.IndexOf(ch);

                if (upperIndex != -1)
                {
                    int newIndex = (upperIndex + key) % 33;
                    encryptedText += upperAlphabet[newIndex];
                }

                else if (lowerIndex != -1)
                {
                    int newIndex = (lowerIndex + key) % 33;
                    encryptedText += lowerAlphabet[newIndex];
                }

                else
                {
                    encryptedText += ch;
                }
            }

            Console.WriteLine($"\nЗашифрований текст: {encryptedText}");

            string decryptedText = "";

            for (int i = 0; i < encryptedText.Length; i++)
            {
                char ch = encryptedText[i];
                int upperIndex = upperAlphabet.IndexOf(ch);
                int lowerIndex = lowerAlphabet.IndexOf(ch);

                if (upperIndex != -1)
                {
                    int newIndex = (upperIndex - key + 33) % 33;
                    decryptedText += upperAlphabet[newIndex];
                }

                else if (lowerIndex != -1)
                {
                    int newIndex = (lowerIndex - key + 33) % 33;
                    decryptedText += lowerAlphabet[newIndex];
                }

                else
                {
                    decryptedText += ch;
                }
            }

            Console.WriteLine($"Розшифрований текст: {decryptedText}");
            Console.ReadLine();
        }
    }
}