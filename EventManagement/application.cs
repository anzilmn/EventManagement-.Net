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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace EventManagement
{
    public partial class application : Form
    {
        String Events;
        public application()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Events = "Food";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            String database = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection connect = new SqlConnection(database);
            connect.Open();

            String query = "INSERT INTO app VALUES ('" + appid.Text + "','" + appname.Text + "','" + depname.Text + "','" + Events + "','" + DateTime.Today.Date.ToString() + "','Not approved') ";

            SqlCommand cmd = new SqlCommand(query, connect);
            cmd.ExecuteNonQuery();

            connect.Close();

            MessageBox.Show("Data has been inserted");

            this.Hide();
            userform userform = new userform(); 
            userform.Show();    
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Events = "Music";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            Events = "Dance";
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
    }
}
