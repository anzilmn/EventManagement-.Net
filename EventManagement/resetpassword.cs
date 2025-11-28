using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class resetpassword : Form
    {
        public resetpassword()
        {
            InitializeComponent();
        }

        private void email_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void newpas_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void confirmpas_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void confirmbut_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True"; // Replace with your actual connection string
            string userEmail = email.Text.Trim();
            string newPassword = newpas.Text.Trim();
            string confirmPassword = confirmpas.Text.Trim();

            
            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New password and confirm password do not match.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    
                    connection.Open();

                    
                    string checkEmailQuery = "SELECT COUNT(*) FROM signup WHERE email = '" + userEmail + "'";
                    using (SqlCommand checkEmailCommand = new SqlCommand(checkEmailQuery, connection))
                    {
                        int emailExists = (int)checkEmailCommand.ExecuteScalar();

                        if (emailExists == 0) 
                        {
                            MessageBox.Show("No email found. Please check your email and try again.");
                            return;
                        }
                    }

                    
                    string updatePasswordQuery = "UPDATE signup SET password = '" + newPassword + "' WHERE email = '" + userEmail + "'";
                    using (SqlCommand updatePasswordCommand = new SqlCommand(updatePasswordQuery, connection))
                    {
                        int rowsAffected = updatePasswordCommand.ExecuteNonQuery();

                        if (rowsAffected > 0) 
                        {
                            MessageBox.Show("Password has been successfully updated.");
                        }
                        else
                        {
                            MessageBox.Show("Error updating password. Please try again.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            login login = new login();  
            login.Show();
        }

        private void resetpassword_Load(object sender, EventArgs e)
        {

        }
    }
}
