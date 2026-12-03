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
    public partial class CreateAccount2 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");

        string recievedUserId;
        string recievedCustomerId;

        public CreateAccount2()
        {
            InitializeComponent();
           
        }
        public CreateAccount2(string userIdFromOwner)
        {
            InitializeComponent();

            recievedUserId = userIdFromOwner;
        }

        public CreateAccount2(string userIdFromOwner, string customerIdFromOwner)
        {
            InitializeComponent();

            recievedUserId = userIdFromOwner;
            recievedCustomerId = customerIdFromOwner;

            loadInfo();
        }

        private void CreateAccount2_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }

            userId.Text = recievedUserId;
            type.Text = "NEW";
            if (string.IsNullOrWhiteSpace(recievedCustomerId))
            {
                customerId.Text = "Auto Generated";
            }
            else
            {
                customerId.Text = recievedCustomerId;
            }
        }

        private void CreateAccount2_FormClosed(Object Sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Close();
            }
        }
        private void loadInfo()
        {
            try
            {
                con.Open();

                string query = "select * from CUSTOMERS where [Customer Id] =" + Convert.ToInt32(recievedCustomerId);
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    drivingLicense.Text = dr["Driving License"].ToString();
                }
                dr.Close();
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
        private void btnNext_Click(object sender, EventArgs e)
        {
            try
            {               
                bool allValid = true;

                if (string.IsNullOrWhiteSpace(drivingLicense.Text))
                {
                    label14.Visible = true;
                    allValid = false;
                }
                else
                {
                    label14.Visible = false;
                }

                if (allValid)
                {
                    if (string.IsNullOrWhiteSpace(recievedCustomerId))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand(@"INSERT INTO [CUSTOMERS] 
                                                    ([Driving License], [Type], [User Id]) 
                                                    OUTPUT INSERTED.[Customer Id]
                                                    VALUES (@DrivingLicense, @Type, @UserId)", con);

                        cmd.Parameters.AddWithValue("@DrivingLicense", Convert.ToInt32(drivingLicense.Text));
                        cmd.Parameters.AddWithValue("@Type", type.Text);
                        cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(userId.Text));

                        string newCustomerId = cmd.ExecuteScalar().ToString();

                        CreateAccount3 createAccount3 = new CreateAccount3(recievedUserId, newCustomerId);
                        createAccount3.Owner = this;
                        createAccount3.Show();
                    }
                    else
                    {
                        con.Open();
                        SqlCommand cmd2 = new SqlCommand("UPDATE CUSTOMERS SET [Driving License] = @drivingLicense WHERE [Customer Id] = @customerId", con);
                        cmd2.Parameters.AddWithValue("@drivingLicense", drivingLicense.Text);
                        cmd2.Parameters.AddWithValue("@customerId", customerId.Text);
                        cmd2.ExecuteNonQuery();

                        CreateAccount3 createAccount3 = new CreateAccount3(recievedUserId, recievedCustomerId);
                        createAccount3.Show(this);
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
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(recievedCustomerId))
            {
                CreateAccount createAccount = new CreateAccount(recievedUserId.ToString());
                createAccount.Show(this);
                return;
            }

            try
            {
                con.Open();

                string query = "delete from CUSTOMERS where [Customer Id] = " + Convert.ToInt32(recievedCustomerId);
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                CreateAccount createAccount = new CreateAccount(recievedUserId.ToString());
                createAccount.Show(this);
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
        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                if (!string.IsNullOrWhiteSpace(recievedCustomerId))
                {
                    SqlCommand cmd = new SqlCommand("delete from CUSTOMERS where [Customer Id] =" + Convert.ToInt32(recievedCustomerId), con);
                    cmd.ExecuteNonQuery();
                }

                SqlCommand cmd2 = new SqlCommand("delete from USERS where [User Id] =" + Convert.ToInt32(recievedUserId), con);
                cmd2.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
                this.Close();
            }
        }
    }
}
