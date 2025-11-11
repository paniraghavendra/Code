namespace TenderCareSystem.Forms
{
    partial class CustomerInvoiceInfoForm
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
            this.cboInvoiceFrequency = new CustomControls.CustomComboBox(this.components);
            this.lblNumberofDays = new CustomControls.CustomLabel(this.components);
            this.cboStartDay = new CustomControls.CustomComboBox(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.lblInvoiceFrequency = new CustomControls.CustomLabel(this.components);
            this.lblStartDay = new CustomControls.CustomLabel(this.components);
            this.grpInvoiceDetails = new System.Windows.Forms.GroupBox();
            this.txtNumberofDays = new CustomControls.CustomNumericTextBox(this.components);
            this.chkSplitBilling = new CustomControls.CustomCheckBox(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpButtons.SuspendLayout();
            this.grpInvoiceDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // cboInvoiceFrequency
            // 
            this.cboInvoiceFrequency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInvoiceFrequency.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboInvoiceFrequency.FormattingEnabled = true;
            this.cboInvoiceFrequency.Items.AddRange(new object[] {
            "",
            "Monthly",
            "Bi-Weekly",
            "Weekly",
            "Net Days",
            "Daily"});
            this.cboInvoiceFrequency.Location = new System.Drawing.Point(132, 19);
            this.cboInvoiceFrequency.Name = "cboInvoiceFrequency";
            this.cboInvoiceFrequency.Size = new System.Drawing.Size(239, 23);
            this.cboInvoiceFrequency.TabIndex = 1;
            // 
            // lblNumberofDays
            // 
            this.lblNumberofDays.AutoSize = true;
            this.lblNumberofDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNumberofDays.Location = new System.Drawing.Point(24, 120);
            this.lblNumberofDays.Name = "lblNumberofDays";
            this.lblNumberofDays.Size = new System.Drawing.Size(103, 15);
            this.lblNumberofDays.TabIndex = 5;
            this.lblNumberofDays.Text = "Number Of Days :";
            this.lblNumberofDays.Visible = false;
            // 
            // cboStartDay
            // 
            this.cboStartDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStartDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStartDay.FormattingEnabled = true;
            this.cboStartDay.Items.AddRange(new object[] {
            "",
            "Sunday",
            "Monday",
            "Tuesday",
            "Wednesday",
            "Thursday",
            "Friday",
            "Saturday"});
            this.cboStartDay.Location = new System.Drawing.Point(132, 47);
            this.cboStartDay.Name = "cboStartDay";
            this.cboStartDay.Size = new System.Drawing.Size(239, 23);
            this.cboStartDay.TabIndex = 3;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 125);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(389, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(197, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(116, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "S&ave";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblInvoiceFrequency
            // 
            this.lblInvoiceFrequency.AutoSize = true;
            this.lblInvoiceFrequency.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblInvoiceFrequency.Location = new System.Drawing.Point(16, 22);
            this.lblInvoiceFrequency.Name = "lblInvoiceFrequency";
            this.lblInvoiceFrequency.Size = new System.Drawing.Size(111, 15);
            this.lblInvoiceFrequency.TabIndex = 0;
            this.lblInvoiceFrequency.Text = "Invoice Frequency :";
            // 
            // lblStartDay
            // 
            this.lblStartDay.AutoSize = true;
            this.lblStartDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStartDay.Location = new System.Drawing.Point(65, 50);
            this.lblStartDay.Name = "lblStartDay";
            this.lblStartDay.Size = new System.Drawing.Size(62, 15);
            this.lblStartDay.TabIndex = 2;
            this.lblStartDay.Text = "Start Day :";
            // 
            // grpInvoiceDetails
            // 
            this.grpInvoiceDetails.Controls.Add(this.txtNumberofDays);
            this.grpInvoiceDetails.Controls.Add(this.chkSplitBilling);
            this.grpInvoiceDetails.Controls.Add(this.cboInvoiceFrequency);
            this.grpInvoiceDetails.Controls.Add(this.lblNumberofDays);
            this.grpInvoiceDetails.Controls.Add(this.cboStartDay);
            this.grpInvoiceDetails.Controls.Add(this.lblInvoiceFrequency);
            this.grpInvoiceDetails.Controls.Add(this.lblStartDay);
            this.grpInvoiceDetails.Location = new System.Drawing.Point(12, 12);
            this.grpInvoiceDetails.Name = "grpInvoiceDetails";
            this.grpInvoiceDetails.Size = new System.Drawing.Size(389, 107);
            this.grpInvoiceDetails.TabIndex = 0;
            this.grpInvoiceDetails.TabStop = false;
            // 
            // txtNumberofDays
            // 
            this.txtNumberofDays.Location = new System.Drawing.Point(132, 117);
            this.txtNumberofDays.Name = "txtNumberofDays";
            this.txtNumberofDays.Size = new System.Drawing.Size(81, 20);
            this.txtNumberofDays.TabIndex = 6;
            this.txtNumberofDays.Text = "0";
            this.txtNumberofDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtNumberofDays.Visible = false;
            this.txtNumberofDays.TextChanged += new System.EventHandler(this.txtNumberofDays_TextChanged);
            // 
            // chkSplitBilling
            // 
            this.chkSplitBilling.AutoSize = true;
            this.chkSplitBilling.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkSplitBilling.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkSplitBilling.Location = new System.Drawing.Point(19, 78);
            this.chkSplitBilling.Name = "chkSplitBilling";
            this.chkSplitBilling.Size = new System.Drawing.Size(129, 19);
            this.chkSplitBilling.TabIndex = 4;
            this.chkSplitBilling.Text = "Split-week Billing : ";
            this.chkSplitBilling.UseVisualStyleBackColor = true;
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // CustomerInvoiceInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(413, 193);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpInvoiceDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerInvoiceInfoForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Invoice Information";
            this.Load += new System.EventHandler(this.UpdateInvoiceInfoForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerInvoiceInfoForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpInvoiceDetails.ResumeLayout(false);
            this.grpInvoiceDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomComboBox cboInvoiceFrequency;
        private CustomControls.CustomLabel lblNumberofDays;
        private CustomControls.CustomComboBox cboStartDay;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblInvoiceFrequency;
        private CustomControls.CustomLabel lblStartDay;
        private System.Windows.Forms.GroupBox grpInvoiceDetails;
        private CustomControls.CustomCheckBox chkSplitBilling;
        private CustomControls.CustomNumericTextBox txtNumberofDays;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}