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
    public partial class AdminAllUser : UserControl
    {
        private DataAccess Da { get; set; }

        public AdminAllUser()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            this.PopulateGridView();
        }

        public void PopulateGridView(string sql = "select * from UserInfo;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvUser.AutoGenerateColumns = false;
            this.dgvUser.DataSource = ds.Tables[0];
        }

        private void btnAddUser_Click(object sender, EventArgs e)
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
                var checkQuery = "SELECT * FROM UserInfo WHERE username = @username";
                var ds = this.Da.ExecuteQuery(checkQuery, new SqlParameter("@username", this.txtAdminUserID.Text));

                if (ds.Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show(this.txtAdminUserID.Text + " is already exists");
                    return;
                }

                // Insert
                var query = "INSERT INTO UserInfo VALUES (@id,@username, @password, @role)";
                var count = this.Da.ExecuteDMLQuery(query,
                    new SqlParameter("@id", this.txtAdminUserID.Text),
                    new SqlParameter("@username", this.txtAdminUserName.Text),
                    new SqlParameter("@password", this.txtAdminPassword.Text),
                    new SqlParameter("@role", this.txtAdminRole.Text)); ;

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
        // Data validation
        private bool IsValidToSave()
        {
            if (String.IsNullOrEmpty(this.txtAdminUserName.Text) ||
                String.IsNullOrEmpty(this.txtAdminPassword.Text) ||
                String.IsNullOrEmpty(this.txtAdminUserID.Text) ||
                String.IsNullOrEmpty(this.txtAdminRole.Text))

                return false;
            else
                return true;
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToSave())
                {
                    MessageBox.Show("Please fill all the Data");
                    return;
                }

                // Check if username already exists
                var checkQuery = "SELECT * FROM UserInfo WHERE UserID = @UserID";
                var ds = this.Da.ExecuteQuery(checkQuery, new SqlParameter("@UserID", this.txtAdminUserID.Text));

                if (ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show(this.txtAdminUserID.Text + " does not exist");
                    return;
                }

                // Update
                var query = "UPDATE UserInfo SET password = @password, role = @role, username = @username WHERE userID = @userID";
                var count = this.Da.ExecuteDMLQuery(query, new SqlParameter("@password", this.txtAdminPassword.Text),
                    new SqlParameter("@role", this.txtAdminRole.Text),
                    new SqlParameter("@username", this.txtAdminUserName.Text),
                    new SqlParameter("@userID", this.txtAdminUserID.Text));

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

        private void ClearAll()
        {
            this.txtAdminUserID.Clear();
            this.txtAdminUserName.Text = "";
            this.txtAdminPassword.Clear();
            this.txtAdminRole.Clear();
            //this.txtSearch.Clear();
            //this.txtAutoSearch.Clear();

            this.dgvUser.ClearSelection();
            //this.AutoIdGenerate();
        }

        private void btnClearUser_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void dgvUser_DoubleClick(object sender, EventArgs e)
        {
            this.txtAdminUserID.Text = this.dgvUser.CurrentRow.Cells[0].Value.ToString();
            this.txtAdminUserName.Text = this.dgvUser.CurrentRow.Cells[1].Value.ToString();
            this.txtAdminPassword.Text = this.dgvUser.CurrentRow.Cells[2].Value.ToString();
            this.txtAdminRole.Text = this.dgvUser.CurrentRow.Cells[3].Value.ToString();        }

        private void btnRemoveUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvUser.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to remove the data", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure to remove the data?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (result == DialogResult.No)
                    return;

                string id = this.dgvUser.CurrentRow.Cells["UserID"].Value.ToString();
                var Username = this.dgvUser.CurrentRow.Cells[1].Value.ToString();
                var query = "delete from UserInfo where UserID =@id;";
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


        private void btnSeaarch_Click(object sender, EventArgs e)
        {
            string sql = "select * from UserInfo where UserID = '" + this.txtSearch.Text + "' or Username = '" + this.txtSearch.Text + "';";
            this.PopulateGridView(sql);

        }

        private void txtAutoSearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from UserInfo where UserID like '" + this.txtAutoSearch.Text + "%' or Username like '" + this.txtAutoSearch.Text + "%' or Username like '" + this.txtAutoSearch.Text + "%' or Role like '" + this.txtAutoSearch.Text + "%';";
            this.PopulateGridView(sql);

        }

        private void btnShowDetails_Click_1(object sender, EventArgs e)
        {
            string sql = "select * from UserInfo;";
            this.PopulateGridView(sql);

        }
    }
}
