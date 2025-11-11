namespace TenderCareSystem.Forms
{
    partial class LaundryItemCategoryCreateEditForm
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
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpCategoryDetails = new System.Windows.Forms.GroupBox();
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.cboCustomerDivision = new CustomControls.CustomComboBox(this.components);
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.txtItemCategory = new CustomControls.CustomTextbox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.lblItemCategory = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpCategoryDetails.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(98, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpCategoryDetails
            // 
            this.grpCategoryDetails.Controls.Add(this.customLabel1);
            this.grpCategoryDetails.Controls.Add(this.customLabel2);
            this.grpCategoryDetails.Controls.Add(this.cboCustomerDivision);
            this.grpCategoryDetails.Controls.Add(this.lblCustomerDivision);
            this.grpCategoryDetails.Controls.Add(this.cboStatus);
            this.grpCategoryDetails.Controls.Add(this.txtItemCategory);
            this.grpCategoryDetails.Controls.Add(this.lblStatus);
            this.grpCategoryDetails.Controls.Add(this.lblItemCategory);
            this.grpCategoryDetails.Location = new System.Drawing.Point(12, 12);
            this.grpCategoryDetails.Name = "grpCategoryDetails";
            this.grpCategoryDetails.Size = new System.Drawing.Size(353, 88);
            this.grpCategoryDetails.TabIndex = 0;
            this.grpCategoryDetails.TabStop = false;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(134, 19);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 7;
            this.customLabel1.Text = "*";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(134, 52);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 3;
            this.customLabel2.Text = "*";
            // 
            // cboCustomerDivision
            // 
            this.cboCustomerDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerDivision.FormattingEnabled = true;
            this.cboCustomerDivision.Items.AddRange(new object[] {
            "Active",
            "In-active"});
            this.cboCustomerDivision.Location = new System.Drawing.Point(152, 19);
            this.cboCustomerDivision.Name = "cboCustomerDivision";
            this.cboCustomerDivision.Size = new System.Drawing.Size(178, 23);
            this.cboCustomerDivision.TabIndex = 1;
            this.cboCustomerDivision.SelectionChangeCommitted += new System.EventHandler(this.cboCustomerDivision_SelectionChangeCommitted);
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(23, 22);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(112, 15);
            this.lblCustomerDivision.TabIndex = 0;
            this.lblCustomerDivision.Text = "Customer Division :";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "Active",
            "In-active"});
            this.cboStatus.Location = new System.Drawing.Point(144, 98);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(178, 23);
            this.cboStatus.TabIndex = 6;
            this.cboStatus.Visible = false;
            // 
            // txtItemCategory
            // 
            this.txtItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtItemCategory.Location = new System.Drawing.Point(152, 52);
            this.txtItemCategory.Margin = new System.Windows.Forms.Padding(0);
            this.txtItemCategory.MaxLength = 80;
            this.txtItemCategory.Name = "txtItemCategory";
            this.txtItemCategory.Size = new System.Drawing.Size(178, 21);
            this.txtItemCategory.TabIndex = 4;
            this.txtItemCategory.TextChanged += new System.EventHandler(this.txtItemCategory_TextChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(80, 101);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Status :";
            this.lblStatus.Visible = false;
            // 
            // lblItemCategory
            // 
            this.lblItemCategory.AutoSize = true;
            this.lblItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItemCategory.Location = new System.Drawing.Point(13, 55);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(122, 15);
            this.lblItemCategory.TabIndex = 2;
            this.lblItemCategory.Text = "Linen Item Category :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 106);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(353, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(179, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // LaundryItemCategoryCreateEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(377, 175);
            this.Controls.Add(this.grpCategoryDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LaundryItemCategoryCreateEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Linen Item Category";
            this.Load += new System.EventHandler(this.ManageItemCategoryAMDForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LaundryItemCategoryCreateEditForm_KeyDown);
            this.grpCategoryDetails.ResumeLayout(false);
            this.grpCategoryDetails.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpCategoryDetails;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomTextbox txtItemCategory;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomLabel lblItemCategory;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomComboBox cboCustomerDivision;
        private CustomControls.CustomLabel lblCustomerDivision;
        private CustomControls.CustomLabel customLabel1;
    }
}