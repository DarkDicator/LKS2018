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
    public partial class Login : Form
    {
        public static string email;

        SqlConnection sequel = new SqlConnection(Class1.SQL);

        public Login()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                email = txtEmail.Text;
                string password = txtPass.Text;
                string query = "SELECT* FROM Msemployee WHERE Email = '" + txtEmail.Text +"'AND Password = '" + password + "'";
                SqlDataAdapter SDA = new SqlDataAdapter(query, sequel);
                DataTable DT = new DataTable();
                SDA.Fill(DT);
                string Position = DT.Rows[0]["Position"].ToString();
                MessageBox.Show("Login Completed");
                
                if (Position == "Chef")
                {
                    this.Hide();
                    Chef chef = new Chef();
                    chef.Show();
                }
                else if (Position == "Admin")
                {
                    this.Hide();
                    Admin admin = new Admin();
                    admin.Show();
                }
                else if (Position == "Cashier")
                {
                    this.Hide();
                    Cashier_Navigation cashier_Navigation = new Cashier_Navigation();
                    cashier_Navigation.Show();
                }
                else
                {
                    MessageBox.Show("Member Login TBD");
                }
                


            }
            catch(IndexOutOfRangeException w)
            {
                MessageBox.Show(w.Message);
            }
            

        }
        
    }
}
