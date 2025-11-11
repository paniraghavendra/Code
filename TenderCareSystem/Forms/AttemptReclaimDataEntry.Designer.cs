namespace TenderCareSystem.Forms
{
    partial class AttemptReclaimDataEntry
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.lblNoteFieldForDiscards = new CustomControls.CustomLabel(this.components);
            this.txtNoteFieldForDiscards = new CustomControls.CustomMultilineTextBox(this.components);
            this.dtpSelectedDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblCreated = new CustomControls.CustomLabel(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvLinenItems = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.cmdSave = new CustomControls.CustomButton(this.components);
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.btnAddItemToRow = new CustomControls.CustomButton(this.components);
            this.txtQuantity = new CustomControls.CustomTextbox(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.cboLinenItems = new CustomControls.CustomComboBox(this.components);
            this.groupBox_TransactionType = new System.Windows.Forms.GroupBox();
            this.lblAction = new System.Windows.Forms.Label();
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.LinenItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LinenItemCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACPW = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Weight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinenItems)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox_TransactionType.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.customLabel6);
            this.groupBox1.Controls.Add(this.customLabel5);
            this.groupBox1.Controls.Add(this.customLabel4);
            this.groupBox1.Controls.Add(this.customLabel11);
            this.groupBox1.Controls.Add(this.lblNoteFieldForDiscards);
            this.groupBox1.Controls.Add(this.txtNoteFieldForDiscards);
            this.groupBox1.Controls.Add(this.dtpSelectedDate);
            this.groupBox1.Controls.Add(this.lblCreated);
            this.groupBox1.Controls.Add(this.cboDivision);
            this.groupBox1.Controls.Add(this.lblDivision);
            this.groupBox1.Controls.Add(this.lblCustomer);
            this.groupBox1.Controls.Add(this.cboCustomer);
            this.groupBox1.Location = new System.Drawing.Point(9, 51);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(732, 100);
            this.groupBox1.TabIndex = 57;
            this.groupBox1.TabStop = false;
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel6.ForeColor = System.Drawing.Color.Red;
            this.customLabel6.Location = new System.Drawing.Point(602, 11);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(15, 20);
            this.customLabel6.TabIndex = 108;
            this.customLabel6.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(249, 11);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 107;
            this.customLabel5.Text = "*";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(62, 48);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 106;
            this.customLabel4.Text = "*";
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(62, 13);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(15, 20);
            this.customLabel11.TabIndex = 105;
            this.customLabel11.Text = "*";
            // 
            // lblNoteFieldForDiscards
            // 
            this.lblNoteFieldForDiscards.AutoSize = true;
            this.lblNoteFieldForDiscards.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNoteFieldForDiscards.Location = new System.Drawing.Point(19, 51);
            this.lblNoteFieldForDiscards.Name = "lblNoteFieldForDiscards";
            this.lblNoteFieldForDiscards.Size = new System.Drawing.Size(39, 15);
            this.lblNoteFieldForDiscards.TabIndex = 79;
            this.lblNoteFieldForDiscards.Text = "Note :";
            // 
            // txtNoteFieldForDiscards
            // 
            this.txtNoteFieldForDiscards.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNoteFieldForDiscards.Location = new System.Drawing.Point(80, 51);
            this.txtNoteFieldForDiscards.MaxLength = 64;
            this.txtNoteFieldForDiscards.Multiline = true;
            this.txtNoteFieldForDiscards.Name = "txtNoteFieldForDiscards";
            this.txtNoteFieldForDiscards.Size = new System.Drawing.Size(438, 44);
            this.txtNoteFieldForDiscards.TabIndex = 78;
            // 
            // dtpSelectedDate
            // 
            this.dtpSelectedDate.CustomFormat = "MM/dd/yyyy";
            this.dtpSelectedDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpSelectedDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSelectedDate.Location = new System.Drawing.Point(78, 17);
            this.dtpSelectedDate.Name = "dtpSelectedDate";
            this.dtpSelectedDate.Size = new System.Drawing.Size(92, 21);
            this.dtpSelectedDate.TabIndex = 50;
            // 
            // lblCreated
            // 
            this.lblCreated.AutoSize = true;
            this.lblCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCreated.Location = new System.Drawing.Point(19, 17);
            this.lblCreated.Name = "lblCreated";
            this.lblCreated.Size = new System.Drawing.Size(39, 15);
            this.lblCreated.TabIndex = 49;
            this.lblCreated.Text = "Date :";
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(619, 14);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(105, 23);
            this.cboDivision.TabIndex = 48;
            this.cboDivision.SelectionChangeCommitted += new System.EventHandler(this.cboDivision_SelectionChangeCommitted);
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(526, 16);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(76, 15);
            this.lblDivision.TabIndex = 47;
            this.lblDivision.Text = "Cost Center :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(183, 17);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 45;
            this.lblCustomer.Text = "Customer :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(268, 14);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(250, 23);
            this.cboCustomer.TabIndex = 43;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvLinenItems);
            this.groupBox2.Location = new System.Drawing.Point(8, 242);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(732, 285);
            this.groupBox2.TabIndex = 58;
            this.groupBox2.TabStop = false;
            // 
            // dgvLinenItems
            // 
            this.dgvLinenItems.AllowUserToAddRows = false;
            this.dgvLinenItems.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLinenItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLinenItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLinenItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LinenItem,
            this.ItemId,
            this.LinenItemCategory,
            this.Quantity,
            this.ACPW,
            this.Weight,
            this.Delete});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLinenItems.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLinenItems.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvLinenItems.Location = new System.Drawing.Point(5, 10);
            this.dgvLinenItems.Margin = new System.Windows.Forms.Padding(2);
            this.dgvLinenItems.Name = "dgvLinenItems";
            this.dgvLinenItems.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLinenItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLinenItems.RowHeadersVisible = false;
            this.dgvLinenItems.RowTemplate.Height = 28;
            this.dgvLinenItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLinenItems.Size = new System.Drawing.Size(723, 272);
            this.dgvLinenItems.TabIndex = 0;
            this.dgvLinenItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLinenItems_CellClick);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnCancel);
            this.groupBox3.Controls.Add(this.cmdSave);
            this.groupBox3.Location = new System.Drawing.Point(9, 532);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(731, 44);
            this.groupBox3.TabIndex = 59;
            this.groupBox3.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(369, 14);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmdSave.Location = new System.Drawing.Point(287, 14);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(75, 23);
            this.cmdSave.TabIndex = 6;
            this.cmdSave.Text = "&Save";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.customLabel8);
            this.groupBox5.Controls.Add(this.customLabel7);
            this.groupBox5.Controls.Add(this.btnAddItemToRow);
            this.groupBox5.Controls.Add(this.txtQuantity);
            this.groupBox5.Controls.Add(this.customLabel2);
            this.groupBox5.Controls.Add(this.customLabel1);
            this.groupBox5.Controls.Add(this.cboLinenItems);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(15, 158);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox5.Size = new System.Drawing.Size(725, 60);
            this.groupBox5.TabIndex = 60;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Add Item";
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel8.ForeColor = System.Drawing.Color.Red;
            this.customLabel8.Location = new System.Drawing.Point(474, 15);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(15, 20);
            this.customLabel8.TabIndex = 110;
            this.customLabel8.Text = "*";
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(126, 15);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(15, 20);
            this.customLabel7.TabIndex = 109;
            this.customLabel7.Text = "*";
            // 
            // btnAddItemToRow
            // 
            this.btnAddItemToRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddItemToRow.Location = new System.Drawing.Point(592, 25);
            this.btnAddItemToRow.Name = "btnAddItemToRow";
            this.btnAddItemToRow.Size = new System.Drawing.Size(119, 23);
            this.btnAddItemToRow.TabIndex = 77;
            this.btnAddItemToRow.Text = "&Add item";
            this.btnAddItemToRow.Click += new System.EventHandler(this.btnAddItemToRow_Click);
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtQuantity.Location = new System.Drawing.Point(493, 27);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.txtQuantity.MaxLength = 100;
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(81, 21);
            this.txtQuantity.TabIndex = 76;
            this.txtQuantity.Text = "0";
            this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQuantity_KeyPress);
            this.txtQuantity.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtQuantity_KeyUp);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(411, 27);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(57, 15);
            this.customLabel2.TabIndex = 50;
            this.customLabel2.Text = "Quantity :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(17, 27);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(108, 15);
            this.customLabel1.TabIndex = 49;
            this.customLabel1.Text = "Select Linen Item :";
            // 
            // cboLinenItems
            // 
            this.cboLinenItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenItems.FormattingEnabled = true;
            this.cboLinenItems.Items.AddRange(new object[] {
            "Bath sheet"});
            this.cboLinenItems.Location = new System.Drawing.Point(144, 25);
            this.cboLinenItems.Name = "cboLinenItems";
            this.cboLinenItems.Size = new System.Drawing.Size(263, 23);
            this.cboLinenItems.TabIndex = 46;
            // 
            // groupBox_TransactionType
            // 
            this.groupBox_TransactionType.Controls.Add(this.lblAction);
            this.groupBox_TransactionType.Location = new System.Drawing.Point(13, 8);
            this.groupBox_TransactionType.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox_TransactionType.Name = "groupBox_TransactionType";
            this.groupBox_TransactionType.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox_TransactionType.Size = new System.Drawing.Size(724, 44);
            this.groupBox_TransactionType.TabIndex = 62;
            this.groupBox_TransactionType.TabStop = false;
            // 
            // lblAction
            // 
            this.lblAction.AutoSize = true;
            this.lblAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAction.Location = new System.Drawing.Point(292, 13);
            this.lblAction.Name = "lblAction";
            this.lblAction.Size = new System.Drawing.Size(155, 22);
            this.lblAction.TabIndex = 80;
            this.lblAction.Text = "Attempt Reclaim";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(312, 17);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(0, 15);
            this.customLabel3.TabIndex = 61;
            // 
            // LinenItem
            // 
            this.LinenItem.HeaderText = "LinenItem";
            this.LinenItem.Name = "LinenItem";
            this.LinenItem.ReadOnly = true;
            this.LinenItem.Width = 200;
            // 
            // ItemId
            // 
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.ReadOnly = true;
            this.ItemId.Visible = false;
            this.ItemId.Width = 10;
            // 
            // LinenItemCategory
            // 
            this.LinenItemCategory.HeaderText = "Linen Item Category";
            this.LinenItemCategory.Name = "LinenItemCategory";
            this.LinenItemCategory.ReadOnly = true;
            this.LinenItemCategory.Width = 250;
            // 
            // Quantity
            // 
            this.Quantity.HeaderText = "Quantity";
            this.Quantity.Name = "Quantity";
            this.Quantity.ReadOnly = true;
            this.Quantity.Width = 110;
            // 
            // ACPW
            // 
            this.ACPW.HeaderText = "ACPW";
            this.ACPW.Name = "ACPW";
            this.ACPW.ReadOnly = true;
            this.ACPW.Visible = false;
            // 
            // Weight
            // 
            this.Weight.HeaderText = "Weight";
            this.Weight.Name = "Weight";
            this.Weight.ReadOnly = true;
            this.Weight.Width = 110;
            // 
            // Delete
            // 
            this.Delete.HeaderText = "";
            this.Delete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.Delete.Name = "Delete";
            this.Delete.ReadOnly = true;
            this.Delete.Width = 50;
            // 
            // AttemptReclaimDataEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(748, 585);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox_TransactionType);
            this.Controls.Add(this.customLabel3);
            this.Name = "AttemptReclaimDataEntry";
            this.Text = "Attempt Reclaim";
            this.Load += new System.EventHandler(this.AttemptReclaimDataEntry_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinenItems)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox_TransactionType.ResumeLayout(false);
            this.groupBox_TransactionType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomLabel lblNoteFieldForDiscards;
        private CustomControls.CustomMultilineTextBox txtNoteFieldForDiscards;
        private CustomControls.CustomDateTimePicker dtpSelectedDate;
        private CustomControls.CustomLabel lblCreated;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomComboBox cboCustomer;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvLinenItems;
        private System.Windows.Forms.GroupBox groupBox3;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton cmdSave;
        private System.Windows.Forms.GroupBox groupBox5;
        private CustomControls.CustomButton btnAddItemToRow;
        private CustomControls.CustomTextbox txtQuantity;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomComboBox cboLinenItems;
        private System.Windows.Forms.GroupBox groupBox_TransactionType;
        private CustomControls.CustomLabel customLabel3;
        private System.Windows.Forms.Label lblAction;
        private CustomControls.CustomLabel customLabel11;
        private CustomControls.CustomLabel customLabel6;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel8;
        private CustomControls.CustomLabel customLabel7;
        private System.Windows.Forms.DataGridViewTextBoxColumn LinenItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn LinenItemCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ACPW;
        private System.Windows.Forms.DataGridViewTextBoxColumn Weight;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
    }
}