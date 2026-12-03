using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;
using System.Data.SqlClient;

namespace Project
{
    public partial class LogIn : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        
        public LogIn()
        {
            InitializeComponent();
        }

        private void LogIn_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
        }
        private void LogIn_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Owner != null)
            { 
                Owner.Close();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CreateAccount CreateAccount = new CreateAccount();
            CreateAccount.Show(this);
        }

        private void btnEye_MouseDown(object sender, MouseEventArgs e)
        {
            password.PasswordChar = '\0';
        }

        private void btnEye_MouseUp(object sender, MouseEventArgs e)
        {
            password.PasswordChar = '*';
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            if (username.Text == "admin" && password.Text == "admin")
            {
                Admin admin = new Admin();
                admin.Show(this);
                return;
            }

            if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(password.Text))
            {
                invalid.Show();
                return;
            }

            try
            {              
                con.Open();

                string query = "SELECT [User Id] FROM [ACCOUNTS] WHERE [Username] = @username AND [Password] = @password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@username", username.Text);
                cmd.Parameters.AddWithValue("@password", password.Text);

                var result = cmd.ExecuteScalar();

                if (result == null)
                {
                    invalid.Show();
                    return;
                }

                int userId = Convert.ToInt32(result);
        
                string query2 = "SELECT [User Type] FROM USERS WHERE [User Id] = @userId";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@userId", userId);

                string userType = Convert.ToString(cmd2.ExecuteScalar());

                if (userType.Equals("CUSTOMER", StringComparison.OrdinalIgnoreCase))
                {
                    Customer customer = new Customer(userId.ToString());
                    customer.Show(this);
                }
                else if (userType.Equals("EMPLOYEE", StringComparison.OrdinalIgnoreCase))
                {
                    Employee employee = new Employee(userId.ToString());
                    employee.Show(this);  
                }
                else
                {
                    MessageBox.Show("Unknown user type found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                string query3 = "insert into LOG_IN_RECORDS values (@username, @date)";
                SqlCommand cmd3 = new SqlCommand(query3, con);
                cmd3.Parameters.AddWithValue("@username", username.Text);
                cmd3.Parameters.AddWithValue("@date", DateTime.Now);
                cmd3.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
