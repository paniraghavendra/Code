namespace TenderCareSystem.Forms
{
    partial class SoilInProcessCartsForm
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
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblRFIDCode1 = new CustomControls.CustomLabel(this.components);
            this.dgvPending = new CustomControls.CustomDataGridView(this.components);
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.timerBlinkingText = new System.Windows.Forms.Timer(this.components);
            this.lblHangerbarLine = new CustomControls.CustomLabel(this.components);
            this.lblCartID = new CustomControls.CustomLabel(this.components);
            this.lblTareNumber = new CustomControls.CustomLabel(this.components);
            this.lblTare = new CustomControls.CustomLabel(this.components);
            this.btnPause = new CustomControls.CustomButton(this.components);
            this.shpWheelTwo = new CustomControls.CustomLabel(this.components);
            this.shpWheelOne = new CustomControls.CustomLabel(this.components);
            this.lblTareWt = new CustomControls.CustomLabel(this.components);
            this.lblCartColor = new CustomControls.CustomLabel(this.components);
            this.grpPending = new System.Windows.Forms.GroupBox();
            this.btnChangeDivision = new CustomControls.CustomButton(this.components);
            this.btnProcessSoilIn = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnManualWtEntry = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnScale = new CustomControls.CustomButton(this.components);
            this.btnNextCart = new CustomControls.CustomButton(this.components);
            this.grpCarts = new System.Windows.Forms.GroupBox();
            this.btnSelectCustomerDivision = new CustomControls.CustomButton(this.components);
            this.btnSelectCustomer = new CustomControls.CustomButton(this.components);
            this.txtCartID = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.lblNetNumber = new CustomControls.CustomLabel(this.components);
            this.lblGrossNumber = new CustomControls.CustomLabel(this.components);
            this.lblNet = new CustomControls.CustomLabel(this.components);
            this.lblGross = new CustomControls.CustomLabel(this.components);
            this.lblHeading = new CustomControls.CustomLabel(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.grpPending.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.grpCarts.SuspendLayout();
            this.SuspendLayout();
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(51, 97);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(47, 15);
            this.customLabel3.TabIndex = 2;
            this.customLabel3.Text = "Cart ID:";
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // lblRFIDCode1
            // 
            this.lblRFIDCode1.AutoSize = true;
            this.lblRFIDCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRFIDCode1.Location = new System.Drawing.Point(228, 90);
            this.lblRFIDCode1.Name = "lblRFIDCode1";
            this.lblRFIDCode1.Size = new System.Drawing.Size(142, 29);
            this.lblRFIDCode1.TabIndex = 5;
            this.lblRFIDCode1.Text = "RFID Code";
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
            this.dgvPending.Size = new System.Drawing.Size(624, 248);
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
            // 
            // lblHangerbarLine
            // 
            this.lblHangerbarLine.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblHangerbarLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHangerbarLine.Location = new System.Drawing.Point(427, 34);
            this.lblHangerbarLine.Name = "lblHangerbarLine";
            this.lblHangerbarLine.Size = new System.Drawing.Size(100, 3);
            this.lblHangerbarLine.TabIndex = 12;
            this.lblHangerbarLine.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCartID
            // 
            this.lblCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartID.Location = new System.Drawing.Point(428, 47);
            this.lblCartID.Name = "lblCartID";
            this.lblCartID.Size = new System.Drawing.Size(47, 15);
            this.lblCartID.TabIndex = 13;
            this.lblCartID.Text = "<0>";
            this.lblCartID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTareNumber
            // 
            this.lblTareNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareNumber.Location = new System.Drawing.Point(110, 154);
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
            this.lblTare.Location = new System.Drawing.Point(63, 154);
            this.lblTare.Name = "lblTare";
            this.lblTare.Size = new System.Drawing.Size(35, 15);
            this.lblTare.TabIndex = 8;
            this.lblTare.Text = "Tare:";
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.SystemColors.Control;
            this.btnPause.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.ForeColor = System.Drawing.Color.IndianRed;
            this.btnPause.Location = new System.Drawing.Point(460, 19);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(88, 52);
            this.btnPause.TabIndex = 4;
            this.btnPause.Text = "II &Pause";
            this.btnPause.UseVisualStyleBackColor = false;
            // 
            // shpWheelTwo
            // 
            this.shpWheelTwo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shpWheelTwo.Location = new System.Drawing.Point(479, 169);
            this.shpWheelTwo.Name = "shpWheelTwo";
            this.shpWheelTwo.Size = new System.Drawing.Size(35, 26);
            this.shpWheelTwo.TabIndex = 17;
            this.shpWheelTwo.Text = "O";
            this.shpWheelTwo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // shpWheelOne
            // 
            this.shpWheelOne.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shpWheelOne.Location = new System.Drawing.Point(440, 169);
            this.shpWheelOne.Name = "shpWheelOne";
            this.shpWheelOne.Size = new System.Drawing.Size(35, 26);
            this.shpWheelOne.TabIndex = 16;
            this.shpWheelOne.Text = "O";
            this.shpWheelOne.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTareWt
            // 
            this.lblTareWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareWt.Location = new System.Drawing.Point(479, 47);
            this.lblTareWt.Name = "lblTareWt";
            this.lblTareWt.Size = new System.Drawing.Size(47, 15);
            this.lblTareWt.TabIndex = 14;
            this.lblTareWt.Text = "<0>";
            this.lblTareWt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCartColor
            // 
            this.lblCartColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartColor.Location = new System.Drawing.Point(427, 44);
            this.lblCartColor.Name = "lblCartColor";
            this.lblCartColor.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCartColor.Size = new System.Drawing.Size(100, 125);
            this.lblCartColor.TabIndex = 15;
            this.lblCartColor.Text = "<>";
            this.lblCartColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpPending
            // 
            this.grpPending.Controls.Add(this.btnChangeDivision);
            this.grpPending.Controls.Add(this.btnProcessSoilIn);
            this.grpPending.Controls.Add(this.dgvPending);
            this.grpPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPending.Location = new System.Drawing.Point(580, 11);
            this.grpPending.Name = "grpPending";
            this.grpPending.Size = new System.Drawing.Size(660, 342);
            this.grpPending.TabIndex = 3;
            this.grpPending.TabStop = false;
            this.grpPending.Text = "Pending Carts";
            // 
            // btnChangeDivision
            // 
            this.btnChangeDivision.BackColor = System.Drawing.Color.GreenYellow;
            this.btnChangeDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangeDivision.Location = new System.Drawing.Point(352, 291);
            this.btnChangeDivision.Name = "btnChangeDivision";
            this.btnChangeDivision.Size = new System.Drawing.Size(139, 29);
            this.btnChangeDivision.TabIndex = 13;
            this.btnChangeDivision.Text = "Change Division";
            this.btnChangeDivision.UseVisualStyleBackColor = false;
            this.btnChangeDivision.EnabledChanged += new System.EventHandler(this.btnChangeDivision_EnabledChanged);
            this.btnChangeDivision.Click += new System.EventHandler(this.btnChangeDivision_Click);
            // 
            // btnProcessSoilIn
            // 
            this.btnProcessSoilIn.BackColor = System.Drawing.Color.Lime;
            this.btnProcessSoilIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcessSoilIn.Location = new System.Drawing.Point(169, 291);
            this.btnProcessSoilIn.Name = "btnProcessSoilIn";
            this.btnProcessSoilIn.Size = new System.Drawing.Size(174, 29);
            this.btnProcessSoilIn.TabIndex = 1;
            this.btnProcessSoilIn.Text = "Pick-up Completed";
            this.btnProcessSoilIn.UseVisualStyleBackColor = false;
            this.btnProcessSoilIn.EnabledChanged += new System.EventHandler(this.btnProcessSoilIn_EnabledChanged);
            this.btnProcessSoilIn.Click += new System.EventHandler(this.btnProcessSoilIn_Click);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnManualWtEntry);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnScale);
            this.grpButtons.Controls.Add(this.btnNextCart);
            this.grpButtons.Location = new System.Drawing.Point(17, 292);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(548, 61);
            this.grpButtons.TabIndex = 2;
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
            this.btnScale.Enabled = false;
            this.btnScale.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnScale.Location = new System.Drawing.Point(173, 19);
            this.btnScale.Name = "btnScale";
            this.btnScale.Size = new System.Drawing.Size(82, 29);
            this.btnScale.TabIndex = 1;
            this.btnScale.Text = "Sc&ale";
            this.btnScale.UseVisualStyleBackColor = false;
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
            // grpCarts
            // 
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
            this.grpCarts.Location = new System.Drawing.Point(17, 77);
            this.grpCarts.Name = "grpCarts";
            this.grpCarts.Size = new System.Drawing.Size(548, 209);
            this.grpCarts.TabIndex = 1;
            this.grpCarts.TabStop = false;
            // 
            // btnSelectCustomerDivision
            // 
            this.btnSelectCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomerDivision.Location = new System.Drawing.Point(21, 53);
            this.btnSelectCustomerDivision.Name = "btnSelectCustomerDivision";
            this.btnSelectCustomerDivision.Size = new System.Drawing.Size(325, 25);
            this.btnSelectCustomerDivision.TabIndex = 1;
            this.btnSelectCustomerDivision.Text = "Select &Customer Division";
            this.btnSelectCustomerDivision.Click += new System.EventHandler(this.btnSelectCustomerDivision_Click);
            // 
            // btnSelectCustomer
            // 
            this.btnSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomer.Location = new System.Drawing.Point(21, 19);
            this.btnSelectCustomer.Name = "btnSelectCustomer";
            this.btnSelectCustomer.Size = new System.Drawing.Size(325, 25);
            this.btnSelectCustomer.TabIndex = 0;
            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomer.Click += new System.EventHandler(this.btnSelectCustomer_Click);
            // 
            // txtCartID
            // 
            this.txtCartID.Location = new System.Drawing.Point(126, 94);
            this.txtCartID.Name = "txtCartID";
            this.txtCartID.Size = new System.Drawing.Size(96, 20);
            this.txtCartID.TabIndex = 4;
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
            this.customLabel2.Location = new System.Drawing.Point(107, 94);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 3;
            this.customLabel2.Text = "*";
            // 
            // lblNetNumber
            // 
            this.lblNetNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNetNumber.Location = new System.Drawing.Point(110, 180);
            this.lblNetNumber.Name = "lblNetNumber";
            this.lblNetNumber.Size = new System.Drawing.Size(73, 15);
            this.lblNetNumber.TabIndex = 11;
            this.lblNetNumber.Text = "0";
            this.lblNetNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGrossNumber
            // 
            this.lblGrossNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGrossNumber.Location = new System.Drawing.Point(110, 127);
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
            this.lblNet.Location = new System.Drawing.Point(69, 180);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(29, 15);
            this.lblNet.TabIndex = 10;
            this.lblNet.Text = "Net:";
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGross.Location = new System.Drawing.Point(56, 127);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(42, 15);
            this.lblGross.TabIndex = 6;
            this.lblGross.Text = "Gross:";
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.IndianRed;
            this.lblHeading.Location = new System.Drawing.Point(50, 19);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(400, 55);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "IS Process Carts";
            // 
            // SoilInProcessCartsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1252, 367);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.grpPending);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCarts);
            this.Controls.Add(this.lblHeading);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SoilInProcessCartsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soil In Process Carts";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SoilInProcessCartsForm_FormClosing);
            this.Load += new System.EventHandler(this.SoilInProcessCartsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SoilInProcessCartsForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.grpPending.ResumeLayout(false);
            this.grpButtons.ResumeLayout(false);
            this.grpCarts.ResumeLayout(false);
            this.grpCarts.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomLabel customLabel3;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomButton btnPause;
        private System.Windows.Forms.GroupBox grpPending;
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
    }
}