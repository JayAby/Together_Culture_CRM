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
    public partial class MemberHome : UserControl
    {
        private LoggedInMember loggedInMember;

        // Variables to manage the expand/collapse states of the sidebar and other containers
        bool sidebarExpand;
        bool eventsCollapse;
        bool connectionCollapse;
        bool profileExpand;

        public MemberHome(LoggedInMember loggedInMember)
        {
            InitializeComponent();
            this.loggedInMember = loggedInMember; // Save the passed in user
            
        }
        
        // When Document button is clicked
        private void btnDocuments_Click(object sender, EventArgs e)
        {
            // Hide other controls and show MemberDocument
            MemberDocument memberDocument = new MemberDocument(loggedInMember, this);
            memberDocument.Dock = DockStyle.Fill;

            mainContainer.Controls.Clear();
            mainContainer.Controls.Add(memberDocument);

        }

        public void ShowMemberKeyPolicies()
        {
            MemberKeyPolicies keyPolicies = new MemberKeyPolicies(loggedInMember, this);
            keyPolicies.SetParentHome(this);
            keyPolicies.Dock = DockStyle.Fill;

            mainContainer.Controls.Clear();
            mainContainer.Controls.Add(keyPolicies);
        }

        public void CreateNewProjectPlan()
        {
            // Hide other controls

        }

        public void ShowProjectPlan()
        {
            // Hide other controls

        }

        public void ReturnHome()
        {
            // Hide MemberDocument and MemberKeyPolicies, show MemberHome (reset state)
            foreach (Control control in mainContainer.Controls)
            {
                control.Visible = false;
            }
        }

        private void sidebarTimer_Tick(object sender, EventArgs e)
        {
            // Expand or collapse the sidebar with each timer tick
            if (sidebarExpand)
            {
                // If sidebar is expanded, reduce its width to minimize it
                sidebar.Width -= 10;
                mainContainer.Width += 10;
                mainContainer.Location = new Point(sidebar.Right, mainContainer.Location.Y);

                if (sidebar.Width <= sidebar.MinimumSize.Width)
                {
                    sidebar.Width = sidebar.MinimumSize.Width;
                    sidebarExpand = false;
                    sidebarTimer.Stop();
                }
            }
            else
            {
                // If sidebar is collapsed, increase its width to expand it
                sidebar.Width += 10;
                mainContainer.Width -= 10;
                mainContainer.Location = new Point(sidebar.Right, mainContainer.Location.Y);

                if (sidebar.Width >= sidebar.MaximumSize.Width)
                {
                    sidebar.Width = sidebar.MaximumSize.Width;
                    sidebarExpand = true;
                    sidebarTimer.Stop();
                }
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            // When menu button is clicked, start the timer to trigger sidebar expansion or collapse
            sidebarTimer.Start();
        }

        private void eventsTimer_Tick(object sender, EventArgs e)
        {
            // Expand or collapse the events container with each timer tick
            if (eventsCollapse)
            {
                eventsContainer.Height -= 10;
                if (eventsContainer.Height <= eventsContainer.MinimumSize.Height)
                {
                    eventsContainer.Height = eventsContainer.MinimumSize.Height;
                    eventsCollapse = false;
                    eventsTimer.Stop();
                }
            }
            else
            {
                eventsContainer.Height += 10;
                if (eventsContainer.Height >= eventsContainer.MaximumSize.Height)
                {
                    eventsContainer.Height = eventsContainer.MaximumSize.Height;
                    eventsCollapse = true;
                    eventsTimer.Stop();
                }
            }
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            // Start the timer to trigger event collapse or expand
            eventsTimer.Start();
        }

        private void connectionsTimer_Tick(object sender, EventArgs e)
        {
            // Expand or collapse the connection container with each timer tick
            if (connectionCollapse)
            {
                connectionContainer.Height -= 10;
                if (connectionContainer.Height <= connectionContainer.MinimumSize.Height)
                {
                    connectionContainer.Height = connectionContainer.MinimumSize.Height;
                    connectionCollapse = false;
                    connectionsTimer.Stop();
                }
            }
            else
            {
                connectionContainer.Height += 10;
                if (connectionContainer.Height >= connectionContainer.MaximumSize.Height)
                {
                    connectionContainer.Height = connectionContainer.MaximumSize.Height;
                    connectionCollapse = true;
                    connectionsTimer.Stop();
                }
            }
        }

        private void btnConnections_Click(object sender, EventArgs e)
        {
            // Start the timer to trigger event collapse or expand
            connectionsTimer.Start();
        }

        private void profileTimer_Tick(object sender, EventArgs e)
        {
            // Expand or collapse the profile Container with each timer tick
            if (profileExpand)
            {
                profileContainer.Width -= 10;
                if (profileContainer.Width <= profileContainer.MinimumSize.Width)
                {
                    profileContainer.Width = profileContainer.MinimumSize.Width;
                    profileExpand = false;
                    profileTimer.Stop();
                }
            }
            else
            {
                profileContainer.Width += 10;
                if (profileContainer.Width >= profileContainer.MaximumSize.Width)
                {
                    profileContainer.Width = profileContainer.MaximumSize.Width;
                    profileExpand = true;
                    profileTimer.Stop();
                }
            }
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            profileTimer.Start();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }

        // When Chats button is clicked 
        private void btnChats_Click(object sender, EventArgs e)
        {
            // Hide other controls and show MemmberChats on the MainContainer

        }

        // When Posts Button is clicked
        private void btnPosts_Click(object sender, EventArgs e)
        {
            // Hide other controls and show MemberPosts on the MainContainer
;
        }


    }
}

