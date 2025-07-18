using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace TCCRM
{
    class CreateCRMTables
    {

        // Connection string to connect to the database
        private static readonly string connectionString = "server=localhost;database=togetherculturecrm;user=root;password=";


        // Create Tables
        public static void CreateTables()
        {
            string createUsersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                user_id INT AUTO_INCREMENT PRIMARY KEY,
                email VARCHAR(150) UNIQUE NOT NULL,
                password VARCHAR(255),
                user_type ENUM('guest', 'member', 'admin') NOT NULL,
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP
            );";

            string createMembersTable = @"
                CREATE TABLE IF NOT EXISTS Members (
                member_id INT PRIMARY KEY,
                first_name VARCHAR(100),
                last_name VARCHAR(100),
                display_picture VARCHAR(500),
                membership_type VARCHAR(50),
                FOREIGN KEY (member_id) REFERENCES Users(user_id) ON DELETE CASCADE
            );";

            string createAdminsTable = @"
                CREATE TABLE IF NOT EXISTS Admins (
                admin_id INT PRIMARY KEY,
                full_name VARCHAR(150),
                user_name VARCHAR(100) UNIQUE,
                display_picture VARCHAR(500),
                FOREIGN KEY (admin_id) REFERENCES Users(user_id) ON DELETE CASCADE
            );";

            string createGuestsTable = @"
                CREATE TABLE IF NOT EXISTS Guests (
                guest_id INT PRIMARY KEY,
                full_name VARCHAR(150),
                expressed_interest BOOLEAN DEFAULT FALSE,
                FOREIGN KEY (guest_id) REFERENCES Users(user_id) ON DELETE CASCADE
            );";

            string createEventTable = @"
                CREATE TABLE IF NOT EXISTS Events (
                event_id INT AUTO_INCREMENT PRIMARY KEY,
                title VARCHAR(255) NOT NULL,
                description TEXT NOT NULL,
                event_date DATE NOT NULL,
                start_time DATETIME,
                end_time DATETIME,
                location VARCHAR(255),
                created_by INT,
                FOREIGN KEY (created_by) REFERENCES Admins(admin_id) ON DELETE SET NULL
            );";

            string createEventRegistrationTable = @"
                CREATE TABLE IF NOT EXISTS EventRegistration (
                registration_id INT AUTO_INCREMENT PRIMARY KEY,
                user_id INT,
                event_id INT,
                registration_date DATETIME DEFAULT CURRENT_TIMESTAMP,
                attending_status VARCHAR(20),
                FOREIGN KEY (user_id) REFERENCES Users(user_id),
                FOREIGN KEY (event_id) REFERENCES Events(event_id),
                UNIQUE(user_id, event_id)
            );";

            string createKeyPoliciesTable = @"
                CREATE TABLE IF NOT EXISTS KeyPolicies (
                policy_id INT AUTO_INCREMENT PRIMARY KEY,
                version INT NOT NULL,
                title VARCHAR(255),
                content TEXT,
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                updated_at DATETIME
            );";

            string createPolicyAgreementTable = @"
                CREATE TABLE IF NOT EXISTS PolicyAgreements (
                agreement_id INT AUTO_INCREMENT PRIMARY KEY,
                member_id INT,
                policy_id INT,
                agreed_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (member_id) REFERENCES Members(member_id),
                FOREIGN KEY (policy_id) REFERENCES KeyPolicies(policy_id),
                UNIQUE(member_id, policy_id)
            );";

            string createProjectPlansTable = @"
                CREATE TABLE IF NOT EXISTS ProjectPlans (
                plan_id INT AUTO_INCREMENT PRIMARY KEY,
                created_by INT NOT NULL,
                title VARCHAR(255),
                description TEXT,
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                updated_at DATETIME,
                FOREIGN KEY (created_by) REFERENCES Members(member_id)
            );";

            string createPostsTable = @"
                CREATE TABLE IF NOT EXISTS Posts (
                post_id INT AUTO_INCREMENT PRIMARY KEY,
                member_id INT,
                content TEXT NOT NULL,
                media_url VARCHAR(500),
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (member_id) REFERENCES Members(member_id)
            );";

            string createChatsTable = @"
                CREATE TABLE IF NOT EXISTS Chats (
                chat_id INT AUTO_INCREMENT PRIMARY KEY,
                sender_id INT NOT NULL,
                receiver_id INT NOT NULL,
                message_content TEXT NOT NULL,
                sent_time DATETIME DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (sender_id) REFERENCES Users(user_id) ON DELETE CASCADE,
                FOREIGN KEY (receiver_id) REFERENCES Users(user_id) ON DELETE CASCADE
            );";

            string createInterestsTable = @"
                CREATE TABLE IF NOT EXISTS Interests (
                interest_id INT AUTO_INCREMENT PRIMARY KEY,
                member_id INT,
                interest_name VARCHAR(100),
                FOREIGN KEY (member_id) REFERENCES Members(member_id)
            );";

            string createMembershipChangeRequestTable = @"
                CREATE TABLE IF NOT EXISTS MembershipChangeRequests (
                request_id INT AUTO_INCREMENT PRIMARY KEY,
                member_id INT,
                requested_type VARCHAR(50),
                status ENUM('pending', 'approved', 'declined') DEFAULT 'pending',
                requested_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                reviewed_by INT,
                reviewed_at DATETIME,
                FOREIGN KEY (member_id) REFERENCES Members(member_id),
                FOREIGN KEY (reviewed_by) REFERENCES Admins(admin_id)
            );";

            string createNotificationsTable = @"
                CREATE TABLE IF NOT EXISTS Notifications (
                notification_id INT AUTO_INCREMENT PRIMARY KEY,
                user_id INT,
                message TEXT,
                is_read BOOLEAN DEFAULT FALSE,
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (user_id) REFERENCES Users(user_id)
            );";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string[] tableCommands = {
                        createUsersTable, createMembersTable, createAdminsTable, createGuestsTable,
                        createEventTable, createEventRegistrationTable,
                        createKeyPoliciesTable, createPolicyAgreementTable,
                        createProjectPlansTable, createPostsTable, createChatsTable,
                        createInterestsTable, createMembershipChangeRequestTable, createNotificationsTable
                    };

                    foreach (var commandText in tableCommands)
                    {
                        using (var command = new MySqlCommand(commandText, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }

                    Console.WriteLine("All tables created successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }



    }

}

