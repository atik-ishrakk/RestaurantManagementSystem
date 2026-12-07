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
    public partial class Employee : Form
    {
        private FormLogin F1 {  get; set; }
        public Employee()
        {
            InitializeComponent();
        }

        public Employee(string text, FormLogin f1) : this()
        {
            this.lblHeading.Text += text;
            this.F1 = f1;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            MessageBox.Show("bye bye tata");
            this.F1.Show();
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OrderProcessing orderProcessing = new OrderProcessing();
            orderProcessing.Show();
            this.Hide();
        }
    }
}
