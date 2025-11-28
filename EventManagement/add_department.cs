using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EventManagement
{
    public partial class add_department : Form
    {
        public add_department()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            adminform adminform = new adminform();
            adminform.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            String database = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection connect = new SqlConnection(database);
            connect.Open();

            String query = "INSERT INTO deptable VALUES ('" + depid.Text + "','" + depname.Text + "','" + status.Text + "') ";

            SqlCommand cmd = new SqlCommand(query, connect);
            cmd.ExecuteNonQuery();

            connect.Close();

            MessageBox.Show("Data has been inserted");

            this.Hide();
            adminform adminform = new adminform();
            adminform.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
