using System;
using System.Windows.Forms;

namespace SampleDatabaseWalkthrough
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Инициализация конфигурации приложения (высокое DPI, стили и т.д.)
            ApplicationConfiguration.Initialize();

            // Запуск формы авторизации
            Application.Run(new Вход());
        }
    }
}