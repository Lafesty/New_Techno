using New_Technologies;
using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace New_Technologies
{
    public partial class Main: Form
    {
        public Main()
        {
            InitializeComponent();
            label1.Text = LoginForm.CurrentUserName;


            button1.Visible = (LoginForm.CurrentUserRole == "Администратор");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            History historyForm = new History();
            historyForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Products productsForm = new Products();
            productsForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoginForm.Logout();

            LoginForm loginForm = new LoginForm();
            loginForm.Show();

            this.Close();
        }
    }
}