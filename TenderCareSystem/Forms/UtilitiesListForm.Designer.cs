namespace TenderCareSystem.Forms
{
    partial class UtilitiesListForm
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
            this.btnDelete = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.grpUtilitiesAndSuppliesList = new System.Windows.Forms.GroupBox();
            this.dgvUtilitiesAndSuppliesList = new CustomControls.CustomDataGridView(this.components);
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.grpButtons.SuspendLayout();
            this.grpUtilitiesAndSuppliesList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilitiesAndSuppliesList)).BeginInit();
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
            this.grpButtons.Location = new System.Drawing.Point(12, 436);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(997, 53);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(653, 18);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDelete.Location = new System.Drawing.Point(430, 18);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(349, 18);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(268, 18);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(299, 18);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 23);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            this.btnView.Visible = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpUtilitiesAndSuppliesList
            // 
            this.grpUtilitiesAndSuppliesList.Controls.Add(this.dgvUtilitiesAndSuppliesList);
            this.grpUtilitiesAndSuppliesList.Location = new System.Drawing.Point(12, 12);
            this.grpUtilitiesAndSuppliesList.Name = "grpUtilitiesAndSuppliesList";
            this.grpUtilitiesAndSuppliesList.Size = new System.Drawing.Size(997, 418);
            this.grpUtilitiesAndSuppliesList.TabIndex = 0;
            this.grpUtilitiesAndSuppliesList.TabStop = false;
            // 
            // dgvUtilitiesAndSuppliesList
            // 
            this.dgvUtilitiesAndSuppliesList.AllowUserToAddRows = false;
            this.dgvUtilitiesAndSuppliesList.AllowUserToDeleteRows = false;
            this.dgvUtilitiesAndSuppliesList.AllowUserToResizeRows = false;
            this.dgvUtilitiesAndSuppliesList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUtilitiesAndSuppliesList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvUtilitiesAndSuppliesList.Location = new System.Drawing.Point(17, 21);
            this.dgvUtilitiesAndSuppliesList.MultiSelect = false;
            this.dgvUtilitiesAndSuppliesList.Name = "dgvUtilitiesAndSuppliesList";
            this.dgvUtilitiesAndSuppliesList.ReadOnly = true;
            this.dgvUtilitiesAndSuppliesList.RowHeadersVisible = false;
            this.dgvUtilitiesAndSuppliesList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUtilitiesAndSuppliesList.Size = new System.Drawing.Size(966, 380);
            this.dgvUtilitiesAndSuppliesList.TabIndex = 0;
            this.dgvUtilitiesAndSuppliesList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvUtilitiesAndSuppliesList_CellMouseDoubleClick);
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
            // UtilitiesListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1021, 504);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpUtilitiesAndSuppliesList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UtilitiesListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Utilities\\Editor";
            this.Load += new System.EventHandler(this.ManageUtilitiesAndSuppliesForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UtilitiesAndUtilitiesListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpUtilitiesAndSuppliesList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilitiesAndSuppliesList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnDelete;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomDataGridView dgvUtilitiesAndSuppliesList;
        private System.Windows.Forms.GroupBox grpUtilitiesAndSuppliesList;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnView;
        private CustomControls.CustomButton btnUnlock;
    }
}