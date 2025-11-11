namespace TenderCareSystem.Forms
{
    partial class CartAuditLog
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
            this.lblCartAuditLogMessage = new CustomControls.CustomLabel(this.components);
            this.SuspendLayout();
            // 
            // lblCartAuditLogMessage
            // 
            this.lblCartAuditLogMessage.AutoSize = true;
            this.lblCartAuditLogMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartAuditLogMessage.Location = new System.Drawing.Point(61, 42);
            this.lblCartAuditLogMessage.Name = "lblCartAuditLogMessage";
            this.lblCartAuditLogMessage.Size = new System.Drawing.Size(151, 30);
            this.lblCartAuditLogMessage.TabIndex = 0;
            this.lblCartAuditLogMessage.Text = "Cart Audit Log \r\nWritten to File Successfully";
            this.lblCartAuditLogMessage.Visible = false;
            // 
            // CartAuditLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 105);
            this.Controls.Add(this.lblCartAuditLogMessage);
            this.Name = "CartAuditLog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "CartAuditLog";
            this.Load += new System.EventHandler(this.CartAuditLog_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomLabel lblCartAuditLogMessage;
    }
}