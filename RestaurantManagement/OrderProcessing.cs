using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace RestaurantManagement
{
    public partial class OrderProcessing : Form
    {
        private DataAccess Da { get; set; }

        public OrderProcessing()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            this.PopulateGridView();
        }

        public void PopulateGridView(string sql = "select * from MenuList;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvMenucart.AutoGenerateColumns = false;
            this.dgvMenucart.DataSource = ds.Tables[0];
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dgvMenucart_Click(object sender, EventArgs e)
        {
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            this.lblTotalBill.Text = CalculateTotal().ToString();
            int Item_Id = int.Parse(this.dgvMenucart.CurrentRow.Cells[0].Value.ToString());
            string item_name = this.dgvMenucart.CurrentRow.Cells[1].Value.ToString();
            string description = this.dgvMenucart.CurrentRow.Cells[2].Value.ToString();
            string category = this.dgvMenucart.CurrentRow.Cells[3].Value.ToString();
            double Pr_ice = Convert.ToDouble(this.dgvMenucart.CurrentRow.Cells[4].Value);
            int quantity = int.Parse(this.numOrderamount.Text);

            dgvCart.Rows.Add(Item_Id, item_name, description, category, Pr_ice, quantity);
        }

        private double CalculateTotal()
        {
            float total = 0;
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                float price = float.Parse(row.Cells[4].Value.ToString());
                int quantity = int.Parse(row.Cells[5].Value.ToString());
                total += price * quantity;
            }
            return total;
        }


        private bool IsValidToSave()
        {
            if (String.IsNullOrEmpty(this.txtName.Text) ||
                String.IsNullOrEmpty(this.txtpaidAmount.Text) ||
                String.IsNullOrEmpty(this.txtPhoneNo.Text))
               

                return false;
            else
                return true;
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToSave())
                {
                    MessageBox.Show("Please fill all the Data");
                    return;
                }

                int totalItem = 0;
                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    int qty = int.Parse(row.Cells[5].Value.ToString());
                    totalItem += qty;
                }

                string CustomerName = this.txtName.Text;
                string PhoneNumber = this.txtPhoneNo.Text;
                double TotalPrice = CalculateTotal();
                int Total = totalItem;

                string insertOrderQuery = "INSERT INTO Orders (CustomerName, PhoneNumber, TotalItems, OrderDate, TotalPrice) VALUES" +
                                          " (@CustomerName, @PhoneNumber, @TotalItems, @OrderDate, @TotalPrice)";
                SqlParameter[] orderParams = new SqlParameter[]
                {
                    new SqlParameter("@CustomerName", CustomerName),
                    new SqlParameter("@PhoneNumber", PhoneNumber),
                    new SqlParameter("@TotalItems", Total),
                    new SqlParameter("@OrderDate", DateTime.Now),
                    new SqlParameter("@TotalPrice", TotalPrice)
                };
                int rowsAffected = Da.ExecuteDMLQuery(insertOrderQuery, orderParams);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Order processed successfully!");
                }
                else
                {
                    MessageBox.Show("Failed to process order. Please try again.");
                }

                this.PopulateGridView();

                dgvCart.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occured," + ex);
            }

     
        
        
        }

        private void btnSeaarchItem_Click(object sender, EventArgs e)
        {
            string sql = "select * from MenuList where ItemId = '" + this.txtSearchItem.Text + "' or Category = '" + this.txtSearchItem.Text + "' or ItemName = '" + this.txtSearchItem.Text + "';";
            this.PopulateGridView(sql);
        }

        private void txtAutoSearchItem_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from MenuList where ItemId like '" + this.txtAutoSearchItem.Text + "%' or ItemName like '" + this.txtAutoSearchItem.Text + "%' or Category like '" + this.txtAutoSearchItem.Text + "%' or Description like '" + this.txtAutoSearchItem.Text + "%';";
            this.PopulateGridView(sql);
        }

    
    }


}
