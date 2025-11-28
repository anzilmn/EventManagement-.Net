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

namespace EventManagement
{
    public partial class adduser : Form
    {
        String Gender;
        public adduser()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            String database = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True";

            SqlConnection connect = new SqlConnection(database);

            connect.Open();

            String query = "INSERT INTO signup VALUES ('" + name.Text + "','" + place.Text + "','" + phone.Text + "','" + Gender + "','" + email.Text + "','" + password.Text + "','user') ";

            SqlCommand cmd = new SqlCommand(query, connect);
            cmd.ExecuteNonQuery();

            connect.Close();

            MessageBox.Show("Data has been inserted");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            name.Text = "";
            place.Text = "";
            phone.Text = "";
            Gender = "";
            email.Text = "";
            password.Text = "";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Gender = "Male";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Gender = "Female";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void adduser_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            adminform adminform = new adminform();  
            adminform.Show();
        }
    }
}
