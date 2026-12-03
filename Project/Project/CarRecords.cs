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
    public partial class CarRecords : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Sazid-PC;Initial Catalog=\"Project Group 6\";Integrated Security=True");

        public CarRecords()
        {
            InitializeComponent();
        }

        private void CarRecords_Load(object sender, EventArgs e)
        {
            loadInfo();
        }

        private void loadInfo()
        {
            try
            {
                con.Open();

                string query = "SELECT * FROM CARS";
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

        private void newCommand()
        {
            carId.Text = "Auto Generated";
            brand.Text = "";
            model.Text = "";
            year.Text = "";
            color.Text = "";
            price.Text = "";
            carType.Text = "";
            engineCC.Text = "";
            engineType.Text = "";
            transmission.Text = "";
            fuelType.Text = "";
            fuelCapacity.Text = "";
            description.Text = "";
            imagePath.Text = "";
            warranty.Text = "";
            condition.SelectedItem = null;
            status.SelectedItem = null;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "select * from CARS where [Car Id] = " + Convert.ToInt32(txtSearch.Text);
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
            txtSearch.Text = "Seacrh by Car Id";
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
                int Id = int.Parse(this.dataGridView1.Rows[selectedIndex].Cells[0].Value.ToString());

                con.Open();

                string query = "select * from CARS where [Car Id] =" + Id;
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                da.Fill(ds);

                DataTable dt = ds.Tables[0];

                carId.Text = dt.Rows[0]["Car Id"].ToString();
                brand.Text = dt.Rows[0]["Brand"].ToString();
                model.Text = dt.Rows[0]["Model"].ToString();
                year.Text = dt.Rows[0]["Year"].ToString();
                price.Text = dt.Rows[0]["Price"].ToString();
                carType.Text = dt.Rows[0]["Car Type"].ToString().ToUpper();
                color.Text = dt.Rows[0]["Color"].ToString();
                engineCC.Text = dt.Rows[0]["Engine CC"].ToString();
                engineType.Text = dt.Rows[0]["Engine Type"].ToString();
                warranty.Text = dt.Rows[0]["Warranty"].ToString();
                condition.Text = dt.Rows[0]["Condition"].ToString();
                status.Text = dt.Rows[0]["Status"].ToString();
                transmission.Text = dt.Rows[0]["Gear System"].ToString();
                fuelType.Text = dt.Rows[0]["Fuel Type"].ToString();
                fuelCapacity.Text = dt.Rows[0]["Fuel Capacity"].ToString();
                description.Text = dt.Rows[0]["Description"].ToString();
                imagePath.Text = dt.Rows[0]["Image"].ToString();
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

                if (string.IsNullOrWhiteSpace(brand.Text)        || string.IsNullOrWhiteSpace(model.Text)      ||
                    string.IsNullOrWhiteSpace(year.Text)         || string.IsNullOrWhiteSpace(price.Text)      ||
                    string.IsNullOrWhiteSpace(color.Text)        || string.IsNullOrWhiteSpace(carType.Text)    ||
                    string.IsNullOrWhiteSpace(engineCC.Text)     || string.IsNullOrWhiteSpace(engineType.Text) ||
                    string.IsNullOrWhiteSpace(transmission.Text) || string.IsNullOrWhiteSpace(fuelType.Text)   ||
                    string.IsNullOrWhiteSpace(fuelCapacity.Text) || string.IsNullOrWhiteSpace(condition.Text)  ||
                    string.IsNullOrWhiteSpace(status.Text))
                {
                    MessageBox.Show("Fill the must required fields. (excluding description, image and warranty)");
                    return;
                }

                con.Open();

                string query = @"update CARS set [Brand] = @brand, [Model] = @model, [Year] = @year, [Color] = @color,
                                 [Price] = @price, [Car Type] = @carType, [Engine CC] = @engineCC, [Engine Type] = @engineType,                
                                 [Gear System] = @transmission, [Fuel Type] = @fuelType, [Fuel Capacity] = @fuelCapacity,                
                                 [Description] = @description, [Condition] = @condition, [Status] = @status, [Warranty] = @warranty,
                                 [Image] = @image where [Car Id] = @carId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@carId", Convert.ToInt32(carId.Text));
                cmd.Parameters.AddWithValue("@brand", brand.Text);
                cmd.Parameters.AddWithValue("@model", model.Text);
                cmd.Parameters.AddWithValue("@year", year.Text);
                cmd.Parameters.AddWithValue("@color", color.Text);
                cmd.Parameters.AddWithValue("@price", price.Text);
                cmd.Parameters.AddWithValue("@carType", carType.Text);
                cmd.Parameters.AddWithValue("@engineCC", engineCC.Text);
                cmd.Parameters.AddWithValue("@engineType", engineType.Text);
                cmd.Parameters.AddWithValue("@transmission", transmission.Text);
                cmd.Parameters.AddWithValue("@fuelType", fuelType.Text);
                cmd.Parameters.AddWithValue("@fuelCapacity", fuelCapacity.Text);
                cmd.Parameters.AddWithValue("@description", description.Text);
                cmd.Parameters.AddWithValue("@condition", condition.Text);
                cmd.Parameters.AddWithValue("@status", status.Text);
                cmd.Parameters.AddWithValue("@warranty", warranty.Text);
                cmd.Parameters.AddWithValue("@image", imagePath.Text);

                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show("Car Updated Successfully");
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

                if (string.IsNullOrWhiteSpace(brand.Text) || string.IsNullOrWhiteSpace(model.Text) ||
                    string.IsNullOrWhiteSpace(year.Text) || string.IsNullOrWhiteSpace(price.Text) ||
                    string.IsNullOrWhiteSpace(color.Text) || string.IsNullOrWhiteSpace(carType.Text) ||
                    string.IsNullOrWhiteSpace(engineCC.Text) || string.IsNullOrWhiteSpace(engineType.Text) ||
                    string.IsNullOrWhiteSpace(transmission.Text) || string.IsNullOrWhiteSpace(fuelType.Text) ||
                    string.IsNullOrWhiteSpace(fuelCapacity.Text) || string.IsNullOrWhiteSpace(condition.Text) ||
                    string.IsNullOrWhiteSpace(status.Text))
                {
                    MessageBox.Show("Fill the must required fields. (except description, image and warranty)");
                    return;
                }

                con.Open();

                string query = @"insert into CARS ([Brand], [Model], [Year], [Color],
                                    [Price], [Car Type], [Engine CC], [Engine Type],                
                                    [Gear System], [Fuel Type], [Fuel Capacity],                
                                    [Description], [Condition], [Status], [Warranty], [Image]) 
                                    values (@brand, @model, @year, @color, @price, @carType, 
                                    @engineCC, @engineType, @transmission, @fuelType, @fuelCapacity, 
                                    @description, @condition, @status, @warranty, @image)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@brand", brand.Text);
                cmd.Parameters.AddWithValue("@model", model.Text);
                cmd.Parameters.AddWithValue("@year", Convert.ToInt32(year.Text));
                cmd.Parameters.AddWithValue("@color", color.Text);
                cmd.Parameters.AddWithValue("@price", Convert.ToInt32(price.Text));
                cmd.Parameters.AddWithValue("@carType", carType.Text);
                cmd.Parameters.AddWithValue("@engineCC", engineCC.Text);
                cmd.Parameters.AddWithValue("@engineType", engineType.Text);
                cmd.Parameters.AddWithValue("@transmission", transmission.Text);
                cmd.Parameters.AddWithValue("@fuelType", fuelType.Text);
                cmd.Parameters.AddWithValue("@fuelCapacity", fuelCapacity.Text);
                cmd.Parameters.AddWithValue("@description", description.Text);
                cmd.Parameters.AddWithValue("@condition", condition.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@status", status.Text);
                cmd.Parameters.AddWithValue("@warranty", warranty.Text);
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

                string query = "delete from CARS where [Car Id] = @carId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@carId", Convert.ToInt32(carId.Text));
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
