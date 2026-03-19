/* * Файл: FinanceService.cs
 * Опис: Сервіс для управління фінансовими операціями, категоріями,
 * історією транзакцій та контролю бюджетних лімітів.
 */

using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;
using Kursova_Korya.Models;

namespace Kursova_Korya.Services
{
    public class FinanceService
    {
        private int userId;
        public FinanceService(int userId) => this.userId = userId;

        /* Отримання списку категорій залежно від типу (дохід/витрата) */
        public List<string> GetCategories(bool isIncome)
        {
            var list = new List<string>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT Name FROM Categories WHERE UserId=@u AND IsIncome=@i", conn);
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@i", isIncome ? 1 : 0);
                using (var r = cmd.ExecuteReader()) { while (r.Read()) list.Add(r.GetString(0)); }
            }
            return list;
        }

        /* Отримання встановленого ліміту бюджету для конкретної категорії */
        public decimal GetBudgetLimit(string category)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT BudgetLimit FROM Budgets WHERE UserId=@u AND Category=@c", conn);
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@c", category);
                var res = cmd.ExecuteScalar();
                return res != null ? System.Convert.ToDecimal(res) : 0;
            }
        }

        /* Додавання нової транзакції та перевірка ліміту для витрат */
        public void AddTransaction(decimal amount, string category, bool isIncome)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("INSERT INTO Transactions (UserId, Amount, Category, Date, IsIncome) VALUES (@u, @a, @c, @d, @i)", conn);
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@a", (double)amount);
                cmd.Parameters.AddWithValue("@c", string.IsNullOrWhiteSpace(category) ? "Загальне" : category);
                cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@i", isIncome ? 1 : 0);
                cmd.ExecuteNonQuery();
            }
            if (!isIncome) CheckBudget(category);
        }

        /* Завантаження повної історії транзакцій користувача */
        public List<Transaction> GetTransactions()
        {
            var list = new List<Transaction>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT Amount, Category, Date, IsIncome FROM Transactions WHERE UserId=@u ORDER BY Date DESC", conn);
                cmd.Parameters.AddWithValue("@u", userId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Transaction
                        {
                            Amount = Convert.ToDecimal(r["Amount"]),
                            Category = r["Category"].ToString(),
                            Date = DateTime.Parse(r["Date"].ToString()),
                            IsIncome = r.GetInt32(3) == 1
                        });
                    }
                }
            }
            return list;
        }

        /* Встановлення або оновлення ліміту бюджету для категорії */
        public void SetBudget(string category, decimal limit)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var del = new SqliteCommand("DELETE FROM Budgets WHERE UserId=@u AND Category=@c", conn);
                del.Parameters.AddWithValue("@u", userId);
                del.Parameters.AddWithValue("@c", category);
                del.ExecuteNonQuery();

                var ins = new SqliteCommand("INSERT INTO Budgets (UserId, Category, BudgetLimit) VALUES (@u, @c, @l)", conn);
                ins.Parameters.AddWithValue("@u", userId);
                ins.Parameters.AddWithValue("@c", category);
                ins.Parameters.AddWithValue("@l", (double)limit);
                ins.ExecuteNonQuery();
            }
        }

        /* Перевірка перевищення ліміту та виведення попередження */
        private void CheckBudget(string category)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmdSum = new SqliteCommand("SELECT SUM(Amount) FROM Transactions WHERE UserId=@u AND Category=@c AND IsIncome=0", conn);
                cmdSum.Parameters.AddWithValue("@u", userId);
                cmdSum.Parameters.AddWithValue("@c", category);
                var totalSpent = Convert.ToDecimal(cmdSum.ExecuteScalar() ?? 0);

                var cmdLim = new SqliteCommand("SELECT BudgetLimit FROM Budgets WHERE UserId=@u AND Category=@c", conn);
                cmdLim.Parameters.AddWithValue("@u", userId);
                cmdLim.Parameters.AddWithValue("@c", category);
                var limitObj = cmdLim.ExecuteScalar();

                if (limitObj != null)
                {
                    decimal limit = Convert.ToDecimal(limitObj);
                    if (totalSpent > limit)
                    {
                        MessageBox.Show($"⚠️ ПЕРЕВИЩЕННЯ БЮДЖЕТУ!\nКатегорія: {category}\nЛіміт: {limit} грн\nВитрачено: {totalSpent} грн", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }
    }
}