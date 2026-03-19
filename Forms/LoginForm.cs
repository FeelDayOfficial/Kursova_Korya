/* * Файл: LoginForm.cs
 * Опис: Клас форми авторизації, що забезпечує вхід користувача в систему 
 * та перехід до вікна реєстрації.
 */

using System;
using System.Windows.Forms;
using Kursova_Korya.Services;

namespace Kursova_Korya.Forms
{
    public partial class LoginForm : Form
    {
        AuthService auth = new AuthService();
        public LoginForm() => InitializeComponent();

        /* Обробка входу користувача */
        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = auth.Login(txtUser.Text, txtPass.Text);
            if (user != null)
            {
                new MainForm(user.Id).Show();
                this.Hide();
            }
            else MessageBox.Show("Невірний логін або пароль!");
        }

        /* Відкриття форми для реєстрації */
        private void btnRegister_Click(object sender, EventArgs e) => new RegisterForm().ShowDialog();
    }
}