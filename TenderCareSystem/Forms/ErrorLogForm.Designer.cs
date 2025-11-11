namespace TenderCareSystem.Forms
{
    partial class ErrorLogForm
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
            this.dgvErrorLog = new CustomControls.CustomDataGridView(this.components);
            this.grpErrorLog = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvErrorLog)).BeginInit();
            this.grpErrorLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvErrorLog
            // 
            this.dgvErrorLog.AllowUserToAddRows = false;
            this.dgvErrorLog.AllowUserToDeleteRows = false;
            this.dgvErrorLog.AllowUserToResizeRows = false;
            this.dgvErrorLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvErrorLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvErrorLog.Location = new System.Drawing.Point(15, 19);
            this.dgvErrorLog.MultiSelect = false;
            this.dgvErrorLog.Name = "dgvErrorLog";
            this.dgvErrorLog.ReadOnly = true;
            this.dgvErrorLog.RowHeadersVisible = false;
            this.dgvErrorLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvErrorLog.Size = new System.Drawing.Size(775, 503);
            this.dgvErrorLog.TabIndex = 0;            
            // 
            // grpErrorLog
            // 
            this.grpErrorLog.Controls.Add(this.dgvErrorLog);
            this.grpErrorLog.Location = new System.Drawing.Point(13, 8);
            this.grpErrorLog.Name = "grpErrorLog";
            this.grpErrorLog.Size = new System.Drawing.Size(803, 534);
            this.grpErrorLog.TabIndex = 7;
            this.grpErrorLog.TabStop = false;
            // 
            // ErrorLogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 554);
            this.Controls.Add(this.grpErrorLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ErrorLogForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Error Log";
            this.Load += new System.EventHandler(this.ErrorLogForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ErrorLogForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvErrorLog)).EndInit();
            this.grpErrorLog.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomDataGridView dgvErrorLog;
        private System.Windows.Forms.GroupBox grpErrorLog;
    }
}