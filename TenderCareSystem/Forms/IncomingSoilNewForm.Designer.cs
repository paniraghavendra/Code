namespace TenderCareSystem.Forms
{
    partial class IncomingSoilNewForm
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
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnManualWtEntry = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnScale = new CustomControls.CustomButton(this.components);
            this.btnNextCart = new CustomControls.CustomButton(this.components);
            this.grpTimeRadios = new System.Windows.Forms.GroupBox();
            this.rdoPickupTimeCustom = new CustomControls.CustomRadioButton(this.components);
            this.rdoPickupTime3 = new CustomControls.CustomRadioButton(this.components);
            this.rdoPickupTime2 = new CustomControls.CustomRadioButton(this.components);
            this.rdoPickupTime1 = new CustomControls.CustomRadioButton(this.components);
            this.grpCarts = new System.Windows.Forms.GroupBox();
            this.lblUpdatedGrossWtValue = new CustomControls.CustomLabel(this.components);
            this.lblUpdatedGrossWt = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.btnSetup = new CustomControls.CustomButton(this.components);
            this.chkFinalCart = new CustomControls.CustomCheckBox(this.components);
            this.lblRFIDCode1 = new CustomControls.CustomLabel(this.components);
            this.btnManualCartID = new CustomControls.CustomButton(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.lblWaiting = new CustomControls.CustomLabel(this.components);
            this.btnEditCart = new CustomControls.CustomButton(this.components);
            this.lblHangerbarLine = new CustomControls.CustomLabel(this.components);
            this.lblCartID = new CustomControls.CustomLabel(this.components);
            this.lblTareNumber = new CustomControls.CustomLabel(this.components);
            this.lblTare = new CustomControls.CustomLabel(this.components);
            this.shpWheelTwo = new CustomControls.CustomLabel(this.components);
            this.shpWheelOne = new CustomControls.CustomLabel(this.components);
            this.lblTareWt = new CustomControls.CustomLabel(this.components);
            this.lblCartColor = new CustomControls.CustomLabel(this.components);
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
            this.btnSelectCustomerDivision = new CustomControls.CustomButton(this.components);
            this.btnSelectCustomer = new CustomControls.CustomButton(this.components);
            this.txtCartID = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.btnSelectCartID = new CustomControls.CustomButton(this.components);
            this.lblNetNumber = new CustomControls.CustomLabel(this.components);
            this.lblGrossNumber = new CustomControls.CustomLabel(this.components);
            this.lblNet = new CustomControls.CustomLabel(this.components);
            this.lblGross = new CustomControls.CustomLabel(this.components);
            this.grpPending = new System.Windows.Forms.GroupBox();
            this.btnChangeDivision = new CustomControls.CustomButton(this.components);
            this.lblCurrentTotalNetWt = new CustomControls.CustomLabel(this.components);
            this.lblCurrentTotalNetWtValue = new CustomControls.CustomLabel(this.components);
            this.btnSoilInComplete = new CustomControls.CustomButton(this.components);
            this.lblCurrentTotalCarts = new CustomControls.CustomLabel(this.components);
            this.lblCurrentTotalCartsValue = new CustomControls.CustomLabel(this.components);
            this.lblCurrentTotals = new CustomControls.CustomLabel(this.components);
            this.lblDailyTotalNetWt = new CustomControls.CustomLabel(this.components);
            this.lblDailyTotalNetWtValue = new CustomControls.CustomLabel(this.components);
            this.lblDailyTotalCarts = new CustomControls.CustomLabel(this.components);
            this.lblDailyTotalCartsValue = new CustomControls.CustomLabel(this.components);
            this.lblDailyTotals = new CustomControls.CustomLabel(this.components);
            this.dgvPending = new CustomControls.CustomDataGridView(this.components);
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.timerBlinkingText = new System.Windows.Forms.Timer(this.components);
            this.btnPause = new CustomControls.CustomButton(this.components);
            this.lblMode = new CustomControls.CustomLabel(this.components);
            this.lblHeading = new CustomControls.CustomLabel(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.grpTimeRadios.SuspendLayout();
            this.grpCarts.SuspendLayout();
            this.grpPending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.SuspendLayout();
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnManualWtEntry);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnScale);
            this.grpButtons.Controls.Add(this.btnNextCart);
            this.grpButtons.Location = new System.Drawing.Point(14, 527);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(548, 61);
            this.grpButtons.TabIndex = 6;
            this.grpButtons.TabStop = false;
            // 
            // btnManualWtEntry
            // 
            this.btnManualWtEntry.BackColor = System.Drawing.Color.LightCoral;
            this.btnManualWtEntry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManualWtEntry.Location = new System.Drawing.Point(10, 19);
            this.btnManualWtEntry.Name = "btnManualWtEntry";
            this.btnManualWtEntry.Size = new System.Drawing.Size(155, 29);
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
            this.btnCancel.Location = new System.Drawing.Point(443, 19);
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
            this.btnClose.Location = new System.Drawing.Point(353, 19);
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
            this.btnScale.Location = new System.Drawing.Point(173, 19);
            this.btnScale.Name = "btnScale";
            this.btnScale.Size = new System.Drawing.Size(82, 29);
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
            this.btnNextCart.Location = new System.Drawing.Point(263, 19);
            this.btnNextCart.Name = "btnNextCart";
            this.btnNextCart.Size = new System.Drawing.Size(82, 29);
            this.btnNextCart.TabIndex = 2;
            this.btnNextCart.Text = "&Next Cart";
            this.btnNextCart.UseVisualStyleBackColor = false;
            this.btnNextCart.EnabledChanged += new System.EventHandler(this.btnNextCart_EnabledChanged);
            this.btnNextCart.Click += new System.EventHandler(this.btnNextCart_Click);
            // 
            // grpTimeRadios
            // 
            this.grpTimeRadios.Controls.Add(this.rdoPickupTimeCustom);
            this.grpTimeRadios.Controls.Add(this.rdoPickupTime3);
            this.grpTimeRadios.Controls.Add(this.rdoPickupTime2);
            this.grpTimeRadios.Controls.Add(this.rdoPickupTime1);
            this.grpTimeRadios.Location = new System.Drawing.Point(103, 136);
            this.grpTimeRadios.Name = "grpTimeRadios";
            this.grpTimeRadios.Size = new System.Drawing.Size(325, 43);
            this.grpTimeRadios.TabIndex = 8;
            this.grpTimeRadios.TabStop = false;
            // 
            // rdoPickupTimeCustom
            // 
            this.rdoPickupTimeCustom.AutoSize = true;
            this.rdoPickupTimeCustom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPickupTimeCustom.Location = new System.Drawing.Point(13, 15);
            this.rdoPickupTimeCustom.Name = "rdoPickupTimeCustom";
            this.rdoPickupTimeCustom.Size = new System.Drawing.Size(67, 19);
            this.rdoPickupTimeCustom.TabIndex = 0;
            this.rdoPickupTimeCustom.Text = "Custom";
            this.rdoPickupTimeCustom.UseVisualStyleBackColor = true;
            // 
            // rdoPickupTime3
            // 
            this.rdoPickupTime3.AutoSize = true;
            this.rdoPickupTime3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPickupTime3.Location = new System.Drawing.Point(241, 15);
            this.rdoPickupTime3.Name = "rdoPickupTime3";
            this.rdoPickupTime3.Size = new System.Drawing.Size(70, 19);
            this.rdoPickupTime3.TabIndex = 3;
            this.rdoPickupTime3.Text = "1:00 AM";
            this.rdoPickupTime3.UseVisualStyleBackColor = true;
            this.rdoPickupTime3.CheckedChanged += new System.EventHandler(this.rdoPickupTime3_CheckedChanged);
            // 
            // rdoPickupTime2
            // 
            this.rdoPickupTime2.AutoSize = true;
            this.rdoPickupTime2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPickupTime2.Location = new System.Drawing.Point(165, 15);
            this.rdoPickupTime2.Name = "rdoPickupTime2";
            this.rdoPickupTime2.Size = new System.Drawing.Size(70, 19);
            this.rdoPickupTime2.TabIndex = 2;
            this.rdoPickupTime2.Text = "1:00 AM";
            this.rdoPickupTime2.UseVisualStyleBackColor = true;
            this.rdoPickupTime2.CheckedChanged += new System.EventHandler(this.rdoPickupTime2_CheckedChanged);
            // 
            // rdoPickupTime1
            // 
            this.rdoPickupTime1.AutoSize = true;
            this.rdoPickupTime1.Checked = true;
            this.rdoPickupTime1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPickupTime1.Location = new System.Drawing.Point(89, 15);
            this.rdoPickupTime1.Name = "rdoPickupTime1";
            this.rdoPickupTime1.Size = new System.Drawing.Size(70, 19);
            this.rdoPickupTime1.TabIndex = 1;
            this.rdoPickupTime1.TabStop = true;
            this.rdoPickupTime1.Text = "1:00 AM";
            this.rdoPickupTime1.UseVisualStyleBackColor = true;
            this.rdoPickupTime1.CheckedChanged += new System.EventHandler(this.rdoPickupTime1_CheckedChanged);
            // 
            // grpCarts
            // 
            this.grpCarts.Controls.Add(this.lblUpdatedGrossWtValue);
            this.grpCarts.Controls.Add(this.lblUpdatedGrossWt);
            this.grpCarts.Controls.Add(this.customLabel3);
            this.grpCarts.Controls.Add(this.btnSetup);
            this.grpCarts.Controls.Add(this.chkFinalCart);
            this.grpCarts.Controls.Add(this.lblRFIDCode1);
            this.grpCarts.Controls.Add(this.btnManualCartID);
            this.grpCarts.Controls.Add(this.customLabel1);
            this.grpCarts.Controls.Add(this.lblWaiting);
            this.grpCarts.Controls.Add(this.btnEditCart);
            this.grpCarts.Controls.Add(this.lblHangerbarLine);
            this.grpCarts.Controls.Add(this.lblCartID);
            this.grpCarts.Controls.Add(this.lblTareNumber);
            this.grpCarts.Controls.Add(this.lblTare);
            this.grpCarts.Controls.Add(this.shpWheelTwo);
            this.grpCarts.Controls.Add(this.shpWheelOne);
            this.grpCarts.Controls.Add(this.lblTareWt);
            this.grpCarts.Controls.Add(this.lblCartColor);
            this.grpCarts.Controls.Add(this.lblCartsLeftBehind);
            this.grpCarts.Controls.Add(this.txtCartsLeftBehind);
            this.grpCarts.Controls.Add(this.grpTimeRadios);
            this.grpCarts.Controls.Add(this.txtISNumber);
            this.grpCarts.Controls.Add(this.lblIncomingSoilNumber);
            this.grpCarts.Controls.Add(this.dtpPickupDate);
            this.grpCarts.Controls.Add(this.lblDate);
            this.grpCarts.Controls.Add(this.cboWeighmaster);
            this.grpCarts.Controls.Add(this.lblWeighmaster);
            this.grpCarts.Controls.Add(this.cboDriver);
            this.grpCarts.Controls.Add(this.lblDriver);
            this.grpCarts.Controls.Add(this.cboPickupTimeHrs);
            this.grpCarts.Controls.Add(this.cboPickupTimeMins);
            this.grpCarts.Controls.Add(this.lblPickupTime);
            this.grpCarts.Controls.Add(this.cboPickupTimeAmPm);
            this.grpCarts.Controls.Add(this.btnSelectCustomerDivision);
            this.grpCarts.Controls.Add(this.btnSelectCustomer);
            this.grpCarts.Controls.Add(this.txtCartID);
            this.grpCarts.Controls.Add(this.customLabel2);
            this.grpCarts.Controls.Add(this.btnSelectCartID);
            this.grpCarts.Controls.Add(this.lblNetNumber);
            this.grpCarts.Controls.Add(this.lblGrossNumber);
            this.grpCarts.Controls.Add(this.lblNet);
            this.grpCarts.Controls.Add(this.lblGross);
            this.grpCarts.Location = new System.Drawing.Point(14, 76);
            this.grpCarts.Name = "grpCarts";
            this.grpCarts.Size = new System.Drawing.Size(548, 445);
            this.grpCarts.TabIndex = 5;
            this.grpCarts.TabStop = false;
            // 
            // lblUpdatedGrossWtValue
            // 
            this.lblUpdatedGrossWtValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUpdatedGrossWtValue.Location = new System.Drawing.Point(350, 373);
            this.lblUpdatedGrossWtValue.Name = "lblUpdatedGrossWtValue";
            this.lblUpdatedGrossWtValue.Size = new System.Drawing.Size(73, 15);
            this.lblUpdatedGrossWtValue.TabIndex = 64;
            this.lblUpdatedGrossWtValue.Text = "<0>";
            this.lblUpdatedGrossWtValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUpdatedGrossWtValue.Visible = false;
            // 
            // lblUpdatedGrossWt
            // 
            this.lblUpdatedGrossWt.AutoSize = true;
            this.lblUpdatedGrossWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUpdatedGrossWt.Location = new System.Drawing.Point(232, 373);
            this.lblUpdatedGrossWt.Name = "lblUpdatedGrossWt";
            this.lblUpdatedGrossWt.Size = new System.Drawing.Size(115, 15);
            this.lblUpdatedGrossWt.TabIndex = 63;
            this.lblUpdatedGrossWt.Text = "Updated Gross Wt. :";
            this.lblUpdatedGrossWt.Visible = false;
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(67, 312);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(47, 15);
            this.customLabel3.TabIndex = 62;
            this.customLabel3.Text = "Cart ID:";
            // 
            // btnSetup
            // 
            this.btnSetup.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSetup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSetup.Location = new System.Drawing.Point(344, 263);
            this.btnSetup.Name = "btnSetup";
            this.btnSetup.Size = new System.Drawing.Size(79, 39);
            this.btnSetup.TabIndex = 60;
            this.btnSetup.Text = "&Setup";
            this.btnSetup.UseVisualStyleBackColor = false;
            this.btnSetup.EnabledChanged += new System.EventHandler(this.btnSetup_EnabledChanged);
            this.btnSetup.Click += new System.EventHandler(this.btnSetup_Click);
            // 
            // chkFinalCart
            // 
            this.chkFinalCart.AutoSize = true;
            this.chkFinalCart.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkFinalCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkFinalCart.Location = new System.Drawing.Point(10, 420);
            this.chkFinalCart.Name = "chkFinalCart";
            this.chkFinalCart.Size = new System.Drawing.Size(220, 19);
            this.chkFinalCart.TabIndex = 53;
            this.chkFinalCart.Text = "Remain in Keyboard/mouse mode :";
            this.chkFinalCart.UseVisualStyleBackColor = true;
            this.chkFinalCart.Visible = false;
            // 
            // lblRFIDCode1
            // 
            this.lblRFIDCode1.AutoSize = true;
            this.lblRFIDCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRFIDCode1.Location = new System.Drawing.Point(240, 337);
            this.lblRFIDCode1.Name = "lblRFIDCode1";
            this.lblRFIDCode1.Size = new System.Drawing.Size(142, 29);
            this.lblRFIDCode1.TabIndex = 50;
            this.lblRFIDCode1.Text = "RFID Code";
            // 
            // btnManualCartID
            // 
            this.btnManualCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnManualCartID.Location = new System.Drawing.Point(244, 304);
            this.btnManualCartID.Name = "btnManualCartID";
            this.btnManualCartID.Size = new System.Drawing.Size(108, 25);
            this.btnManualCartID.TabIndex = 47;
            this.btnManualCartID.Text = "Manual Cart ID #";
            this.btnManualCartID.Click += new System.EventHandler(this.btnManualCartID_Click);
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(123, 279);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 46;
            this.customLabel1.Text = "*";
            // 
            // lblWaiting
            // 
            this.lblWaiting.AutoSize = true;
            this.lblWaiting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblWaiting.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWaiting.ForeColor = System.Drawing.SystemColors.Window;
            this.lblWaiting.Location = new System.Drawing.Point(3, 9);
            this.lblWaiting.Name = "lblWaiting";
            this.lblWaiting.Size = new System.Drawing.Size(290, 25);
            this.lblWaiting.TabIndex = 0;
            this.lblWaiting.Text = "Set up Pick-up Information";
            this.lblWaiting.Visible = false;
            // 
            // btnEditCart
            // 
            this.btnEditCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditCart.Location = new System.Drawing.Point(353, 304);
            this.btnEditCart.Name = "btnEditCart";
            this.btnEditCart.Size = new System.Drawing.Size(70, 25);
            this.btnEditCart.TabIndex = 22;
            this.btnEditCart.Text = "&Edit Cart";
            this.btnEditCart.Click += new System.EventHandler(this.btnEditCart_Click);
            // 
            // lblHangerbarLine
            // 
            this.lblHangerbarLine.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblHangerbarLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHangerbarLine.Location = new System.Drawing.Point(431, 217);
            this.lblHangerbarLine.Name = "lblHangerbarLine";
            this.lblHangerbarLine.Size = new System.Drawing.Size(100, 3);
            this.lblHangerbarLine.TabIndex = 29;
            this.lblHangerbarLine.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCartID
            // 
            this.lblCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartID.Location = new System.Drawing.Point(432, 230);
            this.lblCartID.Name = "lblCartID";
            this.lblCartID.Size = new System.Drawing.Size(47, 15);
            this.lblCartID.TabIndex = 30;
            this.lblCartID.Text = "<0>";
            this.lblCartID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTareNumber
            // 
            this.lblTareNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareNumber.Location = new System.Drawing.Point(126, 369);
            this.lblTareNumber.Name = "lblTareNumber";
            this.lblTareNumber.Size = new System.Drawing.Size(61, 15);
            this.lblTareNumber.TabIndex = 26;
            this.lblTareNumber.Text = "<0>";
            this.lblTareNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTare
            // 
            this.lblTare.AutoSize = true;
            this.lblTare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTare.Location = new System.Drawing.Point(79, 369);
            this.lblTare.Name = "lblTare";
            this.lblTare.Size = new System.Drawing.Size(35, 15);
            this.lblTare.TabIndex = 25;
            this.lblTare.Text = "Tare:";
            // 
            // shpWheelTwo
            // 
            this.shpWheelTwo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shpWheelTwo.Location = new System.Drawing.Point(483, 352);
            this.shpWheelTwo.Name = "shpWheelTwo";
            this.shpWheelTwo.Size = new System.Drawing.Size(35, 26);
            this.shpWheelTwo.TabIndex = 34;
            this.shpWheelTwo.Text = "O";
            this.shpWheelTwo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // shpWheelOne
            // 
            this.shpWheelOne.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shpWheelOne.Location = new System.Drawing.Point(444, 352);
            this.shpWheelOne.Name = "shpWheelOne";
            this.shpWheelOne.Size = new System.Drawing.Size(35, 26);
            this.shpWheelOne.TabIndex = 33;
            this.shpWheelOne.Text = "O";
            this.shpWheelOne.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTareWt
            // 
            this.lblTareWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareWt.Location = new System.Drawing.Point(483, 230);
            this.lblTareWt.Name = "lblTareWt";
            this.lblTareWt.Size = new System.Drawing.Size(47, 15);
            this.lblTareWt.TabIndex = 31;
            this.lblTareWt.Text = "<0>";
            this.lblTareWt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCartColor
            // 
            this.lblCartColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartColor.Location = new System.Drawing.Point(431, 227);
            this.lblCartColor.Name = "lblCartColor";
            this.lblCartColor.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCartColor.Size = new System.Drawing.Size(100, 125);
            this.lblCartColor.TabIndex = 32;
            this.lblCartColor.Text = "<>";
            this.lblCartColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCartsLeftBehind
            // 
            this.lblCartsLeftBehind.AutoSize = true;
            this.lblCartsLeftBehind.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartsLeftBehind.Location = new System.Drawing.Point(19, 279);
            this.lblCartsLeftBehind.Name = "lblCartsLeftBehind";
            this.lblCartsLeftBehind.Size = new System.Drawing.Size(109, 15);
            this.lblCartsLeftBehind.TabIndex = 16;
            this.lblCartsLeftBehind.Text = "Carts Left Behind  :";
            // 
            // txtCartsLeftBehind
            // 
            this.txtCartsLeftBehind.Location = new System.Drawing.Point(142, 277);
            this.txtCartsLeftBehind.MaxLength = 3;
            this.txtCartsLeftBehind.Name = "txtCartsLeftBehind";
            this.txtCartsLeftBehind.Size = new System.Drawing.Size(45, 20);
            this.txtCartsLeftBehind.TabIndex = 18;
            this.txtCartsLeftBehind.Text = "0";
            this.txtCartsLeftBehind.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtISNumber
            // 
            this.txtISNumber.Location = new System.Drawing.Point(103, 51);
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
            this.lblIncomingSoilNumber.Location = new System.Drawing.Point(33, 52);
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
            this.dtpPickupDate.Location = new System.Drawing.Point(336, 50);
            this.dtpPickupDate.Name = "dtpPickupDate";
            this.dtpPickupDate.Size = new System.Drawing.Size(92, 21);
            this.dtpPickupDate.TabIndex = 4;
            this.dtpPickupDate.ValueChanged += new System.EventHandler(this.dtpPickupDate_ValueChanged);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDate.Location = new System.Drawing.Point(247, 52);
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
            this.cboWeighmaster.Location = new System.Drawing.Point(142, 218);
            this.cboWeighmaster.Name = "cboWeighmaster";
            this.cboWeighmaster.Size = new System.Drawing.Size(193, 23);
            this.cboWeighmaster.TabIndex = 13;
            this.cboWeighmaster.SelectionChangeCommitted += new System.EventHandler(this.cboWeighmaster_SelectionChangeCommitted);
            // 
            // lblWeighmaster
            // 
            this.lblWeighmaster.AutoSize = true;
            this.lblWeighmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeighmaster.Location = new System.Drawing.Point(42, 221);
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
            this.cboDriver.Location = new System.Drawing.Point(142, 247);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new System.Drawing.Size(193, 23);
            this.cboDriver.TabIndex = 15;
            this.cboDriver.SelectionChangeCommitted += new System.EventHandler(this.cboDriver_SelectionChangeCommitted);
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(83, 250);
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
            "12"});
            this.cboPickupTimeHrs.Location = new System.Drawing.Point(142, 188);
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
            this.cboPickupTimeMins.Location = new System.Drawing.Point(193, 188);
            this.cboPickupTimeMins.Name = "cboPickupTimeMins";
            this.cboPickupTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboPickupTimeMins.TabIndex = 10;
            this.cboPickupTimeMins.SelectionChangeCommitted += new System.EventHandler(this.cboPickupTimeMins_SelectionChangeCommitted);
            // 
            // lblPickupTime
            // 
            this.lblPickupTime.AutoSize = true;
            this.lblPickupTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickupTime.Location = new System.Drawing.Point(12, 141);
            this.lblPickupTime.Name = "lblPickupTime";
            this.lblPickupTime.Size = new System.Drawing.Size(85, 15);
            this.lblPickupTime.TabIndex = 7;
            this.lblPickupTime.Text = "Pick-up Time :";
            // 
            // cboPickupTimeAmPm
            // 
            this.cboPickupTimeAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPickupTimeAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPickupTimeAmPm.FormattingEnabled = true;
            this.cboPickupTimeAmPm.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cboPickupTimeAmPm.Location = new System.Drawing.Point(244, 188);
            this.cboPickupTimeAmPm.Name = "cboPickupTimeAmPm";
            this.cboPickupTimeAmPm.Size = new System.Drawing.Size(45, 23);
            this.cboPickupTimeAmPm.TabIndex = 11;
            this.cboPickupTimeAmPm.SelectionChangeCommitted += new System.EventHandler(this.cboPickupTimeAmPm_SelectionChangeCommitted);
            // 
            // btnSelectCustomerDivision
            // 
            this.btnSelectCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomerDivision.Location = new System.Drawing.Point(103, 111);
            this.btnSelectCustomerDivision.Name = "btnSelectCustomerDivision";
            this.btnSelectCustomerDivision.Size = new System.Drawing.Size(325, 25);
            this.btnSelectCustomerDivision.TabIndex = 6;
            this.btnSelectCustomerDivision.Text = "Select &Customer Division";
            this.btnSelectCustomerDivision.Click += new System.EventHandler(this.btnSelectCustomerDivision_Click);
            // 
            // btnSelectCustomer
            // 
            this.btnSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomer.Location = new System.Drawing.Point(103, 77);
            this.btnSelectCustomer.Name = "btnSelectCustomer";
            this.btnSelectCustomer.Size = new System.Drawing.Size(325, 25);
            this.btnSelectCustomer.TabIndex = 5;
            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomer.Click += new System.EventHandler(this.btnSelectCustomer_Click);
            // 
            // txtCartID
            // 
            this.txtCartID.Location = new System.Drawing.Point(142, 309);
            this.txtCartID.Name = "txtCartID";
            this.txtCartID.Size = new System.Drawing.Size(96, 20);
            this.txtCartID.TabIndex = 21;
            this.txtCartID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCartID.TextChanged += new System.EventHandler(this.txtCartID_TextChanged);
            this.txtCartID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCartID_KeyDown);
            this.txtCartID.Leave += new System.EventHandler(this.txtCartID_Leave);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(123, 309);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 20;
            this.customLabel2.Text = "*";
            // 
            // btnSelectCartID
            // 
            this.btnSelectCartID.BackColor = System.Drawing.Color.Magenta;
            this.btnSelectCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectCartID.Location = new System.Drawing.Point(8, 185);
            this.btnSelectCartID.Name = "btnSelectCartID";
            this.btnSelectCartID.Size = new System.Drawing.Size(95, 36);
            this.btnSelectCartID.TabIndex = 19;
            this.btnSelectCartID.Text = "Cart ID#";
            this.btnSelectCartID.UseVisualStyleBackColor = false;
            this.btnSelectCartID.Visible = false;
            this.btnSelectCartID.EnabledChanged += new System.EventHandler(this.btnSelectCartID_EnabledChanged);
            this.btnSelectCartID.Click += new System.EventHandler(this.btnSelectCartID_Click);
            // 
            // lblNetNumber
            // 
            this.lblNetNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNetNumber.Location = new System.Drawing.Point(126, 395);
            this.lblNetNumber.Name = "lblNetNumber";
            this.lblNetNumber.Size = new System.Drawing.Size(61, 15);
            this.lblNetNumber.TabIndex = 28;
            this.lblNetNumber.Text = "<0>";
            this.lblNetNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGrossNumber
            // 
            this.lblGrossNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGrossNumber.Location = new System.Drawing.Point(126, 342);
            this.lblGrossNumber.Name = "lblGrossNumber";
            this.lblGrossNumber.Size = new System.Drawing.Size(61, 15);
            this.lblGrossNumber.TabIndex = 24;
            this.lblGrossNumber.Text = "<0>";
            this.lblGrossNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNet
            // 
            this.lblNet.AutoSize = true;
            this.lblNet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNet.Location = new System.Drawing.Point(85, 395);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(29, 15);
            this.lblNet.TabIndex = 27;
            this.lblNet.Text = "Net:";
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGross.Location = new System.Drawing.Point(72, 342);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(42, 15);
            this.lblGross.TabIndex = 23;
            this.lblGross.Text = "Gross:";
            // 
            // grpPending
            // 
            this.grpPending.Controls.Add(this.btnChangeDivision);
            this.grpPending.Controls.Add(this.lblCurrentTotalNetWt);
            this.grpPending.Controls.Add(this.lblCurrentTotalNetWtValue);
            this.grpPending.Controls.Add(this.btnSoilInComplete);
            this.grpPending.Controls.Add(this.lblCurrentTotalCarts);
            this.grpPending.Controls.Add(this.lblCurrentTotalCartsValue);
            this.grpPending.Controls.Add(this.lblCurrentTotals);
            this.grpPending.Controls.Add(this.lblDailyTotalNetWt);
            this.grpPending.Controls.Add(this.lblDailyTotalNetWtValue);
            this.grpPending.Controls.Add(this.lblDailyTotalCarts);
            this.grpPending.Controls.Add(this.lblDailyTotalCartsValue);
            this.grpPending.Controls.Add(this.lblDailyTotals);
            this.grpPending.Controls.Add(this.dgvPending);
            this.grpPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPending.Location = new System.Drawing.Point(577, 10);
            this.grpPending.Name = "grpPending";
            this.grpPending.Size = new System.Drawing.Size(659, 578);
            this.grpPending.TabIndex = 7;
            this.grpPending.TabStop = false;
            this.grpPending.Text = "Pending Carts";
            // 
            // btnChangeDivision
            // 
            this.btnChangeDivision.BackColor = System.Drawing.Color.GreenYellow;
            this.btnChangeDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangeDivision.Location = new System.Drawing.Point(332, 535);
            this.btnChangeDivision.Name = "btnChangeDivision";
            this.btnChangeDivision.Size = new System.Drawing.Size(139, 29);
            this.btnChangeDivision.TabIndex = 12;
            this.btnChangeDivision.Text = "Change Division";
            this.btnChangeDivision.UseVisualStyleBackColor = false;
            this.btnChangeDivision.EnabledChanged += new System.EventHandler(this.btnChangeDivision_EnabledChanged);
            this.btnChangeDivision.Click += new System.EventHandler(this.btnChangeDivision_Click);
            // 
            // lblCurrentTotalNetWt
            // 
            this.lblCurrentTotalNetWt.AutoSize = true;
            this.lblCurrentTotalNetWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCurrentTotalNetWt.Location = new System.Drawing.Point(337, 476);
            this.lblCurrentTotalNetWt.Name = "lblCurrentTotalNetWt";
            this.lblCurrentTotalNetWt.Size = new System.Drawing.Size(82, 15);
            this.lblCurrentTotalNetWt.TabIndex = 4;
            this.lblCurrentTotalNetWt.Text = "Total Net Wt. :";
            // 
            // lblCurrentTotalNetWtValue
            // 
            this.lblCurrentTotalNetWtValue.AutoSize = true;
            this.lblCurrentTotalNetWtValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCurrentTotalNetWtValue.Location = new System.Drawing.Point(424, 476);
            this.lblCurrentTotalNetWtValue.Name = "lblCurrentTotalNetWtValue";
            this.lblCurrentTotalNetWtValue.Size = new System.Drawing.Size(14, 15);
            this.lblCurrentTotalNetWtValue.TabIndex = 5;
            this.lblCurrentTotalNetWtValue.Text = "0";
            this.lblCurrentTotalNetWtValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSoilInComplete
            // 
            this.btnSoilInComplete.BackColor = System.Drawing.Color.Lime;
            this.btnSoilInComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSoilInComplete.Location = new System.Drawing.Point(187, 535);
            this.btnSoilInComplete.Name = "btnSoilInComplete";
            this.btnSoilInComplete.Size = new System.Drawing.Size(139, 29);
            this.btnSoilInComplete.TabIndex = 11;
            this.btnSoilInComplete.Text = "Soil In Complete";
            this.btnSoilInComplete.UseVisualStyleBackColor = false;
            this.btnSoilInComplete.EnabledChanged += new System.EventHandler(this.btnSoilInComplete_EnabledChanged);
            this.btnSoilInComplete.Click += new System.EventHandler(this.btnSoilInComplete_Click);
            // 
            // lblCurrentTotalCarts
            // 
            this.lblCurrentTotalCarts.AutoSize = true;
            this.lblCurrentTotalCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCurrentTotalCarts.Location = new System.Drawing.Point(128, 476);
            this.lblCurrentTotalCarts.Name = "lblCurrentTotalCarts";
            this.lblCurrentTotalCarts.Size = new System.Drawing.Size(71, 15);
            this.lblCurrentTotalCarts.TabIndex = 2;
            this.lblCurrentTotalCarts.Text = "Total Carts :";
            // 
            // lblCurrentTotalCartsValue
            // 
            this.lblCurrentTotalCartsValue.AutoSize = true;
            this.lblCurrentTotalCartsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCurrentTotalCartsValue.Location = new System.Drawing.Point(204, 476);
            this.lblCurrentTotalCartsValue.Name = "lblCurrentTotalCartsValue";
            this.lblCurrentTotalCartsValue.Size = new System.Drawing.Size(14, 15);
            this.lblCurrentTotalCartsValue.TabIndex = 3;
            this.lblCurrentTotalCartsValue.Text = "0";
            this.lblCurrentTotalCartsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCurrentTotals
            // 
            this.lblCurrentTotals.AutoSize = true;
            this.lblCurrentTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentTotals.Location = new System.Drawing.Point(20, 476);
            this.lblCurrentTotals.Name = "lblCurrentTotals";
            this.lblCurrentTotals.Size = new System.Drawing.Size(106, 15);
            this.lblCurrentTotals.TabIndex = 1;
            this.lblCurrentTotals.Text = "Current Pick-up";
            // 
            // lblDailyTotalNetWt
            // 
            this.lblDailyTotalNetWt.AutoSize = true;
            this.lblDailyTotalNetWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDailyTotalNetWt.Location = new System.Drawing.Point(337, 499);
            this.lblDailyTotalNetWt.Name = "lblDailyTotalNetWt";
            this.lblDailyTotalNetWt.Size = new System.Drawing.Size(82, 15);
            this.lblDailyTotalNetWt.TabIndex = 9;
            this.lblDailyTotalNetWt.Text = "Total Net Wt. :";
            // 
            // lblDailyTotalNetWtValue
            // 
            this.lblDailyTotalNetWtValue.AutoSize = true;
            this.lblDailyTotalNetWtValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDailyTotalNetWtValue.Location = new System.Drawing.Point(424, 499);
            this.lblDailyTotalNetWtValue.Name = "lblDailyTotalNetWtValue";
            this.lblDailyTotalNetWtValue.Size = new System.Drawing.Size(14, 15);
            this.lblDailyTotalNetWtValue.TabIndex = 10;
            this.lblDailyTotalNetWtValue.Text = "0";
            this.lblDailyTotalNetWtValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDailyTotalCarts
            // 
            this.lblDailyTotalCarts.AutoSize = true;
            this.lblDailyTotalCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDailyTotalCarts.Location = new System.Drawing.Point(128, 499);
            this.lblDailyTotalCarts.Name = "lblDailyTotalCarts";
            this.lblDailyTotalCarts.Size = new System.Drawing.Size(71, 15);
            this.lblDailyTotalCarts.TabIndex = 7;
            this.lblDailyTotalCarts.Text = "Total Carts :";
            // 
            // lblDailyTotalCartsValue
            // 
            this.lblDailyTotalCartsValue.AutoSize = true;
            this.lblDailyTotalCartsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDailyTotalCartsValue.Location = new System.Drawing.Point(204, 499);
            this.lblDailyTotalCartsValue.Name = "lblDailyTotalCartsValue";
            this.lblDailyTotalCartsValue.Size = new System.Drawing.Size(14, 15);
            this.lblDailyTotalCartsValue.TabIndex = 8;
            this.lblDailyTotalCartsValue.Text = "0";
            this.lblDailyTotalCartsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDailyTotals
            // 
            this.lblDailyTotals.AutoSize = true;
            this.lblDailyTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDailyTotals.Location = new System.Drawing.Point(20, 499);
            this.lblDailyTotals.Name = "lblDailyTotals";
            this.lblDailyTotals.Size = new System.Drawing.Size(82, 15);
            this.lblDailyTotals.TabIndex = 6;
            this.lblDailyTotals.Text = "Daily Totals";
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
            this.dgvPending.Location = new System.Drawing.Point(19, 27);
            this.dgvPending.MultiSelect = false;
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.ReadOnly = true;
            this.dgvPending.RowHeadersVisible = false;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(623, 427);
            this.dgvPending.TabIndex = 0;
            this.dgvPending.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPending_CellClick);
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
            // timerBlinkingText
            // 
            this.timerBlinkingText.Interval = 500;
            this.timerBlinkingText.Tick += new System.EventHandler(this.timerBlinkingText_Tick);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.SystemColors.Control;
            this.btnPause.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.ForeColor = System.Drawing.Color.IndianRed;
            this.btnPause.Location = new System.Drawing.Point(457, 18);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(88, 52);
            this.btnPause.TabIndex = 23;
            this.btnPause.Text = "II &Pause";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.ForeColor = System.Drawing.Color.Black;
            this.lblMode.Location = new System.Drawing.Point(6, 37);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(111, 24);
            this.lblMode.TabIndex = 9;
            this.lblMode.Text = "Mode : KM";
            this.lblMode.Visible = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.IndianRed;
            this.lblHeading.Location = new System.Drawing.Point(113, 18);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(324, 55);
            this.lblHeading.TabIndex = 4;
            this.lblHeading.Text = "Incoming Soil";
            // 
            // IncomingSoilNewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1249, 601);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCarts);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.grpPending);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IncomingSoilNewForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "s";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.IncomingSoilNewForm_FormClosing);
            this.Load += new System.EventHandler(this.IncomingSoilNewForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.IncomingSoilNewForm_KeyDown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.IncomingSoilNewForm_MouseClick);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.IncomingSoilNewForm_MouseMove);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.grpTimeRadios.ResumeLayout(false);
            this.grpTimeRadios.PerformLayout();
            this.grpCarts.ResumeLayout(false);
            this.grpCarts.PerformLayout();
            this.grpPending.ResumeLayout(false);
            this.grpPending.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomButton btnNextCart;
        private CustomControls.CustomButton btnSoilInComplete;
        private CustomControls.CustomLabel lblDate;
        private CustomControls.CustomLabel lblCurrentTotalCarts;
        private CustomControls.CustomLabel lblCurrentTotalCartsValue;
        private CustomControls.CustomComboBox cboWeighmaster;
        private CustomControls.CustomLabel lblCurrentTotals;
        private CustomControls.CustomLabel lblDailyTotalNetWt;
        private CustomControls.CustomLabel lblDailyTotalNetWtValue;
        private CustomControls.CustomDateTimePicker dtpPickupDate;
        private CustomControls.CustomLabel lblIncomingSoilNumber;
        private CustomControls.CustomLabel lblDailyTotalCarts;
        private CustomControls.CustomLabel lblDailyTotalCartsValue;
        private CustomControls.CustomLabel lblDailyTotals;
        private CustomControls.CustomLabel lblWeighmaster;
        private CustomControls.CustomComboBox cboDriver;
        private CustomControls.CustomLabel lblDriver;
        private CustomControls.CustomDataGridView dgvPending;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnManualWtEntry;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnScale;
        private System.Windows.Forms.GroupBox grpCarts;
        private CustomControls.CustomLabel lblRFIDCode1;
        private CustomControls.CustomButton btnManualCartID;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel lblWaiting;
        private CustomControls.CustomButton btnEditCart;
        private CustomControls.CustomLabel lblHangerbarLine;
        private CustomControls.CustomLabel lblCartID;
        private CustomControls.CustomLabel lblTareNumber;
        private CustomControls.CustomLabel lblTare;
        private CustomControls.CustomLabel shpWheelTwo;
        private CustomControls.CustomLabel shpWheelOne;
        private CustomControls.CustomLabel lblTareWt;
        private CustomControls.CustomLabel lblCartColor;
        private CustomControls.CustomLabel lblCartsLeftBehind;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtCartsLeftBehind;
        private System.Windows.Forms.GroupBox grpTimeRadios;
        private CustomControls.CustomRadioButton rdoPickupTimeCustom;
        private CustomControls.CustomRadioButton rdoPickupTime3;
        private CustomControls.CustomRadioButton rdoPickupTime2;
        private CustomControls.CustomRadioButton rdoPickupTime1;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtISNumber;
        private CustomControls.CustomComboBox cboPickupTimeHrs;
        private CustomControls.CustomComboBox cboPickupTimeMins;
        private CustomControls.CustomLabel lblPickupTime;
        private CustomControls.CustomComboBox cboPickupTimeAmPm;
        private CustomControls.CustomButton btnSelectCustomerDivision;
        private CustomControls.CustomButton btnSelectCustomer;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtCartID;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomButton btnSelectCartID;
        private CustomControls.CustomLabel lblNetNumber;
        private CustomControls.CustomLabel lblGrossNumber;
        private CustomControls.CustomLabel lblNet;
        private CustomControls.CustomLabel lblGross;
        private CustomControls.CustomLabel lblHeading;
        private System.Windows.Forms.GroupBox grpPending;
        private CustomControls.CustomLabel lblCurrentTotalNetWt;
        private CustomControls.CustomLabel lblCurrentTotalNetWtValue;
        private CustomControls.CustomCheckBox chkFinalCart;
        private CustomControls.CustomLabel lblMode;
        private CustomControls.CustomButton btnSetup;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel lblUpdatedGrossWtValue;
        private CustomControls.CustomLabel lblUpdatedGrossWt;
        private CustomControls.CustomButton btnPause;
        private System.Windows.Forms.Timer timerBlinkingText;
        private CustomControls.CustomButton btnChangeDivision;
    }
}