using System;
using System.Text;

namespace SampleDatabaseWalkthrough
{
    public static class CryptoHelper
    {
        // Алфавит для шифрования (русский + английский)
        private const string Alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯabcdefghijklmnopqrstuvwxyz0123456789";

        // Шифрование Цезаря (сдвиг на 3 символа)
        public static string Encrypt(string input, int shift = 3)
        {
            if (string.IsNullOrEmpty(input)) return input;

            StringBuilder result = new StringBuilder();
            foreach (char c in input)
            {
                int index = Alphabet.IndexOf(char.ToUpper(c));
                if (index >= 0)
                {
                    // Находим новую позицию
                    int newIndex = (index + shift) % Alphabet.Length;
                    char newChar = Alphabet[newIndex];

                    // Если оригинал был в нижнем регистре, возвращаем нижний регистр
                    if (char.IsLower(c)) newChar = char.ToLower(newChar);
                    result.Append(newChar);
                }
                else
                {
                    result.Append(c); // Пробелы, скобки, плюсы оставляем как есть
                }
            }
            return result.ToString();
        }

        // Дешифрование Цезаря (сдвиг назад на 3 символа)
        public static string Decrypt(string input, int shift = 3)
        {
            if (string.IsNullOrEmpty(input)) return input;
            // Дешифрование - это шифрование со сдвигом в обратную сторону
            return Encrypt(input, Alphabet.Length - (shift % Alphabet.Length));
        }
    }
}