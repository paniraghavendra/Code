namespace TenderCareSystem.Forms
{
    partial class CustomerLaundryItemsExpectedEditForm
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
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpItemDetails = new System.Windows.Forms.GroupBox();
            this.dtpPricesAuditDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblPricesAuditDate = new CustomControls.CustomLabel(this.components);
            this.cboAuditorPrices = new CustomControls.CustomComboBox(this.components);
            this.lblBillingMethod = new CustomControls.CustomLabel(this.components);
            this.txtSampleSize = new CustomControls.CustomNumericTextBox(this.components);
            this.lblAuditorPrices = new CustomControls.CustomLabel(this.components);
            this.grpBillingMethod = new System.Windows.Forms.GroupBox();
            this.grpChargeAudit = new System.Windows.Forms.GroupBox();
            this.lblUnitProcessCharge = new CustomControls.CustomLabel(this.components);
            this.txtUnitCost = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.lblStarUnitProcessCharge = new CustomControls.CustomLabel(this.components);
            this.rdoCount = new CustomControls.CustomRadioButton(this.components);
            this.rdoWeight = new CustomControls.CustomRadioButton(this.components);
            this.grpWeightAudit = new System.Windows.Forms.GroupBox();
            this.lblUseDivisionsBulkProcessCharge = new CustomControls.CustomLabel(this.components);
            this.chkUseDivisionsBulkProcessCharge = new CustomControls.CustomCheckBox(this.components);
            this.txtCostPerPound = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.lblCostPerPound = new CustomControls.CustomLabel(this.components);
            this.lblStarPerLbProcessCharge = new CustomControls.CustomLabel(this.components);
            this.dtpWeightAuditDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblSampleSizeStar = new CustomControls.CustomLabel(this.components);
            this.lblSampleSize = new CustomControls.CustomLabel(this.components);
            this.txtAvgCleanPcWt = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.lblAvgCleanPcWt = new CustomControls.CustomLabel(this.components);
            this.lblAuditorWeight = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.lblWeightAuditDate = new CustomControls.CustomLabel(this.components);
            this.cboAuditorWeight = new CustomControls.CustomComboBox(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblTrackedItem = new CustomControls.CustomLabel(this.components);
            this.chkTrackedItem = new CustomControls.CustomCheckBox(this.components);
            this.grpButtons.SuspendLayout();
            this.grpItemDetails.SuspendLayout();
            this.grpBillingMethod.SuspendLayout();
            this.grpChargeAudit.SuspendLayout();
            this.grpWeightAudit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 280);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(910, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(458, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(377, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpItemDetails
            // 
            this.grpItemDetails.Controls.Add(this.dtpPricesAuditDate);
            this.grpItemDetails.Controls.Add(this.lblPricesAuditDate);
            this.grpItemDetails.Controls.Add(this.cboAuditorPrices);
            this.grpItemDetails.Controls.Add(this.lblBillingMethod);
            this.grpItemDetails.Controls.Add(this.txtSampleSize);
            this.grpItemDetails.Controls.Add(this.lblAuditorPrices);
            this.grpItemDetails.Controls.Add(this.grpBillingMethod);
            this.grpItemDetails.Controls.Add(this.dtpWeightAuditDate);
            this.grpItemDetails.Controls.Add(this.lblSampleSizeStar);
            this.grpItemDetails.Controls.Add(this.lblSampleSize);
            this.grpItemDetails.Controls.Add(this.txtAvgCleanPcWt);
            this.grpItemDetails.Controls.Add(this.lblAvgCleanPcWt);
            this.grpItemDetails.Controls.Add(this.lblAuditorWeight);
            this.grpItemDetails.Controls.Add(this.customLabel1);
            this.grpItemDetails.Controls.Add(this.lblWeightAuditDate);
            this.grpItemDetails.Controls.Add(this.cboAuditorWeight);
            this.grpItemDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItemDetails.Location = new System.Drawing.Point(12, 12);
            this.grpItemDetails.Name = "grpItemDetails";
            this.grpItemDetails.Size = new System.Drawing.Size(910, 262);
            this.grpItemDetails.TabIndex = 0;
            this.grpItemDetails.TabStop = false;
            // 
            // dtpPricesAuditDate
            // 
            this.dtpPricesAuditDate.CustomFormat = "MM/dd/yyyy";
            this.dtpPricesAuditDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpPricesAuditDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPricesAuditDate.Location = new System.Drawing.Point(581, 225);
            this.dtpPricesAuditDate.Name = "dtpPricesAuditDate";
            this.dtpPricesAuditDate.Size = new System.Drawing.Size(92, 21);
            this.dtpPricesAuditDate.TabIndex = 6;
            // 
            // lblPricesAuditDate
            // 
            this.lblPricesAuditDate.AutoSize = true;
            this.lblPricesAuditDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPricesAuditDate.Location = new System.Drawing.Point(513, 228);
            this.lblPricesAuditDate.Name = "lblPricesAuditDate";
            this.lblPricesAuditDate.Size = new System.Drawing.Size(67, 15);
            this.lblPricesAuditDate.TabIndex = 5;
            this.lblPricesAuditDate.Text = "Audit date :";
            // 
            // cboAuditorPrices
            // 
            this.cboAuditorPrices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAuditorPrices.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAuditorPrices.FormattingEnabled = true;
            this.cboAuditorPrices.Location = new System.Drawing.Point(345, 224);
            this.cboAuditorPrices.Name = "cboAuditorPrices";
            this.cboAuditorPrices.Size = new System.Drawing.Size(128, 23);
            this.cboAuditorPrices.TabIndex = 4;
            this.cboAuditorPrices.TextChanged += new System.EventHandler(this.cboAuditorPrices_TextChanged);
            // 
            // lblBillingMethod
            // 
            this.lblBillingMethod.AutoSize = true;
            this.lblBillingMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBillingMethod.Location = new System.Drawing.Point(12, 108);
            this.lblBillingMethod.Name = "lblBillingMethod";
            this.lblBillingMethod.Size = new System.Drawing.Size(92, 15);
            this.lblBillingMethod.TabIndex = 0;
            this.lblBillingMethod.Text = "Billing Method :";
            // 
            // txtSampleSize
            // 
            this.txtSampleSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSampleSize.Location = new System.Drawing.Point(356, 45);
            this.txtSampleSize.MaxLength = 3;
            this.txtSampleSize.Name = "txtSampleSize";
            this.txtSampleSize.Size = new System.Drawing.Size(104, 20);
            this.txtSampleSize.TabIndex = 9;
            this.txtSampleSize.Text = "0";
            this.txtSampleSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblAuditorPrices
            // 
            this.lblAuditorPrices.AutoSize = true;
            this.lblAuditorPrices.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAuditorPrices.Location = new System.Drawing.Point(237, 228);
            this.lblAuditorPrices.Name = "lblAuditorPrices";
            this.lblAuditorPrices.Size = new System.Drawing.Size(94, 15);
            this.lblAuditorPrices.TabIndex = 3;
            this.lblAuditorPrices.Text = "Charge Auditor :";
            // 
            // grpBillingMethod
            // 
            this.grpBillingMethod.Controls.Add(this.grpChargeAudit);
            this.grpBillingMethod.Controls.Add(this.rdoCount);
            this.grpBillingMethod.Controls.Add(this.rdoWeight);
            this.grpBillingMethod.Controls.Add(this.grpWeightAudit);
            this.grpBillingMethod.Location = new System.Drawing.Point(118, 73);
            this.grpBillingMethod.Name = "grpBillingMethod";
            this.grpBillingMethod.Size = new System.Drawing.Size(643, 136);
            this.grpBillingMethod.TabIndex = 1;
            this.grpBillingMethod.TabStop = false;
            // 
            // grpChargeAudit
            // 
            this.grpChargeAudit.Controls.Add(this.lblTrackedItem);
            this.grpChargeAudit.Controls.Add(this.chkTrackedItem);
            this.grpChargeAudit.Controls.Add(this.lblUnitProcessCharge);
            this.grpChargeAudit.Controls.Add(this.txtUnitCost);
            this.grpChargeAudit.Controls.Add(this.lblStarUnitProcessCharge);
            this.grpChargeAudit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpChargeAudit.Location = new System.Drawing.Point(76, 71);
            this.grpChargeAudit.Name = "grpChargeAudit";
            this.grpChargeAudit.Size = new System.Drawing.Size(548, 55);
            this.grpChargeAudit.TabIndex = 3;
            this.grpChargeAudit.TabStop = false;
            // 
            // lblUnitProcessCharge
            // 
            this.lblUnitProcessCharge.AutoSize = true;
            this.lblUnitProcessCharge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUnitProcessCharge.Location = new System.Drawing.Point(23, 24);
            this.lblUnitProcessCharge.Name = "lblUnitProcessCharge";
            this.lblUnitProcessCharge.Size = new System.Drawing.Size(125, 15);
            this.lblUnitProcessCharge.TabIndex = 0;
            this.lblUnitProcessCharge.Text = "Unit Process Charge :";
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.DecimalAfter = 4;
            this.txtUnitCost.DecimalBefore = 0;
            this.txtUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnitCost.Location = new System.Drawing.Point(162, 21);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(115, 20);
            this.txtUnitCost.TabIndex = 2;
            this.txtUnitCost.Text = "0.0000";
            this.txtUnitCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtUnitCost.TextChanged += new System.EventHandler(this.txtUnitCost_TextChanged);
            // 
            // lblStarUnitProcessCharge
            // 
            this.lblStarUnitProcessCharge.AutoSize = true;
            this.lblStarUnitProcessCharge.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStarUnitProcessCharge.ForeColor = System.Drawing.Color.Red;
            this.lblStarUnitProcessCharge.Location = new System.Drawing.Point(145, 21);
            this.lblStarUnitProcessCharge.Name = "lblStarUnitProcessCharge";
            this.lblStarUnitProcessCharge.Size = new System.Drawing.Size(15, 20);
            this.lblStarUnitProcessCharge.TabIndex = 1;
            this.lblStarUnitProcessCharge.Text = "*";
            // 
            // rdoCount
            // 
            this.rdoCount.AutoSize = true;
            this.rdoCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoCount.Location = new System.Drawing.Point(7, 93);
            this.rdoCount.Name = "rdoCount";
            this.rdoCount.Size = new System.Drawing.Size(57, 19);
            this.rdoCount.TabIndex = 1;
            this.rdoCount.Text = "Count";
            this.rdoCount.UseVisualStyleBackColor = true;
            this.rdoCount.CheckedChanged += new System.EventHandler(this.rdoCount_CheckedChanged);
            // 
            // rdoWeight
            // 
            this.rdoWeight.AutoSize = true;
            this.rdoWeight.Checked = true;
            this.rdoWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoWeight.Location = new System.Drawing.Point(7, 33);
            this.rdoWeight.Name = "rdoWeight";
            this.rdoWeight.Size = new System.Drawing.Size(63, 19);
            this.rdoWeight.TabIndex = 0;
            this.rdoWeight.TabStop = true;
            this.rdoWeight.Text = "Weight";
            this.rdoWeight.UseVisualStyleBackColor = true;
            this.rdoWeight.CheckedChanged += new System.EventHandler(this.rdoWeight_CheckedChanged);
            // 
            // grpWeightAudit
            // 
            this.grpWeightAudit.Controls.Add(this.lblUseDivisionsBulkProcessCharge);
            this.grpWeightAudit.Controls.Add(this.chkUseDivisionsBulkProcessCharge);
            this.grpWeightAudit.Controls.Add(this.txtCostPerPound);
            this.grpWeightAudit.Controls.Add(this.lblCostPerPound);
            this.grpWeightAudit.Controls.Add(this.lblStarPerLbProcessCharge);
            this.grpWeightAudit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpWeightAudit.Location = new System.Drawing.Point(76, 12);
            this.grpWeightAudit.Name = "grpWeightAudit";
            this.grpWeightAudit.Size = new System.Drawing.Size(548, 56);
            this.grpWeightAudit.TabIndex = 2;
            this.grpWeightAudit.TabStop = false;
            // 
            // lblUseDivisionsBulkProcessCharge
            // 
            this.lblUseDivisionsBulkProcessCharge.AutoSize = true;
            this.lblUseDivisionsBulkProcessCharge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUseDivisionsBulkProcessCharge.Location = new System.Drawing.Point(302, 23);
            this.lblUseDivisionsBulkProcessCharge.Name = "lblUseDivisionsBulkProcessCharge";
            this.lblUseDivisionsBulkProcessCharge.Size = new System.Drawing.Size(207, 15);
            this.lblUseDivisionsBulkProcessCharge.TabIndex = 22;
            this.lblUseDivisionsBulkProcessCharge.Text = "Use Division\'s Bulk Process Charge :";
            // 
            // chkUseDivisionsBulkProcessCharge
            // 
            this.chkUseDivisionsBulkProcessCharge.AutoSize = true;
            this.chkUseDivisionsBulkProcessCharge.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkUseDivisionsBulkProcessCharge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkUseDivisionsBulkProcessCharge.Location = new System.Drawing.Point(512, 23);
            this.chkUseDivisionsBulkProcessCharge.Name = "chkUseDivisionsBulkProcessCharge";
            this.chkUseDivisionsBulkProcessCharge.Size = new System.Drawing.Size(15, 14);
            this.chkUseDivisionsBulkProcessCharge.TabIndex = 23;
            this.chkUseDivisionsBulkProcessCharge.UseVisualStyleBackColor = true;
            this.chkUseDivisionsBulkProcessCharge.CheckedChanged += new System.EventHandler(this.chkUseDivisionsBulkProcessCharge_CheckedChanged);
            // 
            // txtCostPerPound
            // 
            this.txtCostPerPound.DecimalAfter = 4;
            this.txtCostPerPound.DecimalBefore = 0;
            this.txtCostPerPound.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCostPerPound.Location = new System.Drawing.Point(162, 20);
            this.txtCostPerPound.Name = "txtCostPerPound";
            this.txtCostPerPound.Size = new System.Drawing.Size(115, 20);
            this.txtCostPerPound.TabIndex = 2;
            this.txtCostPerPound.Text = "0.0000";
            this.txtCostPerPound.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblCostPerPound
            // 
            this.lblCostPerPound.AutoSize = true;
            this.lblCostPerPound.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCostPerPound.Location = new System.Drawing.Point(6, 23);
            this.lblCostPerPound.Name = "lblCostPerPound";
            this.lblCostPerPound.Size = new System.Drawing.Size(142, 15);
            this.lblCostPerPound.TabIndex = 0;
            this.lblCostPerPound.Text = "Per Lb. Process Charge :";
            // 
            // lblStarPerLbProcessCharge
            // 
            this.lblStarPerLbProcessCharge.AutoSize = true;
            this.lblStarPerLbProcessCharge.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStarPerLbProcessCharge.ForeColor = System.Drawing.Color.Red;
            this.lblStarPerLbProcessCharge.Location = new System.Drawing.Point(145, 20);
            this.lblStarPerLbProcessCharge.Name = "lblStarPerLbProcessCharge";
            this.lblStarPerLbProcessCharge.Size = new System.Drawing.Size(15, 20);
            this.lblStarPerLbProcessCharge.TabIndex = 1;
            this.lblStarPerLbProcessCharge.Text = "*";
            // 
            // dtpWeightAuditDate
            // 
            this.dtpWeightAuditDate.CustomFormat = "MM/dd/yyyy";
            this.dtpWeightAuditDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpWeightAuditDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpWeightAuditDate.Location = new System.Drawing.Point(552, 45);
            this.dtpWeightAuditDate.Name = "dtpWeightAuditDate";
            this.dtpWeightAuditDate.Size = new System.Drawing.Size(92, 21);
            this.dtpWeightAuditDate.TabIndex = 6;
            // 
            // lblSampleSizeStar
            // 
            this.lblSampleSizeStar.AutoSize = true;
            this.lblSampleSizeStar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSampleSizeStar.ForeColor = System.Drawing.Color.Red;
            this.lblSampleSizeStar.Location = new System.Drawing.Point(339, 45);
            this.lblSampleSizeStar.Name = "lblSampleSizeStar";
            this.lblSampleSizeStar.Size = new System.Drawing.Size(15, 20);
            this.lblSampleSizeStar.TabIndex = 8;
            this.lblSampleSizeStar.Text = "*";
            // 
            // lblSampleSize
            // 
            this.lblSampleSize.AutoSize = true;
            this.lblSampleSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSampleSize.Location = new System.Drawing.Point(259, 48);
            this.lblSampleSize.Name = "lblSampleSize";
            this.lblSampleSize.Size = new System.Drawing.Size(83, 15);
            this.lblSampleSize.TabIndex = 7;
            this.lblSampleSize.Text = "Sample Size :";
            // 
            // txtAvgCleanPcWt
            // 
            this.txtAvgCleanPcWt.DecimalAfter = 4;
            this.txtAvgCleanPcWt.DecimalBefore = 2;
            this.txtAvgCleanPcWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAvgCleanPcWt.Location = new System.Drawing.Point(783, 45);
            this.txtAvgCleanPcWt.Name = "txtAvgCleanPcWt";
            this.txtAvgCleanPcWt.Size = new System.Drawing.Size(104, 20);
            this.txtAvgCleanPcWt.TabIndex = 12;
            this.txtAvgCleanPcWt.Text = "0.0000";
            this.txtAvgCleanPcWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAvgCleanPcWt.TextChanged += new System.EventHandler(this.txtAvgCleanPcWt_TextChanged);
            // 
            // lblAvgCleanPcWt
            // 
            this.lblAvgCleanPcWt.AutoSize = true;
            this.lblAvgCleanPcWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAvgCleanPcWt.Location = new System.Drawing.Point(659, 48);
            this.lblAvgCleanPcWt.Name = "lblAvgCleanPcWt";
            this.lblAvgCleanPcWt.Size = new System.Drawing.Size(110, 15);
            this.lblAvgCleanPcWt.TabIndex = 10;
            this.lblAvgCleanPcWt.Text = "Avg. Clean Pc. Wt. :";
            // 
            // lblAuditorWeight
            // 
            this.lblAuditorWeight.AutoSize = true;
            this.lblAuditorWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAuditorWeight.Location = new System.Drawing.Point(12, 48);
            this.lblAuditorWeight.Name = "lblAuditorWeight";
            this.lblAuditorWeight.Size = new System.Drawing.Size(92, 15);
            this.lblAuditorWeight.TabIndex = 3;
            this.lblAuditorWeight.Text = "Weight Auditor :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(766, 45);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 11;
            this.customLabel1.Text = "*";
            // 
            // lblWeightAuditDate
            // 
            this.lblWeightAuditDate.AutoSize = true;
            this.lblWeightAuditDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeightAuditDate.Location = new System.Drawing.Point(484, 48);
            this.lblWeightAuditDate.Name = "lblWeightAuditDate";
            this.lblWeightAuditDate.Size = new System.Drawing.Size(67, 15);
            this.lblWeightAuditDate.TabIndex = 5;
            this.lblWeightAuditDate.Text = "Audit date :";
            // 
            // cboAuditorWeight
            // 
            this.cboAuditorWeight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAuditorWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAuditorWeight.FormattingEnabled = true;
            this.cboAuditorWeight.Location = new System.Drawing.Point(108, 44);
            this.cboAuditorWeight.Name = "cboAuditorWeight";
            this.cboAuditorWeight.Size = new System.Drawing.Size(128, 23);
            this.cboAuditorWeight.TabIndex = 4;
            this.cboAuditorWeight.TextChanged += new System.EventHandler(this.cboAuditorWeight_TextChanged);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // lblTrackedItem
            // 
            this.lblTrackedItem.AutoSize = true;
            this.lblTrackedItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTrackedItem.Location = new System.Drawing.Point(422, 22);
            this.lblTrackedItem.Name = "lblTrackedItem";
            this.lblTrackedItem.Size = new System.Drawing.Size(84, 15);
            this.lblTrackedItem.TabIndex = 24;
            this.lblTrackedItem.Text = "Tracked Item :";
            // 
            // chkTrackedItem
            // 
            this.chkTrackedItem.AutoSize = true;
            this.chkTrackedItem.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkTrackedItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkTrackedItem.Location = new System.Drawing.Point(512, 22);
            this.chkTrackedItem.Name = "chkTrackedItem";
            this.chkTrackedItem.Size = new System.Drawing.Size(15, 14);
            this.chkTrackedItem.TabIndex = 25;
            this.chkTrackedItem.UseVisualStyleBackColor = true;
            // 
            // CustomerLaundryItemsExpectedEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(934, 348);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpItemDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerLaundryItemsExpectedEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Linen Item Details";
            this.Load += new System.EventHandler(this.UpdateLaundryItemsExpectedDetailsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerLaundryItemsExpectedEditForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpItemDetails.ResumeLayout(false);
            this.grpItemDetails.PerformLayout();
            this.grpBillingMethod.ResumeLayout(false);
            this.grpBillingMethod.PerformLayout();
            this.grpChargeAudit.ResumeLayout(false);
            this.grpChargeAudit.PerformLayout();
            this.grpWeightAudit.ResumeLayout(false);
            this.grpWeightAudit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpItemDetails;
        private System.Windows.Forms.GroupBox grpBillingMethod;
        private CustomControls.CustomRadioButton rdoCount;
        private CustomControls.CustomRadioButton rdoWeight;
        private CustomControls.CustomLabel lblBillingMethod;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox grpChargeAudit;
        private CustomControls.CustomDateTimePicker dtpPricesAuditDate;
        private CustomControls.CustomLabel lblPricesAuditDate;
        private System.Windows.Forms.GroupBox grpWeightAudit;
        private CustomControls.CustomDateTimePicker dtpWeightAuditDate;
        private CustomControls.CustomLabel lblWeightAuditDate;
        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtAvgCleanPcWt;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel lblAvgCleanPcWt;
        private CustomControls.CustomNumericTextBox txtSampleSize;
        private CustomControls.CustomLabel lblSampleSizeStar;
        private CustomControls.CustomLabel lblSampleSize;
        private CustomControls.CustomComboBox cboAuditorPrices;
        private CustomControls.CustomLabel lblAuditorPrices;
        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtUnitCost;
        private CustomControls.CustomComboBox cboAuditorWeight;
        private CustomControls.CustomLabel lblAuditorWeight;
        private CustomControls.CustomLabel lblStarUnitProcessCharge;
        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtCostPerPound;
        private CustomControls.CustomLabel lblUnitProcessCharge;
        private CustomControls.CustomLabel lblCostPerPound;
        private CustomControls.CustomLabel lblStarPerLbProcessCharge;
        private CustomControls.CustomLabel lblUseDivisionsBulkProcessCharge;
        private CustomControls.CustomCheckBox chkUseDivisionsBulkProcessCharge;
        private CustomControls.CustomLabel lblTrackedItem;
        private CustomControls.CustomCheckBox chkTrackedItem;

    }
}