namespace TenderCareSystem.Forms
{
    partial class CustomerUsersCreateEditDeleteForm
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
            this.grpCustomerUserDetails = new System.Windows.Forms.GroupBox();
            this.txtPhone = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.cboDesignation = new CustomControls.CustomComboBox(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.txtPassword = new CustomControls.CustomTextbox(this.components);
            this.txtLastName = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.lblPhone = new CustomControls.CustomLabel(this.components);
            this.lblReenterPassword = new CustomControls.CustomLabel(this.components);
            this.txtReenterPassword = new CustomControls.CustomTextbox(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblPassword = new CustomControls.CustomLabel(this.components);
            this.lblEmailAddress = new CustomControls.CustomLabel(this.components);
            this.lblMiddleName = new CustomControls.CustomLabel(this.components);
            this.lblLastName = new CustomControls.CustomLabel(this.components);
            this.txtEmailAddress = new CustomControls.CustomTextbox(this.components);
            this.txtMiddleName = new CustomControls.CustomTextbox(this.components);
            this.txtFirstName = new CustomControls.CustomTextbox(this.components);
            this.lblFirstName = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpCustomerUserDetails.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCustomerUserDetails
            // 
            this.grpCustomerUserDetails.Controls.Add(this.txtPhone);
            this.grpCustomerUserDetails.Controls.Add(this.customLabel5);
            this.grpCustomerUserDetails.Controls.Add(this.customLabel4);
            this.grpCustomerUserDetails.Controls.Add(this.customLabel3);
            this.grpCustomerUserDetails.Controls.Add(this.customLabel2);
            this.grpCustomerUserDetails.Controls.Add(this.customLabel1);
            this.grpCustomerUserDetails.Controls.Add(this.cboDesignation);
            this.grpCustomerUserDetails.Controls.Add(this.txtNotes);
            this.grpCustomerUserDetails.Controls.Add(this.cboCustomer);
            this.grpCustomerUserDetails.Controls.Add(this.txtPassword);
            this.grpCustomerUserDetails.Controls.Add(this.txtLastName);
            this.grpCustomerUserDetails.Controls.Add(this.lblNotes);
            this.grpCustomerUserDetails.Controls.Add(this.lblStatus);
            this.grpCustomerUserDetails.Controls.Add(this.lblCustomerName);
            this.grpCustomerUserDetails.Controls.Add(this.lblPhone);
            this.grpCustomerUserDetails.Controls.Add(this.lblReenterPassword);
            this.grpCustomerUserDetails.Controls.Add(this.txtReenterPassword);
            this.grpCustomerUserDetails.Controls.Add(this.cboStatus);
            this.grpCustomerUserDetails.Controls.Add(this.lblPassword);
            this.grpCustomerUserDetails.Controls.Add(this.lblEmailAddress);
            this.grpCustomerUserDetails.Controls.Add(this.lblMiddleName);
            this.grpCustomerUserDetails.Controls.Add(this.lblLastName);
            this.grpCustomerUserDetails.Controls.Add(this.txtEmailAddress);
            this.grpCustomerUserDetails.Controls.Add(this.txtMiddleName);
            this.grpCustomerUserDetails.Controls.Add(this.txtFirstName);
            this.grpCustomerUserDetails.Controls.Add(this.lblFirstName);
            this.grpCustomerUserDetails.Location = new System.Drawing.Point(12, 12);
            this.grpCustomerUserDetails.Name = "grpCustomerUserDetails";
            this.grpCustomerUserDetails.Size = new System.Drawing.Size(580, 322);
            this.grpCustomerUserDetails.TabIndex = 0;
            this.grpCustomerUserDetails.TabStop = false;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(141, 131);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(136, 20);
            this.txtPhone.TabIndex = 17;
            this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(409, 103);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 14;
            this.customLabel5.Text = "*";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(123, 103);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 11;
            this.customLabel4.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(123, 75);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(15, 20);
            this.customLabel3.TabIndex = 8;
            this.customLabel3.Text = "*";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(123, 19);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 1;
            this.customLabel2.Text = "*";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(43, 162);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(79, 15);
            this.customLabel1.TabIndex = 20;
            this.customLabel1.Text = "Designation :";
            // 
            // cboDesignation
            // 
            this.cboDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDesignation.FormattingEnabled = true;
            this.cboDesignation.Location = new System.Drawing.Point(141, 159);
            this.cboDesignation.Name = "cboDesignation";
            this.cboDesignation.Size = new System.Drawing.Size(136, 23);
            this.cboDesignation.TabIndex = 21;
            this.cboDesignation.SelectionChangeCommitted += new System.EventHandler(this.cboDesignation_SelectionChangeCommitted);
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(141, 220);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(421, 91);
            this.txtNotes.TabIndex = 25;
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(141, 189);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(421, 23);
            this.cboCustomer.TabIndex = 23;
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPassword.Location = new System.Drawing.Point(141, 103);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(0);
            this.txtPassword.MaxLength = 10;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(136, 21);
            this.txtPassword.TabIndex = 12;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            // 
            // txtLastName
            // 
            this.txtLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtLastName.Location = new System.Drawing.Point(427, 47);
            this.txtLastName.Margin = new System.Windows.Forms.Padding(0);
            this.txtLastName.MaxLength = 30;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(135, 21);
            this.txtLastName.TabIndex = 6;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(77, 220);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 24;
            this.lblNotes.Text = "Notes :";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(364, 134);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 18;
            this.lblStatus.Text = "Status :";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerName.Location = new System.Drawing.Point(19, 192);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(103, 15);
            this.lblCustomerName.TabIndex = 22;
            this.lblCustomerName.Text = "Customer Name :";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPhone.Location = new System.Drawing.Point(73, 134);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(49, 15);
            this.lblPhone.TabIndex = 16;
            this.lblPhone.Text = "Phone :";
            // 
            // lblReenterPassword
            // 
            this.lblReenterPassword.AutoSize = true;
            this.lblReenterPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblReenterPassword.Location = new System.Drawing.Point(298, 106);
            this.lblReenterPassword.Name = "lblReenterPassword";
            this.lblReenterPassword.Size = new System.Drawing.Size(113, 15);
            this.lblReenterPassword.TabIndex = 13;
            this.lblReenterPassword.Text = "Confirm Password :";
            // 
            // txtReenterPassword
            // 
            this.txtReenterPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtReenterPassword.Location = new System.Drawing.Point(427, 103);
            this.txtReenterPassword.Margin = new System.Windows.Forms.Padding(0);
            this.txtReenterPassword.MaxLength = 10;
            this.txtReenterPassword.Name = "txtReenterPassword";
            this.txtReenterPassword.PasswordChar = '*';
            this.txtReenterPassword.Size = new System.Drawing.Size(135, 21);
            this.txtReenterPassword.TabIndex = 15;
            this.txtReenterPassword.TextChanged += new System.EventHandler(this.txtReenterPassword_TextChanged);
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(427, 131);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(135, 23);
            this.cboStatus.TabIndex = 19;
            this.cboStatus.SelectionChangeCommitted += new System.EventHandler(this.cboStatus_SelectionChangeCommitted);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPassword.Location = new System.Drawing.Point(55, 106);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(67, 15);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Password :";
            // 
            // lblEmailAddress
            // 
            this.lblEmailAddress.AutoSize = true;
            this.lblEmailAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmailAddress.Location = new System.Drawing.Point(37, 78);
            this.lblEmailAddress.Name = "lblEmailAddress";
            this.lblEmailAddress.Size = new System.Drawing.Size(85, 15);
            this.lblEmailAddress.TabIndex = 7;
            this.lblEmailAddress.Text = "Email / Login :";
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.AutoSize = true;
            this.lblMiddleName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMiddleName.Location = new System.Drawing.Point(34, 50);
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Size = new System.Drawing.Size(88, 15);
            this.lblMiddleName.TabIndex = 3;
            this.lblMiddleName.Text = "Middle Name :";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLastName.Location = new System.Drawing.Point(338, 50);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(73, 15);
            this.lblLastName.TabIndex = 5;
            this.lblLastName.Text = "Last Name :";
            // 
            // txtEmailAddress
            // 
            this.txtEmailAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtEmailAddress.Location = new System.Drawing.Point(141, 75);
            this.txtEmailAddress.Margin = new System.Windows.Forms.Padding(0);
            this.txtEmailAddress.MaxLength = 30;
            this.txtEmailAddress.Name = "txtEmailAddress";
            this.txtEmailAddress.Size = new System.Drawing.Size(421, 21);
            this.txtEmailAddress.TabIndex = 9;
            this.txtEmailAddress.TextChanged += new System.EventHandler(this.txtEmailAddress_TextChanged);
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMiddleName.Location = new System.Drawing.Point(141, 47);
            this.txtMiddleName.Margin = new System.Windows.Forms.Padding(0);
            this.txtMiddleName.MaxLength = 30;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(136, 21);
            this.txtMiddleName.TabIndex = 4;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtFirstName.Location = new System.Drawing.Point(141, 19);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(0);
            this.txtFirstName.MaxLength = 30;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(136, 21);
            this.txtFirstName.TabIndex = 2;
            this.txtFirstName.TextChanged += new System.EventHandler(this.txtFirstName_TextChanged);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFirstName.Location = new System.Drawing.Point(49, 22);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(73, 15);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "First Name :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 340);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(580, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(293, 19);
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
            this.btnOK.Location = new System.Drawing.Point(212, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // CustomerUsersCreateEditDeleteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(606, 408);
            this.Controls.Add(this.grpCustomerUserDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerUsersCreateEditDeleteForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Users";
            this.Load += new System.EventHandler(this.ManageCustomerUsersAMDForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerUsersCreateEditDeleteForm_KeyDown);
            this.grpCustomerUserDetails.ResumeLayout(false);
            this.grpCustomerUserDetails.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomLabel lblPhone;
        private CustomControls.CustomLabel lblReenterPassword;
        private System.Windows.Forms.GroupBox grpCustomerUserDetails;
        private CustomControls.CustomTextbox txtReenterPassword;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomLabel lblPassword;
        private CustomControls.CustomLabel lblEmailAddress;
        private CustomControls.CustomLabel lblMiddleName;
        private CustomControls.CustomLabel lblLastName;
        private CustomControls.CustomTextbox txtEmailAddress;
        private CustomControls.CustomTextbox txtMiddleName;
        private CustomControls.CustomTextbox txtFirstName;
        private CustomControls.CustomLabel lblFirstName;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomTextbox txtPassword;
        private CustomControls.CustomTextbox txtLastName;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomComboBox cboDesignation;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel3;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtPhone;
    }
}