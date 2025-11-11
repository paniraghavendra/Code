namespace TenderCareSystem.ReportForms
{
    partial class CleanShippingOtherItemsReport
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
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.cboLinenType = new CustomControls.CustomComboBox(this.components);
            this.lblLinenType = new CustomControls.CustomLabel(this.components);
            this.lblStatusValue = new CustomControls.CustomLabel(this.components);
            this.cboLinenItemCategory = new CustomControls.CustomComboBox(this.components);
            this.lblLinenItemCategory = new CustomControls.CustomLabel(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblToDate = new CustomControls.CustomLabel(this.components);
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(9, 199);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(683, 48);
            this.grpButtons.TabIndex = 4;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(349, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(268, 16);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.cboLinenType);
            this.grpOptions.Controls.Add(this.lblLinenType);
            this.grpOptions.Controls.Add(this.lblStatusValue);
            this.grpOptions.Controls.Add(this.cboLinenItemCategory);
            this.grpOptions.Controls.Add(this.lblLinenItemCategory);
            this.grpOptions.Controls.Add(this.cboDivision);
            this.grpOptions.Controls.Add(this.lblCustomerDivision);
            this.grpOptions.Controls.Add(this.cboCustomer);
            this.grpOptions.Controls.Add(this.lblCustomer);
            this.grpOptions.Controls.Add(this.dtpToDate);
            this.grpOptions.Controls.Add(this.lblToDate);
            this.grpOptions.Controls.Add(this.dtpFromDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(9, 1);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(683, 192);
            this.grpOptions.TabIndex = 3;
            this.grpOptions.TabStop = false;
            // 
            // cboLinenType
            // 
            this.cboLinenType.DropDownHeight = 150;
            this.cboLinenType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenType.FormattingEnabled = true;
            this.cboLinenType.IntegralHeight = false;
            this.cboLinenType.ItemHeight = 15;
            this.cboLinenType.Location = new System.Drawing.Point(193, 145);
            this.cboLinenType.Name = "cboLinenType";
            this.cboLinenType.Size = new System.Drawing.Size(373, 23);
            this.cboLinenType.TabIndex = 50;
            // 
            // lblLinenType
            // 
            this.lblLinenType.AutoSize = true;
            this.lblLinenType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenType.Location = new System.Drawing.Point(112, 145);
            this.lblLinenType.Name = "lblLinenType";
            this.lblLinenType.Size = new System.Drawing.Size(73, 15);
            this.lblLinenType.TabIndex = 49;
            this.lblLinenType.Text = "Linen Type :";
            // 
            // lblStatusValue
            // 
            this.lblStatusValue.AutoSize = true;
            this.lblStatusValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatusValue.Location = new System.Drawing.Point(464, 167);
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.Size = new System.Drawing.Size(0, 15);
            this.lblStatusValue.TabIndex = 13;
            this.lblStatusValue.Visible = false;
            // 
            // cboLinenItemCategory
            // 
            this.cboLinenItemCategory.DropDownHeight = 150;
            this.cboLinenItemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenItemCategory.FormattingEnabled = true;
            this.cboLinenItemCategory.IntegralHeight = false;
            this.cboLinenItemCategory.ItemHeight = 15;
            this.cboLinenItemCategory.Location = new System.Drawing.Point(193, 118);
            this.cboLinenItemCategory.Name = "cboLinenItemCategory";
            this.cboLinenItemCategory.Size = new System.Drawing.Size(373, 23);
            this.cboLinenItemCategory.TabIndex = 9;
            // 
            // lblLinenItemCategory
            // 
            this.lblLinenItemCategory.AutoSize = true;
            this.lblLinenItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenItemCategory.Location = new System.Drawing.Point(63, 118);
            this.lblLinenItemCategory.Name = "lblLinenItemCategory";
            this.lblLinenItemCategory.Size = new System.Drawing.Size(122, 15);
            this.lblLinenItemCategory.TabIndex = 8;
            this.lblLinenItemCategory.Text = "Linen Item Category :";
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(193, 91);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(373, 23);
            this.cboDivision.TabIndex = 7;
            this.cboDivision.SelectionChangeCommitted += new System.EventHandler(this.cboDivision_SelectionChangeCommitted);
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(109, 91);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(76, 15);
            this.lblCustomerDivision.TabIndex = 6;
            this.lblCustomerDivision.Text = "Cost Center :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(193, 64);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(373, 23);
            this.cboCustomer.TabIndex = 5;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(119, 64);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 4;
            this.lblCustomer.Text = "Customer :";
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(461, 34);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(105, 21);
            this.dtpToDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(399, 37);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(56, 15);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "To Date :";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "MM/dd/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(193, 34);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(107, 21);
            this.dtpFromDate.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(114, 37);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "From Date :";
            // 
            // CleanShippingOtherItemsReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 253);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpOptions);
            this.Name = "CleanShippingOtherItemsReport";
            this.Text = "Clean Shipping - Other Categories Report";
            this.Load += new System.EventHandler(this.CleanShippingOtherItemsReport_Load);
            this.grpButtons.ResumeLayout(false);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboLinenType;
        private CustomControls.CustomLabel lblLinenType;
        private CustomControls.CustomLabel lblStatusValue;
        private CustomControls.CustomComboBox cboLinenItemCategory;
        private CustomControls.CustomLabel lblLinenItemCategory;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblCustomerDivision;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel lblToDate;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
        private System.Windows.Forms.GroupBox grpOptions;
    }
}