namespace TenderCareSystem.Forms
{
    partial class AncillaryChargesForm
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
            this.grpAncillaryCharges = new System.Windows.Forms.GroupBox();
            this.txtMaxValue = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.txtMinValue = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.customLabel14 = new CustomControls.CustomLabel(this.components);
            this.lblMaxValue = new CustomControls.CustomLabel(this.components);
            this.txtDecimalPlaces = new CustomControls.CustomNumericTextBox(this.components);
            this.txtUnit = new CustomControls.CustomTextbox(this.components);
            this.txtDescription = new CustomControls.CustomTextbox(this.components);
            this.lblMinValue = new CustomControls.CustomLabel(this.components);
            this.lblDecimalPlaces = new CustomControls.CustomLabel(this.components);
            this.lblUnit = new CustomControls.CustomLabel(this.components);
            this.lblDescription = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpAncillaryCharges.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAncillaryCharges
            // 
            this.grpAncillaryCharges.Controls.Add(this.txtMaxValue);
            this.grpAncillaryCharges.Controls.Add(this.txtMinValue);
            this.grpAncillaryCharges.Controls.Add(this.customLabel14);
            this.grpAncillaryCharges.Controls.Add(this.lblMaxValue);
            this.grpAncillaryCharges.Controls.Add(this.txtDecimalPlaces);
            this.grpAncillaryCharges.Controls.Add(this.txtUnit);
            this.grpAncillaryCharges.Controls.Add(this.txtDescription);
            this.grpAncillaryCharges.Controls.Add(this.lblMinValue);
            this.grpAncillaryCharges.Controls.Add(this.lblDecimalPlaces);
            this.grpAncillaryCharges.Controls.Add(this.lblUnit);
            this.grpAncillaryCharges.Controls.Add(this.lblDescription);
            this.grpAncillaryCharges.Location = new System.Drawing.Point(12, 12);
            this.grpAncillaryCharges.Name = "grpAncillaryCharges";
            this.grpAncillaryCharges.Size = new System.Drawing.Size(393, 208);
            this.grpAncillaryCharges.TabIndex = 0;
            this.grpAncillaryCharges.TabStop = false;
            // 
            // txtMaxValue
            // 
            this.txtMaxValue.DecimalAfter = 3;
            this.txtMaxValue.DecimalBefore = 0;
            this.txtMaxValue.Location = new System.Drawing.Point(137, 165);
            this.txtMaxValue.Name = "txtMaxValue";
            this.txtMaxValue.Size = new System.Drawing.Size(84, 20);
            this.txtMaxValue.TabIndex = 10;
            this.txtMaxValue.Text = "0";
            this.txtMaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtMinValue
            // 
            this.txtMinValue.DecimalAfter = 4;
            this.txtMinValue.DecimalBefore = 0;
            this.txtMinValue.Location = new System.Drawing.Point(137, 130);
            this.txtMinValue.Name = "txtMinValue";
            this.txtMinValue.Size = new System.Drawing.Size(84, 20);
            this.txtMinValue.TabIndex = 8;
            this.txtMinValue.Text = "0";
            this.txtMinValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel14
            // 
            this.customLabel14.AutoSize = true;
            this.customLabel14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel14.ForeColor = System.Drawing.Color.Red;
            this.customLabel14.Location = new System.Drawing.Point(119, 27);
            this.customLabel14.Name = "customLabel14";
            this.customLabel14.Size = new System.Drawing.Size(15, 20);
            this.customLabel14.TabIndex = 1;
            this.customLabel14.Text = "*";
            // 
            // lblMaxValue
            // 
            this.lblMaxValue.AutoSize = true;
            this.lblMaxValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaxValue.Location = new System.Drawing.Point(49, 168);
            this.lblMaxValue.Name = "lblMaxValue";
            this.lblMaxValue.Size = new System.Drawing.Size(71, 15);
            this.lblMaxValue.TabIndex = 9;
            this.lblMaxValue.Text = "Max Value :";
            // 
            // txtDecimalPlaces
            // 
            this.txtDecimalPlaces.Location = new System.Drawing.Point(137, 95);
            this.txtDecimalPlaces.MaxLength = 3;
            this.txtDecimalPlaces.Name = "txtDecimalPlaces";
            this.txtDecimalPlaces.Size = new System.Drawing.Size(84, 20);
            this.txtDecimalPlaces.TabIndex = 6;
            this.txtDecimalPlaces.Text = "0";
            this.txtDecimalPlaces.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDecimalPlaces.Leave += new System.EventHandler(this.txtDecimalPlaces_Leave);
            // 
            // txtUnit
            // 
            this.txtUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtUnit.Location = new System.Drawing.Point(137, 60);
            this.txtUnit.Margin = new System.Windows.Forms.Padding(0);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(84, 21);
            this.txtUnit.TabIndex = 4;
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDescription.Location = new System.Drawing.Point(137, 25);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(0);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(236, 21);
            this.txtDescription.TabIndex = 2;
            // 
            // lblMinValue
            // 
            this.lblMinValue.AutoSize = true;
            this.lblMinValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMinValue.Location = new System.Drawing.Point(52, 133);
            this.lblMinValue.Name = "lblMinValue";
            this.lblMinValue.Size = new System.Drawing.Size(68, 15);
            this.lblMinValue.TabIndex = 7;
            this.lblMinValue.Text = "Min Value :";
            // 
            // lblDecimalPlaces
            // 
            this.lblDecimalPlaces.AutoSize = true;
            this.lblDecimalPlaces.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDecimalPlaces.Location = new System.Drawing.Point(21, 98);
            this.lblDecimalPlaces.Name = "lblDecimalPlaces";
            this.lblDecimalPlaces.Size = new System.Drawing.Size(99, 15);
            this.lblDecimalPlaces.TabIndex = 5;
            this.lblDecimalPlaces.Text = "Decimal Places :";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUnit.Location = new System.Drawing.Point(85, 63);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(35, 15);
            this.lblUnit.TabIndex = 3;
            this.lblUnit.Text = "Unit :";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDescription.Location = new System.Drawing.Point(45, 28);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(75, 15);
            this.lblDescription.TabIndex = 0;
            this.lblDescription.Text = "Description :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 226);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(393, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(199, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(118, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // AncillaryChargesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(419, 294);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpAncillaryCharges);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AncillaryChargesForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ancillary Charges Editor";
            this.Load += new System.EventHandler(this.AncillaryChargesForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AncillaryChargesForm_KeyDown);
            this.grpAncillaryCharges.ResumeLayout(false);
            this.grpAncillaryCharges.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpAncillaryCharges;
        private CustomControls.CustomLabel lblMinValue;
        private CustomControls.CustomLabel lblDecimalPlaces;
        private CustomControls.CustomLabel lblUnit;
        private CustomControls.CustomLabel lblDescription;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomTextbox txtDescription;
        private CustomControls.CustomTextbox txtUnit;
        private CustomControls.CustomNumericTextBox txtDecimalPlaces;
        private CustomControls.CustomLabel lblMaxValue;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel customLabel14;
        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtMaxValue;
        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtMinValue;
    }
}