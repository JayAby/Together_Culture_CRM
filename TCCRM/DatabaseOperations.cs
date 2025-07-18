using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Google.Protobuf.Collections;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;

namespace TCCRM
{
    public class DatabaseOperations
    {
        private string connectionString;

        // Constructor to initialize the connection string
        public DatabaseOperations(string server, string database, string username, string password)
        {
            connectionString = $"server={server};database={database};user={username};password={password};";
        }

        #region CreateMember
        public bool RegisterMember(string email, string phone_number, string password, string firstname, string lastname, string membershipType, string displayPicture = null)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Call Default Key Policy
                    DefaultKeyPolicy();

                    // Insert into users table
                    string insertUserQuery = @"
                        INSERT INTO users (email, phone_number, password, user_type)
                        VALUES (@Email, @Phone_number, @Password, 'member');
                        SELECT LAST_INSERT_ID();";

                    MySqlCommand userCommand = new MySqlCommand(insertUserQuery, connection);
                    userCommand.Parameters.AddWithValue("@Email", email);
                    userCommand.Parameters.AddWithValue("@Phone_number", phone_number);
                    userCommand.Parameters.AddWithValue("@Password", password);

                    // Execute and get nre user_id
                    int newUserId = Convert.ToInt32(userCommand.ExecuteScalar());

                    // Insert into Members table
                    string insertMemberQuery = @"
                        INSERT INTO members (member_id, first_name, last_name, membership_type, display_picture)
                        VALUES (@MemberId, @First_name, @Last_name, @Membership_type, @Display_picture);";

                    MySqlCommand memberCommand = new MySqlCommand(@insertMemberQuery, connection);
                    memberCommand.Parameters.AddWithValue("@MemberId", newUserId);
                    memberCommand.Parameters.AddWithValue("@First_name", firstname);
                    memberCommand.Parameters.AddWithValue("@Last_name", lastname);
                    memberCommand.Parameters.AddWithValue("@Membership_type", membershipType);
                    memberCommand.Parameters.AddWithValue("@Display_picture", displayPicture ?? "");

                    int rowsInserted = memberCommand.ExecuteNonQuery();

                    if (rowsInserted <= 0)
                    {
                        return false;
                    }

                    // Get Policy_ID
                    string getDefaultPolicyQuery = @"SELECT policy_id FROM KeyPolicies WHERE version = 1.0 LIMIT 1";
                    int defaultPolicyId = 0;

                    using (MySqlCommand getPolicyCmd = new MySqlCommand(getDefaultPolicyQuery, connection))
                    {
                        object result = getPolicyCmd.ExecuteScalar();
                        if (result != null)
                        {
                            defaultPolicyId = Convert.ToInt32(result);
                        }
                        else
                        {
                            MessageBox.Show("Default Policy not found!");
                            return false;
                        }
                    }

                    // Link New member to policy  
                    string insertAgreementQuery = @"
                        INSERT INTO PolicyAgreements (member_id, policy_id)
                        VALUES (@MemberID, @PolicyID);";

                    using(MySqlCommand insertAgreementCmd = new MySqlCommand(insertAgreementQuery, connection))
                    {
                        insertAgreementCmd.Parameters.AddWithValue("@MemberID", newUserId);
                        insertAgreementCmd.Parameters.AddWithValue("@PolicyID", defaultPolicyId);
                        insertAgreementCmd.ExecuteNonQuery();
                    }

                    return true;
                }

                catch (Exception ex)
                {
                    MessageBox.Show($"Error registering member: {ex.Message}");
                    return false;
                }
            }
        }


