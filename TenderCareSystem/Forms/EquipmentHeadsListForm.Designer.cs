namespace TenderCareSystem.Forms
{
    partial class EquipmentHeadsListForm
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
            this.btnDelete = new CustomControls.CustomButton(this.components);
            this.grpEquipmentList = new System.Windows.Forms.GroupBox();
            this.dgvEquipmentHeadsList = new CustomControls.CustomDataGridView(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.cboGroup = new CustomControls.CustomComboBox(this.components);
            this.lblType = new CustomControls.CustomLabel(this.components);
            this.cboCategory = new CustomControls.CustomComboBox(this.components);
            this.lblCategory = new CustomControls.CustomLabel(this.components);
            this.cboType = new CustomControls.CustomComboBox(this.components);
            this.lblGroup = new CustomControls.CustomLabel(this.components);
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.grpButtons.SuspendLayout();
            this.grpEquipmentList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipmentHeadsList)).BeginInit();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUnlock);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnDelete);
            this.grpButtons.Location = new System.Drawing.Point(12, 442);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(798, 53);
            this.grpButtons.TabIndex = 1;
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
            this.btnEdit.Location = new System.Drawing.Point(250, 18);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(169, 18);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDelete.Location = new System.Drawing.Point(331, 18);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // grpEquipmentList
            // 
            this.grpEquipmentList.Controls.Add(this.dgvEquipmentHeadsList);
            this.grpEquipmentList.Location = new System.Drawing.Point(12, 70);
            this.grpEquipmentList.Name = "grpEquipmentList";
            this.grpEquipmentList.Size = new System.Drawing.Size(798, 366);
            this.grpEquipmentList.TabIndex = 0;
            this.grpEquipmentList.TabStop = false;
            // 
            // dgvEquipmentHeadsList
            // 
            this.dgvEquipmentHeadsList.AllowUserToAddRows = false;
            this.dgvEquipmentHeadsList.AllowUserToDeleteRows = false;
            this.dgvEquipmentHeadsList.AllowUserToResizeRows = false;
            this.dgvEquipmentHeadsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEquipmentHeadsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvEquipmentHeadsList.Location = new System.Drawing.Point(16, 21);
            this.dgvEquipmentHeadsList.MultiSelect = false;
            this.dgvEquipmentHeadsList.Name = "dgvEquipmentHeadsList";
            this.dgvEquipmentHeadsList.ReadOnly = true;
            this.dgvEquipmentHeadsList.RowHeadersVisible = false;
            this.dgvEquipmentHeadsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipmentHeadsList.Size = new System.Drawing.Size(766, 327);
            this.dgvEquipmentHeadsList.TabIndex = 0;
            this.dgvEquipmentHeadsList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvEquipmentHeadsList_CellMouseDoubleClick);
            this.dgvEquipmentHeadsList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvEquipmentHeadsList_KeyDown);
            this.dgvEquipmentHeadsList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvEquipmentHeadsList_KeyPress);
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.cboGroup);
            this.grpFilter.Controls.Add(this.lblType);
            this.grpFilter.Controls.Add(this.cboCategory);
            this.grpFilter.Controls.Add(this.lblCategory);
            this.grpFilter.Controls.Add(this.cboType);
            this.grpFilter.Controls.Add(this.lblGroup);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 7);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(798, 57);
            this.grpFilter.TabIndex = 2;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Location = new System.Drawing.Point(101, 19);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(184, 23);
            this.cboGroup.TabIndex = 1;
            this.cboGroup.SelectionChangeCommitted += new System.EventHandler(this.cboGroup_SelectionChangeCommitted);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblType.Location = new System.Drawing.Point(553, 22);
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
            this.cboCategory.Location = new System.Drawing.Point(360, 19);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(184, 23);
            this.cboCategory.TabIndex = 3;
            this.cboCategory.SelectionChangeCommitted += new System.EventHandler(this.cboCategory_SelectionChangeCommitted);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategory.Location = new System.Drawing.Point(294, 22);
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
            this.cboType.Location = new System.Drawing.Point(598, 19);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(184, 23);
            this.cboType.TabIndex = 5;
            this.cboType.SelectionChangeCommitted += new System.EventHandler(this.cboType_SelectionChangeCommitted);
            // 
            // lblGroup
            // 
            this.lblGroup.AutoSize = true;
            this.lblGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGroup.Location = new System.Drawing.Point(16, 22);
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.Size = new System.Drawing.Size(79, 15);
            this.lblGroup.TabIndex = 0;
            this.lblGroup.Text = "Asset Group :";
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(412, 18);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(136, 23);
            this.btnUnlock.TabIndex = 7;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // EquipmentHeadsListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(823, 506);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpEquipmentList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EquipmentHeadsListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Equipment Heads List";
            this.Load += new System.EventHandler(this.EquipmentHeadsListForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EquipmentHeadsListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpEquipmentList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipmentHeadsList)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private System.Windows.Forms.GroupBox grpEquipmentList;
        private CustomControls.CustomDataGridView dgvEquipmentHeadsList;
        private CustomControls.CustomButton btnDelete;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomComboBox cboGroup;
        private CustomControls.CustomLabel lblType;
        private CustomControls.CustomComboBox cboCategory;
        private CustomControls.CustomLabel lblCategory;
        private CustomControls.CustomComboBox cboType;
        private CustomControls.CustomLabel lblGroup;
        private CustomControls.CustomButton btnUnlock;
    }
}