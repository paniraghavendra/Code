namespace TenderCareSystem.Forms
{
    partial class OtherItemsEditorForm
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
            this.lblMandatoryNote = new CustomControls.CustomLabel(this.components);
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
            this.LinenItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LinenItemCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACPW = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Weight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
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
            this.rdo_NewLinen = new System.Windows.Forms.RadioButton();
            this.rdo_Discards = new System.Windows.Forms.RadioButton();
            this.rdo_Stains = new System.Windows.Forms.RadioButton();
            this.rdo_Missfolds = new System.Windows.Forms.RadioButton();
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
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
            this.groupBox1.Controls.Add(this.lblMandatoryNote);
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
            this.groupBox1.Location = new System.Drawing.Point(12, 62);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(976, 123);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // lblMandatoryNote
            // 
            this.lblMandatoryNote.AutoSize = true;
            this.lblMandatoryNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMandatoryNote.ForeColor = System.Drawing.Color.Red;
            this.lblMandatoryNote.Location = new System.Drawing.Point(69, 57);
            this.lblMandatoryNote.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMandatoryNote.Name = "lblMandatoryNote";
            this.lblMandatoryNote.Size = new System.Drawing.Size(20, 25);
            this.lblMandatoryNote.TabIndex = 109;
            this.lblMandatoryNote.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(803, 14);
            this.customLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(20, 25);
            this.customLabel5.TabIndex = 108;
            this.customLabel5.Text = "*";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(324, 14);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(20, 25);
            this.customLabel4.TabIndex = 107;
            this.customLabel4.Text = "*";
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(69, 14);
            this.customLabel11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(20, 25);
            this.customLabel11.TabIndex = 106;
            this.customLabel11.Text = "*";
            // 
            // lblNoteFieldForDiscards
            // 
            this.lblNoteFieldForDiscards.AutoSize = true;
            this.lblNoteFieldForDiscards.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNoteFieldForDiscards.Location = new System.Drawing.Point(16, 62);
            this.lblNoteFieldForDiscards.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNoteFieldForDiscards.Name = "lblNoteFieldForDiscards";
            this.lblNoteFieldForDiscards.Size = new System.Drawing.Size(48, 18);
            this.lblNoteFieldForDiscards.TabIndex = 79;
            this.lblNoteFieldForDiscards.Text = "Note :";
            // 
            // txtNoteFieldForDiscards
            // 
            this.txtNoteFieldForDiscards.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNoteFieldForDiscards.Location = new System.Drawing.Point(103, 62);
            this.txtNoteFieldForDiscards.Margin = new System.Windows.Forms.Padding(4);
            this.txtNoteFieldForDiscards.MaxLength = 64;
            this.txtNoteFieldForDiscards.Multiline = true;
            this.txtNoteFieldForDiscards.Name = "txtNoteFieldForDiscards";
            this.txtNoteFieldForDiscards.Size = new System.Drawing.Size(587, 45);
            this.txtNoteFieldForDiscards.TabIndex = 78;
            // 
            // dtpSelectedDate
            // 
            this.dtpSelectedDate.CustomFormat = "MM/dd/yyyy";
            this.dtpSelectedDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpSelectedDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSelectedDate.Location = new System.Drawing.Point(99, 21);
            this.dtpSelectedDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpSelectedDate.Name = "dtpSelectedDate";
            this.dtpSelectedDate.Size = new System.Drawing.Size(121, 24);
            this.dtpSelectedDate.TabIndex = 50;
            // 
            // lblCreated
            // 
            this.lblCreated.AutoSize = true;
            this.lblCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCreated.Location = new System.Drawing.Point(16, 21);
            this.lblCreated.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCreated.Name = "lblCreated";
            this.lblCreated.Size = new System.Drawing.Size(47, 18);
            this.lblCreated.TabIndex = 49;
            this.lblCreated.Text = "Date :";
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(825, 18);
            this.cboDivision.Margin = new System.Windows.Forms.Padding(4);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(139, 26);
            this.cboDivision.TabIndex = 48;
            this.cboDivision.SelectedIndexChanged += new System.EventHandler(this.cboDivision_SelectedIndexChanged);
            this.cboDivision.SelectionChangeCommitted += new System.EventHandler(this.cboDivision_SelectionChangeCommitted);
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(702, 20);
            this.lblDivision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(96, 18);
            this.lblDivision.TabIndex = 47;
            this.lblDivision.Text = "Cost Center :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(229, 21);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(82, 18);
            this.lblCustomer.TabIndex = 45;
            this.lblCustomer.Text = "Customer :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(349, 18);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(340, 26);
            this.cboCustomer.TabIndex = 43;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvLinenItems);
            this.groupBox2.Location = new System.Drawing.Point(11, 298);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(976, 350);
            this.groupBox2.TabIndex = 1;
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
            this.dgvLinenItems.Location = new System.Drawing.Point(7, 12);
            this.dgvLinenItems.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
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
            this.dgvLinenItems.Size = new System.Drawing.Size(964, 334);
            this.dgvLinenItems.TabIndex = 0;
            this.dgvLinenItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLinenItems_CellClick);
            // 
            // LinenItem
            // 
            this.LinenItem.HeaderText = "LinenItem";
            this.LinenItem.Name = "LinenItem";
            this.LinenItem.ReadOnly = true;
            this.LinenItem.Width = 220;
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
            this.LinenItemCategory.Width = 220;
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
            this.Delete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Delete.Width = 50;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnCancel);
            this.groupBox3.Controls.Add(this.cmdSave);
            this.groupBox3.Location = new System.Drawing.Point(12, 654);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Size = new System.Drawing.Size(974, 54);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(492, 18);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmdSave.Location = new System.Drawing.Point(382, 18);
            this.cmdSave.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(100, 28);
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
            this.groupBox5.Location = new System.Drawing.Point(20, 194);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Size = new System.Drawing.Size(967, 74);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Add Item";
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel8.ForeColor = System.Drawing.Color.Red;
            this.customLabel8.Location = new System.Drawing.Point(648, 34);
            this.customLabel8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(20, 25);
            this.customLabel8.TabIndex = 111;
            this.customLabel8.Text = "*";
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(147, 9);
            this.customLabel7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(20, 25);
            this.customLabel7.TabIndex = 110;
            this.customLabel7.Text = "*";
            // 
            // btnAddItemToRow
            // 
            this.btnAddItemToRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddItemToRow.Location = new System.Drawing.Point(798, 34);
            this.btnAddItemToRow.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddItemToRow.Name = "btnAddItemToRow";
            this.btnAddItemToRow.Size = new System.Drawing.Size(158, 28);
            this.btnAddItemToRow.TabIndex = 77;
            this.btnAddItemToRow.Text = "&Add item";
            this.btnAddItemToRow.Click += new System.EventHandler(this.btnAddItemToRow_Click);
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtQuantity.Location = new System.Drawing.Point(672, 34);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.txtQuantity.MaxLength = 100;
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(107, 24);
            this.txtQuantity.TabIndex = 76;
            this.txtQuantity.Text = "0";
            this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);
            this.txtQuantity.DragDrop += new System.Windows.Forms.DragEventHandler(this.txtQuantity_DragDrop);
            this.txtQuantity.DragEnter += new System.Windows.Forms.DragEventHandler(this.txtQuantity_DragEnter);
            this.txtQuantity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQuantity_KeyDown);
            this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQuantity_KeyPress);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(564, 34);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(70, 18);
            this.customLabel2.TabIndex = 50;
            this.customLabel2.Text = "Quantity :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(27, 34);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(128, 18);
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
            this.cboLinenItems.Location = new System.Drawing.Point(178, 34);
            this.cboLinenItems.Margin = new System.Windows.Forms.Padding(4);
            this.cboLinenItems.Name = "cboLinenItems";
            this.cboLinenItems.Size = new System.Drawing.Size(352, 26);
            this.cboLinenItems.TabIndex = 46;
            this.cboLinenItems.SelectionChangeCommitted += new System.EventHandler(this.cboLinenItems_SelectionChangeCommitted);
            // 
            // groupBox_TransactionType
            // 
            this.groupBox_TransactionType.Controls.Add(this.rdo_NewLinen);
            this.groupBox_TransactionType.Controls.Add(this.rdo_Discards);
            this.groupBox_TransactionType.Controls.Add(this.rdo_Stains);
            this.groupBox_TransactionType.Controls.Add(this.rdo_Missfolds);
            this.groupBox_TransactionType.Location = new System.Drawing.Point(11, 10);
            this.groupBox_TransactionType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_TransactionType.Name = "groupBox_TransactionType";
            this.groupBox_TransactionType.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_TransactionType.Size = new System.Drawing.Size(978, 54);
            this.groupBox_TransactionType.TabIndex = 50;
            this.groupBox_TransactionType.TabStop = false;
            // 
            // rdo_NewLinen
            // 
            this.rdo_NewLinen.AutoSize = true;
            this.rdo_NewLinen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_NewLinen.ForeColor = System.Drawing.Color.SeaGreen;
            this.rdo_NewLinen.Location = new System.Drawing.Point(724, 18);
            this.rdo_NewLinen.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_NewLinen.Name = "rdo_NewLinen";
            this.rdo_NewLinen.Size = new System.Drawing.Size(125, 29);
            this.rdo_NewLinen.TabIndex = 3;
            this.rdo_NewLinen.Text = "New Linen";
            this.rdo_NewLinen.UseVisualStyleBackColor = true;
            // 
            // rdo_Discards
            // 
            this.rdo_Discards.AutoSize = true;
            this.rdo_Discards.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_Discards.ForeColor = System.Drawing.Color.Violet;
            this.rdo_Discards.Location = new System.Drawing.Point(519, 18);
            this.rdo_Discards.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_Discards.Name = "rdo_Discards";
            this.rdo_Discards.Size = new System.Drawing.Size(109, 29);
            this.rdo_Discards.TabIndex = 2;
            this.rdo_Discards.Text = "Discards";
            this.rdo_Discards.UseVisualStyleBackColor = true;
            // 
            // rdo_Stains
            // 
            this.rdo_Stains.AutoSize = true;
            this.rdo_Stains.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_Stains.ForeColor = System.Drawing.Color.Red;
            this.rdo_Stains.Location = new System.Drawing.Point(334, 18);
            this.rdo_Stains.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_Stains.Name = "rdo_Stains";
            this.rdo_Stains.Size = new System.Drawing.Size(88, 29);
            this.rdo_Stains.TabIndex = 1;
            this.rdo_Stains.Text = "Stains";
            this.rdo_Stains.UseVisualStyleBackColor = true;
            // 
            // rdo_Missfolds
            // 
            this.rdo_Missfolds.AutoSize = true;
            this.rdo_Missfolds.Checked = true;
            this.rdo_Missfolds.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_Missfolds.ForeColor = System.Drawing.Color.Blue;
            this.rdo_Missfolds.Location = new System.Drawing.Point(108, 18);
            this.rdo_Missfolds.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdo_Missfolds.Name = "rdo_Missfolds";
            this.rdo_Missfolds.Size = new System.Drawing.Size(188, 29);
            this.rdo_Missfolds.TabIndex = 0;
            this.rdo_Missfolds.TabStop = true;
            this.rdo_Missfolds.Text = "Misfolds-Wrinkles";
            this.rdo_Missfolds.UseVisualStyleBackColor = true;
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(416, 20);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(0, 18);
            this.customLabel3.TabIndex = 49;
            // 
            // OtherItemsEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(999, 724);
            this.Controls.Add(this.groupBox_TransactionType);
            this.Controls.Add(this.customLabel3);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "OtherItemsEditorForm";
            this.Text = "Production/Rewash";
            this.Load += new System.EventHandler(this.OtherItemsEditorForm_Load);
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
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomComboBox cboLinenItems;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.GroupBox groupBox5;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomTextbox txtQuantity;
        private CustomControls.CustomButton btnAddItemToRow;
        private System.Windows.Forms.DataGridView dgvLinenItems;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton cmdSave;
        private CustomControls.CustomLabel customLabel3;
        private System.Windows.Forms.GroupBox groupBox_TransactionType;
        private System.Windows.Forms.RadioButton rdo_Discards;
        private System.Windows.Forms.RadioButton rdo_Stains;
        private System.Windows.Forms.RadioButton rdo_Missfolds;
        private CustomControls.CustomDateTimePicker dtpSelectedDate;
        private CustomControls.CustomLabel lblCreated;
        private CustomControls.CustomMultilineTextBox txtNoteFieldForDiscards;
        private CustomControls.CustomLabel lblNoteFieldForDiscards;
        private System.Windows.Forms.RadioButton rdo_NewLinen;
        private CustomControls.CustomLabel lblMandatoryNote;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel11;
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