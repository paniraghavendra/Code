namespace TenderCareSystem.Forms
{
    partial class SelectCustomerForm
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
            this.grpSortingLaborDetails = new System.Windows.Forms.GroupBox();
            this.cboCustomerDivision = new CustomControls.CustomComboBox(this.components);
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.cboCustomerName = new CustomControls.CustomComboBox(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpSortingLaborDetails.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpSortingLaborDetails
            // 
            this.grpSortingLaborDetails.Controls.Add(this.cboCustomerDivision);
            this.grpSortingLaborDetails.Controls.Add(this.lblCustomerDivision);
            this.grpSortingLaborDetails.Controls.Add(this.cboCustomerName);
            this.grpSortingLaborDetails.Controls.Add(this.lblCustomerName);
            this.grpSortingLaborDetails.Location = new System.Drawing.Point(12, 12);
            this.grpSortingLaborDetails.Name = "grpSortingLaborDetails";
            this.grpSortingLaborDetails.Size = new System.Drawing.Size(526, 97);
            this.grpSortingLaborDetails.TabIndex = 0;
            this.grpSortingLaborDetails.TabStop = false;
            // 
            // cboCustomerDivision
            // 
            this.cboCustomerDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerDivision.FormattingEnabled = true;
            this.cboCustomerDivision.Location = new System.Drawing.Point(136, 57);
            this.cboCustomerDivision.Name = "cboCustomerDivision";
            this.cboCustomerDivision.Size = new System.Drawing.Size(181, 23);
            this.cboCustomerDivision.TabIndex = 3;
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(19, 60);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(112, 15);
            this.lblCustomerDivision.TabIndex = 2;
            this.lblCustomerDivision.Text = "Customer Division :";
            // 
            // cboCustomerName
            // 
            this.cboCustomerName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerName.FormattingEnabled = true;
            this.cboCustomerName.Location = new System.Drawing.Point(136, 19);
            this.cboCustomerName.Name = "cboCustomerName";
            this.cboCustomerName.Size = new System.Drawing.Size(367, 23);
            this.cboCustomerName.TabIndex = 1;
            this.cboCustomerName.SelectionChangeCommitted += new System.EventHandler(this.cboCustomerName_SelectionChangeCommitted);
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerName.Location = new System.Drawing.Point(28, 22);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(103, 15);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Text = "Customer Name :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 115);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(528, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(264, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(183, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // SelectCustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(552, 183);
            this.Controls.Add(this.grpSortingLaborDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SelectCustomerForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Customer";
            this.Load += new System.EventHandler(this.PerformSoilInSelectCustomerForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SoilInSelectCustomerForm_KeyDown);
            this.grpSortingLaborDetails.ResumeLayout(false);
            this.grpSortingLaborDetails.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSortingLaborDetails;
        private CustomControls.CustomComboBox cboCustomerName;
        private CustomControls.CustomLabel lblCustomerName;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboCustomerDivision;
        private CustomControls.CustomLabel lblCustomerDivision;
    }
}