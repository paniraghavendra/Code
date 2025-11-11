namespace TenderCareSystem.Forms
{
    partial class VendorListForm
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
            this.grpVendorList = new System.Windows.Forms.GroupBox();
            this.dgvVendorList = new CustomControls.CustomDataGridView(this.components);
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.grpButtons.SuspendLayout();
            this.grpVendorList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVendorList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUnlock);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnDelete);
            this.grpButtons.Location = new System.Drawing.Point(12, 359);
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
            // grpVendorList
            // 
            this.grpVendorList.Controls.Add(this.dgvVendorList);
            this.grpVendorList.Location = new System.Drawing.Point(12, 12);
            this.grpVendorList.Name = "grpVendorList";
            this.grpVendorList.Size = new System.Drawing.Size(798, 341);
            this.grpVendorList.TabIndex = 0;
            this.grpVendorList.TabStop = false;
            // 
            // dgvVendorList
            // 
            this.dgvVendorList.AllowUserToAddRows = false;
            this.dgvVendorList.AllowUserToDeleteRows = false;
            this.dgvVendorList.AllowUserToResizeRows = false;
            this.dgvVendorList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVendorList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvVendorList.Location = new System.Drawing.Point(16, 21);
            this.dgvVendorList.MultiSelect = false;
            this.dgvVendorList.Name = "dgvVendorList";
            this.dgvVendorList.ReadOnly = true;
            this.dgvVendorList.RowHeadersVisible = false;
            this.dgvVendorList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVendorList.Size = new System.Drawing.Size(766, 303);
            this.dgvVendorList.TabIndex = 0;
            this.dgvVendorList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVendorList_CellDoubleClick);
            this.dgvVendorList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvVendorList_KeyDown);
            this.dgvVendorList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvVendorList_KeyPress);
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(412, 18);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(136, 23);
            this.btnUnlock.TabIndex = 9;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // VendorListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 425);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpVendorList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VendorListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vendor List";
            this.Load += new System.EventHandler(this.VendorListForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VendorListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpVendorList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVendorList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnDelete;
        private System.Windows.Forms.GroupBox grpVendorList;
        private CustomControls.CustomDataGridView dgvVendorList;
        private CustomControls.CustomButton btnUnlock;
    }
}