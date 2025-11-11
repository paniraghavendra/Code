namespace TenderCareSystem.Forms
{
    partial class InvoiceOptionsForm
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
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.grpInvoiceOptions = new System.Windows.Forms.GroupBox();
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.txtManifestNumberTo = new CustomControls.CustomTextbox(this.components);
            this.lblManifestNumberTo = new CustomControls.CustomLabel(this.components);
            this.lblManifestNumberFrom = new CustomControls.CustomLabel(this.components);
            this.txtManifestNumberFrom = new CustomControls.CustomTextbox(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpInvoiceOptions.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(134, 30);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(322, 23);
            this.cboCustomer.TabIndex = 15;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(57, 34);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 14;
            this.lblCustomer.Text = "Customer :";
            // 
            // grpInvoiceOptions
            // 
            this.grpInvoiceOptions.Controls.Add(this.txtManifestNumberTo);
            this.grpInvoiceOptions.Controls.Add(this.lblManifestNumberTo);
            this.grpInvoiceOptions.Controls.Add(this.lblManifestNumberFrom);
            this.grpInvoiceOptions.Controls.Add(this.txtManifestNumberFrom);
            this.grpInvoiceOptions.Controls.Add(this.cboCustomer);
            this.grpInvoiceOptions.Controls.Add(this.lblCustomer);
            this.grpInvoiceOptions.Controls.Add(this.dtpDateTo);
            this.grpInvoiceOptions.Controls.Add(this.lblDateTo);
            this.grpInvoiceOptions.Controls.Add(this.dtpDateFrom);
            this.grpInvoiceOptions.Controls.Add(this.lblDateFrom);
            this.grpInvoiceOptions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInvoiceOptions.Location = new System.Drawing.Point(12, 12);
            this.grpInvoiceOptions.Name = "grpInvoiceOptions";
            this.grpInvoiceOptions.Size = new System.Drawing.Size(476, 139);
            this.grpInvoiceOptions.TabIndex = 8;
            this.grpInvoiceOptions.TabStop = false;
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(274, 66);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(92, 21);
            this.dtpDateTo.TabIndex = 7;
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(241, 69);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(27, 15);
            this.lblDateTo.TabIndex = 6;
            this.lblDateTo.Text = "To :";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(134, 66);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(92, 21);
            this.dtpDateFrom.TabIndex = 5;
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(52, 69);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(71, 15);
            this.lblDateFrom.TabIndex = 4;
            this.lblDateFrom.Text = "Date From :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 157);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(476, 53);
            this.grpButtons.TabIndex = 7;
            this.grpButtons.TabStop = false;
            // 
            // txtManifestNumberTo
            // 
            this.txtManifestNumberTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtManifestNumberTo.Location = new System.Drawing.Point(274, 101);
            this.txtManifestNumberTo.Margin = new System.Windows.Forms.Padding(0);
            this.txtManifestNumberTo.Name = "txtManifestNumberTo";
            this.txtManifestNumberTo.Size = new System.Drawing.Size(92, 21);
            this.txtManifestNumberTo.TabIndex = 19;
            // 
            // lblManifestNumberTo
            // 
            this.lblManifestNumberTo.AutoSize = true;
            this.lblManifestNumberTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifestNumberTo.Location = new System.Drawing.Point(241, 104);
            this.lblManifestNumberTo.Name = "lblManifestNumberTo";
            this.lblManifestNumberTo.Size = new System.Drawing.Size(27, 15);
            this.lblManifestNumberTo.TabIndex = 18;
            this.lblManifestNumberTo.Text = "To :";
            // 
            // lblManifestNumberFrom
            // 
            this.lblManifestNumberFrom.AutoSize = true;
            this.lblManifestNumberFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifestNumberFrom.Location = new System.Drawing.Point(10, 104);
            this.lblManifestNumberFrom.Name = "lblManifestNumberFrom";
            this.lblManifestNumberFrom.Size = new System.Drawing.Size(113, 15);
            this.lblManifestNumberFrom.TabIndex = 16;
            this.lblManifestNumberFrom.Text = "Delivery Manifest# :";
            // 
            // txtManifestNumberFrom
            // 
            this.txtManifestNumberFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtManifestNumberFrom.Location = new System.Drawing.Point(134, 101);
            this.txtManifestNumberFrom.Margin = new System.Windows.Forms.Padding(0);
            this.txtManifestNumberFrom.Name = "txtManifestNumberFrom";
            this.txtManifestNumberFrom.Size = new System.Drawing.Size(92, 21);
            this.txtManifestNumberFrom.TabIndex = 17;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(241, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(160, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // InvoiceOptionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 223);
            this.Controls.Add(this.grpInvoiceOptions);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InvoiceOptionsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Invoice Options";
            this.Load += new System.EventHandler(this.InvoiceOptionsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.InvoiceOptionsForm_KeyDown);
            this.grpInvoiceOptions.ResumeLayout(false);
            this.grpInvoiceOptions.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private System.Windows.Forms.GroupBox grpInvoiceOptions;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomLabel lblDateFrom;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomTextbox txtManifestNumberTo;
        private CustomControls.CustomLabel lblManifestNumberTo;
        private CustomControls.CustomLabel lblManifestNumberFrom;
        private CustomControls.CustomTextbox txtManifestNumberFrom;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;

    }
}