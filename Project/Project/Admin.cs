using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Hide();
            }
        }
        private void Admin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Owner != null)
            {
                Owner.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            logIn.Show(this);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void logInRecords_DoubleClick(object sender, EventArgs e)
        {
            LogInRecords logInRecords = new LogInRecords();
            logInRecords.TopLevel = false;
            logInRecords.FormBorderStyle = FormBorderStyle.None;
            logInRecords.AutoScroll = true;
            logInRecords.Dock = DockStyle.Fill; 
            this.mainPanel.Controls.Clear(); 
            this.mainPanel.Controls.Add(logInRecords);
            logInRecords.Show();
        }

        private void users_DoubleClick(object sender, EventArgs e)
        {
            UserRecords userRecords = new UserRecords();
            userRecords.TopLevel = false;
            userRecords.FormBorderStyle = FormBorderStyle.None;
            userRecords.AutoScroll = true;
            userRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(userRecords);
            userRecords.Show();
        }

        private void customers_DoubleClick(object sender, EventArgs e)
        {
            CustomerRecords customerRecords = new CustomerRecords();
            customerRecords.TopLevel = false;
            customerRecords.FormBorderStyle = FormBorderStyle.None;
            customerRecords.AutoScroll = true;
            customerRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(customerRecords);
            customerRecords.Show();
        }

        private void accounts_DoubleClick(object sender, EventArgs e)
        {
            AccountRecords accountRecords = new AccountRecords();
            accountRecords.TopLevel = false;
            accountRecords.FormBorderStyle = FormBorderStyle.None;
            accountRecords.AutoScroll = true;
            accountRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(accountRecords);
            accountRecords.Show();
        }

        private void employees_DoubleClick(object sender, EventArgs e)
        {
            EmployeeRecords employeeRecords = new EmployeeRecords();
            employeeRecords.TopLevel = false;
            employeeRecords.FormBorderStyle = FormBorderStyle.None;
            employeeRecords.AutoScroll = true;
            employeeRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(employeeRecords);
            employeeRecords.Show();
        }

        private void orders_DoubleClick(object sender, EventArgs e)
        {
            OrderRecords orderRecords = new OrderRecords();
            orderRecords.TopLevel = false;
            orderRecords.FormBorderStyle = FormBorderStyle.None;
            orderRecords.AutoScroll = true;
            orderRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(orderRecords);
            orderRecords.Show();
        }

        private void cars_DoubleClick(object sender, EventArgs e)
        {
            CarRecords carRecords = new CarRecords();
            carRecords.TopLevel = false;
            carRecords.FormBorderStyle = FormBorderStyle.None;
            carRecords.AutoScroll = true;
            carRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(carRecords);
            carRecords.Show();
        }

        private void carImages_DoubleClick(object sender, EventArgs e)
        {
            CarImagesRecords carImagesRecords = new CarImagesRecords();
            carImagesRecords.TopLevel = false;
            carImagesRecords.FormBorderStyle = FormBorderStyle.None;
            carImagesRecords.AutoScroll = true;
            carImagesRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(carImagesRecords);
            carImagesRecords.Show();
        }

        private void payments_DoubleClick(object sender, EventArgs e)
        {
            PaymentRecords paymentRecords = new PaymentRecords();
            paymentRecords.TopLevel = false;
            paymentRecords.FormBorderStyle = FormBorderStyle.None;
            paymentRecords.AutoScroll = true;
            paymentRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(paymentRecords);
            paymentRecords.Show();
        }

        private void feedbacks_DoubleClick(object sender, EventArgs e)
        {
            FeedbackRecords feedbackRecords = new FeedbackRecords();
            feedbackRecords.TopLevel = false;
            feedbackRecords.FormBorderStyle= FormBorderStyle.None;
            feedbackRecords.AutoScroll = true;
            feedbackRecords.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Clear();
            this.mainPanel.Controls.Add(feedbackRecords);
            feedbackRecords.Show();
        }

    }
}
