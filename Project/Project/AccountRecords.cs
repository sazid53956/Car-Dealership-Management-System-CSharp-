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
    public partial class AccountRecords : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        public AccountRecords()
        {
            InitializeComponent();
        }

        private void CustomerRecord_Load(object sender, EventArgs e)
        {
            loadInfo();
        }

        private void loadInfo()
        {

            try
            {
                con.Open();

                string query = "select * from ACCOUNTS";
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
                con.Close();
            }
        }

        private void newCommand()
        {
            userId.Text = "";
            userId.ReadOnly = false;
            username.Text = "";
            password.Text = "";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            loadInfo();
            txtSearch.Text = "Search by Username";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "select * from ACCOUNTS where [Username] = " + txtSearch.Text;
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
                con.Close();
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            newCommand();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId.Text) || string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(password.Text))
                {
                    MessageBox.Show("Please fill all the fields.");
                    return;
                }

                con.Open();

                string query = "insert into ACCOUNTS ([Username], [Password], [User Id], [Date]) values (@username, @password, @userId, @date)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@userId", Convert.ToInt32(userId.Text));
                cmd.Parameters.AddWithValue("@username", username.Text);
                cmd.Parameters.AddWithValue("@password", password.Text);
                cmd.Parameters.AddWithValue("@date", DateTime.Now);

                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show("Data Saved Successfully");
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
                int Id = int.Parse(this.dataGridView1.Rows[selectedIndex].Cells[3].Value.ToString());

                con.Open();

                string query = "select * from ACCOUNTS where [User Id] =" + Id;
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                adapter.Fill(ds);

                DataTable dt = ds.Tables[0];

                userId.Text = dt.Rows[0]["User Id"].ToString();
                username.Text = dt.Rows[0]["Username"].ToString();
                password.Text = dt.Rows[0]["Password"].ToString();

                userId.ReadOnly = true;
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
                if (string.IsNullOrWhiteSpace(userId.Text))
                {
                    MessageBox.Show("Please select a row first.");
                }

                if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(password.Text))
                {
                    MessageBox.Show("Please fill all the fields.");
                    return;
                }

                con.Open();

                string query = "update ACCOUNTS set [Username] = @username, [Password] = @password, [User Id] = @userId where [User Id] = @userId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@userId", Convert.ToInt32(userId.Text));
                cmd.Parameters.AddWithValue("@username", username.Text);
                cmd.Parameters.AddWithValue("@password", password.Text);

                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show("Row Updated Successfully.");
                }
                else
                {
                    MessageBox.Show("Updating Failed.");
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
                    MessageBox.Show("Please select an account first.");
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this account?", "CONFIRM DELETE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    string query = "delete from ACCOUNTS where [User Id] = " + Convert.ToInt32(userId.Text);
                    SqlCommand cmd = new SqlCommand(query, con);

                    int x = cmd.ExecuteNonQuery();
                    if (x > 0)
                    {
                        MessageBox.Show("Account DELETED successfully");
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
    }
}
