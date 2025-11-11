namespace TenderCareSystem.Forms
{
    partial class SoilInCompleteForm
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
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.btnSoilInComplete = new CustomControls.CustomButton(this.components);
            this.timerBlinkingText = new System.Windows.Forms.Timer(this.components);
            this.lblCartsLeftBehind = new CustomControls.CustomLabel(this.components);
            this.txtCartsLeftBehind = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.grpPending = new System.Windows.Forms.GroupBox();
            this.dgvPending = new CustomControls.CustomDataGridView(this.components);
            this.chkSelectCart = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.txtISNumber = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.lblIncomingSoilNumber = new CustomControls.CustomLabel(this.components);
            this.dtpPickupDate = new CustomControls.CustomDateTimePicker(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.grpCarts = new System.Windows.Forms.GroupBox();
            this.lblDate = new CustomControls.CustomLabel(this.components);
            this.cboWeighmaster = new CustomControls.CustomComboBox(this.components);
            this.lblWeighmaster = new CustomControls.CustomLabel(this.components);
            this.cboDriver = new CustomControls.CustomComboBox(this.components);
            this.lblDriver = new CustomControls.CustomLabel(this.components);
            this.cboPickupTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboPickupTimeMins = new CustomControls.CustomComboBox(this.components);
            this.lblPickupTime = new CustomControls.CustomLabel(this.components);
            this.cboPickupTimeAmPm = new CustomControls.CustomComboBox(this.components);
            this.lblHeading = new CustomControls.CustomLabel(this.components);
            this.grpRecentDMList = new System.Windows.Forms.GroupBox();
            this.dgvRecentDMList = new CustomControls.CustomDataGridView(this.components);
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpPending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.grpCarts.SuspendLayout();
            this.grpRecentDMList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentDMList)).BeginInit();
            this.SuspendLayout();
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(232, 215);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(20, 25);
            this.customLabel1.TabIndex = 46;
            this.customLabel1.Text = "*";
            // 
            // btnSoilInComplete
            // 
            this.btnSoilInComplete.BackColor = System.Drawing.Color.Lime;
            this.btnSoilInComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSoilInComplete.Location = new System.Drawing.Point(269, 466);
            this.btnSoilInComplete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSoilInComplete.Name = "btnSoilInComplete";
            this.btnSoilInComplete.Size = new System.Drawing.Size(216, 36);
            this.btnSoilInComplete.TabIndex = 11;
            this.btnSoilInComplete.Text = "Soil In Complete";
            this.btnSoilInComplete.UseVisualStyleBackColor = false;
            this.btnSoilInComplete.Click += new System.EventHandler(this.btnSoilInComplete_Click);
            // 
            // timerBlinkingText
            // 
            this.timerBlinkingText.Interval = 500;
            // 
            // lblCartsLeftBehind
            // 
            this.lblCartsLeftBehind.AutoSize = true;
            this.lblCartsLeftBehind.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartsLeftBehind.Location = new System.Drawing.Point(89, 219);
            this.lblCartsLeftBehind.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartsLeftBehind.Name = "lblCartsLeftBehind";
            this.lblCartsLeftBehind.Size = new System.Drawing.Size(133, 18);
            this.lblCartsLeftBehind.TabIndex = 16;
            this.lblCartsLeftBehind.Text = "Carts Left Behind  :";
            // 
            // txtCartsLeftBehind
            // 
            this.txtCartsLeftBehind.Location = new System.Drawing.Point(253, 215);
            this.txtCartsLeftBehind.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCartsLeftBehind.MaxLength = 3;
            this.txtCartsLeftBehind.Name = "txtCartsLeftBehind";
            this.txtCartsLeftBehind.Size = new System.Drawing.Size(59, 22);
            this.txtCartsLeftBehind.TabIndex = 18;
            this.txtCartsLeftBehind.Text = "0";
            this.txtCartsLeftBehind.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // grpPending
            // 
            this.grpPending.Controls.Add(this.dgvPending);
            this.grpPending.Controls.Add(this.btnSoilInComplete);
            this.grpPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPending.Location = new System.Drawing.Point(635, 84);
            this.grpPending.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPending.Name = "grpPending";
            this.grpPending.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPending.Size = new System.Drawing.Size(756, 518);
            this.grpPending.TabIndex = 27;
            this.grpPending.TabStop = false;
            this.grpPending.Text = "Pending Carts";
            // 
            // dgvPending
            // 
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.AllowUserToDeleteRows = false;
            this.dgvPending.AllowUserToResizeRows = false;
            this.dgvPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPending.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelectCart,
            this.Delete});
            this.dgvPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPending.Location = new System.Drawing.Point(19, 26);
            this.dgvPending.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvPending.MultiSelect = false;
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.RowHeadersVisible = false;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(721, 409);
            this.dgvPending.TabIndex = 12;
            this.dgvPending.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPending_CellClick);
            // 
            // chkSelectCart
            // 
            this.chkSelectCart.HeaderText = "";
            this.chkSelectCart.Name = "chkSelectCart";
            this.chkSelectCart.TrueValue = "";
            // 
            // Delete
            // 
            this.Delete.HeaderText = "";
            this.Delete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.Delete.Name = "Delete";
            this.Delete.Width = 35;
            // 
            // txtISNumber
            // 
            this.txtISNumber.Location = new System.Drawing.Point(253, 37);
            this.txtISNumber.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtISNumber.Name = "txtISNumber";
            this.txtISNumber.Size = new System.Drawing.Size(143, 22);
            this.txtISNumber.TabIndex = 2;
            this.txtISNumber.TabStop = false;
            this.txtISNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblIncomingSoilNumber
            // 
            this.lblIncomingSoilNumber.AutoSize = true;
            this.lblIncomingSoilNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblIncomingSoilNumber.Location = new System.Drawing.Point(149, 38);
            this.lblIncomingSoilNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIncomingSoilNumber.Name = "lblIncomingSoilNumber";
            this.lblIncomingSoilNumber.Size = new System.Drawing.Size(78, 18);
            this.lblIncomingSoilNumber.TabIndex = 1;
            this.lblIncomingSoilNumber.Text = "Pick-up # :";
            // 
            // dtpPickupDate
            // 
            this.dtpPickupDate.CustomFormat = "MM/dd/yyyy";
            this.dtpPickupDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpPickupDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPickupDate.Location = new System.Drawing.Point(253, 71);
            this.dtpPickupDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpPickupDate.Name = "dtpPickupDate";
            this.dtpPickupDate.Size = new System.Drawing.Size(121, 24);
            this.dtpPickupDate.TabIndex = 4;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.label1);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Location = new System.Drawing.Point(16, 527);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Size = new System.Drawing.Size(605, 75);
            this.grpButtons.TabIndex = 26;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(248, 23);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(109, 36);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpCarts
            // 
            this.grpCarts.Controls.Add(this.customLabel1);
            this.grpCarts.Controls.Add(this.lblCartsLeftBehind);
            this.grpCarts.Controls.Add(this.txtCartsLeftBehind);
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
            this.grpCarts.Location = new System.Drawing.Point(16, 249);
            this.grpCarts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCarts.Name = "grpCarts";
            this.grpCarts.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCarts.Size = new System.Drawing.Size(601, 271);
            this.grpCarts.TabIndex = 25;
            this.grpCarts.TabStop = false;
            this.grpCarts.Visible = false;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDate.Location = new System.Drawing.Point(124, 74);
            this.lblDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(101, 18);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Pick-up Date :";
            // 
            // cboWeighmaster
            // 
            this.cboWeighmaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWeighmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboWeighmaster.FormattingEnabled = true;
            this.cboWeighmaster.Location = new System.Drawing.Point(253, 143);
            this.cboWeighmaster.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboWeighmaster.Name = "cboWeighmaster";
            this.cboWeighmaster.Size = new System.Drawing.Size(256, 26);
            this.cboWeighmaster.TabIndex = 13;
            this.cboWeighmaster.SelectionChangeCommitted += new System.EventHandler(this.cboWeighmaster_SelectionChangeCommitted);
            // 
            // lblWeighmaster
            // 
            this.lblWeighmaster.AutoSize = true;
            this.lblWeighmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeighmaster.Location = new System.Drawing.Point(120, 148);
            this.lblWeighmaster.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWeighmaster.Name = "lblWeighmaster";
            this.lblWeighmaster.Size = new System.Drawing.Size(104, 18);
            this.lblWeighmaster.TabIndex = 12;
            this.lblWeighmaster.Text = "Weighmaster :";
            // 
            // cboDriver
            // 
            this.cboDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDriver.FormattingEnabled = true;
            this.cboDriver.Location = new System.Drawing.Point(253, 178);
            this.cboDriver.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new System.Drawing.Size(256, 26);
            this.cboDriver.TabIndex = 15;
            this.cboDriver.SelectionChangeCommitted += new System.EventHandler(this.cboDriver_SelectionChangeCommitted);
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(175, 183);
            this.lblDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(55, 18);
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
            this.cboPickupTimeHrs.Location = new System.Drawing.Point(253, 107);
            this.cboPickupTimeHrs.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPickupTimeHrs.Name = "cboPickupTimeHrs";
            this.cboPickupTimeHrs.Size = new System.Drawing.Size(59, 26);
            this.cboPickupTimeHrs.TabIndex = 9;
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
            this.cboPickupTimeMins.Location = new System.Drawing.Point(321, 107);
            this.cboPickupTimeMins.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPickupTimeMins.Name = "cboPickupTimeMins";
            this.cboPickupTimeMins.Size = new System.Drawing.Size(59, 26);
            this.cboPickupTimeMins.TabIndex = 10;
            // 
            // lblPickupTime
            // 
            this.lblPickupTime.AutoSize = true;
            this.lblPickupTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickupTime.Location = new System.Drawing.Point(121, 112);
            this.lblPickupTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPickupTime.Name = "lblPickupTime";
            this.lblPickupTime.Size = new System.Drawing.Size(103, 18);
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
            this.cboPickupTimeAmPm.Location = new System.Drawing.Point(389, 107);
            this.cboPickupTimeAmPm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPickupTimeAmPm.Name = "cboPickupTimeAmPm";
            this.cboPickupTimeAmPm.Size = new System.Drawing.Size(59, 26);
            this.cboPickupTimeAmPm.TabIndex = 11;
            this.cboPickupTimeAmPm.Visible = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 32.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.IndianRed;
            this.lblHeading.Location = new System.Drawing.Point(241, 17);
            this.lblHeading.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(858, 63);
            this.lblHeading.TabIndex = 24;
            this.lblHeading.Text = "Soil Receiving Process Complete";
            // 
            // grpRecentDMList
            // 
            this.grpRecentDMList.Controls.Add(this.dgvRecentDMList);
            this.grpRecentDMList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRecentDMList.Location = new System.Drawing.Point(16, 84);
            this.grpRecentDMList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpRecentDMList.Name = "grpRecentDMList";
            this.grpRecentDMList.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpRecentDMList.Size = new System.Drawing.Size(601, 156);
            this.grpRecentDMList.TabIndex = 28;
            this.grpRecentDMList.TabStop = false;
            this.grpRecentDMList.Text = "Recent Deliveries";
            // 
            // dgvRecentDMList
            // 
            this.dgvRecentDMList.AllowUserToAddRows = false;
            this.dgvRecentDMList.AllowUserToDeleteRows = false;
            this.dgvRecentDMList.AllowUserToResizeRows = false;
            this.dgvRecentDMList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentDMList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvRecentDMList.Location = new System.Drawing.Point(20, 26);
            this.dgvRecentDMList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvRecentDMList.MultiSelect = false;
            this.dgvRecentDMList.Name = "dgvRecentDMList";
            this.dgvRecentDMList.ReadOnly = true;
            this.dgvRecentDMList.RowHeadersVisible = false;
            this.dgvRecentDMList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentDMList.Size = new System.Drawing.Size(559, 114);
            this.dgvRecentDMList.TabIndex = 12;
            this.dgvRecentDMList.SelectionChanged += new System.EventHandler(this.dgvRecentDMList_SelectionChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(59, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 17);
            this.label1.TabIndex = 4;
            this.label1.Visible = false;
            // 
            // SoilInCompleteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1409, 614);
            this.Controls.Add(this.grpRecentDMList);
            this.Controls.Add(this.grpPending);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCarts);
            this.Controls.Add(this.lblHeading);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SoilInCompleteForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soil Receiving Complete";
            this.Load += new System.EventHandler(this.SoilInCompleteForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SoilInCompleteForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpPending.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.grpButtons.PerformLayout();
            this.grpCarts.ResumeLayout(false);
            this.grpCarts.PerformLayout();
            this.grpRecentDMList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentDMList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox grpPending;
        private CustomControls.CustomButton btnSoilInComplete;
        private System.Windows.Forms.GroupBox grpButtons;
        private System.Windows.Forms.GroupBox grpCarts;
        private CustomControls.CustomLabel customLabel1;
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
        private CustomControls.CustomLabel lblHeading;
        private System.Windows.Forms.Timer timerBlinkingText;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomDataGridView dgvPending;
        private System.Windows.Forms.GroupBox grpRecentDMList;
        private CustomControls.CustomDataGridView dgvRecentDMList;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelectCart;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        private System.Windows.Forms.Label label1;
    }
}