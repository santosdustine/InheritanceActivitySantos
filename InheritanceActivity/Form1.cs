using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InheritanceActivity
{
    public partial class Form1 : Form
    {

        private Administrator currentAdmin;
        public Form1()
        {
            InitializeComponent();

            currentAdmin = new Administrator("Juan", "admin1", "admin123");

            txtUser.Text = currentAdmin.getAdminName();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string password = txtPassword.Text;

            if (currentAdmin.VerifyLogin(user, password))
            {
                MessageBox.Show("Login Successful! Welcome " + currentAdmin.getAdminName() + ".",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Invalid User ID or Password",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdatePass_Click(object sender, EventArgs e)
        {
            string newPassword = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please enter a valid password");
                return;
            }
            currentAdmin.updatePassword(newPassword);
        }
    }
}
