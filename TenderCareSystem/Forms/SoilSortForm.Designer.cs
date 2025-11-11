namespace TenderCareSystem.Forms
{
    partial class SoilSortForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtPlantId = new CustomControls.CustomTextbox(this.components);
            this.customLabel13 = new CustomControls.CustomLabel(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdo_ManualCart = new CustomControls.CustomRadioButton(this.components);
            this.rdo_cartBarcode = new CustomControls.CustomRadioButton(this.components);
            this.btnScan = new CustomControls.CustomButton(this.components);
            this.rdo_Automatic = new CustomControls.CustomRadioButton(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.customComboBox1 = new CustomControls.CustomComboBox(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.textSRTBarcode = new CustomControls.CustomTextbox(this.components);
            this.txtCartID = new CustomControls.CustomTextbox(this.components);
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.txtWeight = new CustomControls.CustomTextbox(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.CCTInfoBtn = new CustomControls.CustomButton(this.components);
            this.btnUpdate = new CustomControls.CustomButton(this.components);
            this.customButton3 = new CustomControls.CustomButton(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblPickUpSummaryDetail = new CustomControls.CustomLabel(this.components);
            this.lblCartsPending = new CustomControls.CustomLabel(this.components);
            this.lblPickupSummary = new CustomControls.CustomLabel(this.components);
            this.dgvPickupSummary = new System.Windows.Forms.DataGridView();
            this.listScannedCarts = new CustomControls.CustomListBox(this.components);
            this.timer_autosave = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPickupSummary)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtPlantId);
            this.panel1.Controls.Add(this.customLabel13);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.customLabel11);
            this.panel1.Controls.Add(this.customLabel10);
            this.panel1.Controls.Add(this.customComboBox1);
            this.panel1.Controls.Add(this.cboCustomer);
            this.panel1.Controls.Add(this.customLabel7);
            this.panel1.Controls.Add(this.textSRTBarcode);
            this.panel1.Controls.Add(this.txtCartID);
            this.panel1.Controls.Add(this.customLabel8);
            this.panel1.Controls.Add(this.lblCustomer);
            this.panel1.Controls.Add(this.customLabel9);
            this.panel1.Controls.Add(this.lblDivision);
            this.panel1.Controls.Add(this.txtWeight);
            this.panel1.Controls.Add(this.cboDivision);
            this.panel1.Controls.Add(this.customLabel1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(538, 668);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txtPlantId
            // 
            this.txtPlantId.Enabled = false;
            this.txtPlantId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPlantId.Location = new System.Drawing.Point(149, 175);
            this.txtPlantId.Margin = new System.Windows.Forms.Padding(0);
            this.txtPlantId.MaxLength = 5;
            this.txtPlantId.Name = "txtPlantId";
            this.txtPlantId.Size = new System.Drawing.Size(151, 24);
            this.txtPlantId.TabIndex = 109;
            this.txtPlantId.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel13
            // 
            this.customLabel13.AutoSize = true;
            this.customLabel13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel13.Location = new System.Drawing.Point(61, 177);
            this.customLabel13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel13.Name = "customLabel13";
            this.customLabel13.Size = new System.Drawing.Size(49, 18);
            this.customLabel13.TabIndex = 106;
            this.customLabel13.Text = "Plant :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdo_ManualCart);
            this.groupBox2.Controls.Add(this.rdo_cartBarcode);
            this.groupBox2.Controls.Add(this.btnScan);
            this.groupBox2.Controls.Add(this.rdo_Automatic);
            this.groupBox2.Location = new System.Drawing.Point(7, 15);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(527, 49);
            this.groupBox2.TabIndex = 105;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Mode";
            // 
            // rdo_ManualCart
            // 
            this.rdo_ManualCart.AutoSize = true;
            this.rdo_ManualCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_ManualCart.Location = new System.Drawing.Point(403, 17);
            this.rdo_ManualCart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_ManualCart.Name = "rdo_ManualCart";
            this.rdo_ManualCart.Size = new System.Drawing.Size(93, 21);
            this.rdo_ManualCart.TabIndex = 2;
            this.rdo_ManualCart.Text = "Cart ID #";
            this.rdo_ManualCart.UseVisualStyleBackColor = true;
            this.rdo_ManualCart.CheckedChanged += new System.EventHandler(this.rdo_ManualCart_CheckedChanged);
            // 
            // rdo_cartBarcode
            // 
            this.rdo_cartBarcode.AutoSize = true;
            this.rdo_cartBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_cartBarcode.Location = new System.Drawing.Point(231, 17);
            this.rdo_cartBarcode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_cartBarcode.Name = "rdo_cartBarcode";
            this.rdo_cartBarcode.Size = new System.Drawing.Size(157, 21);
            this.rdo_cartBarcode.TabIndex = 1;
            this.rdo_cartBarcode.Text = "Cart Barcode Tag";
            this.rdo_cartBarcode.UseVisualStyleBackColor = true;
            this.rdo_cartBarcode.CheckedChanged += new System.EventHandler(this.rdo_Manual_CheckedChanged);
            // 
            // btnScan
            // 
            this.btnScan.BackColor = System.Drawing.Color.Transparent;
            this.btnScan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnScan.Location = new System.Drawing.Point(508, 17);
            this.btnScan.Margin = new System.Windows.Forms.Padding(4);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(12, 15);
            this.btnScan.TabIndex = 101;
            this.btnScan.UseVisualStyleBackColor = false;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // rdo_Automatic
            // 
            this.rdo_Automatic.AutoSize = true;
            this.rdo_Automatic.Checked = true;
            this.rdo_Automatic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_Automatic.Location = new System.Drawing.Point(12, 17);
            this.rdo_Automatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_Automatic.Name = "rdo_Automatic";
            this.rdo_Automatic.Size = new System.Drawing.Size(195, 21);
            this.rdo_Automatic.TabIndex = 0;
            this.rdo_Automatic.TabStop = true;
            this.rdo_Automatic.Text = "Soil Receiving Ticket #";
            this.rdo_Automatic.UseVisualStyleBackColor = true;
            this.rdo_Automatic.CheckedChanged += new System.EventHandler(this.rdo_Automatic_CheckedChanged);
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(121, 96);
            this.customLabel11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(20, 25);
            this.customLabel11.TabIndex = 104;
            this.customLabel11.Text = "*";
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel10.Location = new System.Drawing.Point(328, 96);
            this.customLabel10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(101, 18);
            this.customLabel10.TabIndex = 102;
            this.customLabel10.Text = "(SRT-123456)";
            // 
            // customComboBox1
            // 
            this.customComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.customComboBox1.Enabled = false;
            this.customComboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customComboBox1.FormattingEnabled = true;
            this.customComboBox1.Items.AddRange(new object[] {
            "1/4",
            "1/2",
            "3/4",
            "full"});
            this.customComboBox1.Location = new System.Drawing.Point(149, 302);
            this.customComboBox1.Margin = new System.Windows.Forms.Padding(4);
            this.customComboBox1.Name = "customComboBox1";
            this.customComboBox1.Size = new System.Drawing.Size(151, 26);
            this.customComboBox1.TabIndex = 87;
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Enabled = false;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(149, 215);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(316, 26);
            this.cboCustomer.TabIndex = 93;
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel7.Location = new System.Drawing.Point(33, 303);
            this.customLabel7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(75, 18);
            this.customLabel7.TabIndex = 86;
            this.customLabel7.Text = "Full Type :";
            // 
            // textSRTBarcode
            // 
            this.textSRTBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.textSRTBarcode.Location = new System.Drawing.Point(149, 94);
            this.textSRTBarcode.Margin = new System.Windows.Forms.Padding(0);
            this.textSRTBarcode.MaxLength = 15;
            this.textSRTBarcode.Name = "textSRTBarcode";
            this.textSRTBarcode.Size = new System.Drawing.Size(151, 24);
            this.textSRTBarcode.TabIndex = 80;
            this.textSRTBarcode.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textSRTBarcode.Enter += new System.EventHandler(this.textSRTBarcode_Enter);
            this.textSRTBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textSRTBarcode_KeyDown);
            // 
            // txtCartID
            // 
            this.txtCartID.Enabled = false;
            this.txtCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCartID.Location = new System.Drawing.Point(149, 134);
            this.txtCartID.Margin = new System.Windows.Forms.Padding(0);
            this.txtCartID.MaxLength = 5;
            this.txtCartID.Name = "txtCartID";
            this.txtCartID.Size = new System.Drawing.Size(151, 24);
            this.txtCartID.TabIndex = 99;
            this.txtCartID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCartID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCartID_KeyDown);
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel8.Location = new System.Drawing.Point(53, 94);
            this.customLabel8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(58, 18);
            this.customLabel8.TabIndex = 85;
            this.customLabel8.Text = "SRT # :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(28, 219);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(82, 18);
            this.lblCustomer.TabIndex = 92;
            this.lblCustomer.Text = "Customer :";
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel9.Location = new System.Drawing.Point(40, 135);
            this.customLabel9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(70, 18);
            this.customLabel9.TabIndex = 98;
            this.customLabel9.Text = "Cart ID #:";
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(15, 261);
            this.lblDivision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(96, 18);
            this.lblDivision.TabIndex = 94;
            this.lblDivision.Text = "Cost Center :";
            // 
            // txtWeight
            // 
            this.txtWeight.Enabled = false;
            this.txtWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWeight.Location = new System.Drawing.Point(149, 345);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(0);
            this.txtWeight.MaxLength = 5;
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(151, 24);
            this.txtWeight.TabIndex = 82;
            this.txtWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Enabled = false;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(149, 258);
            this.cboDivision.Margin = new System.Windows.Forms.Padding(4);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(151, 26);
            this.cboDivision.TabIndex = 95;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(17, 345);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(92, 18);
            this.customLabel1.TabIndex = 81;
            this.customLabel1.Text = "Est. Weight :";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.CCTInfoBtn);
            this.panel2.Controls.Add(this.btnUpdate);
            this.panel2.Controls.Add(this.customButton3);
            this.panel2.Location = new System.Drawing.Point(12, 688);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1066, 56);
            this.panel2.TabIndex = 88;
            // 
            // CCTInfoBtn
            // 
            this.CCTInfoBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.CCTInfoBtn.Location = new System.Drawing.Point(671, 12);
            this.CCTInfoBtn.Margin = new System.Windows.Forms.Padding(4);
            this.CCTInfoBtn.Name = "CCTInfoBtn";
            this.CCTInfoBtn.Size = new System.Drawing.Size(115, 28);
            this.CCTInfoBtn.TabIndex = 88;
            this.CCTInfoBtn.Text = "&Cart Info";
            this.CCTInfoBtn.Click += new System.EventHandler(this.CCTInfoBtn_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUpdate.Location = new System.Drawing.Point(383, 12);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(115, 28);
            this.btnUpdate.TabIndex = 86;
            this.btnUpdate.Text = "&Save";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // customButton3
            // 
            this.customButton3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customButton3.Location = new System.Drawing.Point(527, 12);
            this.customButton3.Margin = new System.Windows.Forms.Padding(4);
            this.customButton3.Name = "customButton3";
            this.customButton3.Size = new System.Drawing.Size(115, 28);
            this.customButton3.TabIndex = 87;
            this.customButton3.Text = "&Clear";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.listScannedCarts);
            this.groupBox1.Location = new System.Drawing.Point(556, 12);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(523, 668);
            this.groupBox1.TabIndex = 89;
            this.groupBox1.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblPickUpSummaryDetail);
            this.groupBox3.Controls.Add(this.lblCartsPending);
            this.groupBox3.Controls.Add(this.lblPickupSummary);
            this.groupBox3.Controls.Add(this.dgvPickupSummary);
            this.groupBox3.Location = new System.Drawing.Point(8, 5);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(508, 313);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            // 
            // lblPickUpSummaryDetail
            // 
            this.lblPickUpSummaryDetail.AutoSize = true;
            this.lblPickUpSummaryDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickUpSummaryDetail.Location = new System.Drawing.Point(12, 38);
            this.lblPickUpSummaryDetail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPickUpSummaryDetail.Name = "lblPickUpSummaryDetail";
            this.lblPickUpSummaryDetail.Size = new System.Drawing.Size(0, 18);
            this.lblPickUpSummaryDetail.TabIndex = 3;
            // 
            // lblCartsPending
            // 
            this.lblCartsPending.AutoSize = true;
            this.lblCartsPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartsPending.Location = new System.Drawing.Point(387, 287);
            this.lblCartsPending.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartsPending.Name = "lblCartsPending";
            this.lblCartsPending.Size = new System.Drawing.Size(99, 18);
            this.lblCartsPending.TabIndex = 2;
            this.lblCartsPending.Text = "Carts pending";
            // 
            // lblPickupSummary
            // 
            this.lblPickupSummary.AutoSize = true;
            this.lblPickupSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickupSummary.Location = new System.Drawing.Point(12, 15);
            this.lblPickupSummary.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPickupSummary.Name = "lblPickupSummary";
            this.lblPickupSummary.Size = new System.Drawing.Size(133, 18);
            this.lblPickupSummary.TabIndex = 1;
            this.lblPickupSummary.Text = "Pick-up summary -";
            // 
            // dgvPickupSummary
            // 
            this.dgvPickupSummary.AllowUserToAddRows = false;
            this.dgvPickupSummary.AllowUserToDeleteRows = false;
            this.dgvPickupSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPickupSummary.Location = new System.Drawing.Point(16, 58);
            this.dgvPickupSummary.Margin = new System.Windows.Forms.Padding(4);
            this.dgvPickupSummary.Name = "dgvPickupSummary";
            this.dgvPickupSummary.ReadOnly = true;
            this.dgvPickupSummary.RowHeadersVisible = false;
            this.dgvPickupSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvPickupSummary.Size = new System.Drawing.Size(484, 222);
            this.dgvPickupSummary.TabIndex = 0;
            // 
            // listScannedCarts
            // 
            this.listScannedCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.listScannedCarts.FormattingEnabled = true;
            this.listScannedCarts.ItemHeight = 18;
            this.listScannedCarts.Location = new System.Drawing.Point(7, 324);
            this.listScannedCarts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listScannedCarts.Name = "listScannedCarts";
            this.listScannedCarts.Size = new System.Drawing.Size(512, 328);
            this.listScannedCarts.TabIndex = 0;
            // 
            // timer_autosave
            // 
            this.timer_autosave.Enabled = true;
            this.timer_autosave.Interval = 2000;
            this.timer_autosave.Tick += new System.EventHandler(this.timer_autosave_Tick);
            // 
            // SoilSortForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1093, 756);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SoilSortForm";
            this.Text = "Cart Dumper";
            this.Load += new System.EventHandler(this.SoilSortForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPickupSummary)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private CustomControls.CustomTextbox textSRTBarcode;
        private CustomControls.CustomTextbox txtWeight;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomButton customButton3;
        private CustomControls.CustomButton btnUpdate;
        private CustomControls.CustomComboBox customComboBox1;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel8;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomTextbox txtCartID;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel customLabel9;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomComboBox cboDivision;
        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomButton btnScan;
        private CustomControls.CustomLabel customLabel10;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomListBox listScannedCarts;
        private System.Windows.Forms.Timer timer_autosave;
        private CustomControls.CustomLabel customLabel11;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomRadioButton rdo_Automatic;
        private CustomControls.CustomRadioButton rdo_cartBarcode;
        private CustomControls.CustomRadioButton rdo_ManualCart;
        private CustomControls.CustomLabel customLabel13;
        private CustomControls.CustomTextbox txtPlantId;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dgvPickupSummary;
        private CustomControls.CustomLabel lblCartsPending;
        private CustomControls.CustomLabel lblPickupSummary;
        private CustomControls.CustomLabel lblPickUpSummaryDetail;
        private CustomControls.CustomButton CCTInfoBtn;
    }
}