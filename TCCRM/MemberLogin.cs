using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCCRM
{
    public partial class MemberLogin : UserControl
    {
        bool passwordVisible = false; 

        // Connection String
        string connectionString = "server=localhost;database=togetherculturecrm;user=root;password=";
        public MemberLogin()
        {
            InitializeComponent();
        }

        public event Action<LoggedInMember> OnLoginSuccess;
        public event Action OnSwitchToSignup;

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if(txtEmail.Text == "Email")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.Black;
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                txtEmail.Text = "Email";
                txtEmail.ForeColor= Color.Gray;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Enter Password")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor= Color.Black;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                txtPassword.Text = "Enter Password";
                txtPassword.ForeColor= Color.Gray;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            var db = new DatabaseOperations("localhost", "togetherculturecrm", "root", "");

            LoggedInMember loggedIn = db.ValidateMember(email, password);

            if (loggedIn != null)
            {
                // Open MemberHome with the specific member
                MessageBox.Show("Member Logged In Successfully");
                OnLoginSuccess?.Invoke(loggedIn);
            }
            else
            {
                MessageBox.Show("Invalid login Details");
            }
            
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            passwordVisible = !passwordVisible;
            txtPassword.UseSystemPasswordChar = !passwordVisible;

            // Update Icon
            btnTogglePassword.Image = passwordVisible
                ? Properties.Resources.eyeC
                : Properties.Resources.eye1;
        }

        private void txtSignup_Click(object sender, EventArgs e)
        {
            OnSwitchToSignup?.Invoke();
        }
    }
}
