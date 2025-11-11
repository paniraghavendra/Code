namespace TenderCareSystem.Forms
{
    partial class DataChangeTrackingLinenItemOptionsForm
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
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.btnInitialScan = new CustomControls.CustomButton(this.components);
            this.SuspendLayout();
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(69, 77);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(199, 137);
            this.txtNotes.TabIndex = 2;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(18, 80);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 1;
            this.lblNotes.Text = "Notes :";
            // 
            // btnInitialScan
            // 
            this.btnInitialScan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnInitialScan.Location = new System.Drawing.Point(69, 18);
            this.btnInitialScan.Name = "btnInitialScan";
            this.btnInitialScan.Size = new System.Drawing.Size(132, 40);
            this.btnInitialScan.TabIndex = 0;
            this.btnInitialScan.Text = "&Initial Scan";
            this.btnInitialScan.Click += new System.EventHandler(this.btnInitialScan_Click);
            // 
            // DataChangeTrackingLinenItemOptionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(285, 230);
            this.Controls.Add(this.btnInitialScan);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DataChangeTrackingLinenItemOptionsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Data Tracking - Linen Items";
            this.Load += new System.EventHandler(this.DataChangeTrackingLinenItemOptionsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DataChangeTrackingLinenItemOptionsForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomButton btnInitialScan;
    }
}