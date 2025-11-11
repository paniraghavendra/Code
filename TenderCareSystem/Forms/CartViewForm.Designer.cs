namespace TenderCareSystem.Forms
{
    partial class CartViewForm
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
            this.grpCartAssignmentHistory = new System.Windows.Forms.GroupBox();
            this.dgvCartAssignmentHistory = new CustomControls.CustomDataGridView(this.components);
            this.colLocationChangedTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocationChangedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssignedToCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryManifestNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colManifestType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colManifestDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpCartDetails = new System.Windows.Forms.GroupBox();
            this.txtHumanReadableCartID = new CustomControls.CustomTextbox(this.components);
            this.lblHumanReadableCartID = new CustomControls.CustomLabel(this.components);
            this.txtMachineReadableCartID = new CustomControls.CustomTextbox(this.components);
            this.lblMachineReadableCartID = new CustomControls.CustomLabel(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.dtpMaintenanceCompletedDate = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpMaintenanceRequestedDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblMaintenanceAndGeneralNotes = new CustomControls.CustomLabel(this.components);
            this.lblMaintenanceCompletedDate = new CustomControls.CustomLabel(this.components);
            this.grpMaintenanceHold = new System.Windows.Forms.GroupBox();
            this.rdoNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoYes = new CustomControls.CustomRadioButton(this.components);
            this.grpLocation = new System.Windows.Forms.GroupBox();
            this.rdoCustomer = new CustomControls.CustomRadioButton(this.components);
            this.rdoPlant = new CustomControls.CustomRadioButton(this.components);
            this.lblMaintenanceRequestedDate = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.lblMaintenanceHold = new CustomControls.CustomLabel(this.components);
            this.lblTareWeight = new CustomControls.CustomLabel(this.components);
            this.lblLoation = new CustomControls.CustomLabel(this.components);
            this.txtTareWeight = new CustomControls.CustomTextbox(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnEditCart = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpCartAssignmentHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartAssignmentHistory)).BeginInit();
            this.grpCartDetails.SuspendLayout();
            this.grpMaintenanceHold.SuspendLayout();
            this.grpLocation.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCartAssignmentHistory
            // 
            this.grpCartAssignmentHistory.Controls.Add(this.dgvCartAssignmentHistory);
            this.grpCartAssignmentHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCartAssignmentHistory.Location = new System.Drawing.Point(12, 324);
            this.grpCartAssignmentHistory.Name = "grpCartAssignmentHistory";
            this.grpCartAssignmentHistory.Size = new System.Drawing.Size(664, 238);
            this.grpCartAssignmentHistory.TabIndex = 1;
            this.grpCartAssignmentHistory.TabStop = false;
            this.grpCartAssignmentHistory.Text = "Cart Assignment History :";
            // 
            // dgvCartAssignmentHistory
            // 
            this.dgvCartAssignmentHistory.AllowUserToResizeRows = false;
            this.dgvCartAssignmentHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCartAssignmentHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLocationChangedTo,
            this.colLocationChangedDate,
            this.colAssignedToCustomer,
            this.colDeliveryManifestNo,
            this.colManifestType,
            this.colManifestDate});
            this.dgvCartAssignmentHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvCartAssignmentHistory.Location = new System.Drawing.Point(18, 19);
            this.dgvCartAssignmentHistory.Name = "dgvCartAssignmentHistory";
            this.dgvCartAssignmentHistory.ReadOnly = true;
            this.dgvCartAssignmentHistory.RowHeadersVisible = false;
            this.dgvCartAssignmentHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCartAssignmentHistory.Size = new System.Drawing.Size(625, 205);
            this.dgvCartAssignmentHistory.TabIndex = 0;
            // 
            // colLocationChangedTo
            // 
            this.colLocationChangedTo.HeaderText = "Location Changed To";
            this.colLocationChangedTo.Name = "colLocationChangedTo";
            this.colLocationChangedTo.ReadOnly = true;
            // 
            // colLocationChangedDate
            // 
            this.colLocationChangedDate.HeaderText = "Location Changed Date";
            this.colLocationChangedDate.Name = "colLocationChangedDate";
            this.colLocationChangedDate.ReadOnly = true;
            // 
            // colAssignedToCustomer
            // 
            this.colAssignedToCustomer.HeaderText = "Assigned To Customer";
            this.colAssignedToCustomer.Name = "colAssignedToCustomer";
            this.colAssignedToCustomer.ReadOnly = true;
            // 
            // colDeliveryManifestNo
            // 
            this.colDeliveryManifestNo.HeaderText = "Delivery Manifest No";
            this.colDeliveryManifestNo.Name = "colDeliveryManifestNo";
            this.colDeliveryManifestNo.ReadOnly = true;
            // 
            // colManifestType
            // 
            this.colManifestType.HeaderText = "Manifest Type";
            this.colManifestType.Name = "colManifestType";
            this.colManifestType.ReadOnly = true;
            // 
            // colManifestDate
            // 
            this.colManifestDate.HeaderText = "Manifest Date";
            this.colManifestDate.Name = "colManifestDate";
            this.colManifestDate.ReadOnly = true;
            // 
            // grpCartDetails
            // 
            this.grpCartDetails.Controls.Add(this.txtHumanReadableCartID);
            this.grpCartDetails.Controls.Add(this.lblHumanReadableCartID);
            this.grpCartDetails.Controls.Add(this.txtMachineReadableCartID);
            this.grpCartDetails.Controls.Add(this.lblMachineReadableCartID);
            this.grpCartDetails.Controls.Add(this.txtNotes);
            this.grpCartDetails.Controls.Add(this.cboCustomer);
            this.grpCartDetails.Controls.Add(this.dtpMaintenanceCompletedDate);
            this.grpCartDetails.Controls.Add(this.dtpMaintenanceRequestedDate);
            this.grpCartDetails.Controls.Add(this.lblMaintenanceAndGeneralNotes);
            this.grpCartDetails.Controls.Add(this.lblMaintenanceCompletedDate);
            this.grpCartDetails.Controls.Add(this.grpMaintenanceHold);
            this.grpCartDetails.Controls.Add(this.grpLocation);
            this.grpCartDetails.Controls.Add(this.lblMaintenanceRequestedDate);
            this.grpCartDetails.Controls.Add(this.lblCustomer);
            this.grpCartDetails.Controls.Add(this.lblMaintenanceHold);
            this.grpCartDetails.Controls.Add(this.lblTareWeight);
            this.grpCartDetails.Controls.Add(this.lblLoation);
            this.grpCartDetails.Controls.Add(this.txtTareWeight);
            this.grpCartDetails.Location = new System.Drawing.Point(12, 12);
            this.grpCartDetails.Name = "grpCartDetails";
            this.grpCartDetails.Size = new System.Drawing.Size(664, 306);
            this.grpCartDetails.TabIndex = 0;
            this.grpCartDetails.TabStop = false;
            // 
            // txtHumanReadableCartID
            // 
            this.txtHumanReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtHumanReadableCartID.Location = new System.Drawing.Point(214, 19);
            this.txtHumanReadableCartID.Margin = new System.Windows.Forms.Padding(0);
            this.txtHumanReadableCartID.MaxLength = 4;
            this.txtHumanReadableCartID.Name = "txtHumanReadableCartID";
            this.txtHumanReadableCartID.Size = new System.Drawing.Size(106, 21);
            this.txtHumanReadableCartID.TabIndex = 1;
            // 
            // lblHumanReadableCartID
            // 
            this.lblHumanReadableCartID.AutoSize = true;
            this.lblHumanReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHumanReadableCartID.Location = new System.Drawing.Point(55, 22);
            this.lblHumanReadableCartID.Name = "lblHumanReadableCartID";
            this.lblHumanReadableCartID.Size = new System.Drawing.Size(151, 15);
            this.lblHumanReadableCartID.TabIndex = 0;
            this.lblHumanReadableCartID.Text = "Human Readable Cart ID # :";
            // 
            // txtMachineReadableCartID
            // 
            this.txtMachineReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMachineReadableCartID.Location = new System.Drawing.Point(498, 19);
            this.txtMachineReadableCartID.Margin = new System.Windows.Forms.Padding(0);
            this.txtMachineReadableCartID.MaxLength = 10;
            this.txtMachineReadableCartID.Name = "txtMachineReadableCartID";
            this.txtMachineReadableCartID.Size = new System.Drawing.Size(145, 21);
            this.txtMachineReadableCartID.TabIndex = 3;
            // 
            // lblMachineReadableCartID
            // 
            this.lblMachineReadableCartID.AutoSize = true;
            this.lblMachineReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMachineReadableCartID.Location = new System.Drawing.Point(337, 22);
            this.lblMachineReadableCartID.Name = "lblMachineReadableCartID";
            this.lblMachineReadableCartID.Size = new System.Drawing.Size(158, 15);
            this.lblMachineReadableCartID.TabIndex = 2;
            this.lblMachineReadableCartID.Text = "Machine Readable Cart ID # :";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(210, 209);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(433, 83);
            this.txtNotes.TabIndex = 17;
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(210, 133);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(433, 23);
            this.cboCustomer.TabIndex = 11;
            // 
            // dtpMaintenanceCompletedDate
            // 
            this.dtpMaintenanceCompletedDate.CustomFormat = "MM/dd/yyyy";
            this.dtpMaintenanceCompletedDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpMaintenanceCompletedDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMaintenanceCompletedDate.Location = new System.Drawing.Point(498, 171);
            this.dtpMaintenanceCompletedDate.Name = "dtpMaintenanceCompletedDate";
            this.dtpMaintenanceCompletedDate.Size = new System.Drawing.Size(92, 21);
            this.dtpMaintenanceCompletedDate.TabIndex = 15;
            // 
            // dtpMaintenanceRequestedDate
            // 
            this.dtpMaintenanceRequestedDate.CustomFormat = "MM/dd/yyyy";
            this.dtpMaintenanceRequestedDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpMaintenanceRequestedDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMaintenanceRequestedDate.Location = new System.Drawing.Point(210, 171);
            this.dtpMaintenanceRequestedDate.Name = "dtpMaintenanceRequestedDate";
            this.dtpMaintenanceRequestedDate.Size = new System.Drawing.Size(92, 21);
            this.dtpMaintenanceRequestedDate.TabIndex = 13;
            // 
            // lblMaintenanceAndGeneralNotes
            // 
            this.lblMaintenanceAndGeneralNotes.AutoSize = true;
            this.lblMaintenanceAndGeneralNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaintenanceAndGeneralNotes.Location = new System.Drawing.Point(15, 212);
            this.lblMaintenanceAndGeneralNotes.Name = "lblMaintenanceAndGeneralNotes";
            this.lblMaintenanceAndGeneralNotes.Size = new System.Drawing.Size(191, 15);
            this.lblMaintenanceAndGeneralNotes.TabIndex = 16;
            this.lblMaintenanceAndGeneralNotes.Text = "Maintenance And General Notes :";
            // 
            // lblMaintenanceCompletedDate
            // 
            this.lblMaintenanceCompletedDate.AutoSize = true;
            this.lblMaintenanceCompletedDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaintenanceCompletedDate.Location = new System.Drawing.Point(318, 174);
            this.lblMaintenanceCompletedDate.Name = "lblMaintenanceCompletedDate";
            this.lblMaintenanceCompletedDate.Size = new System.Drawing.Size(177, 15);
            this.lblMaintenanceCompletedDate.TabIndex = 14;
            this.lblMaintenanceCompletedDate.Text = "Maintenance Completed Date :";
            // 
            // grpMaintenanceHold
            // 
            this.grpMaintenanceHold.Controls.Add(this.rdoNo);
            this.grpMaintenanceHold.Controls.Add(this.rdoYes);
            this.grpMaintenanceHold.Location = new System.Drawing.Point(498, 81);
            this.grpMaintenanceHold.Name = "grpMaintenanceHold";
            this.grpMaintenanceHold.Size = new System.Drawing.Size(106, 43);
            this.grpMaintenanceHold.TabIndex = 9;
            this.grpMaintenanceHold.TabStop = false;
            // 
            // rdoNo
            // 
            this.rdoNo.AutoSize = true;
            this.rdoNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoNo.Location = new System.Drawing.Point(53, 15);
            this.rdoNo.Name = "rdoNo";
            this.rdoNo.Size = new System.Drawing.Size(41, 19);
            this.rdoNo.TabIndex = 1;
            this.rdoNo.Text = "No";
            this.rdoNo.UseVisualStyleBackColor = true;
            // 
            // rdoYes
            // 
            this.rdoYes.AutoSize = true;
            this.rdoYes.Checked = true;
            this.rdoYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoYes.Location = new System.Drawing.Point(7, 15);
            this.rdoYes.Name = "rdoYes";
            this.rdoYes.Size = new System.Drawing.Size(45, 19);
            this.rdoYes.TabIndex = 0;
            this.rdoYes.TabStop = true;
            this.rdoYes.Text = "Yes";
            this.rdoYes.UseVisualStyleBackColor = true;
            // 
            // grpLocation
            // 
            this.grpLocation.Controls.Add(this.rdoCustomer);
            this.grpLocation.Controls.Add(this.rdoPlant);
            this.grpLocation.Location = new System.Drawing.Point(210, 81);
            this.grpLocation.Name = "grpLocation";
            this.grpLocation.Size = new System.Drawing.Size(153, 43);
            this.grpLocation.TabIndex = 7;
            this.grpLocation.TabStop = false;
            // 
            // rdoCustomer
            // 
            this.rdoCustomer.AutoSize = true;
            this.rdoCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoCustomer.Location = new System.Drawing.Point(67, 15);
            this.rdoCustomer.Name = "rdoCustomer";
            this.rdoCustomer.Size = new System.Drawing.Size(78, 19);
            this.rdoCustomer.TabIndex = 1;
            this.rdoCustomer.Text = "Customer";
            this.rdoCustomer.UseVisualStyleBackColor = true;
            // 
            // rdoPlant
            // 
            this.rdoPlant.AutoSize = true;
            this.rdoPlant.Checked = true;
            this.rdoPlant.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPlant.Location = new System.Drawing.Point(9, 15);
            this.rdoPlant.Name = "rdoPlant";
            this.rdoPlant.Size = new System.Drawing.Size(53, 19);
            this.rdoPlant.TabIndex = 0;
            this.rdoPlant.TabStop = true;
            this.rdoPlant.Text = "Plant";
            this.rdoPlant.UseVisualStyleBackColor = true;
            // 
            // lblMaintenanceRequestedDate
            // 
            this.lblMaintenanceRequestedDate.AutoSize = true;
            this.lblMaintenanceRequestedDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaintenanceRequestedDate.Location = new System.Drawing.Point(29, 174);
            this.lblMaintenanceRequestedDate.Name = "lblMaintenanceRequestedDate";
            this.lblMaintenanceRequestedDate.Size = new System.Drawing.Size(177, 15);
            this.lblMaintenanceRequestedDate.TabIndex = 12;
            this.lblMaintenanceRequestedDate.Text = "Maintenance Requested Date :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(140, 136);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 10;
            this.lblCustomer.Text = "Customer :";
            // 
            // lblMaintenanceHold
            // 
            this.lblMaintenanceHold.AutoSize = true;
            this.lblMaintenanceHold.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaintenanceHold.Location = new System.Drawing.Point(381, 98);
            this.lblMaintenanceHold.Name = "lblMaintenanceHold";
            this.lblMaintenanceHold.Size = new System.Drawing.Size(114, 15);
            this.lblMaintenanceHold.TabIndex = 8;
            this.lblMaintenanceHold.Text = "Maintenance Hold :";
            // 
            // lblTareWeight
            // 
            this.lblTareWeight.AutoSize = true;
            this.lblTareWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareWeight.Location = new System.Drawing.Point(114, 60);
            this.lblTareWeight.Name = "lblTareWeight";
            this.lblTareWeight.Size = new System.Drawing.Size(92, 15);
            this.lblTareWeight.TabIndex = 4;
            this.lblTareWeight.Text = "Tare Wt. (Lbs.) :";
            // 
            // lblLoation
            // 
            this.lblLoation.AutoSize = true;
            this.lblLoation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLoation.Location = new System.Drawing.Point(144, 98);
            this.lblLoation.Name = "lblLoation";
            this.lblLoation.Size = new System.Drawing.Size(60, 15);
            this.lblLoation.TabIndex = 6;
            this.lblLoation.Text = "Location :";
            // 
            // txtTareWeight
            // 
            this.txtTareWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtTareWeight.Location = new System.Drawing.Point(214, 57);
            this.txtTareWeight.Margin = new System.Windows.Forms.Padding(0);
            this.txtTareWeight.MaxLength = 21;
            this.txtTareWeight.Name = "txtTareWeight";
            this.txtTareWeight.Size = new System.Drawing.Size(106, 21);
            this.txtTareWeight.TabIndex = 5;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Controls.Add(this.btnEditCart);
            this.grpButtons.Location = new System.Drawing.Point(12, 568);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(664, 55);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnEditCart
            // 
            this.btnEditCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditCart.Location = new System.Drawing.Point(335, 19);
            this.btnEditCart.Name = "btnEditCart";
            this.btnEditCart.Size = new System.Drawing.Size(75, 23);
            this.btnEditCart.TabIndex = 1;
            this.btnEditCart.Text = "&Edit Cart";
            this.btnEditCart.Visible = false;
            this.btnEditCart.Click += new System.EventHandler(this.btnEditCart_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(295, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // CartViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(691, 635);
            this.Controls.Add(this.grpCartAssignmentHistory);
            this.Controls.Add(this.grpCartDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartViewForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Cart";
            this.Load += new System.EventHandler(this.ManageCartsVForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CartViewForm_KeyDown);
            this.grpCartAssignmentHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartAssignmentHistory)).EndInit();
            this.grpCartDetails.ResumeLayout(false);
            this.grpCartDetails.PerformLayout();
            this.grpMaintenanceHold.ResumeLayout(false);
            this.grpMaintenanceHold.PerformLayout();
            this.grpLocation.ResumeLayout(false);
            this.grpLocation.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpLocation;
        private CustomControls.CustomRadioButton rdoCustomer;
        private CustomControls.CustomRadioButton rdoPlant;
        private System.Windows.Forms.GroupBox grpMaintenanceHold;
        private CustomControls.CustomRadioButton rdoNo;
        private CustomControls.CustomRadioButton rdoYes;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel lblMaintenanceHold;
        private CustomControls.CustomLabel lblTareWeight;
        private CustomControls.CustomLabel lblLoation;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpCartDetails;
        private CustomControls.CustomTextbox txtTareWeight;
        private System.Windows.Forms.GroupBox grpButtons;
        private System.Windows.Forms.GroupBox grpCartAssignmentHistory;
        private CustomControls.CustomDateTimePicker dtpMaintenanceCompletedDate;
        private CustomControls.CustomDateTimePicker dtpMaintenanceRequestedDate;
        private CustomControls.CustomLabel lblMaintenanceAndGeneralNotes;
        private CustomControls.CustomLabel lblMaintenanceCompletedDate;
        private CustomControls.CustomLabel lblMaintenanceRequestedDate;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomDataGridView dgvCartAssignmentHistory;
        private CustomControls.CustomButton btnEditCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocationChangedTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocationChangedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssignedToCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryManifestNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colManifestType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colManifestDate;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomTextbox txtHumanReadableCartID;
        private CustomControls.CustomLabel lblHumanReadableCartID;
        private CustomControls.CustomTextbox txtMachineReadableCartID;
        private CustomControls.CustomLabel lblMachineReadableCartID;
    }
}