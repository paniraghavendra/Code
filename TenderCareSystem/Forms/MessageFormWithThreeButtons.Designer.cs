namespace TenderCareSystem.Forms
{
    partial class MessageFormWithThreeButtons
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
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.lblMessage = new CustomControls.CustomLabel(this.components);
            this.btnCartIsEmtpy = new CustomControls.CustomButton(this.components);
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(233, 73);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 26;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(52, 73);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 25;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMessage.Location = new System.Drawing.Point(12, 12);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(344, 37);
            this.lblMessage.TabIndex = 24;
            this.lblMessage.Text = "Please select an item before weighing a loaded cart.";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCartIsEmtpy
            // 
            this.btnCartIsEmtpy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCartIsEmtpy.Location = new System.Drawing.Point(133, 73);
            this.btnCartIsEmtpy.Name = "btnCartIsEmtpy";
            this.btnCartIsEmtpy.Size = new System.Drawing.Size(94, 23);
            this.btnCartIsEmtpy.TabIndex = 27;
            this.btnCartIsEmtpy.Text = "Cart is &Empty";
            this.btnCartIsEmtpy.Click += new System.EventHandler(this.btnCartIsEmtpy_Click);
            // 
            // MessageFormWithThreeButtons
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(369, 112);
            this.Controls.Add(this.btnCartIsEmtpy);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblMessage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MessageFormWithThreeButtons";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Message";
            this.Load += new System.EventHandler(this.MessageFormWithThreeButtons_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MessageFormWithThreeButtons_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblMessage;
        private CustomControls.CustomButton btnCartIsEmtpy;
    }
}