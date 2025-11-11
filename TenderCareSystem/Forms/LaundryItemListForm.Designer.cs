namespace TenderCareSystem.Forms
{
    partial class LaundryItemListForm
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
            this.customButton1 = new CustomControls.CustomButton(this.components);
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnDelete = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.grpItemsList = new System.Windows.Forms.GroupBox();
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvItemsList = new CustomControls.CustomDataGridView(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.cmbStatus = new CustomControls.CustomComboBox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.txtCustomerLookup = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.txtCustomerDivisionLookup = new TenderCareSystem.LookupControls.CustomerDivisionLookupTextBox();
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.txtItemNameLookup = new TenderCareSystem.LookupControls.LinenItemNameLookupTextBox();
            this.txtCategoryLookup = new TenderCareSystem.LookupControls.LinenItemCategoryNameLookupTextBox();
            this.lblCategory = new CustomControls.CustomLabel(this.components);
            this.lblItem = new CustomControls.CustomLabel(this.components);
            this.dgvLinenItemsNotYetContracted = new CustomControls.CustomDataGridView(this.components);
            this.btnDeleteItem = new System.Windows.Forms.DataGridViewImageColumn();
            this.grpLinenItemsNotYetContracted = new System.Windows.Forms.GroupBox();
            this.openFileDlgItemPhoto = new System.Windows.Forms.OpenFileDialog();
            this.grpButtons.SuspendLayout();
            this.grpItemsList.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsList)).BeginInit();
            this.grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinenItemsNotYetContracted)).BeginInit();
            this.grpLinenItemsNotYetContracted.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.customButton1);
            this.grpButtons.Controls.Add(this.btnUnlock);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnDelete);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(12, 382);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(1012, 58);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // customButton1
            // 
            this.customButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customButton1.Location = new System.Drawing.Point(646, 22);
            this.customButton1.Name = "customButton1";
            this.customButton1.Size = new System.Drawing.Size(92, 23);
            this.customButton1.TabIndex = 8;
            this.customButton1.Text = "&Upload Photo";
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(505, 22);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(136, 23);
            this.btnUnlock.TabIndex = 7;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(744, 22);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDelete.Location = new System.Drawing.Point(425, 22);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(345, 22);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(265, 22);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(185, 22);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 23);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpItemsList
            // 
            this.grpItemsList.Controls.Add(this.tlpRowLable);
            this.grpItemsList.Controls.Add(this.dgvItemsList);
            this.grpItemsList.Location = new System.Drawing.Point(12, 72);
            this.grpItemsList.Name = "grpItemsList";
            this.grpItemsList.Size = new System.Drawing.Size(1012, 312);
            this.grpItemsList.TabIndex = 1;
            this.grpItemsList.TabStop = false;
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(845, -6);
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
            // dgvItemsList
            // 
            this.dgvItemsList.AllowUserToAddRows = false;
            this.dgvItemsList.AllowUserToDeleteRows = false;
            this.dgvItemsList.AllowUserToResizeRows = false;
            this.dgvItemsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvItemsList.Location = new System.Drawing.Point(11, 21);
            this.dgvItemsList.MultiSelect = false;
            this.dgvItemsList.Name = "dgvItemsList";
            this.dgvItemsList.ReadOnly = true;
            this.dgvItemsList.RowHeadersVisible = false;
            this.dgvItemsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItemsList.Size = new System.Drawing.Size(991, 283);
            this.dgvItemsList.TabIndex = 0;
            this.dgvItemsList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvItemsList_CellMouseDoubleClick);
            this.dgvItemsList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvItemsList_KeyDown);
            this.dgvItemsList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvItemsList_KeyPress);
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.cmbStatus);
            this.grpFilter.Controls.Add(this.lblStatus);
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
            this.grpFilter.Size = new System.Drawing.Size(1012, 53);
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
            this.cmbStatus.Location = new System.Drawing.Point(888, 17);
            this.cmbStatus.MaxDropDownItems = 3;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(118, 23);
            this.cmbStatus.TabIndex = 9;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(838, 20);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "Status :";
            // 
            // txtCustomerLookup
            // 
            this.txtCustomerLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerLookup.EnsureExists = true;
            this.txtCustomerLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerLookup.IsDropDownPopulated = false;
            this.txtCustomerLookup.Location = new System.Drawing.Point(72, 19);
            this.txtCustomerLookup.LookupDropDownSize = new System.Drawing.Size(251, 190);
            this.txtCustomerLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerLookup.LookupParameter = null;
            this.txtCustomerLookup.MaxLength = 256;
            this.txtCustomerLookup.MinimumCharsForSearch = 0;
            this.txtCustomerLookup.Name = "txtCustomerLookup";
            this.txtCustomerLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerLookup.Size = new System.Drawing.Size(135, 20);
            this.txtCustomerLookup.TabIndex = 1;
            this.txtCustomerLookup.TabStop = false;
            this.txtCustomerLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerLookup_LookupRecordSelected);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(5, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // txtCustomerDivisionLookup
            // 
            this.txtCustomerDivisionLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerDivisionLookup.EnsureExists = true;
            this.txtCustomerDivisionLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerDivisionLookup.IsDropDownPopulated = false;
            this.txtCustomerDivisionLookup.Location = new System.Drawing.Point(289, 19);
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
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(209, 21);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(76, 15);
            this.lblCustomerDivision.TabIndex = 2;
            this.lblCustomerDivision.Text = "Cost Center :";
            // 
            // txtItemNameLookup
            // 
            this.txtItemNameLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtItemNameLookup.Category = "";
            this.txtItemNameLookup.Customer = "";
            this.txtItemNameLookup.Division = "";
            this.txtItemNameLookup.EnsureExists = true;
            this.txtItemNameLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemNameLookup.IsDropDownPopulated = false;
            this.txtItemNameLookup.Location = new System.Drawing.Point(651, 19);
            this.txtItemNameLookup.LookupDropDownSize = new System.Drawing.Size(286, 190);
            this.txtItemNameLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtItemNameLookup.LookupParameter = null;
            this.txtItemNameLookup.MaxLength = 256;
            this.txtItemNameLookup.MinimumCharsForSearch = 0;
            this.txtItemNameLookup.Name = "txtItemNameLookup";
            this.txtItemNameLookup.ReturnValueColumnIndex = 0;
            this.txtItemNameLookup.Size = new System.Drawing.Size(184, 20);
            this.txtItemNameLookup.TabIndex = 7;
            this.txtItemNameLookup.TabStop = false;
            this.txtItemNameLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtItemNameLookup_LookupRecordSelected);
            this.txtItemNameLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCategoryLookup_KeyPress);
            // 
            // txtCategoryLookup
            // 
            this.txtCategoryLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCategoryLookup.Division = "";
            this.txtCategoryLookup.EnsureExists = true;
            this.txtCategoryLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategoryLookup.IsDropDownPopulated = false;
            this.txtCategoryLookup.Location = new System.Drawing.Point(456, 19);
            this.txtCategoryLookup.LookupDropDownSize = new System.Drawing.Size(122, 190);
            this.txtCategoryLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCategoryLookup.LookupParameter = null;
            this.txtCategoryLookup.MaxLength = 80;
            this.txtCategoryLookup.MinimumCharsForSearch = 0;
            this.txtCategoryLookup.Name = "txtCategoryLookup";
            this.txtCategoryLookup.ReturnValueColumnIndex = 0;
            this.txtCategoryLookup.Size = new System.Drawing.Size(118, 20);
            this.txtCategoryLookup.TabIndex = 5;
            this.txtCategoryLookup.TabStop = false;
            this.txtCategoryLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCategoryLookup_LookupRecordSelected);
            this.txtCategoryLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCategoryLookup_KeyPress);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategory.Location = new System.Drawing.Point(387, 14);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(68, 30);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "Linen Item \r\nCategory :";
            // 
            // lblItem
            // 
            this.lblItem.AutoSize = true;
            this.lblItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItem.Location = new System.Drawing.Point(577, 22);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(71, 15);
            this.lblItem.TabIndex = 6;
            this.lblItem.Text = "Linen Item :";
            // 
            // dgvLinenItemsNotYetContracted
            // 
            this.dgvLinenItemsNotYetContracted.AllowUserToAddRows = false;
            this.dgvLinenItemsNotYetContracted.AllowUserToDeleteRows = false;
            this.dgvLinenItemsNotYetContracted.AllowUserToResizeRows = false;
            this.dgvLinenItemsNotYetContracted.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLinenItemsNotYetContracted.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.btnDeleteItem});
            this.dgvLinenItemsNotYetContracted.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvLinenItemsNotYetContracted.Location = new System.Drawing.Point(11, 19);
            this.dgvLinenItemsNotYetContracted.MultiSelect = false;
            this.dgvLinenItemsNotYetContracted.Name = "dgvLinenItemsNotYetContracted";
            this.dgvLinenItemsNotYetContracted.RowHeadersVisible = false;
            this.dgvLinenItemsNotYetContracted.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLinenItemsNotYetContracted.Size = new System.Drawing.Size(991, 159);
            this.dgvLinenItemsNotYetContracted.TabIndex = 5;
            this.dgvLinenItemsNotYetContracted.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLinenItemsNotYetContracted_CellClick);
            this.dgvLinenItemsNotYetContracted.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLinenItemsNotYetContracted_CellDoubleClick);
            // 
            // btnDeleteItem
            // 
            this.btnDeleteItem.HeaderText = "";
            this.btnDeleteItem.Name = "btnDeleteItem";
            // 
            // grpLinenItemsNotYetContracted
            // 
            this.grpLinenItemsNotYetContracted.Controls.Add(this.dgvLinenItemsNotYetContracted);
            this.grpLinenItemsNotYetContracted.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLinenItemsNotYetContracted.Location = new System.Drawing.Point(12, 443);
            this.grpLinenItemsNotYetContracted.Name = "grpLinenItemsNotYetContracted";
            this.grpLinenItemsNotYetContracted.Size = new System.Drawing.Size(1012, 185);
            this.grpLinenItemsNotYetContracted.TabIndex = 2;
            this.grpLinenItemsNotYetContracted.TabStop = false;
            this.grpLinenItemsNotYetContracted.Text = "Linen Items Not Yet Contracted";
            // 
            // openFileDlgItemPhoto
            // 
            this.openFileDlgItemPhoto.FileName = "openFileDialog1";
            this.openFileDlgItemPhoto.Filter = "*.jpg|*.jpeg|*.tiff|*.png";
            this.openFileDlgItemPhoto.Multiselect = true;
            this.openFileDlgItemPhoto.ShowHelp = true;
            // 
            // LaundryItemListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1032, 632);
            this.Controls.Add(this.grpLinenItemsNotYetContracted);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpItemsList);
            this.Controls.Add(this.grpFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LaundryItemListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Editor";
            this.Load += new System.EventHandler(this.ManageLaundryItemsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LaundryItemListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpItemsList.ResumeLayout(false);
            this.grpItemsList.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsList)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinenItemsNotYetContracted)).EndInit();
            this.grpLinenItemsNotYetContracted.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnView;
        private CustomControls.CustomLabel lblItem;
        private CustomControls.CustomButton btnDelete;
        private CustomControls.CustomDataGridView dgvItemsList;
        private CustomControls.CustomButton btnEdit;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCreate;
        private System.Windows.Forms.GroupBox grpItemsList;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomLabel lblCategory;
        private CustomControls.CustomButton btnClose;
        private LookupControls.LinenItemNameLookupTextBox txtItemNameLookup;
        private LookupControls.LinenItemCategoryNameLookupTextBox txtCategoryLookup;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private LookupControls.CustomerDivisionLookupTextBox txtCustomerDivisionLookup;
        private CustomControls.CustomLabel lblCustomerDivision;
        private CustomControls.CustomLabel lblCustomer;
        private LookupControls.CustomerDeliverToNameLookupTextBox txtCustomerLookup;
        private CustomControls.CustomButton btnUnlock;
        private CustomControls.CustomComboBox cmbStatus;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomDataGridView dgvLinenItemsNotYetContracted;
        private System.Windows.Forms.DataGridViewImageColumn btnDeleteItem;
        private System.Windows.Forms.GroupBox grpLinenItemsNotYetContracted;
        private CustomControls.CustomButton customButton1;
        private System.Windows.Forms.OpenFileDialog openFileDlgItemPhoto;
    }
}