namespace TenderCareSystem.Forms
{
    partial class CustomerUserListForm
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
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.grpCustomersList = new System.Windows.Forms.GroupBox();
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvCustomersList = new CustomControls.CustomDataGridView(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.txtCustomerLookup = new TenderCareSystem.LookupControls.CustomerBillToNameLookupTextBox();
            this.txtEmailLookup = new TenderCareSystem.LookupControls.CustomerUserEmailLookupTextBox();
            this.txtNameLookup = new TenderCareSystem.LookupControls.CustomerUserFirstNameLookupTextBox();
            this.cboDesignation = new CustomControls.CustomComboBox(this.components);
            this.lblDesignation = new CustomControls.CustomLabel(this.components);
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.lblEmail = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.lblName = new CustomControls.CustomLabel(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.grpButtons.SuspendLayout();
            this.grpCustomersList.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomersList)).BeginInit();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUnlock);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(12, 373);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(797, 53);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(554, 18);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(331, 18);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(250, 18);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(168, 18);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 23);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpCustomersList
            // 
            this.grpCustomersList.Controls.Add(this.tlpRowLable);
            this.grpCustomersList.Controls.Add(this.dgvCustomersList);
            this.grpCustomersList.Location = new System.Drawing.Point(12, 100);
            this.grpCustomersList.Name = "grpCustomersList";
            this.grpCustomersList.Size = new System.Drawing.Size(797, 267);
            this.grpCustomersList.TabIndex = 1;
            this.grpCustomersList.TabStop = false;
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(625, -4);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(156, 21);
            this.tlpRowLable.TabIndex = 14;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(3, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(150, 21);
            this.lblRowsOutOf.TabIndex = 3;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvCustomersList
            // 
            this.dgvCustomersList.AllowUserToAddRows = false;
            this.dgvCustomersList.AllowUserToDeleteRows = false;
            this.dgvCustomersList.AllowUserToResizeRows = false;
            this.dgvCustomersList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomersList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvCustomersList.Location = new System.Drawing.Point(14, 19);
            this.dgvCustomersList.MultiSelect = false;
            this.dgvCustomersList.Name = "dgvCustomersList";
            this.dgvCustomersList.ReadOnly = true;
            this.dgvCustomersList.RowHeadersVisible = false;
            this.dgvCustomersList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomersList.Size = new System.Drawing.Size(763, 233);
            this.dgvCustomersList.TabIndex = 0;
            this.dgvCustomersList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCustomersList_CellMouseDoubleClick);
            this.dgvCustomersList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCustomersList_KeyDown);
            this.dgvCustomersList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvCustomersList_KeyPress);
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.txtCustomerLookup);
            this.grpFilter.Controls.Add(this.txtEmailLookup);
            this.grpFilter.Controls.Add(this.txtNameLookup);
            this.grpFilter.Controls.Add(this.cboDesignation);
            this.grpFilter.Controls.Add(this.lblDesignation);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.cboStatus);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Controls.Add(this.lblStatus);
            this.grpFilter.Controls.Add(this.lblEmail);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.lblName);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(797, 82);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // txtCustomerLookup
            // 
            this.txtCustomerLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerLookup.EnsureExists = true;
            this.txtCustomerLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerLookup.IsDropDownPopulated = false;
            this.txtCustomerLookup.Location = new System.Drawing.Point(361, 19);
            this.txtCustomerLookup.LookupDropDownSize = new System.Drawing.Size(172, 190);
            this.txtCustomerLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerLookup.LookupParameter = null;
            this.txtCustomerLookup.MaxLength = 265;
            this.txtCustomerLookup.MinimumCharsForSearch = 0;
            this.txtCustomerLookup.Name = "txtCustomerLookup";
            this.txtCustomerLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerLookup.Size = new System.Drawing.Size(172, 20);
            this.txtCustomerLookup.TabIndex = 3;
            this.txtCustomerLookup.TabStop = false;
            this.txtCustomerLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerLookup_LookupRecordSelected);
            this.txtCustomerLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNameLookup_KeyPress);
            // 
            // txtEmailLookup
            // 
            this.txtEmailLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtEmailLookup.EnsureExists = true;
            this.txtEmailLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailLookup.IsDropDownPopulated = false;
            this.txtEmailLookup.Location = new System.Drawing.Point(631, 19);
            this.txtEmailLookup.LookupDropDownSize = new System.Drawing.Size(149, 190);
            this.txtEmailLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtEmailLookup.LookupParameter = null;
            this.txtEmailLookup.MaxLength = 30;
            this.txtEmailLookup.MinimumCharsForSearch = 0;
            this.txtEmailLookup.Name = "txtEmailLookup";
            this.txtEmailLookup.ReturnValueColumnIndex = 0;
            this.txtEmailLookup.Size = new System.Drawing.Size(149, 20);
            this.txtEmailLookup.TabIndex = 5;
            this.txtEmailLookup.TabStop = false;
            this.txtEmailLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtEmailLookup_LookupRecordSelected);
            this.txtEmailLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNameLookup_KeyPress);
            // 
            // txtNameLookup
            // 
            this.txtNameLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtNameLookup.EnsureExists = true;
            this.txtNameLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNameLookup.IsDropDownPopulated = false;
            this.txtNameLookup.Location = new System.Drawing.Point(64, 19);
            this.txtNameLookup.LookupDropDownSize = new System.Drawing.Size(215, 190);
            this.txtNameLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtNameLookup.LookupParameter = null;
            this.txtNameLookup.MaxLength = 256;
            this.txtNameLookup.MinimumCharsForSearch = 0;
            this.txtNameLookup.Name = "txtNameLookup";
            this.txtNameLookup.ReturnValueColumnIndex = 0;
            this.txtNameLookup.Size = new System.Drawing.Size(215, 20);
            this.txtNameLookup.TabIndex = 1;
            this.txtNameLookup.TabStop = false;
            this.txtNameLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtNameLookup_LookupRecordSelected);
            this.txtNameLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNameLookup_KeyPress);
            // 
            // cboDesignation
            // 
            this.cboDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDesignation.FormattingEnabled = true;
            this.cboDesignation.Items.AddRange(new object[] {
            "All",
            "Manager",
            "Assistant Manager",
            "Operator"});
            this.cboDesignation.Location = new System.Drawing.Point(271, 46);
            this.cboDesignation.Name = "cboDesignation";
            this.cboDesignation.Size = new System.Drawing.Size(154, 23);
            this.cboDesignation.TabIndex = 9;
            this.cboDesignation.SelectionChangeCommitted += new System.EventHandler(this.cboStatus_SelectionChangeCommitted);
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDesignation.Location = new System.Drawing.Point(188, 49);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(79, 15);
            this.lblDesignation.TabIndex = 8;
            this.lblDesignation.Text = "Designation :";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(688, 46);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(92, 21);
            this.dtpDateTo.TabIndex = 13;
            this.dtpDateTo.Visible = false;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(559, 46);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(92, 21);
            this.dtpDateFrom.TabIndex = 11;
            this.dtpDateFrom.Visible = false;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(64, 46);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(105, 23);
            this.cboStatus.TabIndex = 7;
            this.cboStatus.SelectionChangeCommitted += new System.EventHandler(this.cboStatus_SelectionChangeCommitted);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(658, 49);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(27, 15);
            this.lblDateTo.TabIndex = 12;
            this.lblDateTo.Text = "To :";
            this.lblDateTo.Visible = false;
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(485, 49);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(71, 15);
            this.lblDateFrom.TabIndex = 10;
            this.lblDateFrom.Text = "Date From :";
            this.lblDateFrom.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(14, 49);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status :";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmail.Location = new System.Drawing.Point(541, 22);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(85, 15);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email / Login :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(291, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Customer :";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblName.Location = new System.Drawing.Point(11, 22);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(47, 15);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name :";
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(412, 18);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(136, 23);
            this.btnUnlock.TabIndex = 6;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // CustomerUserListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 440);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCustomersList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerUserListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Users";
            this.Load += new System.EventHandler(this.ManageCustomerUsersForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerUserListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpCustomersList.ResumeLayout(false);
            this.grpCustomersList.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomersList)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnView;
        private System.Windows.Forms.GroupBox grpCustomersList;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomLabel lblEmail;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel lblName;
        private CustomControls.CustomComboBox cboDesignation;
        private CustomControls.CustomLabel lblDesignation;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomLabel lblDateFrom;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomDataGridView dgvCustomersList;
        private CustomControls.CustomButton btnClose;
        private LookupControls.CustomerBillToNameLookupTextBox txtCustomerLookup;
        private LookupControls.CustomerUserEmailLookupTextBox txtEmailLookup;
        private LookupControls.CustomerUserFirstNameLookupTextBox txtNameLookup;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private System.Windows.Forms.Timer timer1;
        private CustomControls.CustomButton btnUnlock;
    }
}