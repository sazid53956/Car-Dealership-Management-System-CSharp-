namespace Project
{
    partial class Admin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.carImages = new System.Windows.Forms.Label();
            this.orders = new System.Windows.Forms.Label();
            this.accounts = new System.Windows.Forms.Label();
            this.users = new System.Windows.Forms.Label();
            this.feedbacks = new System.Windows.Forms.Label();
            this.payments = new System.Windows.Forms.Label();
            this.cars = new System.Windows.Forms.Label();
            this.employees = new System.Windows.Forms.Label();
            this.customers = new System.Windows.Forms.Label();
            this.logInRecords = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.09872F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 81.90128F));
            this.tableLayoutPanel1.Controls.Add(this.mainPanel, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.681941F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 92.31806F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1641, 742);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // mainPanel
            // 
            this.mainPanel.BackgroundImage = global::Project.Properties.Resources.background_2;
            this.mainPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.mainPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(300, 60);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1338, 679);
            this.mainPanel.TabIndex = 3;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btnExit);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(300, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1338, 51);
            this.panel3.TabIndex = 2;
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.Location = new System.Drawing.Point(1178, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(150, 44);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnBack);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(291, 51);
            this.panel2.TabIndex = 1;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBack.Location = new System.Drawing.Point(22, 3);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(150, 44);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "BACK";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.carImages);
            this.panel1.Controls.Add(this.orders);
            this.panel1.Controls.Add(this.accounts);
            this.panel1.Controls.Add(this.users);
            this.panel1.Controls.Add(this.feedbacks);
            this.panel1.Controls.Add(this.payments);
            this.panel1.Controls.Add(this.cars);
            this.panel1.Controls.Add(this.employees);
            this.panel1.Controls.Add(this.customers);
            this.panel1.Controls.Add(this.logInRecords);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 60);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(291, 679);
            this.panel1.TabIndex = 0;
            // 
            // carImages
            // 
            this.carImages.AutoSize = true;
            this.carImages.BackColor = System.Drawing.Color.Transparent;
            this.carImages.Cursor = System.Windows.Forms.Cursors.Hand;
            this.carImages.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.carImages.Location = new System.Drawing.Point(17, 385);
            this.carImages.Name = "carImages";
            this.carImages.Size = new System.Drawing.Size(161, 29);
            this.carImages.TabIndex = 15;
            this.carImages.Text = "CAR_IMAGES";
            this.carImages.DoubleClick += new System.EventHandler(this.carImages_DoubleClick);
            // 
            // orders
            // 
            this.orders.AutoSize = true;
            this.orders.BackColor = System.Drawing.Color.Transparent;
            this.orders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.orders.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orders.Location = new System.Drawing.Point(17, 442);
            this.orders.Name = "orders";
            this.orders.Size = new System.Drawing.Size(110, 29);
            this.orders.TabIndex = 14;
            this.orders.Text = "ORDERS";
            this.orders.DoubleClick += new System.EventHandler(this.orders_DoubleClick);
            // 
            // accounts
            // 
            this.accounts.AutoSize = true;
            this.accounts.BackColor = System.Drawing.Color.Transparent;
            this.accounts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.accounts.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.accounts.Location = new System.Drawing.Point(17, 157);
            this.accounts.Name = "accounts";
            this.accounts.Size = new System.Drawing.Size(136, 29);
            this.accounts.TabIndex = 13;
            this.accounts.Text = "ACCOUNTS";
            this.accounts.DoubleClick += new System.EventHandler(this.accounts_DoubleClick);
            // 
            // users
            // 
            this.users.AutoSize = true;
            this.users.BackColor = System.Drawing.Color.Transparent;
            this.users.Cursor = System.Windows.Forms.Cursors.Hand;
            this.users.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.users.Location = new System.Drawing.Point(17, 100);
            this.users.Name = "users";
            this.users.Size = new System.Drawing.Size(87, 29);
            this.users.TabIndex = 12;
            this.users.Text = "USERS";
            this.users.DoubleClick += new System.EventHandler(this.users_DoubleClick);
            // 
            // feedbacks
            // 
            this.feedbacks.AutoSize = true;
            this.feedbacks.BackColor = System.Drawing.Color.Transparent;
            this.feedbacks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.feedbacks.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feedbacks.Location = new System.Drawing.Point(17, 556);
            this.feedbacks.Name = "feedbacks";
            this.feedbacks.Size = new System.Drawing.Size(150, 29);
            this.feedbacks.TabIndex = 11;
            this.feedbacks.Text = "FEEDBACKS";
            this.feedbacks.DoubleClick += new System.EventHandler(this.feedbacks_DoubleClick);
            // 
            // payments
            // 
            this.payments.AutoSize = true;
            this.payments.BackColor = System.Drawing.Color.Transparent;
            this.payments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.payments.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payments.Location = new System.Drawing.Point(17, 499);
            this.payments.Name = "payments";
            this.payments.Size = new System.Drawing.Size(138, 29);
            this.payments.TabIndex = 10;
            this.payments.Text = "PAYMENTS";
            this.payments.DoubleClick += new System.EventHandler(this.payments_DoubleClick);
            // 
            // cars
            // 
            this.cars.AutoSize = true;
            this.cars.BackColor = System.Drawing.Color.Transparent;
            this.cars.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cars.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cars.Location = new System.Drawing.Point(17, 328);
            this.cars.Name = "cars";
            this.cars.Size = new System.Drawing.Size(73, 29);
            this.cars.TabIndex = 9;
            this.cars.Text = "CARS";
            this.cars.DoubleClick += new System.EventHandler(this.cars_DoubleClick);
            // 
            // employees
            // 
            this.employees.AutoSize = true;
            this.employees.BackColor = System.Drawing.Color.Transparent;
            this.employees.Cursor = System.Windows.Forms.Cursors.Hand;
            this.employees.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employees.Location = new System.Drawing.Point(17, 271);
            this.employees.Name = "employees";
            this.employees.Size = new System.Drawing.Size(152, 29);
            this.employees.TabIndex = 8;
            this.employees.Text = "EMPLOYEES";
            this.employees.DoubleClick += new System.EventHandler(this.employees_DoubleClick);
            // 
            // customers
            // 
            this.customers.AutoSize = true;
            this.customers.BackColor = System.Drawing.Color.Transparent;
            this.customers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.customers.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customers.Location = new System.Drawing.Point(17, 214);
            this.customers.Name = "customers";
            this.customers.Size = new System.Drawing.Size(155, 29);
            this.customers.TabIndex = 7;
            this.customers.Text = "CUSTOMERS";
            this.customers.DoubleClick += new System.EventHandler(this.customers_DoubleClick);
            // 
            // logInRecords
            // 
            this.logInRecords.AutoSize = true;
            this.logInRecords.BackColor = System.Drawing.Color.Transparent;
            this.logInRecords.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logInRecords.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logInRecords.Location = new System.Drawing.Point(17, 43);
            this.logInRecords.Name = "logInRecords";
            this.logInRecords.Size = new System.Drawing.Size(223, 29);
            this.logInRecords.TabIndex = 6;
            this.logInRecords.Text = "LOG_IN_RECORDS";
            this.logInRecords.DoubleClick += new System.EventHandler(this.logInRecords_DoubleClick);
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1641, 742);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "Admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Admin_FormClosed);
            this.Load += new System.EventHandler(this.Admin_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label feedbacks;
        private System.Windows.Forms.Label payments;
        private System.Windows.Forms.Label cars;
        private System.Windows.Forms.Label employees;
        private System.Windows.Forms.Label customers;
        private System.Windows.Forms.Label logInRecords;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label users;
        private System.Windows.Forms.Label accounts;
        private System.Windows.Forms.Label orders;
        private System.Windows.Forms.Label carImages;
    }
}