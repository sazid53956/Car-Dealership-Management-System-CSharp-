namespace Project
{
    partial class Customer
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Customer));
            this.cars = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.edit = new System.Windows.Forms.PictureBox();
            this.txtLicenseNo = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.orders = new System.Windows.Forms.Button();
            this.hide = new System.Windows.Forms.Button();
            this.logOut = new System.Windows.Forms.Button();
            this.type = new System.Windows.Forms.Label();
            this.licenseNo = new System.Windows.Forms.Label();
            this.customerId = new System.Windows.Forms.Label();
            this.userType = new System.Windows.Forms.Label();
            this.email = new System.Windows.Forms.Label();
            this.phone = new System.Windows.Forms.Label();
            this.address = new System.Windows.Forms.Label();
            this.name = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.userId = new System.Windows.Forms.Label();
            this.username = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.makePayment = new System.Windows.Forms.Button();
            this.giveFeedback = new System.Windows.Forms.Button();
            this.cancelOrder = new System.Windows.Forms.Button();
            this.hideOrders = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.btnSave = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.edit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // cars
            // 
            this.cars.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.cars.AutoSize = true;
            this.cars.BackColor = System.Drawing.Color.Transparent;
            this.cars.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cars.Font = new System.Drawing.Font("Times New Roman", 19.8F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cars.ForeColor = System.Drawing.SystemColors.Control;
            this.cars.Location = new System.Drawing.Point(813, 318);
            this.cars.Name = "cars";
            this.cars.Size = new System.Drawing.Size(101, 38);
            this.cars.TabIndex = 0;
            this.cars.Text = "CARS";
            this.cars.Click += new System.EventHandler(this.cars_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightSlateGray;
            this.panel1.BackgroundImage = global::Project.Properties.Resources.background1;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.edit);
            this.panel1.Controls.Add(this.txtLicenseNo);
            this.panel1.Controls.Add(this.txtEmail);
            this.panel1.Controls.Add(this.txtPhone);
            this.panel1.Controls.Add(this.txtAddress);
            this.panel1.Controls.Add(this.txtName);
            this.panel1.Controls.Add(this.orders);
            this.panel1.Controls.Add(this.hide);
            this.panel1.Controls.Add(this.logOut);
            this.panel1.Controls.Add(this.type);
            this.panel1.Controls.Add(this.licenseNo);
            this.panel1.Controls.Add(this.customerId);
            this.panel1.Controls.Add(this.userType);
            this.panel1.Controls.Add(this.email);
            this.panel1.Controls.Add(this.phone);
            this.panel1.Controls.Add(this.address);
            this.panel1.Controls.Add(this.name);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.userId);
            this.panel1.Controls.Add(this.username);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(404, 673);
            this.panel1.TabIndex = 1;
            // 
            // edit
            // 
            this.edit.BackColor = System.Drawing.Color.Transparent;
            this.edit.BackgroundImage = global::Project.Properties.Resources.edit_logo_removebg_preview;
            this.edit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.edit.Location = new System.Drawing.Point(305, 170);
            this.edit.Name = "edit";
            this.edit.Size = new System.Drawing.Size(47, 37);
            this.edit.TabIndex = 78;
            this.edit.TabStop = false;
            this.edit.Click += new System.EventHandler(this.edit_Click);
            // 
            // txtLicenseNo
            // 
            this.txtLicenseNo.Location = new System.Drawing.Point(137, 460);
            this.txtLicenseNo.Name = "txtLicenseNo";
            this.txtLicenseNo.Size = new System.Drawing.Size(232, 27);
            this.txtLicenseNo.TabIndex = 77;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(108, 341);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(261, 27);
            this.txtEmail.TabIndex = 76;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(108, 300);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(261, 27);
            this.txtPhone.TabIndex = 75;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(108, 259);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(261, 27);
            this.txtAddress.TabIndex = 74;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(83, 222);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(286, 27);
            this.txtName.TabIndex = 73;
            // 
            // orders
            // 
            this.orders.BackColor = System.Drawing.Color.Black;
            this.orders.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.orders.Font = new System.Drawing.Font("Showcard Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orders.ForeColor = System.Drawing.Color.Cyan;
            this.orders.Location = new System.Drawing.Point(39, 602);
            this.orders.Name = "orders";
            this.orders.Size = new System.Drawing.Size(104, 34);
            this.orders.TabIndex = 72;
            this.orders.Text = "ORDERS";
            this.orders.UseVisualStyleBackColor = false;
            this.orders.Click += new System.EventHandler(this.orders_Click);
            // 
            // hide
            // 
            this.hide.Dock = System.Windows.Forms.DockStyle.Right;
            this.hide.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hide.Location = new System.Drawing.Point(381, 0);
            this.hide.Name = "hide";
            this.hide.Size = new System.Drawing.Size(23, 673);
            this.hide.TabIndex = 71;
            this.hide.Text = "<";
            this.hide.UseVisualStyleBackColor = true;
            this.hide.Click += new System.EventHandler(this.hide_Click);
            // 
            // logOut
            // 
            this.logOut.BackColor = System.Drawing.Color.Black;
            this.logOut.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.logOut.Font = new System.Drawing.Font("Showcard Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOut.ForeColor = System.Drawing.Color.Cyan;
            this.logOut.Location = new System.Drawing.Point(248, 602);
            this.logOut.Name = "logOut";
            this.logOut.Size = new System.Drawing.Size(104, 34);
            this.logOut.TabIndex = 69;
            this.logOut.Text = "LOG OUT";
            this.logOut.UseVisualStyleBackColor = false;
            this.logOut.Click += new System.EventHandler(this.logOut_Click);
            // 
            // type
            // 
            this.type.AutoSize = true;
            this.type.BackColor = System.Drawing.Color.Transparent;
            this.type.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.type.ForeColor = System.Drawing.Color.DarkCyan;
            this.type.Location = new System.Drawing.Point(151, 491);
            this.type.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.type.Name = "type";
            this.type.Size = new System.Drawing.Size(63, 26);
            this.type.TabIndex = 68;
            this.type.Text = "Type";
            // 
            // licenseNo
            // 
            this.licenseNo.AutoSize = true;
            this.licenseNo.BackColor = System.Drawing.Color.Transparent;
            this.licenseNo.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.licenseNo.ForeColor = System.Drawing.Color.DarkCyan;
            this.licenseNo.Location = new System.Drawing.Point(151, 456);
            this.licenseNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.licenseNo.Name = "licenseNo";
            this.licenseNo.Size = new System.Drawing.Size(119, 26);
            this.licenseNo.TabIndex = 67;
            this.licenseNo.Text = "License No";
            // 
            // customerId
            // 
            this.customerId.AutoSize = true;
            this.customerId.BackColor = System.Drawing.Color.Transparent;
            this.customerId.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerId.ForeColor = System.Drawing.Color.DarkCyan;
            this.customerId.Location = new System.Drawing.Point(151, 417);
            this.customerId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customerId.Name = "customerId";
            this.customerId.Size = new System.Drawing.Size(144, 26);
            this.customerId.TabIndex = 66;
            this.customerId.Text = "Customer Id";
            // 
            // userType
            // 
            this.userType.AutoSize = true;
            this.userType.BackColor = System.Drawing.Color.Transparent;
            this.userType.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userType.ForeColor = System.Drawing.Color.DarkCyan;
            this.userType.Location = new System.Drawing.Point(151, 378);
            this.userType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.userType.Name = "userType";
            this.userType.Size = new System.Drawing.Size(116, 26);
            this.userType.TabIndex = 65;
            this.userType.Text = "User Type";
            // 
            // email
            // 
            this.email.AutoSize = true;
            this.email.BackColor = System.Drawing.Color.Transparent;
            this.email.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email.ForeColor = System.Drawing.Color.DarkCyan;
            this.email.Location = new System.Drawing.Point(151, 337);
            this.email.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(70, 26);
            this.email.TabIndex = 64;
            this.email.Text = "Email";
            // 
            // phone
            // 
            this.phone.AutoSize = true;
            this.phone.BackColor = System.Drawing.Color.Transparent;
            this.phone.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phone.ForeColor = System.Drawing.Color.DarkCyan;
            this.phone.Location = new System.Drawing.Point(151, 296);
            this.phone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.phone.Name = "phone";
            this.phone.Size = new System.Drawing.Size(80, 26);
            this.phone.TabIndex = 63;
            this.phone.Text = "Phone";
            // 
            // address
            // 
            this.address.AutoSize = true;
            this.address.BackColor = System.Drawing.Color.Transparent;
            this.address.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address.ForeColor = System.Drawing.Color.DarkCyan;
            this.address.Location = new System.Drawing.Point(151, 255);
            this.address.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.address.Name = "address";
            this.address.Size = new System.Drawing.Size(99, 26);
            this.address.TabIndex = 62;
            this.address.Text = "Address";
            // 
            // name
            // 
            this.name.AutoSize = true;
            this.name.BackColor = System.Drawing.Color.Transparent;
            this.name.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name.ForeColor = System.Drawing.Color.DarkCyan;
            this.name.Location = new System.Drawing.Point(78, 218);
            this.name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(291, 26);
            this.name.TabIndex = 61;
            this.name.Text = "mst nurjahan akter anika";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkCyan;
            this.label8.Location = new System.Drawing.Point(6, 491);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 26);
            this.label8.TabIndex = 60;
            this.label8.Text = "Type :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkCyan;
            this.label7.Location = new System.Drawing.Point(4, 456);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(130, 26);
            this.label7.TabIndex = 59;
            this.label7.Text = "License No :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkCyan;
            this.label3.Location = new System.Drawing.Point(4, 417);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 26);
            this.label3.TabIndex = 58;
            this.label3.Text = "Customer Id :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkCyan;
            this.label6.Location = new System.Drawing.Point(4, 378);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(127, 26);
            this.label6.TabIndex = 57;
            this.label6.Text = "User Type :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkCyan;
            this.label9.Location = new System.Drawing.Point(4, 337);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 26);
            this.label9.TabIndex = 56;
            this.label9.Text = "Email :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkCyan;
            this.label5.Location = new System.Drawing.Point(4, 296);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 26);
            this.label5.TabIndex = 55;
            this.label5.Text = "Phone :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkCyan;
            this.label4.Location = new System.Drawing.Point(4, 255);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 26);
            this.label4.TabIndex = 54;
            this.label4.Text = "Address :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkCyan;
            this.label2.Location = new System.Drawing.Point(4, 218);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 26);
            this.label2.TabIndex = 53;
            this.label2.Text = "Name :";
            // 
            // userId
            // 
            this.userId.AutoSize = true;
            this.userId.BackColor = System.Drawing.Color.Transparent;
            this.userId.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userId.ForeColor = System.Drawing.Color.DarkCyan;
            this.userId.Location = new System.Drawing.Point(269, 9);
            this.userId.Name = "userId";
            this.userId.Size = new System.Drawing.Size(83, 26);
            this.userId.TabIndex = 44;
            this.userId.Text = "userid";
            // 
            // username
            // 
            this.username.AutoSize = true;
            this.username.BackColor = System.Drawing.Color.Transparent;
            this.username.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.ForeColor = System.Drawing.Color.DarkCyan;
            this.username.Location = new System.Drawing.Point(103, 170);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(114, 26);
            this.username.TabIndex = 1;
            this.username.Text = "username";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Swis721 BlkEx BT", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkCyan;
            this.label1.Location = new System.Drawing.Point(132, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hi.";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Location = new System.Drawing.Point(108, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(92, 87);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 5;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panel2
            // 
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel2.BackColor = System.Drawing.Color.LightSlateGray;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.makePayment);
            this.panel2.Controls.Add(this.giveFeedback);
            this.panel2.Controls.Add(this.cancelOrder);
            this.panel2.Controls.Add(this.hideOrders);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(156, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(973, 10);
            this.panel2.TabIndex = 3;
            // 
            // makePayment
            // 
            this.makePayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.makePayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.makePayment.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.makePayment.Font = new System.Drawing.Font("Showcard Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.makePayment.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.makePayment.Location = new System.Drawing.Point(748, 83);
            this.makePayment.Name = "makePayment";
            this.makePayment.Size = new System.Drawing.Size(151, 33);
            this.makePayment.TabIndex = 75;
            this.makePayment.Text = "Make Payment";
            this.makePayment.UseVisualStyleBackColor = false;
            this.makePayment.Click += new System.EventHandler(this.makePayment_Click);
            // 
            // giveFeedback
            // 
            this.giveFeedback.BackColor = System.Drawing.Color.Navy;
            this.giveFeedback.Cursor = System.Windows.Forms.Cursors.Hand;
            this.giveFeedback.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.giveFeedback.Font = new System.Drawing.Font("Showcard Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.giveFeedback.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.giveFeedback.Location = new System.Drawing.Point(748, 122);
            this.giveFeedback.Name = "giveFeedback";
            this.giveFeedback.Size = new System.Drawing.Size(151, 33);
            this.giveFeedback.TabIndex = 74;
            this.giveFeedback.Text = "Give Feedback";
            this.giveFeedback.UseVisualStyleBackColor = false;
            this.giveFeedback.Click += new System.EventHandler(this.giveFeedback_Click);
            // 
            // cancelOrder
            // 
            this.cancelOrder.BackColor = System.Drawing.Color.Maroon;
            this.cancelOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cancelOrder.Font = new System.Drawing.Font("Showcard Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelOrder.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.cancelOrder.Location = new System.Drawing.Point(748, 122);
            this.cancelOrder.Name = "cancelOrder";
            this.cancelOrder.Size = new System.Drawing.Size(151, 33);
            this.cancelOrder.TabIndex = 73;
            this.cancelOrder.Text = "Cancel Order";
            this.cancelOrder.UseVisualStyleBackColor = false;
            this.cancelOrder.Click += new System.EventHandler(this.cancelOrder_Click);
            // 
            // hideOrders
            // 
            this.hideOrders.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.hideOrders.Font = new System.Drawing.Font("Showcard Gothic", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hideOrders.Location = new System.Drawing.Point(0, -29);
            this.hideOrders.Name = "hideOrders";
            this.hideOrders.Size = new System.Drawing.Size(973, 39);
            this.hideOrders.TabIndex = 72;
            this.hideOrders.Text = "^";
            this.hideOrders.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.hideOrders.UseVisualStyleBackColor = true;
            this.hideOrders.Click += new System.EventHandler(this.hideOrders_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Top;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(973, 160);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewOrders_CellDoubleClick);
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewOrders_CellDoubleClick);
            // 
            // timer2
            // 
            this.timer2.Interval = 10;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Black;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Showcard Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Cyan;
            this.btnSave.Location = new System.Drawing.Point(248, 543);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(104, 34);
            this.btnSave.TabIndex = 79;
            this.btnSave.Text = "SAVE";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // Customer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Project.Properties.Resources.Your_paragraph_text;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1317, 673);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cars);
            this.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Customer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Customer_FormClosed);
            this.Load += new System.EventHandler(this.Customer_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.edit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label cars;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label username;
        private System.Windows.Forms.Label userId;
        private System.Windows.Forms.Label type;
        private System.Windows.Forms.Label licenseNo;
        private System.Windows.Forms.Label customerId;
        private System.Windows.Forms.Label userType;
        private System.Windows.Forms.Label email;
        private System.Windows.Forms.Label phone;
        private System.Windows.Forms.Label address;
        private System.Windows.Forms.Label name;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button logOut;
        private System.Windows.Forms.Button hide;
        private System.Windows.Forms.Button orders;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button hideOrders;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Button giveFeedback;
        private System.Windows.Forms.Button cancelOrder;
        private System.Windows.Forms.Button makePayment;
        private System.Windows.Forms.TextBox txtLicenseNo;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.PictureBox edit;
        private System.Windows.Forms.Button btnSave;
    }
}