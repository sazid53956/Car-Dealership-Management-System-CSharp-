using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Project
{
    public partial class CreateAccount : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        
        string recievedUserId = "";

        public CreateAccount()
        {
            InitializeComponent();
        }

        public CreateAccount(string userIdFromOwner)
        {
            InitializeComponent();
            this.recievedUserId = userIdFromOwner;

            loadInfo();
        }
        private void Create_Account_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }

            type.Text = "CUSTOMER";
            if (string.IsNullOrWhiteSpace(recievedUserId))
            {
                userId.Text = "Auto Generated";
            }
            else
            {
                userId.Text = recievedUserId;
            }
        }
        private void CreateAccount_FormClosed(object sender, FormClosedEventArgs e)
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

                string query = "select * from USERS where [User Id] =" + Convert.ToInt32(recievedUserId);
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    name.Text = dr["Name"].ToString();
                    address.Text = dr["Address"].ToString();
                    phone.Text = dr["Phone"].ToString();
                    email.Text = dr["email"].ToString();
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

                if (string.IsNullOrWhiteSpace(name.Text))
                {
                    label10.Visible = true;
                    allValid = false;
                }
                else
                {
                    label10.Visible = false;
                }

                if (string.IsNullOrWhiteSpace(address.Text))
                {
                    label11.Visible = true;
                    allValid = false;
                }
                else
                {
                    label11.Visible = false;
                }

                if (string.IsNullOrWhiteSpace(phone.Text))
                {
                    label12.Visible = true;
                    allValid = false;
                }
                else
                {
                    label12.Visible = false;
                }

                if (!long.TryParse(phone.Text, out long phoneNumber))
                {
                    MessageBox.Show("Phone number must be numeric digits only!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    allValid = false;
                }

                if (string.IsNullOrWhiteSpace(email.Text))
                {
                    label13.Visible = true;
                    allValid = false;
                }
                else
                {
                    label13.Visible = false;
                }

                if (allValid)
                {
                    con.Open();

                    if (string.IsNullOrWhiteSpace(recievedUserId))
                    {
                        string query = @"INSERT INTO USERS([Name], [Email], [Phone], [Address], [User Type]) OUTPUT INSERTED.[User Id]
                                 VALUES (@name, @email, @phone, @address, @userType)";

                        SqlCommand cmd = new SqlCommand(query, con);

                        cmd.Parameters.AddWithValue("@name", name.Text);
                        cmd.Parameters.AddWithValue("@email", email.Text);
                        cmd.Parameters.AddWithValue("@phone", Convert.ToInt64(phone.Text));
                        cmd.Parameters.AddWithValue("@address", address.Text);
                        cmd.Parameters.AddWithValue("@userType", type.Text);

                        int newUserId = Convert.ToInt32(cmd.ExecuteScalar());

                        CreateAccount2 createAccount2 = new CreateAccount2(newUserId.ToString());
                        createAccount2.Show(this);
                    }
                    else
                    {
                        string query2 = @"UPDATE USERS SET [Name] = @name, [Email] = @email, [Phone] = @phone, [Address] = @address where [User Id] = @userId";
                        SqlCommand cmd2 = new SqlCommand(query2, con);

                        cmd2.Parameters.AddWithValue("@name", name.Text);
                        cmd2.Parameters.AddWithValue("@email", email.Text);
                        cmd2.Parameters.AddWithValue("@phone", Convert.ToInt64(phone.Text));
                        cmd2.Parameters.AddWithValue("@address", address.Text);
                        cmd2.Parameters.AddWithValue("@userId", userId.Text);
                        cmd2.ExecuteNonQuery();

                        CreateAccount2 createAccount2 = new CreateAccount2(recievedUserId);
                        createAccount2.Show(this);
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
            try
            {
                if (string.IsNullOrWhiteSpace(recievedUserId))
                {
                    LogIn logIn1 = new LogIn();
                    logIn1.Show(this);
                    return;
                }

                con.Open();

                string query = "delete from USERS where [User Id] =" + Convert.ToInt32(recievedUserId);
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                LogIn logIn = new LogIn();
                logIn.Show(this);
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
                if (!string.IsNullOrWhiteSpace(recievedUserId))
                {
                    con.Open();
                    string query = "delete from USERS where [User Id] =" + Convert.ToInt32(recievedUserId);
                    SqlCommand sqlCommand = new SqlCommand(query, con);
                    sqlCommand.ExecuteNonQuery();
                }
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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {con.Open();
                SqlCommand cmd = new SqlCommand("select Name from USERS where [User Id] = @userId");
                cmd.Parameters.AddWithValue("@userId", 11027);

                string name = Convert.ToString(cmd.ExecuteScalar());
                MessageBox.Show("YOUR NAME IS ");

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
