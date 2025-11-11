namespace TenderCareSystem.Forms
{
    partial class CustomerServiceRequestEdit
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
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.cboCostCentre = new CustomControls.CustomComboBox(this.components);
            this.cboRequestTakenBy = new CustomControls.CustomComboBox(this.components);
            this.cboAssignedTo = new CustomControls.CustomComboBox(this.components);
            this.cboRequestedBy = new CustomControls.CustomComboBox(this.components);
            this.cboConfirmedBy = new CustomControls.CustomComboBox(this.components);
            this.cboConfirmedToWhom = new CustomControls.CustomComboBox(this.components);
            this.txtCSRNumber = new CustomControls.CustomTextbox(this.components);
            this.cboRequestType = new CustomControls.CustomComboBox(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.dtpTimeInitiated = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpTimeDue = new CustomControls.CustomDateTimePicker(this.components);
            this.txtDescription = new CustomControls.CustomMultilineTextBox(this.components);
            this.chkBillable = new CustomControls.CustomCheckBox(this.components);
            this.lblEventsWarning = new CustomControls.CustomLabel(this.components);
            this.btnCreateEvent = new CustomControls.CustomButton(this.components);
            this.dgvEventsList = new CustomControls.CustomDataGridView(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblEventsList = new CustomControls.CustomLabel(this.components);
            this.cboCSRPriority = new CustomControls.CustomComboBox(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btn_Ok = new CustomControls.CustomButton(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.customLabel12 = new CustomControls.CustomLabel(this.components);
            this.label13 = new System.Windows.Forms.Label();
            this.txtMailSubject = new CustomControls.CustomTextbox(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.label8 = new System.Windows.Forms.Label();
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.label5 = new System.Windows.Forms.Label();
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cboTimeInitiatedTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboTimeInitiatedTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboTimeDueTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboTimeDueTimeHrs = new CustomControls.CustomComboBox(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventsList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(180, 134);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(720, 26);
            this.cboCustomer.TabIndex = 0;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // cboCostCentre
            // 
            this.cboCostCentre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCostCentre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCostCentre.FormattingEnabled = true;
            this.cboCostCentre.Location = new System.Drawing.Point(180, 178);
            this.cboCostCentre.Margin = new System.Windows.Forms.Padding(4);
            this.cboCostCentre.Name = "cboCostCentre";
            this.cboCostCentre.Size = new System.Drawing.Size(720, 26);
            this.cboCostCentre.TabIndex = 1;
            this.cboCostCentre.SelectedIndexChanged += new System.EventHandler(this.cboCostCentre_SelectedIndexChanged);
            this.cboCostCentre.SelectionChangeCommitted += new System.EventHandler(this.cboCostCentre_SelectionChangeCommitted);
            // 
            // cboRequestTakenBy
            // 
            this.cboRequestTakenBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRequestTakenBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboRequestTakenBy.FormattingEnabled = true;
            this.cboRequestTakenBy.Location = new System.Drawing.Point(180, 267);
            this.cboRequestTakenBy.Margin = new System.Windows.Forms.Padding(4);
            this.cboRequestTakenBy.Name = "cboRequestTakenBy";
            this.cboRequestTakenBy.Size = new System.Drawing.Size(720, 26);
            this.cboRequestTakenBy.TabIndex = 2;
            // 
            // cboAssignedTo
            // 
            this.cboAssignedTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssignedTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAssignedTo.FormattingEnabled = true;
            this.cboAssignedTo.Location = new System.Drawing.Point(180, 452);
            this.cboAssignedTo.Margin = new System.Windows.Forms.Padding(4);
            this.cboAssignedTo.Name = "cboAssignedTo";
            this.cboAssignedTo.Size = new System.Drawing.Size(720, 26);
            this.cboAssignedTo.TabIndex = 3;
            // 
            // cboRequestedBy
            // 
            this.cboRequestedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRequestedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboRequestedBy.FormattingEnabled = true;
            this.cboRequestedBy.Location = new System.Drawing.Point(180, 223);
            this.cboRequestedBy.Margin = new System.Windows.Forms.Padding(4);
            this.cboRequestedBy.Name = "cboRequestedBy";
            this.cboRequestedBy.Size = new System.Drawing.Size(720, 26);
            this.cboRequestedBy.TabIndex = 4;
            // 
            // cboConfirmedBy
            // 
            this.cboConfirmedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboConfirmedBy.FormattingEnabled = true;
            this.cboConfirmedBy.Location = new System.Drawing.Point(601, 772);
            this.cboConfirmedBy.Margin = new System.Windows.Forms.Padding(4);
            this.cboConfirmedBy.Name = "cboConfirmedBy";
            this.cboConfirmedBy.Size = new System.Drawing.Size(160, 26);
            this.cboConfirmedBy.TabIndex = 5;
            this.cboConfirmedBy.Visible = false;
            // 
            // cboConfirmedToWhom
            // 
            this.cboConfirmedToWhom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboConfirmedToWhom.FormattingEnabled = true;
            this.cboConfirmedToWhom.Location = new System.Drawing.Point(307, 740);
            this.cboConfirmedToWhom.Margin = new System.Windows.Forms.Padding(4);
            this.cboConfirmedToWhom.Name = "cboConfirmedToWhom";
            this.cboConfirmedToWhom.Size = new System.Drawing.Size(160, 26);
            this.cboConfirmedToWhom.TabIndex = 6;
            this.cboConfirmedToWhom.Visible = false;
            // 
            // txtCSRNumber
            // 
            this.txtCSRNumber.Enabled = false;
            this.txtCSRNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCSRNumber.Location = new System.Drawing.Point(180, 46);
            this.txtCSRNumber.Margin = new System.Windows.Forms.Padding(0);
            this.txtCSRNumber.Name = "txtCSRNumber";
            this.txtCSRNumber.Size = new System.Drawing.Size(427, 24);
            this.txtCSRNumber.TabIndex = 7;
            // 
            // cboRequestType
            // 
            this.cboRequestType.AutoCompleteCustomSource.AddRange(new string[] {
            "--Select Request Type--",
            "Deliver empty carts",
            "Pick up empty carts",
            "Pick up additional loaded carts",
            "Requesting an early delivery",
            "A guest is missing an item",
            "Our delivery is missing an item",
            "We received linen belonging to another hotel",
            "Other",
            ""});
            this.cboRequestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRequestType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboRequestType.FormattingEnabled = true;
            this.cboRequestType.Items.AddRange(new object[] {
            "--Select Request Type--",
            "Deliver empty carts",
            "Pick up empty carts",
            "Pick up additional loaded carts",
            "Requesting an early delivery",
            "A guest is missing an item",
            "Our delivery is missing an item",
            "We received linen belonging to another hotel",
            "Other",
            "Quality Concern",
            "Delivery/Pick-up not needed",
            "Inventory request"});
            this.cboRequestType.Location = new System.Drawing.Point(180, 90);
            this.cboRequestType.Margin = new System.Windows.Forms.Padding(4);
            this.cboRequestType.Name = "cboRequestType";
            this.cboRequestType.Size = new System.Drawing.Size(720, 26);
            this.cboRequestType.TabIndex = 8;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "--Select Status ---",
            "Open",
            "In Process",
            "Closed"});
            this.cboStatus.Location = new System.Drawing.Point(691, 46);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(209, 26);
            this.cboStatus.TabIndex = 9;
            // 
            // dtpTimeInitiated
            // 
            this.dtpTimeInitiated.CustomFormat = "MM/dd/yyyy";
            this.dtpTimeInitiated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpTimeInitiated.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeInitiated.Location = new System.Drawing.Point(180, 308);
            this.dtpTimeInitiated.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTimeInitiated.Name = "dtpTimeInitiated";
            this.dtpTimeInitiated.Size = new System.Drawing.Size(122, 24);
            this.dtpTimeInitiated.TabIndex = 10;
            // 
            // dtpTimeDue
            // 
            this.dtpTimeDue.CustomFormat = "MM/dd/yyyy";
            this.dtpTimeDue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpTimeDue.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeDue.Location = new System.Drawing.Point(180, 350);
            this.dtpTimeDue.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTimeDue.Name = "dtpTimeDue";
            this.dtpTimeDue.Size = new System.Drawing.Size(122, 24);
            this.dtpTimeDue.TabIndex = 11;
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDescription.Location = new System.Drawing.Point(180, 389);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(4);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(720, 54);
            this.txtDescription.TabIndex = 12;
            // 
            // chkBillable
            // 
            this.chkBillable.AutoSize = true;
            this.chkBillable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkBillable.Location = new System.Drawing.Point(180, 495);
            this.chkBillable.Margin = new System.Windows.Forms.Padding(4);
            this.chkBillable.Name = "chkBillable";
            this.chkBillable.Size = new System.Drawing.Size(251, 22);
            this.chkBillable.TabIndex = 13;
            this.chkBillable.Text = "THIS IS BILLABLE QUICK-TURN!";
            this.chkBillable.UseVisualStyleBackColor = true;
            this.chkBillable.CheckedChanged += new System.EventHandler(this.chkBillable_CheckedChanged);
            // 
            // lblEventsWarning
            // 
            this.lblEventsWarning.AutoSize = true;
            this.lblEventsWarning.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEventsWarning.ForeColor = System.Drawing.Color.Green;
            this.lblEventsWarning.Location = new System.Drawing.Point(201, 607);
            this.lblEventsWarning.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEventsWarning.Name = "lblEventsWarning";
            this.lblEventsWarning.Size = new System.Drawing.Size(528, 25);
            this.lblEventsWarning.TabIndex = 14;
            this.lblEventsWarning.Text = "Activities cannot be created until this CSR has been created";
            // 
            // btnCreateEvent
            // 
            this.btnCreateEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreateEvent.Location = new System.Drawing.Point(246, 566);
            this.btnCreateEvent.Margin = new System.Windows.Forms.Padding(4);
            this.btnCreateEvent.Name = "btnCreateEvent";
            this.btnCreateEvent.Size = new System.Drawing.Size(135, 28);
            this.btnCreateEvent.TabIndex = 15;
            this.btnCreateEvent.Text = "Create Activity";
            this.btnCreateEvent.UseVisualStyleBackColor = true;
            this.btnCreateEvent.Click += new System.EventHandler(this.btnCreateEvent_Click);
            // 
            // dgvEventsList
            // 
            this.dgvEventsList.AllowUserToAddRows = false;
            this.dgvEventsList.AllowUserToDeleteRows = false;
            this.dgvEventsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEventsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvEventsList.Location = new System.Drawing.Point(8, 23);
            this.dgvEventsList.Margin = new System.Windows.Forms.Padding(4);
            this.dgvEventsList.Name = "dgvEventsList";
            this.dgvEventsList.ReadOnly = true;
            this.dgvEventsList.RowHeadersVisible = false;
            this.dgvEventsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEventsList.Size = new System.Drawing.Size(889, 171);
            this.dgvEventsList.TabIndex = 16;
            this.dgvEventsList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEventsList_CellDoubleClick);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // lblEventsList
            // 
            this.lblEventsList.AutoSize = true;
            this.lblEventsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEventsList.Location = new System.Drawing.Point(649, 736);
            this.lblEventsList.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEventsList.Name = "lblEventsList";
            this.lblEventsList.Size = new System.Drawing.Size(101, 18);
            this.lblEventsList.TabIndex = 17;
            this.lblEventsList.Text = "customLabel1";
            this.lblEventsList.Visible = false;
            // 
            // cboCSRPriority
            // 
            this.cboCSRPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCSRPriority.FormattingEnabled = true;
            this.cboCSRPriority.Location = new System.Drawing.Point(419, 762);
            this.cboCSRPriority.Margin = new System.Windows.Forms.Padding(4);
            this.cboCSRPriority.Name = "cboCSRPriority";
            this.cboCSRPriority.Size = new System.Drawing.Size(160, 26);
            this.cboCSRPriority.TabIndex = 18;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(535, 566);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 19;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btn_Ok
            // 
            this.btn_Ok.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_Ok.Location = new System.Drawing.Point(411, 566);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(100, 28);
            this.btn_Ok.TabIndex = 20;
            this.btn_Ok.Text = "Save";
            this.btn_Ok.UseVisualStyleBackColor = true;
            this.btn_Ok.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboTimeDueTimeMins);
            this.groupBox1.Controls.Add(this.cboTimeDueTimeHrs);
            this.groupBox1.Controls.Add(this.cboTimeInitiatedTimeMins);
            this.groupBox1.Controls.Add(this.cboTimeInitiatedTimeHrs);
            this.groupBox1.Controls.Add(this.customLabel12);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtMailSubject);
            this.groupBox1.Controls.Add(this.customLabel11);
            this.groupBox1.Controls.Add(this.customLabel10);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.customLabel9);
            this.groupBox1.Controls.Add(this.txtDescription);
            this.groupBox1.Controls.Add(this.btnCancel);
            this.groupBox1.Controls.Add(this.cboAssignedTo);
            this.groupBox1.Controls.Add(this.btnCreateEvent);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.customLabel8);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.customLabel7);
            this.groupBox1.Controls.Add(this.customLabel6);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.customLabel5);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.customLabel4);
            this.groupBox1.Controls.Add(this.btn_Ok);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.customLabel2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.customLabel1);
            this.groupBox1.Controls.Add(this.customLabel3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dtpTimeInitiated);
            this.groupBox1.Controls.Add(this.dtpTimeDue);
            this.groupBox1.Controls.Add(this.txtCSRNumber);
            this.groupBox1.Controls.Add(this.cboCustomer);
            this.groupBox1.Controls.Add(this.lblEventsWarning);
            this.groupBox1.Controls.Add(this.cboCostCentre);
            this.groupBox1.Controls.Add(this.cboRequestTakenBy);
            this.groupBox1.Controls.Add(this.cboRequestedBy);
            this.groupBox1.Controls.Add(this.chkBillable);
            this.groupBox1.Controls.Add(this.cboRequestType);
            this.groupBox1.Controls.Add(this.cboStatus);
            this.groupBox1.Location = new System.Drawing.Point(16, 5);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(921, 856);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // customLabel12
            // 
            this.customLabel12.AutoSize = true;
            this.customLabel12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel12.ForeColor = System.Drawing.Color.Red;
            this.customLabel12.Location = new System.Drawing.Point(156, 532);
            this.customLabel12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel12.Name = "customLabel12";
            this.customLabel12.Size = new System.Drawing.Size(20, 25);
            this.customLabel12.TabIndex = 41;
            this.customLabel12.Text = "*";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(21, 532);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(92, 17);
            this.label13.TabIndex = 40;
            this.label13.Text = "Mail Subject :";
            // 
            // txtMailSubject
            // 
            this.txtMailSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMailSubject.Location = new System.Drawing.Point(180, 532);
            this.txtMailSubject.Margin = new System.Windows.Forms.Padding(0);
            this.txtMailSubject.MaxLength = 100;
            this.txtMailSubject.Name = "txtMailSubject";
            this.txtMailSubject.Size = new System.Drawing.Size(427, 24);
            this.txtMailSubject.TabIndex = 39;
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(156, 449);
            this.customLabel11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(20, 25);
            this.customLabel11.TabIndex = 38;
            this.customLabel11.Text = "*";
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel10.ForeColor = System.Drawing.Color.Red;
            this.customLabel10.Location = new System.Drawing.Point(156, 395);
            this.customLabel10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(20, 25);
            this.customLabel10.TabIndex = 37;
            this.customLabel10.Text = "*";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(21, 458);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(90, 17);
            this.label12.TabIndex = 36;
            this.label12.Text = "Assigned to :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(21, 395);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(59, 17);
            this.label11.TabIndex = 35;
            this.label11.Text = "Details :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvEventsList);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(8, 637);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(905, 202);
            this.groupBox2.TabIndex = 34;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Activities:";
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(156, 352);
            this.customLabel9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(20, 25);
            this.customLabel9.TabIndex = 33;
            this.customLabel9.Text = "*";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(21, 495);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(60, 17);
            this.label10.TabIndex = 32;
            this.label10.Text = "Priority :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(21, 352);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(77, 17);
            this.label9.TabIndex = 31;
            this.label9.Text = "Time Due :";
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel8.ForeColor = System.Drawing.Color.Red;
            this.customLabel8.Location = new System.Drawing.Point(156, 311);
            this.customLabel8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(20, 25);
            this.customLabel8.TabIndex = 30;
            this.customLabel8.Text = "*";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(21, 311);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 17);
            this.label8.TabIndex = 29;
            this.label8.Text = "Time Initiated :";
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(156, 267);
            this.customLabel7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(20, 25);
            this.customLabel7.TabIndex = 28;
            this.customLabel7.Text = "*";
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel6.ForeColor = System.Drawing.Color.Red;
            this.customLabel6.Location = new System.Drawing.Point(156, 223);
            this.customLabel6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(20, 25);
            this.customLabel6.TabIndex = 27;
            this.customLabel6.Text = "*";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(21, 267);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 17);
            this.label7.TabIndex = 26;
            this.label7.Text = "Request taken by :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(21, 223);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 17);
            this.label6.TabIndex = 25;
            this.label6.Text = "Requested by :";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(156, 176);
            this.customLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(20, 25);
            this.customLabel5.TabIndex = 24;
            this.customLabel5.Text = "*";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(21, 178);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 17);
            this.label5.TabIndex = 23;
            this.label5.Text = "Cost Center :";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(156, 134);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(20, 25);
            this.customLabel4.TabIndex = 22;
            this.customLabel4.Text = "*";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 134);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 17);
            this.label4.TabIndex = 21;
            this.label4.Text = "Customer :";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(156, 90);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(20, 25);
            this.customLabel2.TabIndex = 20;
            this.customLabel2.Text = "*";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 90);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 17);
            this.label3.TabIndex = 19;
            this.label3.Text = "CSR Type :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(669, 47);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(20, 25);
            this.customLabel1.TabIndex = 18;
            this.customLabel1.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(156, 46);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(20, 25);
            this.customLabel3.TabIndex = 17;
            this.customLabel3.Text = "*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(620, 46);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 17);
            this.label2.TabIndex = 16;
            this.label2.Text = "Status :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 46);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 17);
            this.label1.TabIndex = 15;
            this.label1.Text = "CSR # :";
            // 
            // cboTimeInitiatedTimeMins
            // 
            this.cboTimeInitiatedTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeInitiatedTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTimeInitiatedTimeMins.FormattingEnabled = true;
            this.cboTimeInitiatedTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboTimeInitiatedTimeMins.Location = new System.Drawing.Point(371, 308);
            this.cboTimeInitiatedTimeMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboTimeInitiatedTimeMins.Name = "cboTimeInitiatedTimeMins";
            this.cboTimeInitiatedTimeMins.Size = new System.Drawing.Size(56, 26);
            this.cboTimeInitiatedTimeMins.TabIndex = 43;
            // 
            // cboTimeInitiatedTimeHrs
            // 
            this.cboTimeInitiatedTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeInitiatedTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTimeInitiatedTimeHrs.FormattingEnabled = true;
            this.cboTimeInitiatedTimeHrs.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.cboTimeInitiatedTimeHrs.Location = new System.Drawing.Point(310, 308);
            this.cboTimeInitiatedTimeHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboTimeInitiatedTimeHrs.Name = "cboTimeInitiatedTimeHrs";
            this.cboTimeInitiatedTimeHrs.Size = new System.Drawing.Size(56, 26);
            this.cboTimeInitiatedTimeHrs.TabIndex = 42;
            // 
            // cboTimeDueTimeMins
            // 
            this.cboTimeDueTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeDueTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTimeDueTimeMins.FormattingEnabled = true;
            this.cboTimeDueTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboTimeDueTimeMins.Location = new System.Drawing.Point(371, 350);
            this.cboTimeDueTimeMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboTimeDueTimeMins.Name = "cboTimeDueTimeMins";
            this.cboTimeDueTimeMins.Size = new System.Drawing.Size(56, 26);
            this.cboTimeDueTimeMins.TabIndex = 45;
            // 
            // cboTimeDueTimeHrs
            // 
            this.cboTimeDueTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeDueTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTimeDueTimeHrs.FormattingEnabled = true;
            this.cboTimeDueTimeHrs.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.cboTimeDueTimeHrs.Location = new System.Drawing.Point(310, 350);
            this.cboTimeDueTimeHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboTimeDueTimeHrs.Name = "cboTimeDueTimeHrs";
            this.cboTimeDueTimeHrs.Size = new System.Drawing.Size(56, 26);
            this.cboTimeDueTimeHrs.TabIndex = 44;
            // 
            // CustomerServiceRequestEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 865);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cboCSRPriority);
            this.Controls.Add(this.cboConfirmedBy);
            this.Controls.Add(this.cboConfirmedToWhom);
            this.Controls.Add(this.lblEventsList);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CustomerServiceRequestEdit";
            this.Text = "Customer Service Request Edit";
            this.Load += new System.EventHandler(this.CustomerServiceRequestEdit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventsList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomComboBox cboCostCentre;
        private CustomControls.CustomComboBox cboRequestTakenBy;
        private CustomControls.CustomComboBox cboAssignedTo;
        private CustomControls.CustomComboBox cboRequestedBy;
        private CustomControls.CustomComboBox cboConfirmedBy;
        private CustomControls.CustomComboBox cboConfirmedToWhom;
        private CustomControls.CustomTextbox txtCSRNumber;
        private CustomControls.CustomComboBox cboRequestType;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomDateTimePicker dtpTimeInitiated;
        private CustomControls.CustomDateTimePicker dtpTimeDue;
        private CustomControls.CustomMultilineTextBox txtDescription;
        private CustomControls.CustomCheckBox chkBillable;
        private CustomControls.CustomLabel lblEventsWarning;
        private CustomControls.CustomButton btnCreateEvent;
        private CustomControls.CustomDataGridView dgvEventsList;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel lblEventsList;
        private CustomControls.CustomComboBox cboCSRPriority;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btn_Ok;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private CustomControls.CustomLabel customLabel4;
        private System.Windows.Forms.Label label5;
        private CustomControls.CustomLabel customLabel5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel6;
        private System.Windows.Forms.Label label8;
        private CustomControls.CustomLabel customLabel8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private CustomControls.CustomLabel customLabel9;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private CustomControls.CustomLabel customLabel11;
        private CustomControls.CustomLabel customLabel10;
        private CustomControls.CustomLabel customLabel12;
        private System.Windows.Forms.Label label13;
        private CustomControls.CustomTextbox txtMailSubject;
        private CustomControls.CustomComboBox cboTimeInitiatedTimeMins;
        private CustomControls.CustomComboBox cboTimeInitiatedTimeHrs;
        private CustomControls.CustomComboBox cboTimeDueTimeMins;
        private CustomControls.CustomComboBox cboTimeDueTimeHrs;
    }
}