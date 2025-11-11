namespace TenderCareSystem.Forms
{
    partial class SortingLaborForm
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
            this.btnUpdateSortingLabor = new CustomControls.CustomButton(this.components);
            this.btnPrint = new CustomControls.CustomButton(this.components);
            this.btnEditSortingLabor = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.dgvSortingLabor = new CustomControls.CustomDataGridView(this.components);
            this.colPickedUpDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNoOfUnsortedLinenCarts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSortingLaborHrsMins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.grpSortingLabor = new System.Windows.Forms.GroupBox();
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.dtpInvoiceDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblPickupDate = new CustomControls.CustomLabel(this.components);
            this.txtCustomerLookup = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSortingLabor)).BeginInit();
            this.grpSortingLabor.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUpdateSortingLabor);
            this.grpButtons.Controls.Add(this.btnPrint);
            this.grpButtons.Controls.Add(this.btnEditSortingLabor);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(12, 433);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(797, 53);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnUpdateSortingLabor
            // 
            this.btnUpdateSortingLabor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUpdateSortingLabor.Location = new System.Drawing.Point(390, 18);
            this.btnUpdateSortingLabor.Name = "btnUpdateSortingLabor";
            this.btnUpdateSortingLabor.Size = new System.Drawing.Size(145, 23);
            this.btnUpdateSortingLabor.TabIndex = 5;
            this.btnUpdateSortingLabor.Text = "&Update Sorting Labor";
            //this.btnUpdateSortingLabor.UseVisualStyleBackColor = true;
            this.btnUpdateSortingLabor.Click += new System.EventHandler(this.btnUpdateSortingLabor_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPrint.Location = new System.Drawing.Point(541, 18);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(75, 23);
            this.btnPrint.TabIndex = 4;
            this.btnPrint.Text = "&Print";
            //this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnEditSortingLabor
            // 
            this.btnEditSortingLabor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditSortingLabor.Location = new System.Drawing.Point(262, 18);
            this.btnEditSortingLabor.Name = "btnEditSortingLabor";
            this.btnEditSortingLabor.Size = new System.Drawing.Size(122, 23);
            this.btnEditSortingLabor.TabIndex = 2;
            this.btnEditSortingLabor.Text = "&Edit Sorting Labor";
            //this.btnEditSortingLabor.UseVisualStyleBackColor = true;
            this.btnEditSortingLabor.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(181, 18);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 23);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            //this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(14, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // dgvSortingLabor
            // 
            this.dgvSortingLabor.AllowUserToAddRows = false;
            this.dgvSortingLabor.AllowUserToDeleteRows = false;
            this.dgvSortingLabor.AllowUserToResizeRows = false;
            this.dgvSortingLabor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSortingLabor.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPickedUpDate,
            this.colCustomerName,
            this.colNoOfUnsortedLinenCarts,
            this.colSortingLaborHrsMins,
            this.colUpdatedDate,
            this.colStatus});
            this.dgvSortingLabor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvSortingLabor.Location = new System.Drawing.Point(17, 21);
            this.dgvSortingLabor.Name = "dgvSortingLabor";
            this.dgvSortingLabor.ReadOnly = true;
            this.dgvSortingLabor.RowHeadersVisible = false;
            this.dgvSortingLabor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSortingLabor.Size = new System.Drawing.Size(763, 319);
            this.dgvSortingLabor.TabIndex = 0;
            // 
            // colPickedUpDate
            // 
            this.colPickedUpDate.HeaderText = "Picked-up Date";
            this.colPickedUpDate.Name = "colPickedUpDate";
            this.colPickedUpDate.ReadOnly = true;
            // 
            // colCustomerName
            // 
            this.colCustomerName.HeaderText = "Customer Name";
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.ReadOnly = true;
            this.colCustomerName.Width = 240;
            // 
            // colNoOfUnsortedLinenCarts
            // 
            this.colNoOfUnsortedLinenCarts.HeaderText = "No. of Unsorted Linen Carts";
            this.colNoOfUnsortedLinenCarts.Name = "colNoOfUnsortedLinenCarts";
            this.colNoOfUnsortedLinenCarts.ReadOnly = true;
            // 
            // colSortingLaborHrsMins
            // 
            this.colSortingLaborHrsMins.HeaderText = "Sorting Labor (Hrs & Mins)";
            this.colSortingLaborHrsMins.Name = "colSortingLaborHrsMins";
            this.colSortingLaborHrsMins.ReadOnly = true;
            // 
            // colUpdatedDate
            // 
            this.colUpdatedDate.HeaderText = "Updated Date";
            this.colUpdatedDate.Name = "colUpdatedDate";
            this.colUpdatedDate.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "All",
            "Pending",
            "Updated",
            "Invoiced"});
            this.cboStatus.Location = new System.Drawing.Point(664, 19);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(111, 23);
            this.cboStatus.TabIndex = 5;
            // 
            // grpSortingLabor
            // 
            this.grpSortingLabor.Controls.Add(this.dgvSortingLabor);
            this.grpSortingLabor.Location = new System.Drawing.Point(12, 72);
            this.grpSortingLabor.Name = "grpSortingLabor";
            this.grpSortingLabor.Size = new System.Drawing.Size(797, 355);
            this.grpSortingLabor.TabIndex = 1;
            this.grpSortingLabor.TabStop = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(615, 22);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status :";
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.txtCustomerLookup);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.cboStatus);
            this.grpFilter.Controls.Add(this.dtpInvoiceDate);
            this.grpFilter.Controls.Add(this.lblPickupDate);
            this.grpFilter.Controls.Add(this.lblStatus);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(797, 53);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // dtpInvoiceDate
            // 
            this.dtpInvoiceDate.CustomFormat = "MM/dd/yyyy";
            this.dtpInvoiceDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpInvoiceDate.Location = new System.Drawing.Point(468, 19);
            this.dtpInvoiceDate.Name = "dtpInvoiceDate";
            this.dtpInvoiceDate.Size = new System.Drawing.Size(92, 21);
            this.dtpInvoiceDate.TabIndex = 3;
            // 
            // lblPickupDate
            // 
            this.lblPickupDate.AutoSize = true;
            this.lblPickupDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickupDate.Location = new System.Drawing.Point(386, 22);
            this.lblPickupDate.Name = "lblPickupDate";
            this.lblPickupDate.Size = new System.Drawing.Size(79, 15);
            this.lblPickupDate.TabIndex = 2;
            this.lblPickupDate.Text = "Pickup Date :";
            // 
            // txtCustomerLookup
            // 
            this.txtCustomerLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerLookup.EnsureExists = true;
            this.txtCustomerLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerLookup.IsDropDownPopulated = false;
            this.txtCustomerLookup.Location = new System.Drawing.Point(82, 19);
            this.txtCustomerLookup.LookupDropDownSize = new System.Drawing.Size(423, 190);
            this.txtCustomerLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerLookup.LookupParameter = null;
            this.txtCustomerLookup.MaxLength = 256;
            this.txtCustomerLookup.MinimumCharsForSearch = 0;
            this.txtCustomerLookup.Name = "txtCustomerLookup";
            this.txtCustomerLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerLookup.Size = new System.Drawing.Size(275, 20);
            this.txtCustomerLookup.TabIndex = 6;
            this.txtCustomerLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerLookup_LookupRecordSelected);
            this.txtCustomerLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustomerLookup_KeyPress);
            // 
            // SortingLaborForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(823, 499);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpSortingLabor);
            this.Controls.Add(this.grpFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SortingLaborForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sorting Labor";
            this.Load += new System.EventHandler(this.ManageSortingLaborForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ManageSortingLaborForm_KeyPress);
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSortingLabor)).EndInit();
            this.grpSortingLabor.ResumeLayout(false);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnView;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomDataGridView dgvSortingLabor;
        private CustomControls.CustomComboBox cboStatus;
        private System.Windows.Forms.GroupBox grpSortingLabor;
        private CustomControls.CustomLabel lblStatus;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomDateTimePicker dtpInvoiceDate;
        private CustomControls.CustomLabel lblPickupDate;
        private CustomControls.CustomButton btnEditSortingLabor;
        private CustomControls.CustomButton btnPrint;
        private CustomControls.CustomButton btnUpdateSortingLabor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPickedUpDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNoOfUnsortedLinenCarts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSortingLaborHrsMins;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private LookupControls.CustomerDeliverToNameLookupTextBox txtCustomerLookup;
    }
}