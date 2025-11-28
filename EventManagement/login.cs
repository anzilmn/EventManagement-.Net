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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            signup signup = new signup();
            signup.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            String database = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=eventmanagement;Integrated Security=True;TrustServerCertificate=True";

            SqlConnection connect = new SqlConnection(database);

            SqlDataAdapter data = new SqlDataAdapter("SELECT type FROM signup WHERE email = '" + email.Text + "' AND password = '" + password.Text + "' ", connect);

            DataTable dataTable = new DataTable();

            data.Fill(dataTable);

            if(dataTable.Rows.Count > 0)
            {
                if (dataTable.Rows[0][0].ToString() == "user")
                {
                    this.Hide();
                    userform userform = new userform();
                    userform.Show();

;                }else if(dataTable.Rows[0][0].ToString() == "admin")
                {
                    this.Hide();
                    adminform adminform = new adminform();
                    adminform.Show();
                }
            }
            else
            {
                MessageBox.Show("Email or password is incorrect");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            forgotform forgotform = new forgotform();
            forgotform.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
            resetpassword resetpassword = new resetpassword();
            resetpassword.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
            forgotform forgotform = new forgotform();
            forgotform.Show();
        }
    }
}
