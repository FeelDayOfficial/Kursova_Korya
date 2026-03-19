namespace Kursova_Korya.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblInfo
            this.lblInfo.Text = "Створення нового акаунту";
            this.lblInfo.Location = new System.Drawing.Point(30, 20);
            this.lblInfo.Size = new System.Drawing.Size(200, 20);

            // txtUser (Placeholder: Username)
            this.txtUser.Location = new System.Drawing.Point(30, 50);
            this.txtUser.Size = new System.Drawing.Size(180, 20);

            // txtPass (Placeholder: Password)
            this.txtPass.Location = new System.Drawing.Point(30, 90);
            this.txtPass.Size = new System.Drawing.Size(180, 20);
            this.txtPass.PasswordChar = '*';

            // btnRegister
            this.btnRegister.Text = "Зареєструватися";
            this.btnRegister.Location = new System.Drawing.Point(30, 130);
            this.btnRegister.Size = new System.Drawing.Size(180, 30);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // RegisterForm
            this.ClientSize = new System.Drawing.Size(240, 190);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.btnRegister);
            this.Text = "Реєстрація";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}