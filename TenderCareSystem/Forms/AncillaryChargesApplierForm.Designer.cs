namespace TenderCareSystem.Forms
{
    partial class AncillaryChargesApplierForm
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
            this.cboManifestNumberTo = new CustomControls.CustomComboBox(this.components);
            this.cboManifestNumberFrom = new CustomControls.CustomComboBox(this.components);
            this.lblManifestNumberTo = new CustomControls.CustomLabel(this.components);
            this.lblManifestNumberFrom = new CustomControls.CustomLabel(this.components);
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.txtCustomerLookup = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.txtCustomerDivisionLookup = new TenderCareSystem.LookupControls.CustomerDivisionLookupTextBox();
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.grpDMList = new System.Windows.Forms.GroupBox();
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvDMList = new CustomControls.CustomDataGridView(this.components);
            this.grpFilter.SuspendLayout();
            this.grpDMList.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDMList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.cboManifestNumberTo);
            this.grpFilter.Controls.Add(this.cboManifestNumberFrom);
            this.grpFilter.Controls.Add(this.lblManifestNumberTo);
            this.grpFilter.Controls.Add(this.lblManifestNumberFrom);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Controls.Add(this.txtCustomerLookup);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.txtCustomerDivisionLookup);
            this.grpFilter.Controls.Add(this.lblCustomerDivision);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(1084, 53);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // cboManifestNumberTo
            // 
            this.cboManifestNumberTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManifestNumberTo.FormattingEnabled = true;
            this.cboManifestNumberTo.Location = new System.Drawing.Point(963, 18);
            this.cboManifestNumberTo.Name = "cboManifestNumberTo";
            this.cboManifestNumberTo.Size = new System.Drawing.Size(101, 23);
            this.cboManifestNumberTo.TabIndex = 11;
            this.cboManifestNumberTo.TextChanged += new System.EventHandler(this.cboManifestNumberTo_TextChanged);
            this.cboManifestNumberTo.Leave += new System.EventHandler(this.cboManifestNumberTo_Leave);
            // 
            // cboManifestNumberFrom
            // 
            this.cboManifestNumberFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManifestNumberFrom.FormattingEnabled = true;
            this.cboManifestNumberFrom.Location = new System.Drawing.Point(833, 18);
            this.cboManifestNumberFrom.Name = "cboManifestNumberFrom";
            this.cboManifestNumberFrom.Size = new System.Drawing.Size(101, 23);
            this.cboManifestNumberFrom.TabIndex = 9;
            this.cboManifestNumberFrom.TextChanged += new System.EventHandler(this.cboManifestNumberFrom_TextChanged);
            this.cboManifestNumberFrom.Leave += new System.EventHandler(this.cboManifestNumberFrom_Leave);
            // 
            // lblManifestNumberTo
            // 
            this.lblManifestNumberTo.AutoSize = true;
            this.lblManifestNumberTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifestNumberTo.Location = new System.Drawing.Point(934, 22);
            this.lblManifestNumberTo.Name = "lblManifestNumberTo";
            this.lblManifestNumberTo.Size = new System.Drawing.Size(27, 15);
            this.lblManifestNumberTo.TabIndex = 10;
            this.lblManifestNumberTo.Text = "To :";
            // 
            // lblManifestNumberFrom
            // 
            this.lblManifestNumberFrom.AutoSize = true;
            this.lblManifestNumberFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifestNumberFrom.Location = new System.Drawing.Point(685, 22);
            this.lblManifestNumberFrom.Name = "lblManifestNumberFrom";
            this.lblManifestNumberFrom.Size = new System.Drawing.Size(145, 15);
            this.lblManifestNumberFrom.TabIndex = 8;
            this.lblManifestNumberFrom.Text = "Delivery Manifest# From :";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(220, 19);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(92, 21);
            this.dtpDateTo.TabIndex = 3;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dtpDateTo_ValueChanged);
            this.dtpDateTo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dtpDateTo_KeyPress);
            this.dtpDateTo.Leave += new System.EventHandler(this.dtpDateTo_Leave);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(187, 22);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(27, 15);
            this.lblDateTo.TabIndex = 2;
            this.lblDateTo.Text = "To :";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(90, 19);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(92, 21);
            this.dtpDateFrom.TabIndex = 1;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            this.dtpDateFrom.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dtpDateFrom_KeyPress);
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(13, 22);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(71, 15);
            this.lblDateFrom.TabIndex = 0;
            this.lblDateFrom.Text = "Date From :";
            // 
            // txtCustomerLookup
            // 
            this.txtCustomerLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerLookup.EnsureExists = true;
            this.txtCustomerLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerLookup.IsDropDownPopulated = false;
            this.txtCustomerLookup.Location = new System.Drawing.Point(387, 19);
            this.txtCustomerLookup.LookupDropDownSize = new System.Drawing.Size(251, 190);
            this.txtCustomerLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerLookup.LookupParameter = null;
            this.txtCustomerLookup.MaxLength = 256;
            this.txtCustomerLookup.MinimumCharsForSearch = 0;
            this.txtCustomerLookup.Name = "txtCustomerLookup";
            this.txtCustomerLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerLookup.Size = new System.Drawing.Size(112, 20);
            this.txtCustomerLookup.TabIndex = 5;
            this.txtCustomerLookup.TabStop = false;
            this.txtCustomerLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerLookup_LookupRecordSelected);
            this.txtCustomerLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustomerLookup_KeyPress);
            this.txtCustomerLookup.Leave += new System.EventHandler(this.txtCustomerLookup_Leave);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(317, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 4;
            this.lblCustomer.Text = "Customer :";
            // 
            // txtCustomerDivisionLookup
            // 
            this.txtCustomerDivisionLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerDivisionLookup.EnsureExists = true;
            this.txtCustomerDivisionLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerDivisionLookup.IsDropDownPopulated = false;
            this.txtCustomerDivisionLookup.Location = new System.Drawing.Point(620, 19);
            this.txtCustomerDivisionLookup.LookupDropDownSize = new System.Drawing.Size(125, 190);
            this.txtCustomerDivisionLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerDivisionLookup.LookupParameter = null;
            this.txtCustomerDivisionLookup.MaxLength = 30;
            this.txtCustomerDivisionLookup.MinimumCharsForSearch = 0;
            this.txtCustomerDivisionLookup.Name = "txtCustomerDivisionLookup";
            this.txtCustomerDivisionLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerDivisionLookup.Size = new System.Drawing.Size(53, 20);
            this.txtCustomerDivisionLookup.TabIndex = 7;
            this.txtCustomerDivisionLookup.TabStop = false;
            this.txtCustomerDivisionLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerDivisionLookup_LookupRecordSelected);
            this.txtCustomerDivisionLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustomerDivisionLookup_KeyPress);
            this.txtCustomerDivisionLookup.Leave += new System.EventHandler(this.txtCustomerDivisionLookup_Leave);
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(502, 22);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(112, 15);
            this.lblCustomerDivision.TabIndex = 6;
            this.lblCustomerDivision.Text = "Customer Division :";
            // 
            // grpDMList
            // 
            this.grpDMList.Controls.Add(this.tlpRowLable);
            this.grpDMList.Controls.Add(this.dgvDMList);
            this.grpDMList.Location = new System.Drawing.Point(12, 71);
            this.grpDMList.Name = "grpDMList";
            this.grpDMList.Size = new System.Drawing.Size(1084, 413);
            this.grpDMList.TabIndex = 1;
            this.grpDMList.TabStop = false;
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(917, -6);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(156, 21);
            this.tlpRowLable.TabIndex = 1;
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
            this.lblRowsOutOf.TabIndex = 0;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvDMList
            // 
            this.dgvDMList.AllowUserToAddRows = false;
            this.dgvDMList.AllowUserToDeleteRows = false;
            this.dgvDMList.AllowUserToResizeRows = false;
            this.dgvDMList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDMList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvDMList.Location = new System.Drawing.Point(17, 21);
            this.dgvDMList.MultiSelect = false;
            this.dgvDMList.Name = "dgvDMList";
            this.dgvDMList.ReadOnly = true;
            this.dgvDMList.RowHeadersVisible = false;
            this.dgvDMList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDMList.Size = new System.Drawing.Size(1053, 375);
            this.dgvDMList.TabIndex = 0;
            this.dgvDMList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvDMList_CellMouseDoubleClick);
            this.dgvDMList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvDMList_KeyDown);
            // 
            // AncillaryChargesApplierForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1110, 496);
            this.Controls.Add(this.grpDMList);
            this.Controls.Add(this.grpFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AncillaryChargesApplierForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ancillary Charges Applier";
            this.Load += new System.EventHandler(this.AncillaryChargesApplierForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AncillaryChargesApplierForm_KeyDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.AncillaryChargesApplierForm_MouseMove);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpDMList.ResumeLayout(false);
            this.grpDMList.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDMList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFilter;
        private LookupControls.CustomerDeliverToNameLookupTextBox txtCustomerLookup;
        private CustomControls.CustomLabel lblCustomer;
        private LookupControls.CustomerDivisionLookupTextBox txtCustomerDivisionLookup;
        private CustomControls.CustomLabel lblCustomerDivision;
        private System.Windows.Forms.GroupBox grpDMList;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private CustomControls.CustomDataGridView dgvDMList;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomLabel lblDateFrom;
        private CustomControls.CustomLabel lblManifestNumberTo;
        private CustomControls.CustomLabel lblManifestNumberFrom;
        private CustomControls.CustomComboBox cboManifestNumberTo;
        private CustomControls.CustomComboBox cboManifestNumberFrom;
    }
}