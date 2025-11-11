namespace TenderCareSystem.Forms
{
    partial class EquipmentListForm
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
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.cboVendor = new CustomControls.CustomComboBox(this.components);
            this.lblVendor = new CustomControls.CustomLabel(this.components);
            this.cboGroup = new CustomControls.CustomComboBox(this.components);
            this.lblType = new CustomControls.CustomLabel(this.components);
            this.cboCategory = new CustomControls.CustomComboBox(this.components);
            this.lblCategory = new CustomControls.CustomLabel(this.components);
            this.cboType = new CustomControls.CustomComboBox(this.components);
            this.lblGroup = new CustomControls.CustomLabel(this.components);
            this.grpEquipmentList = new System.Windows.Forms.GroupBox();
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvEquipmentList = new CustomControls.CustomDataGridView(this.components);
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.grpButtons.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.grpEquipmentList.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipmentList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUnlock);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(12, 432);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(995, 53);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(653, 18);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(430, 18);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(349, 18);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(267, 18);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 23);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.cboVendor);
            this.grpFilter.Controls.Add(this.lblVendor);
            this.grpFilter.Controls.Add(this.cboGroup);
            this.grpFilter.Controls.Add(this.lblType);
            this.grpFilter.Controls.Add(this.cboCategory);
            this.grpFilter.Controls.Add(this.lblCategory);
            this.grpFilter.Controls.Add(this.cboType);
            this.grpFilter.Controls.Add(this.lblGroup);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(995, 53);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // cboVendor
            // 
            this.cboVendor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVendor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboVendor.FormattingEnabled = true;
            this.cboVendor.Location = new System.Drawing.Point(79, 19);
            this.cboVendor.Name = "cboVendor";
            this.cboVendor.Size = new System.Drawing.Size(170, 23);
            this.cboVendor.TabIndex = 7;
            this.cboVendor.SelectionChangeCommitted += new System.EventHandler(this.cboVendor_SelectionChangeCommitted);
            // 
            // lblVendor
            // 
            this.lblVendor.AutoSize = true;
            this.lblVendor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblVendor.Location = new System.Drawing.Point(19, 22);
            this.lblVendor.Name = "lblVendor";
            this.lblVendor.Size = new System.Drawing.Size(52, 15);
            this.lblVendor.TabIndex = 6;
            this.lblVendor.Text = "Vendor :";
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Location = new System.Drawing.Point(340, 19);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(170, 23);
            this.cboGroup.TabIndex = 1;
            this.cboGroup.SelectionChangeCommitted += new System.EventHandler(this.cboGroup_SelectionChangeCommitted);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblType.Location = new System.Drawing.Point(765, 22);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(39, 15);
            this.lblType.TabIndex = 4;
            this.lblType.Text = "Type :";
            // 
            // cboCategory
            // 
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(586, 19);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(170, 23);
            this.cboCategory.TabIndex = 3;
            this.cboCategory.SelectionChangeCommitted += new System.EventHandler(this.cboCategory_SelectionChangeCommitted);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategory.Location = new System.Drawing.Point(519, 22);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(61, 15);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Category :";
            // 
            // cboType
            // 
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboType.FormattingEnabled = true;
            this.cboType.Location = new System.Drawing.Point(810, 19);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(170, 23);
            this.cboType.TabIndex = 5;
            this.cboType.SelectionChangeCommitted += new System.EventHandler(this.cboType_SelectionChangeCommitted);
            // 
            // lblGroup
            // 
            this.lblGroup.AutoSize = true;
            this.lblGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGroup.Location = new System.Drawing.Point(255, 22);
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.Size = new System.Drawing.Size(79, 15);
            this.lblGroup.TabIndex = 0;
            this.lblGroup.Text = "Asset Group :";
            // 
            // grpEquipmentList
            // 
            this.grpEquipmentList.Controls.Add(this.tlpRowLable);
            this.grpEquipmentList.Controls.Add(this.dgvEquipmentList);
            this.grpEquipmentList.Location = new System.Drawing.Point(12, 71);
            this.grpEquipmentList.Name = "grpEquipmentList";
            this.grpEquipmentList.Size = new System.Drawing.Size(995, 355);
            this.grpEquipmentList.TabIndex = 1;
            this.grpEquipmentList.TabStop = false;
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(825, -4);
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
            // dgvEquipmentList
            // 
            this.dgvEquipmentList.AllowUserToAddRows = false;
            this.dgvEquipmentList.AllowUserToDeleteRows = false;
            this.dgvEquipmentList.AllowUserToResizeRows = false;
            this.dgvEquipmentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEquipmentList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvEquipmentList.Location = new System.Drawing.Point(15, 19);
            this.dgvEquipmentList.MultiSelect = false;
            this.dgvEquipmentList.Name = "dgvEquipmentList";
            this.dgvEquipmentList.ReadOnly = true;
            this.dgvEquipmentList.RowHeadersVisible = false;
            this.dgvEquipmentList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipmentList.Size = new System.Drawing.Size(961, 318);
            this.dgvEquipmentList.TabIndex = 0;
            this.dgvEquipmentList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvEquipmentList_CellMouseDoubleClick);
            this.dgvEquipmentList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCartList_KeyDown);
            this.dgvEquipmentList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvCartList_KeyPress);
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(511, 18);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(136, 23);
            this.btnUnlock.TabIndex = 8;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // EquipmentListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1022, 500);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpEquipmentList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EquipmentListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Assets";
            this.Load += new System.EventHandler(this.EquipmentListForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EquipmentListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpEquipmentList.ResumeLayout(false);
            this.grpEquipmentList.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipmentList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnView;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.GroupBox grpEquipmentList;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private CustomControls.CustomDataGridView dgvEquipmentList;
        private CustomControls.CustomComboBox cboType;
        private CustomControls.CustomLabel lblGroup;
        private CustomControls.CustomComboBox cboGroup;
        private CustomControls.CustomLabel lblType;
        private CustomControls.CustomComboBox cboCategory;
        private CustomControls.CustomLabel lblCategory;
        private CustomControls.CustomComboBox cboVendor;
        private CustomControls.CustomLabel lblVendor;
        private CustomControls.CustomButton btnUnlock;
    }
}