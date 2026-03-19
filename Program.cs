/* * Файл: Program.cs
 * Опис: Головна точка входу в програму, що ініціалізує базу даних 
 * та запускає графічний інтерфейс користувача.
 */

using System;
using System.Windows.Forms;
using Kursova_Korya.Services;
using Kursova_Korya.Forms;

namespace Kursova_Korya
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            /* Початкова ініціалізація структури бази даних */
            Database.Initialize();

            /* Налаштування візуальних стилів та запуск форми входу */
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}