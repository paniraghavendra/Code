namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanNewWithLinenTypeForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OutgoingCleanNewWithLinenTypeForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnManualWtEntry = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnNextCart = new CustomControls.CustomButton(this.components);
            this.btnScale = new CustomControls.CustomButton(this.components);
            this.btnNextItem = new CustomControls.CustomButton(this.components);
            this.btnNoCart = new CustomControls.CustomButton(this.components);
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.dgvItemsList = new CustomControls.CustomDataGridView(this.components);
            this.Item = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PercentageCalculation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsSingleItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcessCharge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCalculated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NetWeight1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CalculatedWt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Percentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDelete = new System.Windows.Forms.DataGridViewImageColumn();
            this.ItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AvgClPcWeight1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BillMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Scaled = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Wt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NetWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpCarts = new System.Windows.Forms.GroupBox();
            this.btnSelectLinenType = new CustomControls.CustomButton(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.lblRFIDCode1 = new CustomControls.CustomLabel(this.components);
            this.chkFinalCart = new CustomControls.CustomCheckBox(this.components);
            this.lblReadWeight = new CustomControls.CustomLabel(this.components);
            this.btnEditCart = new CustomControls.CustomButton(this.components);
            this.lblHangerbarLine = new CustomControls.CustomLabel(this.components);
            this.lblTareNumber = new CustomControls.CustomLabel(this.components);
            this.lblTare = new CustomControls.CustomLabel(this.components);
            this.lblCartID = new CustomControls.CustomLabel(this.components);
            this.shpWheelTwo = new CustomControls.CustomLabel(this.components);
            this.shpWheelOne = new CustomControls.CustomLabel(this.components);
            this.lblTareWt = new CustomControls.CustomLabel(this.components);
            this.lblCartColor = new CustomControls.CustomLabel(this.components);
            this.btnSelectCustomerDivision = new CustomControls.CustomButton(this.components);
            this.btnSelectCustomer = new CustomControls.CustomButton(this.components);
            this.txtCartID = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.btnSelectCartID = new CustomControls.CustomButton(this.components);
            this.lblNetNumber = new CustomControls.CustomLabel(this.components);
            this.lblGrossNumber = new CustomControls.CustomLabel(this.components);
            this.lblNet = new CustomControls.CustomLabel(this.components);
            this.lblGross = new CustomControls.CustomLabel(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpPending = new System.Windows.Forms.GroupBox();
            this.btnPrintTicket = new CustomControls.CustomButton(this.components);
            this.btnEditCartContents = new CustomControls.CustomButton(this.components);
            this.btnRefresh = new CustomControls.CustomButton(this.components);
            this.btnCreateDM = new CustomControls.CustomButton(this.components);
            this.dgvPendingManifest = new CustomControls.CustomDataGridView(this.components);
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.lblHeading = new CustomControls.CustomLabel(this.components);
            this.timerApplicationTimeOut = new System.Windows.Forms.Timer(this.components);
            this.btnPause = new CustomControls.CustomButton(this.components);
            this.timerBlinkingText = new System.Windows.Forms.Timer(this.components);
            this.grpButtons.SuspendLayout();
            this.grpItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsList)).BeginInit();
            this.grpCarts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpPending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingManifest)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnManualWtEntry);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnNextCart);
            this.grpButtons.Controls.Add(this.btnScale);
            this.grpButtons.Controls.Add(this.btnNextItem);
            this.grpButtons.Location = new System.Drawing.Point(8, 566);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(588, 58);
            this.grpButtons.TabIndex = 3;
            this.grpButtons.TabStop = false;
            // 
            // btnManualWtEntry
            // 
            this.btnManualWtEntry.BackColor = System.Drawing.Color.LightCoral;
            this.btnManualWtEntry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManualWtEntry.Location = new System.Drawing.Point(27, 20);
            this.btnManualWtEntry.Name = "btnManualWtEntry";
            this.btnManualWtEntry.Size = new System.Drawing.Size(133, 29);
            this.btnManualWtEntry.TabIndex = 6;
            this.btnManualWtEntry.Text = "&Manual Wt. Entry";
            this.btnManualWtEntry.UseVisualStyleBackColor = false;
            this.btnManualWtEntry.EnabledChanged += new System.EventHandler(this.btnManualWtEntry_EnabledChanged);
            this.btnManualWtEntry.Click += new System.EventHandler(this.btnManualWtEntry_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkOrange;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(485, 20);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(71, 29);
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
            this.btnClose.Location = new System.Drawing.Point(413, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(67, 29);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.EnabledChanged += new System.EventHandler(this.btnClose_EnabledChanged);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnNextCart
            // 
            this.btnNextCart.BackColor = System.Drawing.Color.Lime;
            this.btnNextCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextCart.Location = new System.Drawing.Point(326, 20);
            this.btnNextCart.Name = "btnNextCart";
            this.btnNextCart.Size = new System.Drawing.Size(82, 29);
            this.btnNextCart.TabIndex = 2;
            this.btnNextCart.Text = "Ne&xt Cart";
            this.btnNextCart.UseVisualStyleBackColor = false;
            this.btnNextCart.EnabledChanged += new System.EventHandler(this.btnNextCart_EnabledChanged);
            this.btnNextCart.Click += new System.EventHandler(this.btnNextCart_Click);
            // 
            // btnScale
            // 
            this.btnScale.BackColor = System.Drawing.Color.Aqua;
            this.btnScale.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnScale.Location = new System.Drawing.Point(165, 20);
            this.btnScale.Name = "btnScale";
            this.btnScale.Size = new System.Drawing.Size(69, 29);
            this.btnScale.TabIndex = 0;
            this.btnScale.Text = "Sc&ale";
            this.btnScale.UseVisualStyleBackColor = false;
            this.btnScale.Visible = false;
            this.btnScale.EnabledChanged += new System.EventHandler(this.btnScale_EnabledChanged);
            this.btnScale.Click += new System.EventHandler(this.btnScale_Click);
            // 
            // btnNextItem
            // 
            this.btnNextItem.BackColor = System.Drawing.Color.Yellow;
            this.btnNextItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextItem.Location = new System.Drawing.Point(239, 20);
            this.btnNextItem.Name = "btnNextItem";
            this.btnNextItem.Size = new System.Drawing.Size(82, 29);
            this.btnNextItem.TabIndex = 1;
            this.btnNextItem.Text = "&Next Item";
            this.btnNextItem.UseVisualStyleBackColor = false;
            this.btnNextItem.EnabledChanged += new System.EventHandler(this.btnNextItem_EnabledChanged);
            this.btnNextItem.Click += new System.EventHandler(this.btnNextItem_Click);
            // 
            // btnNoCart
            // 
            this.btnNoCart.BackColor = System.Drawing.Color.Purple;
            this.btnNoCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNoCart.ForeColor = System.Drawing.Color.White;
            this.btnNoCart.Location = new System.Drawing.Point(233, 114);
            this.btnNoCart.Name = "btnNoCart";
            this.btnNoCart.Size = new System.Drawing.Size(82, 29);
            this.btnNoCart.TabIndex = 7;
            this.btnNoCart.Text = "N&o Cart";
            this.btnNoCart.UseVisualStyleBackColor = false;
            this.btnNoCart.EnabledChanged += new System.EventHandler(this.btnNoCart_EnabledChanged);
            this.btnNoCart.Click += new System.EventHandler(this.btnNoCart_Click);
            // 
            // grpItems
            // 
            this.grpItems.Controls.Add(this.customLabel1);
            this.grpItems.Controls.Add(this.dgvItemsList);
            this.grpItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItems.Location = new System.Drawing.Point(8, 289);
            this.grpItems.Name = "grpItems";
            this.grpItems.Size = new System.Drawing.Size(588, 278);
            this.grpItems.TabIndex = 2;
            this.grpItems.TabStop = false;
            this.grpItems.Text = "Cart Contents";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(2, 27);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 0;
            this.customLabel1.Text = "*";
            // 
            // dgvItemsList
            // 
            this.dgvItemsList.AllowUserToAddRows = false;
            this.dgvItemsList.AllowUserToDeleteRows = false;
            this.dgvItemsList.AllowUserToResizeRows = false;
            this.dgvItemsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemsList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Item,
            this.PercentageCalculation,
            this.IsSingleItem,
            this.ProcessCharge,
            this.Qty,
            this.txtCalculated,
            this.NetWeight1,
            this.CalculatedWt,
            this.Percentage,
            this.btnDelete,
            this.ItemID,
            this.AvgClPcWeight1,
            this.BillMethod,
            this.Scaled,
            this.Wt});
            this.dgvItemsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvItemsList.Location = new System.Drawing.Point(16, 27);
            this.dgvItemsList.MultiSelect = false;
            this.dgvItemsList.Name = "dgvItemsList";
            this.dgvItemsList.ReadOnly = true;
            this.dgvItemsList.RowHeadersVisible = false;
            this.dgvItemsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItemsList.Size = new System.Drawing.Size(553, 235);
            this.dgvItemsList.TabIndex = 1;
            this.dgvItemsList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItemsList_CellContentClick);
            // 
            // Item
            // 
            this.Item.HeaderText = "Item";
            this.Item.Name = "Item";
            this.Item.ReadOnly = true;
            this.Item.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Item.Width = 165;
            // 
            // PercentageCalculation
            // 
            this.PercentageCalculation.HeaderText = "PercentageCalculation";
            this.PercentageCalculation.Name = "PercentageCalculation";
            this.PercentageCalculation.ReadOnly = true;
            this.PercentageCalculation.Visible = false;
            // 
            // IsSingleItem
            // 
            this.IsSingleItem.HeaderText = "IsSingleItem";
            this.IsSingleItem.Name = "IsSingleItem";
            this.IsSingleItem.ReadOnly = true;
            this.IsSingleItem.Visible = false;
            // 
            // ProcessCharge
            // 
            this.ProcessCharge.HeaderText = "ProcessCharge";
            this.ProcessCharge.Name = "ProcessCharge";
            this.ProcessCharge.ReadOnly = true;
            this.ProcessCharge.Visible = false;
            // 
            // Qty
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Qty.DefaultCellStyle = dataGridViewCellStyle8;
            this.Qty.HeaderText = "Quantity";
            this.Qty.Name = "Qty";
            this.Qty.ReadOnly = true;
            this.Qty.Width = 80;
            // 
            // txtCalculated
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.txtCalculated.DefaultCellStyle = dataGridViewCellStyle9;
            this.txtCalculated.HeaderText = "";
            this.txtCalculated.Name = "txtCalculated";
            this.txtCalculated.ReadOnly = true;
            this.txtCalculated.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.txtCalculated.Width = 25;
            // 
            // NetWeight1
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.NetWeight1.DefaultCellStyle = dataGridViewCellStyle10;
            this.NetWeight1.HeaderText = "Net Wt";
            this.NetWeight1.Name = "NetWeight1";
            this.NetWeight1.ReadOnly = true;
            this.NetWeight1.Width = 80;
            // 
            // CalculatedWt
            // 
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.CalculatedWt.DefaultCellStyle = dataGridViewCellStyle11;
            this.CalculatedWt.HeaderText = "Calculated Net Wt";
            this.CalculatedWt.Name = "CalculatedWt";
            this.CalculatedWt.ReadOnly = true;
            // 
            // Percentage
            // 
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Percentage.DefaultCellStyle = dataGridViewCellStyle12;
            this.Percentage.HeaderText = "Percent Difference";
            this.Percentage.Name = "Percentage";
            this.Percentage.ReadOnly = true;
            // 
            // btnDelete
            // 
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.NullValue = ((object)(resources.GetObject("dataGridViewCellStyle13.NullValue")));
            dataGridViewCellStyle13.Padding = new System.Windows.Forms.Padding(3);
            this.btnDelete.DefaultCellStyle = dataGridViewCellStyle13;
            this.btnDelete.HeaderText = "";
            this.btnDelete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.ReadOnly = true;
            this.btnDelete.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.btnDelete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.btnDelete.Width = 35;
            // 
            // ItemID
            // 
            this.ItemID.HeaderText = "ID";
            this.ItemID.Name = "ItemID";
            this.ItemID.ReadOnly = true;
            this.ItemID.Visible = false;
            // 
            // AvgClPcWeight1
            // 
            this.AvgClPcWeight1.HeaderText = "AvgClPcWeight1";
            this.AvgClPcWeight1.Name = "AvgClPcWeight1";
            this.AvgClPcWeight1.ReadOnly = true;
            this.AvgClPcWeight1.Visible = false;
            // 
            // BillMethod
            // 
            this.BillMethod.HeaderText = "Billing Method";
            this.BillMethod.Name = "BillMethod";
            this.BillMethod.ReadOnly = true;
            this.BillMethod.Visible = false;
            // 
            // Scaled
            // 
            this.Scaled.HeaderText = "Scaled";
            this.Scaled.Name = "Scaled";
            this.Scaled.ReadOnly = true;
            this.Scaled.Visible = false;
            // 
            // Wt
            // 
            this.Wt.HeaderText = "Wt";
            this.Wt.Name = "Wt";
            this.Wt.ReadOnly = true;
            this.Wt.Visible = false;
            // 
            // NetWeight
            // 
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle14.Format = "0";
            dataGridViewCellStyle14.NullValue = "0";
            this.NetWeight.DefaultCellStyle = dataGridViewCellStyle14;
            this.NetWeight.HeaderText = "Net Wt.";
            this.NetWeight.Name = "NetWeight";
            this.NetWeight.ReadOnly = true;
            // 
            // grpCarts
            // 
            this.grpCarts.Controls.Add(this.btnSelectLinenType);
            this.grpCarts.Controls.Add(this.customLabel3);
            this.grpCarts.Controls.Add(this.lblRFIDCode1);
            this.grpCarts.Controls.Add(this.chkFinalCart);
            this.grpCarts.Controls.Add(this.lblReadWeight);
            this.grpCarts.Controls.Add(this.btnEditCart);
            this.grpCarts.Controls.Add(this.lblHangerbarLine);
            this.grpCarts.Controls.Add(this.lblTareNumber);
            this.grpCarts.Controls.Add(this.lblTare);
            this.grpCarts.Controls.Add(this.lblCartID);
            this.grpCarts.Controls.Add(this.shpWheelTwo);
            this.grpCarts.Controls.Add(this.shpWheelOne);
            this.grpCarts.Controls.Add(this.lblTareWt);
            this.grpCarts.Controls.Add(this.lblCartColor);
            this.grpCarts.Controls.Add(this.btnNoCart);
            this.grpCarts.Controls.Add(this.btnSelectCustomerDivision);
            this.grpCarts.Controls.Add(this.btnSelectCustomer);
            this.grpCarts.Controls.Add(this.txtCartID);
            this.grpCarts.Controls.Add(this.customLabel2);
            this.grpCarts.Controls.Add(this.btnSelectCartID);
            this.grpCarts.Controls.Add(this.lblNetNumber);
            this.grpCarts.Controls.Add(this.lblGrossNumber);
            this.grpCarts.Controls.Add(this.lblNet);
            this.grpCarts.Controls.Add(this.lblGross);
            this.grpCarts.Location = new System.Drawing.Point(8, 66);
            this.grpCarts.Name = "grpCarts";
            this.grpCarts.Size = new System.Drawing.Size(588, 225);
            this.grpCarts.TabIndex = 1;
            this.grpCarts.TabStop = false;
            // 
            // btnSelectLinenType
            // 
            this.btnSelectLinenType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectLinenType.Location = new System.Drawing.Point(19, 15);
            this.btnSelectLinenType.Name = "btnSelectLinenType";
            this.btnSelectLinenType.Size = new System.Drawing.Size(296, 25);
            this.btnSelectLinenType.TabIndex = 64;
            this.btnSelectLinenType.Text = "&Regular";
            this.btnSelectLinenType.Click += new System.EventHandler(this.btnSelectLinenType_Click);
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(52, 122);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(47, 15);
            this.customLabel3.TabIndex = 63;
            this.customLabel3.Text = "Cart ID:";
            // 
            // lblRFIDCode1
            // 
            this.lblRFIDCode1.AutoSize = true;
            this.lblRFIDCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRFIDCode1.Location = new System.Drawing.Point(237, 176);
            this.lblRFIDCode1.Name = "lblRFIDCode1";
            this.lblRFIDCode1.Size = new System.Drawing.Size(67, 15);
            this.lblRFIDCode1.TabIndex = 55;
            this.lblRFIDCode1.Text = "RFID Code";
            // 
            // chkFinalCart
            // 
            this.chkFinalCart.AutoSize = true;
            this.chkFinalCart.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkFinalCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkFinalCart.Location = new System.Drawing.Point(237, 197);
            this.chkFinalCart.Name = "chkFinalCart";
            this.chkFinalCart.Size = new System.Drawing.Size(84, 19);
            this.chkFinalCart.TabIndex = 54;
            this.chkFinalCart.Text = "Final Cart :";
            this.chkFinalCart.UseVisualStyleBackColor = true;
            this.chkFinalCart.Visible = false;
            // 
            // lblReadWeight
            // 
            this.lblReadWeight.AutoSize = true;
            this.lblReadWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblReadWeight.Location = new System.Drawing.Point(237, 150);
            this.lblReadWeight.Name = "lblReadWeight";
            this.lblReadWeight.Size = new System.Drawing.Size(28, 15);
            this.lblReadWeight.TabIndex = 52;
            this.lblReadWeight.Text = "<0>";
            this.lblReadWeight.Visible = false;
            // 
            // btnEditCart
            // 
            this.btnEditCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditCart.Location = new System.Drawing.Point(321, 115);
            this.btnEditCart.Name = "btnEditCart";
            this.btnEditCart.Size = new System.Drawing.Size(87, 25);
            this.btnEditCart.TabIndex = 42;
            this.btnEditCart.Text = "&Edit Cart";
            this.btnEditCart.Click += new System.EventHandler(this.btnEditCart_Click);
            // 
            // lblHangerbarLine
            // 
            this.lblHangerbarLine.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblHangerbarLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHangerbarLine.Location = new System.Drawing.Point(469, 50);
            this.lblHangerbarLine.Name = "lblHangerbarLine";
            this.lblHangerbarLine.Size = new System.Drawing.Size(100, 3);
            this.lblHangerbarLine.TabIndex = 39;
            this.lblHangerbarLine.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTareNumber
            // 
            this.lblTareNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareNumber.Location = new System.Drawing.Point(119, 176);
            this.lblTareNumber.Name = "lblTareNumber";
            this.lblTareNumber.Size = new System.Drawing.Size(73, 15);
            this.lblTareNumber.TabIndex = 38;
            this.lblTareNumber.Text = "<0>";
            this.lblTareNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTare
            // 
            this.lblTare.AutoSize = true;
            this.lblTare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTare.Location = new System.Drawing.Point(64, 176);
            this.lblTare.Name = "lblTare";
            this.lblTare.Size = new System.Drawing.Size(35, 15);
            this.lblTare.TabIndex = 37;
            this.lblTare.Text = "Tare:";
            // 
            // lblCartID
            // 
            this.lblCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartID.Location = new System.Drawing.Point(470, 63);
            this.lblCartID.Name = "lblCartID";
            this.lblCartID.Size = new System.Drawing.Size(47, 15);
            this.lblCartID.TabIndex = 36;
            this.lblCartID.Text = "<0>";
            this.lblCartID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // shpWheelTwo
            // 
            this.shpWheelTwo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shpWheelTwo.Location = new System.Drawing.Point(521, 185);
            this.shpWheelTwo.Name = "shpWheelTwo";
            this.shpWheelTwo.Size = new System.Drawing.Size(35, 26);
            this.shpWheelTwo.TabIndex = 35;
            this.shpWheelTwo.Text = "O";
            this.shpWheelTwo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // shpWheelOne
            // 
            this.shpWheelOne.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shpWheelOne.Location = new System.Drawing.Point(482, 185);
            this.shpWheelOne.Name = "shpWheelOne";
            this.shpWheelOne.Size = new System.Drawing.Size(35, 26);
            this.shpWheelOne.TabIndex = 34;
            this.shpWheelOne.Text = "O";
            this.shpWheelOne.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTareWt
            // 
            this.lblTareWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareWt.Location = new System.Drawing.Point(521, 63);
            this.lblTareWt.Name = "lblTareWt";
            this.lblTareWt.Size = new System.Drawing.Size(47, 15);
            this.lblTareWt.TabIndex = 32;
            this.lblTareWt.Text = "<0>";
            this.lblTareWt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCartColor
            // 
            this.lblCartColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartColor.Location = new System.Drawing.Point(469, 60);
            this.lblCartColor.Name = "lblCartColor";
            this.lblCartColor.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCartColor.Size = new System.Drawing.Size(100, 125);
            this.lblCartColor.TabIndex = 33;
            this.lblCartColor.Text = "<>";
            this.lblCartColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSelectCustomerDivision
            // 
            this.btnSelectCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomerDivision.Location = new System.Drawing.Point(19, 79);
            this.btnSelectCustomerDivision.Name = "btnSelectCustomerDivision";
            this.btnSelectCustomerDivision.Size = new System.Drawing.Size(296, 25);
            this.btnSelectCustomerDivision.TabIndex = 1;
            this.btnSelectCustomerDivision.Text = "Select &Customer Division";
            this.btnSelectCustomerDivision.Click += new System.EventHandler(this.btnSelectCustomerDivision_Click);
            // 
            // btnSelectCustomer
            // 
            this.btnSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomer.Location = new System.Drawing.Point(19, 47);
            this.btnSelectCustomer.Name = "btnSelectCustomer";
            this.btnSelectCustomer.Size = new System.Drawing.Size(296, 25);
            this.btnSelectCustomer.TabIndex = 0;
            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomer.Click += new System.EventHandler(this.btnSelectCustomer_Click);
            // 
            // txtCartID
            // 
            this.txtCartID.Location = new System.Drawing.Point(119, 119);
            this.txtCartID.MaxLength = 4;
            this.txtCartID.Name = "txtCartID";
            this.txtCartID.Size = new System.Drawing.Size(108, 20);
            this.txtCartID.TabIndex = 6;
            this.txtCartID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCartID.TextChanged += new System.EventHandler(this.txtCartID_TextChanged);
            this.txtCartID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCartID_KeyDown);
            this.txtCartID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCartID_KeyPress);
            this.txtCartID.Leave += new System.EventHandler(this.txtCartID_Leave);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(101, 119);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 5;
            this.customLabel2.Text = "*";
            // 
            // btnSelectCartID
            // 
            this.btnSelectCartID.BackColor = System.Drawing.Color.Magenta;
            this.btnSelectCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectCartID.Location = new System.Drawing.Point(321, 73);
            this.btnSelectCartID.Name = "btnSelectCartID";
            this.btnSelectCartID.Size = new System.Drawing.Size(78, 36);
            this.btnSelectCartID.TabIndex = 4;
            this.btnSelectCartID.Text = "Cart ID#";
            this.btnSelectCartID.UseVisualStyleBackColor = false;
            this.btnSelectCartID.Visible = false;
            this.btnSelectCartID.EnabledChanged += new System.EventHandler(this.btnSelectCartID_EnabledChanged);
            this.btnSelectCartID.Click += new System.EventHandler(this.btnSelectCartID_Click);
            // 
            // lblNetNumber
            // 
            this.lblNetNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNetNumber.Location = new System.Drawing.Point(119, 201);
            this.lblNetNumber.Name = "lblNetNumber";
            this.lblNetNumber.Size = new System.Drawing.Size(73, 15);
            this.lblNetNumber.TabIndex = 9;
            this.lblNetNumber.Text = "<0>";
            this.lblNetNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGrossNumber
            // 
            this.lblGrossNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGrossNumber.Location = new System.Drawing.Point(119, 151);
            this.lblGrossNumber.Name = "lblGrossNumber";
            this.lblGrossNumber.Size = new System.Drawing.Size(73, 15);
            this.lblGrossNumber.TabIndex = 3;
            this.lblGrossNumber.Text = "<0>";
            this.lblGrossNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNet
            // 
            this.lblNet.AutoSize = true;
            this.lblNet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNet.Location = new System.Drawing.Point(70, 201);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(29, 15);
            this.lblNet.TabIndex = 8;
            this.lblNet.Text = "Net:";
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGross.Location = new System.Drawing.Point(57, 151);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(42, 15);
            this.lblGross.TabIndex = 2;
            this.lblGross.Text = "Gross:";
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // grpPending
            // 
            this.grpPending.Controls.Add(this.btnPrintTicket);
            this.grpPending.Controls.Add(this.btnEditCartContents);
            this.grpPending.Controls.Add(this.btnRefresh);
            this.grpPending.Controls.Add(this.btnCreateDM);
            this.grpPending.Controls.Add(this.dgvPendingManifest);
            this.grpPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPending.Location = new System.Drawing.Point(600, 65);
            this.grpPending.Name = "grpPending";
            this.grpPending.Size = new System.Drawing.Size(517, 558);
            this.grpPending.TabIndex = 4;
            this.grpPending.TabStop = false;
            this.grpPending.Text = "Carts Pending Manifest";
            // 
            // btnPrintTicket
            // 
            this.btnPrintTicket.BackColor = System.Drawing.Color.Chocolate;
            this.btnPrintTicket.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintTicket.Location = new System.Drawing.Point(401, 525);
            this.btnPrintTicket.Name = "btnPrintTicket";
            this.btnPrintTicket.Size = new System.Drawing.Size(94, 29);
            this.btnPrintTicket.TabIndex = 9;
            this.btnPrintTicket.Text = "&Print Ticket";
            this.btnPrintTicket.UseVisualStyleBackColor = false;
            this.btnPrintTicket.Click += new System.EventHandler(this.btnPrintTicket_Click);
            // 
            // btnEditCartContents
            // 
            this.btnEditCartContents.BackColor = System.Drawing.Color.YellowGreen;
            this.btnEditCartContents.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditCartContents.Location = new System.Drawing.Point(266, 525);
            this.btnEditCartContents.Name = "btnEditCartContents";
            this.btnEditCartContents.Size = new System.Drawing.Size(131, 29);
            this.btnEditCartContents.TabIndex = 3;
            this.btnEditCartContents.Text = "Edit Cart Contents";
            this.btnEditCartContents.UseVisualStyleBackColor = false;
            this.btnEditCartContents.EnabledChanged += new System.EventHandler(this.btnEditCartContents_EnabledChanged);
            this.btnEditCartContents.Click += new System.EventHandler(this.btnEditCartContents_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Olive;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(196, 525);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(66, 29);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.EnabledChanged += new System.EventHandler(this.btnRefresh_EnabledChanged);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnCreateDM
            // 
            this.btnCreateDM.BackColor = System.Drawing.Color.SkyBlue;
            this.btnCreateDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateDM.Location = new System.Drawing.Point(21, 525);
            this.btnCreateDM.Name = "btnCreateDM";
            this.btnCreateDM.Size = new System.Drawing.Size(171, 29);
            this.btnCreateDM.TabIndex = 1;
            this.btnCreateDM.Text = "Create Delivery Manifest";
            this.btnCreateDM.UseVisualStyleBackColor = false;
            this.btnCreateDM.EnabledChanged += new System.EventHandler(this.btnCreateDM_EnabledChanged);
            this.btnCreateDM.Click += new System.EventHandler(this.btnCreateDM_Click);
            // 
            // dgvPendingManifest
            // 
            this.dgvPendingManifest.AllowUserToAddRows = false;
            this.dgvPendingManifest.AllowUserToDeleteRows = false;
            this.dgvPendingManifest.AllowUserToResizeRows = false;
            this.dgvPendingManifest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingManifest.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Delete});
            this.dgvPendingManifest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPendingManifest.Location = new System.Drawing.Point(12, 21);
            this.dgvPendingManifest.MultiSelect = false;
            this.dgvPendingManifest.Name = "dgvPendingManifest";
            this.dgvPendingManifest.ReadOnly = true;
            this.dgvPendingManifest.RowHeadersVisible = false;
            this.dgvPendingManifest.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingManifest.Size = new System.Drawing.Size(492, 499);
            this.dgvPendingManifest.TabIndex = 0;
            this.dgvPendingManifest.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPendingManifest_CellClick);
            this.dgvPendingManifest.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPendingManifest_CellDoubleClick);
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
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = System.Drawing.Color.Yellow;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 50F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.Turquoise;
            this.lblHeading.Location = new System.Drawing.Point(238, -8);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(53, 76);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = ".";
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.SystemColors.Control;
            this.btnPause.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.ForeColor = System.Drawing.Color.IndianRed;
            this.btnPause.Location = new System.Drawing.Point(506, 12);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(88, 52);
            this.btnPause.TabIndex = 24;
            this.btnPause.Text = "II &Pause";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // timerBlinkingText
            // 
            this.timerBlinkingText.Interval = 500;
            this.timerBlinkingText.Tick += new System.EventHandler(this.timerBlinkingText_Tick);
            // 
            // OutgoingCleanNewWithLinenTypeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1124, 630);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.grpPending);
            this.Controls.Add(this.grpCarts);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpItems);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OutgoingCleanNewWithLinenTypeForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".[Create]";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OutgoingCleanNewForm_FormClosing);
            this.Load += new System.EventHandler(this.OutgoingCleanNewForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OutgoingCleanNewForm_KeyDown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.OutgoingCleanNewWithLinenTypeForm_MouseClick);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.OutgoingCleanNewWithLinenTypeForm_MouseMove);
            this.grpButtons.ResumeLayout(false);
            this.grpItems.ResumeLayout(false);
            this.grpItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsList)).EndInit();
            this.grpCarts.ResumeLayout(false);
            this.grpCarts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpPending.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingManifest)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private System.Windows.Forms.GroupBox grpItems;
        private CustomControls.CustomLabel lblHeading;
        private CustomControls.CustomDataGridView dgvItemsList;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnNextCart;
        private CustomControls.CustomButton btnScale;
        private CustomControls.CustomButton btnNextItem;
        private System.Windows.Forms.GroupBox grpCarts;
        private CustomControls.CustomButton btnSelectCartID;
        private CustomControls.CustomLabel lblNetNumber;
        private CustomControls.CustomLabel lblGrossNumber;
        private CustomControls.CustomLabel lblNet;
        private CustomControls.CustomLabel lblGross;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomButton btnSelectCustomerDivision;
        private CustomControls.CustomButton btnSelectCustomer;
        private System.Windows.Forms.GroupBox grpPending;
        private CustomControls.CustomDataGridView dgvPendingManifest;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        private CustomControls.CustomButton btnNoCart;
        private CustomControls.CustomButton btnCreateDM;
        private System.Windows.Forms.DataGridViewTextBoxColumn NetWeight;
        private CustomControls.CustomLabel lblCartID;
        private CustomControls.CustomLabel shpWheelTwo;
        private CustomControls.CustomLabel shpWheelOne;
        private CustomControls.CustomLabel lblTareWt;
        private CustomControls.CustomLabel lblCartColor;
        private CustomControls.CustomLabel lblTareNumber;
        private CustomControls.CustomLabel lblTare;
        private CustomControls.CustomLabel lblHangerbarLine;
        private CustomControls.CustomButton btnEditCart;
        private CustomControls.CustomButton btnManualWtEntry;
        private CustomControls.CustomButton btnRefresh;
        private CustomControls.CustomButton btnEditCartContents;
        private System.Windows.Forms.Timer timerApplicationTimeOut;
        private CustomControls.CustomLabel lblReadWeight;
        private CustomControls.CustomCheckBox chkFinalCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item;
        private System.Windows.Forms.DataGridViewTextBoxColumn PercentageCalculation;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsSingleItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcessCharge;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCalculated;
        private System.Windows.Forms.DataGridViewTextBoxColumn NetWeight1;
        private System.Windows.Forms.DataGridViewTextBoxColumn CalculatedWt;
        private System.Windows.Forms.DataGridViewTextBoxColumn Percentage;
        private System.Windows.Forms.DataGridViewImageColumn btnDelete;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemID;
        private System.Windows.Forms.DataGridViewTextBoxColumn AvgClPcWeight1;
        private System.Windows.Forms.DataGridViewTextBoxColumn BillMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn Scaled;
        private System.Windows.Forms.DataGridViewTextBoxColumn Wt;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtCartID;
        private CustomControls.CustomLabel lblRFIDCode1;
        private CustomControls.CustomButton btnPause;
        private System.Windows.Forms.Timer timerBlinkingText;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomButton btnSelectLinenType;
        private CustomControls.CustomButton btnPrintTicket;
    }
}