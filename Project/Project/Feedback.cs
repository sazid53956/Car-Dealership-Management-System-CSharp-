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
    public partial class Feedback : Form
    {
        string recievedCarId, recievedCustomerId, recievedUserId;

        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");

        public Feedback()
        {
            InitializeComponent();
        }
        public Feedback(string carIdFromOwner, string customerIdFromOwner, string userIdFromOwner)
        {
            InitializeComponent();

            recievedCustomerId = customerIdFromOwner;
            recievedCarId = carIdFromOwner;
            recievedUserId = userIdFromOwner;
        }
        private void Feedback_Load(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Hide();
            }
            SetStars(0);
            loadInfo();
        }

        private void loadInfo()
        {
            try
            {

                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT Brand, Model, Year, Image FROM CARS WHERE [Car Id] = @CarId", con);
                cmd.Parameters.Add("@CarId", SqlDbType.VarChar).Value = recievedCarId;

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    carId.Text = recievedCarId;
                    customerId.Text =  recievedCustomerId;
                    brand.Text = dr["Brand"].ToString();
                    model.Text =  dr["Model"].ToString();
                    year.Text = dr["Year"].ToString();
                    string imagePath = dr["Image"].ToString();
                    carImage.Image = Image.FromFile(imagePath);
                    carImage.SizeMode = PictureBoxSizeMode.Zoom;
                }
                dr.Close();

                SqlCommand cmd2 = new SqlCommand("SELECT ISNULL(MAX([Feedback Id]), 0) + 1 FROM FEEDBACKS", con);
                int nextId = Convert.ToInt32(cmd2.ExecuteScalar());
                feedbackId.Text = nextId.ToString();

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
        
        private void Feedback_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Owner != null)
            {
                Owner.Close();
            }
        }

        int rating = 0;
        private void picStar_Click(object sender, EventArgs e)
        {
            label8.Hide();
            PictureBox clickedStar = (PictureBox)sender;
            rating = int.Parse(clickedStar.Tag.ToString());
            SetStars(rating);
        }

        private void submit_Click(object sender, EventArgs e)
        {           
            if (rating == 0)
            {
                label8.Show();
                return;
            } else
            {
                label8.Hide();
            }

            if (string.IsNullOrWhiteSpace(txtFeedback.Text))
            {
                txtFeedback.Text = "Give us some comment please.";
                txtFeedback.ForeColor = Color.Red;
                return;
            }
            try
            {           
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO FEEDBACKS ([Customer Id], [Car Id], [Rating], [Comment], [Date]) VALUES (@CustomerId, @carId, @rating, @comment, @date)", con);
                
                cmd.Parameters.AddWithValue("@customerId", recievedCustomerId);
                cmd.Parameters.AddWithValue("@carId", recievedCarId.ToString());
                cmd.Parameters.AddWithValue("@rating", rating);
                cmd.Parameters.AddWithValue("@comment", txtFeedback.Text);
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thank you. Your feedback has been submitted successfully.");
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

        private void SetStars(int value)
        {
            PictureBox[] stars = {picStar1, picStar2, picStar3, picStar4, picStar5};
        
            for (int i = 0; i < stars.Length; i++)
            {
                if (i < value)
                {
                    stars[i].Image = Properties.Resources.star_filled;
                    stars[i].SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    stars[i].Image = Properties.Resources.star_empty;
                    stars[i].SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }
    }
}
