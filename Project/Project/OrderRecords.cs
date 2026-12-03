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
    public partial class OrderRecords : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        public OrderRecords()
        {
            InitializeComponent();
        }
        private void OrderRecords_Load(object sender, EventArgs e)
        {
            loadInfo();
        }
        private void loadInfo()
        {
            try
            {
                con.Open();

                string query = "select * from ORDERS";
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "select * from ORDERS where [Order Id] = " + Convert.ToInt32(txtSearch.Text);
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            loadInfo();
            txtSearch.Text = "Search By Order ID";
        }

        private void btnExid_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int selectedIndex = e.RowIndex;
                if (selectedIndex < 0)
                {
                    this.dataGridView1.ClearSelection();
                    return;
                }
                int Id = int.Parse(this.dataGridView1.Rows[selectedIndex].Cells[0].Value.ToString());

                con.Open();

                string query = @"select 
                                    O.[Order Id],
                                    O.[Customer Id],
                                    O.[Car Id],
                                    O.[Status] AS [Order Status],
                                ISNULL(P.[Payment Status], 'PENDING') as [Payment Status]
                                from ORDERS O 
                                left join PAYMENTS P on O.[Pay Id] = O.[Pay Id]
                                where [Order Id] =" + Id;
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                adapter.Fill(ds);

                DataTable dt = ds.Tables[0];

                orderId.Text = dt.Rows[0]["Order Id"].ToString();
                customerId.Text = dt.Rows[0]["Customer Id"].ToString();
                carId.Text = dt.Rows[0]["Car Id"].ToString();
                paymentStatus.Text = dt.Rows[0]["Payment Status"].ToString();
                orderStatus.Text = dt.Rows[0]["Order Status"].ToString();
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
       
        private void UpdateOrderStatus(string newStatus)
        {
            try
            {
                con.Open();

                string query = "UPDATE [ORDERS] SET [Status] = @status, [Employee Id] = @employeeId WHERE [Order Id] = @orderId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@employeeId", 111111);
                cmd.Parameters.AddWithValue("@orderId", Convert.ToInt32(orderId.Text));

                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        
        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(orderId.Text))
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            UpdateOrderStatus("SUCCESSFUL");
            MessageBox.Show("Order Successful");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(orderId.Text))
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            UpdateOrderStatus("REJECTED");
            MessageBox.Show("Order Rejected");
        }
    }
}
