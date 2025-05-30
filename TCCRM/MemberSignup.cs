using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCCRM
{
    public partial class MemberSignup : UserControl
    {
        bool passwordVisible = false;

        private MemberLogin memberLogin;

        // Connection string to connect to the database
        string connectionString = "server=localhost;database=togetherculturecrm;user=root;password=";

        public MemberSignup()
        {
            InitializeComponent();
        }
        // Method to switch to Login
        public event Action OnSwitchToLogin;

        private void txtFirstName_Enter(object sender, EventArgs e)
        {
            if (txtFirstName.Text == "FirstName")
            {
                txtFirstName.Text = "";
                txtFirstName.ForeColor = Color.Black;
            }
        }

        private void txtFirstName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text))
            {
                txtFirstName.Text = "FirstName";
                txtFirstName.ForeColor= Color.Gray;
            }
        }

        private void txtLastName_Enter(object sender, EventArgs e)
        {
            if (txtLastName.Text == "LastName")
            {
                txtLastName.Text = "";
                txtLastName.ForeColor = Color.Black;
            }
        }
        private void txtLastName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLastName.Text))
            {
                txtLastName.Text = "LastName";
                txtLastName.ForeColor = Color.Gray;
            }
        }

        public class Country
        {
            public string name { get; set; }
            public string dial_code { get; set; }
            public string Display => $"{name} ({dial_code})";
        }

        private void MemberSignup_Load(object sender, EventArgs e)
        {
            string jsonPath = Path.Combine(Application.StartupPath, "countries.json");
            string json = File.ReadAllText(jsonPath);
            List<Country> countries = JsonConvert.DeserializeObject<List<Country>>(json);

            cmbCountries.DataSource = countries;
            cmbCountries.DisplayMember = "Display";
            cmbCountries.ValueMember = "dial_code";
        }

        private void cmbCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCountries.SelectedItem is Country selected)
            {
                txtPhone.Text = selected.dial_code + " ";
                txtPhone.SelectionStart = txtPhone.Text.Length;
                txtPhone.ForeColor = Color.Black;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Enter Password")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                txtPassword.Text = "Enter Password";
                txtPassword.ForeColor = Color.Gray;
            }
        }

        private void txtConfirmPassword_Enter(object sender, EventArgs e)
        {
            if (txtConfirmPassword.Text == "Confirm Password")
            {
                txtConfirmPassword.Text = "";
                txtConfirmPassword.ForeColor = Color.Black;
            }
        }

        private void txtConfirmPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                txtConfirmPassword.Text = "Confirm Password";
                txtConfirmPassword.ForeColor = Color.Gray;
            }
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Email")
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
                txtEmail.ForeColor = Color.Gray;
            }
        }

        private void ckbAgreement_CheckedChanged(object sender, EventArgs e)
        {
            btnSignup.Enabled = ckbAgreement.Checked;
        }

        private void txtLogin_Click(object sender, EventArgs e)
        {
            OnSwitchToLogin?.Invoke(); // Ask the parent form to switch the view
        }

        //  Validate Email, Passwords (password hashing) & Phone number

        private void btnSignup_Click(object sender, EventArgs e)
        {
            // Check if empty fields
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || firstName == "FirstName" || 
                string.IsNullOrEmpty(lastName) || lastName == "LastName" || 
                string.IsNullOrEmpty(email) || email == "Email" ||
                string.IsNullOrEmpty(phone) || phone == "Phone Number" ||
                string.IsNullOrEmpty(password) || password == "Password" || 
                string.IsNullOrEmpty(confirmPassword) || confirmPassword == "Confirm Password")
            {
                MessageBox.Show("Please fill in all fields!");
                return;
            }
            // Check if passwords match
            else if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }
            // Check if email and phone number is correct
            else if (!DetailsValidator.IsEmailValid(email))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            else if (!DetailsValidator.IsPhoneValid(phone))
            {
                MessageBox.Show("Please enter a valid phone number.");
                return;
            }

            
            string hashedPassword = DetailsValidator.HashPassword(password);
            var db = new DatabaseOperations("localhost", "togetherculturecrm", "root", "");

            bool registered = db.RegisterMember(
                txtEmail.Text.Trim(),
                txtPhone.Text.Trim(),
                hashedPassword,
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                "basic"
            );

            if (registered)
            {
                MessageBox.Show("Member registered successfully!");
                OnSwitchToLogin?.Invoke(); // Ask the parent form to switch the view

            }
            else
            {
                MessageBox.Show("Error in registering member");
            }
            
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            passwordVisible = !passwordVisible;
            txtPassword.UseSystemPasswordChar = !passwordVisible;
            txtConfirmPassword.UseSystemPasswordChar = !passwordVisible;

            // Update Icon
            btnTogglePassword.Image = passwordVisible
                ? Properties.Resources.eyeC
                : Properties.Resources.eye1;
        }

    }
}
