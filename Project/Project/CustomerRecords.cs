using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Project
{
    public partial class CustomerRecords : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        public CustomerRecords()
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

                string query = "select * from CUSTOMERS";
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
            customerId.Text = "Auto Generated";
            licenseNo.Text = "";
            customerType.SelectedItem = null;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            loadInfo();
            txtSearch.Text = "Search by Customer ID";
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

                string query = "select * from CUSTOMERS where [Customer Id] = " + Convert.ToInt32(txtSearch.Text);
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

                string query = "select * from CUSTOMERS where [Customer Id] =" + Id;
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                adapter.Fill(ds);

                DataTable dt = ds.Tables[0];

                userId.Text = dt.Rows[0]["User Id"].ToString();
                customerId.Text = dt.Rows[0]["Customer Id"].ToString();
                licenseNo.Text = dt.Rows[0]["Driving License"].ToString();
                customerType.SelectedItem = dt.Rows[0]["Type"].ToString();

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
                if (string.IsNullOrWhiteSpace(customerId.Text))
                {
                    MessageBox.Show("Please select a row first.");
                }

                if (string.IsNullOrWhiteSpace(customerType.Text))
                {
                    MessageBox.Show("Please select a customer type.");
                    return;
                }

                con.Open();

                string query = "update CUSTOMERS set [Type] = @customerType where [Customer Id] = @customerId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@customerId", Convert.ToInt32(customerId.Text));
                cmd.Parameters.AddWithValue("@customerType", customerType.SelectedItem.ToString());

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
            catch(Exception ex)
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

                if (string.IsNullOrWhiteSpace(customerId.Text))
                {
                    MessageBox.Show("Please select a user first.");
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this customer?", "CONFIRM DELETE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    string query = "delete from CUSTOMERS where [Customer Id] = " + Convert.ToInt32(customerId.Text);
                    SqlCommand cmd = new SqlCommand(query, con);

                    int x = cmd.ExecuteNonQuery();
                    if (x > 0)
                    {
                        MessageBox.Show("Customer DELETED successfully");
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
