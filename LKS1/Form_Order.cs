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
    public partial class Form_Order : Form
    {
        DataTable DT = new DataTable();
        int total;
        
        SqlConnection sequel = new SqlConnection(Class1.SQL);
        public Form_Order()
        {
            InitializeComponent();
        }

        private void Form_Order_Load(object sender, EventArgs e)
        {
            string query = "SELECT Name, Price FROM Msmenu";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataSet DS = new DataSet();
            SDA.Fill(DS);
            DGMenu.DataSource = DS.Tables[0];

            DT.Columns.Add("Menu");
            DT.Columns.Add("Qty");
            DT.Columns.Add("Price");
            DT.Columns.Add("Total");
            
        }

        private void DGMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            DataGridViewRow Rows = DGMenu.Rows[i];
            txtName.Text = Rows.Cells[0].Value.ToString();
            txtPrice.Text = Rows.Cells[1].Value.ToString();

            string query = "SELECT* FROM Msmenu WHERE Name = '" + Rows.Cells[0].Value.ToString() + "'";
            SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
            DataTable DT = new DataTable();
            SDA.Fill(DT);
            pictureBox1.ImageLocation = DT.Rows[0]["Photo"].ToString();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataRow DR = DT.NewRow();
            DR[0] = txtName.Text;
            DR[1] = txtQty.Text;
            DR[2] = txtPrice.Text;
            DR[3] = Convert.ToInt32(txtQty.Text) * Convert.ToInt32(txtPrice.Text);

            DT.Rows.Add(DR);
            DGOrder.DataSource = DT;

            total += Convert.ToInt32(txtQty.Text) * Convert.ToInt32(txtPrice.Text);
            lblTotal.Text = "Total :" + Convert.ToString(total);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int i = DGOrder.CurrentCell.RowIndex;
            DataGridViewRow Rows = DGOrder.Rows[i];
            total -= Convert.ToInt32(Rows.Cells[3].Value);
            lblTotal.Text = "Total :" + Convert.ToString(total);
            DGOrder.Rows.RemoveAt(i);
        }
    }
}
