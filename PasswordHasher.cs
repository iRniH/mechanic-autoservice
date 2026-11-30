using System;
using System.Security.Cryptography;
using System.Text;

namespace SampleDatabaseWalkthrough
{
    public static class PasswordHasher
    {
        // Генерация хеша и соли
        public static (string hash, string salt) HashPassword(string password)
        {
            // Генерируем случайную соль (16 байт)
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }

            // Хешируем пароль + соль алгоритмом SHA256
            using (var sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] combinedBytes = new byte[passwordBytes.Length + saltBytes.Length];

                Buffer.BlockCopy(passwordBytes, 0, combinedBytes, 0, passwordBytes.Length);
                Buffer.BlockCopy(saltBytes, 0, combinedBytes, passwordBytes.Length, saltBytes.Length);

                byte[] hashBytes = sha256.ComputeHash(combinedBytes);

                return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
            }
        }

        // Проверка пароля
        public static bool VerifyPassword(string password, string storedHash, string storedSalt)
        {
            try
            {
                byte[] saltBytes = Convert.FromBase64String(storedSalt);

                using (var sha256 = SHA256.Create())
                {
                    byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                    byte[] combinedBytes = new byte[passwordBytes.Length + saltBytes.Length];

                    Buffer.BlockCopy(passwordBytes, 0, combinedBytes, 0, passwordBytes.Length);
                    Buffer.BlockCopy(saltBytes, 0, combinedBytes, passwordBytes.Length, saltBytes.Length);

                    byte[] hashBytes = sha256.ComputeHash(combinedBytes);
                    string computedHash = Convert.ToBase64String(hashBytes);

                    // Сравниваем строки
                    return computedHash == storedHash;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}