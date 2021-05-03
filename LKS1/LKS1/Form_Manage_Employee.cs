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
    public partial class Form_Manage_Employee : Form
    {
        SqlConnection sequel = new SqlConnection(Class1.SQL);

        public Form_Manage_Employee()
        {
            InitializeComponent();
        }

        private void Form_Manage_Employee_Load(object sender, EventArgs e)
        {
            CBPosition.Items.Add("Admin");
            CBPosition.Items.Add("Chef");
            CBPosition.Items.Add("Cashier");

            string query = "SELECT EmployeeID, Name, Email, Handphone, Position FROM Msemployee";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataSet DS = new DataSet();
            SDA.Fill(DS);
            EmployeeDG.DataSource = DS.Tables[0];

        }

        
        private void EmployeeDG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        

        public void EmployeeDG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            DataGridViewRow DataRow = EmployeeDG.Rows[index];
            txtID.Text = DataRow.Cells[0].Value.ToString();
            txtName.Text = DataRow.Cells[1].Value.ToString();
            txtEmail.Text = DataRow.Cells[2].Value.ToString();
            txtHandphone.Text = DataRow.Cells[3].Value.ToString();
            CBPosition.Text = DataRow.Cells[4].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Name = txtName.Text;
            string Email = txtEmail.Text;
            string Handphone = txtHandphone.Text;
            string Position = CBPosition.Text;
            string query = "INSERT INTO Msemployee VALUES  ('" + Name + "', '" + Email + "', '', '" + Handphone + "', '" + Position + "')";
            SqlCommand SC = new SqlCommand(query, sequel);
            SC.Connection.Open();
            SC.ExecuteNonQuery();
            SC.Connection.Close();
            Reload_Form();
        }

        public void Reload_Form()
        {
            this.Close();
            Form_Manage_Employee FRM = new Form_Manage_Employee();
            FRM.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = "UPDATE Msemployee SET Name = '" + txtName.Text + "', Email = '" + txtEmail.Text + "', Handphone = '" +
                txtHandphone.Text + "', Position = '" + CBPosition.Text + "'WHERE EmployeeID = " + txtID.Text +"";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);

            Reload_Form();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM Msemployee WHERE EmployeeID = '" + txtID.Text + "'";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);

            Reload_Form();
        }
    }
}
