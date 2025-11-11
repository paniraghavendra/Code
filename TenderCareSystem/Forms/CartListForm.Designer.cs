namespace TenderCareSystem.Forms
{
    partial class CartListForm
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
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.cboCartStatus = new CustomControls.CustomComboBox(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.cboBarcodeStatus = new CustomControls.CustomComboBox(this.components);
            this.lblBarcodeTag = new CustomControls.CustomLabel(this.components);
            this.lblTransponderCode = new CustomControls.CustomLabel(this.components);
            this.cboTransponderCode = new CustomControls.CustomComboBox(this.components);
            this.cboRFID = new CustomControls.CustomComboBox(this.components);
            this.cboSwivelQty = new CustomControls.CustomComboBox(this.components);
            this.lblSwivelQty = new CustomControls.CustomLabel(this.components);
            this.lblSize = new CustomControls.CustomLabel(this.components);
            this.cboSize = new CustomControls.CustomComboBox(this.components);
            this.cboHangerBar = new CustomControls.CustomComboBox(this.components);
            this.lblHangerBar = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.cboColor = new CustomControls.CustomComboBox(this.components);
            this.lblHumanReadableCartID = new CustomControls.CustomLabel(this.components);
            this.lblMachineReadableCartID = new CustomControls.CustomLabel(this.components);
            this.cboMaintenanceHold = new CustomControls.CustomComboBox(this.components);
            this.lblMaintenanceHold = new CustomControls.CustomLabel(this.components);
            this.cboLocation = new CustomControls.CustomComboBox(this.components);
            this.lblLocation = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.grpCartList = new System.Windows.Forms.GroupBox();
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvCartList = new CustomControls.CustomDataGridView(this.components);
            this.txtHumanReadableCartIDLookup = new TenderCareSystem.LookupControls.CartHumanRedableCartIDLookupTextBox();
            this.grpFilter.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.grpCartList.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.cboCartStatus);
            this.grpFilter.Controls.Add(this.customLabel2);
            this.grpFilter.Controls.Add(this.cboBarcodeStatus);
            this.grpFilter.Controls.Add(this.lblBarcodeTag);
            this.grpFilter.Controls.Add(this.lblTransponderCode);
            this.grpFilter.Controls.Add(this.cboTransponderCode);
            this.grpFilter.Controls.Add(this.cboRFID);
            this.grpFilter.Controls.Add(this.cboSwivelQty);
            this.grpFilter.Controls.Add(this.lblSwivelQty);
            this.grpFilter.Controls.Add(this.lblSize);
            this.grpFilter.Controls.Add(this.cboSize);
            this.grpFilter.Controls.Add(this.cboHangerBar);
            this.grpFilter.Controls.Add(this.lblHangerBar);
            this.grpFilter.Controls.Add(this.customLabel1);
            this.grpFilter.Controls.Add(this.cboColor);
            this.grpFilter.Controls.Add(this.txtHumanReadableCartIDLookup);
            this.grpFilter.Controls.Add(this.lblHumanReadableCartID);
            this.grpFilter.Controls.Add(this.lblMachineReadableCartID);
            this.grpFilter.Controls.Add(this.cboMaintenanceHold);
            this.grpFilter.Controls.Add(this.lblMaintenanceHold);
            this.grpFilter.Controls.Add(this.cboLocation);
            this.grpFilter.Controls.Add(this.lblLocation);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(16, 15);
            this.grpFilter.Margin = new System.Windows.Forms.Padding(4);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Padding = new System.Windows.Forms.Padding(4);
            this.grpFilter.Size = new System.Drawing.Size(1668, 102);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // cboCartStatus
            // 
            this.cboCartStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCartStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCartStatus.FormattingEnabled = true;
            this.cboCartStatus.Items.AddRange(new object[] {
            "<All>",
            "Circulating",
            "Retired",
            "Sold",
            "Interplant",
            "On Loan"});
            this.cboCartStatus.Location = new System.Drawing.Point(1204, 62);
            this.cboCartStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cboCartStatus.Name = "cboCartStatus";
            this.cboCartStatus.Size = new System.Drawing.Size(127, 26);
            this.cboCartStatus.TabIndex = 21;
            this.cboCartStatus.SelectedIndexChanged += new System.EventHandler(this.cboCartStatus_SelectedIndexChanged);
            this.cboCartStatus.SelectionChangeCommitted += new System.EventHandler(this.cboCartStatus_SelectionChangeCommitted);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(1099, 65);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(58, 18);
            this.customLabel2.TabIndex = 20;
            this.customLabel2.Text = "Status :";
            // 
            // cboBarcodeStatus
            // 
            this.cboBarcodeStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBarcodeStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboBarcodeStatus.FormattingEnabled = true;
            this.cboBarcodeStatus.Items.AddRange(new object[] {
            "<All>",
            "Yes",
            "No"});
            this.cboBarcodeStatus.Location = new System.Drawing.Point(964, 62);
            this.cboBarcodeStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cboBarcodeStatus.Name = "cboBarcodeStatus";
            this.cboBarcodeStatus.Size = new System.Drawing.Size(127, 26);
            this.cboBarcodeStatus.TabIndex = 19;
            this.cboBarcodeStatus.SelectionChangeCommitted += new System.EventHandler(this.cboBarcodeStatus_SelectionChangeCommitted);
            // 
            // lblBarcodeTag
            // 
            this.lblBarcodeTag.AutoSize = true;
            this.lblBarcodeTag.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBarcodeTag.Location = new System.Drawing.Point(881, 65);
            this.lblBarcodeTag.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBarcodeTag.Name = "lblBarcodeTag";
            this.lblBarcodeTag.Size = new System.Drawing.Size(72, 18);
            this.lblBarcodeTag.TabIndex = 18;
            this.lblBarcodeTag.Text = "Barcode :";
            // 
            // lblTransponderCode
            // 
            this.lblTransponderCode.AutoSize = true;
            this.lblTransponderCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTransponderCode.Location = new System.Drawing.Point(603, 58);
            this.lblTransponderCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTransponderCode.Name = "lblTransponderCode";
            this.lblTransponderCode.Size = new System.Drawing.Size(96, 36);
            this.lblTransponderCode.TabIndex = 16;
            this.lblTransponderCode.Text = "Transponder \r\nCode :";
            // 
            // cboTransponderCode
            // 
            this.cboTransponderCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTransponderCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTransponderCode.FormattingEnabled = true;
            this.cboTransponderCode.Items.AddRange(new object[] {
            "<All>",
            "Only Duplicate"});
            this.cboTransponderCode.Location = new System.Drawing.Point(709, 62);
            this.cboTransponderCode.Margin = new System.Windows.Forms.Padding(4);
            this.cboTransponderCode.Name = "cboTransponderCode";
            this.cboTransponderCode.Size = new System.Drawing.Size(156, 26);
            this.cboTransponderCode.TabIndex = 17;
            this.cboTransponderCode.SelectionChangeCommitted += new System.EventHandler(this.cboTransponderCode_SelectionChangeCommitted);
            // 
            // cboRFID
            // 
            this.cboRFID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRFID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboRFID.FormattingEnabled = true;
            this.cboRFID.Items.AddRange(new object[] {
            "<All>",
            "Yes",
            "No"});
            this.cboRFID.Location = new System.Drawing.Point(431, 62);
            this.cboRFID.Margin = new System.Windows.Forms.Padding(4);
            this.cboRFID.Name = "cboRFID";
            this.cboRFID.Size = new System.Drawing.Size(127, 26);
            this.cboRFID.TabIndex = 15;
            this.cboRFID.Visible = false;
            this.cboRFID.SelectionChangeCommitted += new System.EventHandler(this.cboRFID_SelectionChangeCommitted);
            // 
            // cboSwivelQty
            // 
            this.cboSwivelQty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSwivelQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboSwivelQty.FormattingEnabled = true;
            this.cboSwivelQty.Items.AddRange(new object[] {
            "<All>",
            "2",
            "3",
            "4"});
            this.cboSwivelQty.Location = new System.Drawing.Point(1471, 21);
            this.cboSwivelQty.Margin = new System.Windows.Forms.Padding(4);
            this.cboSwivelQty.Name = "cboSwivelQty";
            this.cboSwivelQty.Size = new System.Drawing.Size(127, 26);
            this.cboSwivelQty.TabIndex = 11;
            this.cboSwivelQty.SelectionChangeCommitted += new System.EventHandler(this.cboLocation_SelectionChangeCommitted);
            // 
            // lblSwivelQty
            // 
            this.lblSwivelQty.AutoSize = true;
            this.lblSwivelQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSwivelQty.Location = new System.Drawing.Point(1369, 27);
            this.lblSwivelQty.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSwivelQty.Name = "lblSwivelQty";
            this.lblSwivelQty.Size = new System.Drawing.Size(89, 18);
            this.lblSwivelQty.TabIndex = 10;
            this.lblSwivelQty.Text = "Swivel Qty. :";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSize.Location = new System.Drawing.Point(887, 27);
            this.lblSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(45, 18);
            this.lblSize.TabIndex = 6;
            this.lblSize.Text = "Size :";
            // 
            // cboSize
            // 
            this.cboSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboSize.FormattingEnabled = true;
            this.cboSize.Location = new System.Drawing.Point(964, 21);
            this.cboSize.Margin = new System.Windows.Forms.Padding(4);
            this.cboSize.Name = "cboSize";
            this.cboSize.Size = new System.Drawing.Size(124, 26);
            this.cboSize.TabIndex = 7;
            this.cboSize.SelectionChangeCommitted += new System.EventHandler(this.cboLocation_SelectionChangeCommitted);
            // 
            // cboHangerBar
            // 
            this.cboHangerBar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHangerBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboHangerBar.FormattingEnabled = true;
            this.cboHangerBar.Items.AddRange(new object[] {
            "<All>",
            "Yes",
            "No"});
            this.cboHangerBar.Location = new System.Drawing.Point(1204, 21);
            this.cboHangerBar.Margin = new System.Windows.Forms.Padding(4);
            this.cboHangerBar.Name = "cboHangerBar";
            this.cboHangerBar.Size = new System.Drawing.Size(127, 26);
            this.cboHangerBar.TabIndex = 9;
            this.cboHangerBar.SelectionChangeCommitted += new System.EventHandler(this.cboLocation_SelectionChangeCommitted);
            // 
            // lblHangerBar
            // 
            this.lblHangerBar.AutoSize = true;
            this.lblHangerBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHangerBar.Location = new System.Drawing.Point(1097, 27);
            this.lblHangerBar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHangerBar.Name = "lblHangerBar";
            this.lblHangerBar.Size = new System.Drawing.Size(91, 18);
            this.lblHangerBar.TabIndex = 8;
            this.lblHangerBar.Text = "Hanger Bar :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(603, 27);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(53, 18);
            this.customLabel1.TabIndex = 4;
            this.customLabel1.Text = "Color :";
            // 
            // cboColor
            // 
            this.cboColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboColor.FormattingEnabled = true;
            this.cboColor.Location = new System.Drawing.Point(708, 21);
            this.cboColor.Margin = new System.Windows.Forms.Padding(4);
            this.cboColor.Name = "cboColor";
            this.cboColor.Size = new System.Drawing.Size(156, 26);
            this.cboColor.TabIndex = 5;
            this.cboColor.SelectionChangeCommitted += new System.EventHandler(this.cboLocation_SelectionChangeCommitted);
            // 
            // lblHumanReadableCartID
            // 
            this.lblHumanReadableCartID.AutoSize = true;
            this.lblHumanReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHumanReadableCartID.Location = new System.Drawing.Point(25, 27);
            this.lblHumanReadableCartID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHumanReadableCartID.Name = "lblHumanReadableCartID";
            this.lblHumanReadableCartID.Size = new System.Drawing.Size(192, 18);
            this.lblHumanReadableCartID.TabIndex = 0;
            this.lblHumanReadableCartID.Text = "Human Readable Cart ID # :";
            // 
            // lblMachineReadableCartID
            // 
            this.lblMachineReadableCartID.AutoSize = true;
            this.lblMachineReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMachineReadableCartID.Location = new System.Drawing.Point(375, 65);
            this.lblMachineReadableCartID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMachineReadableCartID.Name = "lblMachineReadableCartID";
            this.lblMachineReadableCartID.Size = new System.Drawing.Size(50, 18);
            this.lblMachineReadableCartID.TabIndex = 14;
            this.lblMachineReadableCartID.Text = "RFID :";
            this.lblMachineReadableCartID.Visible = false;
            // 
            // cboMaintenanceHold
            // 
            this.cboMaintenanceHold.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaintenanceHold.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboMaintenanceHold.FormattingEnabled = true;
            this.cboMaintenanceHold.Location = new System.Drawing.Point(248, 62);
            this.cboMaintenanceHold.Margin = new System.Windows.Forms.Padding(4);
            this.cboMaintenanceHold.Name = "cboMaintenanceHold";
            this.cboMaintenanceHold.Size = new System.Drawing.Size(99, 26);
            this.cboMaintenanceHold.TabIndex = 13;
            this.cboMaintenanceHold.SelectionChangeCommitted += new System.EventHandler(this.cboLocation_SelectionChangeCommitted);
            // 
            // lblMaintenanceHold
            // 
            this.lblMaintenanceHold.AutoSize = true;
            this.lblMaintenanceHold.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaintenanceHold.Location = new System.Drawing.Point(88, 65);
            this.lblMaintenanceHold.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaintenanceHold.Name = "lblMaintenanceHold";
            this.lblMaintenanceHold.Size = new System.Drawing.Size(135, 18);
            this.lblMaintenanceHold.TabIndex = 12;
            this.lblMaintenanceHold.Text = "Maintenance Hold :";
            // 
            // cboLocation
            // 
            this.cboLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLocation.FormattingEnabled = true;
            this.cboLocation.Location = new System.Drawing.Point(431, 21);
            this.cboLocation.Margin = new System.Windows.Forms.Padding(4);
            this.cboLocation.Name = "cboLocation";
            this.cboLocation.Size = new System.Drawing.Size(151, 26);
            this.cboLocation.TabIndex = 3;
            this.cboLocation.SelectionChangeCommitted += new System.EventHandler(this.cboLocation_SelectionChangeCommitted);
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLocation.Location = new System.Drawing.Point(349, 27);
            this.lblLocation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(73, 18);
            this.lblLocation.TabIndex = 2;
            this.lblLocation.Text = "Location :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUnlock);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(16, 532);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(1603, 65);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(820, 22);
            this.btnUnlock.Margin = new System.Windows.Forms.Padding(4);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(181, 28);
            this.btnUnlock.TabIndex = 6;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(1009, 22);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 28);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(712, 22);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 28);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(604, 22);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 28);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(495, 22);
            this.btnView.Margin = new System.Windows.Forms.Padding(4);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(100, 28);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpCartList
            // 
            this.grpCartList.Controls.Add(this.tlpRowLable);
            this.grpCartList.Controls.Add(this.dgvCartList);
            this.grpCartList.Location = new System.Drawing.Point(16, 124);
            this.grpCartList.Margin = new System.Windows.Forms.Padding(1);
            this.grpCartList.Name = "grpCartList";
            this.grpCartList.Padding = new System.Windows.Forms.Padding(1);
            this.grpCartList.Size = new System.Drawing.Size(1668, 400);
            this.grpCartList.TabIndex = 1;
            this.grpCartList.TabStop = false;
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(1400, -8);
            this.tlpRowLable.Margin = new System.Windows.Forms.Padding(4);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(252, 26);
            this.tlpRowLable.TabIndex = 1;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(65, 0);
            this.lblRowsOutOf.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(183, 26);
            this.lblRowsOutOf.TabIndex = 0;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvCartList
            // 
            this.dgvCartList.AllowUserToAddRows = false;
            this.dgvCartList.AllowUserToDeleteRows = false;
            this.dgvCartList.AllowUserToResizeRows = false;
            this.dgvCartList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCartList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCartList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvCartList.Location = new System.Drawing.Point(1, 16);
            this.dgvCartList.Margin = new System.Windows.Forms.Padding(1);
            this.dgvCartList.MultiSelect = false;
            this.dgvCartList.Name = "dgvCartList";
            this.dgvCartList.ReadOnly = true;
            this.dgvCartList.RowHeadersVisible = false;
            this.dgvCartList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCartList.Size = new System.Drawing.Size(1666, 383);
            this.dgvCartList.TabIndex = 0;
            this.dgvCartList.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCartList_CellMouseClick);
            this.dgvCartList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCartList_CellMouseDoubleClick);
            this.dgvCartList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCartList_KeyDown);
            this.dgvCartList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvCartList_KeyPress);
            // 
            // txtHumanReadableCartIDLookup
            // 
            this.txtHumanReadableCartIDLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtHumanReadableCartIDLookup.EnsureExists = true;
            this.txtHumanReadableCartIDLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHumanReadableCartIDLookup.IsDropDownPopulated = false;
            this.txtHumanReadableCartIDLookup.Location = new System.Drawing.Point(248, 23);
            this.txtHumanReadableCartIDLookup.LookupDropDownSize = new System.Drawing.Size(71, 190);
            this.txtHumanReadableCartIDLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtHumanReadableCartIDLookup.LookupParameter = null;
            this.txtHumanReadableCartIDLookup.Margin = new System.Windows.Forms.Padding(4);
            this.txtHumanReadableCartIDLookup.MaxLength = 4;
            this.txtHumanReadableCartIDLookup.MinimumCharsForSearch = 0;
            this.txtHumanReadableCartIDLookup.Name = "txtHumanReadableCartIDLookup";
            this.txtHumanReadableCartIDLookup.ReturnValueColumnIndex = 0;
            this.txtHumanReadableCartIDLookup.Size = new System.Drawing.Size(75, 23);
            this.txtHumanReadableCartIDLookup.TabIndex = 1;
            this.txtHumanReadableCartIDLookup.TabStop = false;
            this.txtHumanReadableCartIDLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtHumanReadableCartIDLookup_LookupRecordSelected);
            this.txtHumanReadableCartIDLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHumanReadableCartIDLookup_KeyPress);
            // 
            // CartListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1924, 614);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCartList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Editor";
            this.Load += new System.EventHandler(this.ManageCartsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CartListForm_KeyDown);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.grpCartList.ResumeLayout(false);
            this.grpCartList.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnView;
        private System.Windows.Forms.GroupBox grpCartList;
        private CustomControls.CustomDataGridView dgvCartList;
        private CustomControls.CustomLabel lblLocation;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomComboBox cboLocation;
        private CustomControls.CustomLabel lblMaintenanceHold;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomLabel lblHumanReadableCartID;
        private CustomControls.CustomLabel lblMachineReadableCartID;
        private LookupControls.CartHumanRedableCartIDLookupTextBox txtHumanReadableCartIDLookup;
        private CustomControls.CustomComboBox cboMaintenanceHold;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomComboBox cboColor;
        private CustomControls.CustomComboBox cboHangerBar;
        private CustomControls.CustomLabel lblHangerBar;
        private CustomControls.CustomLabel lblSize;
        private CustomControls.CustomComboBox cboSize;
        private CustomControls.CustomLabel lblSwivelQty;
        private CustomControls.CustomComboBox cboSwivelQty;
        private CustomControls.CustomComboBox cboRFID;
        private CustomControls.CustomLabel lblTransponderCode;
        private CustomControls.CustomComboBox cboTransponderCode;
        private CustomControls.CustomButton btnUnlock;
        private CustomControls.CustomComboBox cboBarcodeStatus;
        private CustomControls.CustomLabel lblBarcodeTag;
        private CustomControls.CustomComboBox cboCartStatus;
        private CustomControls.CustomLabel customLabel2;
    }
}