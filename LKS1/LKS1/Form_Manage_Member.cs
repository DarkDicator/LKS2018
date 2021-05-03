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
    public partial class Form_Manage_Member : Form
    {
        SqlConnection sequel = new SqlConnection(Class1.SQL);
        public Form_Manage_Member()
        {
            InitializeComponent();
        }

        public void Reload_Form()
        {
            this.Hide();
            Form_Manage_Member FMM = new Form_Manage_Member();
            FMM.Show();
        }

        private void Form_Manage_Member_Load(object sender, EventArgs e)
        {
            string query = "SELECT MemberID, Name, Email, JoinDate FROM Msmember";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataSet DS = new DataSet();
            SDA.Fill(DS);
            DGMember.DataSource = DS.Tables[0];
        }

        private void DGMember_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            DataGridViewRow Rows = DGMember.Rows[i];
            txtID.Text = Rows.Cells[0].Value.ToString();
            txtName.Text = Rows.Cells[1].Value.ToString();
            txtEmail.Text = Rows.Cells[2].Value.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Msmember VALUES ('" + txtName.Text + "', '" + txtEmail.Text + "', '', GETDATE())";
            SqlCommand SC = new SqlCommand(query, sequel);
            SC.Connection.Open();
            SC.ExecuteNonQuery();
            SC.Connection.Close();
            Reload_Form();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = "UPDATE Msmember SET Name = '" + txtName.Text + "', Email = '" + txtEmail.Text + "' WHERE MemberID = " + txtID.Text + "";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            Reload_Form();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM Msmember WHERE MemberID = " + txtID.Text + "";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            Reload_Form();
        }
    }
}