#endregion

        #region AddPolicy
        public void DefaultKeyPolicy()
        {
            string insertDefaultPolicy = @"
                INSERT into KeyPolicies (version, title, content, created_at)
                SELECT 1.0, 'Code of Conduct & Community Standards', @Content, NOW()
                FROM DUAL
                WHERE NOT EXISTS (SELECT * FROM KeyPolicies WHERE version = 1.0
            );";

            string policyContent = @"
                Key Policy – Together Culture Cambridge
                Policy Title: Code of Conduct & Community Standards
                Policy Version: 1.0
                Effective Date: June 18, 2025
                Approved By: Together Culture Cambridge Admin Team
                Applies To: All users – Admins, Members, and Guests

                1. Purpose
                Together Culture Cambridge (TCC) exists to foster an inclusive, respectful, and empowering community that celebrates diversity and shared growth. This Key Policy outlines the standards of behavior expected from all individuals participating in the TCC platform and events.

                2. Core Principles
                All users must agree to uphold the following core principles:

                Respect & Inclusion: Treat everyone with dignity, regardless of background, belief, identity, or experience.

                Honesty & Integrity: Be truthful in all interactions, including signup details, profile information, and event participation.

                Responsibility & Safety: Promote a safe and welcoming environment. Report any harmful behavior to Admins.

                Constructive Engagement: Engage positively in discussions, chats, and posts—even when disagreeing.

                Confidentiality & Privacy: Respect the privacy of others. Do not share personal information without consent.

                3. Unacceptable Behavior
                To maintain a healthy community space, the following are not allowed:

                Discrimination, harassment, or hate speech

                Trolling, spamming, or disruptive behavior

                Sharing misleading or false information

                Using another member’s account without permission

                Attending events with malicious intent or under false identity

                4. Use of Platform
                All users must:

                Use their own identity when registering and participating.

                Follow event rules and platform guidelines.

                Only post content they have the right to share (e.g., no copyrighted material without permission).

                Notify Admins of any security breaches or policy violations.

                5. Policy Enforcement
                Violations may result in a warning, temporary suspension, or permanent ban depending on the severity.

                Admins will assess reports fairly and take appropriate action.

                Members may appeal decisions via a formal request to the Admin Team.

                6. Agreement & Acknowledgement
                By creating an account or continuing to use the platform, you confirm that you:

                Have read and understood this policy

                Agree to abide by the principles and terms outlined

                Understand the consequences of non-compliance

                Together, we create the culture.
                Together, we grow.
                Together Culture Cambridge.";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(insertDefaultPolicy, connection))
                {
                    command.Parameters.AddWithValue("@Content", policyContent);
                    command.ExecuteNonQuery();
                }
            }
        } 

        #endregion

        #region ValidateMember

        public LoggedInMember ValidateMember(string email, string password)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // Hash the incoming password before comparing
                    string hashedPassword = DetailsValidator.HashPassword(password);

                    // Select from DB Where email = @email
                    string memberLoginQuery = @"
                        SELECT 
                            users.email, 
                            members.member_id
                        FROM users 
                        INNER JOIN members on users.user_id = members.member_id
                        WHERE users.email = @Email 
                            AND users.password = @Password
                            AND users.user_type = 'member' ";

                    using (MySqlCommand loginCommand = new MySqlCommand(memberLoginQuery, connection))
                    {
                        loginCommand.Parameters.AddWithValue("@Email", email);
                        loginCommand.Parameters.AddWithValue("@Password", hashedPassword);

                        using (MySqlDataReader reader = loginCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new LoggedInMember
                                {
                                    Email = reader["email"].ToString(),
                                    MemberID = Convert.ToInt32(reader["member_id"])
                                };
                            }
                        }

                        return null; // If user not found
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error with login:  {ex.Message}");
                }

                return null;
            }
        }

        #endregion

        #region Retreive Policy
        public string retreivePolicy(int memberId)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string retreivePolicyQuery = @"
                        SELECT kp.title, kp.content, kp.version
                        FROM PolicyAgreements pa
                        INNER JOIN KeyPolicies kp ON pa.policy_id = kp.policy_id
                        WHERE pa.member_id = @MemberID
                        LIMIT 1;";

                    MySqlCommand retreivePolicyCommand = new MySqlCommand(retreivePolicyQuery, connection);
                    retreivePolicyCommand.Parameters.AddWithValue("@MemberID", memberId);

                    using (MySqlDataReader reader = retreivePolicyCommand.ExecuteReader())
                    {
                        if (reader.Read()) 
                        {
                            string title = reader["title"].ToString();
                            string version = reader["version"].ToString();
                            string content = reader["content"].ToString();

                            return $"Policy Title: {title}\nVersion: {version}\n\n{content}";
                        }
                    }

                    return "No policy found for this member.";

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error fetching policy: {ex.Message}");
                    return "Error occurred.";
                }
            }
        }

        #endregion

    }
}


