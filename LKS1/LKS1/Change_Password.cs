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
    public partial class Change_Password : Form
    {
        SqlConnection sequel = new SqlConnection(Class1.SQL);
        public string Old_Pass;
        public Change_Password()
        {
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (Old_Pass == txtOld.Text && txtNew.Text == txtConfirm.Text)
            {
                string query = "UPDATE Msemployee SET Password = '" + txtNew.Text + "' WHERE Email = '" + Login.email + "'";
                SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
                DataTable DT = new DataTable();
                SDA.Fill(DT);
                this.Hide();
                Change_Password CP = new Change_Password();
                CP.Show();
            }
            else
            {
                MessageBox.Show("Old password does not match");
            }


        }

        private void Change_Password_Load(object sender, EventArgs e)
        {
            string query = "SELECT* FROM Msemployee WHERE Email = '" + Login.email + "'";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            Old_Pass = DT.Rows[0]["Password"].ToString();
        }
    }
}
