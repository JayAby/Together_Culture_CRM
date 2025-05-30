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
    public partial class MemberMainForm : Form
    {
        private MemberSignup memberSignup;
        private MemberLogin memberLogin;
        private MemberHome memberHome;
        private MemberKeyPolicies memberKeyPolicies;
        private LoggedInMember loggedInMember;

        public MemberMainForm()
        {
            InitializeComponent();
            ShowMemberLogin();
        }

        public void ShowMemberSignup()
        {
            this.Controls.Clear();

            // Intialize if null
            if (memberSignup == null)
            {
                memberSignup = new MemberSignup
                {
                    Dock = DockStyle.Fill
                };
                memberSignup.OnSwitchToLogin += ShowMemberLogin;

            }
            // Add MemberSignup to MainForm
            this.Controls.Add(memberSignup);

        }

        public void ShowMemberLogin()
        {
            this.Controls.Clear();

            if (memberLogin == null)
            {
                memberLogin = new MemberLogin
                {
                    Dock = DockStyle.Fill
                };
                memberLogin.OnLoginSuccess += ShowMemberHome;
                memberLogin.OnSwitchToSignup += ShowMemberSignup;

            }

            this.Controls.Add(memberLogin);

        }

        public void ShowMemberHome()
        {
            this.Controls.Clear();

            if (memberHome == null)
            {
                memberHome = new MemberHome
                {
                    Dock = DockStyle.Fill
                };
            }

            this.Controls.Add(memberHome);
        }


    // Return Home
    public void ReturnHome()
        {
            memberHome.Visible = true;
            memberKeyPolicies.Visible= false;
        }

        private void MemberMainForm_Load(object sender, EventArgs e)
        {
            // Check if the logged in meber is set correctly
            if (this.loggedInMember != null)
            {
                Console.WriteLine($"Logged in Member ID: {this.loggedInMember.MemberID}, Username: {this.loggedInMember.Username}");
            }
            else
            {
                Console.WriteLine("No logged in member");
            }
        }
    }
}