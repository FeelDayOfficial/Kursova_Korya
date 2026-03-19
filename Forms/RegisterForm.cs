/* * Файл: RegisterForm.cs
 * Опис: Клас форми реєстрації, що відповідає за створення нових облікових 
 * записів користувачів із перевіркою складності пароля.
 */

using System;
using System.Windows.Forms;
using Kursova_Korya.Services;

namespace Kursova_Korya.Forms
{
    public partial class RegisterForm : Form
    {
        AuthService auth = new AuthService();
        public RegisterForm() => InitializeComponent();

        /* Логіка реєстрації нового користувача та перевірка введених даних */
        private void btnRegister_Click(object sender, EventArgs e)
        {
            /* Перевірка на заповнення текстових полів */
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Заповніть усі поля!");
                return;
            }

            /* Валідація пароля за допомогою сервісу авторизації */
            if (!auth.IsPasswordValid(txtPass.Text))
            {
                MessageBox.Show("Пароль занадто простий! Потрібно: 6+ символів, 1 велика літера та 1 цифра.");
                return;
            }

            /* Реєстрація користувача та завершення роботи з формою */
            auth.Register(txtUser.Text, txtPass.Text);
            MessageBox.Show("Користувача зареєстровано успішно!");
            this.Close();
        }
    }
}