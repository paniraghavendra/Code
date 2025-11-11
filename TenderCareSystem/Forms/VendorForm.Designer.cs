namespace TenderCareSystem.Forms
{
    partial class VendorForm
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
            this.grpVendor = new System.Windows.Forms.GroupBox();
            this.txtContact = new CustomControls.CustomTextbox(this.components);
            this.txtPhoneNumber = new CustomControls.CustomTextbox(this.components);
            this.txtCity = new CustomControls.CustomTextbox(this.components);
            this.lblContact = new CustomControls.CustomLabel(this.components);
            this.lblPhoneNumber = new CustomControls.CustomLabel(this.components);
            this.txtStreetAddress = new CustomControls.CustomTextbox(this.components);
            this.txtName = new CustomControls.CustomTextbox(this.components);
            this.lblState = new CustomControls.CustomLabel(this.components);
            this.txtState = new CustomControls.CustomTextbox(this.components);
            this.lblCity = new CustomControls.CustomLabel(this.components);
            this.lblStreetAddress = new CustomControls.CustomLabel(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.lblName = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpVendor.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpVendor
            // 
            this.grpVendor.Controls.Add(this.txtContact);
            this.grpVendor.Controls.Add(this.txtPhoneNumber);
            this.grpVendor.Controls.Add(this.txtCity);
            this.grpVendor.Controls.Add(this.lblContact);
            this.grpVendor.Controls.Add(this.lblPhoneNumber);
            this.grpVendor.Controls.Add(this.txtStreetAddress);
            this.grpVendor.Controls.Add(this.txtName);
            this.grpVendor.Controls.Add(this.lblState);
            this.grpVendor.Controls.Add(this.txtState);
            this.grpVendor.Controls.Add(this.lblCity);
            this.grpVendor.Controls.Add(this.lblStreetAddress);
            this.grpVendor.Controls.Add(this.customLabel11);
            this.grpVendor.Controls.Add(this.lblName);
            this.grpVendor.Location = new System.Drawing.Point(12, 12);
            this.grpVendor.Name = "grpVendor";
            this.grpVendor.Size = new System.Drawing.Size(361, 216);
            this.grpVendor.TabIndex = 0;
            this.grpVendor.TabStop = false;
            // 
            // txtContact
            // 
            this.txtContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtContact.Location = new System.Drawing.Point(133, 180);
            this.txtContact.Margin = new System.Windows.Forms.Padding(0);
            this.txtContact.MaxLength = 20;
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(205, 21);
            this.txtContact.TabIndex = 12;
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPhoneNumber.Location = new System.Drawing.Point(133, 149);
            this.txtPhoneNumber.Margin = new System.Windows.Forms.Padding(0);
            this.txtPhoneNumber.MaxLength = 20;
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(205, 21);
            this.txtPhoneNumber.TabIndex = 10;
            // 
            // txtCity
            // 
            this.txtCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCity.Location = new System.Drawing.Point(133, 87);
            this.txtCity.Margin = new System.Windows.Forms.Padding(0);
            this.txtCity.MaxLength = 20;
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(205, 21);
            this.txtCity.TabIndex = 6;
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblContact.Location = new System.Drawing.Point(10, 183);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(107, 15);
            this.lblContact.TabIndex = 11;
            this.lblContact.Text = "Phone Number 2 :";
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPhoneNumber.Location = new System.Drawing.Point(10, 152);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(107, 15);
            this.lblPhoneNumber.TabIndex = 9;
            this.lblPhoneNumber.Text = "Phone Number 1 :";
            // 
            // txtStreetAddress
            // 
            this.txtStreetAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtStreetAddress.Location = new System.Drawing.Point(133, 56);
            this.txtStreetAddress.Margin = new System.Windows.Forms.Padding(0);
            this.txtStreetAddress.MaxLength = 250;
            this.txtStreetAddress.Name = "txtStreetAddress";
            this.txtStreetAddress.Size = new System.Drawing.Size(205, 21);
            this.txtStreetAddress.TabIndex = 4;
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtName.Location = new System.Drawing.Point(133, 25);
            this.txtName.Margin = new System.Windows.Forms.Padding(0);
            this.txtName.MaxLength = 50;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(205, 21);
            this.txtName.TabIndex = 2;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblState.Location = new System.Drawing.Point(76, 121);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(41, 15);
            this.lblState.TabIndex = 7;
            this.lblState.Text = "State :";
            // 
            // txtState
            // 
            this.txtState.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtState.Location = new System.Drawing.Point(133, 118);
            this.txtState.Margin = new System.Windows.Forms.Padding(0);
            this.txtState.MaxLength = 20;
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(205, 21);
            this.txtState.TabIndex = 8;
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCity.Location = new System.Drawing.Point(85, 90);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(32, 15);
            this.lblCity.TabIndex = 5;
            this.lblCity.Text = "City :";
            // 
            // lblStreetAddress
            // 
            this.lblStreetAddress.AutoSize = true;
            this.lblStreetAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStreetAddress.Location = new System.Drawing.Point(25, 59);
            this.lblStreetAddress.Name = "lblStreetAddress";
            this.lblStreetAddress.Size = new System.Drawing.Size(92, 15);
            this.lblStreetAddress.TabIndex = 3;
            this.lblStreetAddress.Text = "Street Address :";
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(115, 26);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(15, 20);
            this.customLabel11.TabIndex = 1;
            this.customLabel11.Text = "*";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblName.Location = new System.Drawing.Point(70, 28);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(47, 15);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 234);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(361, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(183, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(102, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // VendorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 302);
            this.Controls.Add(this.grpVendor);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VendorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vendor Editor";
            this.Load += new System.EventHandler(this.VendorForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VendorForm_KeyDown);
            this.grpVendor.ResumeLayout(false);
            this.grpVendor.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpVendor;
        private CustomControls.CustomLabel lblState;
        private CustomControls.CustomTextbox txtState;
        private CustomControls.CustomLabel lblCity;
        private CustomControls.CustomLabel lblStreetAddress;
        private CustomControls.CustomLabel customLabel11;
        private CustomControls.CustomLabel lblName;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomTextbox txtName;
        private CustomControls.CustomTextbox txtStreetAddress;
        private CustomControls.CustomTextbox txtContact;
        private CustomControls.CustomTextbox txtPhoneNumber;
        private CustomControls.CustomTextbox txtCity;
        private CustomControls.CustomLabel lblContact;
        private CustomControls.CustomLabel lblPhoneNumber;
        private System.Windows.Forms.ErrorProvider errorProvider;

    }
}