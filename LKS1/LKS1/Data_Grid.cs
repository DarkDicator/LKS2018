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
    public partial class DGForm : Form
    {
        SqlConnection sequel = new SqlConnection(Class1.SQL);
        public DGForm()
        {
            InitializeComponent();
        }

        private void DGForm_Load(object sender, EventArgs e)
        {
            string query = "SELECT* FROM Msemployee";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataSet DS = new DataSet();
            SDA.Fill(DS);
            DGVEmployee.DataSource = DS.Tables[0];

        }
    }
}
