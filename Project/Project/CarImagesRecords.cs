using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project
{
    public partial class CarImagesRecords : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");

        public CarImagesRecords()
        {
            InitializeComponent();
        }

        private void CarImagesRecords_Load(object sender, EventArgs e)
        {
            loadInfo();
        }

        private void loadInfo()
        {
            try
            {
                con.Open();

                string query = "SELECT * FROM CAR_IMAGES";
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

            label1.Visible = false;
            newImagePath.Visible = false;
        }

        private void newCommand()
        {
            carId.Text = "";
            imagePath.Text = "";

            label1.Visible = false;
            newImagePath.Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "select * from CAR_IMAGES where [Car Id] = " + Convert.ToInt32(txtSearch.Text);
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
            carId.ReadOnly = false;
            txtSearch.Text = "Search by Car Id";
        }

        private void btnExit_Click(object sender, EventArgs e)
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
                string ImagePath = this.dataGridView1.Rows[selectedIndex].Cells[0].Value.ToString();

                con.Open();

                string query = "select * from CAR_IMAGES where [Image] = @image";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@image", ImagePath);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                carId.Text = dt.Rows[0]["Car Id"].ToString();
                imagePath.Text = dt.Rows[0]["Image"].ToString();

                label1.Visible = true;
                newImagePath.Visible = true;
                carId.ReadOnly = true;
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            newCommand();
            carId.ReadOnly = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(carId.Text))
                {
                    MessageBox.Show("Please select a row first");
                    return;
                }

                if (string.IsNullOrWhiteSpace(imagePath.Text))
                {
                    MessageBox.Show("Fill the must required fields");
                    return;
                }

                con.Open();

                string query = @"update CAR_IMAGES set [Image] = @imagePath where [Image] = @image";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@image", imagePath.Text);
                cmd.Parameters.AddWithValue("@imagePath", newImagePath.Text);

                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show("Car Image Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Updating Failled");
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
                if (string.IsNullOrWhiteSpace(carId.Text))
                {
                    MessageBox.Show("Please select a row first");
                    return;
                }

                if (string.IsNullOrWhiteSpace(imagePath.Text))
                {
                    MessageBox.Show("Insert an image path first");
                    return;
                }

                con.Open();

                string query = "insert into CAR_IMAGES ([Car Id], [Image]) values (@carId, @image)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@carId", Convert.ToInt32(carId.Text));
                cmd.Parameters.AddWithValue("@image", imagePath.Text);

                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show("Data Saved Successfully");
                }
                else
                {
                    MessageBox.Show("Saving Failed");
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(carId.Text))
                {
                    MessageBox.Show("Please select a row first");
                    return;
                }

                con.Open();

                string query = "delete from CAR_IMAGES where [Image] = @image";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@image", imagePath.Text);
                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show("Car deleted successfully");
                }
                else
                {
                    MessageBox.Show("Deletion failled");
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
    }
}
