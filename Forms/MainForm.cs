/* * Файл: MainForm.cs
 * Опис: Головна форма додатка, що реалізує основний функціонал обліку фінансів,
 * керування категоріями та моніторингу лімітів.
 */

using System;
using System.Windows.Forms;
using Kursova_Korya.Services;
using Microsoft.Data.Sqlite;

namespace Kursova_Korya.Forms
{
    public partial class MainForm : Form
    {
        private FinanceService service;
        private int userId;

        /* Конструктор форми та ініціалізація сервісів */
        public MainForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            service = new FinanceService(userId);
        }

        /* Початкове завантаження списків при відкритті форми */
        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshCategories();
            LoadData();
        }

        /* Оновлення списків категорій у випадаючих списках */
        private void RefreshCategories()
        {
            cmbIncomeCat.DataSource = service.GetCategories(true);
            cmbExpenseCat.DataSource = service.GetCategories(false);
            cmbExpenseCat.SelectedIndex = -1;
            lblLimitDisplay.Text = "Ліміт: не обрано";
        }

        /* Створення та збереження нової кастомної категорії користувача */
        private void btnAddCustomCategory_Click(object sender, EventArgs e)
        {
            string newCat = txtNewCategory.Text.Trim();
            if (string.IsNullOrEmpty(newCat)) return;

            bool isIncome = rbIncomeType.Checked;

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new SqliteCommand("INSERT INTO Categories (UserId, Name, IsIncome) VALUES (@u, @n, @i)", conn);
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@n", newCat);
                cmd.Parameters.AddWithValue("@i", isIncome ? 1 : 0);
                cmd.ExecuteNonQuery();
            }

            txtNewCategory.Clear();
            RefreshCategories();
            MessageBox.Show($"Категорію '{newCat}' додано!");
        }

        /* Відображення ліміту при зміні вибраної категорії витрат */
        private void cmbExpenseCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbExpenseCat.SelectedItem != null)
            {
                string category = cmbExpenseCat.SelectedItem.ToString();
                decimal limit = service.GetBudgetLimit(category);
                lblLimitDisplay.Text = limit > 0 ? $"Ліміт: {limit} грн" : "Ліміт: не встановлено";
            }
        }

        /* Додавання транзакції доходу */
        private void btnAddIncome_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal val) && cmbIncomeCat.SelectedItem != null)
            {
                service.AddTransaction(val, cmbIncomeCat.Text, true);
                LoadData();
            }
        }

        /* Додавання транзакції витрати та оновлення статусу лімітів */
        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal val) && cmbExpenseCat.SelectedItem != null)
            {
                service.AddTransaction(val, cmbExpenseCat.Text, false);
                LoadData();
                cmbExpenseCat_SelectedIndexChanged(null, null);
            }
        }

        /* Встановлення або оновлення бюджетного ліміту для категорії */
        private void btnBudget_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal val) && cmbExpenseCat.SelectedItem != null)
            {
                service.SetBudget(cmbExpenseCat.Text, val);
                MessageBox.Show("Бюджет оновлено!");
                cmbExpenseCat_SelectedIndexChanged(null, null);
            }
        }

        /* Завантаження та відображення історії транзакцій у списку */
        private void LoadData()
        {
            listBox1.Items.Clear();
            foreach (var t in service.GetTransactions()) listBox1.Items.Add(t);
        }
    }
}