namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanScaleWeightForm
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
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.lblUOM = new CustomControls.CustomLabel(this.components);
            this.btnGrossWeight = new CustomControls.CustomButton(this.components);
            this.txtGrossWeight = new CustomControls.CustomNumericTextBox(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpButtons.SuspendLayout();
            this.grpItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(10, 67);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(515, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(260, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(179, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpItems
            // 
            this.grpItems.Controls.Add(this.lblUOM);
            this.grpItems.Controls.Add(this.btnGrossWeight);
            this.grpItems.Controls.Add(this.txtGrossWeight);
            this.grpItems.Controls.Add(this.customLabel2);
            this.grpItems.Location = new System.Drawing.Point(10, 8);
            this.grpItems.Name = "grpItems";
            this.grpItems.Size = new System.Drawing.Size(515, 55);
            this.grpItems.TabIndex = 0;
            this.grpItems.TabStop = false;
            // 
            // lblUOM
            // 
            this.lblUOM.AutoSize = true;
            this.lblUOM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUOM.Location = new System.Drawing.Point(378, 22);
            this.lblUOM.Name = "lblUOM";
            this.lblUOM.Size = new System.Drawing.Size(30, 15);
            this.lblUOM.TabIndex = 9;
            this.lblUOM.Text = "Lbs.";
            // 
            // btnGrossWeight
            // 
            this.btnGrossWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnGrossWeight.Location = new System.Drawing.Point(107, 18);
            this.btnGrossWeight.Name = "btnGrossWeight";
            this.btnGrossWeight.Size = new System.Drawing.Size(114, 23);
            this.btnGrossWeight.TabIndex = 3;
            this.btnGrossWeight.Text = "&Get Scale Weight";
            this.btnGrossWeight.Click += new System.EventHandler(this.btnGrossWeight_Click);
            // 
            // txtGrossWeight
            // 
            this.txtGrossWeight.Location = new System.Drawing.Point(280, 22);
            this.txtGrossWeight.MaxLength = 18;
            this.txtGrossWeight.Name = "txtGrossWeight";
            this.txtGrossWeight.Size = new System.Drawing.Size(92, 20);
            this.txtGrossWeight.TabIndex = 2;
            this.txtGrossWeight.Text = "0";
            this.txtGrossWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtGrossWeight.TextChanged += new System.EventHandler(this.txtGrossWeight_TextChanged);
            this.txtGrossWeight.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGrossWeight_KeyDown);
            this.txtGrossWeight.Leave += new System.EventHandler(this.txtGrossWeight_Leave);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(225, 21);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 1;
            this.customLabel2.Text = "*";
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // OutgoingCleanScaleWeightForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(538, 133);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpItems);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OutgoingCleanScaleWeightForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Outgoing Clean [Next Item] <Enter Scale Wt.>";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OutgoingCleanScaleWeightForm_FormClosing);
            this.Load += new System.EventHandler(this.OutgoingCleanScaleWeight_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OutgoingCleanScaleWeight_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpItems.ResumeLayout(false);
            this.grpItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpItems;
        private CustomControls.CustomLabel customLabel2;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomNumericTextBox txtGrossWeight;
        private CustomControls.CustomButton btnGrossWeight;
        private CustomControls.CustomLabel lblUOM;

    }
}