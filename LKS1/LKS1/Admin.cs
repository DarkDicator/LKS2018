using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LKS1
{
    public partial class Admin : Form
    {
        SqlConnection sequel = new SqlConnection(Class1.SQL);
        public Admin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            string query = "SELECT* FROM Msemployee WHERE Email = '" + Login.email + "'";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            Name = DT.Rows[0]["Name"].ToString();

            labelName.Text = "Welcome, " + Name;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_Manage_Employee FME = new Form_Manage_Employee();
            FME.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_Manage_Menu FMM = new Form_Manage_Menu();
            FMM.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_Manage_Member FMM = new Form_Manage_Member();
            FMM.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Change_Password CP = new Change_Password();
            CP.Show();
        }
    }
}
