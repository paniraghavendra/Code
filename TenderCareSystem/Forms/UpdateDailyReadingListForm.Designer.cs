namespace TenderCareSystem.Forms
{
    partial class UpdateDailyReadingListForm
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
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.grpDailyReadingList = new System.Windows.Forms.GroupBox();
            this.lblUtilityName = new CustomControls.CustomLabel(this.components);
            this.dgvDailyReadingList = new CustomControls.CustomDataGridView(this.components);
            this.grpButtons.SuspendLayout();
            this.grpDailyReadingList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailyReadingList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Location = new System.Drawing.Point(11, 411);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(1135, 53);
            this.grpButtons.TabIndex = 4;
            this.grpButtons.TabStop = false;
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(449, 19);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(611, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "&Close";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(530, 19);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // grpDailyReadingList
            // 
            this.grpDailyReadingList.Controls.Add(this.lblUtilityName);
            this.grpDailyReadingList.Controls.Add(this.dgvDailyReadingList);
            this.grpDailyReadingList.Location = new System.Drawing.Point(11, 12);
            this.grpDailyReadingList.Name = "grpDailyReadingList";
            this.grpDailyReadingList.Size = new System.Drawing.Size(1135, 393);
            this.grpDailyReadingList.TabIndex = 3;
            this.grpDailyReadingList.TabStop = false;
            // 
            // lblUtilityName
            // 
            this.lblUtilityName.AutoSize = true;
            this.lblUtilityName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUtilityName.Location = new System.Drawing.Point(11, -3);
            this.lblUtilityName.Name = "lblUtilityName";
            this.lblUtilityName.Size = new System.Drawing.Size(28, 18);
            this.lblUtilityName.TabIndex = 17;
            this.lblUtilityName.Text = "<>";
            // 
            // dgvDailyReadingList
            // 
            this.dgvDailyReadingList.AllowUserToAddRows = false;
            this.dgvDailyReadingList.AllowUserToDeleteRows = false;
            this.dgvDailyReadingList.AllowUserToResizeRows = false;
            this.dgvDailyReadingList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDailyReadingList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvDailyReadingList.Location = new System.Drawing.Point(14, 36);
            this.dgvDailyReadingList.MultiSelect = false;
            this.dgvDailyReadingList.Name = "dgvDailyReadingList";
            this.dgvDailyReadingList.ReadOnly = true;
            this.dgvDailyReadingList.RowHeadersVisible = false;
            this.dgvDailyReadingList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDailyReadingList.Size = new System.Drawing.Size(1104, 339);
            this.dgvDailyReadingList.TabIndex = 0;
            this.dgvDailyReadingList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDailyReadingList_CellClick);
            this.dgvDailyReadingList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDailyReadingList_CellDoubleClick);
            // 
            // UpdateDailyReadingListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1158, 476);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpDailyReadingList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UpdateDailyReadingListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daily Reading List";
            this.Load += new System.EventHandler(this.UpdateDailyReadingListForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UpdateDailyReadingListForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpDailyReadingList.ResumeLayout(false);
            this.grpDailyReadingList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailyReadingList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnCreate;
        private System.Windows.Forms.GroupBox grpDailyReadingList;
        private CustomControls.CustomDataGridView dgvDailyReadingList;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomLabel lblUtilityName;
    }
}