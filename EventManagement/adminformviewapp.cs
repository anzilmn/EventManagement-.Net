using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class adminformviewapp : Form
    {
        
        string connectionString = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True";

        public adminformviewapp()
        {
            InitializeComponent();
            LoadAppIds();   
            LoadStatusOptions();  
        }

         
        private void LoadAppIds()
        {
            id.Items.Clear();  
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    string query = "SELECT app_id FROM [eventmanagement].[dbo].[app]";
                    SqlCommand cmd = new SqlCommand(query, con);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        id.Items.Add(reader["app_id"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading IDs: " + ex.Message);
                }
            }
        }

       
        private void LoadStatusOptions()
        {
            status.Items.Clear();  

           
            status.Items.Add("Approved");
            status.Items.Add("Pending");
            status.Items.Add("Rejected");
        }

         
        private void id_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (id.SelectedItem != null)
            {
                int selectedAppId = Convert.ToInt32(id.SelectedItem.ToString());

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT [app_id], [app_name], [dep_name], [events], [date], [status] " +
                                   "FROM [eventmanagement].[dbo].[app] " +
                                   "WHERE app_id = " + selectedAppId;
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    datagrid.DataSource = dt;
                }
            }
        }

         
        private void submitbut_Click(object sender, EventArgs e)
        {
            if (id.SelectedItem != null && status.SelectedItem != null)
            {
                int selectedAppId = Convert.ToInt32(id.SelectedItem.ToString());
                string newStatus = status.SelectedItem.ToString();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE [eventmanagement].[dbo].[app] " +
                                   "SET status = '" + newStatus + "' " +
                                   "WHERE app_id = " + selectedAppId;

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        try
                        {
                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Status updated successfully");
                                id_SelectedIndexChanged(sender, e);  
                            }
                            else
                            {
                                MessageBox.Show("Update failed. No rows affected.");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("An error occurred: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select both an Application ID and a Status.");
            }
        }

        
        private void datagrid_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void status_SelectedIndexChanged(object sender, EventArgs e) { }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            adminform adminform = new adminform();
            adminform.Show();
        }

        private void adminformviewapp_Load(object sender, EventArgs e)
        {

        }
    }
}
