/* * Файл: AuthService.cs
 * Опис: Сервіс для керування автентифікацією користувачів, 
 * валідацією паролів та реєстрацією нових акаунтів.
 */

using Microsoft.Data.Sqlite;
using Kursova_Korya.Models;
using System.Text.RegularExpressions;
using System;

namespace Kursova_Korya.Services
{
    public class AuthService
    {
        /* Валідація пароля на відповідність вимогам безпеки за допомогою регулярних виразів */
        public bool IsPasswordValid(string password)
        {
            var hasNumber = new Regex(@"[0-9]+");
            var hasUpperChar = new Regex(@"[A-Z]+");
            var hasMinimum6Chars = new Regex(@".{6,}");

            return hasNumber.IsMatch(password) &&
                   hasUpperChar.IsMatch(password) &&
                   hasMinimum6Chars.IsMatch(password);
        }

        /* Перевірка облікових даних користувача в базі даних */
        public User Login(string username, string password)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
                var cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Username = reader["Username"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        /* Реєстрація нового користувача та ініціалізація стандартних категорій */
        public void Register(string username, string password)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("INSERT INTO Users (Username, Password) VALUES (@u, @p); SELECT last_insert_rowid();", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                int newUserId = Convert.ToInt32(cmd.ExecuteScalar());
                Database.SeedDefaultCategories(newUserId);
            }
        }
    }
}