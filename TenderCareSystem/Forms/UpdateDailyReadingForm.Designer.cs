namespace TenderCareSystem.Forms
{
    partial class UpdateDailyReadingForm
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
            this.grpReadingDetails = new System.Windows.Forms.GroupBox();
            this.lblUtilityName = new CustomControls.CustomLabel(this.components);
            this.txtReading = new CustomControls.CustomNumericTextBox(this.components);
            this.cboTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.lblTime = new CustomControls.CustomLabel(this.components);
            this.dtpDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDate = new CustomControls.CustomLabel(this.components);
            this.lblUnitOfMeasure = new CustomControls.CustomLabel(this.components);
            this.lblReading = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpUsageOrAdjustment = new System.Windows.Forms.GroupBox();
            this.rdoAdjustment = new CustomControls.CustomRadioButton(this.components);
            this.rdoUsage = new CustomControls.CustomRadioButton(this.components);
            this.grpReadingDetails.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpUsageOrAdjustment.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReadingDetails
            // 
            this.grpReadingDetails.Controls.Add(this.grpUsageOrAdjustment);
            this.grpReadingDetails.Controls.Add(this.lblUtilityName);
            this.grpReadingDetails.Controls.Add(this.txtReading);
            this.grpReadingDetails.Controls.Add(this.cboTimeMins);
            this.grpReadingDetails.Controls.Add(this.cboTimeHrs);
            this.grpReadingDetails.Controls.Add(this.lblTime);
            this.grpReadingDetails.Controls.Add(this.dtpDate);
            this.grpReadingDetails.Controls.Add(this.lblDate);
            this.grpReadingDetails.Controls.Add(this.lblUnitOfMeasure);
            this.grpReadingDetails.Controls.Add(this.lblReading);
            this.grpReadingDetails.Location = new System.Drawing.Point(12, 12);
            this.grpReadingDetails.Name = "grpReadingDetails";
            this.grpReadingDetails.Size = new System.Drawing.Size(369, 147);
            this.grpReadingDetails.TabIndex = 0;
            this.grpReadingDetails.TabStop = false;
            // 
            // lblUtilityName
            // 
            this.lblUtilityName.AutoSize = true;
            this.lblUtilityName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUtilityName.Location = new System.Drawing.Point(11, -1);
            this.lblUtilityName.Name = "lblUtilityName";
            this.lblUtilityName.Size = new System.Drawing.Size(28, 18);
            this.lblUtilityName.TabIndex = 16;
            this.lblUtilityName.Text = "<>";
            // 
            // txtReading
            // 
            this.txtReading.Location = new System.Drawing.Point(84, 75);
            this.txtReading.MaxLength = 30;
            this.txtReading.Name = "txtReading";
            this.txtReading.Size = new System.Drawing.Size(178, 20);
            this.txtReading.TabIndex = 15;
            this.txtReading.Text = "0";
            this.txtReading.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtReading.TextChanged += new System.EventHandler(this.txtReading_TextChanged);
            this.txtReading.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtReading_KeyDown);
            // 
            // cboTimeMins
            // 
            this.cboTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTimeMins.FormattingEnabled = true;
            this.cboTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboTimeMins.Location = new System.Drawing.Point(297, 43);
            this.cboTimeMins.Name = "cboTimeMins";
            this.cboTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboTimeMins.TabIndex = 4;
            this.cboTimeMins.SelectedIndexChanged += new System.EventHandler(this.cboTimeMins_SelectedIndexChanged);
            // 
            // cboTimeHrs
            // 
            this.cboTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTimeHrs.FormattingEnabled = true;
            this.cboTimeHrs.Items.AddRange(new object[] {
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
            this.cboTimeHrs.Location = new System.Drawing.Point(231, 43);
            this.cboTimeHrs.Name = "cboTimeHrs";
            this.cboTimeHrs.Size = new System.Drawing.Size(45, 23);
            this.cboTimeHrs.TabIndex = 3;
            this.cboTimeHrs.SelectedIndexChanged += new System.EventHandler(this.cboTimeHrs_SelectedIndexChanged);
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTime.Location = new System.Drawing.Point(189, 46);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(41, 15);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "Time :";
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "MM/dd/yyyy";
            this.dtpDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(84, 43);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(92, 21);
            this.dtpDate.TabIndex = 1;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDate.Location = new System.Drawing.Point(41, 46);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 15);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Date :";
            // 
            // lblUnitOfMeasure
            // 
            this.lblUnitOfMeasure.AutoSize = true;
            this.lblUnitOfMeasure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUnitOfMeasure.Location = new System.Drawing.Point(262, 78);
            this.lblUnitOfMeasure.Name = "lblUnitOfMeasure";
            this.lblUnitOfMeasure.Size = new System.Drawing.Size(36, 15);
            this.lblUnitOfMeasure.TabIndex = 10;
            this.lblUnitOfMeasure.Text = "UOM";
            // 
            // lblReading
            // 
            this.lblReading.AutoSize = true;
            this.lblReading.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblReading.Location = new System.Drawing.Point(20, 78);
            this.lblReading.Name = "lblReading";
            this.lblReading.Size = new System.Drawing.Size(60, 15);
            this.lblReading.TabIndex = 8;
            this.lblReading.Text = "Reading :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 157);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(369, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(187, 19);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(107, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // grpUsageOrAdjustment
            // 
            this.grpUsageOrAdjustment.Controls.Add(this.rdoAdjustment);
            this.grpUsageOrAdjustment.Controls.Add(this.rdoUsage);
            this.grpUsageOrAdjustment.Location = new System.Drawing.Point(84, 96);
            this.grpUsageOrAdjustment.Name = "grpUsageOrAdjustment";
            this.grpUsageOrAdjustment.Size = new System.Drawing.Size(178, 43);
            this.grpUsageOrAdjustment.TabIndex = 18;
            this.grpUsageOrAdjustment.TabStop = false;
            // 
            // rdoAdjustment
            // 
            this.rdoAdjustment.AutoSize = true;
            this.rdoAdjustment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoAdjustment.Location = new System.Drawing.Point(85, 15);
            this.rdoAdjustment.Name = "rdoAdjustment";
            this.rdoAdjustment.Size = new System.Drawing.Size(86, 19);
            this.rdoAdjustment.TabIndex = 1;
            this.rdoAdjustment.Text = "Adjustment";
            this.rdoAdjustment.UseVisualStyleBackColor = true;
            // 
            // rdoUsage
            // 
            this.rdoUsage.AutoSize = true;
            this.rdoUsage.Checked = true;
            this.rdoUsage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoUsage.Location = new System.Drawing.Point(6, 15);
            this.rdoUsage.Name = "rdoUsage";
            this.rdoUsage.Size = new System.Drawing.Size(61, 19);
            this.rdoUsage.TabIndex = 0;
            this.rdoUsage.TabStop = true;
            this.rdoUsage.Text = "Usage";
            this.rdoUsage.UseVisualStyleBackColor = true;
            // 
            // UpdateDailyReadingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(396, 224);
            this.Controls.Add(this.grpReadingDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UpdateDailyReadingForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daily Reading";
            this.Load += new System.EventHandler(this.UpdateDailyReadingUtilityItemForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UpdateDailyReadingUtilityItemForm_KeyDown);
            this.grpReadingDetails.ResumeLayout(false);
            this.grpReadingDetails.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpUsageOrAdjustment.ResumeLayout(false);
            this.grpUsageOrAdjustment.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReadingDetails;
        private CustomControls.CustomLabel lblReading;
        private CustomControls.CustomButton btnClose;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblUnitOfMeasure;
        private CustomControls.CustomDateTimePicker dtpDate;
        private CustomControls.CustomLabel lblDate;
        private CustomControls.CustomComboBox cboTimeMins;
        private CustomControls.CustomComboBox cboTimeHrs;
        private CustomControls.CustomLabel lblTime;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomNumericTextBox txtReading;
        private CustomControls.CustomLabel lblUtilityName;
        private System.Windows.Forms.GroupBox grpUsageOrAdjustment;
        private CustomControls.CustomRadioButton rdoAdjustment;
        private CustomControls.CustomRadioButton rdoUsage;
    }
}