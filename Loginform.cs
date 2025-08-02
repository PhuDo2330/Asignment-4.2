using System;
using System.Windows.Forms;

namespace Asignment_4._2
{
    public partial class LoginForm : Form
    {
        private TextBox txtUser, txtPass;
        private Button btnLogin;

        public LoginForm()
        {
            InitializeComponent();
            SetupLoginForm();
        }

        private void SetupLoginForm()
        {
            this.Text = "Teacher Login";
            this.Size = new System.Drawing.Size(300, 200);

            Label lblUser = new Label { Text = "User ID:", Location = new System.Drawing.Point(20, 20) };
            txtUser = new TextBox { Location = new System.Drawing.Point(100, 20), Width = 150 };

            Label lblPass = new Label { Text = "Password:", Location = new System.Drawing.Point(20, 60) };
            txtPass = new TextBox { Location = new System.Drawing.Point(100, 60), Width = 150, PasswordChar = '*' };

            btnLogin = new Button { Text = "Login", Location = new System.Drawing.Point(100, 100) };
            btnLogin.Click += BtnLogin_Click;

            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "Teacher" && txtPass.Text == "Admin")
            {
                StudentForm studentForm = new StudentForm();
                studentForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!");
            }
        }
    }
}
