using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class Owner : Form
    {
        private FormLogin F1{get; set;}
        public Owner()
        {
            InitializeComponent();
        }

        public Owner(string text, FormLogin f1) : this()
        {
            this.lblHeading.Text += text;
            this.F1 = f1;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
                this.Hide();
                MessageBox.Show("bye bye");
                this.F1.Show();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnManageEmployee_Click(object sender, EventArgs e)
        {

        }



        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMenuList_Click(object sender, EventArgs e)
        {
            AddMenuList addMenuList = new AddMenuList();
            addMenuList.Show();
            this.Hide();
        }

        private void btnAllOrder_Click(object sender, EventArgs e)
        {
            OrderDetails orderDetails = new OrderDetails();
            orderDetails.Show();

            this.Hide();
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            OrderProcessing orderProcessing = new OrderProcessing();
            orderProcessing.Show();
            this.Hide();
        }

        private void adminAllUser1_Load(object sender, EventArgs e)
        {

        }
    }
}
