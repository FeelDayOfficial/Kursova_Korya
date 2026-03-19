namespace Kursova_Korya.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.ComboBox cmbIncomeCat;
        private System.Windows.Forms.ComboBox cmbExpenseCat;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnAddIncome;
        private System.Windows.Forms.Button btnAddExpense;
        private System.Windows.Forms.Button btnBudget;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblLimitDisplay;
        private System.Windows.Forms.Button btnLoad;

        // Нові елементи для створення категорій
        private System.Windows.Forms.TextBox txtNewCategory;
        private System.Windows.Forms.Button btnAddCustomCategory;
        private System.Windows.Forms.RadioButton rbIncomeType;
        private System.Windows.Forms.RadioButton rbExpenseType;
        private System.Windows.Forms.GroupBox groupNewCat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.cmbIncomeCat = new System.Windows.Forms.ComboBox();
            this.cmbExpenseCat = new System.Windows.Forms.ComboBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnAddIncome = new System.Windows.Forms.Button();
            this.btnAddExpense = new System.Windows.Forms.Button();
            this.btnBudget = new System.Windows.Forms.Button();
            this.lblLimitDisplay = new System.Windows.Forms.Label();
            this.btnLoad = new System.Windows.Forms.Button();
            this.txtNewCategory = new System.Windows.Forms.TextBox();
            this.btnAddCustomCategory = new System.Windows.Forms.Button();
            this.rbIncomeType = new System.Windows.Forms.RadioButton();
            this.rbExpenseType = new System.Windows.Forms.RadioButton();
            this.groupNewCat = new System.Windows.Forms.GroupBox();

            this.groupNewCat.SuspendLayout();
            this.SuspendLayout();

            // Поле суми
            this.txtAmount.Location = new System.Drawing.Point(20, 30);
            this.txtAmount.Size = new System.Drawing.Size(100, 20);

            // Доходи
            this.cmbIncomeCat.Location = new System.Drawing.Point(20, 70);
            this.cmbIncomeCat.Size = new System.Drawing.Size(120, 21);
            this.cmbIncomeCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnAddIncome.Text = " + Дохід";
            this.btnAddIncome.Location = new System.Drawing.Point(150, 68);
            this.btnAddIncome.Click += new System.EventHandler(this.btnAddIncome_Click);

            // Витрати
            this.cmbExpenseCat.Location = new System.Drawing.Point(20, 110);
            this.cmbExpenseCat.Size = new System.Drawing.Size(120, 21);
            this.cmbExpenseCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpenseCat.SelectedIndexChanged += new System.EventHandler(this.cmbExpenseCat_SelectedIndexChanged);

            this.btnAddExpense.Text = " - Витрата";
            this.btnAddExpense.Location = new System.Drawing.Point(150, 108);
            this.btnAddExpense.Click += new System.EventHandler(this.btnAddExpense_Click);

            this.lblLimitDisplay.Location = new System.Drawing.Point(20, 135);
            this.lblLimitDisplay.Text = "Ліміт: -";
            this.lblLimitDisplay.AutoSize = true;

            // Блок створення категорії
            this.groupNewCat.Text = "Своя категорія";
            this.groupNewCat.Location = new System.Drawing.Point(250, 20);
            this.groupNewCat.Size = new System.Drawing.Size(130, 120);

            this.txtNewCategory.Location = new System.Drawing.Point(10, 20);
            this.txtNewCategory.Size = new System.Drawing.Size(110, 20);

            this.rbIncomeType.Text = "Дохід";
            this.rbIncomeType.Location = new System.Drawing.Point(10, 45);
            this.rbIncomeType.Checked = true;

            this.rbExpenseType.Text = "Витрата";
            this.rbExpenseType.Location = new System.Drawing.Point(10, 65);

            this.btnAddCustomCategory.Text = "Додати";
            this.btnAddCustomCategory.Location = new System.Drawing.Point(10, 90);
            this.btnAddCustomCategory.Click += new System.EventHandler(this.btnAddCustomCategory_Click);

            this.groupNewCat.Controls.Add(txtNewCategory);
            this.groupNewCat.Controls.Add(rbIncomeType);
            this.groupNewCat.Controls.Add(rbExpenseType);
            this.groupNewCat.Controls.Add(btnAddCustomCategory);

            // Кнопки бюджету та оновлення
            this.btnBudget.Text = "Задати ліміт (з поля Сума)";
            this.btnBudget.Location = new System.Drawing.Point(20, 155);
            this.btnBudget.Size = new System.Drawing.Size(180, 25);
            this.btnBudget.Click += new System.EventHandler(this.btnBudget_Click);

            this.listBox1.Location = new System.Drawing.Point(20, 190);
            this.listBox1.Size = new System.Drawing.Size(360, 120);

            // MainForm
            this.ClientSize = new System.Drawing.Size(400, 330);
            this.Controls.Add(txtAmount);
            this.Controls.Add(cmbIncomeCat);
            this.Controls.Add(btnAddIncome);
            this.Controls.Add(cmbExpenseCat);
            this.Controls.Add(btnAddExpense);
            this.Controls.Add(lblLimitDisplay);
            this.Controls.Add(groupNewCat);
            this.Controls.Add(btnBudget);
            this.Controls.Add(listBox1);
            this.Text = "Мій Бюджет";
            this.Load += new System.EventHandler(this.MainForm_Load);

            this.groupNewCat.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}