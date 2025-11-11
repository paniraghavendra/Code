namespace TenderCareSystem.Forms
{
    partial class PickupEmailLogForm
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
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.txtCustomerDivisionLookup = new TenderCareSystem.LookupControls.CustomerDivisionLookupTextBox();
            this.txtCustomerLookup = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.txtPickupNumber = new System.Windows.Forms.TextBox();
            this.lblPUNumber = new CustomControls.CustomLabel(this.components);
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvPickupLog = new CustomControls.CustomDataGridView(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.grpFilter.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPickupLog)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.lblCustomerDivision);
            this.grpFilter.Controls.Add(this.txtCustomerDivisionLookup);
            this.grpFilter.Controls.Add(this.txtCustomerLookup);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.txtPickupNumber);
            this.grpFilter.Controls.Add(this.lblPUNumber);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(9, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(1234, 53);
            this.grpFilter.TabIndex = 1;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(285, 22);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(112, 15);
            this.lblCustomerDivision.TabIndex = 2;
            this.lblCustomerDivision.Text = "Customer Division :";
            // 
            // txtCustomerDivisionLookup
            // 
            this.txtCustomerDivisionLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerDivisionLookup.EnsureExists = true;
            this.txtCustomerDivisionLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerDivisionLookup.IsDropDownPopulated = false;
            this.txtCustomerDivisionLookup.Location = new System.Drawing.Point(403, 19);
            this.txtCustomerDivisionLookup.LookupDropDownSize = new System.Drawing.Size(97, 190);
            this.txtCustomerDivisionLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerDivisionLookup.LookupParameter = null;
            this.txtCustomerDivisionLookup.MaxLength = 30;
            this.txtCustomerDivisionLookup.MinimumCharsForSearch = 0;
            this.txtCustomerDivisionLookup.Name = "txtCustomerDivisionLookup";
            this.txtCustomerDivisionLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerDivisionLookup.Size = new System.Drawing.Size(97, 20);
            this.txtCustomerDivisionLookup.TabIndex = 3;
            this.txtCustomerDivisionLookup.TabStop = false;
            this.txtCustomerDivisionLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerDivisionLookup_LookupRecordSelected);
            // 
            // txtCustomerLookup
            // 
            this.txtCustomerLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerLookup.EnsureExists = true;
            this.txtCustomerLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerLookup.IsDropDownPopulated = false;
            this.txtCustomerLookup.Location = new System.Drawing.Point(92, 19);
            this.txtCustomerLookup.LookupDropDownSize = new System.Drawing.Size(172, 190);
            this.txtCustomerLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerLookup.LookupParameter = null;
            this.txtCustomerLookup.MaxLength = 256;
            this.txtCustomerLookup.MinimumCharsForSearch = 0;
            this.txtCustomerLookup.Name = "txtCustomerLookup";
            this.txtCustomerLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerLookup.Size = new System.Drawing.Size(172, 20);
            this.txtCustomerLookup.TabIndex = 1;
            this.txtCustomerLookup.TabStop = false;
            this.txtCustomerLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerLookup_LookupRecordSelected);
            this.txtCustomerLookup.Leave += new System.EventHandler(this.txtCustomerLookup_Leave);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(22, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // txtPickupNumber
            // 
            this.txtPickupNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPickupNumber.Location = new System.Drawing.Point(566, 19);
            this.txtPickupNumber.Name = "txtPickupNumber";
            this.txtPickupNumber.Size = new System.Drawing.Size(117, 20);
            this.txtPickupNumber.TabIndex = 5;
            this.txtPickupNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPickupNumber_KeyDown);
            // 
            // lblPUNumber
            // 
            this.lblPUNumber.AutoSize = true;
            this.lblPUNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPUNumber.Location = new System.Drawing.Point(520, 20);
            this.lblPUNumber.Name = "lblPUNumber";
            this.lblPUNumber.Size = new System.Drawing.Size(40, 15);
            this.lblPUNumber.TabIndex = 4;
            this.lblPUNumber.Text = "PU # :";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(916, 19);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(92, 21);
            this.dtpDateTo.TabIndex = 9;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dtpDateTo_ValueChanged);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(883, 20);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(27, 15);
            this.lblDateTo.TabIndex = 8;
            this.lblDateTo.Text = "To :";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(770, 19);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(92, 21);
            this.dtpDateFrom.TabIndex = 7;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(694, 20);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(71, 15);
            this.lblDateFrom.TabIndex = 6;
            this.lblDateFrom.Text = "Date From :";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblRowsOutOf);
            this.panel1.Controls.Add(this.dgvPickupLog);
            this.panel1.Location = new System.Drawing.Point(9, 71);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1234, 436);
            this.panel1.TabIndex = 2;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(1084, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(150, 15);
            this.lblRowsOutOf.TabIndex = 3;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvPickupLog
            // 
            this.dgvPickupLog.AllowUserToAddRows = false;
            this.dgvPickupLog.AllowUserToDeleteRows = false;
            this.dgvPickupLog.AllowUserToResizeRows = false;
            this.dgvPickupLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPickupLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPickupLog.Location = new System.Drawing.Point(7, 23);
            this.dgvPickupLog.MultiSelect = false;
            this.dgvPickupLog.Name = "dgvPickupLog";
            this.dgvPickupLog.ReadOnly = true;
            this.dgvPickupLog.RowHeadersVisible = false;
            this.dgvPickupLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPickupLog.Size = new System.Drawing.Size(1214, 409);
            this.dgvPickupLog.TabIndex = 2;
            this.dgvPickupLog.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvPickupLog_KeyDown);
            this.dgvPickupLog.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvPickupLog_KeyPress);
            // 
            // panel2
            // 
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Location = new System.Drawing.Point(9, 513);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1234, 40);
            this.panel2.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(576, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(82, 29);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // PickupEmailLogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 562);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grpFilter);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PickupEmailLogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pickup Email Log Form";
            this.Load += new System.EventHandler(this.PickupEmailLogForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PickupEmailLogForm_KeyDown);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPickupLog)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFilter;
        private LookupControls.CustomerDivisionLookupTextBox txtCustomerDivisionLookup;
        private CustomControls.CustomLabel lblCustomerDivision;
        private LookupControls.CustomerDeliverToNameLookupTextBox txtCustomerLookup;
        private CustomControls.CustomLabel lblCustomer;
        private System.Windows.Forms.TextBox txtPickupNumber;
        private CustomControls.CustomLabel lblPUNumber;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomLabel lblDateFrom;
        private System.Windows.Forms.Panel panel1;
        private CustomControls.CustomDataGridView dgvPickupLog;
        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomLabel lblRowsOutOf;
    }
}