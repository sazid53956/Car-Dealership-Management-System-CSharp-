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
    public partial class Customer : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        
        string recievedUserId;

        public Customer()
        {
            InitializeComponent();
        }

        public Customer(string userIdFromOwner)
        {
            InitializeComponent();
            recievedUserId = userIdFromOwner;
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Hide();
            }

            showInfo();

            panel1.Width = 0;
            panel2.Height = 0;

            cancelOrder.Visible = false;
            giveFeedback.Visible = false;
            makePayment.Visible = false;

            txtName.Visible = false;
            txtEmail.Visible = false;
            txtAddress.Visible = false;
            txtPhone.Visible = false;
            txtLicenseNo.Visible = false;
            btnSave.Visible = false;
        }

        private void cars_Click(object sender, EventArgs e)
        {
            Cars cars = new Cars(CustomerId.ToString(), recievedUserId.ToString());
            cars.Show(this);
        }

        string CustomerId;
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

                string query2 = "SELECT [Customer Id], [Driving License], [Type] FROM CUSTOMERS WHERE [User Id] = @userId";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@userId", recievedUserId);

                SqlDataReader dr2 = cmd2.ExecuteReader();
                if (dr2.Read())
                {
                    customerId.Text = dr2["Customer Id"].ToString();
                    licenseNo.Text = dr2["Driving License"].ToString();
                    type.Text = dr2["Type"].ToString();
                }
                CustomerId = customerId.Text.ToString();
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
                MessageBox.Show(ex.Message);
            }
            finally
            {
               con.Close();
            }
        }

        bool isPanelVisible = false;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (!isPanelVisible)
            {
                timer1.Tag = "open";
                pictureBox1.Image = Properties.Resources.profileIcon;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                timer1.Tag = "close";
                pictureBox1.Image = null;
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

        private void Customer_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Owner != null)
            {
                Owner.Close();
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
        }

        bool isPanelVisible2 = false;
        private void orders_Click(object sender, EventArgs e)
        {
            LoadPreviousOrders();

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
                panel2.Height += 20;
                if (panel2.Height >= 200)
                {
                    timer2.Stop();
                    isPanelVisible2 = true;
                }
            }
            else if (timer2.Tag.ToString() == "close")
            {
                panel2.Height -= 20;
                if (panel2.Height <= 0)
                {
                    timer2.Stop();
                    isPanelVisible2 = false;
                }
            }
        }

        private void hideOrders_Click(object sender, EventArgs e)
        {
            timer2.Tag = "close";
            timer2.Start();
        }
        private void LoadPreviousOrders()
        {
            try
            {
                con.Open();

                string query = @"SELECT 
                            O.[Order Id], 
                            O.[Date] as [Order Date], 
                            O.[Price], 
                            O.[Status],
                            c.[Car Id],
                            c.[Brand],
                            c.[Model],
                            ISNULL(P.[Payment Status], 'PENDING') AS [Payment Status]
                        FROM ORDERS O
                        JOIN CUSTOMERS CU ON O.[Customer Id] = CU.[Customer Id]
                        JOIN CARS C ON O.[Car Id] = C.[Car Id]
                        LEFT JOIN PAYMENTS P ON O.[Pay Id] = P.[Pay Id]
                        WHERE CU.[User Id] = @userId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@userId", recievedUserId);

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        int selectedOrderId = -1;
        int selectedCarId = -1;
        string selectedOrderStatus = "";
        string selectedPaymentStatus = "";
        int selectedAmount = -1;
        private void dataGridViewOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    selectedOrderId = Convert.ToInt32(row.Cells["Order Id"].Value);
                    selectedCarId = Convert.ToInt32(row.Cells["Car Id"].Value);
                    selectedOrderStatus = row.Cells["Status"].Value.ToString();
                    selectedPaymentStatus = row.Cells["Payment Status"].Value.ToString();
                    selectedAmount = Convert.ToInt32(row.Cells["Price"].Value);

                    if (selectedOrderStatus.Equals("pending", StringComparison.OrdinalIgnoreCase))
                    {
                        cancelOrder.Visible = true;
                        if (selectedPaymentStatus.Equals("pending", StringComparison.OrdinalIgnoreCase))
                        {
                            makePayment.Visible = true;
                        }
                        else
                        {
                            makePayment.Visible = false;
                        }
                            giveFeedback.Visible = false;
                    }
                    else if (selectedOrderStatus.Equals("successful", StringComparison.OrdinalIgnoreCase))
                    {
                        giveFeedback.Visible = true;
                        cancelOrder.Visible = false;
                        makePayment.Visible = false;
                    }
                    else
                    {
                        giveFeedback.Visible= false;
                        cancelOrder.Visible= false;
                        makePayment.Visible= false;
                    }
                }
            }
            catch ( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void cancelOrder_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to cancel this order?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    con.Open();

                    string query = "UPDATE ORDERS SET [Status] = @status WHERE [Order Id] = @orderId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@orderId", selectedOrderId);
                    cmd.Parameters.AddWithValue("@status", "Cancelled");
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Order canceled successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error canceling order: " + ex.Message);
                }
                finally
                {
                    con.Close();
                    LoadPreviousOrders();
                }
            }
        }

        private void giveFeedback_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            Feedback feedback = new Feedback(selectedCarId.ToString(), CustomerId.ToString(), recievedUserId);
            feedback.Show(this);
        }

        private void makePayment_Click(object sender, EventArgs e)
        {
            Payments payments = new Payments(selectedAmount, CustomerId.ToString(), recievedUserId.ToString(), selectedOrderId.ToString());
            payments.Show(this);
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
                    txtLicenseNo.Visible = true;
                    btnSave.Visible = true;

                    con.Open();

                    string query = @"Select 
                                    U.[Name],
                                    U.[Address],
                                    U.[Phone],
                                    U.[Email],
                                    C.[Driving License]
                                    from USERS U
                                    join CUSTOMERS C on U.[User Id] = C.[User Id]
                                    where U.[User Id] = @userId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@userId", Convert.ToInt32(userId.Text));
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtName.Text = dr["Name"].ToString();
                        txtAddress.Text = dr["Address"].ToString();
                        txtPhone.Text = dr["Phone"].ToString();
                        txtEmail.Text = dr["Email"].ToString();
                        txtLicenseNo.Text = dr["Driving License"].ToString();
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
                    txtLicenseNo.Visible = false;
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

                string query2 = "update CUSTOMERS set [Driving License] = @drivingLicense where [User Id] = @userId";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@userId", userId.Text);
                cmd2.Parameters.AddWithValue("@drivingLicense", txtLicenseNo.Text);
                cmd2.ExecuteNonQuery();

                txtName.Visible = false;
                txtPhone.Visible = false;
                txtAddress.Visible = false;
                txtEmail.Visible = false;
                txtLicenseNo.Visible = false;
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
