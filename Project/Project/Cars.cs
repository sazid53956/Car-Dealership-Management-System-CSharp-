using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public partial class Cars : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");
        
        string recievedCustomerId;
        string recievedUserId;

        public Cars()
        {
            InitializeComponent();
        }
        public Cars(string customerIdFromOwner, string userIdFromOwner)
        {
            InitializeComponent();
            recievedCustomerId = customerIdFromOwner;
            recievedUserId = userIdFromOwner;
        }
        private void Cars_Load(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Hide();
            }

            customerId.Text = recievedCustomerId;
            loadCars();
            panel2.Visible = false;
        }
        private void Cars_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Owner != null)
            {
                Owner.Close();
            }
        }
        public void loadCars()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();

                con.Open();

                string query = "SELECT * FROM [CARS]";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Panel card = new Panel();
                    card.Width = 300;
                    card.Height = 350;
                    card.BorderStyle = BorderStyle.FixedSingle;
                    card.Margin = new Padding(10);

                    PictureBox pic = new PictureBox();
                    pic.Width = 280;
                    pic.Height = 175;
                    pic.Top = 10;
                    pic.Left = 10;
                    pic.SizeMode = PictureBoxSizeMode.StretchImage;
                    string imagePath = dr["Image"].ToString();
                    try 
                    {
                        pic.Image = Image.FromFile(imagePath);
                    }
                    catch
                    {
                        pic.Image = null;
                    }

                    Label brand = new Label();
                    brand.Text = "Brand : " + dr["Brand"].ToString();
                    brand.Top = 200;
                    brand.Left = 10;
                    brand.AutoSize = true;

                    Label model = new Label();
                    model.Text = "Model : " + dr["Model"].ToString();
                    model.Top = 230;
                    model.Left = 10;
                    model.AutoSize = true;

                    Label price = new Label();
                    price.Text = "Price : " + dr["Price"].ToString();
                    price.Top = 260;
                    price.Left = 10;
                    price.AutoSize = true;

                    Button viewDetails = new Button();
                    viewDetails.Text = "View Details";
                    viewDetails.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
                    viewDetails.Top = 310;
                    viewDetails.Left = 190;
                    viewDetails.Width = 100;
                    viewDetails.Height = 30;
                    viewDetails.Tag = dr["Car Id"].ToString();
                    viewDetails.Click += viewDetails_Click;

                    card.Controls.Add(pic);
                    card.Controls.Add(brand);
                    card.Controls.Add(model);
                    card.Controls.Add(price);
                    card.Controls.Add(viewDetails);

                    flowLayoutPanel1.Controls.Add(card);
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
        private void showCarDetails(int carId)
        {
            try
            {
                con.Open();

                string query = "select * from CARS where [Car Id] = @carId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@carId", carId);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblCarId.Text = carId.ToString();
                    lblBrand.Text = dr["Brand"].ToString();
                    lblModel.Text = dr["Model"].ToString();
                    lblYear.Text = dr["Year"].ToString();
                    lblPrice.Text = dr["Price"].ToString() + "$";
                    lblCarType.Text = dr["Car Type"].ToString().ToUpper();
                    lblColor.Text = dr["Color"].ToString();
                    lblEngineCC.Text = dr["Engine CC"].ToString();
                    lblEngineType.Text = dr["Engine Type"].ToString();
                    lblWarranty.Text = dr["Warranty"].ToString();
                    lblCondition.Text = dr["Condition"].ToString();
                    lblStatus.Text = dr["Status"].ToString();
                    lblGear.Text = dr["Gear System"].ToString();
                    lblFuelType.Text = dr["Fuel Type"].ToString();
                    lblFuelCapacity.Text = dr["Fuel Capacity"].ToString();
                    description.Text = dr["Description"].ToString();
                }
                dr.Close();

                string query2 = "select [Image] from CAR_IMAGES where [Car Id] = @carId";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@carId", carId);

                SqlDataAdapter da = new SqlDataAdapter(cmd2);
                DataTable dt = new DataTable();
                da.Fill(dt);

                PictureBox[] pics = {pic1, pic2, pic3, pic4, pic5};

                foreach (var pic in pics)
                {
                    pic.Visible = false;
                    pic.Image = null;
                }

                for (int i = 0; i < dt.Rows.Count && i < pics.Length; i++)
                {
                    string imagePath = dt.Rows[i]["Image"].ToString();  
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        Image image = Image.FromFile(imagePath);
                        pics[i].Image = image;
                        pics[i].Visible = true;

                        pics[i].Click += PictureBox_Click;
                        pics[i].SizeMode = PictureBoxSizeMode.Zoom;

                        if (i == 0) picView.Image = image;
                    }
                }
                picView.SizeMode = PictureBoxSizeMode.Zoom;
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
        private void PictureBox_Click (object sender, EventArgs e)
        {
            PictureBox pic = sender as PictureBox;
            if (pic != null && pic.Image != null)
            {
                picView.Image = pic.Image;
                picView.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        private void order_Click (object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "insert into ORDERS([Price], [Date], [Status], [Customer Id], [Car Id]) values (@price, @date, @status, @customerId, @carId)";
                SqlCommand cmd = new SqlCommand(query, con);
                string price = lblPrice.Text.Replace("$", "").Trim();
                cmd.Parameters.AddWithValue("@price", Convert.ToDouble(price));
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                cmd.Parameters.AddWithValue("@status", "PENDING");
                cmd.Parameters.AddWithValue("@customerId", Convert.ToInt32(recievedCustomerId));
                cmd.Parameters.AddWithValue("@carId", Convert.ToInt32(lblCarId.Text));
                cmd.ExecuteNonQuery();

                MessageBox.Show("Booking Car ID: " + lblCarId.Text);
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
        private void viewDetails_Click (object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string carId = btn.Tag.ToString();

            panel2.Visible = true;
            showCarDetails(Convert.ToInt32(carId));
        }
        private void refresh_Click(object sender, EventArgs e)
        {
            loadCars();
            panel2.Visible = false;
        }
        private void back_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer(recievedUserId);
            customer.Show(this);
        }
        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }       
    }
}
