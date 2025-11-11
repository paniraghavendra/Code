namespace TenderCareSystem.Forms
{
    partial class MessagePopup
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
            this.lblIncomingSoilNumber = new CustomControls.CustomLabel(this.components);
            this.SuspendLayout();
            // 
            // lblIncomingSoilNumber
            // 
            this.lblIncomingSoilNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIncomingSoilNumber.Location = new System.Drawing.Point(25, 28);
            this.lblIncomingSoilNumber.Name = "lblIncomingSoilNumber";
            this.lblIncomingSoilNumber.Size = new System.Drawing.Size(373, 69);
            this.lblIncomingSoilNumber.TabIndex = 2;
            this.lblIncomingSoilNumber.Text = "This cart was the most recent one processed.";
            this.lblIncomingSoilNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MessagePopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(422, 125);
            this.Controls.Add(this.lblIncomingSoilNumber);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MessagePopup";
            this.ShowInTaskbar = false;
            this.Load += new System.EventHandler(this.MessagePopup_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomLabel lblIncomingSoilNumber;
    }
}