namespace TenderCareSystem.Forms
{
    partial class TrackedItemsEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrackedItemsEditor));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.panel6 = new System.Windows.Forms.Panel();
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.txtOutofServiceDateHide = new CustomControls.CustomTextbox(this.components);
            this.dtpServiceInDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblServiceInDate = new CustomControls.CustomLabel(this.components);
            this.chkOutofService = new CustomControls.CustomCheckBox(this.components);
            this.cmbStatus = new CustomControls.CustomComboBox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.dtpOutofServiceDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblOutOfServiceDate = new CustomControls.CustomLabel(this.components);
            this.cmbLinenItems = new CustomControls.CustomComboBox(this.components);
            this.cmbLinenType = new CustomControls.CustomComboBox(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnSave = new CustomControls.CustomButton(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.txtItemBarcode = new CustomControls.CustomTextbox(this.components);
            this.btnSelectCustomerDivision = new CustomControls.CustomButton(this.components);
            this.btnSelectCustomer = new CustomControls.CustomButton(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.lblType = new CustomControls.CustomLabel(this.components);
            this.lblItemcode = new CustomControls.CustomLabel(this.components);
            this.lblLinenItem = new CustomControls.CustomLabel(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.panel5 = new System.Windows.Forms.Panel();
            this.dgvItemEditor = new CustomControls.CustomDataGridView(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTitle = new CustomControls.CustomLabel(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemEditor)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1124, 630);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightGray;
            this.panel4.Controls.Add(this.lblRowsOutOf);
            this.panel4.Controls.Add(this.panel6);
            this.panel4.Controls.Add(this.panel5);
            this.panel4.Location = new System.Drawing.Point(5, 41);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1113, 556);
            this.panel4.TabIndex = 2;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(936, 241);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(150, 15);
            this.lblRowsOutOf.TabIndex = 1;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRowsOutOf.Visible = false;
            // 
            // panel6
            // 
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.btnEdit);
            this.panel6.Controls.Add(this.txtOutofServiceDateHide);
            this.panel6.Controls.Add(this.dtpServiceInDate);
            this.panel6.Controls.Add(this.lblServiceInDate);
            this.panel6.Controls.Add(this.chkOutofService);
            this.panel6.Controls.Add(this.cmbStatus);
            this.panel6.Controls.Add(this.lblStatus);
            this.panel6.Controls.Add(this.dtpOutofServiceDate);
            this.panel6.Controls.Add(this.lblOutOfServiceDate);
            this.panel6.Controls.Add(this.cmbLinenItems);
            this.panel6.Controls.Add(this.cmbLinenType);
            this.panel6.Controls.Add(this.btnCancel);
            this.panel6.Controls.Add(this.btnClose);
            this.panel6.Controls.Add(this.btnSave);
            this.panel6.Controls.Add(this.customLabel4);
            this.panel6.Controls.Add(this.customLabel3);
            this.panel6.Controls.Add(this.customLabel2);
            this.panel6.Controls.Add(this.customLabel5);
            this.panel6.Controls.Add(this.txtItemBarcode);
            this.panel6.Controls.Add(this.btnSelectCustomerDivision);
            this.panel6.Controls.Add(this.btnSelectCustomer);
            this.panel6.Controls.Add(this.lblDivision);
            this.panel6.Controls.Add(this.lblType);
            this.panel6.Controls.Add(this.lblItemcode);
            this.panel6.Controls.Add(this.lblLinenItem);
            this.panel6.Controls.Add(this.lblCustomerName);
            this.panel6.Location = new System.Drawing.Point(3, 3);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1105, 236);
            this.panel6.TabIndex = 0;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.DarkOrange;
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnEdit.Location = new System.Drawing.Point(126, 133);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(108, 69);
            this.btnEdit.TabIndex = 91;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // txtOutofServiceDateHide
            // 
            this.txtOutofServiceDateHide.Enabled = false;
            this.txtOutofServiceDateHide.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtOutofServiceDateHide.Location = new System.Drawing.Point(866, 16);
            this.txtOutofServiceDateHide.Margin = new System.Windows.Forms.Padding(0);
            this.txtOutofServiceDateHide.Name = "txtOutofServiceDateHide";
            this.txtOutofServiceDateHide.ReadOnly = true;
            this.txtOutofServiceDateHide.Size = new System.Drawing.Size(97, 21);
            this.txtOutofServiceDateHide.TabIndex = 90;
            // 
            // dtpServiceInDate
            // 
            this.dtpServiceInDate.CustomFormat = "MM/dd/yyyy";
            this.dtpServiceInDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpServiceInDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpServiceInDate.Location = new System.Drawing.Point(422, 72);
            this.dtpServiceInDate.MinimumSize = new System.Drawing.Size(20, 20);
            this.dtpServiceInDate.Name = "dtpServiceInDate";
            this.dtpServiceInDate.Size = new System.Drawing.Size(92, 21);
            this.dtpServiceInDate.TabIndex = 89;
            this.dtpServiceInDate.Value = new System.DateTime(2014, 4, 28, 0, 0, 0, 0);
            // 
            // lblServiceInDate
            // 
            this.lblServiceInDate.AutoSize = true;
            this.lblServiceInDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblServiceInDate.Location = new System.Drawing.Point(333, 71);
            this.lblServiceInDate.Name = "lblServiceInDate";
            this.lblServiceInDate.Size = new System.Drawing.Size(63, 30);
            this.lblServiceInDate.TabIndex = 88;
            this.lblServiceInDate.Text = "Service In \r\nDate";
            // 
            // chkOutofService
            // 
            this.chkOutofService.AutoSize = true;
            this.chkOutofService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkOutofService.Location = new System.Drawing.Point(635, 18);
            this.chkOutofService.Name = "chkOutofService";
            this.chkOutofService.Size = new System.Drawing.Size(101, 19);
            this.chkOutofService.TabIndex = 87;
            this.chkOutofService.Text = "Out of Service";
            this.chkOutofService.UseVisualStyleBackColor = true;
            this.chkOutofService.CheckedChanged += new System.EventHandler(this.chkOutofService_CheckedChanged);
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownHeight = 70;
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.IntegralHeight = false;
            this.cmbStatus.ItemHeight = 15;
            this.cmbStatus.Items.AddRange(new object[] {
            "Active",
            "Inactive"});
            this.cmbStatus.Location = new System.Drawing.Point(679, 44);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(92, 23);
            this.cmbStatus.Sorted = true;
            this.cmbStatus.TabIndex = 86;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(632, 45);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(41, 15);
            this.lblStatus.TabIndex = 85;
            this.lblStatus.Text = "Status";
            // 
            // dtpOutofServiceDate
            // 
            this.dtpOutofServiceDate.CustomFormat = "MM/dd/yyyy";
            this.dtpOutofServiceDate.Enabled = false;
            this.dtpOutofServiceDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpOutofServiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOutofServiceDate.Location = new System.Drawing.Point(869, 16);
            this.dtpOutofServiceDate.MinimumSize = new System.Drawing.Size(20, 20);
            this.dtpOutofServiceDate.Name = "dtpOutofServiceDate";
            this.dtpOutofServiceDate.Size = new System.Drawing.Size(95, 21);
            this.dtpOutofServiceDate.TabIndex = 84;
            // 
            // lblOutOfServiceDate
            // 
            this.lblOutOfServiceDate.AutoSize = true;
            this.lblOutOfServiceDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblOutOfServiceDate.Location = new System.Drawing.Point(748, 19);
            this.lblOutOfServiceDate.Name = "lblOutOfServiceDate";
            this.lblOutOfServiceDate.Size = new System.Drawing.Size(111, 15);
            this.lblOutOfServiceDate.TabIndex = 82;
            this.lblOutOfServiceDate.Text = "Out of Service Date";
            // 
            // cmbLinenItems
            // 
            this.cmbLinenItems.DropDownHeight = 70;
            this.cmbLinenItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbLinenItems.FormattingEnabled = true;
            this.cmbLinenItems.IntegralHeight = false;
            this.cmbLinenItems.ItemHeight = 15;
            this.cmbLinenItems.Location = new System.Drawing.Point(422, 44);
            this.cmbLinenItems.Name = "cmbLinenItems";
            this.cmbLinenItems.Size = new System.Drawing.Size(198, 23);
            this.cmbLinenItems.Sorted = true;
            this.cmbLinenItems.TabIndex = 80;
            this.cmbLinenItems.SelectionChangeCommitted += new System.EventHandler(this.cmbLinenItems_SelectionChangeCommitted);
            this.cmbLinenItems.Enter += new System.EventHandler(this.cmbLinenItems_Enter);
            // 
            // cmbLinenType
            // 
            this.cmbLinenType.DropDownHeight = 70;
            this.cmbLinenType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbLinenType.FormattingEnabled = true;
            this.cmbLinenType.IntegralHeight = false;
            this.cmbLinenType.ItemHeight = 15;
            this.cmbLinenType.Location = new System.Drawing.Point(422, 16);
            this.cmbLinenType.Name = "cmbLinenType";
            this.cmbLinenType.Size = new System.Drawing.Size(198, 23);
            this.cmbLinenType.Sorted = true;
            this.cmbLinenType.TabIndex = 3;
            this.cmbLinenType.SelectionChangeCommitted += new System.EventHandler(this.cmbLinenType_SelectionChangeCommitted);
            this.cmbLinenType.Enter += new System.EventHandler(this.cmbLinenType_Enter);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(240, 133);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(108, 69);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.LightSalmon;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(354, 133);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(108, 69);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "C&lose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(12, 133);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(108, 69);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(103, 74);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 74;
            this.customLabel4.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(395, 16);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(15, 20);
            this.customLabel3.TabIndex = 73;
            this.customLabel3.Text = "*";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(395, 45);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 72;
            this.customLabel2.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(104, 16);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 70;
            this.customLabel5.Text = "*";
            // 
            // txtItemBarcode
            // 
            this.txtItemBarcode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtItemBarcode.Location = new System.Drawing.Point(121, 73);
            this.txtItemBarcode.Margin = new System.Windows.Forms.Padding(0);
            this.txtItemBarcode.MaxLength = 7;
            this.txtItemBarcode.Name = "txtItemBarcode";
            this.txtItemBarcode.Size = new System.Drawing.Size(186, 21);
            this.txtItemBarcode.TabIndex = 0;
            this.txtItemBarcode.TextChanged += new System.EventHandler(this.txtItemBarcode_TextChanged);
            this.txtItemBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItemBarcode_KeyDown);
            // 
            // btnSelectCustomerDivision
            // 
            this.btnSelectCustomerDivision.BackColor = System.Drawing.Color.Transparent;
            this.btnSelectCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomerDivision.Location = new System.Drawing.Point(121, 43);
            this.btnSelectCustomerDivision.Name = "btnSelectCustomerDivision";
            this.btnSelectCustomerDivision.Size = new System.Drawing.Size(186, 25);
            this.btnSelectCustomerDivision.TabIndex = 1;
            this.btnSelectCustomerDivision.Text = "Select &Customer Division";
            this.btnSelectCustomerDivision.UseVisualStyleBackColor = false;
            this.btnSelectCustomerDivision.Click += new System.EventHandler(this.btnSelectCustomerDivision_Click);
            // 
            // btnSelectCustomer
            // 
            this.btnSelectCustomer.AutoSize = true;
            this.btnSelectCustomer.BackColor = System.Drawing.Color.Transparent;
            this.btnSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomer.Location = new System.Drawing.Point(121, 16);
            this.btnSelectCustomer.Name = "btnSelectCustomer";
            this.btnSelectCustomer.Size = new System.Drawing.Size(186, 25);
            this.btnSelectCustomer.TabIndex = 0;
            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomer.UseVisualStyleBackColor = false;
            this.btnSelectCustomer.Click += new System.EventHandler(this.btnSelectCustomer_Click);
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(9, 43);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(50, 15);
            this.lblDivision.TabIndex = 10;
            this.lblDivision.Text = "Division";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblType.Location = new System.Drawing.Point(333, 11);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(68, 30);
            this.lblType.TabIndex = 8;
            this.lblType.Text = "Linen Item \r\nCategory :";
            // 
            // lblItemcode
            // 
            this.lblItemcode.AutoSize = true;
            this.lblItemcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItemcode.Location = new System.Drawing.Point(9, 73);
            this.lblItemcode.Name = "lblItemcode";
            this.lblItemcode.Size = new System.Drawing.Size(64, 15);
            this.lblItemcode.TabIndex = 7;
            this.lblItemcode.Text = "Tracking #";
            // 
            // lblLinenItem
            // 
            this.lblLinenItem.AutoSize = true;
            this.lblLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenItem.Location = new System.Drawing.Point(333, 44);
            this.lblLinenItem.Name = "lblLinenItem";
            this.lblLinenItem.Size = new System.Drawing.Size(65, 15);
            this.lblLinenItem.TabIndex = 6;
            this.lblLinenItem.Text = "Linen Item";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerName.Location = new System.Drawing.Point(9, 16);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(97, 15);
            this.lblCustomerName.TabIndex = 5;
            this.lblCustomerName.Text = "Customer Name";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.LightGray;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.dgvItemEditor);
            this.panel5.Location = new System.Drawing.Point(3, 245);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1105, 308);
            this.panel5.TabIndex = 6;
            // 
            // dgvItemEditor
            // 
            this.dgvItemEditor.AllowUserToAddRows = false;
            this.dgvItemEditor.AllowUserToDeleteRows = false;
            this.dgvItemEditor.AllowUserToResizeRows = false;
            this.dgvItemEditor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItemEditor.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            this.dgvItemEditor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvItemEditor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvItemEditor.Location = new System.Drawing.Point(6, 18);
            this.dgvItemEditor.MultiSelect = false;
            this.dgvItemEditor.Name = "dgvItemEditor";
            this.dgvItemEditor.ReadOnly = true;
            this.dgvItemEditor.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvItemEditor.RowTemplate.ReadOnly = true;
            this.dgvItemEditor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItemEditor.Size = new System.Drawing.Size(1088, 282);
            this.dgvItemEditor.TabIndex = 0;
            this.dgvItemEditor.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItemEditor_CellContentClick);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DimGray;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 602);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1124, 28);
            this.panel3.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DimGray;
            this.panel2.Controls.Add(this.lblTitle);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.ForeColor = System.Drawing.Color.Transparent;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1124, 36);
            this.panel2.TabIndex = 0;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Transparent;
            this.lblTitle.Location = new System.Drawing.Point(457, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(211, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Tracked Items Editor";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // TrackedItemsEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1124, 630);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TrackedItemsEditor";
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tracked Items Editor";
            this.Load += new System.EventHandler(this.TrackedItemsEditor_Load);
            this.Shown += new System.EventHandler(this.TrackedItemsEditor_Shown);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemEditor)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomLabel lblTitle;
        private System.Windows.Forms.Panel panel6;
        private CustomControls.CustomLabel lblType;
        private CustomControls.CustomLabel lblItemcode;
        private CustomControls.CustomLabel lblLinenItem;
        private CustomControls.CustomLabel lblCustomerName;
        private System.Windows.Forms.Panel panel5;
        private CustomControls.CustomDataGridView dgvItemEditor;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomTextbox txtItemBarcode;
        private CustomControls.CustomButton btnSelectCustomerDivision;
        private CustomControls.CustomButton btnSelectCustomer;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnSave;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomComboBox cmbLinenType;
        //private System.Windows.Forms.DataGridViewTextBoxColumn CustomerDivisionID;
        private System.Windows.Forms.Timer timer1;
        private CustomControls.CustomComboBox cmbLinenItems;
        private CustomControls.CustomLabel lblOutOfServiceDate;
        private CustomControls.CustomDateTimePicker dtpOutofServiceDate;
        private CustomControls.CustomComboBox cmbStatus;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomCheckBox chkOutofService;
        private CustomControls.CustomDateTimePicker dtpServiceInDate;
        private CustomControls.CustomLabel lblServiceInDate;
        private CustomControls.CustomTextbox txtOutofServiceDateHide;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomLabel lblRowsOutOf;
    }
}