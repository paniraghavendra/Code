namespace TenderCareSystem.Forms
{
    partial class CustomerDivisionForm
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
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtDivision = new CustomControls.CustomTextbox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.grpDivision = new System.Windows.Forms.GroupBox();
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.lblBulkCost = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpDivision.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(128, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(47, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 81);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(250, 55);
            this.grpButtons.TabIndex = 4;
            this.grpButtons.TabStop = false;
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // txtDivision
            // 
            this.txtDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDivision.Location = new System.Drawing.Point(95, 25);
            this.txtDivision.Margin = new System.Windows.Forms.Padding(0);
            this.txtDivision.Name = "txtDivision";
            this.txtDivision.Size = new System.Drawing.Size(133, 21);
            this.txtDivision.TabIndex = 21;
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(23, 26);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(56, 15);
            this.lblDivision.TabIndex = 4;
            this.lblDivision.Text = "Division :";
            // 
            // grpDivision
            // 
            this.grpDivision.Controls.Add(this.customLabel2);
            this.grpDivision.Controls.Add(this.txtDivision);
            this.grpDivision.Controls.Add(this.lblDivision);
            this.grpDivision.Location = new System.Drawing.Point(12, 12);
            this.grpDivision.Name = "grpDivision";
            this.grpDivision.Size = new System.Drawing.Size(250, 65);
            this.grpDivision.TabIndex = 3;
            this.grpDivision.TabStop = false;
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(78, 26);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 25;
            this.customLabel2.Text = "*";
            // 
            // lblBulkCost
            // 
            this.lblBulkCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBulkCost.Location = new System.Drawing.Point(0, 0);
            this.lblBulkCost.Name = "lblBulkCost";
            this.lblBulkCost.Size = new System.Drawing.Size(100, 23);
            this.lblBulkCost.TabIndex = 0;
            // 
            // CustomerDivisionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(275, 148);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpDivision);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerDivisionForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Division";
            this.Load += new System.EventHandler(this.CustomerDivisionForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerDivisionForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpDivision.ResumeLayout(false);
            this.grpDivision.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpButtons;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox grpDivision;
        private CustomControls.CustomTextbox txtDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomLabel customLabel2;       
        private CustomControls.CustomLabel lblBulkCost;
    }
}