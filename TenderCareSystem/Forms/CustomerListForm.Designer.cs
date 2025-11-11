namespace TenderCareSystem.Forms
{
    partial class CustomerListForm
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
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnDelete = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.grpCustomersList = new System.Windows.Forms.GroupBox();
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvCustomersList = new CustomControls.CustomDataGridView(this.components);
            this.lblDeliverToName = new CustomControls.CustomLabel(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.cmbStatus = new CustomControls.CustomComboBox(this.components);
            this.lblCustomerStatus = new CustomControls.CustomLabel(this.components);
            this.txtCity = new TenderCareSystem.LookupControls.CustomerCityLookupTextbox();
            this.txtContactPersonLookup = new TenderCareSystem.LookupControls.CustomerAttentionToLookupTexbBox();
            this.txtBillToNameLookup = new TenderCareSystem.LookupControls.CustomerBillToNameLookupTextBox();
            this.txtDeliverToNameLookup = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.lblLocation = new CustomControls.CustomLabel(this.components);
            this.lblContactPerson = new CustomControls.CustomLabel(this.components);
            this.lblBillToName = new CustomControls.CustomLabel(this.components);
            this.txtCodeLookUp = new TenderCareSystem.LookupControls.CustomerAttentionToLookupTexbBox();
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
            this.grpButtons.Controls.Add(this.btnDelete);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(16, 533);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Size = new System.Drawing.Size(1063, 65);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(603, 22);
            this.btnUnlock.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(181, 28);
            this.btnUnlock.TabIndex = 4;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(792, 22);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 28);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDelete.Location = new System.Drawing.Point(495, 22);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 28);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(387, 22);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 28);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(279, 22);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 28);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(169, 22);
            this.btnView.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(100, 28);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpCustomersList
            // 
            this.grpCustomersList.Controls.Add(this.tlpRowLable);
            this.grpCustomersList.Controls.Add(this.dgvCustomersList);
            this.grpCustomersList.Location = new System.Drawing.Point(16, 87);
            this.grpCustomersList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCustomersList.Name = "grpCustomersList";
            this.grpCustomersList.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCustomersList.Size = new System.Drawing.Size(1063, 438);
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
            this.tlpRowLable.Location = new System.Drawing.Point(792, -5);
            this.tlpRowLable.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(252, 26);
            this.tlpRowLable.TabIndex = 6;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(65, 0);
            this.lblRowsOutOf.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(183, 26);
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
            this.dgvCustomersList.Location = new System.Drawing.Point(23, 26);
            this.dgvCustomersList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvCustomersList.MultiSelect = false;
            this.dgvCustomersList.Name = "dgvCustomersList";
            this.dgvCustomersList.ReadOnly = true;
            this.dgvCustomersList.RowHeadersVisible = false;
            this.dgvCustomersList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomersList.Size = new System.Drawing.Size(1017, 389);
            this.dgvCustomersList.TabIndex = 0;
            this.dgvCustomersList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCustomersList_CellMouseDoubleClick);
            this.dgvCustomersList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCustomersList_KeyDown);
            this.dgvCustomersList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvCustomersList_KeyPress);
            // 
            // lblDeliverToName
            // 
            this.lblDeliverToName.AutoSize = true;
            this.lblDeliverToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDeliverToName.Location = new System.Drawing.Point(19, 27);
            this.lblDeliverToName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeliverToName.Name = "lblDeliverToName";
            this.lblDeliverToName.Size = new System.Drawing.Size(127, 18);
            this.lblDeliverToName.TabIndex = 0;
            this.lblDeliverToName.Text = "Deliver To Name :";
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.cmbStatus);
            this.grpFilter.Controls.Add(this.lblCustomerStatus);
            this.grpFilter.Controls.Add(this.txtCity);
            this.grpFilter.Controls.Add(this.txtContactPersonLookup);
            this.grpFilter.Controls.Add(this.txtBillToNameLookup);
            this.grpFilter.Controls.Add(this.txtDeliverToNameLookup);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.cboStatus);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Controls.Add(this.lblStatus);
            this.grpFilter.Controls.Add(this.lblLocation);
            this.grpFilter.Controls.Add(this.lblContactPerson);
            this.grpFilter.Controls.Add(this.lblBillToName);
            this.grpFilter.Controls.Add(this.lblDeliverToName);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(16, 15);
            this.grpFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpFilter.Size = new System.Drawing.Size(1063, 60);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // cmbStatus
            // 
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "<All>",
            "Active",
            "Inactive"});
            this.cmbStatus.Location = new System.Drawing.Point(893, 23);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbStatus.MaxDropDownItems = 3;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(160, 26);
            this.cmbStatus.TabIndex = 2;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // lblCustomerStatus
            // 
            this.lblCustomerStatus.AutoSize = true;
            this.lblCustomerStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerStatus.Location = new System.Drawing.Point(812, 27);
            this.lblCustomerStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerStatus.Name = "lblCustomerStatus";
            this.lblCustomerStatus.Size = new System.Drawing.Size(58, 18);
            this.lblCustomerStatus.TabIndex = 14;
            this.lblCustomerStatus.Text = "Status :";
            // 
            // txtCity
            // 
            this.txtCity.BackColor = System.Drawing.SystemColors.Window;
            this.txtCity.EnsureExists = true;
            this.txtCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCity.IsDropDownPopulated = false;
            this.txtCity.Location = new System.Drawing.Point(531, 23);
            this.txtCity.LookupDropDownSize = new System.Drawing.Size(274, 190);
            this.txtCity.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCity.LookupParameter = null;
            this.txtCity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCity.MaxLength = 30;
            this.txtCity.MinimumCharsForSearch = 0;
            this.txtCity.Name = "txtCity";
            this.txtCity.ReturnValueColumnIndex = 0;
            this.txtCity.Size = new System.Drawing.Size(264, 23);
            this.txtCity.TabIndex = 1;
            this.txtCity.TabStop = false;
            this.txtCity.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCity_LookupRecordSelected);
            this.txtCity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDeliverToNameLookup_KeyPress);
            // 
            // txtContactPersonLookup
            // 
            this.txtContactPersonLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtContactPersonLookup.EnsureExists = true;
            this.txtContactPersonLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactPersonLookup.IsDropDownPopulated = false;
            this.txtContactPersonLookup.Location = new System.Drawing.Point(163, 70);
            this.txtContactPersonLookup.LookupDropDownSize = new System.Drawing.Size(274, 190);
            this.txtContactPersonLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtContactPersonLookup.LookupParameter = null;
            this.txtContactPersonLookup.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtContactPersonLookup.MaxLength = 256;
            this.txtContactPersonLookup.MinimumCharsForSearch = 0;
            this.txtContactPersonLookup.Name = "txtContactPersonLookup";
            this.txtContactPersonLookup.ReturnValueColumnIndex = 0;
            this.txtContactPersonLookup.Size = new System.Drawing.Size(364, 23);
            this.txtContactPersonLookup.TabIndex = 5;
            this.txtContactPersonLookup.TabStop = false;
            this.txtContactPersonLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtContactPersonLookup_LookupRecordSelected);
            this.txtContactPersonLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDeliverToNameLookup_KeyPress);
            // 
            // txtBillToNameLookup
            // 
            this.txtBillToNameLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtBillToNameLookup.EnsureExists = true;
            this.txtBillToNameLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillToNameLookup.IsDropDownPopulated = false;
            this.txtBillToNameLookup.Location = new System.Drawing.Point(673, 70);
            this.txtBillToNameLookup.LookupDropDownSize = new System.Drawing.Size(274, 190);
            this.txtBillToNameLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtBillToNameLookup.LookupParameter = null;
            this.txtBillToNameLookup.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBillToNameLookup.MaxLength = 256;
            this.txtBillToNameLookup.MinimumCharsForSearch = 0;
            this.txtBillToNameLookup.Name = "txtBillToNameLookup";
            this.txtBillToNameLookup.ReturnValueColumnIndex = 0;
            this.txtBillToNameLookup.Size = new System.Drawing.Size(364, 23);
            this.txtBillToNameLookup.TabIndex = 3;
            this.txtBillToNameLookup.TabStop = false;
            this.txtBillToNameLookup.Visible = false;
            this.txtBillToNameLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtBillToNameLookup_LookupRecordSelected);
            this.txtBillToNameLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDeliverToNameLookup_KeyPress);
            // 
            // txtDeliverToNameLookup
            // 
            this.txtDeliverToNameLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtDeliverToNameLookup.EnsureExists = true;
            this.txtDeliverToNameLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeliverToNameLookup.IsDropDownPopulated = false;
            this.txtDeliverToNameLookup.Location = new System.Drawing.Point(161, 23);
            this.txtDeliverToNameLookup.LookupDropDownSize = new System.Drawing.Size(274, 190);
            this.txtDeliverToNameLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtDeliverToNameLookup.LookupParameter = null;
            this.txtDeliverToNameLookup.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDeliverToNameLookup.MaxLength = 256;
            this.txtDeliverToNameLookup.MinimumCharsForSearch = 0;
            this.txtDeliverToNameLookup.Name = "txtDeliverToNameLookup";
            this.txtDeliverToNameLookup.ReturnValueColumnIndex = 0;
            this.txtDeliverToNameLookup.Size = new System.Drawing.Size(256, 23);
            this.txtDeliverToNameLookup.TabIndex = 0;
            this.txtDeliverToNameLookup.TabStop = false;
            this.txtDeliverToNameLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtDeliverToNameLookup_LookupRecordSelected);
            this.txtDeliverToNameLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDeliverToNameLookup_KeyPress);
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(916, 103);
            this.dtpDateTo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(121, 24);
            this.dtpDateTo.TabIndex = 13;
            this.dtpDateTo.Visible = false;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(673, 103);
            this.dtpDateFrom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(121, 24);
            this.dtpDateFrom.TabIndex = 11;
            this.dtpDateFrom.Visible = false;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "All",
            "Active",
            "In-active"});
            this.cboStatus.Location = new System.Drawing.Point(163, 60);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(204, 26);
            this.cboStatus.TabIndex = 9;
            this.cboStatus.Visible = false;
            this.cboStatus.SelectionChangeCommitted += new System.EventHandler(this.cboStatus_SelectionChangeCommitted);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(876, 107);
            this.lblDateTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(34, 18);
            this.lblDateTo.TabIndex = 12;
            this.lblDateTo.Text = "To :";
            this.lblDateTo.Visible = false;
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(575, 107);
            this.lblDateFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(87, 18);
            this.lblDateFrom.TabIndex = 10;
            this.lblDateFrom.Text = "Date From :";
            this.lblDateFrom.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(96, 107);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(58, 18);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "Status :";
            this.lblStatus.Visible = false;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLocation.Location = new System.Drawing.Point(448, 27);
            this.lblLocation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(73, 18);
            this.lblLocation.TabIndex = 2;
            this.lblLocation.Text = "Location :";
            // 
            // lblContactPerson
            // 
            this.lblContactPerson.AutoSize = true;
            this.lblContactPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblContactPerson.Location = new System.Drawing.Point(31, 74);
            this.lblContactPerson.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContactPerson.Name = "lblContactPerson";
            this.lblContactPerson.Size = new System.Drawing.Size(120, 18);
            this.lblContactPerson.TabIndex = 5;
            this.lblContactPerson.Text = "Contact Person :";
            this.lblContactPerson.Visible = false;
            // 
            // lblBillToName
            // 
            this.lblBillToName.AutoSize = true;
            this.lblBillToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBillToName.Location = new System.Drawing.Point(557, 74);
            this.lblBillToName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillToName.Name = "lblBillToName";
            this.lblBillToName.Size = new System.Drawing.Size(101, 18);
            this.lblBillToName.TabIndex = 2;
            this.lblBillToName.Text = "Bill To Name :";
            this.lblBillToName.Visible = false;
            // 
            // txtCodeLookUp
            // 
            this.txtCodeLookUp.BackColor = System.Drawing.SystemColors.Window;
            this.txtCodeLookUp.EnsureExists = true;
            this.txtCodeLookUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodeLookUp.IsDropDownPopulated = false;
            this.txtCodeLookUp.Location = new System.Drawing.Point(932, 74);
            this.txtCodeLookUp.LookupDropDownSize = new System.Drawing.Size(274, 190);
            this.txtCodeLookUp.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCodeLookUp.LookupParameter = null;
            this.txtCodeLookUp.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCodeLookUp.MaxLength = 256;
            this.txtCodeLookUp.MinimumCharsForSearch = 0;
            this.txtCodeLookUp.Name = "txtCodeLookUp";
            this.txtCodeLookUp.ReturnValueColumnIndex = 0;
            this.txtCodeLookUp.Size = new System.Drawing.Size(163, 23);
            this.txtCodeLookUp.TabIndex = 15;
            this.txtCodeLookUp.TabStop = false;
            this.txtCodeLookUp.Visible = false;
            this.txtCodeLookUp.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCodeLookUp_LookupRecordSelected);
            // 
            // CustomerListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 620);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCustomersList);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.txtCodeLookUp);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Editor";
            this.Load += new System.EventHandler(this.ManageCustomersForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpCustomersList.ResumeLayout(false);
            this.grpCustomersList.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomersList)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnDelete;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnView;
        private System.Windows.Forms.GroupBox grpCustomersList;
        private CustomControls.CustomLabel lblDeliverToName;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomLabel lblDateFrom;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomLabel lblLocation;
        private CustomControls.CustomLabel lblContactPerson;
        private CustomControls.CustomLabel lblBillToName;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomDataGridView dgvCustomersList;
        private LookupControls.CustomerBillToNameLookupTextBox txtBillToNameLookup;
        private LookupControls.CustomerDeliverToNameLookupTextBox txtDeliverToNameLookup;
        private LookupControls.CustomerAttentionToLookupTexbBox txtContactPersonLookup;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private LookupControls.CustomerCityLookupTextbox txtCity;
        private CustomControls.CustomButton btnUnlock;
        private CustomControls.CustomLabel lblCustomerStatus;
        private CustomControls.CustomComboBox cmbStatus;
        private LookupControls.CustomerAttentionToLookupTexbBox txtCodeLookUp;
    }
}