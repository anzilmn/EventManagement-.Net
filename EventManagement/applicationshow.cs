using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class applicationshow : Form
    {
        public applicationshow()
        {
            InitializeComponent();
            this.Load += new EventHandler(applicationshow_Load);
        }

       
        private void applicationshow_Load(object sender, EventArgs e)
        {
            string connectionString = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP (1000) [app_id], [app_name], [dep_name], [events], [date], [status] FROM [eventmanagement].[dbo].[app]";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView2.DataSource = dt;

                dataGridView2.ReadOnly = true; 
            }
        }

     
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex];

                
                appname.Text = row.Cells["app_name"].Value.ToString();
                depname.Text = row.Cells["dep_name"].Value.ToString();
                comboBox1.Text = row.Cells["events"].Value.ToString();
                date.Value = Convert.ToDateTime(row.Cells["date"].Value);
                
            }
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                // Get the selected row's app_id
                int appId = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["app_id"].Value);

                string appName = appname.Text;
                string depName = depname.Text;
                string events = comboBox1.Text;
                DateTime eventDate = date.Value;
      

                string connectionString = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                     
                    string query = "UPDATE [eventmanagement].[dbo].[app] " +
                                   "SET app_name = '" + appName + "', " +
                                   "dep_name = '" + depName + "', " +
                                   "events = '" + events + "', " +
                                   "date = '" + eventDate.ToString("yyyy-MM-dd") + "' " +
                                   "WHERE app_id = " + appId;

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        try
                        {
                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Record Updated Successfully");
                                applicationshow_Load(sender, e);  
                            }
                            else
                            {
                                MessageBox.Show("Update Failed. No rows affected.");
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
                MessageBox.Show("Please select a row to update.");
            }
        }

         
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                int appId = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["app_id"].Value);

                string connectionString = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM [eventmanagement].[dbo].[app] WHERE app_id = " + appId;

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        try
                        {
                            con.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Record Deleted Successfully");
                            applicationshow_Load(sender, e); 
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
                MessageBox.Show("Please select a row to delete.");
            }
        }

         
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            userform userform = new userform();
            userform.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void applicationshow_Load_1(object sender, EventArgs e)
        {

        }
    }
}
