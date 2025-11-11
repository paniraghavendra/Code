namespace TenderCareSystem.Forms
{
    partial class CustomerDivisionListForm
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
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.grpCustomerDivisionList = new System.Windows.Forms.GroupBox();
            this.dgvCustomerDivision = new CustomControls.CustomDataGridView(this.components);
            this.grpButtons.SuspendLayout();
            this.grpCustomerDivisionList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerDivision)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUnlock);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(16, 463);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Size = new System.Drawing.Size(464, 65);
            this.grpButtons.TabIndex = 6;
            this.grpButtons.TabStop = false;
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(180, 23);
            this.btnUnlock.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(181, 28);
            this.btnUnlock.TabIndex = 7;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(369, 23);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(76, 28);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "&Close";
            this.btnCancel.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(103, 23);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(69, 28);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Enabled = false;
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(21, 23);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(73, 28);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(21, 23);
            this.btnView.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(45, 28);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            this.btnView.Visible = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpCustomerDivisionList
            // 
            this.grpCustomerDivisionList.Controls.Add(this.dgvCustomerDivision);
            this.grpCustomerDivisionList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCustomerDivisionList.Location = new System.Drawing.Point(16, 15);
            this.grpCustomerDivisionList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCustomerDivisionList.Name = "grpCustomerDivisionList";
            this.grpCustomerDivisionList.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCustomerDivisionList.Size = new System.Drawing.Size(464, 437);
            this.grpCustomerDivisionList.TabIndex = 5;
            this.grpCustomerDivisionList.TabStop = false;
            // 
            // dgvCustomerDivision
            // 
            this.dgvCustomerDivision.AllowUserToAddRows = false;
            this.dgvCustomerDivision.AllowUserToDeleteRows = false;
            this.dgvCustomerDivision.AllowUserToResizeRows = false;
            this.dgvCustomerDivision.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvCustomerDivision.Location = new System.Drawing.Point(23, 26);
            this.dgvCustomerDivision.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvCustomerDivision.MultiSelect = false;
            this.dgvCustomerDivision.Name = "dgvCustomerDivision";
            this.dgvCustomerDivision.ReadOnly = true;
            this.dgvCustomerDivision.RowHeadersVisible = false;
            this.dgvCustomerDivision.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomerDivision.Size = new System.Drawing.Size(423, 393);
            this.dgvCustomerDivision.TabIndex = 0;
            this.dgvCustomerDivision.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCustomerDivision_CellMouseDoubleClick);
            this.dgvCustomerDivision.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCustomerDivision_KeyDown);
            this.dgvCustomerDivision.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvCustomerDivision_KeyPress);
            // 
            // CustomerDivisionListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(497, 545);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpCustomerDivisionList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerDivisionListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cost Centers";
            this.Load += new System.EventHandler(this.CustomerDivisionListForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerDivisionListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpCustomerDivisionList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerDivision)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnView;
        private System.Windows.Forms.GroupBox grpCustomerDivisionList;
        private CustomControls.CustomDataGridView dgvCustomerDivision;
        private CustomControls.CustomButton btnUnlock;
    }
}