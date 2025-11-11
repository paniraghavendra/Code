namespace TenderCareSystem.Forms
{
    partial class UpdateDailyValueForm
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
            this.btnSave = new CustomControls.CustomButton(this.components);
            this.grpUpdateDailyValue = new System.Windows.Forms.GroupBox();
            this.dgvUpdateDailyValue = new CustomControls.CustomDataGridView(this.components);
            this.grpDate = new System.Windows.Forms.GroupBox();
            this.dtpDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpUpdateDailyValue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdateDailyValue)).BeginInit();
            this.grpDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnSave);
            this.grpButtons.Location = new System.Drawing.Point(12, 433);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(385, 53);
            this.grpButtons.TabIndex = 7;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(195, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSave.Location = new System.Drawing.Point(114, 19);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "&Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpUpdateDailyValue
            // 
            this.grpUpdateDailyValue.Controls.Add(this.dgvUpdateDailyValue);
            this.grpUpdateDailyValue.Location = new System.Drawing.Point(12, 71);
            this.grpUpdateDailyValue.Name = "grpUpdateDailyValue";
            this.grpUpdateDailyValue.Size = new System.Drawing.Size(385, 356);
            this.grpUpdateDailyValue.TabIndex = 6;
            this.grpUpdateDailyValue.TabStop = false;
            // 
            // dgvUpdateDailyValue
            // 
            this.dgvUpdateDailyValue.AllowUserToAddRows = false;
            this.dgvUpdateDailyValue.AllowUserToDeleteRows = false;
            this.dgvUpdateDailyValue.AllowUserToResizeRows = false;
            this.dgvUpdateDailyValue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpdateDailyValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvUpdateDailyValue.Location = new System.Drawing.Point(17, 21);
            this.dgvUpdateDailyValue.MultiSelect = false;
            this.dgvUpdateDailyValue.Name = "dgvUpdateDailyValue";
            this.dgvUpdateDailyValue.RowHeadersVisible = false;
            this.dgvUpdateDailyValue.Size = new System.Drawing.Size(351, 316);
            this.dgvUpdateDailyValue.TabIndex = 0;
            this.dgvUpdateDailyValue.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvUpdateDailyValue_CellValidating);
            // 
            // grpDate
            // 
            this.grpDate.Controls.Add(this.dtpDate);
            this.grpDate.Controls.Add(this.lblDate);
            this.grpDate.Location = new System.Drawing.Point(12, 12);
            this.grpDate.Name = "grpDate";
            this.grpDate.Size = new System.Drawing.Size(385, 53);
            this.grpDate.TabIndex = 8;
            this.grpDate.TabStop = false;
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "MM/dd/yyyy";
            this.dtpDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(58, 18);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(92, 21);
            this.dtpDate.TabIndex = 5;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDate.Location = new System.Drawing.Point(15, 21);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 15);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Date :";
            // 
            // UpdateDailyValueForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(411, 500);
            this.Controls.Add(this.grpDate);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpUpdateDailyValue);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UpdateDailyValueForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Daily Value";
            this.Load += new System.EventHandler(this.UpdateDailyValueForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UpdateDailyValueForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpUpdateDailyValue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpdateDailyValue)).EndInit();
            this.grpDate.ResumeLayout(false);
            this.grpDate.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnSave;
        private System.Windows.Forms.GroupBox grpUpdateDailyValue;
        private CustomControls.CustomDataGridView dgvUpdateDailyValue;
        private System.Windows.Forms.GroupBox grpDate;
        private CustomControls.CustomDateTimePicker dtpDate;
        private CustomControls.CustomLabel lblDate;
    }
}