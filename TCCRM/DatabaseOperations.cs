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

                    MySqlCommand memberCommand = new MySqlCommand (@insertMemberQuery, connection);
                    memberCommand.Parameters.AddWithValue("@MemberId", newUserId);
                    memberCommand.Parameters.AddWithValue("@First_name", firstname);
                    memberCommand.Parameters.AddWithValue("@Last_name", lastname);
                    memberCommand.Parameters.AddWithValue("@Membership_type", membershipType);
                    memberCommand.Parameters.AddWithValue("@Display_picture", displayPicture ?? "");

                    int rowsInserted = memberCommand.ExecuteNonQuery();

                    return rowsInserted > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error registering member: {ex.Message}");
                    return false;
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

                    // Select from DB Where email = @email
                    string memberLoginQuery = @"
                        SELECT 
                            users.email, 
                            members.member_id,
                        FROM users 
                        INNER JOIN members on users.user_id = members.user_id
                        WHERE users.email = @Email 
                            AND users.password = @Password
                            AND users.user_type = 'member' ";

                    using (MySqlCommand loginCommand = new MySqlCommand(memberLoginQuery, connection))
                    {
                        loginCommand.Parameters.AddWithValue("@Email", email);
                        loginCommand.Parameters.AddWithValue("@Password", password);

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


    }
}


