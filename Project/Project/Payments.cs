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
    public partial class Payments : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        
        double recievedAmount;
        string recievedCustomerId;
        string recievedUserId;
        string recievedOrderId;

        public Payments(double amountFromOwner, string customerIdFromOwner, string userIdFromOwner, string orderIdFromOwner)
        {
            InitializeComponent();
            this.recievedAmount = amountFromOwner;
            this.recievedCustomerId = customerIdFromOwner;
            this.recievedUserId = userIdFromOwner;
            this.recievedOrderId = orderIdFromOwner;
        }

        private void Payments_Load(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Hide();
            }

            txtCustomerId.Text = recievedCustomerId.ToString();
            txtAmount.Text = recievedAmount.ToString();
        }

        private void Payments_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Owner != null)
            {
                Owner.Close();
            }
        }

        private void payNow_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "insert into PAYMENTS ([Pay Id], [Amount], [Method], [Payment Status], [Date], [Customer Id]) values (@payId, @amount, @method, @paymentStatus, @date, @customerID)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@payId", Convert.ToInt32(txtPaymentId.Text));
                cmd.Parameters.AddWithValue("@amount", recievedAmount);
                cmd.Parameters.AddWithValue("@method", cbMethod.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@paymentStatus", "DONE");
                cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                cmd.Parameters.AddWithValue("@customerId", Convert.ToInt32(recievedCustomerId));
                cmd.ExecuteNonQuery();

                MessageBox.Show("Payment Successfully Done");

                string query2 = "update ORDERS set [Pay Id] = @payId2 where [Order Id] = @orderId";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@payId2", Convert.ToInt32(txtPaymentId.Text));
                cmd2.Parameters.AddWithValue("@orderId", Convert.ToInt32(recievedOrderId));
                cmd2.ExecuteNonQuery();

                Customer customer = new Customer(recievedUserId);
                customer.Show(this);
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

        private void payLater_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer(recievedUserId);
            customer.Show(this);
        }
    }
}
