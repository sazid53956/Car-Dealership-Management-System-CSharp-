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

namespace Project
{
    public partial class UserRecords : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");

        public UserRecords()
        {
            InitializeComponent();
        }

        private void UserRecords_Load(object sender, EventArgs e)
        {
            loadInfo();
        }

        private void loadInfo()
        {
            try
            {
                con.Open();

                string query = "SELECT * FROM USERS";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            loadInfo();
            txtSearch.Text = "Search by User ID";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT * FROM USERS WHERE [User ID] = @userId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@userId", Convert.ToInt32(txtSearch.Text));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void newCommand()
        {
            userId.Text = "Auto Generated";
            name.Text = "";
            address.Text = "";
            phone.Text = "";
            email.Text = "";
            userType.SelectedItem = "EMPLOYEE";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            newCommand();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.newCommand();

                int selectedIndex = e.RowIndex;
                if (selectedIndex < 0)
                {
                    this.dataGridView1.ClearSelection();
                    return;
                }
                int Id = int.Parse(this.dataGridView1.Rows[selectedIndex].Cells[0].Value.ToString());

                con.Open();

                string query = "select * from USERS where [User Id] =" + Id;
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                userId.Text = dt.Rows[0]["User Id"].ToString();
                name.Text = dt.Rows[0]["Name"].ToString();
                address.Text = dt.Rows[0]["Address"].ToString();
                phone.Text = dt.Rows[0]["Phone"].ToString();
                email.Text = dt.Rows[0]["Email"].ToString();
                userType.SelectedItem = dt.Rows[0]["User Type"].ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId.Text) || userId.Text == "Auto Generated")
                {
                    MessageBox.Show("Please select a user to update.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(name.Text) ||
                    string.IsNullOrWhiteSpace(address.Text) ||
                    string.IsNullOrWhiteSpace(phone.Text) ||
                    string.IsNullOrWhiteSpace(email.Text) ||
                    userType.SelectedItem == null)
                {
                    MessageBox.Show("Please fill all the fields to update.");
                    return;
                }

                con.Open();

                string query = "update USERS set [Name] = @name, [Address] = @address, [Phone] = @phone, [Email] = @email, [User Type] = @userType where [User Id] = @userId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name.Text);
                cmd.Parameters.AddWithValue("@address", address.Text);
                cmd.Parameters.AddWithValue("@phone", phone.Text);
                cmd.Parameters.AddWithValue("@email", email.Text);
                cmd.Parameters.AddWithValue("@userType", userType.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@userId", Convert.ToInt32(userId.Text));

                int x = cmd.ExecuteNonQuery();

                if (x > 0)
                {
                    MessageBox.Show("Row Updated Successfully.");
                }
                else
                {
                    MessageBox.Show("Update Failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
            
                if (string.IsNullOrWhiteSpace(userId.Text))
                {
                    MessageBox.Show("Please select a user first.");
                    return;
                }
            
                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this user?", "CONFIRM DELETE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
                if (confirm == DialogResult.Yes)
                {
                    if (userType.SelectedItem.ToString().Trim().Equals("CUSTOMER", StringComparison.OrdinalIgnoreCase))
                    {
                        string query = "select count(*) from CUSTOMERS where [User Id] = " + Convert.ToInt32(userId.Text);
                        SqlCommand cmd = new SqlCommand(query, con);
                        int a = Convert.ToInt32(cmd.ExecuteScalar());
                        if (a > 0)
                        {
                            string query2 = "delete from CUSTOMERS where [User Id] = " + Convert.ToInt32(userId.Text);
                            SqlCommand cmd2 = new SqlCommand(query2, con);
                            cmd2.ExecuteNonQuery();
                        }
                    }
                    else if (userType.SelectedItem.ToString().Trim().Equals("EMPLOYEE", StringComparison.OrdinalIgnoreCase))
                    {
                        string query = "select count(*) from EMPLOYEES where [User Id] = " + Convert.ToInt32(userId.Text);
                        SqlCommand cmd = new SqlCommand(query, con);
                        int a = Convert.ToInt32(cmd.ExecuteScalar());
                        if (a > 0)
                        {
                            string query2 = "delete from EMPLOYEES where [User Id] = " + Convert.ToInt32(userId.Text);
                            SqlCommand cmd2 = new SqlCommand(query2, con);
                            cmd2.ExecuteNonQuery();
                        }
                    }

                    string query3 = "select count(*) from Accounts where [User Id] = " + Convert.ToInt32(userId.Text);
                    SqlCommand cmd3 = new SqlCommand(query3, con);
                    int b = Convert.ToInt32(cmd3.ExecuteScalar());
                    if (b > 0)
                    {
                        string query4 = "delete from ACCOUNTS where [User Id] = " + Convert.ToInt32(userId.Text);
                        SqlCommand cmd4 = new SqlCommand(query4, con);
                        cmd4.ExecuteNonQuery();
                    }

                    string query5 = "delete from USERS where [User Id] = " + Convert.ToInt32(userId.Text);
                    SqlCommand cmd5 = new SqlCommand(query5, con);

                    int c = cmd5.ExecuteNonQuery();
                    if (c > 0)
                    {
                        MessageBox.Show("User DELETED successfully");
                    }
                    else
                    {
                        MessageBox.Show("Deletion Failed");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally 
            { 
                con.Close(); 
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (userId.Text != "Auto Generated")
                {
                    MessageBox.Show("Click 'New' before adding a new user.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(name.Text) ||
                    string.IsNullOrWhiteSpace(address.Text) ||
                    string.IsNullOrWhiteSpace(phone.Text) ||
                    string.IsNullOrWhiteSpace(email.Text) ||
                    userType.SelectedItem == null)
                {
                    MessageBox.Show("Please fill all the fields.");
                    return;
                }

                con.Open();

                string query = "insert into USERS ([Name], [Address], [Phone], [Email], [User Type]) values (@name, @address, @phone, @email, @userType)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name.Text);
                cmd.Parameters.AddWithValue("@address", address.Text);
                cmd.Parameters.AddWithValue("@phone", phone.Text);
                cmd.Parameters.AddWithValue("@email", email.Text);
                cmd.Parameters.AddWithValue("@userType", userType.SelectedItem.ToString());

                int x = cmd.ExecuteNonQuery();

                if (x > 0)
                {
                    MessageBox.Show("Data Saved Successfully.");
                }
                else
                {
                    MessageBox.Show("Saving Failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}

