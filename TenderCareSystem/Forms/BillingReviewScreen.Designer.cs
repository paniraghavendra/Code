namespace TenderCareSystem.Forms
{
    partial class BillingReviewScreen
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
            this.cboTodateMins = new CustomControls.CustomComboBox(this.components);
            this.cboTodateHrs = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblToDate = new CustomControls.CustomLabel(this.components);
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.btnShow = new CustomControls.CustomButton(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.cmdUpdate = new CustomControls.CustomButton(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Customer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Division = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BeginDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SystemCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Review = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboTodateMins
            // 
            this.cboTodateMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTodateMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTodateMins.FormattingEnabled = true;
            this.cboTodateMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboTodateMins.Location = new System.Drawing.Point(492, 19);
            this.cboTodateMins.Name = "cboTodateMins";
            this.cboTodateMins.Size = new System.Drawing.Size(43, 23);
            this.cboTodateMins.TabIndex = 57;
            // 
            // cboTodateHrs
            // 
            this.cboTodateHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTodateHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTodateHrs.FormattingEnabled = true;
            this.cboTodateHrs.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.cboTodateHrs.Location = new System.Drawing.Point(448, 19);
            this.cboTodateHrs.Name = "cboTodateHrs";
            this.cboTodateHrs.Size = new System.Drawing.Size(43, 23);
            this.cboTodateHrs.TabIndex = 56;
            // 
            // cboFromDateTimeMins
            // 
            this.cboFromDateTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromDateTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromDateTimeMins.FormattingEnabled = true;
            this.cboFromDateTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboFromDateTimeMins.Location = new System.Drawing.Point(228, 19);
            this.cboFromDateTimeMins.Name = "cboFromDateTimeMins";
            this.cboFromDateTimeMins.Size = new System.Drawing.Size(43, 23);
            this.cboFromDateTimeMins.TabIndex = 55;
            // 
            // cboFromDateTimeHrs
            // 
            this.cboFromDateTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromDateTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromDateTimeHrs.FormattingEnabled = true;
            this.cboFromDateTimeHrs.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.cboFromDateTimeHrs.Location = new System.Drawing.Point(183, 19);
            this.cboFromDateTimeHrs.Name = "cboFromDateTimeHrs";
            this.cboFromDateTimeHrs.Size = new System.Drawing.Size(43, 23);
            this.cboFromDateTimeHrs.TabIndex = 54;
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(354, 19);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(92, 21);
            this.dtpToDate.TabIndex = 53;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(294, 19);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(56, 15);
            this.lblToDate.TabIndex = 52;
            this.lblToDate.Text = "To Date :";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "MM/dd/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(89, 19);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(92, 21);
            this.dtpFromDate.TabIndex = 51;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(12, 19);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblFromDate.TabIndex = 50;
            this.lblFromDate.Text = "From Date :";
            // 
            // btnShow
            // 
            this.btnShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnShow.Location = new System.Drawing.Point(949, 53);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(75, 23);
            this.btnShow.TabIndex = 49;
            this.btnShow.Text = "&Show";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(622, 54);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(111, 23);
            this.cboDivision.TabIndex = 48;
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(542, 54);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(76, 15);
            this.lblDivision.TabIndex = 47;
            this.lblDivision.Text = "Cost Center :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(622, 19);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(265, 23);
            this.cboCustomer.TabIndex = 46;
            // 
            // cmdUpdate
            // 
            this.cmdUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmdUpdate.Location = new System.Drawing.Point(472, 16);
            this.cmdUpdate.Name = "cmdUpdate";
            this.cmdUpdate.Size = new System.Drawing.Size(75, 23);
            this.cmdUpdate.TabIndex = 58;
            this.cmdUpdate.Text = "&Update";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(542, 19);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 45;
            this.lblCustomer.Text = "Customer :";
            // 
            // dgvData
            // 
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Customer,
            this.Division,
            this.BeginDate,
            this.EndDate,
            this.InvoiceNumber,
            this.InvoiceCost,
            this.SystemCost,
            this.Review});
            this.dgvData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnF2;
            this.dgvData.Location = new System.Drawing.Point(3, 3);
            this.dgvData.Name = "dgvData";
            this.dgvData.RowHeadersVisible = false;
            this.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvData.Size = new System.Drawing.Size(1053, 526);
            this.dgvData.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmdUpdate);
            this.groupBox2.Location = new System.Drawing.Point(12, 635);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1059, 53);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvData);
            this.panel1.Location = new System.Drawing.Point(12, 102);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1059, 532);
            this.panel1.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboTodateMins);
            this.groupBox1.Controls.Add(this.cboTodateHrs);
            this.groupBox1.Controls.Add(this.cboFromDateTimeMins);
            this.groupBox1.Controls.Add(this.cboFromDateTimeHrs);
            this.groupBox1.Controls.Add(this.dtpToDate);
            this.groupBox1.Controls.Add(this.lblToDate);
            this.groupBox1.Controls.Add(this.dtpFromDate);
            this.groupBox1.Controls.Add(this.lblFromDate);
            this.groupBox1.Controls.Add(this.btnShow);
            this.groupBox1.Controls.Add(this.cboDivision);
            this.groupBox1.Controls.Add(this.lblDivision);
            this.groupBox1.Controls.Add(this.cboCustomer);
            this.groupBox1.Controls.Add(this.lblCustomer);
            this.groupBox1.Location = new System.Drawing.Point(12, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1059, 91);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // Customer
            // 
            this.Customer.HeaderText = "Customer";
            this.Customer.Name = "Customer";
            this.Customer.ReadOnly = true;
            // 
            // Division
            // 
            this.Division.HeaderText = "Division";
            this.Division.Name = "Division";
            this.Division.Width = 80;
            // 
            // BeginDate
            // 
            this.BeginDate.HeaderText = "Begin Date";
            this.BeginDate.Name = "BeginDate";
            this.BeginDate.ReadOnly = true;
            this.BeginDate.Width = 120;
            // 
            // EndDate
            // 
            this.EndDate.HeaderText = "End Date";
            this.EndDate.Name = "EndDate";
            this.EndDate.ReadOnly = true;
            this.EndDate.Width = 80;
            // 
            // InvoiceNumber
            // 
            this.InvoiceNumber.HeaderText = "Invoice Number";
            this.InvoiceNumber.Name = "InvoiceNumber";
            this.InvoiceNumber.ReadOnly = true;
            // 
            // InvoiceCost
            // 
            this.InvoiceCost.HeaderText = "Invoice Cost";
            this.InvoiceCost.Name = "InvoiceCost";
            this.InvoiceCost.ReadOnly = true;
            this.InvoiceCost.Width = 80;
            // 
            // SystemCost
            // 
            this.SystemCost.HeaderText = "System Cost";
            this.SystemCost.Name = "SystemCost";
            this.SystemCost.ReadOnly = true;
            this.SystemCost.Width = 80;
            // 
            // Review
            // 
            this.Review.HeaderText = "Review Status";
            this.Review.Name = "Review";
            // 
            // BillingReviewScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 690);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Name = "BillingReviewScreen";
            this.Text = "Billing Review Screen";
            this.Load += new System.EventHandler(this.BillingReviewScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomComboBox cboTodateMins;
        private CustomControls.CustomComboBox cboTodateHrs;
        private CustomControls.CustomComboBox cboFromDateTimeMins;
        private CustomControls.CustomComboBox cboFromDateTimeHrs;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel lblToDate;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
        private CustomControls.CustomButton btnShow;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomButton cmdUpdate;
        private CustomControls.CustomLabel lblCustomer;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Customer;
        private System.Windows.Forms.DataGridViewTextBoxColumn Division;
        private System.Windows.Forms.DataGridViewTextBoxColumn BeginDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn SystemCost;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Review;
    }
}