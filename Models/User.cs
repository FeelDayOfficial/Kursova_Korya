/* * Файл: User.cs
 * Опис: Модель даних, що представляє профіль користувача 
 * в системі після успішної авторизації.
 */

namespace Kursova_Korya.Models
{
    public class User
    {
        /* Унікальний ідентифікатор та ім'я користувача */
        public int Id { get; set; }
        public string Username { get; set; }
    }
}