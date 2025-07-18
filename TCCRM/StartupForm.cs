using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TCCRM
{
    public partial class StartupForm : Form
    {
        // Connection string to connect to the database
        string connectionString = "server=localhost;database=togetherculturecrm;user=root;password=";

        // Variables to hold the container expansion 
        bool adminExpand;

        public StartupForm()
        {
            InitializeComponent();
        }
           
        private void StartupForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Ensure the application terminates when StartupForm is closed
            Application.Exit();
        }

        private void AdminTimer_Tick(object sender, EventArgs e)
        {
            // Expand or collapse the admin container with each timer tick
            if (adminExpand)
            {
                adminContainer.Height -= 10;
                if (adminContainer.Height <= adminContainer.MinimumSize.Height)
                {
                    adminContainer.Height = adminContainer.MinimumSize.Height;
                    adminExpand = false;
                    adminTimer.Stop();
                }
            }
            else
            {
                adminContainer.Height += 10;
                if (adminContainer.Height >= adminContainer.MaximumSize.Height)
                {
                    adminContainer.Height = adminContainer.MaximumSize.Height;
                    adminExpand = true;
                    adminTimer.Stop();
                }
            }
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            adminTimer.Start();

        }
        // Method to validate the admin from the db
        private LoggedInMember ValidateAdmin(string username, string password)
        {
            try
            {
                LoggedInMember loggedInAdmin = null;
                string adminLoginQuery = @"
                    SELECT admin_id, user_name, password
                    FROM Admin
                    WHERE user_name = @UserName";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(adminLoginQuery, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", username);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Console.WriteLine("User found");
                                string storedPassword = reader.GetString("password");
                                int adminID = reader.GetInt32("admin_id");

                                // Password checker
                                if (storedPassword == password)
                                {
                                    //loggedInAdmin = new LoggedInMember
                                    //{
                                    //    AdminID = adminID,
                                    //    Username = username,
                                    //};
                                }
                                else
                                {
                                    Console.WriteLine("Password Mismatch");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No matching users found");
                            }
                        }
                    }
                }
                return loggedInAdmin;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}");
                return null;
            }
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtAdminUsername.Text;
                string password = txtAdminPassword.Text;

                // Authenticate user
                LoggedInMember loggedInAdmin = ValidateAdmin(username, password);

                if (loggedInAdmin != null)
                {
                    MessageBox.Show("Success");

                    // Store loggedin Admin
                    AppContext.LoggedInAdmin = loggedInAdmin;
                    //Console.WriteLine($"Logged in Admin set: {AppContext.LoggedInAdmin.AdminID}, {AppContext.LoggedInAdmin.Username}");

                    // Hide the StartupForm and open AdminMainForm
                     this.Hide();

                     using (AdminMainForm adminForm = new AdminMainForm(AppContext.LoggedInAdmin))
                     {
                        adminForm.ShowDialog(); // Show AdminMainForm as a modal dialog
                     }
                    this.Show();
                }
                else
                {
                    // Invalid Login
                    MessageBox.Show("Error", "Invalid Details");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            this.Hide(); 

            using (MemberMainForm memberForm = new MemberMainForm())
            {
                memberForm.ShowMemberSignup();
                memberForm.ShowDialog();
                memberForm.FormClosed += (s, args) => this.ShowDialog();
            }

            this.Show();
        }
    }
}


