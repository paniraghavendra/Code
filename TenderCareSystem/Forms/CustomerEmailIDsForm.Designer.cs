namespace TenderCareSystem.Forms
{
    partial class CustomerEmailIDForm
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
            this.grpEmailIDList = new System.Windows.Forms.GroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.cboPhoneType = new System.Windows.Forms.ComboBox();
            this.txtMaskedPhoneNumber = new System.Windows.Forms.MaskedTextBox();
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.txtPhoneNumberExtension = new CustomControls.CustomNumericTextBox(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.btnCancelContact = new CustomControls.CustomButton(this.components);
            this.txtEmailIdUserName = new CustomControls.CustomTextbox(this.components);
            this.lblEmailID = new CustomControls.CustomLabel(this.components);
            this.txtID = new CustomControls.CustomTextbox(this.components);
            this.txtDivisionEmail1 = new CustomControls.CustomTextbox(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.lblEmailIdJobTitle = new CustomControls.CustomLabel(this.components);
            this.txtEmailIdJobTitle = new CustomControls.CustomTextbox(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvEmailIDList = new CustomControls.CustomDataGridView(this.components);
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.JobTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EmailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhoneType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhoneNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.btnAdd = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.cmdOpenEmailByContactsForm = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnSave = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpEmailIDList.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmailIDList)).BeginInit();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpEmailIDList
            // 
            this.grpEmailIDList.Controls.Add(this.panel2);
            this.grpEmailIDList.Controls.Add(this.panel1);
            this.grpEmailIDList.Controls.Add(this.lblCustomerDivision);
            this.grpEmailIDList.Controls.Add(this.lblCustomerName);
            this.grpEmailIDList.Location = new System.Drawing.Point(10, 11);
            this.grpEmailIDList.Name = "grpEmailIDList";
            this.grpEmailIDList.Size = new System.Drawing.Size(1053, 401);
            this.grpEmailIDList.TabIndex = 8;
            this.grpEmailIDList.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.customLabel8);
            this.panel2.Controls.Add(this.cboPhoneType);
            this.panel2.Controls.Add(this.txtMaskedPhoneNumber);
            this.panel2.Controls.Add(this.customLabel7);
            this.panel2.Controls.Add(this.customLabel6);
            this.panel2.Controls.Add(this.customLabel5);
            this.panel2.Controls.Add(this.customLabel4);
            this.panel2.Controls.Add(this.txtPhoneNumberExtension);
            this.panel2.Controls.Add(this.customLabel3);
            this.panel2.Controls.Add(this.btnCancelContact);
            this.panel2.Controls.Add(this.txtEmailIdUserName);
            this.panel2.Controls.Add(this.lblEmailID);
            this.panel2.Controls.Add(this.txtID);
            this.panel2.Controls.Add(this.txtDivisionEmail1);
            this.panel2.Controls.Add(this.customLabel2);
            this.panel2.Controls.Add(this.btnOK);
            this.panel2.Controls.Add(this.customLabel1);
            this.panel2.Controls.Add(this.lblEmailIdJobTitle);
            this.panel2.Controls.Add(this.txtEmailIdJobTitle);
            this.panel2.Location = new System.Drawing.Point(697, 63);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(349, 332);
            this.panel2.TabIndex = 23;
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel8.Location = new System.Drawing.Point(14, 163);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(68, 15);
            this.customLabel8.TabIndex = 31;
            this.customLabel8.Text = "Ext.  No. # :";
            // 
            // cboPhoneType
            // 
            this.cboPhoneType.FormattingEnabled = true;
            this.cboPhoneType.Items.AddRange(new object[] {
            "--Select type--",
            "Mobile",
            "Work",
            "Direct",
            "Main",
            "Home",
            "Other"});
            this.cboPhoneType.Location = new System.Drawing.Point(107, 130);
            this.cboPhoneType.Name = "cboPhoneType";
            this.cboPhoneType.Size = new System.Drawing.Size(114, 21);
            this.cboPhoneType.TabIndex = 30;
            // 
            // txtMaskedPhoneNumber
            // 
            this.txtMaskedPhoneNumber.Location = new System.Drawing.Point(227, 129);
            this.txtMaskedPhoneNumber.Mask = "(999) 000-0000";
            this.txtMaskedPhoneNumber.Name = "txtMaskedPhoneNumber";
            this.txtMaskedPhoneNumber.PromptChar = 'X';
            this.txtMaskedPhoneNumber.Size = new System.Drawing.Size(100, 20);
            this.txtMaskedPhoneNumber.TabIndex = 29;
            this.txtMaskedPhoneNumber.Validating += new System.ComponentModel.CancelEventHandler(this.txtMaskedPhoneNumber_Validating);
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(91, 129);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(15, 20);
            this.customLabel7.TabIndex = 28;
            this.customLabel7.Text = "*";
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel6.ForeColor = System.Drawing.Color.Red;
            this.customLabel6.Location = new System.Drawing.Point(91, 91);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(15, 20);
            this.customLabel6.TabIndex = 27;
            this.customLabel6.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(91, 50);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 26;
            this.customLabel5.Text = "*";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(91, 11);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 24;
            this.customLabel4.Text = "*";
            // 
            // txtPhoneNumberExtension
            // 
            this.txtPhoneNumberExtension.Location = new System.Drawing.Point(107, 163);
            this.txtPhoneNumberExtension.MaxLength = 5;
            this.txtPhoneNumberExtension.Name = "txtPhoneNumberExtension";
            this.txtPhoneNumberExtension.Size = new System.Drawing.Size(54, 20);
            this.txtPhoneNumberExtension.TabIndex = 25;
            this.txtPhoneNumberExtension.Text = "0";
            this.txtPhoneNumberExtension.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(4, 130);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(81, 15);
            this.customLabel3.TabIndex = 23;
            this.customLabel3.Text = "Phone No. # :";
            // 
            // btnCancelContact
            // 
            this.btnCancelContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancelContact.Location = new System.Drawing.Point(212, 230);
            this.btnCancelContact.Name = "btnCancelContact";
            this.btnCancelContact.Size = new System.Drawing.Size(75, 23);
            this.btnCancelContact.TabIndex = 22;
            this.btnCancelContact.Text = "&Cancel";
            this.btnCancelContact.Click += new System.EventHandler(this.btnCancelContact_Click);
            // 
            // txtEmailIdUserName
            // 
            this.txtEmailIdUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtEmailIdUserName.Location = new System.Drawing.Point(107, 12);
            this.txtEmailIdUserName.Margin = new System.Windows.Forms.Padding(0);
            this.txtEmailIdUserName.MaxLength = 256;
            this.txtEmailIdUserName.Name = "txtEmailIdUserName";
            this.txtEmailIdUserName.Size = new System.Drawing.Size(224, 21);
            this.txtEmailIdUserName.TabIndex = 15;
            // 
            // lblEmailID
            // 
            this.lblEmailID.AutoSize = true;
            this.lblEmailID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmailID.Location = new System.Drawing.Point(27, 91);
            this.lblEmailID.Name = "lblEmailID";
            this.lblEmailID.Size = new System.Drawing.Size(58, 15);
            this.lblEmailID.TabIndex = 8;
            this.lblEmailID.Text = "Email Id :";
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtID.Location = new System.Drawing.Point(107, 192);
            this.txtID.Margin = new System.Windows.Forms.Padding(0);
            this.txtID.MaxLength = 256;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(92, 21);
            this.txtID.TabIndex = 21;
            this.txtID.Visible = false;
            // 
            // txtDivisionEmail1
            // 
            this.txtDivisionEmail1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDivisionEmail1.Location = new System.Drawing.Point(107, 89);
            this.txtDivisionEmail1.Margin = new System.Windows.Forms.Padding(0);
            this.txtDivisionEmail1.MaxLength = 256;
            this.txtDivisionEmail1.Name = "txtDivisionEmail1";
            this.txtDivisionEmail1.Size = new System.Drawing.Size(224, 21);
            this.txtDivisionEmail1.TabIndex = 12;
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(28, 194);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(25, 15);
            this.customLabel2.TabIndex = 20;
            this.customLabel2.Text = "ID :";
            this.customLabel2.Visible = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(107, 230);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 13;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(38, 16);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(47, 15);
            this.customLabel1.TabIndex = 14;
            this.customLabel1.Text = "Name :";
            // 
            // lblEmailIdJobTitle
            // 
            this.lblEmailIdJobTitle.AutoSize = true;
            this.lblEmailIdJobTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmailIdJobTitle.Location = new System.Drawing.Point(26, 52);
            this.lblEmailIdJobTitle.Name = "lblEmailIdJobTitle";
            this.lblEmailIdJobTitle.Size = new System.Drawing.Size(59, 15);
            this.lblEmailIdJobTitle.TabIndex = 16;
            this.lblEmailIdJobTitle.Text = "Job Title :";
            // 
            // txtEmailIdJobTitle
            // 
            this.txtEmailIdJobTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtEmailIdJobTitle.Location = new System.Drawing.Point(107, 49);
            this.txtEmailIdJobTitle.Margin = new System.Windows.Forms.Padding(0);
            this.txtEmailIdJobTitle.MaxLength = 256;
            this.txtEmailIdJobTitle.Name = "txtEmailIdJobTitle";
            this.txtEmailIdJobTitle.Size = new System.Drawing.Size(224, 21);
            this.txtEmailIdJobTitle.TabIndex = 17;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dgvEmailIDList);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnEdit);
            this.panel1.Location = new System.Drawing.Point(5, 63);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(688, 332);
            this.panel1.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.ForestGreen;
            this.label1.Location = new System.Drawing.Point(9, 275);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(267, 13);
            this.label1.TabIndex = 24;
            this.label1.Text = "*Note - Please double click on contact to edit";
            // 
            // dgvEmailIDList
            // 
            this.dgvEmailIDList.AllowUserToAddRows = false;
            this.dgvEmailIDList.AllowUserToDeleteRows = false;
            this.dgvEmailIDList.AllowUserToResizeRows = false;
            this.dgvEmailIDList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmailIDList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.UserName,
            this.JobTitle,
            this.EmailID,
            this.PhoneType,
            this.PhoneNo,
            this.Delete});
            this.dgvEmailIDList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvEmailIDList.Location = new System.Drawing.Point(4, 3);
            this.dgvEmailIDList.MultiSelect = false;
            this.dgvEmailIDList.Name = "dgvEmailIDList";
            this.dgvEmailIDList.ReadOnly = true;
            this.dgvEmailIDList.RowHeadersVisible = false;
            this.dgvEmailIDList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmailIDList.Size = new System.Drawing.Size(681, 268);
            this.dgvEmailIDList.TabIndex = 0;
            this.dgvEmailIDList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmailIDList_CellClick);
            this.dgvEmailIDList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmailIDList_CellContentClick);
            this.dgvEmailIDList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmailIDList_CellDoubleClick);
            this.dgvEmailIDList.SelectionChanged += new System.EventHandler(this.dgvEmailIDList_SelectionChanged);
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Visible = false;
            // 
            // UserName
            // 
            this.UserName.DataPropertyName = "UserName";
            this.UserName.HeaderText = "Name";
            this.UserName.Name = "UserName";
            this.UserName.ReadOnly = true;
            this.UserName.Width = 120;
            // 
            // JobTitle
            // 
            this.JobTitle.DataPropertyName = "JobTitle";
            this.JobTitle.HeaderText = "Job Title";
            this.JobTitle.Name = "JobTitle";
            this.JobTitle.ReadOnly = true;
            this.JobTitle.Width = 120;
            // 
            // EmailID
            // 
            this.EmailID.DataPropertyName = "EmailID";
            this.EmailID.HeaderText = "Email Id";
            this.EmailID.Name = "EmailID";
            this.EmailID.ReadOnly = true;
            this.EmailID.Width = 180;
            // 
            // PhoneType
            // 
            this.PhoneType.HeaderText = "Type";
            this.PhoneType.Name = "PhoneType";
            this.PhoneType.ReadOnly = true;
            this.PhoneType.Width = 70;
            // 
            // PhoneNo
            // 
            this.PhoneNo.HeaderText = "Phone Number";
            this.PhoneNo.Name = "PhoneNo";
            this.PhoneNo.ReadOnly = true;
            this.PhoneNo.Width = 130;
            // 
            // Delete
            // 
            this.Delete.HeaderText = "";
            this.Delete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.Delete.Name = "Delete";
            this.Delete.ReadOnly = true;
            this.Delete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Delete.Width = 35;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAdd.Location = new System.Drawing.Point(252, 303);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "&Add New";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(365, 303);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 11;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(369, 28);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(103, 15);
            this.lblCustomerDivision.TabIndex = 19;
            this.lblCustomerDivision.Text = "CustomerDivision";
            this.lblCustomerDivision.Visible = false;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.Location = new System.Drawing.Point(10, 28);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(143, 17);
            this.lblCustomerName.TabIndex = 18;
            this.lblCustomerName.Text = "Customer Name : -";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.cmdOpenEmailByContactsForm);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnSave);
            this.grpButtons.Location = new System.Drawing.Point(10, 412);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(1053, 53);
            this.grpButtons.TabIndex = 9;
            this.grpButtons.TabStop = false;
            // 
            // cmdOpenEmailByContactsForm
            // 
            this.cmdOpenEmailByContactsForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmdOpenEmailByContactsForm.Location = new System.Drawing.Point(466, 19);
            this.cmdOpenEmailByContactsForm.Name = "cmdOpenEmailByContactsForm";
            this.cmdOpenEmailByContactsForm.Size = new System.Drawing.Size(257, 23);
            this.cmdOpenEmailByContactsForm.TabIndex = 5;
            this.cmdOpenEmailByContactsForm.Text = "Enable Reports for Automatic Emailing";
            this.cmdOpenEmailByContactsForm.Click += new System.EventHandler(this.cmdOpenEmailByContactsForm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(380, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "&Close";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSave.Location = new System.Drawing.Point(279, 19);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "&Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // CustomerEmailIDForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1075, 470);
            this.Controls.Add(this.grpEmailIDList);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerEmailIDForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Contacts";
            this.Load += new System.EventHandler(this.CustomerEmailIDsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerEmailIDsForm_KeyDown);
            this.grpEmailIDList.ResumeLayout(false);
            this.grpEmailIDList.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmailIDList)).EndInit();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomLabel lblEmailID;
        private CustomControls.CustomDataGridView dgvEmailIDList;
        private System.Windows.Forms.GroupBox grpEmailIDList;
        private CustomControls.CustomButton btnSave;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnAdd;
        private CustomControls.CustomTextbox txtDivisionEmail1;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomTextbox txtEmailIdJobTitle;
        private CustomControls.CustomLabel lblEmailIdJobTitle;
        private CustomControls.CustomTextbox txtEmailIdUserName;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomLabel lblCustomerDivision;
        private CustomControls.CustomTextbox txtID;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomButton cmdOpenEmailByContactsForm;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private CustomControls.CustomButton btnCancelContact;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomNumericTextBox txtPhoneNumberExtension;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel6;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomLabel customLabel4;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.MaskedTextBox txtMaskedPhoneNumber;
        private System.Windows.Forms.ComboBox cboPhoneType;
        private CustomControls.CustomLabel customLabel8;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn JobTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhoneType;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhoneNo;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
    }
}