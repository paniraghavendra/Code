namespace TenderCareSystem.ReportForms
{
    partial class ItemReferencesReportForm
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
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.cboPlant = new CustomControls.CustomComboBox(this.components);
            this.lblPlant = new CustomControls.CustomLabel(this.components);
            this.customCheckedListBox1 = new CustomControls.CustomCheckedListBox(this.components);
            this.cboLinenType = new CustomControls.CustomComboBox(this.components);
            this.lblLinenType = new CustomControls.CustomLabel(this.components);
            this.cmbDiscardsType = new CustomControls.CustomComboBox(this.components);
            this.lblDiscardsType = new CustomControls.CustomLabel(this.components);
            this.cboTrackingNumber = new CustomControls.CustomComboBox(this.components);
            this.lblTrackingNumber = new CustomControls.CustomLabel(this.components);
            this.cboToTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.lblToTime = new CustomControls.CustomLabel(this.components);
            this.cboToTimeMins = new CustomControls.CustomComboBox(this.components);
            this.lblFromTime = new CustomControls.CustomLabel(this.components);
            this.cboFromTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboFromTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboIntention = new CustomControls.CustomComboBox(this.components);
            this.lblIntention = new CustomControls.CustomLabel(this.components);
            this.cmbStatus = new CustomControls.CustomComboBox(this.components);
            this.lblStatusValue = new CustomControls.CustomLabel(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.cboLinenItem = new CustomControls.CustomComboBox(this.components);
            this.lblLinenItem = new CustomControls.CustomLabel(this.components);
            this.cboLinenItemCategory = new CustomControls.CustomComboBox(this.components);
            this.lblLinenItemCategory = new CustomControls.CustomLabel(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblToDate = new CustomControls.CustomLabel(this.components);
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.warninglabel = new CustomControls.CustomLabel(this.components);
            this.grpOptions.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.cboPlant);
            this.grpOptions.Controls.Add(this.lblPlant);
            this.grpOptions.Controls.Add(this.customCheckedListBox1);
            this.grpOptions.Controls.Add(this.cboLinenType);
            this.grpOptions.Controls.Add(this.lblLinenType);
            this.grpOptions.Controls.Add(this.cmbDiscardsType);
            this.grpOptions.Controls.Add(this.lblDiscardsType);
            this.grpOptions.Controls.Add(this.cboTrackingNumber);
            this.grpOptions.Controls.Add(this.lblTrackingNumber);
            this.grpOptions.Controls.Add(this.cboToTimeHrs);
            this.grpOptions.Controls.Add(this.lblToTime);
            this.grpOptions.Controls.Add(this.cboToTimeMins);
            this.grpOptions.Controls.Add(this.lblFromTime);
            this.grpOptions.Controls.Add(this.cboFromTimeHrs);
            this.grpOptions.Controls.Add(this.cboFromTimeMins);
            this.grpOptions.Controls.Add(this.cboIntention);
            this.grpOptions.Controls.Add(this.lblIntention);
            this.grpOptions.Controls.Add(this.cmbStatus);
            this.grpOptions.Controls.Add(this.lblStatusValue);
            this.grpOptions.Controls.Add(this.lblStatus);
            this.grpOptions.Controls.Add(this.cboLinenItem);
            this.grpOptions.Controls.Add(this.lblLinenItem);
            this.grpOptions.Controls.Add(this.cboLinenItemCategory);
            this.grpOptions.Controls.Add(this.lblLinenItemCategory);
            this.grpOptions.Controls.Add(this.cboDivision);
            this.grpOptions.Controls.Add(this.lblCustomerDivision);
            this.grpOptions.Controls.Add(this.cboCustomer);
            this.grpOptions.Controls.Add(this.lblCustomer);
            this.grpOptions.Controls.Add(this.dtpToDate);
            this.grpOptions.Controls.Add(this.lblToDate);
            this.grpOptions.Controls.Add(this.dtpFromDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(9, 19);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(550, 292);
            this.grpOptions.TabIndex = 0;
            this.grpOptions.TabStop = false;
            // 
            // cboPlant
            // 
            this.cboPlant.DropDownHeight = 150;
            this.cboPlant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlant.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPlant.FormattingEnabled = true;
            this.cboPlant.IntegralHeight = false;
            this.cboPlant.ItemHeight = 15;
            this.cboPlant.Items.AddRange(new object[] {
            "<All>",
            "Plant 2",
            "Plant 3"});
            this.cboPlant.Location = new System.Drawing.Point(147, 51);
            this.cboPlant.Name = "cboPlant";
            this.cboPlant.Size = new System.Drawing.Size(162, 23);
            this.cboPlant.TabIndex = 53;
            // 
            // lblPlant
            // 
            this.lblPlant.AutoSize = true;
            this.lblPlant.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPlant.Location = new System.Drawing.Point(61, 54);
            this.lblPlant.Name = "lblPlant";
            this.lblPlant.Size = new System.Drawing.Size(78, 15);
            this.lblPlant.TabIndex = 52;
            this.lblPlant.Text = "Select Plant :";
            // 
            // customCheckedListBox1
            // 
            this.customCheckedListBox1.CheckOnClick = true;
            this.customCheckedListBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customCheckedListBox1.FormattingEnabled = true;
            this.customCheckedListBox1.Location = new System.Drawing.Point(147, 134);
            this.customCheckedListBox1.Name = "customCheckedListBox1";
            this.customCheckedListBox1.Size = new System.Drawing.Size(162, 4);
            this.customCheckedListBox1.TabIndex = 51;
            this.customCheckedListBox1.Visible = false;
            this.customCheckedListBox1.SelectedIndexChanged += new System.EventHandler(this.customCheckedListBox1_SelectedIndexChanged);
            // 
            // cboLinenType
            // 
            this.cboLinenType.DropDownHeight = 150;
            this.cboLinenType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenType.FormattingEnabled = true;
            this.cboLinenType.IntegralHeight = false;
            this.cboLinenType.ItemHeight = 15;
            this.cboLinenType.Location = new System.Drawing.Point(147, 162);
            this.cboLinenType.Name = "cboLinenType";
            this.cboLinenType.Size = new System.Drawing.Size(162, 23);
            this.cboLinenType.TabIndex = 50;
            this.cboLinenType.Visible = false;
            // 
            // lblLinenType
            // 
            this.lblLinenType.AutoSize = true;
            this.lblLinenType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenType.Location = new System.Drawing.Point(66, 167);
            this.lblLinenType.Name = "lblLinenType";
            this.lblLinenType.Size = new System.Drawing.Size(73, 15);
            this.lblLinenType.TabIndex = 49;
            this.lblLinenType.Text = "Linen Type :";
            this.lblLinenType.Visible = false;
            // 
            // cmbDiscardsType
            // 
            this.cmbDiscardsType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscardsType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbDiscardsType.FormattingEnabled = true;
            this.cmbDiscardsType.Items.AddRange(new object[] {
            "<Select>",
            "Wear-Out",
            "Abused"});
            this.cmbDiscardsType.Location = new System.Drawing.Point(409, 252);
            this.cmbDiscardsType.MaxDropDownItems = 3;
            this.cmbDiscardsType.Name = "cmbDiscardsType";
            this.cmbDiscardsType.Size = new System.Drawing.Size(118, 23);
            this.cmbDiscardsType.TabIndex = 48;
            this.cmbDiscardsType.SelectionChangeCommitted += new System.EventHandler(this.cmbDiscardsType_SelectionChangeCommitted);
            // 
            // lblDiscardsType
            // 
            this.lblDiscardsType.AutoSize = true;
            this.lblDiscardsType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDiscardsType.Location = new System.Drawing.Point(310, 253);
            this.lblDiscardsType.Name = "lblDiscardsType";
            this.lblDiscardsType.Size = new System.Drawing.Size(90, 15);
            this.lblDiscardsType.TabIndex = 47;
            this.lblDiscardsType.Text = "Discards Type :";
            // 
            // cboTrackingNumber
            // 
            this.cboTrackingNumber.DropDownHeight = 70;
            this.cboTrackingNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTrackingNumber.FormattingEnabled = true;
            this.cboTrackingNumber.IntegralHeight = false;
            this.cboTrackingNumber.Location = new System.Drawing.Point(410, 223);
            this.cboTrackingNumber.MaxDropDownItems = 3;
            this.cboTrackingNumber.Name = "cboTrackingNumber";
            this.cboTrackingNumber.Size = new System.Drawing.Size(118, 23);
            this.cboTrackingNumber.TabIndex = 46;
            this.cboTrackingNumber.Visible = false;
            this.cboTrackingNumber.SelectionChangeCommitted += new System.EventHandler(this.cboTrackingNumber_SelectionChangeCommitted);
            this.cboTrackingNumber.TextChanged += new System.EventHandler(this.cboTrackingNumber_TextChanged);
            // 
            // lblTrackingNumber
            // 
            this.lblTrackingNumber.AutoSize = true;
            this.lblTrackingNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTrackingNumber.Location = new System.Drawing.Point(322, 227);
            this.lblTrackingNumber.Name = "lblTrackingNumber";
            this.lblTrackingNumber.Size = new System.Drawing.Size(70, 15);
            this.lblTrackingNumber.TabIndex = 45;
            this.lblTrackingNumber.Text = "Tracking # :";
            this.lblTrackingNumber.Visible = false;
            // 
            // cboToTimeHrs
            // 
            this.cboToTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboToTimeHrs.FormattingEnabled = true;
            this.cboToTimeHrs.Items.AddRange(new object[] {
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
            this.cboToTimeHrs.Location = new System.Drawing.Point(373, 137);
            this.cboToTimeHrs.Name = "cboToTimeHrs";
            this.cboToTimeHrs.Size = new System.Drawing.Size(45, 23);
            this.cboToTimeHrs.TabIndex = 40;
            this.cboToTimeHrs.Visible = false;
            // 
            // lblToTime
            // 
            this.lblToTime.AutoSize = true;
            this.lblToTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToTime.Location = new System.Drawing.Point(326, 141);
            this.lblToTime.Name = "lblToTime";
            this.lblToTime.Size = new System.Drawing.Size(41, 15);
            this.lblToTime.TabIndex = 44;
            this.lblToTime.Text = "Time :";
            this.lblToTime.Visible = false;
            // 
            // cboToTimeMins
            // 
            this.cboToTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboToTimeMins.FormattingEnabled = true;
            this.cboToTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboToTimeMins.Location = new System.Drawing.Point(421, 137);
            this.cboToTimeMins.Name = "cboToTimeMins";
            this.cboToTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboToTimeMins.TabIndex = 41;
            this.cboToTimeMins.Visible = false;
            // 
            // lblFromTime
            // 
            this.lblFromTime.AutoSize = true;
            this.lblFromTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromTime.Location = new System.Drawing.Point(326, 112);
            this.lblFromTime.Name = "lblFromTime";
            this.lblFromTime.Size = new System.Drawing.Size(41, 15);
            this.lblFromTime.TabIndex = 43;
            this.lblFromTime.Text = "Time :";
            this.lblFromTime.Visible = false;
            // 
            // cboFromTimeHrs
            // 
            this.cboFromTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromTimeHrs.FormattingEnabled = true;
            this.cboFromTimeHrs.Items.AddRange(new object[] {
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
            this.cboFromTimeHrs.Location = new System.Drawing.Point(373, 110);
            this.cboFromTimeHrs.Name = "cboFromTimeHrs";
            this.cboFromTimeHrs.Size = new System.Drawing.Size(45, 23);
            this.cboFromTimeHrs.TabIndex = 37;
            this.cboFromTimeHrs.Visible = false;
            // 
            // cboFromTimeMins
            // 
            this.cboFromTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromTimeMins.FormattingEnabled = true;
            this.cboFromTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboFromTimeMins.Location = new System.Drawing.Point(421, 110);
            this.cboFromTimeMins.Name = "cboFromTimeMins";
            this.cboFromTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboFromTimeMins.TabIndex = 38;
            this.cboFromTimeMins.Visible = false;
            // 
            // cboIntention
            // 
            this.cboIntention.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIntention.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboIntention.FormattingEnabled = true;
            this.cboIntention.Location = new System.Drawing.Point(147, 223);
            this.cboIntention.MaxDropDownItems = 3;
            this.cboIntention.Name = "cboIntention";
            this.cboIntention.Size = new System.Drawing.Size(162, 23);
            this.cboIntention.TabIndex = 16;
            // 
            // lblIntention
            // 
            this.lblIntention.AutoSize = true;
            this.lblIntention.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblIntention.Location = new System.Drawing.Point(72, 227);
            this.lblIntention.Name = "lblIntention";
            this.lblIntention.Size = new System.Drawing.Size(67, 15);
            this.lblIntention.TabIndex = 15;
            this.lblIntention.Text = "Operation :";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "<All>",
            "Active",
            "Inactive"});
            this.cmbStatus.Location = new System.Drawing.Point(147, 251);
            this.cmbStatus.MaxDropDownItems = 3;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(162, 23);
            this.cmbStatus.TabIndex = 14;
            this.cmbStatus.SelectionChangeCommitted += new System.EventHandler(this.cmbStatus_SelectionChangeCommitted);
            // 
            // lblStatusValue
            // 
            this.lblStatusValue.AutoSize = true;
            this.lblStatusValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatusValue.Location = new System.Drawing.Point(464, 167);
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.Size = new System.Drawing.Size(0, 15);
            this.lblStatusValue.TabIndex = 13;
            this.lblStatusValue.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(92, 252);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "Status :";
            // 
            // cboLinenItem
            // 
            this.cboLinenItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenItem.FormattingEnabled = true;
            this.cboLinenItem.Location = new System.Drawing.Point(147, 192);
            this.cboLinenItem.Name = "cboLinenItem";
            this.cboLinenItem.Size = new System.Drawing.Size(259, 23);
            this.cboLinenItem.TabIndex = 11;
            this.cboLinenItem.SelectedIndexChanged += new System.EventHandler(this.cboLinenItem_SelectedIndexChanged);
            this.cboLinenItem.SelectionChangeCommitted += new System.EventHandler(this.cboLinenItem_SelectionChangeCommitted);
            // 
            // lblLinenItem
            // 
            this.lblLinenItem.AutoSize = true;
            this.lblLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenItem.Location = new System.Drawing.Point(68, 195);
            this.lblLinenItem.Name = "lblLinenItem";
            this.lblLinenItem.Size = new System.Drawing.Size(71, 15);
            this.lblLinenItem.TabIndex = 10;
            this.lblLinenItem.Text = "Linen Item :";
            // 
            // cboLinenItemCategory
            // 
            this.cboLinenItemCategory.DropDownHeight = 150;
            this.cboLinenItemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenItemCategory.FormattingEnabled = true;
            this.cboLinenItemCategory.IntegralHeight = false;
            this.cboLinenItemCategory.ItemHeight = 15;
            this.cboLinenItemCategory.Location = new System.Drawing.Point(147, 134);
            this.cboLinenItemCategory.Name = "cboLinenItemCategory";
            this.cboLinenItemCategory.Size = new System.Drawing.Size(162, 23);
            this.cboLinenItemCategory.TabIndex = 9;
            this.cboLinenItemCategory.SelectionChangeCommitted += new System.EventHandler(this.cboItemCategory_SelectionChangeCommitted);
            // 
            // lblLinenItemCategory
            // 
            this.lblLinenItemCategory.AutoSize = true;
            this.lblLinenItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenItemCategory.Location = new System.Drawing.Point(17, 142);
            this.lblLinenItemCategory.Name = "lblLinenItemCategory";
            this.lblLinenItemCategory.Size = new System.Drawing.Size(122, 15);
            this.lblLinenItemCategory.TabIndex = 8;
            this.lblLinenItemCategory.Text = "Linen Item Category :";
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(147, 110);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(162, 23);
            this.cboDivision.TabIndex = 7;
            this.cboDivision.SelectionChangeCommitted += new System.EventHandler(this.cboDivision_SelectionChangeCommitted);
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(63, 115);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(76, 15);
            this.lblCustomerDivision.TabIndex = 6;
            this.lblCustomerDivision.Text = "Cost Center :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(147, 81);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(259, 23);
            this.cboCustomer.TabIndex = 5;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(73, 86);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 4;
            this.lblCustomer.Text = "Customer :";
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(322, 23);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(105, 21);
            this.dtpToDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(260, 26);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(56, 15);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "To Date :";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "MM/dd/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(147, 23);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(107, 21);
            this.dtpFromDate.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(68, 26);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "From Date :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(8, 318);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(550, 48);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(278, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(197, 16);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // warninglabel
            // 
            this.warninglabel.AutoSize = true;
            this.warninglabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.warninglabel.ForeColor = System.Drawing.Color.Red;
            this.warninglabel.Location = new System.Drawing.Point(10, 2);
            this.warninglabel.Name = "warninglabel";
            this.warninglabel.Size = new System.Drawing.Size(394, 15);
            this.warninglabel.TabIndex = 2;
            this.warninglabel.Text = "Warning: Items with net weights below threshold weight will be ignored!";
            // 
            // ItemReferencesReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(568, 374);
            this.Controls.Add(this.warninglabel);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ItemReferencesReportForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "All Carts Containing a Certain Item";
            this.Load += new System.EventHandler(this.ItemReferencesReportForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ItemReferencesReportForm_KeyDown);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpOptions;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel lblToDate;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblCustomerDivision;
        private CustomControls.CustomComboBox cboLinenItemCategory;
        private CustomControls.CustomLabel lblLinenItemCategory;
        private CustomControls.CustomComboBox cboLinenItem;
        private CustomControls.CustomLabel lblLinenItem;
        private CustomControls.CustomLabel lblStatusValue;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomComboBox cmbStatus;
        private CustomControls.CustomComboBox cboIntention;
        private CustomControls.CustomLabel lblIntention;
        private CustomControls.CustomComboBox cboToTimeHrs;
        private CustomControls.CustomLabel lblToTime;
        private CustomControls.CustomComboBox cboToTimeMins;
        private CustomControls.CustomLabel lblFromTime;
        private CustomControls.CustomComboBox cboFromTimeHrs;
        private CustomControls.CustomComboBox cboFromTimeMins;
        private CustomControls.CustomComboBox cboTrackingNumber;
        private CustomControls.CustomLabel lblTrackingNumber;
        private CustomControls.CustomComboBox cmbDiscardsType;
        private CustomControls.CustomLabel lblDiscardsType;
        private CustomControls.CustomComboBox cboLinenType;
        private CustomControls.CustomLabel lblLinenType;
        private CustomControls.CustomCheckedListBox customCheckedListBox1;
        private CustomControls.CustomLabel warninglabel;
        private CustomControls.CustomComboBox cboPlant;
        private CustomControls.CustomLabel lblPlant;
    }
}