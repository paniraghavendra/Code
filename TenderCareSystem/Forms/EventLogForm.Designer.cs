namespace TenderCareSystem.Forms
{
    partial class EventLogForm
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
            this.txtTransaction = new System.Windows.Forms.TextBox();
            this.lblTransaction = new CustomControls.CustomLabel(this.components);
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.txtUserLookup = new TenderCareSystem.LookupControls.UserNameLookupTextBox();
            this.lblLoginID = new CustomControls.CustomLabel(this.components);
            this.grpErrorLog = new System.Windows.Forms.GroupBox();
            this.dgvEventLog = new CustomControls.CustomDataGridView(this.components);
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.grpFilter.SuspendLayout();
            this.grpErrorLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventLog)).BeginInit();
            this.tlpRowLable.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.txtTransaction);
            this.grpFilter.Controls.Add(this.lblTransaction);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Controls.Add(this.txtUserLookup);
            this.grpFilter.Controls.Add(this.lblLoginID);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(1038, 53);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // txtTransaction
            // 
            this.txtTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransaction.Location = new System.Drawing.Point(353, 19);
            this.txtTransaction.Name = "txtTransaction";
            this.txtTransaction.Size = new System.Drawing.Size(117, 20);
            this.txtTransaction.TabIndex = 9;
            this.txtTransaction.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTransaction_KeyDown);
            // 
            // lblTransaction
            // 
            this.lblTransaction.AutoSize = true;
            this.lblTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTransaction.Location = new System.Drawing.Point(270, 20);
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.Size = new System.Drawing.Size(77, 15);
            this.lblTransaction.TabIndex = 8;
            this.lblTransaction.Text = "Transaction :";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(698, 19);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(92, 21);
            this.dtpDateTo.TabIndex = 7;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dtpDateTo_ValueChanged);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(665, 20);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(27, 15);
            this.lblDateTo.TabIndex = 6;
            this.lblDateTo.Text = "To :";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(552, 19);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(92, 21);
            this.dtpDateFrom.TabIndex = 5;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dtpDateTo_ValueChanged);
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(476, 20);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(71, 15);
            this.lblDateFrom.TabIndex = 4;
            this.lblDateFrom.Text = "Date From :";
            // 
            // txtUserLookup
            // 
            this.txtUserLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserLookup.EnsureExists = true;
            this.txtUserLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserLookup.IsDropDownPopulated = false;
            this.txtUserLookup.Location = new System.Drawing.Point(92, 19);
            this.txtUserLookup.LookupDropDownSize = new System.Drawing.Size(273, 190);
            this.txtUserLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtUserLookup.LookupParameter = null;
            this.txtUserLookup.MaxLength = 256;
            this.txtUserLookup.MinimumCharsForSearch = 0;
            this.txtUserLookup.Name = "txtUserLookup";
            this.txtUserLookup.ReturnValueColumnIndex = 0;
            this.txtUserLookup.Size = new System.Drawing.Size(171, 20);
            this.txtUserLookup.TabIndex = 1;
            this.txtUserLookup.TabStop = false;
            this.txtUserLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtUserLookup_LookupRecordSelected);
            // 
            // lblLoginID
            // 
            this.lblLoginID.AutoSize = true;
            this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLoginID.Location = new System.Drawing.Point(15, 20);
            this.lblLoginID.Name = "lblLoginID";
            this.lblLoginID.Size = new System.Drawing.Size(71, 15);
            this.lblLoginID.TabIndex = 0;
            this.lblLoginID.Text = "Username :";
            // 
            // grpErrorLog
            // 
            this.grpErrorLog.Controls.Add(this.dgvEventLog);
            this.grpErrorLog.Location = new System.Drawing.Point(12, 71);
            this.grpErrorLog.Name = "grpErrorLog";
            this.grpErrorLog.Size = new System.Drawing.Size(1038, 480);
            this.grpErrorLog.TabIndex = 1;
            this.grpErrorLog.TabStop = false;
            // 
            // dgvEventLog
            // 
            this.dgvEventLog.AllowUserToAddRows = false;
            this.dgvEventLog.AllowUserToDeleteRows = false;
            this.dgvEventLog.AllowUserToResizeRows = false;
            this.dgvEventLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEventLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvEventLog.Location = new System.Drawing.Point(15, 19);
            this.dgvEventLog.MultiSelect = false;
            this.dgvEventLog.Name = "dgvEventLog";
            this.dgvEventLog.RowHeadersVisible = false;
            this.dgvEventLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEventLog.Size = new System.Drawing.Size(1008, 447);
            this.dgvEventLog.TabIndex = 0;
            this.dgvEventLog.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvEventLog_KeyDown);
            this.dgvEventLog.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvEventLog_KeyPress);
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(875, 66);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(156, 21);
            this.tlpRowLable.TabIndex = 5;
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
            // EventLogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1063, 563);
            this.Controls.Add(this.tlpRowLable);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpErrorLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EventLogForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Event Log";
            this.Load += new System.EventHandler(this.EventLogForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EventLogForm_KeyDown);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpErrorLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventLog)).EndInit();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpErrorLog;
        private CustomControls.CustomDataGridView dgvEventLog;
        private System.Windows.Forms.GroupBox grpFilter;
        private LookupControls.UserNameLookupTextBox txtUserLookup;
        private CustomControls.CustomLabel lblLoginID;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomLabel lblDateFrom;
        private CustomControls.CustomLabel lblTransaction;
        private System.Windows.Forms.TextBox txtTransaction;
    }
}