namespace TenderCareSystem.Forms
{
    partial class UserCreateEditDeleteForm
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
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.grpUserDetails = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtUserEmail = new CustomControls.CustomTextbox(this.components);
            this.txtShortName = new System.Windows.Forms.TextBox();
            this.lblShortName = new System.Windows.Forms.Label();
            this.lblNotDriverNorWM = new CustomControls.CustomLabel(this.components);
            this.chkNotDriverNorWM = new CustomControls.CustomCheckBox(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.cboUserType = new CustomControls.CustomComboBox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.lblUserType = new CustomControls.CustomLabel(this.components);
            this.lblLoginID = new CustomControls.CustomLabel(this.components);
            this.lblPassword = new CustomControls.CustomLabel(this.components);
            this.txtPassword = new CustomControls.CustomTextbox(this.components);
            this.txtLoginID = new CustomControls.CustomTextbox(this.components);
            this.txtName = new CustomControls.CustomTextbox(this.components);
            this.lblName = new CustomControls.CustomLabel(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpAccessRights = new System.Windows.Forms.GroupBox();
            this.cboViewReports = new CustomControls.CustomComboBox(this.components);
            this.cboManageSortingLabor = new CustomControls.CustomComboBox(this.components);
            this.cboCleanCartAssignment = new CustomControls.CustomComboBox(this.components);
            this.cboRewashDiscardsProperty = new CustomControls.CustomComboBox(this.components);
            this.cboManageLaundryItems = new CustomControls.CustomComboBox(this.components);
            this.cboManageUtilitiesAndSupplies = new CustomControls.CustomComboBox(this.components);
            this.cboManageCustomerUsers = new CustomControls.CustomComboBox(this.components);
            this.cboManageCustomers = new CustomControls.CustomComboBox(this.components);
            this.cboCartMaintenance = new CustomControls.CustomComboBox(this.components);
            this.cboManageInvoices = new CustomControls.CustomComboBox(this.components);
            this.cboCartManifest = new CustomControls.CustomComboBox(this.components);
            this.cboCleanOut = new CustomControls.CustomComboBox(this.components);
            this.cboSoiledIn = new CustomControls.CustomComboBox(this.components);
            this.cboInventory = new CustomControls.CustomComboBox(this.components);
            this.cboManageCarts = new CustomControls.CustomComboBox(this.components);
            this.lblViewReports = new CustomControls.CustomLabel(this.components);
            this.lblManageSortingLabor = new CustomControls.CustomLabel(this.components);
            this.lblManageInvoices = new CustomControls.CustomLabel(this.components);
            this.lblRewashDiscardsProperty = new CustomControls.CustomLabel(this.components);
            this.lblInventory = new CustomControls.CustomLabel(this.components);
            this.lblCartMaintenance = new CustomControls.CustomLabel(this.components);
            this.lblCleanCartAssignment = new CustomControls.CustomLabel(this.components);
            this.lblManageCarts = new CustomControls.CustomLabel(this.components);
            this.lblCartManifest = new CustomControls.CustomLabel(this.components);
            this.lblCleanOut = new CustomControls.CustomLabel(this.components);
            this.cboManageUsers = new CustomControls.CustomComboBox(this.components);
            this.lblSoiledIn = new CustomControls.CustomLabel(this.components);
            this.lblManageLaundryItems = new CustomControls.CustomLabel(this.components);
            this.lblManageCustomerUsers = new CustomControls.CustomLabel(this.components);
            this.lblManageCustomers = new CustomControls.CustomLabel(this.components);
            this.lblManageUtilitiesAndSupplies = new CustomControls.CustomLabel(this.components);
            this.lblManageUsers = new CustomControls.CustomLabel(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpUserDetails.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.grpAccessRights.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(103, 200);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(56, 18);
            this.lblNotes.TabIndex = 10;
            this.lblNotes.Text = "Notes :";
            // 
            // grpUserDetails
            // 
            this.grpUserDetails.Controls.Add(this.label1);
            this.grpUserDetails.Controls.Add(this.txtUserEmail);
            this.grpUserDetails.Controls.Add(this.txtShortName);
            this.grpUserDetails.Controls.Add(this.lblShortName);
            this.grpUserDetails.Controls.Add(this.lblNotDriverNorWM);
            this.grpUserDetails.Controls.Add(this.chkNotDriverNorWM);
            this.grpUserDetails.Controls.Add(this.customLabel4);
            this.grpUserDetails.Controls.Add(this.customLabel5);
            this.grpUserDetails.Controls.Add(this.customLabel3);
            this.grpUserDetails.Controls.Add(this.customLabel2);
            this.grpUserDetails.Controls.Add(this.customLabel1);
            this.grpUserDetails.Controls.Add(this.txtNotes);
            this.grpUserDetails.Controls.Add(this.lblNotes);
            this.grpUserDetails.Controls.Add(this.cboStatus);
            this.grpUserDetails.Controls.Add(this.cboUserType);
            this.grpUserDetails.Controls.Add(this.lblStatus);
            this.grpUserDetails.Controls.Add(this.lblUserType);
            this.grpUserDetails.Controls.Add(this.lblLoginID);
            this.grpUserDetails.Controls.Add(this.lblPassword);
            this.grpUserDetails.Controls.Add(this.txtPassword);
            this.grpUserDetails.Controls.Add(this.txtLoginID);
            this.grpUserDetails.Controls.Add(this.txtName);
            this.grpUserDetails.Controls.Add(this.lblName);
            this.grpUserDetails.Location = new System.Drawing.Point(16, 15);
            this.grpUserDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpUserDetails.Name = "grpUserDetails";
            this.grpUserDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpUserDetails.Size = new System.Drawing.Size(857, 282);
            this.grpUserDetails.TabIndex = 0;
            this.grpUserDetails.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(91, 136);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 17);
            this.label1.TabIndex = 23;
            this.label1.Text = "Email Id :";
            // 
            // txtUserEmail
            // 
            this.txtUserEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtUserEmail.Location = new System.Drawing.Point(187, 129);
            this.txtUserEmail.Margin = new System.Windows.Forms.Padding(0);
            this.txtUserEmail.MaxLength = 256;
            this.txtUserEmail.Name = "txtUserEmail";
            this.txtUserEmail.Size = new System.Drawing.Size(320, 24);
            this.txtUserEmail.TabIndex = 22;
            // 
            // txtShortName
            // 
            this.txtShortName.Location = new System.Drawing.Point(649, 129);
            this.txtShortName.Margin = new System.Windows.Forms.Padding(4);
            this.txtShortName.Name = "txtShortName";
            this.txtShortName.Size = new System.Drawing.Size(183, 22);
            this.txtShortName.TabIndex = 21;
            // 
            // lblShortName
            // 
            this.lblShortName.AutoSize = true;
            this.lblShortName.Location = new System.Drawing.Point(537, 133);
            this.lblShortName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblShortName.Name = "lblShortName";
            this.lblShortName.Size = new System.Drawing.Size(83, 17);
            this.lblShortName.TabIndex = 20;
            this.lblShortName.Text = "Short Name";
            // 
            // lblNotDriverNorWM
            // 
            this.lblNotDriverNorWM.AutoSize = true;
            this.lblNotDriverNorWM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotDriverNorWM.Location = new System.Drawing.Point(68, 165);
            this.lblNotDriverNorWM.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNotDriverNorWM.Name = "lblNotDriverNorWM";
            this.lblNotDriverNorWM.Size = new System.Drawing.Size(245, 18);
            this.lblNotDriverNorWM.TabIndex = 18;
            this.lblNotDriverNorWM.Text = "User will never be a Driver nor WM :";
            // 
            // chkNotDriverNorWM
            // 
            this.chkNotDriverNorWM.AutoSize = true;
            this.chkNotDriverNorWM.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkNotDriverNorWM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkNotDriverNorWM.Location = new System.Drawing.Point(347, 167);
            this.chkNotDriverNorWM.Margin = new System.Windows.Forms.Padding(4);
            this.chkNotDriverNorWM.Name = "chkNotDriverNorWM";
            this.chkNotDriverNorWM.Size = new System.Drawing.Size(18, 17);
            this.chkNotDriverNorWM.TabIndex = 19;
            this.chkNotDriverNorWM.UseVisualStyleBackColor = true;
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(625, 94);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(20, 25);
            this.customLabel4.TabIndex = 17;
            this.customLabel4.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(625, 58);
            this.customLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(20, 25);
            this.customLabel5.TabIndex = 16;
            this.customLabel5.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(163, 94);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(20, 25);
            this.customLabel3.TabIndex = 15;
            this.customLabel3.Text = "*";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(163, 58);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(20, 25);
            this.customLabel2.TabIndex = 14;
            this.customLabel2.Text = "*";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(163, 23);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(20, 25);
            this.customLabel1.TabIndex = 13;
            this.customLabel1.Text = "*";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(187, 196);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(645, 75);
            this.txtNotes.TabIndex = 11;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(649, 92);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(183, 26);
            this.cboStatus.TabIndex = 9;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.cboStatus_SelectedIndexChanged);
            // 
            // cboUserType
            // 
            this.cboUserType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUserType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboUserType.FormattingEnabled = true;
            this.cboUserType.Location = new System.Drawing.Point(187, 92);
            this.cboUserType.Margin = new System.Windows.Forms.Padding(4);
            this.cboUserType.Name = "cboUserType";
            this.cboUserType.Size = new System.Drawing.Size(188, 26);
            this.cboUserType.TabIndex = 7;
            this.cboUserType.SelectedIndexChanged += new System.EventHandler(this.cboUserType_SelectedIndexChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(557, 97);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(58, 18);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "Status :";
            // 
            // lblUserType
            // 
            this.lblUserType.AutoSize = true;
            this.lblUserType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUserType.Location = new System.Drawing.Point(72, 96);
            this.lblUserType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserType.Name = "lblUserType";
            this.lblUserType.Size = new System.Drawing.Size(84, 18);
            this.lblUserType.TabIndex = 6;
            this.lblUserType.Text = "User Type :";
            // 
            // lblLoginID
            // 
            this.lblLoginID.AutoSize = true;
            this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLoginID.Location = new System.Drawing.Point(71, 62);
            this.lblLoginID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoginID.Name = "lblLoginID";
            this.lblLoginID.Size = new System.Drawing.Size(85, 18);
            this.lblLoginID.TabIndex = 2;
            this.lblLoginID.Text = "Username :";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPassword.Location = new System.Drawing.Point(531, 62);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(83, 18);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password :";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPassword.Location = new System.Drawing.Point(649, 58);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(0);
            this.txtPassword.MaxLength = 30;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(183, 24);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            // 
            // txtLoginID
            // 
            this.txtLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtLoginID.Location = new System.Drawing.Point(187, 58);
            this.txtLoginID.Margin = new System.Windows.Forms.Padding(0);
            this.txtLoginID.MaxLength = 50;
            this.txtLoginID.Name = "txtLoginID";
            this.txtLoginID.Size = new System.Drawing.Size(188, 24);
            this.txtLoginID.TabIndex = 3;
            this.txtLoginID.TextChanged += new System.EventHandler(this.txtLoginID_TextChanged);
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtName.Location = new System.Drawing.Point(187, 23);
            this.txtName.Margin = new System.Windows.Forms.Padding(0);
            this.txtName.MaxLength = 256;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(645, 24);
            this.txtName.TabIndex = 1;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblName.Location = new System.Drawing.Point(100, 27);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(56, 18);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name :";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(432, 23);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(16, 621);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(857, 68);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(324, 23);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 28);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpAccessRights
            // 
            this.grpAccessRights.Controls.Add(this.cboViewReports);
            this.grpAccessRights.Controls.Add(this.cboManageSortingLabor);
            this.grpAccessRights.Controls.Add(this.cboCleanCartAssignment);
            this.grpAccessRights.Controls.Add(this.cboRewashDiscardsProperty);
            this.grpAccessRights.Controls.Add(this.cboManageLaundryItems);
            this.grpAccessRights.Controls.Add(this.cboManageUtilitiesAndSupplies);
            this.grpAccessRights.Controls.Add(this.cboManageCustomerUsers);
            this.grpAccessRights.Controls.Add(this.cboManageCustomers);
            this.grpAccessRights.Controls.Add(this.cboCartMaintenance);
            this.grpAccessRights.Controls.Add(this.cboManageInvoices);
            this.grpAccessRights.Controls.Add(this.cboCartManifest);
            this.grpAccessRights.Controls.Add(this.cboCleanOut);
            this.grpAccessRights.Controls.Add(this.cboSoiledIn);
            this.grpAccessRights.Controls.Add(this.cboInventory);
            this.grpAccessRights.Controls.Add(this.cboManageCarts);
            this.grpAccessRights.Controls.Add(this.lblViewReports);
            this.grpAccessRights.Controls.Add(this.lblManageSortingLabor);
            this.grpAccessRights.Controls.Add(this.lblManageInvoices);
            this.grpAccessRights.Controls.Add(this.lblRewashDiscardsProperty);
            this.grpAccessRights.Controls.Add(this.lblInventory);
            this.grpAccessRights.Controls.Add(this.lblCartMaintenance);
            this.grpAccessRights.Controls.Add(this.lblCleanCartAssignment);
            this.grpAccessRights.Controls.Add(this.lblManageCarts);
            this.grpAccessRights.Controls.Add(this.lblCartManifest);
            this.grpAccessRights.Controls.Add(this.lblCleanOut);
            this.grpAccessRights.Controls.Add(this.cboManageUsers);
            this.grpAccessRights.Controls.Add(this.lblSoiledIn);
            this.grpAccessRights.Controls.Add(this.lblManageLaundryItems);
            this.grpAccessRights.Controls.Add(this.lblManageCustomerUsers);
            this.grpAccessRights.Controls.Add(this.lblManageCustomers);
            this.grpAccessRights.Controls.Add(this.lblManageUtilitiesAndSupplies);
            this.grpAccessRights.Controls.Add(this.lblManageUsers);
            this.grpAccessRights.Location = new System.Drawing.Point(16, 305);
            this.grpAccessRights.Margin = new System.Windows.Forms.Padding(4);
            this.grpAccessRights.Name = "grpAccessRights";
            this.grpAccessRights.Padding = new System.Windows.Forms.Padding(4);
            this.grpAccessRights.Size = new System.Drawing.Size(857, 309);
            this.grpAccessRights.TabIndex = 1;
            this.grpAccessRights.TabStop = false;
            // 
            // cboViewReports
            // 
            this.cboViewReports.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboViewReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboViewReports.FormattingEnabled = true;
            this.cboViewReports.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboViewReports.Location = new System.Drawing.Point(628, 265);
            this.cboViewReports.Margin = new System.Windows.Forms.Padding(4);
            this.cboViewReports.Name = "cboViewReports";
            this.cboViewReports.Size = new System.Drawing.Size(204, 26);
            this.cboViewReports.TabIndex = 31;
            // 
            // cboManageSortingLabor
            // 
            this.cboManageSortingLabor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManageSortingLabor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManageSortingLabor.FormattingEnabled = true;
            this.cboManageSortingLabor.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboManageSortingLabor.Location = new System.Drawing.Point(628, 230);
            this.cboManageSortingLabor.Margin = new System.Windows.Forms.Padding(4);
            this.cboManageSortingLabor.Name = "cboManageSortingLabor";
            this.cboManageSortingLabor.Size = new System.Drawing.Size(204, 26);
            this.cboManageSortingLabor.TabIndex = 27;
            // 
            // cboCleanCartAssignment
            // 
            this.cboCleanCartAssignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCleanCartAssignment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCleanCartAssignment.FormattingEnabled = true;
            this.cboCleanCartAssignment.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboCleanCartAssignment.Location = new System.Drawing.Point(628, 197);
            this.cboCleanCartAssignment.Margin = new System.Windows.Forms.Padding(4);
            this.cboCleanCartAssignment.Name = "cboCleanCartAssignment";
            this.cboCleanCartAssignment.Size = new System.Drawing.Size(204, 26);
            this.cboCleanCartAssignment.TabIndex = 23;
            // 
            // cboRewashDiscardsProperty
            // 
            this.cboRewashDiscardsProperty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRewashDiscardsProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboRewashDiscardsProperty.FormattingEnabled = true;
            this.cboRewashDiscardsProperty.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboRewashDiscardsProperty.Location = new System.Drawing.Point(628, 161);
            this.cboRewashDiscardsProperty.Margin = new System.Windows.Forms.Padding(4);
            this.cboRewashDiscardsProperty.Name = "cboRewashDiscardsProperty";
            this.cboRewashDiscardsProperty.Size = new System.Drawing.Size(204, 26);
            this.cboRewashDiscardsProperty.TabIndex = 19;
            // 
            // cboManageLaundryItems
            // 
            this.cboManageLaundryItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManageLaundryItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManageLaundryItems.FormattingEnabled = true;
            this.cboManageLaundryItems.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboManageLaundryItems.Location = new System.Drawing.Point(628, 127);
            this.cboManageLaundryItems.Margin = new System.Windows.Forms.Padding(4);
            this.cboManageLaundryItems.Name = "cboManageLaundryItems";
            this.cboManageLaundryItems.Size = new System.Drawing.Size(204, 26);
            this.cboManageLaundryItems.TabIndex = 15;
            // 
            // cboManageUtilitiesAndSupplies
            // 
            this.cboManageUtilitiesAndSupplies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManageUtilitiesAndSupplies.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManageUtilitiesAndSupplies.FormattingEnabled = true;
            this.cboManageUtilitiesAndSupplies.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboManageUtilitiesAndSupplies.Location = new System.Drawing.Point(628, 92);
            this.cboManageUtilitiesAndSupplies.Margin = new System.Windows.Forms.Padding(4);
            this.cboManageUtilitiesAndSupplies.Name = "cboManageUtilitiesAndSupplies";
            this.cboManageUtilitiesAndSupplies.Size = new System.Drawing.Size(204, 26);
            this.cboManageUtilitiesAndSupplies.TabIndex = 11;
            // 
            // cboManageCustomerUsers
            // 
            this.cboManageCustomerUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManageCustomerUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManageCustomerUsers.FormattingEnabled = true;
            this.cboManageCustomerUsers.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboManageCustomerUsers.Location = new System.Drawing.Point(628, 58);
            this.cboManageCustomerUsers.Margin = new System.Windows.Forms.Padding(4);
            this.cboManageCustomerUsers.Name = "cboManageCustomerUsers";
            this.cboManageCustomerUsers.Size = new System.Drawing.Size(204, 26);
            this.cboManageCustomerUsers.TabIndex = 7;
            // 
            // cboManageCustomers
            // 
            this.cboManageCustomers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManageCustomers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManageCustomers.FormattingEnabled = true;
            this.cboManageCustomers.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboManageCustomers.Location = new System.Drawing.Point(628, 23);
            this.cboManageCustomers.Margin = new System.Windows.Forms.Padding(4);
            this.cboManageCustomers.Name = "cboManageCustomers";
            this.cboManageCustomers.Size = new System.Drawing.Size(204, 26);
            this.cboManageCustomers.TabIndex = 3;
            // 
            // cboCartMaintenance
            // 
            this.cboCartMaintenance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCartMaintenance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCartMaintenance.FormattingEnabled = true;
            this.cboCartMaintenance.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboCartMaintenance.Location = new System.Drawing.Point(171, 265);
            this.cboCartMaintenance.Margin = new System.Windows.Forms.Padding(4);
            this.cboCartMaintenance.Name = "cboCartMaintenance";
            this.cboCartMaintenance.Size = new System.Drawing.Size(204, 26);
            this.cboCartMaintenance.TabIndex = 29;
            // 
            // cboManageInvoices
            // 
            this.cboManageInvoices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManageInvoices.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManageInvoices.FormattingEnabled = true;
            this.cboManageInvoices.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboManageInvoices.Location = new System.Drawing.Point(171, 230);
            this.cboManageInvoices.Margin = new System.Windows.Forms.Padding(4);
            this.cboManageInvoices.Name = "cboManageInvoices";
            this.cboManageInvoices.Size = new System.Drawing.Size(204, 26);
            this.cboManageInvoices.TabIndex = 25;
            // 
            // cboCartManifest
            // 
            this.cboCartManifest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCartManifest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCartManifest.FormattingEnabled = true;
            this.cboCartManifest.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboCartManifest.Location = new System.Drawing.Point(171, 197);
            this.cboCartManifest.Margin = new System.Windows.Forms.Padding(4);
            this.cboCartManifest.Name = "cboCartManifest";
            this.cboCartManifest.Size = new System.Drawing.Size(204, 26);
            this.cboCartManifest.TabIndex = 21;
            // 
            // cboCleanOut
            // 
            this.cboCleanOut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCleanOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCleanOut.FormattingEnabled = true;
            this.cboCleanOut.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboCleanOut.Location = new System.Drawing.Point(171, 161);
            this.cboCleanOut.Margin = new System.Windows.Forms.Padding(4);
            this.cboCleanOut.Name = "cboCleanOut";
            this.cboCleanOut.Size = new System.Drawing.Size(204, 26);
            this.cboCleanOut.TabIndex = 17;
            // 
            // cboSoiledIn
            // 
            this.cboSoiledIn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoiledIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboSoiledIn.FormattingEnabled = true;
            this.cboSoiledIn.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboSoiledIn.Location = new System.Drawing.Point(171, 127);
            this.cboSoiledIn.Margin = new System.Windows.Forms.Padding(4);
            this.cboSoiledIn.Name = "cboSoiledIn";
            this.cboSoiledIn.Size = new System.Drawing.Size(204, 26);
            this.cboSoiledIn.TabIndex = 13;
            // 
            // cboInventory
            // 
            this.cboInventory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboInventory.FormattingEnabled = true;
            this.cboInventory.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboInventory.Location = new System.Drawing.Point(171, 92);
            this.cboInventory.Margin = new System.Windows.Forms.Padding(4);
            this.cboInventory.Name = "cboInventory";
            this.cboInventory.Size = new System.Drawing.Size(204, 26);
            this.cboInventory.TabIndex = 9;
            // 
            // cboManageCarts
            // 
            this.cboManageCarts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManageCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManageCarts.FormattingEnabled = true;
            this.cboManageCarts.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboManageCarts.Location = new System.Drawing.Point(171, 58);
            this.cboManageCarts.Margin = new System.Windows.Forms.Padding(4);
            this.cboManageCarts.Name = "cboManageCarts";
            this.cboManageCarts.Size = new System.Drawing.Size(204, 26);
            this.cboManageCarts.TabIndex = 5;
            // 
            // lblViewReports
            // 
            this.lblViewReports.AutoSize = true;
            this.lblViewReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblViewReports.Location = new System.Drawing.Point(507, 268);
            this.lblViewReports.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblViewReports.Name = "lblViewReports";
            this.lblViewReports.Size = new System.Drawing.Size(104, 18);
            this.lblViewReports.TabIndex = 30;
            this.lblViewReports.Text = "View Reports :";
            // 
            // lblManageSortingLabor
            // 
            this.lblManageSortingLabor.AutoSize = true;
            this.lblManageSortingLabor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManageSortingLabor.Location = new System.Drawing.Point(439, 234);
            this.lblManageSortingLabor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManageSortingLabor.Name = "lblManageSortingLabor";
            this.lblManageSortingLabor.Size = new System.Drawing.Size(162, 18);
            this.lblManageSortingLabor.TabIndex = 26;
            this.lblManageSortingLabor.Text = "Manage Sorting Labor :";
            // 
            // lblManageInvoices
            // 
            this.lblManageInvoices.AutoSize = true;
            this.lblManageInvoices.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManageInvoices.Location = new System.Drawing.Point(21, 234);
            this.lblManageInvoices.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManageInvoices.Name = "lblManageInvoices";
            this.lblManageInvoices.Size = new System.Drawing.Size(127, 18);
            this.lblManageInvoices.TabIndex = 24;
            this.lblManageInvoices.Text = "Manage Invoices :";
            // 
            // lblRewashDiscardsProperty
            // 
            this.lblRewashDiscardsProperty.AutoSize = true;
            this.lblRewashDiscardsProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRewashDiscardsProperty.Location = new System.Drawing.Point(408, 165);
            this.lblRewashDiscardsProperty.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRewashDiscardsProperty.Name = "lblRewashDiscardsProperty";
            this.lblRewashDiscardsProperty.Size = new System.Drawing.Size(195, 18);
            this.lblRewashDiscardsProperty.TabIndex = 18;
            this.lblRewashDiscardsProperty.Text = "Rewash-Discards-Property :";
            // 
            // lblInventory
            // 
            this.lblInventory.AutoSize = true;
            this.lblInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblInventory.Location = new System.Drawing.Point(81, 96);
            this.lblInventory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInventory.Name = "lblInventory";
            this.lblInventory.Size = new System.Drawing.Size(75, 18);
            this.lblInventory.TabIndex = 8;
            this.lblInventory.Text = "Inventory :";
            // 
            // lblCartMaintenance
            // 
            this.lblCartMaintenance.AutoSize = true;
            this.lblCartMaintenance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartMaintenance.Location = new System.Drawing.Point(16, 268);
            this.lblCartMaintenance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartMaintenance.Name = "lblCartMaintenance";
            this.lblCartMaintenance.Size = new System.Drawing.Size(132, 18);
            this.lblCartMaintenance.TabIndex = 28;
            this.lblCartMaintenance.Text = "Cart Maintenance :";
            // 
            // lblCleanCartAssignment
            // 
            this.lblCleanCartAssignment.AutoSize = true;
            this.lblCleanCartAssignment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCleanCartAssignment.Location = new System.Drawing.Point(437, 199);
            this.lblCleanCartAssignment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCleanCartAssignment.Name = "lblCleanCartAssignment";
            this.lblCleanCartAssignment.Size = new System.Drawing.Size(167, 18);
            this.lblCleanCartAssignment.TabIndex = 22;
            this.lblCleanCartAssignment.Text = "Clean Cart Assignment :";
            // 
            // lblManageCarts
            // 
            this.lblManageCarts.AutoSize = true;
            this.lblManageCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManageCarts.Location = new System.Drawing.Point(43, 62);
            this.lblManageCarts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManageCarts.Name = "lblManageCarts";
            this.lblManageCarts.Size = new System.Drawing.Size(109, 18);
            this.lblManageCarts.TabIndex = 4;
            this.lblManageCarts.Text = "Manage Carts :";
            // 
            // lblCartManifest
            // 
            this.lblCartManifest.AutoSize = true;
            this.lblCartManifest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartManifest.Location = new System.Drawing.Point(21, 199);
            this.lblCartManifest.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartManifest.Name = "lblCartManifest";
            this.lblCartManifest.Size = new System.Drawing.Size(128, 18);
            this.lblCartManifest.TabIndex = 20;
            this.lblCartManifest.Text = "Delivery Manifest :";
            // 
            // lblCleanOut
            // 
            this.lblCleanOut.AutoSize = true;
            this.lblCleanOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCleanOut.Location = new System.Drawing.Point(32, 165);
            this.lblCleanOut.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCleanOut.Name = "lblCleanOut";
            this.lblCleanOut.Size = new System.Drawing.Size(118, 18);
            this.lblCleanOut.TabIndex = 16;
            this.lblCleanOut.Text = "Outgoing Clean :";
            // 
            // cboManageUsers
            // 
            this.cboManageUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManageUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManageUsers.FormattingEnabled = true;
            this.cboManageUsers.Items.AddRange(new object[] {
            "No Access",
            "View",
            "Add & Edit",
            "Full Access"});
            this.cboManageUsers.Location = new System.Drawing.Point(171, 23);
            this.cboManageUsers.Margin = new System.Windows.Forms.Padding(4);
            this.cboManageUsers.Name = "cboManageUsers";
            this.cboManageUsers.Size = new System.Drawing.Size(204, 26);
            this.cboManageUsers.TabIndex = 1;
            // 
            // lblSoiledIn
            // 
            this.lblSoiledIn.AutoSize = true;
            this.lblSoiledIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSoiledIn.Location = new System.Drawing.Point(45, 130);
            this.lblSoiledIn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoiledIn.Name = "lblSoiledIn";
            this.lblSoiledIn.Size = new System.Drawing.Size(105, 18);
            this.lblSoiledIn.TabIndex = 12;
            this.lblSoiledIn.Text = "Incoming Soil :";
            // 
            // lblManageLaundryItems
            // 
            this.lblManageLaundryItems.AutoSize = true;
            this.lblManageLaundryItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManageLaundryItems.Location = new System.Drawing.Point(435, 130);
            this.lblManageLaundryItems.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManageLaundryItems.Name = "lblManageLaundryItems";
            this.lblManageLaundryItems.Size = new System.Drawing.Size(165, 18);
            this.lblManageLaundryItems.TabIndex = 14;
            this.lblManageLaundryItems.Text = "Manage Laundry Items :";
            // 
            // lblManageCustomerUsers
            // 
            this.lblManageCustomerUsers.AutoSize = true;
            this.lblManageCustomerUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManageCustomerUsers.Location = new System.Drawing.Point(420, 62);
            this.lblManageCustomerUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManageCustomerUsers.Name = "lblManageCustomerUsers";
            this.lblManageCustomerUsers.Size = new System.Drawing.Size(183, 18);
            this.lblManageCustomerUsers.TabIndex = 6;
            this.lblManageCustomerUsers.Text = "Manage Customer Users :";
            // 
            // lblManageCustomers
            // 
            this.lblManageCustomers.AutoSize = true;
            this.lblManageCustomers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManageCustomers.Location = new System.Drawing.Point(459, 27);
            this.lblManageCustomers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManageCustomers.Name = "lblManageCustomers";
            this.lblManageCustomers.Size = new System.Drawing.Size(147, 18);
            this.lblManageCustomers.TabIndex = 2;
            this.lblManageCustomers.Text = "Manage Customers :";
            // 
            // lblManageUtilitiesAndSupplies
            // 
            this.lblManageUtilitiesAndSupplies.AutoSize = true;
            this.lblManageUtilitiesAndSupplies.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManageUtilitiesAndSupplies.Location = new System.Drawing.Point(384, 96);
            this.lblManageUtilitiesAndSupplies.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManageUtilitiesAndSupplies.Name = "lblManageUtilitiesAndSupplies";
            this.lblManageUtilitiesAndSupplies.Size = new System.Drawing.Size(209, 18);
            this.lblManageUtilitiesAndSupplies.TabIndex = 10;
            this.lblManageUtilitiesAndSupplies.Text = "Manage Utilities And Supplies :";
            // 
            // lblManageUsers
            // 
            this.lblManageUsers.AutoSize = true;
            this.lblManageUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManageUsers.Location = new System.Drawing.Point(37, 27);
            this.lblManageUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManageUsers.Name = "lblManageUsers";
            this.lblManageUsers.Size = new System.Drawing.Size(113, 18);
            this.lblManageUsers.TabIndex = 0;
            this.lblManageUsers.Text = "Manage Users :";
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // UserCreateEditDeleteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(889, 703);
            this.Controls.Add(this.grpAccessRights);
            this.Controls.Add(this.grpUserDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserCreateEditDeleteForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Users";
            this.Load += new System.EventHandler(this.ManageUsersAMDForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UserCreateEditDeleteForm_KeyDown);
            this.grpUserDetails.ResumeLayout(false);
            this.grpUserDetails.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.grpAccessRights.ResumeLayout(false);
            this.grpAccessRights.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomLabel lblNotes;
        private System.Windows.Forms.GroupBox grpUserDetails;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomComboBox cboUserType;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomLabel lblUserType;
        private CustomControls.CustomLabel lblLoginID;
        private CustomControls.CustomLabel lblPassword;
        private CustomControls.CustomTextbox txtPassword;
        private CustomControls.CustomTextbox txtLoginID;
        private CustomControls.CustomTextbox txtName;
        private CustomControls.CustomLabel lblName;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpAccessRights;
        private CustomControls.CustomComboBox cboViewReports;
        private CustomControls.CustomComboBox cboManageSortingLabor;
        private CustomControls.CustomComboBox cboCleanCartAssignment;
        private CustomControls.CustomComboBox cboRewashDiscardsProperty;
        private CustomControls.CustomComboBox cboManageLaundryItems;
        private CustomControls.CustomComboBox cboManageUtilitiesAndSupplies;
        private CustomControls.CustomComboBox cboManageCustomerUsers;
        private CustomControls.CustomComboBox cboManageCustomers;
        private CustomControls.CustomComboBox cboCartMaintenance;
        private CustomControls.CustomComboBox cboManageInvoices;
        private CustomControls.CustomComboBox cboCartManifest;
        private CustomControls.CustomComboBox cboCleanOut;
        private CustomControls.CustomComboBox cboSoiledIn;
        private CustomControls.CustomComboBox cboInventory;
        private CustomControls.CustomComboBox cboManageCarts;
        private CustomControls.CustomLabel lblViewReports;
        private CustomControls.CustomLabel lblManageSortingLabor;
        private CustomControls.CustomLabel lblManageInvoices;
        private CustomControls.CustomLabel lblRewashDiscardsProperty;
        private CustomControls.CustomLabel lblInventory;
        private CustomControls.CustomLabel lblCartMaintenance;
        private CustomControls.CustomLabel lblCleanCartAssignment;
        private CustomControls.CustomLabel lblManageCarts;
        private CustomControls.CustomLabel lblCartManifest;
        private CustomControls.CustomLabel lblCleanOut;
        private CustomControls.CustomComboBox cboManageUsers;
        private CustomControls.CustomLabel lblSoiledIn;
        private CustomControls.CustomLabel lblManageLaundryItems;
        private CustomControls.CustomLabel lblManageCustomerUsers;
        private CustomControls.CustomLabel lblManageCustomers;
        private CustomControls.CustomLabel lblManageUtilitiesAndSupplies;
        private CustomControls.CustomLabel lblManageUsers;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel2;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel lblNotDriverNorWM;
        private CustomControls.CustomCheckBox chkNotDriverNorWM;
        private System.Windows.Forms.TextBox txtShortName;
        private System.Windows.Forms.Label lblShortName;
        private CustomControls.CustomTextbox txtUserEmail;
        private System.Windows.Forms.Label label1;
    }
}