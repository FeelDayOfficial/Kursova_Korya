/* * Файл: Budget.cs
 * Опис: Модель даних для представлення бюджетного ліміту, 
 * встановленого для певної категорії витрат.
 */

namespace Kursova_Korya.Models
{
    public class Budget
    {
        /* Назва категорії та сума встановленого обмеження */
        public string Category { get; set; }
        public decimal Limit { get; set; }
    }
}