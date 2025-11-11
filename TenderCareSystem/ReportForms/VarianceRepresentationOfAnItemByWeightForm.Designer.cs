namespace TenderCareSystem.ReportForms
{
    partial class VarianceRepresentationOfAnItemByWeightForm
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
            this.cboLinenItem = new CustomControls.CustomComboBox(this.components);
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.lblLinenItem = new CustomControls.CustomLabel(this.components);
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
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpOptions.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboLinenItem
            // 
            this.cboLinenItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenItem.FormattingEnabled = true;
            this.cboLinenItem.Location = new System.Drawing.Point(147, 134);
            this.cboLinenItem.Name = "cboLinenItem";
            this.cboLinenItem.Size = new System.Drawing.Size(259, 23);
            this.cboLinenItem.TabIndex = 11;
            this.cboLinenItem.SelectionChangeCommitted += new System.EventHandler(this.cboLinenItem_SelectionChangeCommitted);
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.cboLinenItem);
            this.grpOptions.Controls.Add(this.lblLinenItem);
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
            this.grpOptions.Location = new System.Drawing.Point(12, 12);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(425, 173);
            this.grpOptions.TabIndex = 2;
            this.grpOptions.TabStop = false;
            // 
            // lblLinenItem
            // 
            this.lblLinenItem.AutoSize = true;
            this.lblLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenItem.Location = new System.Drawing.Point(70, 138);
            this.lblLinenItem.Name = "lblLinenItem";
            this.lblLinenItem.Size = new System.Drawing.Size(71, 15);
            this.lblLinenItem.TabIndex = 10;
            this.lblLinenItem.Text = "Linen Item :";
            // 
            // cboLinenItemCategory
            // 
            this.cboLinenItemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenItemCategory.FormattingEnabled = true;
            this.cboLinenItemCategory.Location = new System.Drawing.Point(147, 106);
            this.cboLinenItemCategory.Name = "cboLinenItemCategory";
            this.cboLinenItemCategory.Size = new System.Drawing.Size(162, 23);
            this.cboLinenItemCategory.TabIndex = 9;
            this.cboLinenItemCategory.SelectionChangeCommitted += new System.EventHandler(this.cboLinenItemCategory_SelectionChangeCommitted);
            // 
            // lblLinenItemCategory
            // 
            this.lblLinenItemCategory.AutoSize = true;
            this.lblLinenItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenItemCategory.Location = new System.Drawing.Point(19, 110);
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
            this.cboDivision.Location = new System.Drawing.Point(147, 78);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(162, 23);
            this.cboDivision.TabIndex = 7;
            this.cboDivision.SelectionChangeCommitted += new System.EventHandler(this.cboDivision_SelectionChangeCommitted);
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(29, 82);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(112, 15);
            this.lblCustomerDivision.TabIndex = 6;
            this.lblCustomerDivision.Text = "Customer Division :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(147, 50);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(259, 23);
            this.cboCustomer.TabIndex = 5;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(75, 54);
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
            this.dtpToDate.Location = new System.Drawing.Point(314, 23);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(92, 21);
            this.dtpToDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(253, 26);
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
            this.dtpFromDate.Location = new System.Drawing.Point(147, 23);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(92, 21);
            this.dtpFromDate.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(70, 26);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "From Date :";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(215, 19);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 191);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(425, 55);
            this.grpButtons.TabIndex = 3;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(134, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // VarianceRepresentationOfAnItemByWeightForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(451, 260);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VarianceRepresentationOfAnItemByWeightForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "% Avg. Representation";
            this.Load += new System.EventHandler(this.VarianceRepresentationOfAnItemByWeightForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VarianceRepresentationOfAnItemByWeightForm_KeyDown);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomComboBox cboLinenItem;
        private System.Windows.Forms.GroupBox grpOptions;
        private CustomControls.CustomLabel lblLinenItem;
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
        private CustomControls.CustomButton btnClose;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
    }
}