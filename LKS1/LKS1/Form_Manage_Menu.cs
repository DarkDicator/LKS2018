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
using System.IO;

namespace LKS1
{
    public partial class Form_Manage_Menu : Form
    {
        SqlConnection sequel = new SqlConnection(Class1.SQL);
        public string File_Path;
        public Form_Manage_Menu()
        {
            InitializeComponent();
        }

        private void Form_Manage_Menu_Load(object sender, EventArgs e)
        {
            string query = "SELECT MenuID, Name, Price FROM Msmenu";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataSet DS = new DataSet();
            SDA.Fill(DS);
            DGMenu.DataSource = DS.Tables[0];
        }

        private void btnphoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            if (OFD.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtPhoto.Text = OFD.SafeFileName;
                File_Path = OFD.FileName;
                pictureBox1.ImageLocation = File_Path;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM Msmenu WHERE MenuID = '" + txtID.Text + "'";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            Reload_Form();
        }

        public void Reload_Form()
        {
            this.Hide();
            Form_Manage_Menu FMM = new Form_Manage_Menu();
            FMM.Show();
        }

        private void DGMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            DataGridViewRow Rows = DGMenu.Rows[i];
            txtID.Text = Rows.Cells[0].Value.ToString();
            txtName.Text = Rows.Cells[1].Value.ToString();
            txtPrice.Text = Rows.Cells[2].Value.ToString();
            string query = "SELECT* FROM Msmenu WHERE MenuID = '" + Rows.Cells[0].Value.ToString() + "'";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            pictureBox1.ImageLocation = DT.Rows[0]["Photo"].ToString();
            txtPhoto.Text = Path.GetFileName(DT.Rows[0]["Photo"].ToString());



        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Msmenu VALUES('" + txtName.Text + "', " + txtPrice.Text + ", '" + File_Path + "')";
            SqlCommand SC = new SqlCommand(query, sequel);
            SC.Connection.Open();
            SC.ExecuteNonQuery();
            SC.Connection.Close();
            Reload_Form();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = "UPDATE Msmenu SET Name = '" + txtName.Text + "', Price = " + txtPrice.Text + ", Photo = '" + File_Path + "'";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            Reload_Form();
        }
    }
}
