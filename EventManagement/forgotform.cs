using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class forgotform : Form
    {
        public forgotform()
        {
            InitializeComponent();
        }

        private void email_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void getpass_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True"; 
            string userEmail = email.Text.Trim();

            
            if (string.IsNullOrEmpty(userEmail))
            {
                MessageBox.Show("Please enter your email.");
                return;
            }

             
            string query = "SELECT password FROM signup WHERE email = '" + userEmail + "'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                     
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                         
                        object result = command.ExecuteScalar();  

                        if (result != null) 
                        {
                            password.Text = result.ToString();  
                        }
                        else  
                        {
                            MessageBox.Show("Email not found. Please check your email and try again.");
                        }
                    }
                }
                catch (Exception ex)
                {
                   
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void password_TextChanged(object sender, EventArgs e)
        {
             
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

        private void forgotform_Load(object sender, EventArgs e)
        {

        }
    }
}
