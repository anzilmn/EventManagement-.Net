using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class adminform : Form
    {
        public adminform()
        {
            InitializeComponent();
        }

        private void myApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            adduser adduser = new adduser();
            adduser.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            adminformviewapp adminformviewapp = new adminformviewapp();
            adminformviewapp.Show();
        }

        private void showApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            add_department add_department = new add_department();
            add_department.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            login login = new login();
            login.Show();
        }
    }
}
