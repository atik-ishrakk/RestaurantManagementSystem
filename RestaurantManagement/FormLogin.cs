using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class FormLogin : Form
    {
        private DataAccess Da { get ; set; }
        
        public FormLogin()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            

            string sql = "select * from UserInfo where UserID = '" + this.txtUserId.Text + "' and Password = '" + this.txtPassword.Text + "';";

            var ds = Da.ExecuteQuery(sql);
            int rowCount = ds.Tables[0].Rows.Count;

            try
            {
                if (ds.Tables[0].Rows.Count == 1)
                {
                    var UserID = ds.Tables[0].Rows[0][1].ToString();
                    var Role = ds.Tables[0].Rows[0][3].ToString();
                   // MessageBox.Show("Valid:" + UserID);

                    if (Role == "Manager")
                    {
                        this.Hide();
                        Owner mg = new Owner();
                        mg.Show();

                    }
                    else if (Role == "Employee")
                    {
                        this.Hide();
                        Employee cd = new Employee();
                        cd.Show();

                    }
                }
                else
                {
                    MessageBox.Show("Wrong Password");

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error occure," + ex);
            }
        }
        private void ClearAll()
        {
            this.txtUserId.Clear();
            this.txtPassword.Clear();
           
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }
    }
}
