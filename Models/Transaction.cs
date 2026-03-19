/* * Файл: Transaction.cs
 * Опис: Модель даних, що представляє фінансову транзакцію 
 * (дохід або витрату) в системі.
 */

using System;

namespace Kursova_Korya.Models
{
    public class Transaction
    {
        /* Основні властивості фінансової операції */
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsIncome { get; set; }

        /* Форматування об'єкта транзакції для відображення у списках */
        public override string ToString()
        {
            string type = IsIncome ? "[+]" : "[-]";
            return $"{Date:dd.MM HH:mm} | {type} {Amount} грн | {Category}";
        }
    }
}