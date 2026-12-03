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
    public partial class EmployeeRecords : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        public EmployeeRecords()
        {
            InitializeComponent();
        }

        private void EmployeeRecords_Load(object sender, EventArgs e)
        {
            loadInfo();
        }
        private void loadInfo()
        {
            try
            {
                con.Open();

                string query = "select * from EMPLOYEES";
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
            employeeId.Text = "Auto Generated";
            salary.Text = "";
            post.SelectedItem = null;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            loadInfo();
            txtSearch.Text = "Search by Employee ID";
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

                string query = "select * from EMLOYEES where [Employee Id] = " + Convert.ToInt32(txtSearch.Text);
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
                if (string.IsNullOrWhiteSpace(userId.Text) || string.IsNullOrWhiteSpace(employeeId.Text) || string.IsNullOrWhiteSpace(post.Text)
                    || string.IsNullOrWhiteSpace(salary.Text) || string.IsNullOrWhiteSpace(hireDate.Text))
                {
                    MessageBox.Show("Please fill all the fields.");
                    return;
                }

                con.Open();

                string query = "insert into EMPLOYEES([Post], [Salary], [Hire Date], [User Id]) values (@post, @salary, @hireDate, @userId)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@userId", Convert.ToInt32(userId.Text));
                cmd.Parameters.AddWithValue("@post", post.Text);
                cmd.Parameters.AddWithValue("@salary", Convert.ToDouble(salary.Text));
                cmd.Parameters.AddWithValue("@hireDate", hireDate.Value);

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
                int Id = int.Parse(this.dataGridView1.Rows[selectedIndex].Cells[0].Value.ToString());

                con.Open();

                string query = "select * from EMPLOYEES where [Employee Id] =" + Id;
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                adapter.Fill(ds);

                DataTable dt = ds.Tables[0];

                userId.Text = dt.Rows[0]["User Id"].ToString();
                employeeId.Text = dt.Rows[0]["Employee Id"].ToString();
                post.SelectedItem = dt.Rows[0]["Post"].ToString();
                salary.Text = dt.Rows[0]["Salary"].ToString();
                hireDate.Text = dt.Rows[0]["Hire Date"].ToString();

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
                if (string.IsNullOrWhiteSpace(employeeId.Text))
                {
                    MessageBox.Show("Please select a row first.");
                }

                if (string.IsNullOrWhiteSpace(userId.Text) || string.IsNullOrWhiteSpace(post.Text) ||
                    string.IsNullOrWhiteSpace(salary.Text) || string.IsNullOrWhiteSpace(hireDate.Text))
                {
                    MessageBox.Show("Please fill all the fields.");
                    return;
                }

                con.Open();

                string query = "update EMPLOYEES set [Post] = @post, [Salary] = @salary, [Hire Date] = @hireDate, [User Id] = @userId where [Employee Id] = @employeeId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@userId", Convert.ToInt32(userId.Text));
                cmd.Parameters.AddWithValue("@post", post.Text);
                cmd.Parameters.AddWithValue("@salary", Convert.ToDouble(salary.Text));
                cmd.Parameters.AddWithValue("@hireDate", hireDate.Value);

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

                if (string.IsNullOrWhiteSpace(employeeId.Text))
                {
                    MessageBox.Show("Please select a user first.");
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this employee?", "CONFIRM DELETE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    string query = "delete from EMPLOYEES where [Employee Id] = " + Convert.ToInt32(employeeId.Text);
                    SqlCommand cmd = new SqlCommand(query, con);

                    int x = cmd.ExecuteNonQuery();
                    if (x > 0)
                    {
                        MessageBox.Show("Employee DELETED successfully");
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
