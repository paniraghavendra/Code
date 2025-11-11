namespace TenderCareSystem.Forms
{
    partial class CartDirectTransfer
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.cartHumanRedableCartIDLookupTextBox1 = new TenderCareSystem.LookupControls.CartHumanRedableCartIDLookupTextBox();
            this.lblCart = new CustomControls.CustomLabel(this.components);
            this.listBoxCartIds = new CustomControls.CustomListBox(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.dtpDeliveryDate = new CustomControls.CustomDateTimePicker(this.components);
            this.customLabel15 = new CustomControls.CustomLabel(this.components);
            this.customLabel13 = new CustomControls.CustomLabel(this.components);
            this.dtpPickupDate = new CustomControls.CustomDateTimePicker(this.components);
            this.customLabel14 = new CustomControls.CustomLabel(this.components);
            this.customLabel12 = new CustomControls.CustomLabel(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.warningLabel = new CustomControls.CustomLabel(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.cboTruckNumber = new CustomControls.CustomComboBox(this.components);
            this.lblTruck = new CustomControls.CustomLabel(this.components);
            this.CboDeliveryMM = new CustomControls.CustomComboBox(this.components);
            this.CboPickupMM = new CustomControls.CustomComboBox(this.components);
            this.CboDeliveryHH = new CustomControls.CustomComboBox(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.cboDriver = new CustomControls.CustomComboBox(this.components);
            this.CboPickupHH = new CustomControls.CustomComboBox(this.components);
            this.lblDriver = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.cboToCustomer = new CustomControls.CustomComboBox(this.components);
            this.cboFromCustomer = new CustomControls.CustomComboBox(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.lblWeightmaster = new CustomControls.CustomLabel(this.components);
            this.cboWeightmaster = new CustomControls.CustomComboBox(this.components);
            this.btnSave = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.txtHumanReadableCartIDLookup = new TenderCareSystem.LookupControls.CartHumanRedableCartIDLookupTextBox();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.btnCancel);
            this.groupBox2.Controls.Add(this.btnClose);
            this.groupBox2.Location = new System.Drawing.Point(11, 576);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(768, 49);
            this.groupBox2.TabIndex = 25;
            this.groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.customLabel5);
            this.groupBox3.Controls.Add(this.dtpDeliveryDate);
            this.groupBox3.Controls.Add(this.customLabel15);
            this.groupBox3.Controls.Add(this.customLabel13);
            this.groupBox3.Controls.Add(this.dtpPickupDate);
            this.groupBox3.Controls.Add(this.customLabel14);
            this.groupBox3.Controls.Add(this.customLabel12);
            this.groupBox3.Controls.Add(this.customLabel11);
            this.groupBox3.Controls.Add(this.customLabel10);
            this.groupBox3.Controls.Add(this.customLabel9);
            this.groupBox3.Controls.Add(this.customLabel8);
            this.groupBox3.Controls.Add(this.customLabel7);
            this.groupBox3.Controls.Add(this.customLabel6);
            this.groupBox3.Controls.Add(this.warningLabel);
            this.groupBox3.Controls.Add(this.lblCustomerName);
            this.groupBox3.Controls.Add(this.cboTruckNumber);
            this.groupBox3.Controls.Add(this.lblTruck);
            this.groupBox3.Controls.Add(this.CboDeliveryMM);
            this.groupBox3.Controls.Add(this.CboPickupMM);
            this.groupBox3.Controls.Add(this.CboDeliveryHH);
            this.groupBox3.Controls.Add(this.customLabel4);
            this.groupBox3.Controls.Add(this.cboDriver);
            this.groupBox3.Controls.Add(this.CboPickupHH);
            this.groupBox3.Controls.Add(this.lblDriver);
            this.groupBox3.Controls.Add(this.customLabel3);
            this.groupBox3.Controls.Add(this.cboToCustomer);
            this.groupBox3.Controls.Add(this.cboFromCustomer);
            this.groupBox3.Controls.Add(this.customLabel2);
            this.groupBox3.Controls.Add(this.lblWeightmaster);
            this.groupBox3.Controls.Add(this.cboWeightmaster);
            this.groupBox3.Location = new System.Drawing.Point(12, 23);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(495, 552);
            this.groupBox3.TabIndex = 26;
            this.groupBox3.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.customLabel1);
            this.groupBox1.Controls.Add(this.cartHumanRedableCartIDLookupTextBox1);
            this.groupBox1.Controls.Add(this.lblCart);
            this.groupBox1.Controls.Add(this.listBoxCartIds);
            this.groupBox1.Location = new System.Drawing.Point(513, 23);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(265, 552);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Select Carts";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(4, 49);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(14, 18);
            this.customLabel1.TabIndex = 43;
            this.customLabel1.Text = "*";
            // 
            // cartHumanRedableCartIDLookupTextBox1
            // 
            this.cartHumanRedableCartIDLookupTextBox1.BackColor = System.Drawing.SystemColors.Window;
            this.cartHumanRedableCartIDLookupTextBox1.EnsureExists = true;
            this.cartHumanRedableCartIDLookupTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cartHumanRedableCartIDLookupTextBox1.IsDropDownPopulated = false;
            this.cartHumanRedableCartIDLookupTextBox1.Location = new System.Drawing.Point(88, 26);
            this.cartHumanRedableCartIDLookupTextBox1.LookupDropDownSize = new System.Drawing.Size(71, 190);
            this.cartHumanRedableCartIDLookupTextBox1.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.cartHumanRedableCartIDLookupTextBox1.LookupParameter = null;
            this.cartHumanRedableCartIDLookupTextBox1.Margin = new System.Windows.Forms.Padding(4);
            this.cartHumanRedableCartIDLookupTextBox1.MaxLength = 4;
            this.cartHumanRedableCartIDLookupTextBox1.MinimumCharsForSearch = 0;
            this.cartHumanRedableCartIDLookupTextBox1.Name = "cartHumanRedableCartIDLookupTextBox1";
            this.cartHumanRedableCartIDLookupTextBox1.ReturnValueColumnIndex = 0;
            this.cartHumanRedableCartIDLookupTextBox1.Size = new System.Drawing.Size(170, 23);
            this.cartHumanRedableCartIDLookupTextBox1.TabIndex = 27;
            this.cartHumanRedableCartIDLookupTextBox1.TabStop = false;
            this.cartHumanRedableCartIDLookupTextBox1.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.cartHumanRedableCartIDLookupTextBox1_LookupRecordSelected);
            this.cartHumanRedableCartIDLookupTextBox1.Enter += new System.EventHandler(this.cartHumanRedableCartIDLookupTextBox1_Enter);
            this.cartHumanRedableCartIDLookupTextBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cartHumanRedableCartIDLookupTextBox1_KeyDown);
            this.cartHumanRedableCartIDLookupTextBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cartHumanRedableCartIDLookupTextBox1_KeyPress);
            // 
            // lblCart
            // 
            this.lblCart.AutoSize = true;
            this.lblCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCart.Location = new System.Drawing.Point(6, 28);
            this.lblCart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCart.Name = "lblCart";
            this.lblCart.Size = new System.Drawing.Size(74, 18);
            this.lblCart.TabIndex = 23;
            this.lblCart.Text = "Cart ID # :";
            // 
            // listBoxCartIds
            // 
            this.listBoxCartIds.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.listBoxCartIds.FormattingEnabled = true;
            this.listBoxCartIds.ItemHeight = 18;
            this.listBoxCartIds.Location = new System.Drawing.Point(7, 70);
            this.listBoxCartIds.Name = "listBoxCartIds";
            this.listBoxCartIds.Size = new System.Drawing.Size(251, 472);
            this.listBoxCartIds.TabIndex = 26;
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(151, 232);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(14, 18);
            this.customLabel5.TabIndex = 54;
            this.customLabel5.Text = "*";
            // 
            // dtpDeliveryDate
            // 
            this.dtpDeliveryDate.CustomFormat = "MM/dd/yyyy";
            this.dtpDeliveryDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDeliveryDate.Location = new System.Drawing.Point(174, 231);
            this.dtpDeliveryDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDeliveryDate.Name = "dtpDeliveryDate";
            this.dtpDeliveryDate.Size = new System.Drawing.Size(121, 24);
            this.dtpDeliveryDate.TabIndex = 53;
            // 
            // customLabel15
            // 
            this.customLabel15.AutoSize = true;
            this.customLabel15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel15.Location = new System.Drawing.Point(21, 229);
            this.customLabel15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel15.Name = "customLabel15";
            this.customLabel15.Size = new System.Drawing.Size(103, 18);
            this.customLabel15.TabIndex = 52;
            this.customLabel15.Text = "Delivery Date :";
            // 
            // customLabel13
            // 
            this.customLabel13.AutoSize = true;
            this.customLabel13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel13.ForeColor = System.Drawing.Color.Red;
            this.customLabel13.Location = new System.Drawing.Point(151, 100);
            this.customLabel13.Name = "customLabel13";
            this.customLabel13.Size = new System.Drawing.Size(14, 18);
            this.customLabel13.TabIndex = 51;
            this.customLabel13.Text = "*";
            // 
            // dtpPickupDate
            // 
            this.dtpPickupDate.CustomFormat = "MM/dd/yyyy";
            this.dtpPickupDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpPickupDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPickupDate.Location = new System.Drawing.Point(174, 98);
            this.dtpPickupDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpPickupDate.Name = "dtpPickupDate";
            this.dtpPickupDate.Size = new System.Drawing.Size(121, 24);
            this.dtpPickupDate.TabIndex = 50;
            // 
            // customLabel14
            // 
            this.customLabel14.AutoSize = true;
            this.customLabel14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel14.Location = new System.Drawing.Point(21, 97);
            this.customLabel14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel14.Name = "customLabel14";
            this.customLabel14.Size = new System.Drawing.Size(101, 18);
            this.customLabel14.TabIndex = 49;
            this.customLabel14.Text = "Pick-up Date :";
            // 
            // customLabel12
            // 
            this.customLabel12.AutoSize = true;
            this.customLabel12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel12.ForeColor = System.Drawing.Color.Red;
            this.customLabel12.Location = new System.Drawing.Point(151, 408);
            this.customLabel12.Name = "customLabel12";
            this.customLabel12.Size = new System.Drawing.Size(14, 18);
            this.customLabel12.TabIndex = 48;
            this.customLabel12.Text = "*";
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(151, 364);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(14, 18);
            this.customLabel11.TabIndex = 47;
            this.customLabel11.Text = "*";
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel10.ForeColor = System.Drawing.Color.Red;
            this.customLabel10.Location = new System.Drawing.Point(151, 320);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(14, 18);
            this.customLabel10.TabIndex = 46;
            this.customLabel10.Text = "*";
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(151, 276);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(14, 18);
            this.customLabel9.TabIndex = 45;
            this.customLabel9.Text = "*";
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel8.ForeColor = System.Drawing.Color.Red;
            this.customLabel8.Location = new System.Drawing.Point(151, 188);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(14, 18);
            this.customLabel8.TabIndex = 44;
            this.customLabel8.Text = "*";
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(151, 144);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(14, 18);
            this.customLabel7.TabIndex = 43;
            this.customLabel7.Text = "*";
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel6.ForeColor = System.Drawing.Color.Red;
            this.customLabel6.Location = new System.Drawing.Point(151, 56);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(14, 18);
            this.customLabel6.TabIndex = 42;
            this.customLabel6.Text = "*";
            // 
            // warningLabel
            // 
            this.warningLabel.AutoSize = true;
            this.warningLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.warningLabel.ForeColor = System.Drawing.Color.Red;
            this.warningLabel.Location = new System.Drawing.Point(8, 524);
            this.warningLabel.Name = "warningLabel";
            this.warningLabel.Size = new System.Drawing.Size(14, 17);
            this.warningLabel.TabIndex = 40;
            this.warningLabel.Text = "*";
            this.warningLabel.Visible = false;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerName.Location = new System.Drawing.Point(21, 53);
            this.lblCustomerName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(122, 18);
            this.lblCustomerName.TabIndex = 17;
            this.lblCustomerName.Text = "From Customer :";
            // 
            // cboTruckNumber
            // 
            this.cboTruckNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTruckNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTruckNumber.FormattingEnabled = true;
            this.cboTruckNumber.Location = new System.Drawing.Point(174, 364);
            this.cboTruckNumber.Margin = new System.Windows.Forms.Padding(4);
            this.cboTruckNumber.Name = "cboTruckNumber";
            this.cboTruckNumber.Size = new System.Drawing.Size(284, 26);
            this.cboTruckNumber.TabIndex = 26;
            // 
            // lblTruck
            // 
            this.lblTruck.AutoSize = true;
            this.lblTruck.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTruck.Location = new System.Drawing.Point(21, 361);
            this.lblTruck.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTruck.Name = "lblTruck";
            this.lblTruck.Size = new System.Drawing.Size(62, 18);
            this.lblTruck.TabIndex = 25;
            this.lblTruck.Text = "Truck# :";
            // 
            // CboDeliveryMM
            // 
            this.CboDeliveryMM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboDeliveryMM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.CboDeliveryMM.FormattingEnabled = true;
            this.CboDeliveryMM.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.CboDeliveryMM.Location = new System.Drawing.Point(239, 273);
            this.CboDeliveryMM.Margin = new System.Windows.Forms.Padding(4);
            this.CboDeliveryMM.Name = "CboDeliveryMM";
            this.CboDeliveryMM.Size = new System.Drawing.Size(56, 26);
            this.CboDeliveryMM.TabIndex = 38;
            // 
            // CboPickupMM
            // 
            this.CboPickupMM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboPickupMM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.CboPickupMM.FormattingEnabled = true;
            this.CboPickupMM.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.CboPickupMM.Location = new System.Drawing.Point(239, 141);
            this.CboPickupMM.Margin = new System.Windows.Forms.Padding(4);
            this.CboPickupMM.Name = "CboPickupMM";
            this.CboPickupMM.Size = new System.Drawing.Size(56, 26);
            this.CboPickupMM.TabIndex = 35;
            // 
            // CboDeliveryHH
            // 
            this.CboDeliveryHH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboDeliveryHH.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.CboDeliveryHH.FormattingEnabled = true;
            this.CboDeliveryHH.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.CboDeliveryHH.Location = new System.Drawing.Point(174, 274);
            this.CboDeliveryHH.Margin = new System.Windows.Forms.Padding(4);
            this.CboDeliveryHH.Name = "CboDeliveryHH";
            this.CboDeliveryHH.Size = new System.Drawing.Size(56, 26);
            this.CboDeliveryHH.TabIndex = 37;
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel4.Location = new System.Drawing.Point(21, 273);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(105, 18);
            this.customLabel4.TabIndex = 39;
            this.customLabel4.Text = "Delivery Time :";
            // 
            // cboDriver
            // 
            this.cboDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDriver.FormattingEnabled = true;
            this.cboDriver.Location = new System.Drawing.Point(174, 319);
            this.cboDriver.Margin = new System.Windows.Forms.Padding(4);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new System.Drawing.Size(284, 26);
            this.cboDriver.TabIndex = 16;
            // 
            // CboPickupHH
            // 
            this.CboPickupHH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboPickupHH.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.CboPickupHH.FormattingEnabled = true;
            this.CboPickupHH.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.CboPickupHH.Location = new System.Drawing.Point(174, 141);
            this.CboPickupHH.Margin = new System.Windows.Forms.Padding(4);
            this.CboPickupHH.Name = "CboPickupHH";
            this.CboPickupHH.Size = new System.Drawing.Size(56, 26);
            this.CboPickupHH.TabIndex = 34;
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(21, 317);
            this.lblDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(55, 18);
            this.lblDriver.TabIndex = 15;
            this.lblDriver.Text = "Driver :";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(21, 141);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(103, 18);
            this.customLabel3.TabIndex = 36;
            this.customLabel3.Text = "Pick-up Time :";
            // 
            // cboToCustomer
            // 
            this.cboToCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboToCustomer.FormattingEnabled = true;
            this.cboToCustomer.Location = new System.Drawing.Point(174, 186);
            this.cboToCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboToCustomer.Name = "cboToCustomer";
            this.cboToCustomer.Size = new System.Drawing.Size(284, 26);
            this.cboToCustomer.TabIndex = 31;
            // 
            // cboFromCustomer
            // 
            this.cboFromCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromCustomer.FormattingEnabled = true;
            this.cboFromCustomer.Location = new System.Drawing.Point(174, 53);
            this.cboFromCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboFromCustomer.Name = "cboFromCustomer";
            this.cboFromCustomer.Size = new System.Drawing.Size(284, 26);
            this.cboFromCustomer.TabIndex = 18;
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(21, 185);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(104, 18);
            this.customLabel2.TabIndex = 30;
            this.customLabel2.Text = "To Customer :";
            // 
            // lblWeightmaster
            // 
            this.lblWeightmaster.AutoSize = true;
            this.lblWeightmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeightmaster.Location = new System.Drawing.Point(21, 405);
            this.lblWeightmaster.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWeightmaster.Name = "lblWeightmaster";
            this.lblWeightmaster.Size = new System.Drawing.Size(104, 18);
            this.lblWeightmaster.TabIndex = 32;
            this.lblWeightmaster.Text = "Weighmaster :";
            // 
            // cboWeightmaster
            // 
            this.cboWeightmaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWeightmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboWeightmaster.FormattingEnabled = true;
            this.cboWeightmaster.Location = new System.Drawing.Point(174, 409);
            this.cboWeightmaster.Margin = new System.Windows.Forms.Padding(4);
            this.cboWeightmaster.Name = "cboWeightmaster";
            this.cboWeightmaster.Size = new System.Drawing.Size(284, 26);
            this.cboWeightmaster.TabIndex = 33;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSave.Location = new System.Drawing.Point(158, 15);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 28);
            this.btnSave.TabIndex = 21;
            this.btnSave.Text = "&Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(305, 15);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(140, 28);
            this.btnCancel.TabIndex = 22;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(452, 15);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(140, 28);
            this.btnClose.TabIndex = 23;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtHumanReadableCartIDLookup
            // 
            this.txtHumanReadableCartIDLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtHumanReadableCartIDLookup.EnsureExists = true;
            this.txtHumanReadableCartIDLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHumanReadableCartIDLookup.IsDropDownPopulated = false;
            this.txtHumanReadableCartIDLookup.Location = new System.Drawing.Point(312, 31);
            this.txtHumanReadableCartIDLookup.LookupDropDownSize = new System.Drawing.Size(71, 190);
            this.txtHumanReadableCartIDLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtHumanReadableCartIDLookup.LookupParameter = null;
            this.txtHumanReadableCartIDLookup.Margin = new System.Windows.Forms.Padding(4);
            this.txtHumanReadableCartIDLookup.MaxLength = 4;
            this.txtHumanReadableCartIDLookup.MinimumCharsForSearch = 0;
            this.txtHumanReadableCartIDLookup.Name = "txtHumanReadableCartIDLookup";
            this.txtHumanReadableCartIDLookup.ReturnValueColumnIndex = 0;
            this.txtHumanReadableCartIDLookup.Size = new System.Drawing.Size(87, 23);
            this.txtHumanReadableCartIDLookup.TabIndex = 22;
            this.txtHumanReadableCartIDLookup.TabStop = false;
            // 
            // CartDirectTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 630);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartDirectTransfer";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Direct Transfer";
            this.Load += new System.EventHandler(this.CartManulaTransferLogForm_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomComboBox cboDriver;
        private CustomControls.CustomLabel lblDriver;
        private CustomControls.CustomComboBox cboFromCustomer;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnSave;
        private System.Windows.Forms.GroupBox groupBox2;
        private LookupControls.CartHumanRedableCartIDLookupTextBox txtHumanReadableCartIDLookup;
        private CustomControls.CustomComboBox cboTruckNumber;
        private CustomControls.CustomLabel lblTruck;
        private System.Windows.Forms.GroupBox groupBox3;
        private CustomControls.CustomLabel lblCart;
        private CustomControls.CustomListBox listBoxCartIds;
        private CustomControls.CustomComboBox cboWeightmaster;
        private CustomControls.CustomLabel lblWeightmaster;
        private CustomControls.CustomComboBox cboToCustomer;
        private CustomControls.CustomLabel customLabel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomComboBox CboPickupMM;
        private CustomControls.CustomComboBox CboPickupHH;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomComboBox CboDeliveryMM;
        private CustomControls.CustomComboBox CboDeliveryHH;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel warningLabel;
        private CustomControls.CustomLabel customLabel12;
        private CustomControls.CustomLabel customLabel11;
        private CustomControls.CustomLabel customLabel10;
        private CustomControls.CustomLabel customLabel9;
        private CustomControls.CustomLabel customLabel8;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel6;
        private LookupControls.CartHumanRedableCartIDLookupTextBox cartHumanRedableCartIDLookupTextBox1;
        private CustomControls.CustomLabel customLabel13;
        private CustomControls.CustomDateTimePicker dtpPickupDate;
        private CustomControls.CustomLabel customLabel14;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomDateTimePicker dtpDeliveryDate;
        private CustomControls.CustomLabel customLabel15;
        private CustomControls.CustomLabel customLabel1;
    }
}