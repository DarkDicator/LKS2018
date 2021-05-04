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
    public partial class Cashier_Navigation : Form
    {
        SqlConnection sequel = new SqlConnection(Class1.SQL);
        public Cashier_Navigation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = "SELECT* FROM Msemployee WHERE Email = 'Admin2@gmail.com'";
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            sqlDataAdapter.Fill(DT);
            string ID = DT.Rows[0]["EmployeeID"].ToString();

            MessageBox.Show(ID);

        }

        private void Cashier_Navigation_Load(object sender, EventArgs e)
        {
            string query = "SELECT* FROM Msemployee WHERE Email = '" + Login.email + "'";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            string Name = DT.Rows[0]["Name"].ToString();

            Namelabel.Text = "Welcome " + Name;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_Order FO = new Form_Order();
            FO.Show();
        }
    }
}
