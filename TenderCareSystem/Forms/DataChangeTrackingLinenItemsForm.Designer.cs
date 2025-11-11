namespace TenderCareSystem.Forms
{
    partial class DataChangeTrackingLinenItemsForm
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
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.grpAncillaryChargesList = new System.Windows.Forms.GroupBox();
            this.dgvAncillaryChargesList = new CustomControls.CustomDataGridView(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.lblCategory = new CustomControls.CustomLabel(this.components);
            this.lblItem = new CustomControls.CustomLabel(this.components);
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.txtCustomerLookup = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.txtCustomerDivisionLookup = new TenderCareSystem.LookupControls.CustomerDivisionLookupTextBox();
            this.txtItemNameLookup = new TenderCareSystem.LookupControls.LinenItemNameLookupTextBox();
            this.txtCategoryLookup = new TenderCareSystem.LookupControls.LinenItemCategoryNameLookupTextBox();
            this.grpButtons.SuspendLayout();
            this.grpAncillaryChargesList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAncillaryChargesList)).BeginInit();
            this.grpFilter.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Location = new System.Drawing.Point(12, 418);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(1169, 53);
            this.grpButtons.TabIndex = 9;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(547, 18);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "&Close";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // grpAncillaryChargesList
            // 
            this.grpAncillaryChargesList.Controls.Add(this.dgvAncillaryChargesList);
            this.grpAncillaryChargesList.Location = new System.Drawing.Point(12, 71);
            this.grpAncillaryChargesList.Name = "grpAncillaryChargesList";
            this.grpAncillaryChargesList.Size = new System.Drawing.Size(1169, 341);
            this.grpAncillaryChargesList.TabIndex = 8;
            this.grpAncillaryChargesList.TabStop = false;
            // 
            // dgvAncillaryChargesList
            // 
            this.dgvAncillaryChargesList.AllowUserToAddRows = false;
            this.dgvAncillaryChargesList.AllowUserToDeleteRows = false;
            this.dgvAncillaryChargesList.AllowUserToResizeRows = false;
            this.dgvAncillaryChargesList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAncillaryChargesList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvAncillaryChargesList.Location = new System.Drawing.Point(17, 21);
            this.dgvAncillaryChargesList.MultiSelect = false;
            this.dgvAncillaryChargesList.Name = "dgvAncillaryChargesList";
            this.dgvAncillaryChargesList.ReadOnly = true;
            this.dgvAncillaryChargesList.RowHeadersVisible = false;
            this.dgvAncillaryChargesList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAncillaryChargesList.Size = new System.Drawing.Size(1134, 303);
            this.dgvAncillaryChargesList.TabIndex = 0;
            this.dgvAncillaryChargesList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvAncillaryChargesList_KeyDown);
            this.dgvAncillaryChargesList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvAncillaryChargesList_KeyPress);
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.txtCustomerLookup);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.txtCustomerDivisionLookup);
            this.grpFilter.Controls.Add(this.lblCustomerDivision);
            this.grpFilter.Controls.Add(this.txtItemNameLookup);
            this.grpFilter.Controls.Add(this.txtCategoryLookup);
            this.grpFilter.Controls.Add(this.lblCategory);
            this.grpFilter.Controls.Add(this.lblItem);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(1169, 53);
            this.grpFilter.TabIndex = 10;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(16, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(296, 22);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(112, 15);
            this.lblCustomerDivision.TabIndex = 2;
            this.lblCustomerDivision.Text = "Customer Division :";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategory.Location = new System.Drawing.Point(555, 22);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(122, 15);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "Linen Item Category :";
            // 
            // lblItem
            // 
            this.lblItem.AutoSize = true;
            this.lblItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItem.Location = new System.Drawing.Point(868, 22);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(71, 15);
            this.lblItem.TabIndex = 6;
            this.lblItem.Text = "Linen Item :";
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(1007, 65);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(156, 21);
            this.tlpRowLable.TabIndex = 2;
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
            // txtCustomerLookup
            // 
            this.txtCustomerLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerLookup.EnsureExists = true;
            this.txtCustomerLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerLookup.IsDropDownPopulated = false;
            this.txtCustomerLookup.Location = new System.Drawing.Point(86, 19);
            this.txtCustomerLookup.LookupDropDownSize = new System.Drawing.Size(251, 190);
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
            // 
            // txtCustomerDivisionLookup
            // 
            this.txtCustomerDivisionLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerDivisionLookup.EnsureExists = true;
            this.txtCustomerDivisionLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerDivisionLookup.IsDropDownPopulated = false;
            this.txtCustomerDivisionLookup.Location = new System.Drawing.Point(414, 19);
            this.txtCustomerDivisionLookup.LookupDropDownSize = new System.Drawing.Size(125, 190);
            this.txtCustomerDivisionLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerDivisionLookup.LookupParameter = null;
            this.txtCustomerDivisionLookup.MaxLength = 30;
            this.txtCustomerDivisionLookup.MinimumCharsForSearch = 0;
            this.txtCustomerDivisionLookup.Name = "txtCustomerDivisionLookup";
            this.txtCustomerDivisionLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerDivisionLookup.Size = new System.Drawing.Size(95, 20);
            this.txtCustomerDivisionLookup.TabIndex = 3;
            this.txtCustomerDivisionLookup.TabStop = false;
            this.txtCustomerDivisionLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerDivisionLookup_LookupRecordSelected);
            // 
            // txtItemNameLookup
            // 
            this.txtItemNameLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtItemNameLookup.EnsureExists = true;
            this.txtItemNameLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemNameLookup.IsDropDownPopulated = false;
            this.txtItemNameLookup.Location = new System.Drawing.Point(941, 19);
            this.txtItemNameLookup.LookupDropDownSize = new System.Drawing.Size(286, 190);
            this.txtItemNameLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtItemNameLookup.LookupParameter = null;
            this.txtItemNameLookup.MaxLength = 256;
            this.txtItemNameLookup.MinimumCharsForSearch = 0;
            this.txtItemNameLookup.Name = "txtItemNameLookup";
            this.txtItemNameLookup.ReturnValueColumnIndex = 0;
            this.txtItemNameLookup.Size = new System.Drawing.Size(210, 20);
            this.txtItemNameLookup.TabIndex = 7;
            this.txtItemNameLookup.TabStop = false;
            this.txtItemNameLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtItemNameLookup_LookupRecordSelected);
            this.txtItemNameLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustomerLookup_KeyPress);
            // 
            // txtCategoryLookup
            // 
            this.txtCategoryLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCategoryLookup.EnsureExists = true;
            this.txtCategoryLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategoryLookup.IsDropDownPopulated = false;
            this.txtCategoryLookup.Location = new System.Drawing.Point(679, 19);
            this.txtCategoryLookup.LookupDropDownSize = new System.Drawing.Size(122, 190);
            this.txtCategoryLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCategoryLookup.LookupParameter = null;
            this.txtCategoryLookup.MaxLength = 80;
            this.txtCategoryLookup.MinimumCharsForSearch = 0;
            this.txtCategoryLookup.Name = "txtCategoryLookup";
            this.txtCategoryLookup.ReturnValueColumnIndex = 0;
            this.txtCategoryLookup.Size = new System.Drawing.Size(137, 20);
            this.txtCategoryLookup.TabIndex = 5;
            this.txtCategoryLookup.TabStop = false;
            this.txtCategoryLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCategoryLookup_LookupRecordSelected);
            this.txtCategoryLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustomerLookup_KeyPress);
            // 
            // DataChangeTrackingLinenItemsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1193, 483);
            this.Controls.Add(this.tlpRowLable);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpAncillaryChargesList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DataChangeTrackingLinenItemsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Data Change Tracking";
            this.Load += new System.EventHandler(this.DataChangeTrackingLinenItemsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DataChangeTrackingLinenItemsForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpAncillaryChargesList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAncillaryChargesList)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpAncillaryChargesList;
        private CustomControls.CustomDataGridView dgvAncillaryChargesList;
        private System.Windows.Forms.GroupBox grpFilter;
        private LookupControls.CustomerDeliverToNameLookupTextBox txtCustomerLookup;
        private CustomControls.CustomLabel lblCustomer;
        private LookupControls.CustomerDivisionLookupTextBox txtCustomerDivisionLookup;
        private CustomControls.CustomLabel lblCustomerDivision;
        private LookupControls.LinenItemNameLookupTextBox txtItemNameLookup;
        private LookupControls.LinenItemCategoryNameLookupTextBox txtCategoryLookup;
        private CustomControls.CustomLabel lblCategory;
        private CustomControls.CustomLabel lblItem;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
    }
}