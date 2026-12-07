using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class AddMenuList : Form
    {
        private DataAccess Da { get; set; }

        private Owner O1 { get; set; }

        public AddMenuList()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            this.PopulateGridView();
        }

        public void PopulateGridView(string sql = "select * from MenuList;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvMenuCrud.AutoGenerateColumns = false;
            this.dgvMenuCrud.DataSource = ds.Tables[0];
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void btnAddItems_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if data is valid
                if (!IsValidToSave())
                {
                    MessageBox.Show("Please fill all the Data");
                    return;
                }

                // Check if username already exists
                var checkQuery = "SELECT * FROM MenuList WHERE ItemName = @ItemName";
                var ds = this.Da.ExecuteQuery(checkQuery, new SqlParameter("@ItemId", this.txtItemID.Text));

                if (ds.Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show(this.txtItemID.Text + " is already exists");
                    return;
                }

                // Insert
                var query = "INSERT INTO MenuList VALUES (@ItemId,@ItemName, @Description, @Category, @Price)";
                var count = this.Da.ExecuteDMLQuery(query,
                    new SqlParameter("@ItemId", this.txtItemID.Text),
                    new SqlParameter("@ItemName", this.txtItemName.Text),
                    new SqlParameter("@Description", this.txtDescription.Text),
                    new SqlParameter("@Category", this.txtCategory.Text),
                    new SqlParameter("@Price", this.txtPrice.Text));

                if (count == 1)
                    MessageBox.Show("User data has been added properly");
                else
                    MessageBox.Show("User data saving failed");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error has occured:\n" + exc.Message);
            }
        }
        private void ClearAll()
        {
            this.txtItemID.Clear();
            this.txtItemName.Text = "";
            this.txtDescription.Clear();
            this.txtCategory.Clear();
            this.txtPrice.Clear();
            this.txtSearchItem.Clear();
            this.txtAutoSearchItem.Clear();

            this.dgvMenuCrud.ClearSelection();
            //this.AutoIdGenerate();
        }

        private bool IsValidToSave()
        {
            if (String.IsNullOrEmpty(this.txtItemID.Text) ||
                String.IsNullOrEmpty(this.txtItemName.Text) ||
                String.IsNullOrEmpty(this.txtDescription.Text) ||
                String.IsNullOrEmpty(this.txtCategory.Text) ||
                String.IsNullOrEmpty(this.txtPrice.Text))

                return false;
            else
                return true;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClearItems_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void btnSeaarchItem_Click(object sender, EventArgs e)
        {
            string sql = "select * from MenuList where ItemId = '" + this.txtSearchItem.Text + "' or Category = '" + this.txtSearchItem.Text + "' or ItemName = '" + this.txtSearchItem.Text + "';";
            this.PopulateGridView(sql);
        }

        private void btnUpdateItems_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToSave())
                {
                    MessageBox.Show("Please fill all the Data");
                    return;
                }

                // Check if username already exists
                var checkQuery = "SELECT * FROM MenuList WHERE ItemId = @ItemId";
                var ds = this.Da.ExecuteQuery(checkQuery, new SqlParameter("@ItemId", this.txtItemID.Text));

                if (ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show(this.txtItemID.Text + " does not exist");
                    return;
                }

                // Update
                var query = "UPDATE MenuList SET ItemName = @ItemName, description = @description, category = @category, price = @price, WHERE ItemId = @ItemId";
                var count = this.Da.ExecuteDMLQuery(query, new SqlParameter("@ItemName", this.txtItemName.Text),
                    new SqlParameter("@description", this.txtDescription.Text),
                    new SqlParameter("@category", this.txtCategory.Text),
                    new SqlParameter("@price", this.txtPrice.Text),
                    new SqlParameter("@ItemId", this.txtItemID.Text));

                if (count == 1)
                    MessageBox.Show("User data has been updated properly");
                else
                    MessageBox.Show("User data updating failed");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error has occured  :\n" + exc.Message);
            }
        }

        private void txtAutoSearchItem_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from MenuList where ItemId like '" + this.txtAutoSearchItem.Text + "%' or ItemName like '" + this.txtAutoSearchItem.Text + "%' or Category like '" + this.txtAutoSearchItem.Text + "%' or Description like '" + this.txtAutoSearchItem.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void dgvMenuCrud_DoubleClick(object sender, EventArgs e)
        {
           
                this.txtItemID.Text = this.dgvMenuCrud.CurrentRow.Cells[0].Value.ToString();
                this.txtItemName.Text = this.dgvMenuCrud.CurrentRow.Cells[1].Value.ToString();
                this.txtDescription.Text = this.dgvMenuCrud.CurrentRow.Cells[2].Value.ToString();
                this.txtCategory.Text = this.dgvMenuCrud.CurrentRow.Cells[3].Value.ToString();
                this.txtPrice.Text = this.dgvMenuCrud.CurrentRow.Cells[4].Value.ToString();

        }

        private void btnShowItems_Click(object sender, EventArgs e)
        {
            string sql = "select * from MenuList;";
            this.PopulateGridView(sql);
        }

        private void btnRemoveItems_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvMenuCrud.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to remove the data", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure to remove the data?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (result == DialogResult.No)
                    return;

                string id = this.dgvMenuCrud.CurrentRow.Cells["ItemId"].Value.ToString();
                var Username = this.dgvMenuCrud.CurrentRow.Cells[1].Value.ToString();
                var query = "delete from MenuList where ItemId =@id;";
                var count = this.Da.ExecuteDMLQuery(query, new SqlParameter("@id", id));

                if (count == 1)
                    MessageBox.Show(Username.ToUpper() + " has been removed from the list.");
                else
                    MessageBox.Show("User data remove failed");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error has occured:\n" + exc.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MessageBox.Show("bye bye");
            this.O1.Show();
        }
    }
}
