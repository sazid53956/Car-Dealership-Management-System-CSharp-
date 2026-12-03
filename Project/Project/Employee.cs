using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Project
{
    public partial class Employee : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");

        string recievedUserId;

        public Employee()
        {
            InitializeComponent();
        }
        public Employee(string userIdFromOwner)
        {
            InitializeComponent();
            recievedUserId = userIdFromOwner;
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Hide();
            }

            panel1.Width = 0;
            panel2.Width = 0;
            LoadOrders();
            showInfo();

            txtName.Visible = false;
            txtPhone.Visible = false;
            txtAddress.Visible = false;
            txtEmail.Visible = false;
            btnSave.Visible = false;
        }

        private void Employee_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Owner != null)
            {
                Owner.Close();
            }
        }

        bool isPanelVisible = false;
        private void showInfo()
        {
            try
            {
                con.Open();

                string query1 = "SELECT [Name], [Address], [Phone], [Email], [User Type] FROM USERS WHERE [User Id] = @userId";
                SqlCommand cmd1 = new SqlCommand(query1, con);
                cmd1.Parameters.AddWithValue("@userId", recievedUserId);

                SqlDataReader dr1 = cmd1.ExecuteReader();
                if (dr1.Read())
                {
                    name.Text = dr1["Name"].ToString();
                    address.Text = dr1["Address"].ToString();
                    phone.Text = dr1["Phone"].ToString();
                    email.Text = dr1["Email"].ToString();
                    userType.Text = dr1["User Type"].ToString();
                }
                dr1.Close();

                string query2 = "SELECT [Employee Id], [Post], [Salary], [Hire Date] FROM EMPLOYEES WHERE [User Id] = @userId";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@userId", recievedUserId);

                SqlDataReader dr2 = cmd2.ExecuteReader();
                if (dr2.Read())
                {
                    employeeId.Text = dr2["Employee Id"].ToString();
                    post.Text = dr2["Post"].ToString();
                    hireDate.Text = dr2["Hire Date"].ToString();
                }
                dr2.Close();

                string query3 = "SELECT [Username] FROM ACCOUNTS WHERE [User Id] = @userId";
                SqlCommand cmd3 = new SqlCommand(query3, con);
                cmd3.Parameters.AddWithValue("@userId", recievedUserId);

                SqlDataReader dr3 = cmd3.ExecuteReader();
                if (dr3.Read())
                {
                    username.Text = dr3["Username"].ToString();
                }
                dr3.Close();

                userId.Text = recievedUserId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            showInfo();
            if (!isPanelVisible)
            {
                timer1.Tag = "open";
                pictureBox1.Image = Properties.Resources.profileIcon;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                ordersPending.Hide();
            }
            else
            {
                timer1.Tag = "close";
                pictureBox1.Image = null;
                ordersPending.Show();
            }
            timer1.Start();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timer1.Tag.ToString() == "open")
            {
                panel1.Width += 20;
                if (panel1.Width >= 410)
                {
                    timer1.Stop();
                    isPanelVisible = true;
                }
            }
            else if (timer1.Tag.ToString() == "close")
            {
                panel1.Width -= 20;
                if (panel1.Width <= 0)
                {
                    timer1.Stop();
                    isPanelVisible = false;
                }
            }
        }

        private void logOut_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            logIn.Show(this);
        }

        private void hide_Click(object sender, EventArgs e)
        {
            timer1.Tag = "close";
            pictureBox1.Image = null;
            timer1.Start();
            ordersPending.Show();
        }

        bool isPanelVisible2 = false;
        private void ordersPending_Click(object sender, EventArgs e)
        {
            if (!isPanelVisible2)
            {
                timer2.Tag = "open";
            }
            else
            {
                timer2.Tag = "close";
            }
            timer2.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (timer2.Tag.ToString() == "open")
            {
                panel2.Width += 20;
                if (panel2.Width >= 610)
                {
                    timer2.Stop();
                    isPanelVisible2 = true;
                }
            }
            else if (timer2.Tag.ToString() == "close")
            {
                panel2.Width -= 20;
                if (panel2.Width <= 0)
                {
                    timer2.Stop();
                    isPanelVisible2 = false;
                }
            }
        }

        private void LoadOrders()
        {
            try
            {
                con.Open();

                string query = @"SELECT 
                                    C.[Car Id], 
                                    C.[Brand], 
                                    C.[Model], 
                                    CU.[Customer Id],
                                    O.[Order Id],
                                    ISNULL(P.[Payment Status], 'PENDING') AS [Payment Status] 
                                FROM [ORDERS] O
                                JOIN [CARS] C ON O.[Car Id] = C.[Car Id]
                                JOIN [CUSTOMERS] CU ON O.[Customer Id] = CU.[Customer Id]
                                LEFT JOIN [PAYMENTS] P ON O.[Pay Id] = P.[Pay Id]
                                WHERE O.[Status] = @orderStatus";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@orderStatus", "PENDING");
                
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        int selectedOrderId = -1;
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedOrderId = Convert.ToInt32(row.Cells["Order Id"].Value);
                row.Selected = true;
            }
        }
        private void approve_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            UpdateOrderStatus("SUCCESSFUL");
            MessageBox.Show("Order Successful");
        }

        private void reject_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            UpdateOrderStatus("REJECTED");
            MessageBox.Show("Order Rejected");
        }

        private void UpdateOrderStatus(string newStatus)
        {
            try
            {
                con.Open();

                string query = "UPDATE [ORDERS] SET [Status] = @status, [Employee Id] = @employeeId WHERE [Order Id] = @orderId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@employeeId", Convert.ToInt32(employeeId.Text));
                cmd.Parameters.AddWithValue("@orderId", selectedOrderId);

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
        private void close_Click(object sender, EventArgs e)
        {
            timer2.Tag = "close";
            timer2.Start();
        }

        bool isTxtVisible; 
        private void edit_Click(object sender, EventArgs e)
        {
        
            try
            {
                if (!isTxtVisible)
                {
                    isTxtVisible = true;
            
                    txtName.Visible = true;
                    txtPhone.Visible = true;
                    txtAddress.Visible = true;
                    txtEmail.Visible = true;
                    btnSave.Visible = true;
            
                    con.Open();
            
                    string query = "Select [Name], [Address], [Phone], [Email] from USERS where [User Id] = @userId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@userId", Convert.ToInt32(userId.Text));
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtName.Text = dr["Name"].ToString();
                        txtAddress.Text = dr["Address"].ToString();
                        txtPhone.Text = dr["Phone"].ToString();
                        txtEmail.Text = dr["Email"].ToString();
                    }
                    dr.Close();
                }
                else
                {
                    isTxtVisible = false;
            
                    txtName.Visible = false;
                    txtPhone.Visible = false;
                    txtAddress.Visible = false;
                    txtEmail.Visible = false;
                    btnSave.Visible = false;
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
                con.Open();

                string query1 = "update USERS set [Name] = @name, [Address] = @address, [Phone] = @phone, [Email] = @email where [User Id] = @userId";
                SqlCommand cmd1 = new SqlCommand(query1, con);
                cmd1.Parameters.AddWithValue("@userId", userId.Text);
                cmd1.Parameters.AddWithValue("@name", txtName.Text);
                cmd1.Parameters.AddWithValue("@address", txtAddress.Text);
                cmd1.Parameters.AddWithValue("@phone", Convert.ToInt64(txtPhone.Text));
                cmd1.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd1.ExecuteNonQuery();

                txtName.Visible = false;
                txtPhone.Visible = false;
                txtAddress.Visible = false;
                txtEmail.Visible = false;
                btnSave.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
                showInfo();
            }  
        }
    }
}

