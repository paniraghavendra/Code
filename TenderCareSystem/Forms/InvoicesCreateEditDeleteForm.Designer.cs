namespace TenderCareSystem.Forms
{
    partial class InvoicesCreateEditDeleteForm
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
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnDisplayInvoiceInformation = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpInvoiceDetails = new System.Windows.Forms.GroupBox();
            this.grpBillingMethod = new System.Windows.Forms.GroupBox();
            this.rdoCount = new CustomControls.CustomRadioButton(this.components);
            this.rdoWeight = new CustomControls.CustomRadioButton(this.components);
            this.lblMins = new CustomControls.CustomLabel(this.components);
            this.lblHrs = new CustomControls.CustomLabel(this.components);
            this.txtHrs = new CustomControls.CustomTextbox(this.components);
            this.txtMins = new CustomControls.CustomTextbox(this.components);
            this.lblSortingLabor = new CustomControls.CustomLabel(this.components);
            this.cboCustomerName = new CustomControls.CustomComboBox(this.components);
            this.txtChangeInProductionSchedule = new CustomControls.CustomTextbox(this.components);
            this.dtpDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblChangeInProductionSchedule = new CustomControls.CustomLabel(this.components);
            this.lblBillingMethod = new CustomControls.CustomLabel(this.components);
            this.txtDeliveryManifestNo = new CustomControls.CustomTextbox(this.components);
            this.lblDeliveryManifestNo = new CustomControls.CustomLabel(this.components);
            this.txtDay = new CustomControls.CustomTextbox(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblDay = new CustomControls.CustomLabel(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.lblDate = new CustomControls.CustomLabel(this.components);
            this.lblTerms = new CustomControls.CustomLabel(this.components);
            this.txtTerms = new CustomControls.CustomTextbox(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.grpItemList = new System.Windows.Forms.GroupBox();
            this.dgvItemList = new CustomControls.CustomDataGridView(this.components);
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCostPerItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWeightOrCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtItemWeightOrQuantityTotal = new CustomControls.CustomTextbox(this.components);
            this.txtBillingPeriodTotal = new CustomControls.CustomTextbox(this.components);
            this.txtItemCostTotals = new CustomControls.CustomTextbox(this.components);
            this.txtDailyCost = new CustomControls.CustomTextbox(this.components);
            this.lblBillingPeriodTotal = new CustomControls.CustomLabel(this.components);
            this.lblItemCostTotals = new CustomControls.CustomLabel(this.components);
            this.lblItemWeightOrQuantityTotal = new CustomControls.CustomLabel(this.components);
            this.lblDailyCost = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpInvoiceDetails.SuspendLayout();
            this.grpBillingMethod.SuspendLayout();
            this.grpItemList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnDisplayInvoiceInformation);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 505);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(651, 55);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnDisplayInvoiceInformation
            // 
            this.btnDisplayInvoiceInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDisplayInvoiceInformation.Location = new System.Drawing.Point(319, 19);
            this.btnDisplayInvoiceInformation.Name = "btnDisplayInvoiceInformation";
            this.btnDisplayInvoiceInformation.Size = new System.Drawing.Size(174, 23);
            this.btnDisplayInvoiceInformation.TabIndex = 2;
            this.btnDisplayInvoiceInformation.Text = "&Display Invoice Information";
            //this.btnDisplayInvoiceInformation.UseVisualStyleBackColor = true;
            this.btnDisplayInvoiceInformation.Click += new System.EventHandler(this.btnDisplayInvoiceInformation_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(238, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(157, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpInvoiceDetails
            // 
            this.grpInvoiceDetails.Controls.Add(this.grpBillingMethod);
            this.grpInvoiceDetails.Controls.Add(this.lblMins);
            this.grpInvoiceDetails.Controls.Add(this.lblHrs);
            this.grpInvoiceDetails.Controls.Add(this.txtHrs);
            this.grpInvoiceDetails.Controls.Add(this.txtMins);
            this.grpInvoiceDetails.Controls.Add(this.lblSortingLabor);
            this.grpInvoiceDetails.Controls.Add(this.cboCustomerName);
            this.grpInvoiceDetails.Controls.Add(this.txtChangeInProductionSchedule);
            this.grpInvoiceDetails.Controls.Add(this.dtpDate);
            this.grpInvoiceDetails.Controls.Add(this.lblChangeInProductionSchedule);
            this.grpInvoiceDetails.Controls.Add(this.lblBillingMethod);
            this.grpInvoiceDetails.Controls.Add(this.txtDeliveryManifestNo);
            this.grpInvoiceDetails.Controls.Add(this.lblDeliveryManifestNo);
            this.grpInvoiceDetails.Controls.Add(this.txtDay);
            this.grpInvoiceDetails.Controls.Add(this.cboStatus);
            this.grpInvoiceDetails.Controls.Add(this.lblDay);
            this.grpInvoiceDetails.Controls.Add(this.lblStatus);
            this.grpInvoiceDetails.Controls.Add(this.lblDate);
            this.grpInvoiceDetails.Controls.Add(this.lblTerms);
            this.grpInvoiceDetails.Controls.Add(this.txtTerms);
            this.grpInvoiceDetails.Controls.Add(this.lblCustomerName);
            this.grpInvoiceDetails.Location = new System.Drawing.Point(12, 12);
            this.grpInvoiceDetails.Name = "grpInvoiceDetails";
            this.grpInvoiceDetails.Size = new System.Drawing.Size(651, 190);
            this.grpInvoiceDetails.TabIndex = 0;
            this.grpInvoiceDetails.TabStop = false;
            // 
            // grpBillingMethod
            // 
            this.grpBillingMethod.Controls.Add(this.rdoCount);
            this.grpBillingMethod.Controls.Add(this.rdoWeight);
            this.grpBillingMethod.Location = new System.Drawing.Point(471, 131);
            this.grpBillingMethod.Name = "grpBillingMethod";
            this.grpBillingMethod.Size = new System.Drawing.Size(162, 43);
            this.grpBillingMethod.TabIndex = 20;
            this.grpBillingMethod.TabStop = false;
            // 
            // rdoCount
            // 
            this.rdoCount.AutoSize = true;
            this.rdoCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoCount.Location = new System.Drawing.Point(89, 15);
            this.rdoCount.Name = "rdoCount";
            this.rdoCount.Size = new System.Drawing.Size(57, 19);
            this.rdoCount.TabIndex = 1;
            this.rdoCount.Text = "Count";
            this.rdoCount.UseVisualStyleBackColor = true;
            // 
            // rdoWeight
            // 
            this.rdoWeight.AutoSize = true;
            this.rdoWeight.Checked = true;
            this.rdoWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoWeight.Location = new System.Drawing.Point(10, 15);
            this.rdoWeight.Name = "rdoWeight";
            this.rdoWeight.Size = new System.Drawing.Size(42, 19);
            this.rdoWeight.TabIndex = 0;
            this.rdoWeight.TabStop = true;
            this.rdoWeight.Text = "Wt.";
            this.rdoWeight.UseVisualStyleBackColor = true;
            // 
            // lblMins
            // 
            this.lblMins.AutoSize = true;
            this.lblMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMins.Location = new System.Drawing.Point(257, 134);
            this.lblMins.Name = "lblMins";
            this.lblMins.Size = new System.Drawing.Size(34, 15);
            this.lblMins.TabIndex = 15;
            this.lblMins.Text = "Mins";
            // 
            // lblHrs
            // 
            this.lblHrs.AutoSize = true;
            this.lblHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHrs.Location = new System.Drawing.Point(194, 134);
            this.lblHrs.Name = "lblHrs";
            this.lblHrs.Size = new System.Drawing.Size(26, 15);
            this.lblHrs.TabIndex = 13;
            this.lblHrs.Text = "Hrs";
            // 
            // txtHrs
            // 
            this.txtHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtHrs.Location = new System.Drawing.Point(221, 131);
            this.txtHrs.Margin = new System.Windows.Forms.Padding(0);
            this.txtHrs.Name = "txtHrs";
            this.txtHrs.Size = new System.Drawing.Size(30, 21);
            this.txtHrs.TabIndex = 14;
            // 
            // txtMins
            // 
            this.txtMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMins.Location = new System.Drawing.Point(293, 131);
            this.txtMins.Margin = new System.Windows.Forms.Padding(0);
            this.txtMins.Name = "txtMins";
            this.txtMins.Size = new System.Drawing.Size(30, 21);
            this.txtMins.TabIndex = 16;
            // 
            // lblSortingLabor
            // 
            this.lblSortingLabor.AutoSize = true;
            this.lblSortingLabor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSortingLabor.Location = new System.Drawing.Point(109, 134);
            this.lblSortingLabor.Name = "lblSortingLabor";
            this.lblSortingLabor.Size = new System.Drawing.Size(87, 15);
            this.lblSortingLabor.TabIndex = 12;
            this.lblSortingLabor.Text = "Sorting Labor :";
            // 
            // cboCustomerName
            // 
            this.cboCustomerName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerName.FormattingEnabled = true;
            this.cboCustomerName.Location = new System.Drawing.Point(200, 47);
            this.cboCustomerName.Name = "cboCustomerName";
            this.cboCustomerName.Size = new System.Drawing.Size(435, 23);
            this.cboCustomerName.TabIndex = 3;
            // 
            // txtChangeInProductionSchedule
            // 
            this.txtChangeInProductionSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtChangeInProductionSchedule.Location = new System.Drawing.Point(200, 158);
            this.txtChangeInProductionSchedule.Margin = new System.Windows.Forms.Padding(0);
            this.txtChangeInProductionSchedule.Name = "txtChangeInProductionSchedule";
            this.txtChangeInProductionSchedule.Size = new System.Drawing.Size(123, 21);
            this.txtChangeInProductionSchedule.TabIndex = 18;
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "MM/dd/yyyy";
            this.dtpDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(200, 19);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(92, 21);
            this.dtpDate.TabIndex = 1;
            // 
            // lblChangeInProductionSchedule
            // 
            this.lblChangeInProductionSchedule.AutoSize = true;
            this.lblChangeInProductionSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblChangeInProductionSchedule.Location = new System.Drawing.Point(10, 161);
            this.lblChangeInProductionSchedule.Name = "lblChangeInProductionSchedule";
            this.lblChangeInProductionSchedule.Size = new System.Drawing.Size(186, 15);
            this.lblChangeInProductionSchedule.TabIndex = 17;
            this.lblChangeInProductionSchedule.Text = "Change In Production Schedule :";
            // 
            // lblBillingMethod
            // 
            this.lblBillingMethod.AutoSize = true;
            this.lblBillingMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBillingMethod.Location = new System.Drawing.Point(374, 148);
            this.lblBillingMethod.Name = "lblBillingMethod";
            this.lblBillingMethod.Size = new System.Drawing.Size(92, 15);
            this.lblBillingMethod.TabIndex = 19;
            this.lblBillingMethod.Text = "Billing Method :";
            // 
            // txtDeliveryManifestNo
            // 
            this.txtDeliveryManifestNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDeliveryManifestNo.Location = new System.Drawing.Point(200, 103);
            this.txtDeliveryManifestNo.Margin = new System.Windows.Forms.Padding(0);
            this.txtDeliveryManifestNo.Name = "txtDeliveryManifestNo";
            this.txtDeliveryManifestNo.Size = new System.Drawing.Size(123, 21);
            this.txtDeliveryManifestNo.TabIndex = 9;
            // 
            // lblDeliveryManifestNo
            // 
            this.lblDeliveryManifestNo.AutoSize = true;
            this.lblDeliveryManifestNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDeliveryManifestNo.Location = new System.Drawing.Point(68, 106);
            this.lblDeliveryManifestNo.Name = "lblDeliveryManifestNo";
            this.lblDeliveryManifestNo.Size = new System.Drawing.Size(128, 15);
            this.lblDeliveryManifestNo.TabIndex = 8;
            this.lblDeliveryManifestNo.Text = "Delivery Manifest No. :";
            // 
            // txtDay
            // 
            this.txtDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDay.Location = new System.Drawing.Point(471, 103);
            this.txtDay.Margin = new System.Windows.Forms.Padding(0);
            this.txtDay.Name = "txtDay";
            this.txtDay.Size = new System.Drawing.Size(162, 21);
            this.txtDay.TabIndex = 11;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "Unlocked",
            "Locked"});
            this.cboStatus.Location = new System.Drawing.Point(200, 75);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(123, 23);
            this.cboStatus.TabIndex = 5;
            // 
            // lblDay
            // 
            this.lblDay.AutoSize = true;
            this.lblDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDay.Location = new System.Drawing.Point(432, 106);
            this.lblDay.Name = "lblDay";
            this.lblDay.Size = new System.Drawing.Size(34, 15);
            this.lblDay.TabIndex = 10;
            this.lblDay.Text = "Day :";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(149, 78);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status :";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDate.Location = new System.Drawing.Point(157, 22);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 15);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Date :";
            // 
            // lblTerms
            // 
            this.lblTerms.AutoSize = true;
            this.lblTerms.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTerms.Location = new System.Drawing.Point(418, 78);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Size = new System.Drawing.Size(48, 15);
            this.lblTerms.TabIndex = 6;
            this.lblTerms.Text = "Terms :";
            // 
            // txtTerms
            // 
            this.txtTerms.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtTerms.Location = new System.Drawing.Point(471, 75);
            this.txtTerms.Margin = new System.Windows.Forms.Padding(0);
            this.txtTerms.Name = "txtTerms";
            this.txtTerms.Size = new System.Drawing.Size(162, 21);
            this.txtTerms.TabIndex = 7;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerName.Location = new System.Drawing.Point(93, 50);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(103, 15);
            this.lblCustomerName.TabIndex = 2;
            this.lblCustomerName.Text = "Customer Name :";
            // 
            // grpItemList
            // 
            this.grpItemList.Controls.Add(this.dgvItemList);
            this.grpItemList.Controls.Add(this.txtItemWeightOrQuantityTotal);
            this.grpItemList.Controls.Add(this.txtBillingPeriodTotal);
            this.grpItemList.Controls.Add(this.txtItemCostTotals);
            this.grpItemList.Controls.Add(this.txtDailyCost);
            this.grpItemList.Controls.Add(this.lblBillingPeriodTotal);
            this.grpItemList.Controls.Add(this.lblItemCostTotals);
            this.grpItemList.Controls.Add(this.lblItemWeightOrQuantityTotal);
            this.grpItemList.Controls.Add(this.lblDailyCost);
            this.grpItemList.Location = new System.Drawing.Point(12, 208);
            this.grpItemList.Name = "grpItemList";
            this.grpItemList.Size = new System.Drawing.Size(651, 291);
            this.grpItemList.TabIndex = 1;
            this.grpItemList.TabStop = false;
            // 
            // dgvItemList
            // 
            this.dgvItemList.AllowUserToAddRows = false;
            this.dgvItemList.AllowUserToDeleteRows = false;
            this.dgvItemList.AllowUserToResizeRows = false;
            this.dgvItemList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemName,
            this.colCostPerItem,
            this.colWeightOrCount});
            this.dgvItemList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvItemList.Location = new System.Drawing.Point(16, 19);
            this.dgvItemList.Name = "dgvItemList";
            this.dgvItemList.ReadOnly = true;
            this.dgvItemList.RowHeadersVisible = false;
            this.dgvItemList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItemList.Size = new System.Drawing.Size(617, 195);
            this.dgvItemList.TabIndex = 0;
            // 
            // colItemName
            // 
            this.colItemName.HeaderText = "Item Name";
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            this.colItemName.Width = 390;
            // 
            // colCostPerItem
            // 
            this.colCostPerItem.HeaderText = "Cost Per Item";
            this.colCostPerItem.Name = "colCostPerItem";
            this.colCostPerItem.ReadOnly = true;
            // 
            // colWeightOrCount
            // 
            this.colWeightOrCount.HeaderText = "Wt./Count";
            this.colWeightOrCount.Name = "colWeightOrCount";
            this.colWeightOrCount.ReadOnly = true;
            // 
            // txtItemWeightOrQuantityTotal
            // 
            this.txtItemWeightOrQuantityTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtItemWeightOrQuantityTotal.Location = new System.Drawing.Point(471, 231);
            this.txtItemWeightOrQuantityTotal.Margin = new System.Windows.Forms.Padding(0);
            this.txtItemWeightOrQuantityTotal.Name = "txtItemWeightOrQuantityTotal";
            this.txtItemWeightOrQuantityTotal.Size = new System.Drawing.Size(162, 21);
            this.txtItemWeightOrQuantityTotal.TabIndex = 4;
            // 
            // txtBillingPeriodTotal
            // 
            this.txtBillingPeriodTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtBillingPeriodTotal.Location = new System.Drawing.Point(471, 259);
            this.txtBillingPeriodTotal.Margin = new System.Windows.Forms.Padding(0);
            this.txtBillingPeriodTotal.Name = "txtBillingPeriodTotal";
            this.txtBillingPeriodTotal.Size = new System.Drawing.Size(162, 21);
            this.txtBillingPeriodTotal.TabIndex = 8;
            // 
            // txtItemCostTotals
            // 
            this.txtItemCostTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtItemCostTotals.Location = new System.Drawing.Point(143, 231);
            this.txtItemCostTotals.Margin = new System.Windows.Forms.Padding(0);
            this.txtItemCostTotals.Name = "txtItemCostTotals";
            this.txtItemCostTotals.Size = new System.Drawing.Size(121, 21);
            this.txtItemCostTotals.TabIndex = 2;
            // 
            // txtDailyCost
            // 
            this.txtDailyCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDailyCost.Location = new System.Drawing.Point(143, 259);
            this.txtDailyCost.Margin = new System.Windows.Forms.Padding(0);
            this.txtDailyCost.Name = "txtDailyCost";
            this.txtDailyCost.Size = new System.Drawing.Size(121, 21);
            this.txtDailyCost.TabIndex = 6;
            // 
            // lblBillingPeriodTotal
            // 
            this.lblBillingPeriodTotal.AutoSize = true;
            this.lblBillingPeriodTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBillingPeriodTotal.Location = new System.Drawing.Point(351, 262);
            this.lblBillingPeriodTotal.Name = "lblBillingPeriodTotal";
            this.lblBillingPeriodTotal.Size = new System.Drawing.Size(116, 15);
            this.lblBillingPeriodTotal.TabIndex = 7;
            this.lblBillingPeriodTotal.Text = "Billing Period Total :";
            // 
            // lblItemCostTotals
            // 
            this.lblItemCostTotals.AutoSize = true;
            this.lblItemCostTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItemCostTotals.Location = new System.Drawing.Point(38, 234);
            this.lblItemCostTotals.Name = "lblItemCostTotals";
            this.lblItemCostTotals.Size = new System.Drawing.Size(100, 15);
            this.lblItemCostTotals.TabIndex = 1;
            this.lblItemCostTotals.Text = "Item Cost Totals :";
            // 
            // lblItemWeightOrQuantityTotal
            // 
            this.lblItemWeightOrQuantityTotal.AutoSize = true;
            this.lblItemWeightOrQuantityTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItemWeightOrQuantityTotal.Location = new System.Drawing.Point(296, 234);
            this.lblItemWeightOrQuantityTotal.Name = "lblItemWeightOrQuantityTotal";
            this.lblItemWeightOrQuantityTotal.Size = new System.Drawing.Size(171, 15);
            this.lblItemWeightOrQuantityTotal.TabIndex = 3;
            this.lblItemWeightOrQuantityTotal.Text = "Item Weight Or Quantity Total :";
            // 
            // lblDailyCost
            // 
            this.lblDailyCost.AutoSize = true;
            this.lblDailyCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDailyCost.Location = new System.Drawing.Point(71, 262);
            this.lblDailyCost.Name = "lblDailyCost";
            this.lblDailyCost.Size = new System.Drawing.Size(67, 15);
            this.lblDailyCost.TabIndex = 5;
            this.lblDailyCost.Text = "Daily Cost :";
            // 
            // InvoicesCreateEditDeleteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(677, 572);
            this.Controls.Add(this.grpItemList);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpInvoiceDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InvoicesCreateEditDeleteForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Invoices";
            this.Load += new System.EventHandler(this.ManageInvoicesAMDForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ManageInvoicesAMDForm_KeyPress);
            this.grpButtons.ResumeLayout(false);
            this.grpInvoiceDetails.ResumeLayout(false);
            this.grpInvoiceDetails.PerformLayout();
            this.grpBillingMethod.ResumeLayout(false);
            this.grpBillingMethod.PerformLayout();
            this.grpItemList.ResumeLayout(false);
            this.grpItemList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpInvoiceDetails;
        private CustomControls.CustomTextbox txtDeliveryManifestNo;
        private CustomControls.CustomLabel lblDeliveryManifestNo;
        private CustomControls.CustomTextbox txtDay;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomLabel lblDay;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomLabel lblDate;
        private CustomControls.CustomLabel lblTerms;
        private CustomControls.CustomTextbox txtTerms;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomLabel lblChangeInProductionSchedule;
        private CustomControls.CustomLabel lblBillingMethod;
        private CustomControls.CustomTextbox txtChangeInProductionSchedule;
        private CustomControls.CustomDateTimePicker dtpDate;
        private CustomControls.CustomComboBox cboCustomerName;
        private CustomControls.CustomLabel lblMins;
        private CustomControls.CustomLabel lblHrs;
        private CustomControls.CustomTextbox txtHrs;
        private CustomControls.CustomTextbox txtMins;
        private CustomControls.CustomLabel lblSortingLabor;
        private System.Windows.Forms.GroupBox grpBillingMethod;
        private CustomControls.CustomRadioButton rdoCount;
        private CustomControls.CustomRadioButton rdoWeight;
        private CustomControls.CustomButton btnDisplayInvoiceInformation;
        private System.Windows.Forms.GroupBox grpItemList;
        private CustomControls.CustomDataGridView dgvItemList;
        private CustomControls.CustomTextbox txtItemWeightOrQuantityTotal;
        private CustomControls.CustomTextbox txtBillingPeriodTotal;
        private CustomControls.CustomTextbox txtItemCostTotals;
        private CustomControls.CustomTextbox txtDailyCost;
        private CustomControls.CustomLabel lblBillingPeriodTotal;
        private CustomControls.CustomLabel lblItemCostTotals;
        private CustomControls.CustomLabel lblItemWeightOrQuantityTotal;
        private CustomControls.CustomLabel lblDailyCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostPerItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeightOrCount;
    }
}