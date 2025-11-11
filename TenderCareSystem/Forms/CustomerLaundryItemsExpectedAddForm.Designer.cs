namespace TenderCareSystem.Forms
{
    partial class CustomerLaundryItemsExpectedAddForm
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
            this.grpCategory = new System.Windows.Forms.GroupBox();
            this.lblDisplayName = new CustomControls.CustomLabel(this.components);
            this.cboCustomerDivision = new CustomControls.CustomComboBox(this.components);
            this.chklstName = new CustomControls.CustomCheckedListBox(this.components);
            this.chklstCategory = new CustomControls.CustomCheckedListBox(this.components);
            this.btnGetItems = new CustomControls.CustomButton(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpCategory.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 427);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(622, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(314, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(233, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpCategory
            // 
            this.grpCategory.Controls.Add(this.customLabel1);
            this.grpCategory.Controls.Add(this.lblDisplayName);
            this.grpCategory.Controls.Add(this.cboCustomerDivision);
            this.grpCategory.Controls.Add(this.chklstName);
            this.grpCategory.Controls.Add(this.chklstCategory);
            this.grpCategory.Controls.Add(this.btnGetItems);
            this.grpCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCategory.Location = new System.Drawing.Point(12, 12);
            this.grpCategory.Name = "grpCategory";
            this.grpCategory.Size = new System.Drawing.Size(622, 409);
            this.grpCategory.TabIndex = 0;
            this.grpCategory.TabStop = false;
            this.grpCategory.Text = "Select Customer Division";
            // 
            // lblDisplayName
            // 
            this.lblDisplayName.AutoSize = true;
            this.lblDisplayName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplayName.Location = new System.Drawing.Point(14, 74);
            this.lblDisplayName.Name = "lblDisplayName";
            this.lblDisplayName.Size = new System.Drawing.Size(156, 15);
            this.lblDisplayName.TabIndex = 7;
            this.lblDisplayName.Text = "Linen Item Categories :";
            // 
            // cboCustomerDivision
            // 
            this.cboCustomerDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerDivision.FormattingEnabled = true;
            this.cboCustomerDivision.Location = new System.Drawing.Point(17, 29);
            this.cboCustomerDivision.Name = "cboCustomerDivision";
            this.cboCustomerDivision.Size = new System.Drawing.Size(239, 23);
            this.cboCustomerDivision.TabIndex = 4;
            this.cboCustomerDivision.SelectionChangeCommitted += new System.EventHandler(this.cboCustomerDivision_SelectionChangeCommitted);
            // 
            // chklstName
            // 
            this.chklstName.CheckOnClick = true;
            this.chklstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chklstName.FormattingEnabled = true;
            this.chklstName.Location = new System.Drawing.Point(369, 102);
            this.chklstName.Name = "chklstName";
            this.chklstName.Size = new System.Drawing.Size(239, 292);
            this.chklstName.TabIndex = 2;
            // 
            // chklstCategory
            // 
            this.chklstCategory.CheckOnClick = true;
            this.chklstCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chklstCategory.FormattingEnabled = true;
            this.chklstCategory.Location = new System.Drawing.Point(17, 102);
            this.chklstCategory.Name = "chklstCategory";
            this.chklstCategory.Size = new System.Drawing.Size(239, 292);
            this.chklstCategory.TabIndex = 0;
            // 
            // btnGetItems
            // 
            this.btnGetItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnGetItems.Location = new System.Drawing.Point(271, 168);
            this.btnGetItems.Name = "btnGetItems";
            this.btnGetItems.Size = new System.Drawing.Size(83, 63);
            this.btnGetItems.TabIndex = 1;
            this.btnGetItems.Text = "Get &Items";
            this.btnGetItems.Click += new System.EventHandler(this.btnGetItems_Click);
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.Location = new System.Drawing.Point(366, 74);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(170, 15);
            this.customLabel1.TabIndex = 8;
            this.customLabel1.Text = "Check Linen Item to add :";
            // 
            // CustomerLaundryItemsExpectedAddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(647, 494);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCategory);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerLaundryItemsExpectedAddForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Contracted Items";
            this.Load += new System.EventHandler(this.UpdateLaundryItemsExpectedForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerLaundryItemsExpectedAddForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpCategory.ResumeLayout(false);
            this.grpCategory.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpCategory;
        private CustomControls.CustomCheckedListBox chklstName;
        private CustomControls.CustomButton btnGetItems;
        private CustomControls.CustomCheckedListBox chklstCategory;
        private CustomControls.CustomComboBox cboCustomerDivision;
        private CustomControls.CustomLabel lblDisplayName;
        private CustomControls.CustomLabel customLabel1;
    }
}