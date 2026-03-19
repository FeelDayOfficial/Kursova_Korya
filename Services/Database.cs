/* * Файл: Database.cs
 * Опис: Статичний клас для керування базою даних SQLite, що відповідає за 
 * ініціалізацію таблиць та налаштування початкових даних.
 */

using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace Kursova_Korya.Services
{
    public static class Database
    {
        private static string connectionString = "Data Source=finance.db";

        /* Створення об'єкта підключення до бази даних */
        public static SqliteConnection GetConnection() => new SqliteConnection(connectionString);

        /* Створення необхідних таблиць у базі даних при першому запуску */
        public static void Initialize()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                new SqliteCommand("CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT, Password TEXT)", conn).ExecuteNonQuery();
                new SqliteCommand("CREATE TABLE IF NOT EXISTS Transactions (Id INTEGER PRIMARY KEY AUTOINCREMENT, UserId INTEGER, Amount REAL, Category TEXT, Date TEXT, IsIncome INTEGER)", conn).ExecuteNonQuery();
                new SqliteCommand("CREATE TABLE IF NOT EXISTS Budgets (Id INTEGER PRIMARY KEY AUTOINCREMENT, UserId INTEGER, Category TEXT, BudgetLimit REAL)", conn).ExecuteNonQuery();
                new SqliteCommand("CREATE TABLE IF NOT EXISTS Categories (Id INTEGER PRIMARY KEY AUTOINCREMENT, UserId INTEGER, Name TEXT, IsIncome INTEGER)", conn).ExecuteNonQuery();
            }
        }

        /* Заповнення бази даних стандартним набором категорій для нового користувача */
        public static void SeedDefaultCategories(int userId)
        {
            var defaults = new List<(string Name, int IsIncome)> {
                ("Зарплата", 1), ("Стипендія", 1), ("Подарунок", 1),
                ("Продукти", 0), ("Транспорт", 0), ("Розваги", 0), ("Комуналка", 0)
            };

            using (var conn = GetConnection())
            {
                conn.Open();
                foreach (var cat in defaults)
                {
                    var cmd = new SqliteCommand("INSERT INTO Categories (UserId, Name, IsIncome) VALUES (@u, @n, @i)", conn);
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@n", cat.Name);
                    cmd.Parameters.AddWithValue("@i", cat.IsIncome);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}