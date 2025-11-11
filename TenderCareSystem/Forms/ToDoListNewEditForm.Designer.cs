namespace TenderCareSystem.Forms
{
    partial class ToDoListNewEditForm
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
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvEventsList = new CustomControls.CustomDataGridView(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.txtDescription = new CustomControls.CustomMultilineTextBox(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.cboAssignedTo = new CustomControls.CustomComboBox(this.components);
            this.btnCreateEvent = new CustomControls.CustomButton(this.components);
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
            this.btn_Ok = new CustomControls.CustomButton(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpTimeInitiated = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpTimeDue = new CustomControls.CustomDateTimePicker(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblEventsWarning = new CustomControls.CustomLabel(this.components);
            this.cboCostCentre = new CustomControls.CustomComboBox(this.components);
            this.cboRequestTakenBy = new CustomControls.CustomComboBox(this.components);
            this.cboRequestedBy = new CustomControls.CustomComboBox(this.components);
            this.chkBillable = new CustomControls.CustomCheckBox(this.components);
            this.cboConfirmedBy = new CustomControls.CustomComboBox(this.components);
            this.txtCSRNumber = new CustomControls.CustomTextbox(this.components);
            this.cboRequestType = new CustomControls.CustomComboBox(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.cboCSRPriority = new CustomControls.CustomComboBox(this.components);
            this.cboConfirmedToWhom = new CustomControls.CustomComboBox(this.components);
            this.lblEventsList = new CustomControls.CustomLabel(this.components);
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventsList)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(117, 365);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(15, 20);
            this.customLabel11.TabIndex = 38;
            this.customLabel11.Text = "*";
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel10.ForeColor = System.Drawing.Color.Red;
            this.customLabel10.Location = new System.Drawing.Point(117, 321);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(15, 20);
            this.customLabel10.TabIndex = 37;
            this.customLabel10.Text = "*";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(16, 372);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 13);
            this.label12.TabIndex = 36;
            this.label12.Text = "Assigned to :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(16, 321);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(45, 13);
            this.label11.TabIndex = 35;
            this.label11.Text = "Details :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvEventsList);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(6, 501);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(679, 164);
            this.groupBox2.TabIndex = 34;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Events:";
            // 
            // dgvEventsList
            // 
            this.dgvEventsList.AllowUserToAddRows = false;
            this.dgvEventsList.AllowUserToDeleteRows = false;
            this.dgvEventsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEventsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvEventsList.Location = new System.Drawing.Point(6, 19);
            this.dgvEventsList.Name = "dgvEventsList";
            this.dgvEventsList.ReadOnly = true;
            this.dgvEventsList.RowHeadersVisible = false;
            this.dgvEventsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEventsList.Size = new System.Drawing.Size(667, 139);
            this.dgvEventsList.TabIndex = 16;
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(117, 286);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(15, 20);
            this.customLabel9.TabIndex = 33;
            this.customLabel9.Text = "*";
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDescription.Location = new System.Drawing.Point(135, 316);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(541, 45);
            this.txtDescription.TabIndex = 12;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(401, 443);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 19;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // cboAssignedTo
            // 
            this.cboAssignedTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAssignedTo.FormattingEnabled = true;
            this.cboAssignedTo.Location = new System.Drawing.Point(135, 367);
            this.cboAssignedTo.Name = "cboAssignedTo";
            this.cboAssignedTo.Size = new System.Drawing.Size(541, 23);
            this.cboAssignedTo.TabIndex = 3;
            // 
            // btnCreateEvent
            // 
            this.btnCreateEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreateEvent.Location = new System.Drawing.Point(201, 443);
            this.btnCreateEvent.Name = "btnCreateEvent";
            this.btnCreateEvent.Size = new System.Drawing.Size(86, 23);
            this.btnCreateEvent.TabIndex = 15;
            this.btnCreateEvent.Text = "Create Event";
            this.btnCreateEvent.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(16, 408);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(44, 13);
            this.label10.TabIndex = 32;
            this.label10.Text = "Priority :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(16, 286);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 13);
            this.label9.TabIndex = 31;
            this.label9.Text = "Time Due :";
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel8.ForeColor = System.Drawing.Color.Red;
            this.customLabel8.Location = new System.Drawing.Point(117, 253);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(15, 20);
            this.customLabel8.TabIndex = 30;
            this.customLabel8.Text = "*";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(16, 253);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 13);
            this.label8.TabIndex = 29;
            this.label8.Text = "Time Initiated :";
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(117, 217);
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
            this.customLabel6.Location = new System.Drawing.Point(117, 181);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(15, 20);
            this.customLabel6.TabIndex = 27;
            this.customLabel6.Text = "*";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 217);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Request taken by :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 181);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 13);
            this.label6.TabIndex = 25;
            this.label6.Text = "Requested by :";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(117, 143);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 24;
            this.customLabel5.Text = "*";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 145);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 23;
            this.label5.Text = "Cost Center :";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(117, 109);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 22;
            this.customLabel4.Text = "*";
            // 
            // btn_Ok
            // 
            this.btn_Ok.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_Ok.Location = new System.Drawing.Point(308, 443);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(75, 23);
            this.btn_Ok.TabIndex = 20;
            this.btn_Ok.Text = "Save";
            this.btn_Ok.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 109);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "Customer :";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(117, 73);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 20;
            this.customLabel2.Text = "*";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 19;
            this.label3.Text = "CSR Type :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(502, 30);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 18;
            this.customLabel1.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(117, 37);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(15, 20);
            this.customLabel3.TabIndex = 17;
            this.customLabel3.Text = "*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(465, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "Status :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "CSR # :";
            // 
            // dtpTimeInitiated
            // 
            this.dtpTimeInitiated.CustomFormat = "MM/dd/yyyy HH:mm";
            this.dtpTimeInitiated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpTimeInitiated.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeInitiated.Location = new System.Drawing.Point(135, 253);
            this.dtpTimeInitiated.Name = "dtpTimeInitiated";
            this.dtpTimeInitiated.Size = new System.Drawing.Size(152, 21);
            this.dtpTimeInitiated.TabIndex = 10;
            // 
            // dtpTimeDue
            // 
            this.dtpTimeDue.CustomFormat = "MM/dd/yyyy HH:mm";
            this.dtpTimeDue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpTimeDue.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeDue.Location = new System.Drawing.Point(135, 286);
            this.dtpTimeDue.Name = "dtpTimeDue";
            this.dtpTimeDue.Size = new System.Drawing.Size(152, 21);
            this.dtpTimeDue.TabIndex = 11;
            // 
            // cboCustomer
            // 
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(135, 109);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(541, 23);
            this.cboCustomer.TabIndex = 0;
            // 
            // lblEventsWarning
            // 
            this.lblEventsWarning.AutoSize = true;
            this.lblEventsWarning.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEventsWarning.ForeColor = System.Drawing.Color.Green;
            this.lblEventsWarning.Location = new System.Drawing.Point(151, 476);
            this.lblEventsWarning.Name = "lblEventsWarning";
            this.lblEventsWarning.Size = new System.Drawing.Size(419, 20);
            this.lblEventsWarning.TabIndex = 14;
            this.lblEventsWarning.Text = "Events cannot be created until this CSR has been created";
            // 
            // cboCostCentre
            // 
            this.cboCostCentre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCostCentre.FormattingEnabled = true;
            this.cboCostCentre.Location = new System.Drawing.Point(135, 145);
            this.cboCostCentre.Name = "cboCostCentre";
            this.cboCostCentre.Size = new System.Drawing.Size(541, 23);
            this.cboCostCentre.TabIndex = 1;
            // 
            // cboRequestTakenBy
            // 
            this.cboRequestTakenBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboRequestTakenBy.FormattingEnabled = true;
            this.cboRequestTakenBy.Location = new System.Drawing.Point(135, 217);
            this.cboRequestTakenBy.Name = "cboRequestTakenBy";
            this.cboRequestTakenBy.Size = new System.Drawing.Size(541, 23);
            this.cboRequestTakenBy.TabIndex = 2;
            // 
            // cboRequestedBy
            // 
            this.cboRequestedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboRequestedBy.FormattingEnabled = true;
            this.cboRequestedBy.Location = new System.Drawing.Point(135, 181);
            this.cboRequestedBy.Name = "cboRequestedBy";
            this.cboRequestedBy.Size = new System.Drawing.Size(541, 23);
            this.cboRequestedBy.TabIndex = 4;
            // 
            // chkBillable
            // 
            this.chkBillable.AutoSize = true;
            this.chkBillable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkBillable.Location = new System.Drawing.Point(135, 408);
            this.chkBillable.Name = "chkBillable";
            this.chkBillable.Size = new System.Drawing.Size(206, 19);
            this.chkBillable.TabIndex = 13;
            this.chkBillable.Text = "THIS IS BILLABLE QUICK-TURN!";
            this.chkBillable.UseVisualStyleBackColor = true;
            // 
            // cboConfirmedBy
            // 
            this.cboConfirmedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboConfirmedBy.FormattingEnabled = true;
            this.cboConfirmedBy.Location = new System.Drawing.Point(451, 626);
            this.cboConfirmedBy.Name = "cboConfirmedBy";
            this.cboConfirmedBy.Size = new System.Drawing.Size(121, 23);
            this.cboConfirmedBy.TabIndex = 22;
            // 
            // txtCSRNumber
            // 
            this.txtCSRNumber.Enabled = false;
            this.txtCSRNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCSRNumber.Location = new System.Drawing.Point(135, 37);
            this.txtCSRNumber.Margin = new System.Windows.Forms.Padding(0);
            this.txtCSRNumber.Name = "txtCSRNumber";
            this.txtCSRNumber.Size = new System.Drawing.Size(321, 21);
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
            "Delivery/Pick-up not needed"});
            this.cboRequestType.Location = new System.Drawing.Point(135, 73);
            this.cboRequestType.Name = "cboRequestType";
            this.cboRequestType.Size = new System.Drawing.Size(541, 23);
            this.cboRequestType.TabIndex = 8;
            // 
            // cboStatus
            // 
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "--Select Status ---",
            "Open",
            "In Process",
            "Closed"});
            this.cboStatus.Location = new System.Drawing.Point(518, 37);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(158, 23);
            this.cboStatus.TabIndex = 9;
            // 
            // groupBox1
            // 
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
            this.groupBox1.Location = new System.Drawing.Point(12, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(691, 670);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // cboCSRPriority
            // 
            this.cboCSRPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCSRPriority.FormattingEnabled = true;
            this.cboCSRPriority.Location = new System.Drawing.Point(314, 618);
            this.cboCSRPriority.Name = "cboCSRPriority";
            this.cboCSRPriority.Size = new System.Drawing.Size(121, 23);
            this.cboCSRPriority.TabIndex = 25;
            // 
            // cboConfirmedToWhom
            // 
            this.cboConfirmedToWhom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboConfirmedToWhom.FormattingEnabled = true;
            this.cboConfirmedToWhom.Location = new System.Drawing.Point(230, 600);
            this.cboConfirmedToWhom.Name = "cboConfirmedToWhom";
            this.cboConfirmedToWhom.Size = new System.Drawing.Size(121, 23);
            this.cboConfirmedToWhom.TabIndex = 23;
            // 
            // lblEventsList
            // 
            this.lblEventsList.AutoSize = true;
            this.lblEventsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEventsList.Location = new System.Drawing.Point(487, 597);
            this.lblEventsList.Name = "lblEventsList";
            this.lblEventsList.Size = new System.Drawing.Size(85, 15);
            this.lblEventsList.TabIndex = 24;
            this.lblEventsList.Text = "customLabel1";
            // 
            // ToDoListNewEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(715, 676);
            this.Controls.Add(this.cboConfirmedBy);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cboCSRPriority);
            this.Controls.Add(this.cboConfirmedToWhom);
            this.Controls.Add(this.lblEventsList);
            this.Name = "ToDoListNewEditForm";
            this.Text = "To Do\'s Edit";
            this.Load += new System.EventHandler(this.ToDoListNewEditForm_Load);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventsList)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomLabel customLabel11;
        private CustomControls.CustomLabel customLabel10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomDataGridView dgvEventsList;
        private CustomControls.CustomLabel customLabel9;
        private CustomControls.CustomMultilineTextBox txtDescription;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomComboBox cboAssignedTo;
        private CustomControls.CustomButton btnCreateEvent;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private CustomControls.CustomLabel customLabel8;
        private System.Windows.Forms.Label label8;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private CustomControls.CustomLabel customLabel5;
        private System.Windows.Forms.Label label5;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomButton btn_Ok;
        private System.Windows.Forms.Label label4;
        private CustomControls.CustomLabel customLabel2;
        private System.Windows.Forms.Label label3;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private CustomControls.CustomDateTimePicker dtpTimeInitiated;
        private CustomControls.CustomDateTimePicker dtpTimeDue;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblEventsWarning;
        private CustomControls.CustomComboBox cboCostCentre;
        private CustomControls.CustomComboBox cboRequestTakenBy;
        private CustomControls.CustomComboBox cboRequestedBy;
        private CustomControls.CustomCheckBox chkBillable;
        private CustomControls.CustomComboBox cboConfirmedBy;
        private CustomControls.CustomTextbox txtCSRNumber;
        private CustomControls.CustomComboBox cboRequestType;
        private CustomControls.CustomComboBox cboStatus;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomComboBox cboCSRPriority;
        private CustomControls.CustomComboBox cboConfirmedToWhom;
        private CustomControls.CustomLabel lblEventsList;
    }
}