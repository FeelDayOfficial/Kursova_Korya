namespace Kursova_Korya.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblPass = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblUser
            this.lblUser.Text = "Логін:";
            this.lblUser.Location = new System.Drawing.Point(30, 20);
            this.lblUser.Size = new System.Drawing.Size(100, 20);

            // txtUser
            this.txtUser.Location = new System.Drawing.Point(30, 40);
            this.txtUser.Size = new System.Drawing.Size(200, 20);

            // lblPass
            this.lblPass.Text = "Пароль:";
            this.lblPass.Location = new System.Drawing.Point(30, 70);
            this.lblPass.Size = new System.Drawing.Size(100, 20);

            // txtPass
            this.txtPass.Location = new System.Drawing.Point(30, 90);
            this.txtPass.Size = new System.Drawing.Size(200, 20);
            this.txtPass.PasswordChar = '*';

            // btnLogin
            this.btnLogin.Text = "Увійти";
            this.btnLogin.Location = new System.Drawing.Point(30, 130);
            this.btnLogin.Size = new System.Drawing.Size(90, 30);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // btnRegister
            this.btnRegister.Text = "Реєстрація";
            this.btnRegister.Location = new System.Drawing.Point(140, 130);
            this.btnRegister.Size = new System.Drawing.Size(90, 30);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // LoginForm
            this.ClientSize = new System.Drawing.Size(260, 200);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnRegister);
            this.Text = "Авторизація";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}