namespace TenderCareSystem.Forms
{
    partial class SoilInProcessCartsNewForm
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
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.timerBlinkingText = new System.Windows.Forms.Timer(this.components);
            this.grpPendingTemp = new System.Windows.Forms.GroupBox();
            this.btnReprintLastCCT = new CustomControls.CustomButton(this.components);
            this.btnEmptyCart = new CustomControls.CustomButton(this.components);
            this.grpPending = new System.Windows.Forms.GroupBox();
            this.dgvPendingPickupCarts = new CustomControls.CustomDataGridView(this.components);
            this.chkSelectCart = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.btnSoilInComplete = new CustomControls.CustomButton(this.components);
            this.btnPrintISCCT = new CustomControls.CustomButton(this.components);
            this.btnDiagnosticTool = new CustomControls.CustomButton(this.components);
            this.btnChangeDivision = new CustomControls.CustomButton(this.components);
            this.btnProcessSoilIn = new CustomControls.CustomButton(this.components);
            this.dgvPending = new CustomControls.CustomDataGridView(this.components);
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOtherItems = new CustomControls.CustomButton(this.components);
            this.btnManualWtEntry = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnScale = new CustomControls.CustomButton(this.components);
            this.btnNextCart = new CustomControls.CustomButton(this.components);
            this.grpCarts = new System.Windows.Forms.GroupBox();
            this.btnAddHangerBars = new CustomControls.CustomButton(this.components);
            this.lblHangerBarWeight = new CustomControls.CustomLabel(this.components);
            this.lblHangerWeight = new CustomControls.CustomLabel(this.components);
            this.chkHangerBarcodeNew = new System.Windows.Forms.CheckBox();
            this.chkHangerBar = new System.Windows.Forms.CheckBox();
            this.btnPlantName = new CustomControls.CustomButton(this.components);
            this.txtBarCode = new System.Windows.Forms.TextBox();
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.txtHangerBarcodeValue = new CustomControls.CustomTextbox(this.components);
            this.lblBarcodeAssetTag = new CustomControls.CustomLabel(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblOtherItemDetails = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.lblTimeoutCountertext = new CustomControls.CustomLabel(this.components);
            this.CboTruck = new CustomControls.CustomComboBox(this.components);
            this.LblTruckNumber = new CustomControls.CustomLabel(this.components);
            this.lblCartsLeftBehind = new CustomControls.CustomLabel(this.components);
            this.txtCartsLeftBehind = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.txtISNumber = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.lblIncomingSoilNumber = new CustomControls.CustomLabel(this.components);
            this.dtpPickupDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDate = new CustomControls.CustomLabel(this.components);
            this.cboWeighmaster = new CustomControls.CustomComboBox(this.components);
            this.lblWeighmaster = new CustomControls.CustomLabel(this.components);
            this.cboDriver = new CustomControls.CustomComboBox(this.components);
            this.lblDriver = new CustomControls.CustomLabel(this.components);
            this.cboPickupTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboPickupTimeMins = new CustomControls.CustomComboBox(this.components);
            this.lblPickupTime = new CustomControls.CustomLabel(this.components);
            this.cboPickupTimeAmPm = new CustomControls.CustomComboBox(this.components);
            this.btnSelectLinenType = new CustomControls.CustomButton(this.components);
            this.btnSelectCustomerDivision = new CustomControls.CustomButton(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.lblRFIDCode1 = new CustomControls.CustomLabel(this.components);
            this.btnSelectCustomer = new CustomControls.CustomButton(this.components);
            this.lblHangerbarLine = new CustomControls.CustomLabel(this.components);
            this.lblCartID = new CustomControls.CustomLabel(this.components);
            this.lblTareNumber = new CustomControls.CustomLabel(this.components);
            this.lblTare = new CustomControls.CustomLabel(this.components);
            this.shpWheelTwo = new CustomControls.CustomLabel(this.components);
            this.shpWheelOne = new CustomControls.CustomLabel(this.components);
            this.lblTareWt = new CustomControls.CustomLabel(this.components);
            this.lblCartColor = new CustomControls.CustomLabel(this.components);
            this.txtCartID = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.lblNetNumber = new CustomControls.CustomLabel(this.components);
            this.lblGrossNumber = new CustomControls.CustomLabel(this.components);
            this.lblNet = new CustomControls.CustomLabel(this.components);
            this.lblGross = new CustomControls.CustomLabel(this.components);
            this.timerSREntryTimeout = new System.Windows.Forms.Timer(this.components);
            this.btnPause = new CustomControls.CustomButton(this.components);
            this.lblHeading = new CustomControls.CustomLabel(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpPendingTemp.SuspendLayout();
            this.grpPending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingPickupCarts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.grpCarts.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // timerBlinkingText
            // 
            this.timerBlinkingText.Interval = 500;
            this.timerBlinkingText.Tick += new System.EventHandler(this.timerBlinkingText_Tick);
            // 
            // grpPendingTemp
            // 
            this.grpPendingTemp.Controls.Add(this.btnReprintLastCCT);
            this.grpPendingTemp.Controls.Add(this.btnEmptyCart);
            this.grpPendingTemp.Controls.Add(this.grpPending);
            this.grpPendingTemp.Controls.Add(this.btnPrintISCCT);
            this.grpPendingTemp.Controls.Add(this.btnDiagnosticTool);
            this.grpPendingTemp.Controls.Add(this.btnChangeDivision);
            this.grpPendingTemp.Controls.Add(this.btnProcessSoilIn);
            this.grpPendingTemp.Controls.Add(this.dgvPending);
            this.grpPendingTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPendingTemp.Location = new System.Drawing.Point(536, 11);
            this.grpPendingTemp.Name = "grpPendingTemp";
            this.grpPendingTemp.Size = new System.Drawing.Size(661, 609);
            this.grpPendingTemp.TabIndex = 3;
            this.grpPendingTemp.TabStop = false;
            this.grpPendingTemp.Text = "Carts : Scaled-in";
            // 
            // btnReprintLastCCT
            // 
            this.btnReprintLastCCT.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnReprintLastCCT.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReprintLastCCT.Location = new System.Drawing.Point(459, 569);
            this.btnReprintLastCCT.Name = "btnReprintLastCCT";
            this.btnReprintLastCCT.Size = new System.Drawing.Size(79, 29);
            this.btnReprintLastCCT.TabIndex = 30;
            this.btnReprintLastCCT.Text = "Re-Print";
            this.btnReprintLastCCT.UseVisualStyleBackColor = false;
            this.btnReprintLastCCT.Click += new System.EventHandler(this.btnReprintLastCCT_Click);
            // 
            // btnEmptyCart
            // 
            this.btnEmptyCart.BackColor = System.Drawing.Color.Tomato;
            this.btnEmptyCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmptyCart.ForeColor = System.Drawing.Color.Black;
            this.btnEmptyCart.Location = new System.Drawing.Point(544, 569);
            this.btnEmptyCart.Name = "btnEmptyCart";
            this.btnEmptyCart.Size = new System.Drawing.Size(105, 29);
            this.btnEmptyCart.TabIndex = 29;
            this.btnEmptyCart.Text = "&Empty Cart";
            this.btnEmptyCart.UseVisualStyleBackColor = false;
            this.btnEmptyCart.EnabledChanged += new System.EventHandler(this.btnEmptyCart_EnabledChanged);
            this.btnEmptyCart.Click += new System.EventHandler(this.btnEmptyCart_Click);
            // 
            // grpPending
            // 
            this.grpPending.Controls.Add(this.dgvPendingPickupCarts);
            this.grpPending.Controls.Add(this.btnSoilInComplete);
            this.grpPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPending.Location = new System.Drawing.Point(32, 40);
            this.grpPending.Name = "grpPending";
            this.grpPending.Size = new System.Drawing.Size(601, 521);
            this.grpPending.TabIndex = 28;
            this.grpPending.TabStop = false;
            this.grpPending.Text = "Pending Pickup Carts";
            this.grpPending.Visible = false;
            // 
            // dgvPendingPickupCarts
            // 
            this.dgvPendingPickupCarts.AllowUserToAddRows = false;
            this.dgvPendingPickupCarts.AllowUserToDeleteRows = false;
            this.dgvPendingPickupCarts.AllowUserToResizeRows = false;
            this.dgvPendingPickupCarts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingPickupCarts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelectCart,
            this.dataGridViewImageColumn1});
            this.dgvPendingPickupCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPendingPickupCarts.Location = new System.Drawing.Point(14, 20);
            this.dgvPendingPickupCarts.MultiSelect = false;
            this.dgvPendingPickupCarts.Name = "dgvPendingPickupCarts";
            this.dgvPendingPickupCarts.RowHeadersVisible = false;
            this.dgvPendingPickupCarts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingPickupCarts.Size = new System.Drawing.Size(581, 494);
            this.dgvPendingPickupCarts.TabIndex = 12;
            this.dgvPendingPickupCarts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPendingPickupCarts_CellContentClick);
            // 
            // chkSelectCart
            // 
            this.chkSelectCart.HeaderText = "";
            this.chkSelectCart.Name = "chkSelectCart";
            this.chkSelectCart.TrueValue = "";
            // 
            // dataGridViewImageColumn1
            // 
            this.dataGridViewImageColumn1.HeaderText = "";
            this.dataGridViewImageColumn1.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
            this.dataGridViewImageColumn1.Width = 35;
            // 
            // btnSoilInComplete
            // 
            this.btnSoilInComplete.BackColor = System.Drawing.Color.Lime;
            this.btnSoilInComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSoilInComplete.Location = new System.Drawing.Point(202, 379);
            this.btnSoilInComplete.Name = "btnSoilInComplete";
            this.btnSoilInComplete.Size = new System.Drawing.Size(162, 29);
            this.btnSoilInComplete.TabIndex = 11;
            this.btnSoilInComplete.Text = "Soil In Complete";
            this.btnSoilInComplete.UseVisualStyleBackColor = false;
            // 
            // btnPrintISCCT
            // 
            this.btnPrintISCCT.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnPrintISCCT.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintISCCT.Location = new System.Drawing.Point(343, 569);
            this.btnPrintISCCT.Name = "btnPrintISCCT";
            this.btnPrintISCCT.Size = new System.Drawing.Size(110, 29);
            this.btnPrintISCCT.TabIndex = 15;
            this.btnPrintISCCT.Text = "Print SRT";
            this.btnPrintISCCT.UseVisualStyleBackColor = false;
            this.btnPrintISCCT.Click += new System.EventHandler(this.btnPrintISCCT_Click);
            // 
            // btnDiagnosticTool
            // 
            this.btnDiagnosticTool.BackColor = System.Drawing.Color.DarkSalmon;
            this.btnDiagnosticTool.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDiagnosticTool.Location = new System.Drawing.Point(20, 567);
            this.btnDiagnosticTool.Name = "btnDiagnosticTool";
            this.btnDiagnosticTool.Size = new System.Drawing.Size(110, 29);
            this.btnDiagnosticTool.TabIndex = 14;
            this.btnDiagnosticTool.Text = "Diagnostic Tool";
            this.btnDiagnosticTool.UseVisualStyleBackColor = false;
            this.btnDiagnosticTool.Visible = false;
            this.btnDiagnosticTool.Click += new System.EventHandler(this.btnDiagnosticTool_Click);
            // 
            // btnChangeDivision
            // 
            this.btnChangeDivision.BackColor = System.Drawing.Color.GreenYellow;
            this.btnChangeDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangeDivision.Location = new System.Drawing.Point(181, 569);
            this.btnChangeDivision.Name = "btnChangeDivision";
            this.btnChangeDivision.Size = new System.Drawing.Size(154, 29);
            this.btnChangeDivision.TabIndex = 13;
            this.btnChangeDivision.Text = "Change Cost Center";
            this.btnChangeDivision.UseVisualStyleBackColor = false;
            this.btnChangeDivision.EnabledChanged += new System.EventHandler(this.btnChangeDivision_EnabledChanged);
            this.btnChangeDivision.Click += new System.EventHandler(this.btnChangeDivision_Click);
            // 
            // btnProcessSoilIn
            // 
            this.btnProcessSoilIn.BackColor = System.Drawing.Color.Lime;
            this.btnProcessSoilIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcessSoilIn.Location = new System.Drawing.Point(17, 569);
            this.btnProcessSoilIn.Name = "btnProcessSoilIn";
            this.btnProcessSoilIn.Size = new System.Drawing.Size(156, 29);
            this.btnProcessSoilIn.TabIndex = 1;
            this.btnProcessSoilIn.Text = "Pick-up Completed";
            this.btnProcessSoilIn.UseVisualStyleBackColor = false;
            this.btnProcessSoilIn.EnabledChanged += new System.EventHandler(this.btnProcessSoilIn_EnabledChanged);
            this.btnProcessSoilIn.Click += new System.EventHandler(this.btnProcessSoilIn_Click);
            // 
            // dgvPending
            // 
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.AllowUserToDeleteRows = false;
            this.dgvPending.AllowUserToResizeRows = false;
            this.dgvPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPending.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Delete});
            this.dgvPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPending.Location = new System.Drawing.Point(10, 21);
            this.dgvPending.MultiSelect = false;
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.ReadOnly = true;
            this.dgvPending.RowHeadersVisible = false;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(637, 526);
            this.dgvPending.TabIndex = 0;
            this.dgvPending.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPending_CellClick);
            this.dgvPending.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPending_CellContentClick);
            // 
            // Delete
            // 
            this.Delete.HeaderText = "";
            this.Delete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.Delete.Name = "Delete";
            this.Delete.ReadOnly = true;
            this.Delete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Delete.Width = 35;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnOtherItems);
            this.grpButtons.Controls.Add(this.btnManualWtEntry);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnScale);
            this.grpButtons.Controls.Add(this.btnNextCart);
            this.grpButtons.Location = new System.Drawing.Point(8, 559);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(524, 61);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnOtherItems
            // 
            this.btnOtherItems.BackColor = System.Drawing.Color.PeachPuff;
            this.btnOtherItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOtherItems.Location = new System.Drawing.Point(282, 19);
            this.btnOtherItems.Name = "btnOtherItems";
            this.btnOtherItems.Size = new System.Drawing.Size(62, 29);
            this.btnOtherItems.TabIndex = 23;
            this.btnOtherItems.Text = "Other";
            this.btnOtherItems.UseVisualStyleBackColor = false;
            this.btnOtherItems.EnabledChanged += new System.EventHandler(this.btnOtherItems_EnabledChanged);
            this.btnOtherItems.Click += new System.EventHandler(this.btnOtherItems_Click);
            // 
            // btnManualWtEntry
            // 
            this.btnManualWtEntry.BackColor = System.Drawing.Color.LightCoral;
            this.btnManualWtEntry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManualWtEntry.Location = new System.Drawing.Point(6, 19);
            this.btnManualWtEntry.Name = "btnManualWtEntry";
            this.btnManualWtEntry.Size = new System.Drawing.Size(135, 29);
            this.btnManualWtEntry.TabIndex = 0;
            this.btnManualWtEntry.Text = "&Manual Wt. Entry";
            this.btnManualWtEntry.UseVisualStyleBackColor = false;
            this.btnManualWtEntry.EnabledChanged += new System.EventHandler(this.btnManualWtEntry_EnabledChanged);
            this.btnManualWtEntry.Click += new System.EventHandler(this.btnManualWtEntry_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkOrange;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(434, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 29);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cance&l";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.EnabledChanged += new System.EventHandler(this.btnCancel_EnabledChanged);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(348, 19);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(82, 29);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.EnabledChanged += new System.EventHandler(this.btnClose_EnabledChanged);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnScale
            // 
            this.btnScale.BackColor = System.Drawing.Color.Aqua;
            this.btnScale.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnScale.Location = new System.Drawing.Point(138, 19);
            this.btnScale.Name = "btnScale";
            this.btnScale.Size = new System.Drawing.Size(57, 29);
            this.btnScale.TabIndex = 1;
            this.btnScale.Text = "Sc&ale";
            this.btnScale.UseVisualStyleBackColor = false;
            this.btnScale.Visible = false;
            this.btnScale.EnabledChanged += new System.EventHandler(this.btnScale_EnabledChanged);
            this.btnScale.Click += new System.EventHandler(this.btnScale_Click);
            // 
            // btnNextCart
            // 
            this.btnNextCart.BackColor = System.Drawing.Color.Yellow;
            this.btnNextCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextCart.Location = new System.Drawing.Point(196, 20);
            this.btnNextCart.Name = "btnNextCart";
            this.btnNextCart.Size = new System.Drawing.Size(82, 29);
            this.btnNextCart.TabIndex = 2;
            this.btnNextCart.Text = "&Next Cart";
            this.btnNextCart.UseVisualStyleBackColor = false;
            this.btnNextCart.EnabledChanged += new System.EventHandler(this.btnNextCart_EnabledChanged);
            this.btnNextCart.Click += new System.EventHandler(this.btnNextCart_Click);
            // 
            // grpCarts
            // 
            this.grpCarts.Controls.Add(this.btnAddHangerBars);
            this.grpCarts.Controls.Add(this.lblHangerBarWeight);
            this.grpCarts.Controls.Add(this.lblHangerWeight);
            this.grpCarts.Controls.Add(this.chkHangerBarcodeNew);
            this.grpCarts.Controls.Add(this.chkHangerBar);
            this.grpCarts.Controls.Add(this.btnPlantName);
            this.grpCarts.Controls.Add(this.txtBarCode);
            this.grpCarts.Controls.Add(this.customLabel4);
            this.grpCarts.Controls.Add(this.txtHangerBarcodeValue);
            this.grpCarts.Controls.Add(this.lblBarcodeAssetTag);
            this.grpCarts.Controls.Add(this.groupBox1);
            this.grpCarts.Controls.Add(this.btnSelectLinenType);
            this.grpCarts.Controls.Add(this.btnSelectCustomerDivision);
            this.grpCarts.Controls.Add(this.customLabel3);
            this.grpCarts.Controls.Add(this.lblRFIDCode1);
            this.grpCarts.Controls.Add(this.btnSelectCustomer);
            this.grpCarts.Controls.Add(this.lblHangerbarLine);
            this.grpCarts.Controls.Add(this.lblCartID);
            this.grpCarts.Controls.Add(this.lblTareNumber);
            this.grpCarts.Controls.Add(this.lblTare);
            this.grpCarts.Controls.Add(this.shpWheelTwo);
            this.grpCarts.Controls.Add(this.shpWheelOne);
            this.grpCarts.Controls.Add(this.lblTareWt);
            this.grpCarts.Controls.Add(this.lblCartColor);
            this.grpCarts.Controls.Add(this.txtCartID);
            this.grpCarts.Controls.Add(this.customLabel2);
            this.grpCarts.Controls.Add(this.lblNetNumber);
            this.grpCarts.Controls.Add(this.lblGrossNumber);
            this.grpCarts.Controls.Add(this.lblNet);
            this.grpCarts.Controls.Add(this.lblGross);
            this.grpCarts.Location = new System.Drawing.Point(8, 72);
            this.grpCarts.Name = "grpCarts";
            this.grpCarts.Size = new System.Drawing.Size(524, 488);
            this.grpCarts.TabIndex = 1;
            this.grpCarts.TabStop = false;
            this.grpCarts.Text = " ";
            this.grpCarts.Enter += new System.EventHandler(this.grpCarts_Enter);
            // 
            // btnAddHangerBars
            // 
            this.btnAddHangerBars.BackColor = System.Drawing.Color.Cyan;
            this.btnAddHangerBars.Enabled = false;
            this.btnAddHangerBars.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddHangerBars.Location = new System.Drawing.Point(368, 223);
            this.btnAddHangerBars.Name = "btnAddHangerBars";
            this.btnAddHangerBars.Size = new System.Drawing.Size(151, 29);
            this.btnAddHangerBars.TabIndex = 71;
            this.btnAddHangerBars.Text = "Add Hanger Bars";
            this.btnAddHangerBars.UseVisualStyleBackColor = false;
            this.btnAddHangerBars.EnabledChanged += new System.EventHandler(this.btnAddHangerBars_EnabledChanged);
            this.btnAddHangerBars.Click += new System.EventHandler(this.btnAddHangerBars_Click);
            // 
            // lblHangerBarWeight
            // 
            this.lblHangerBarWeight.AutoSize = true;
            this.lblHangerBarWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHangerBarWeight.Location = new System.Drawing.Point(365, 20);
            this.lblHangerBarWeight.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHangerBarWeight.Name = "lblHangerBarWeight";
            this.lblHangerBarWeight.Size = new System.Drawing.Size(0, 15);
            this.lblHangerBarWeight.TabIndex = 79;
            // 
            // lblHangerWeight
            // 
            this.lblHangerWeight.AutoSize = true;
            this.lblHangerWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHangerWeight.Location = new System.Drawing.Point(261, 204);
            this.lblHangerWeight.Name = "lblHangerWeight";
            this.lblHangerWeight.Size = new System.Drawing.Size(0, 15);
            this.lblHangerWeight.TabIndex = 78;
            // 
            // chkHangerBarcodeNew
            // 
            this.chkHangerBarcodeNew.AutoSize = true;
            this.chkHangerBarcodeNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHangerBarcodeNew.Location = new System.Drawing.Point(188, 231);
            this.chkHangerBarcodeNew.Margin = new System.Windows.Forms.Padding(2);
            this.chkHangerBarcodeNew.Name = "chkHangerBarcodeNew";
            this.chkHangerBarcodeNew.Size = new System.Drawing.Size(90, 17);
            this.chkHangerBarcodeNew.TabIndex = 77;
            this.chkHangerBarcodeNew.Text = "Hanger Bar";
            this.chkHangerBarcodeNew.UseVisualStyleBackColor = true;
            this.chkHangerBarcodeNew.Visible = false;
            this.chkHangerBarcodeNew.CheckedChanged += new System.EventHandler(this.chkHangerBarcodeNew_CheckedChanged);
            // 
            // chkHangerBar
            // 
            this.chkHangerBar.AutoSize = true;
            this.chkHangerBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHangerBar.Location = new System.Drawing.Point(250, 189);
            this.chkHangerBar.Margin = new System.Windows.Forms.Padding(2);
            this.chkHangerBar.Name = "chkHangerBar";
            this.chkHangerBar.Size = new System.Drawing.Size(140, 17);
            this.chkHangerBar.TabIndex = 76;
            this.chkHangerBar.Text = "Hanger Bar(+7 Lbs.)";
            this.chkHangerBar.UseVisualStyleBackColor = true;
            this.chkHangerBar.Visible = false;
            this.chkHangerBar.CheckedChanged += new System.EventHandler(this.chkHangerBar_CheckedChanged);
            // 
            // btnPlantName
            // 
            this.btnPlantName.Enabled = false;
            this.btnPlantName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPlantName.Location = new System.Drawing.Point(22, 9);
            this.btnPlantName.Name = "btnPlantName";
            this.btnPlantName.Size = new System.Drawing.Size(325, 25);
            this.btnPlantName.TabIndex = 74;
            this.btnPlantName.Text = "&Plant Name";
            // 
            // txtBarCode
            // 
            this.txtBarCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBarCode.Location = new System.Drawing.Point(126, 163);
            this.txtBarCode.MaxLength = 12;
            this.txtBarCode.Name = "txtBarCode";
            this.txtBarCode.Size = new System.Drawing.Size(96, 20);
            this.txtBarCode.TabIndex = 72;
            this.txtBarCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtBarCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarCode_KeyDown);
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel4.Location = new System.Drawing.Point(38, 164);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(82, 15);
            this.customLabel4.TabIndex = 71;
            this.customLabel4.Text = "Cart Identifier:";
            // 
            // txtHangerBarcodeValue
            // 
            this.txtHangerBarcodeValue.BackColor = System.Drawing.SystemColors.Window;
            this.txtHangerBarcodeValue.Enabled = false;
            this.txtHangerBarcodeValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtHangerBarcodeValue.Location = new System.Drawing.Point(303, 209);
            this.txtHangerBarcodeValue.Margin = new System.Windows.Forms.Padding(0);
            this.txtHangerBarcodeValue.MaxLength = 5;
            this.txtHangerBarcodeValue.Name = "txtHangerBarcodeValue";
            this.txtHangerBarcodeValue.Size = new System.Drawing.Size(18, 21);
            this.txtHangerBarcodeValue.TabIndex = 70;
            this.txtHangerBarcodeValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtHangerBarcodeValue.Visible = false;
            this.txtHangerBarcodeValue.TextChanged += new System.EventHandler(this.txtBarcodeValue_TextChanged);
            this.txtHangerBarcodeValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcodeValue_KeyDown);
            this.txtHangerBarcodeValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBarcodeValue_KeyPress);
            this.txtHangerBarcodeValue.Leave += new System.EventHandler(this.txtHangerBarcodeValue_Leave);
            // 
            // lblBarcodeAssetTag
            // 
            this.lblBarcodeAssetTag.AutoSize = true;
            this.lblBarcodeAssetTag.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBarcodeAssetTag.Location = new System.Drawing.Point(200, 209);
            this.lblBarcodeAssetTag.Name = "lblBarcodeAssetTag";
            this.lblBarcodeAssetTag.Size = new System.Drawing.Size(106, 15);
            this.lblBarcodeAssetTag.TabIndex = 69;
            this.lblBarcodeAssetTag.Text = "Hanger Barcode : ";
            this.lblBarcodeAssetTag.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblOtherItemDetails);
            this.groupBox1.Controls.Add(this.customLabel1);
            this.groupBox1.Controls.Add(this.lblTimeoutCountertext);
            this.groupBox1.Controls.Add(this.CboTruck);
            this.groupBox1.Controls.Add(this.LblTruckNumber);
            this.groupBox1.Controls.Add(this.lblCartsLeftBehind);
            this.groupBox1.Controls.Add(this.txtCartsLeftBehind);
            this.groupBox1.Controls.Add(this.txtISNumber);
            this.groupBox1.Controls.Add(this.lblIncomingSoilNumber);
            this.groupBox1.Controls.Add(this.dtpPickupDate);
            this.groupBox1.Controls.Add(this.lblDate);
            this.groupBox1.Controls.Add(this.cboWeighmaster);
            this.groupBox1.Controls.Add(this.lblWeighmaster);
            this.groupBox1.Controls.Add(this.cboDriver);
            this.groupBox1.Controls.Add(this.lblDriver);
            this.groupBox1.Controls.Add(this.cboPickupTimeHrs);
            this.groupBox1.Controls.Add(this.cboPickupTimeMins);
            this.groupBox1.Controls.Add(this.lblPickupTime);
            this.groupBox1.Controls.Add(this.cboPickupTimeAmPm);
            this.groupBox1.Location = new System.Drawing.Point(10, 253);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(507, 229);
            this.groupBox1.TabIndex = 66;
            this.groupBox1.TabStop = false;
            // 
            // lblOtherItemDetails
            // 
            this.lblOtherItemDetails.AutoSize = true;
            this.lblOtherItemDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOtherItemDetails.ForeColor = System.Drawing.Color.Red;
            this.lblOtherItemDetails.Location = new System.Drawing.Point(310, 206);
            this.lblOtherItemDetails.Name = "lblOtherItemDetails";
            this.lblOtherItemDetails.Size = new System.Drawing.Size(0, 13);
            this.lblOtherItemDetails.TabIndex = 70;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.Location = new System.Drawing.Point(323, 33);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(174, 18);
            this.customLabel1.TabIndex = 22;
            this.customLabel1.Text = "Pick-up Completed in:";
            // 
            // lblTimeoutCountertext
            // 
            this.lblTimeoutCountertext.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeoutCountertext.ForeColor = System.Drawing.Color.Lime;
            this.lblTimeoutCountertext.Location = new System.Drawing.Point(368, 63);
            this.lblTimeoutCountertext.Name = "lblTimeoutCountertext";
            this.lblTimeoutCountertext.Size = new System.Drawing.Size(120, 46);
            this.lblTimeoutCountertext.TabIndex = 21;
            this.lblTimeoutCountertext.Text = "5:00";
            this.lblTimeoutCountertext.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // CboTruck
            // 
            this.CboTruck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboTruck.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.CboTruck.FormattingEnabled = true;
            this.CboTruck.Location = new System.Drawing.Point(190, 179);
            this.CboTruck.Name = "CboTruck";
            this.CboTruck.Size = new System.Drawing.Size(193, 23);
            this.CboTruck.TabIndex = 20;
            this.CboTruck.SelectedIndexChanged += new System.EventHandler(this.customComboBox1_SelectedIndexChanged);
            // 
            // LblTruckNumber
            // 
            this.LblTruckNumber.AutoSize = true;
            this.LblTruckNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.LblTruckNumber.Location = new System.Drawing.Point(128, 181);
            this.LblTruckNumber.Name = "LblTruckNumber";
            this.LblTruckNumber.Size = new System.Drawing.Size(53, 15);
            this.LblTruckNumber.TabIndex = 19;
            this.LblTruckNumber.Text = "Truck # :";
            // 
            // lblCartsLeftBehind
            // 
            this.lblCartsLeftBehind.AutoSize = true;
            this.lblCartsLeftBehind.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartsLeftBehind.Location = new System.Drawing.Point(70, 207);
            this.lblCartsLeftBehind.Name = "lblCartsLeftBehind";
            this.lblCartsLeftBehind.Size = new System.Drawing.Size(109, 15);
            this.lblCartsLeftBehind.TabIndex = 16;
            this.lblCartsLeftBehind.Text = "Carts Left Behind  :";
            this.lblCartsLeftBehind.Visible = false;
            // 
            // txtCartsLeftBehind
            // 
            this.txtCartsLeftBehind.Location = new System.Drawing.Point(193, 204);
            this.txtCartsLeftBehind.MaxLength = 3;
            this.txtCartsLeftBehind.Name = "txtCartsLeftBehind";
            this.txtCartsLeftBehind.Size = new System.Drawing.Size(45, 20);
            this.txtCartsLeftBehind.TabIndex = 18;
            this.txtCartsLeftBehind.Text = "0";
            this.txtCartsLeftBehind.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCartsLeftBehind.Visible = false;
            // 
            // txtISNumber
            // 
            this.txtISNumber.Enabled = false;
            this.txtISNumber.Location = new System.Drawing.Point(190, 34);
            this.txtISNumber.Name = "txtISNumber";
            this.txtISNumber.Size = new System.Drawing.Size(108, 20);
            this.txtISNumber.TabIndex = 2;
            this.txtISNumber.TabStop = false;
            this.txtISNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblIncomingSoilNumber
            // 
            this.lblIncomingSoilNumber.AutoSize = true;
            this.lblIncomingSoilNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblIncomingSoilNumber.Location = new System.Drawing.Point(112, 35);
            this.lblIncomingSoilNumber.Name = "lblIncomingSoilNumber";
            this.lblIncomingSoilNumber.Size = new System.Drawing.Size(64, 15);
            this.lblIncomingSoilNumber.TabIndex = 1;
            this.lblIncomingSoilNumber.Text = "Pick-up # :";
            // 
            // dtpPickupDate
            // 
            this.dtpPickupDate.CustomFormat = "MM/dd/yyyy";
            this.dtpPickupDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpPickupDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPickupDate.Location = new System.Drawing.Point(190, 62);
            this.dtpPickupDate.Name = "dtpPickupDate";
            this.dtpPickupDate.Size = new System.Drawing.Size(92, 21);
            this.dtpPickupDate.TabIndex = 4;
            this.dtpPickupDate.ValueChanged += new System.EventHandler(this.dtpPickupDate_ValueChanged);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDate.Location = new System.Drawing.Point(93, 64);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(83, 15);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Pick-up Date :";
            // 
            // cboWeighmaster
            // 
            this.cboWeighmaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWeighmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboWeighmaster.FormattingEnabled = true;
            this.cboWeighmaster.Location = new System.Drawing.Point(190, 120);
            this.cboWeighmaster.Name = "cboWeighmaster";
            this.cboWeighmaster.Size = new System.Drawing.Size(193, 23);
            this.cboWeighmaster.TabIndex = 13;
            this.cboWeighmaster.SelectionChangeCommitted += new System.EventHandler(this.cboWeighmaster_SelectionChangeCommitted);
            // 
            // lblWeighmaster
            // 
            this.lblWeighmaster.AutoSize = true;
            this.lblWeighmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeighmaster.Location = new System.Drawing.Point(90, 124);
            this.lblWeighmaster.Name = "lblWeighmaster";
            this.lblWeighmaster.Size = new System.Drawing.Size(86, 15);
            this.lblWeighmaster.TabIndex = 12;
            this.lblWeighmaster.Text = "Weighmaster :";
            // 
            // cboDriver
            // 
            this.cboDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDriver.FormattingEnabled = true;
            this.cboDriver.Location = new System.Drawing.Point(190, 149);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new System.Drawing.Size(193, 23);
            this.cboDriver.TabIndex = 15;
            this.cboDriver.SelectionChangeCommitted += new System.EventHandler(this.cboDriver_SelectionChangeCommitted);
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(131, 153);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(45, 15);
            this.lblDriver.TabIndex = 14;
            this.lblDriver.Text = "Driver :";
            // 
            // cboPickupTimeHrs
            // 
            this.cboPickupTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPickupTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPickupTimeHrs.FormattingEnabled = true;
            this.cboPickupTimeHrs.Items.AddRange(new object[] {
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
            this.cboPickupTimeHrs.Location = new System.Drawing.Point(190, 91);
            this.cboPickupTimeHrs.Name = "cboPickupTimeHrs";
            this.cboPickupTimeHrs.Size = new System.Drawing.Size(45, 23);
            this.cboPickupTimeHrs.TabIndex = 9;
            this.cboPickupTimeHrs.SelectionChangeCommitted += new System.EventHandler(this.cboPickupTimeHrs_SelectionChangeCommitted);
            // 
            // cboPickupTimeMins
            // 
            this.cboPickupTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPickupTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPickupTimeMins.FormattingEnabled = true;
            this.cboPickupTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboPickupTimeMins.Location = new System.Drawing.Point(241, 91);
            this.cboPickupTimeMins.Name = "cboPickupTimeMins";
            this.cboPickupTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboPickupTimeMins.TabIndex = 10;
            this.cboPickupTimeMins.SelectedIndexChanged += new System.EventHandler(this.cboPickupTimeMins_SelectedIndexChanged);
            // 
            // lblPickupTime
            // 
            this.lblPickupTime.AutoSize = true;
            this.lblPickupTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickupTime.Location = new System.Drawing.Point(29, 95);
            this.lblPickupTime.Name = "lblPickupTime";
            this.lblPickupTime.Size = new System.Drawing.Size(147, 15);
            this.lblPickupTime.TabIndex = 7;
            this.lblPickupTime.Text = "Scheduled Pick-up Time :";
            // 
            // cboPickupTimeAmPm
            // 
            this.cboPickupTimeAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPickupTimeAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPickupTimeAmPm.FormattingEnabled = true;
            this.cboPickupTimeAmPm.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cboPickupTimeAmPm.Location = new System.Drawing.Point(292, 91);
            this.cboPickupTimeAmPm.Name = "cboPickupTimeAmPm";
            this.cboPickupTimeAmPm.Size = new System.Drawing.Size(45, 23);
            this.cboPickupTimeAmPm.TabIndex = 11;
            this.cboPickupTimeAmPm.Visible = false;
            // 
            // btnSelectLinenType
            // 
            this.btnSelectLinenType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectLinenType.Location = new System.Drawing.Point(21, 39);
            this.btnSelectLinenType.Name = "btnSelectLinenType";
            this.btnSelectLinenType.Size = new System.Drawing.Size(325, 25);
            this.btnSelectLinenType.TabIndex = 65;
            this.btnSelectLinenType.Text = "&Circulating";
            this.btnSelectLinenType.Click += new System.EventHandler(this.btnSelectLinenType_Click);
            // 
            // btnSelectCustomerDivision
            // 
            this.btnSelectCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomerDivision.Location = new System.Drawing.Point(21, 100);
            this.btnSelectCustomerDivision.Name = "btnSelectCustomerDivision";
            this.btnSelectCustomerDivision.Size = new System.Drawing.Size(325, 25);
            this.btnSelectCustomerDivision.TabIndex = 1;
            this.btnSelectCustomerDivision.Text = "Select &Cost Center";
            this.btnSelectCustomerDivision.Click += new System.EventHandler(this.btnSelectCustomerDivision_Click);
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(51, 136);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(51, 15);
            this.customLabel3.TabIndex = 2;
            this.customLabel3.Text = "Cart ID#";
            // 
            // lblRFIDCode1
            // 
            this.lblRFIDCode1.AutoSize = true;
            this.lblRFIDCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRFIDCode1.Location = new System.Drawing.Point(228, 129);
            this.lblRFIDCode1.Name = "lblRFIDCode1";
            this.lblRFIDCode1.Size = new System.Drawing.Size(142, 29);
            this.lblRFIDCode1.TabIndex = 5;
            this.lblRFIDCode1.Text = "RFID Code";
            // 
            // btnSelectCustomer
            // 
            this.btnSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomer.Location = new System.Drawing.Point(21, 70);
            this.btnSelectCustomer.Name = "btnSelectCustomer";
            this.btnSelectCustomer.Size = new System.Drawing.Size(325, 25);
            this.btnSelectCustomer.TabIndex = 0;
            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomer.Click += new System.EventHandler(this.btnSelectCustomer_Click);
            // 
            // lblHangerbarLine
            // 
            this.lblHangerbarLine.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblHangerbarLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHangerbarLine.Location = new System.Drawing.Point(412, 58);
            this.lblHangerbarLine.Name = "lblHangerbarLine";
            this.lblHangerbarLine.Size = new System.Drawing.Size(100, 3);
            this.lblHangerbarLine.TabIndex = 12;
            this.lblHangerbarLine.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCartID
            // 
            this.lblCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartID.Location = new System.Drawing.Point(413, 72);
            this.lblCartID.Name = "lblCartID";
            this.lblCartID.Size = new System.Drawing.Size(47, 15);
            this.lblCartID.TabIndex = 13;
            this.lblCartID.Text = "<0>";
            this.lblCartID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTareNumber
            // 
            this.lblTareNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareNumber.Location = new System.Drawing.Point(110, 216);
            this.lblTareNumber.Name = "lblTareNumber";
            this.lblTareNumber.Size = new System.Drawing.Size(73, 15);
            this.lblTareNumber.TabIndex = 9;
            this.lblTareNumber.Text = "0";
            this.lblTareNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTare
            // 
            this.lblTare.AutoSize = true;
            this.lblTare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTare.Location = new System.Drawing.Point(63, 216);
            this.lblTare.Name = "lblTare";
            this.lblTare.Size = new System.Drawing.Size(35, 15);
            this.lblTare.TabIndex = 8;
            this.lblTare.Text = "Tare:";
            // 
            // shpWheelTwo
            // 
            this.shpWheelTwo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shpWheelTwo.Location = new System.Drawing.Point(464, 193);
            this.shpWheelTwo.Name = "shpWheelTwo";
            this.shpWheelTwo.Size = new System.Drawing.Size(35, 26);
            this.shpWheelTwo.TabIndex = 17;
            this.shpWheelTwo.Text = "O";
            this.shpWheelTwo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // shpWheelOne
            // 
            this.shpWheelOne.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shpWheelOne.Location = new System.Drawing.Point(425, 193);
            this.shpWheelOne.Name = "shpWheelOne";
            this.shpWheelOne.Size = new System.Drawing.Size(35, 26);
            this.shpWheelOne.TabIndex = 16;
            this.shpWheelOne.Text = "O";
            this.shpWheelOne.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTareWt
            // 
            this.lblTareWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareWt.Location = new System.Drawing.Point(464, 72);
            this.lblTareWt.Name = "lblTareWt";
            this.lblTareWt.Size = new System.Drawing.Size(47, 15);
            this.lblTareWt.TabIndex = 14;
            this.lblTareWt.Text = "<0>";
            this.lblTareWt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCartColor
            // 
            this.lblCartColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartColor.Location = new System.Drawing.Point(412, 68);
            this.lblCartColor.Name = "lblCartColor";
            this.lblCartColor.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCartColor.Size = new System.Drawing.Size(100, 125);
            this.lblCartColor.TabIndex = 15;
            this.lblCartColor.Text = "<>";
            this.lblCartColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtCartID
            // 
            this.txtCartID.Location = new System.Drawing.Point(126, 133);
            this.txtCartID.MaxLength = 4;
            this.txtCartID.Name = "txtCartID";
            this.txtCartID.Size = new System.Drawing.Size(96, 20);
            this.txtCartID.TabIndex = 4;
            this.txtCartID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCartID.TextChanged += new System.EventHandler(this.txtCartID_TextChanged);
            this.txtCartID.Enter += new System.EventHandler(this.txtCartID_Enter);
            this.txtCartID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCartID_KeyDown);
            this.txtCartID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCartID_KeyPress);
            this.txtCartID.Leave += new System.EventHandler(this.txtCartID_Leave);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(107, 133);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 3;
            this.customLabel2.Text = "*";
            // 
            // lblNetNumber
            // 
            this.lblNetNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNetNumber.Location = new System.Drawing.Point(110, 239);
            this.lblNetNumber.Name = "lblNetNumber";
            this.lblNetNumber.Size = new System.Drawing.Size(73, 15);
            this.lblNetNumber.TabIndex = 11;
            this.lblNetNumber.Text = "0";
            this.lblNetNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGrossNumber
            // 
            this.lblGrossNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGrossNumber.Location = new System.Drawing.Point(110, 192);
            this.lblGrossNumber.Name = "lblGrossNumber";
            this.lblGrossNumber.Size = new System.Drawing.Size(73, 15);
            this.lblGrossNumber.TabIndex = 7;
            this.lblGrossNumber.Text = "0";
            this.lblGrossNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNet
            // 
            this.lblNet.AutoSize = true;
            this.lblNet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNet.Location = new System.Drawing.Point(69, 239);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(29, 15);
            this.lblNet.TabIndex = 10;
            this.lblNet.Text = "Net:";
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGross.Location = new System.Drawing.Point(56, 192);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(42, 15);
            this.lblGross.TabIndex = 6;
            this.lblGross.Text = "Gross:";
            // 
            // timerSREntryTimeout
            // 
            this.timerSREntryTimeout.Interval = 1000;
            this.timerSREntryTimeout.Tick += new System.EventHandler(this.timerSREntryTimeout_Tick);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.SystemColors.Control;
            this.btnPause.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.ForeColor = System.Drawing.Color.IndianRed;
            this.btnPause.Location = new System.Drawing.Point(443, 18);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(88, 52);
            this.btnPause.TabIndex = 4;
            this.btnPause.Text = "II &Pause";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Visible = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.IndianRed;
            this.lblHeading.Location = new System.Drawing.Point(41, 15);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(341, 55);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Soil Receiving";
            // 
            // SoilInProcessCartsNewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1203, 632);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.grpPendingTemp);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCarts);
            this.Controls.Add(this.lblHeading);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SoilInProcessCartsNewForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soil Receiving Process Carts [Create]";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SoilInProcessCartsForm_FormClosing);
            this.Load += new System.EventHandler(this.SoilInProcessCartsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SoilInProcessCartsForm_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SoilInProcessCartsNewForm_KeyPress);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.SoilInProcessCartsNewForm_MouseClick);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.SoilInProcessCartsNewForm_MouseMove);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpPendingTemp.ResumeLayout(false);
            this.grpPending.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingPickupCarts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.grpCarts.ResumeLayout(false);
            this.grpCarts.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomLabel customLabel3;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomButton btnPause;
        private System.Windows.Forms.GroupBox grpPendingTemp;
        private CustomControls.CustomDataGridView dgvPending;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnManualWtEntry;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnScale;
        private CustomControls.CustomButton btnNextCart;
        private System.Windows.Forms.GroupBox grpCarts;
        private CustomControls.CustomLabel lblRFIDCode1;
        private CustomControls.CustomLabel lblHangerbarLine;
        private CustomControls.CustomLabel lblCartID;
        private CustomControls.CustomLabel lblTareNumber;
        private CustomControls.CustomLabel lblTare;
        private CustomControls.CustomLabel shpWheelTwo;
        private CustomControls.CustomLabel shpWheelOne;
        private CustomControls.CustomLabel lblTareWt;
        private CustomControls.CustomLabel lblCartColor;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtCartID;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel lblNetNumber;
        private CustomControls.CustomLabel lblGrossNumber;
        private CustomControls.CustomLabel lblNet;
        private CustomControls.CustomLabel lblGross;
        private CustomControls.CustomLabel lblHeading;
        private System.Windows.Forms.Timer timerBlinkingText;
        private CustomControls.CustomButton btnProcessSoilIn;
        private CustomControls.CustomButton btnSelectCustomerDivision;
        private CustomControls.CustomButton btnSelectCustomer;
        private CustomControls.CustomButton btnChangeDivision;
        private CustomControls.CustomButton btnSelectLinenType;
        private CustomControls.CustomButton btnDiagnosticTool;
        private CustomControls.CustomButton btnPrintISCCT;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomLabel lblCartsLeftBehind;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtCartsLeftBehind;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtISNumber;
        private CustomControls.CustomLabel lblIncomingSoilNumber;
        private CustomControls.CustomDateTimePicker dtpPickupDate;
        private CustomControls.CustomLabel lblDate;
        private CustomControls.CustomComboBox cboWeighmaster;
        private CustomControls.CustomLabel lblWeighmaster;
        private CustomControls.CustomComboBox cboDriver;
        private CustomControls.CustomLabel lblDriver;
        private CustomControls.CustomComboBox cboPickupTimeHrs;
        private CustomControls.CustomComboBox cboPickupTimeMins;
        private CustomControls.CustomLabel lblPickupTime;
        private CustomControls.CustomComboBox cboPickupTimeAmPm;
        private System.Windows.Forms.GroupBox grpPending;
        private CustomControls.CustomDataGridView dgvPendingPickupCarts;
        private CustomControls.CustomButton btnSoilInComplete;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelectCart;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private CustomControls.CustomLabel customLabel4;
        private System.Windows.Forms.TextBox txtBarCode;
        private CustomControls.CustomButton btnEmptyCart;
        private CustomControls.CustomButton btnPlantName;
        private CustomControls.CustomComboBox CboTruck;
        private CustomControls.CustomLabel LblTruckNumber;
        private CustomControls.CustomLabel lblTimeoutCountertext;
        private System.Windows.Forms.Timer timerSREntryTimeout;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.CheckBox chkHangerBar;
        private CustomControls.CustomTextbox txtHangerBarcodeValue;
        private CustomControls.CustomLabel lblBarcodeAssetTag;
        private System.Windows.Forms.CheckBox chkHangerBarcodeNew;
        private CustomControls.CustomLabel lblHangerWeight;
        private CustomControls.CustomLabel lblHangerBarWeight;
        private CustomControls.CustomButton btnReprintLastCCT;
        private CustomControls.CustomButton btnOtherItems;
        private CustomControls.CustomLabel lblOtherItemDetails;
        private CustomControls.CustomButton btnAddHangerBars;
    }
}