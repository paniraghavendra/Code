namespace TenderCareSystem.Forms
{
    partial class InvoicesForm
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
            this.btnPrint = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.txtCustomer = new CustomControls.CustomTextbox(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.lblInvoiceNo = new CustomControls.CustomLabel(this.components);
            this.txtNoOfUnsortedLinenCarts = new CustomControls.CustomTextbox(this.components);
            this.cboInvoicesFor = new CustomControls.CustomComboBox(this.components);
            this.lblInvoicesFor = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.grpInvoiceList = new System.Windows.Forms.GroupBox();
            this.dgvInvoiceList = new CustomControls.CustomDataGridView(this.components);
            this.colCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInvoiceNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInvoiceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNextInvoiceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpButtons.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.grpInvoiceList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoiceList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnPrint);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(11, 436);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(797, 53);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPrint.Location = new System.Drawing.Point(523, 18);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(75, 23);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Text = "&Print";
            //this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(442, 18);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            //this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(361, 18);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            //this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(279, 18);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 23);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            //this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.txtCustomer);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.lblInvoiceNo);
            this.grpFilter.Controls.Add(this.txtNoOfUnsortedLinenCarts);
            this.grpFilter.Controls.Add(this.cboInvoicesFor);
            this.grpFilter.Controls.Add(this.lblInvoicesFor);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.cboStatus);
            this.grpFilter.Controls.Add(this.lblStatus);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(11, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(797, 82);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // txtCustomer
            // 
            this.txtCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCustomer.Location = new System.Drawing.Point(99, 19);
            this.txtCustomer.Margin = new System.Windows.Forms.Padding(0);
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Size = new System.Drawing.Size(258, 21);
            this.txtCustomer.TabIndex = 12;
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(635, 51);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(27, 15);
            this.lblDateTo.TabIndex = 10;
            this.lblDateTo.Text = "To :";
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(372, 51);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(71, 15);
            this.lblDateFrom.TabIndex = 8;
            this.lblDateFrom.Text = "Date From :";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(664, 48);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(92, 21);
            this.dtpDateTo.TabIndex = 11;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(448, 48);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(92, 21);
            this.dtpDateFrom.TabIndex = 9;
            // 
            // lblInvoiceNo
            // 
            this.lblInvoiceNo.AutoSize = true;
            this.lblInvoiceNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblInvoiceNo.Location = new System.Drawing.Point(14, 51);
            this.lblInvoiceNo.Name = "lblInvoiceNo";
            this.lblInvoiceNo.Size = new System.Drawing.Size(79, 15);
            this.lblInvoiceNo.TabIndex = 6;
            this.lblInvoiceNo.Text = "Invoices No. :";
            // 
            // txtNoOfUnsortedLinenCarts
            // 
            this.txtNoOfUnsortedLinenCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNoOfUnsortedLinenCarts.Location = new System.Drawing.Point(99, 48);
            this.txtNoOfUnsortedLinenCarts.Margin = new System.Windows.Forms.Padding(0);
            this.txtNoOfUnsortedLinenCarts.Name = "txtNoOfUnsortedLinenCarts";
            this.txtNoOfUnsortedLinenCarts.Size = new System.Drawing.Size(121, 21);
            this.txtNoOfUnsortedLinenCarts.TabIndex = 7;
            // 
            // cboInvoicesFor
            // 
            this.cboInvoicesFor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInvoicesFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboInvoicesFor.FormattingEnabled = true;
            this.cboInvoicesFor.Items.AddRange(new object[] {
            "Current Month",
            "Previous Month",
            "Current Year",
            "All"});
            this.cboInvoicesFor.Location = new System.Drawing.Point(448, 19);
            this.cboInvoicesFor.Name = "cboInvoicesFor";
            this.cboInvoicesFor.Size = new System.Drawing.Size(147, 23);
            this.cboInvoicesFor.TabIndex = 3;
            // 
            // lblInvoicesFor
            // 
            this.lblInvoicesFor.AutoSize = true;
            this.lblInvoicesFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblInvoicesFor.Location = new System.Drawing.Point(365, 22);
            this.lblInvoicesFor.Name = "lblInvoicesFor";
            this.lblInvoicesFor.Size = new System.Drawing.Size(78, 15);
            this.lblInvoicesFor.TabIndex = 2;
            this.lblInvoicesFor.Text = "Invoices For :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(27, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "Unlocked",
            "Locked"});
            this.cboStatus.Location = new System.Drawing.Point(664, 19);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(111, 23);
            this.cboStatus.TabIndex = 5;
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
            // grpInvoiceList
            // 
            this.grpInvoiceList.Controls.Add(this.dgvInvoiceList);
            this.grpInvoiceList.Location = new System.Drawing.Point(11, 100);
            this.grpInvoiceList.Name = "grpInvoiceList";
            this.grpInvoiceList.Size = new System.Drawing.Size(797, 327);
            this.grpInvoiceList.TabIndex = 1;
            this.grpInvoiceList.TabStop = false;
            // 
            // dgvInvoiceList
            // 
            this.dgvInvoiceList.AllowUserToAddRows = false;
            this.dgvInvoiceList.AllowUserToDeleteRows = false;
            this.dgvInvoiceList.AllowUserToResizeRows = false;
            this.dgvInvoiceList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInvoiceList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCustomerName,
            this.colInvoiceNo,
            this.colInvoiceDate,
            this.colNextInvoiceDate,
            this.colStatus});
            this.dgvInvoiceList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvInvoiceList.Location = new System.Drawing.Point(17, 22);
            this.dgvInvoiceList.Name = "dgvInvoiceList";
            this.dgvInvoiceList.ReadOnly = true;
            this.dgvInvoiceList.RowHeadersVisible = false;
            this.dgvInvoiceList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInvoiceList.Size = new System.Drawing.Size(763, 289);
            this.dgvInvoiceList.TabIndex = 0;
            // 
            // colCustomerName
            // 
            this.colCustomerName.HeaderText = "Customer Name";
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.ReadOnly = true;
            this.colCustomerName.Width = 250;
            // 
            // colInvoiceNo
            // 
            this.colInvoiceNo.HeaderText = "Invoice No";
            this.colInvoiceNo.Name = "colInvoiceNo";
            this.colInvoiceNo.ReadOnly = true;
            // 
            // colInvoiceDate
            // 
            this.colInvoiceDate.HeaderText = "Invoice Date";
            this.colInvoiceDate.Name = "colInvoiceDate";
            this.colInvoiceDate.ReadOnly = true;
            // 
            // colNextInvoiceDate
            // 
            this.colNextInvoiceDate.HeaderText = "Next Invoice Date";
            this.colNextInvoiceDate.Name = "colNextInvoiceDate";
            this.colNextInvoiceDate.ReadOnly = true;
            this.colNextInvoiceDate.Width = 150;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 135;
            // 
            // InvoicesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 502);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpInvoiceList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InvoicesForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Invoicing";
            this.Load += new System.EventHandler(this.ManageInvoicesForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ManageInvoicesForm_KeyPress);
            this.grpButtons.ResumeLayout(false);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpInvoiceList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoiceList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnView;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.GroupBox grpInvoiceList;
        private CustomControls.CustomDataGridView dgvInvoiceList;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomComboBox cboInvoicesFor;
        private CustomControls.CustomLabel lblInvoicesFor;
        private CustomControls.CustomButton btnPrint;
        private CustomControls.CustomLabel lblInvoiceNo;
        private CustomControls.CustomTextbox txtNoOfUnsortedLinenCarts;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomLabel lblDateFrom;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNextInvoiceDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private CustomControls.CustomTextbox txtCustomer;
    }
}