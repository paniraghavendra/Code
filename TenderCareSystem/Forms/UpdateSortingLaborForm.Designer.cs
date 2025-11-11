namespace TenderCareSystem.Forms
{
    partial class UpdateSortingLaborForm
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
            this.lblMins = new CustomControls.CustomLabel(this.components);
            this.grpSortingLaborDetails = new System.Windows.Forms.GroupBox();
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.lblHrs = new CustomControls.CustomLabel(this.components);
            this.txtHrs = new CustomControls.CustomTextbox(this.components);
            this.txtMins = new CustomControls.CustomTextbox(this.components);
            this.cboCustomerName = new CustomControls.CustomComboBox(this.components);
            this.dtpPickupDate = new CustomControls.CustomDateTimePicker(this.components);
            this.txtNoOfUnsortedLinenCarts = new CustomControls.CustomTextbox(this.components);
            this.lblSortingLabor = new CustomControls.CustomLabel(this.components);
            this.lblNoOfUnsortedLinenCarts = new CustomControls.CustomLabel(this.components);
            this.lblPickupDate = new CustomControls.CustomLabel(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpSortingLaborDetails.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMins
            // 
            this.lblMins.AutoSize = true;
            this.lblMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMins.Location = new System.Drawing.Point(263, 106);
            this.lblMins.Name = "lblMins";
            this.lblMins.Size = new System.Drawing.Size(34, 15);
            this.lblMins.TabIndex = 9;
            this.lblMins.Text = "Mins";
            // 
            // grpSortingLaborDetails
            // 
            this.grpSortingLaborDetails.Controls.Add(this.cboStatus);
            this.grpSortingLaborDetails.Controls.Add(this.lblStatus);
            this.grpSortingLaborDetails.Controls.Add(this.lblMins);
            this.grpSortingLaborDetails.Controls.Add(this.lblHrs);
            this.grpSortingLaborDetails.Controls.Add(this.txtHrs);
            this.grpSortingLaborDetails.Controls.Add(this.txtMins);
            this.grpSortingLaborDetails.Controls.Add(this.cboCustomerName);
            this.grpSortingLaborDetails.Controls.Add(this.dtpPickupDate);
            this.grpSortingLaborDetails.Controls.Add(this.txtNoOfUnsortedLinenCarts);
            this.grpSortingLaborDetails.Controls.Add(this.lblSortingLabor);
            this.grpSortingLaborDetails.Controls.Add(this.lblNoOfUnsortedLinenCarts);
            this.grpSortingLaborDetails.Controls.Add(this.lblPickupDate);
            this.grpSortingLaborDetails.Controls.Add(this.lblCustomerName);
            this.grpSortingLaborDetails.Location = new System.Drawing.Point(12, 12);
            this.grpSortingLaborDetails.Name = "grpSortingLaborDetails";
            this.grpSortingLaborDetails.Size = new System.Drawing.Size(523, 165);
            this.grpSortingLaborDetails.TabIndex = 0;
            this.grpSortingLaborDetails.TabStop = false;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "Pending",
            "Updated"});
            this.cboStatus.Location = new System.Drawing.Point(207, 130);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(121, 23);
            this.cboStatus.TabIndex = 12;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(155, 133);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "Status :";
            // 
            // lblHrs
            // 
            this.lblHrs.AutoSize = true;
            this.lblHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHrs.Location = new System.Drawing.Point(200, 106);
            this.lblHrs.Name = "lblHrs";
            this.lblHrs.Size = new System.Drawing.Size(26, 15);
            this.lblHrs.TabIndex = 7;
            this.lblHrs.Text = "Hrs";
            // 
            // txtHrs
            // 
            this.txtHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtHrs.Location = new System.Drawing.Point(227, 103);
            this.txtHrs.Margin = new System.Windows.Forms.Padding(0);
            this.txtHrs.Name = "txtHrs";
            this.txtHrs.Size = new System.Drawing.Size(30, 21);
            this.txtHrs.TabIndex = 8;
            // 
            // txtMins
            // 
            this.txtMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMins.Location = new System.Drawing.Point(299, 103);
            this.txtMins.Margin = new System.Windows.Forms.Padding(0);
            this.txtMins.Name = "txtMins";
            this.txtMins.Size = new System.Drawing.Size(30, 21);
            this.txtMins.TabIndex = 10;
            // 
            // cboCustomerName
            // 
            this.cboCustomerName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerName.Enabled = false;
            this.cboCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerName.FormattingEnabled = true;
            this.cboCustomerName.Location = new System.Drawing.Point(207, 47);
            this.cboCustomerName.Name = "cboCustomerName";
            this.cboCustomerName.Size = new System.Drawing.Size(300, 23);
            this.cboCustomerName.TabIndex = 3;
            // 
            // dtpPickupDate
            // 
            this.dtpPickupDate.CustomFormat = "MM/dd/yyyy";
            this.dtpPickupDate.Enabled = false;
            this.dtpPickupDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpPickupDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPickupDate.Location = new System.Drawing.Point(207, 19);
            this.dtpPickupDate.Name = "dtpPickupDate";
            this.dtpPickupDate.Size = new System.Drawing.Size(92, 21);
            this.dtpPickupDate.TabIndex = 1;
            // 
            // txtNoOfUnsortedLinenCarts
            // 
            this.txtNoOfUnsortedLinenCarts.Enabled = false;
            this.txtNoOfUnsortedLinenCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNoOfUnsortedLinenCarts.Location = new System.Drawing.Point(207, 75);
            this.txtNoOfUnsortedLinenCarts.Margin = new System.Windows.Forms.Padding(0);
            this.txtNoOfUnsortedLinenCarts.Name = "txtNoOfUnsortedLinenCarts";
            this.txtNoOfUnsortedLinenCarts.Size = new System.Drawing.Size(121, 21);
            this.txtNoOfUnsortedLinenCarts.TabIndex = 5;
            // 
            // lblSortingLabor
            // 
            this.lblSortingLabor.AutoSize = true;
            this.lblSortingLabor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSortingLabor.Location = new System.Drawing.Point(115, 106);
            this.lblSortingLabor.Name = "lblSortingLabor";
            this.lblSortingLabor.Size = new System.Drawing.Size(87, 15);
            this.lblSortingLabor.TabIndex = 6;
            this.lblSortingLabor.Text = "Sorting Labor :";
            // 
            // lblNoOfUnsortedLinenCarts
            // 
            this.lblNoOfUnsortedLinenCarts.AutoSize = true;
            this.lblNoOfUnsortedLinenCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNoOfUnsortedLinenCarts.Location = new System.Drawing.Point(11, 78);
            this.lblNoOfUnsortedLinenCarts.Name = "lblNoOfUnsortedLinenCarts";
            this.lblNoOfUnsortedLinenCarts.Size = new System.Drawing.Size(191, 15);
            this.lblNoOfUnsortedLinenCarts.TabIndex = 4;
            this.lblNoOfUnsortedLinenCarts.Text = "Number Of Unsorted Linen Carts :";
            // 
            // lblPickupDate
            // 
            this.lblPickupDate.AutoSize = true;
            this.lblPickupDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickupDate.Location = new System.Drawing.Point(123, 22);
            this.lblPickupDate.Name = "lblPickupDate";
            this.lblPickupDate.Size = new System.Drawing.Size(79, 15);
            this.lblPickupDate.TabIndex = 0;
            this.lblPickupDate.Text = "Pickup Date :";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerName.Location = new System.Drawing.Point(99, 50);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(103, 15);
            this.lblCustomerName.TabIndex = 2;
            this.lblCustomerName.Text = "Customer Name :";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(264, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 183);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(523, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(183, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // UpdateSortingLaborForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(549, 253);
            this.Controls.Add(this.grpSortingLaborDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UpdateSortingLaborForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Sorting Labor";
            this.Load += new System.EventHandler(this.UpdateSortingLaborForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.UpdateSortingLaborForm_KeyPress);
            this.grpSortingLaborDetails.ResumeLayout(false);
            this.grpSortingLaborDetails.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomLabel lblMins;
        private System.Windows.Forms.GroupBox grpSortingLaborDetails;
        private CustomControls.CustomLabel lblHrs;
        private CustomControls.CustomTextbox txtHrs;
        private CustomControls.CustomTextbox txtMins;
        private CustomControls.CustomComboBox cboCustomerName;
        private CustomControls.CustomDateTimePicker dtpPickupDate;
        private CustomControls.CustomTextbox txtNoOfUnsortedLinenCarts;
        private CustomControls.CustomLabel lblSortingLabor;
        private CustomControls.CustomLabel lblNoOfUnsortedLinenCarts;
        private CustomControls.CustomLabel lblPickupDate;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomLabel lblStatus;
    }
}