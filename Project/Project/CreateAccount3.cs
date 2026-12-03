using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data.SqlClient;


namespace Project
{
    public partial class CreateAccount3 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        
        string recievedUserId;
        string recievedCustomerId;
        public CreateAccount3(string userIdFromOwner, string customerIdFromOwner)
        {
            InitializeComponent();

            recievedUserId = userIdFromOwner;
            recievedCustomerId = customerIdFromOwner;
        }

        private void CreateAccount3_Load(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Hide();
            }
        }

        private void btnEye_MouseDown(object sender, MouseEventArgs e)
        {
            password.PasswordChar = '\0';
        }

        private void btnEye_MouseUp(object sender, MouseEventArgs e)
        {
            password.PasswordChar = '*';
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                bool allValid = true;

                if (string.IsNullOrWhiteSpace(username.Text))
                {
                    label10.Visible = true;
                    allValid = false;
                }
                else
                {
                    label10.Visible = false;
                }

                if (string.IsNullOrWhiteSpace(password.Text))
                {
                    label11.Visible = true;
                    allValid = false;
                }
                else
                {
                    label11.Visible = false;
                }

                if (allValid)
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"INSERT INTO [ACCOUNTS] 
                                                ([Username],[Password], [Date], [User Id]) 
                                                VALUES (@UserName, @Password, @Date, @UserId)", con);

                    cmd.Parameters.AddWithValue("@UserName", username.Text);
                    cmd.Parameters.AddWithValue("@Password", password.Text);
                    cmd.Parameters.AddWithValue("@Date", date.Value);
                    cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(recievedUserId));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Welcome to SA CARS. \nNow you can log in using your username and password. THANK YOU.");
                    LogIn login = new LogIn();
                    login.Show(this);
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

        private void CreateAccount3_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Owner != null)
            {
                Owner.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {          
            CreateAccount2 createAccount2 = new CreateAccount2(recievedUserId, recievedCustomerId);
            createAccount2.Show(this);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM CUSTOMERS WHERE [Customer Id] =" + Convert.ToInt32(recievedCustomerId), con);
                cmd.ExecuteNonQuery();
                SqlCommand cmd2 = new SqlCommand("DELETE FROM USERS WHERE [User Id] =" + Convert.ToInt32(recievedUserId), con);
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

        private void username_Click(object sender, EventArgs e)
        {
            if (username.Text == "[username must be unique]")
            {
                username.Text = string.Empty;
            }
        }
    }
}
