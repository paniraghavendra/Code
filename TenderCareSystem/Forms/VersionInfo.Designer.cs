namespace TenderCareSystem.Forms
{
    partial class VersionInfoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VersionInfoForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOk = new CustomControls.CustomButton(this.components);
            this.lblVersionInfo = new CustomControls.CustomLabel(this.components);
            this.customMultilineTextBox1 = new CustomControls.CustomMultilineTextBox(this.components);
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnOk);
            this.panel1.Controls.Add(this.lblVersionInfo);
            this.panel1.Controls.Add(this.customMultilineTextBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(488, 442);
            this.panel1.TabIndex = 0;
            // 
            // btnOk
            // 
            this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnOk.Location = new System.Drawing.Point(207, 407);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "&OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // lblVersionInfo
            // 
            this.lblVersionInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVersionInfo.AutoSize = true;
            this.lblVersionInfo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblVersionInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblVersionInfo.Location = new System.Drawing.Point(165, 9);
            this.lblVersionInfo.Name = "lblVersionInfo";
            this.lblVersionInfo.Size = new System.Drawing.Size(159, 29);
            this.lblVersionInfo.TabIndex = 1;
            this.lblVersionInfo.Text = "Version Info.";
            this.lblVersionInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // customMultilineTextBox1
            // 
            this.customMultilineTextBox1.BackColor = System.Drawing.Color.White;
            this.customMultilineTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customMultilineTextBox1.Location = new System.Drawing.Point(3, 45);
            this.customMultilineTextBox1.Multiline = true;
            this.customMultilineTextBox1.Name = "customMultilineTextBox1";
            this.customMultilineTextBox1.ReadOnly = true;
            this.customMultilineTextBox1.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.customMultilineTextBox1.Size = new System.Drawing.Size(482, 342);
            this.customMultilineTextBox1.TabIndex = 0;
            this.customMultilineTextBox1.Text = resources.GetString("customMultilineTextBox1.Text");
            // 
            // VersionInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(488, 442);
            this.Controls.Add(this.panel1);
            this.Name = "VersionInfoForm";
            this.Text = "VersionInfo";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private CustomControls.CustomMultilineTextBox customMultilineTextBox1;
        private CustomControls.CustomButton btnOk;
        private CustomControls.CustomLabel lblVersionInfo;
    }
}