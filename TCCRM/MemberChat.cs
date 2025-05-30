using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCCRM
{
    public partial class MemberChat : UserControl
    {
        private MemberHome parentHome;
        private DatabaseOperations dbOps;
        private int currentMemberID;
        private LoggedInMember LoggedInMember;


        public void SetParentHome(MemberHome home)
        {
            parentHome = home;
        }

        public MemberChat(LoggedInMember loggedInMember)
        {
            InitializeComponent();

            // Initialize DatabaseOperations
            dbOps = new DatabaseOperations(
                server: "localhost",
                database: "togetherculturecrm",
                username: "root",
                password: ""
            );

            // Initialize with the logged in member
            LoggedInMember = loggedInMember;

            // Timer to poll messages
            //messageTimer.Tick += messageTimer_Tick;
            //messageTimer.Start();

            Console.WriteLine($"LoggedInMember: {LoggedInMember?.MemberID ?? 0}");

            LoadMembers();
        }

        // Use a combo-box to select who to chat with
        private void LoadMembers()
        {
  
        }

        private async void messageTimer_Tick(object sender, EventArgs e)
        {
            if (currentMemberID > 0)
            {
                await LoadMessagesAsync(currentMemberID);
            }
        }

        // Asynchronous method to load the messages
        public async Task LoadMessagesAsync(int targetMemberID)
        {
            if (LoggedInMember.MemberID == 0)
            {
                MessageBox.Show("Invalid Logged in member.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


        }

        private void cmbLoadMember_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLoadMember.SelectedItem is ComboBoxItem selectedItem)
            {
                currentMemberID = selectedItem.Value;
                Console.WriteLine($"Selected Member for Chat: {selectedItem.Text} (ID: {currentMemberID})");
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string messageContent = txtMessage.Text.Trim();

            // Ensure a member is selected and message is not empty
            if (string.IsNullOrEmpty(messageContent) || currentMemberID == 0)
            {
                MessageBox.Show("Please select a member and enter a message.");
                return;
            }

            // Check if the selected member is not the logged-in member
            if (currentMemberID == LoggedInMember.MemberID)
            {
                MessageBox.Show("You cannot send a message to yourself.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int senderID = LoggedInMember.MemberID;

        }




    }
}
