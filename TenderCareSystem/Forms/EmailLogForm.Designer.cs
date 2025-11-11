namespace TenderCareSystem.Forms
{
    partial class EmailLogForm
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
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.txtCustomerDivisionLookup = new TenderCareSystem.LookupControls.CustomerDivisionLookupTextBox();
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.txtCustomerLookup = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.txtDMNumber = new System.Windows.Forms.TextBox();
            this.lblDMNumber = new CustomControls.CustomLabel(this.components);
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.grpEmailLog = new System.Windows.Forms.GroupBox();
            this.tabControlLogs = new System.Windows.Forms.TabControl();
            this.tabPageManifestLog = new System.Windows.Forms.TabPage();
            this.dgvEmailLog = new CustomControls.CustomDataGridView(this.components);
            this.tabDxLog = new System.Windows.Forms.TabPage();
            this.dgvDirectTransferLog = new CustomControls.CustomDataGridView(this.components);
            this.tabCTRLog = new System.Windows.Forms.TabPage();
            this.dgvCTRLog = new CustomControls.CustomDataGridView(this.components);
            this.tabCSR = new System.Windows.Forms.TabPage();
            this.dgvCSRData = new CustomControls.CustomDataGridView(this.components);
            this.tabRetiredCarts = new System.Windows.Forms.TabPage();
            this.dgvRetiredCarts = new CustomControls.CustomDataGridView(this.components);
            this.grpFilter.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            this.grpEmailLog.SuspendLayout();
            this.tabControlLogs.SuspendLayout();
            this.tabPageManifestLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmailLog)).BeginInit();
            this.tabDxLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDirectTransferLog)).BeginInit();
            this.tabCTRLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCTRLog)).BeginInit();
            this.tabCSR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCSRData)).BeginInit();
            this.tabRetiredCarts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRetiredCarts)).BeginInit();
            this.SuspendLayout();
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.txtCustomerDivisionLookup);
            this.grpFilter.Controls.Add(this.lblCustomerDivision);
            this.grpFilter.Controls.Add(this.txtCustomerLookup);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.txtDMNumber);
            this.grpFilter.Controls.Add(this.lblDMNumber);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(16, 15);
            this.grpFilter.Margin = new System.Windows.Forms.Padding(4);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Padding = new System.Windows.Forms.Padding(4);
            this.grpFilter.Size = new System.Drawing.Size(1093, 118);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // txtCustomerDivisionLookup
            // 
            this.txtCustomerDivisionLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerDivisionLookup.EnsureExists = true;
            this.txtCustomerDivisionLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerDivisionLookup.IsDropDownPopulated = false;
            this.txtCustomerDivisionLookup.Location = new System.Drawing.Point(136, 69);
            this.txtCustomerDivisionLookup.LookupDropDownSize = new System.Drawing.Size(97, 190);
            this.txtCustomerDivisionLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerDivisionLookup.LookupParameter = null;
            this.txtCustomerDivisionLookup.Margin = new System.Windows.Forms.Padding(4);
            this.txtCustomerDivisionLookup.MaxLength = 30;
            this.txtCustomerDivisionLookup.MinimumCharsForSearch = 0;
            this.txtCustomerDivisionLookup.Name = "txtCustomerDivisionLookup";
            this.txtCustomerDivisionLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerDivisionLookup.Size = new System.Drawing.Size(128, 23);
            this.txtCustomerDivisionLookup.TabIndex = 3;
            this.txtCustomerDivisionLookup.TabStop = false;
            this.txtCustomerDivisionLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerDivisionLookup_LookupRecordSelected);
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(30, 72);
            this.lblCustomerDivision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(96, 18);
            this.lblCustomerDivision.TabIndex = 2;
            this.lblCustomerDivision.Text = "Cost Center :";
            // 
            // txtCustomerLookup
            // 
            this.txtCustomerLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerLookup.EnsureExists = true;
            this.txtCustomerLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerLookup.IsDropDownPopulated = false;
            this.txtCustomerLookup.Location = new System.Drawing.Point(123, 23);
            this.txtCustomerLookup.LookupDropDownSize = new System.Drawing.Size(172, 190);
            this.txtCustomerLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerLookup.LookupParameter = null;
            this.txtCustomerLookup.Margin = new System.Windows.Forms.Padding(4);
            this.txtCustomerLookup.MaxLength = 256;
            this.txtCustomerLookup.MinimumCharsForSearch = 0;
            this.txtCustomerLookup.Name = "txtCustomerLookup";
            this.txtCustomerLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerLookup.Size = new System.Drawing.Size(424, 23);
            this.txtCustomerLookup.TabIndex = 1;
            this.txtCustomerLookup.TabStop = false;
            this.txtCustomerLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerLookup_LookupRecordSelected);
            this.txtCustomerLookup.Leave += new System.EventHandler(this.txtCustomerLookup_Leave);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(30, 25);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(82, 18);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // txtDMNumber
            // 
            this.txtDMNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDMNumber.Location = new System.Drawing.Point(349, 68);
            this.txtDMNumber.Margin = new System.Windows.Forms.Padding(4);
            this.txtDMNumber.Name = "txtDMNumber";
            this.txtDMNumber.Size = new System.Drawing.Size(155, 23);
            this.txtDMNumber.TabIndex = 5;
            this.txtDMNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTransaction_KeyDown);
            // 
            // lblDMNumber
            // 
            this.lblDMNumber.AutoSize = true;
            this.lblDMNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDMNumber.Location = new System.Drawing.Point(287, 70);
            this.lblDMNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDMNumber.Name = "lblDMNumber";
            this.lblDMNumber.Size = new System.Drawing.Size(52, 18);
            this.lblDMNumber.TabIndex = 4;
            this.lblDMNumber.Text = "DM # :";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(905, 23);
            this.dtpDateTo.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(121, 24);
            this.dtpDateTo.TabIndex = 9;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dtpDateTo_ValueChanged);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(861, 25);
            this.lblDateTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(34, 18);
            this.lblDateTo.TabIndex = 8;
            this.lblDateTo.Text = "To :";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(682, 23);
            this.dtpDateFrom.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(121, 24);
            this.dtpDateFrom.TabIndex = 7;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(580, 25);
            this.lblDateFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(87, 18);
            this.lblDateFrom.TabIndex = 6;
            this.lblDateFrom.Text = "Date From :";
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(889, 141);
            this.tlpRowLable.Margin = new System.Windows.Forms.Padding(4);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(208, 26);
            this.tlpRowLable.TabIndex = 2;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(21, 0);
            this.lblRowsOutOf.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(183, 26);
            this.lblRowsOutOf.TabIndex = 0;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpEmailLog
            // 
            this.grpEmailLog.Controls.Add(this.tabControlLogs);
            this.grpEmailLog.Location = new System.Drawing.Point(16, 166);
            this.grpEmailLog.Margin = new System.Windows.Forms.Padding(4);
            this.grpEmailLog.Name = "grpEmailLog";
            this.grpEmailLog.Padding = new System.Windows.Forms.Padding(4);
            this.grpEmailLog.Size = new System.Drawing.Size(1093, 591);
            this.grpEmailLog.TabIndex = 1;
            this.grpEmailLog.TabStop = false;
            // 
            // tabControlLogs
            // 
            this.tabControlLogs.Controls.Add(this.tabPageManifestLog);
            this.tabControlLogs.Controls.Add(this.tabDxLog);
            this.tabControlLogs.Controls.Add(this.tabCTRLog);
            this.tabControlLogs.Controls.Add(this.tabCSR);
            this.tabControlLogs.Controls.Add(this.tabRetiredCarts);
            this.tabControlLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlLogs.Location = new System.Drawing.Point(4, 19);
            this.tabControlLogs.Margin = new System.Windows.Forms.Padding(4);
            this.tabControlLogs.Name = "tabControlLogs";
            this.tabControlLogs.SelectedIndex = 0;
            this.tabControlLogs.Size = new System.Drawing.Size(1085, 568);
            this.tabControlLogs.TabIndex = 1;
            this.tabControlLogs.SelectedIndexChanged += new System.EventHandler(this.tabControlLogs_SelectedIndexChanged);
            this.tabControlLogs.TabIndexChanged += new System.EventHandler(this.tabControlLogs_TabIndexChanged);
            // 
            // tabPageManifestLog
            // 
            this.tabPageManifestLog.Controls.Add(this.dgvEmailLog);
            this.tabPageManifestLog.Location = new System.Drawing.Point(4, 25);
            this.tabPageManifestLog.Margin = new System.Windows.Forms.Padding(4);
            this.tabPageManifestLog.Name = "tabPageManifestLog";
            this.tabPageManifestLog.Padding = new System.Windows.Forms.Padding(4);
            this.tabPageManifestLog.Size = new System.Drawing.Size(1077, 539);
            this.tabPageManifestLog.TabIndex = 0;
            this.tabPageManifestLog.Text = "Delivery Manifest";
            this.tabPageManifestLog.UseVisualStyleBackColor = true;
            // 
            // dgvEmailLog
            // 
            this.dgvEmailLog.AllowUserToAddRows = false;
            this.dgvEmailLog.AllowUserToDeleteRows = false;
            this.dgvEmailLog.AllowUserToResizeRows = false;
            this.dgvEmailLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmailLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmailLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvEmailLog.Location = new System.Drawing.Point(4, 4);
            this.dgvEmailLog.Margin = new System.Windows.Forms.Padding(4);
            this.dgvEmailLog.MultiSelect = false;
            this.dgvEmailLog.Name = "dgvEmailLog";
            this.dgvEmailLog.ReadOnly = true;
            this.dgvEmailLog.RowHeadersVisible = false;
            this.dgvEmailLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmailLog.Size = new System.Drawing.Size(1069, 531);
            this.dgvEmailLog.TabIndex = 0;
            this.dgvEmailLog.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmailLog_CellDoubleClick);
            this.dgvEmailLog.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvEventLog_KeyDown);
            this.dgvEmailLog.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvEventLog_KeyPress);
            // 
            // tabDxLog
            // 
            this.tabDxLog.Controls.Add(this.dgvDirectTransferLog);
            this.tabDxLog.Location = new System.Drawing.Point(4, 25);
            this.tabDxLog.Name = "tabDxLog";
            this.tabDxLog.Padding = new System.Windows.Forms.Padding(3);
            this.tabDxLog.Size = new System.Drawing.Size(1077, 539);
            this.tabDxLog.TabIndex = 1;
            this.tabDxLog.Text = "Direct Transfer";
            this.tabDxLog.UseVisualStyleBackColor = true;
            // 
            // dgvDirectTransferLog
            // 
            this.dgvDirectTransferLog.AllowUserToAddRows = false;
            this.dgvDirectTransferLog.AllowUserToDeleteRows = false;
            this.dgvDirectTransferLog.AllowUserToResizeRows = false;
            this.dgvDirectTransferLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDirectTransferLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDirectTransferLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvDirectTransferLog.Location = new System.Drawing.Point(3, 3);
            this.dgvDirectTransferLog.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDirectTransferLog.MultiSelect = false;
            this.dgvDirectTransferLog.Name = "dgvDirectTransferLog";
            this.dgvDirectTransferLog.ReadOnly = true;
            this.dgvDirectTransferLog.RowHeadersVisible = false;
            this.dgvDirectTransferLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDirectTransferLog.Size = new System.Drawing.Size(1071, 533);
            this.dgvDirectTransferLog.TabIndex = 1;
            // 
            // tabCTRLog
            // 
            this.tabCTRLog.Controls.Add(this.dgvCTRLog);
            this.tabCTRLog.Location = new System.Drawing.Point(4, 25);
            this.tabCTRLog.Name = "tabCTRLog";
            this.tabCTRLog.Padding = new System.Windows.Forms.Padding(3);
            this.tabCTRLog.Size = new System.Drawing.Size(1077, 539);
            this.tabCTRLog.TabIndex = 2;
            this.tabCTRLog.Text = "CTR";
            this.tabCTRLog.UseVisualStyleBackColor = true;
            // 
            // dgvCTRLog
            // 
            this.dgvCTRLog.AllowUserToAddRows = false;
            this.dgvCTRLog.AllowUserToDeleteRows = false;
            this.dgvCTRLog.AllowUserToResizeRows = false;
            this.dgvCTRLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCTRLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCTRLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvCTRLog.Location = new System.Drawing.Point(3, 3);
            this.dgvCTRLog.Margin = new System.Windows.Forms.Padding(4);
            this.dgvCTRLog.MultiSelect = false;
            this.dgvCTRLog.Name = "dgvCTRLog";
            this.dgvCTRLog.ReadOnly = true;
            this.dgvCTRLog.RowHeadersVisible = false;
            this.dgvCTRLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCTRLog.Size = new System.Drawing.Size(1071, 533);
            this.dgvCTRLog.TabIndex = 1;
            // 
            // tabCSR
            // 
            this.tabCSR.Controls.Add(this.dgvCSRData);
            this.tabCSR.Location = new System.Drawing.Point(4, 25);
            this.tabCSR.Name = "tabCSR";
            this.tabCSR.Padding = new System.Windows.Forms.Padding(3);
            this.tabCSR.Size = new System.Drawing.Size(1077, 539);
            this.tabCSR.TabIndex = 3;
            this.tabCSR.Text = "CSR";
            this.tabCSR.UseVisualStyleBackColor = true;
            // 
            // dgvCSRData
            // 
            this.dgvCSRData.AllowUserToAddRows = false;
            this.dgvCSRData.AllowUserToDeleteRows = false;
            this.dgvCSRData.AllowUserToResizeRows = false;
            this.dgvCSRData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCSRData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCSRData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvCSRData.Location = new System.Drawing.Point(3, 3);
            this.dgvCSRData.Margin = new System.Windows.Forms.Padding(4);
            this.dgvCSRData.MultiSelect = false;
            this.dgvCSRData.Name = "dgvCSRData";
            this.dgvCSRData.ReadOnly = true;
            this.dgvCSRData.RowHeadersVisible = false;
            this.dgvCSRData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCSRData.Size = new System.Drawing.Size(1071, 533);
            this.dgvCSRData.TabIndex = 1;
            // 
            // tabRetiredCarts
            // 
            this.tabRetiredCarts.Controls.Add(this.dgvRetiredCarts);
            this.tabRetiredCarts.Location = new System.Drawing.Point(4, 25);
            this.tabRetiredCarts.Name = "tabRetiredCarts";
            this.tabRetiredCarts.Size = new System.Drawing.Size(1077, 539);
            this.tabRetiredCarts.TabIndex = 4;
            this.tabRetiredCarts.Text = "Retired Cart Warning";
            this.tabRetiredCarts.UseVisualStyleBackColor = true;
            // 
            // dgvRetiredCarts
            // 
            this.dgvRetiredCarts.AllowUserToAddRows = false;
            this.dgvRetiredCarts.AllowUserToDeleteRows = false;
            this.dgvRetiredCarts.AllowUserToResizeRows = false;
            this.dgvRetiredCarts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRetiredCarts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRetiredCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvRetiredCarts.Location = new System.Drawing.Point(0, 0);
            this.dgvRetiredCarts.Margin = new System.Windows.Forms.Padding(4);
            this.dgvRetiredCarts.MultiSelect = false;
            this.dgvRetiredCarts.Name = "dgvRetiredCarts";
            this.dgvRetiredCarts.ReadOnly = true;
            this.dgvRetiredCarts.RowHeadersVisible = false;
            this.dgvRetiredCarts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRetiredCarts.Size = new System.Drawing.Size(1077, 539);
            this.dgvRetiredCarts.TabIndex = 2;
            // 
            // EmailLogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1121, 766);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.tlpRowLable);
            this.Controls.Add(this.grpEmailLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EmailLogForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Email Log";
            this.Load += new System.EventHandler(this.EmailLogForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EmailLogForm_KeyDown);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            this.grpEmailLog.ResumeLayout(false);
            this.tabControlLogs.ResumeLayout(false);
            this.tabPageManifestLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmailLog)).EndInit();
            this.tabDxLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDirectTransferLog)).EndInit();
            this.tabCTRLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCTRLog)).EndInit();
            this.tabCSR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCSRData)).EndInit();
            this.tabRetiredCarts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRetiredCarts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.TextBox txtDMNumber;
        private CustomControls.CustomLabel lblDMNumber;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomLabel lblDateFrom;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private System.Windows.Forms.GroupBox grpEmailLog;
        private LookupControls.CustomerDeliverToNameLookupTextBox txtCustomerLookup;
        private CustomControls.CustomLabel lblCustomer;
        private LookupControls.CustomerDivisionLookupTextBox txtCustomerDivisionLookup;
        private CustomControls.CustomLabel lblCustomerDivision;
        private System.Windows.Forms.TabControl tabControlLogs;
        private System.Windows.Forms.TabPage tabPageManifestLog;
        private CustomControls.CustomDataGridView dgvEmailLog;
        private System.Windows.Forms.TabPage tabDxLog;
        private CustomControls.CustomDataGridView dgvDirectTransferLog;
        private System.Windows.Forms.TabPage tabCTRLog;
        private CustomControls.CustomDataGridView dgvCTRLog;
        private System.Windows.Forms.TabPage tabCSR;
        private CustomControls.CustomDataGridView dgvCSRData;
        private System.Windows.Forms.TabPage tabRetiredCarts;
        private CustomControls.CustomDataGridView dgvRetiredCarts;
    }
}