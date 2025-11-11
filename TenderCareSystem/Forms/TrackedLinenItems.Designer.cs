namespace TenderCareSystem
{
    partial class TrackedLinenItems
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.customDataGridView1 = new CustomControls.CustomDataGridView(this.components);
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerDivisionID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerDivision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemTypeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Barcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblBarcode = new CustomControls.CustomLabel(this.components);
            this.txtBarcodeValue = new CustomControls.CustomMultilineTextBox(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.txtDivision = new CustomControls.CustomTextbox(this.components);
            this.txtCustomerName = new CustomControls.CustomTextbox(this.components);
            this.btnReset = new CustomControls.CustomButton(this.components);
            this.btnSave = new CustomControls.CustomButton(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.txtItemBarcode = new CustomControls.CustomTextbox(this.components);
            this.customComboBox1 = new CustomControls.CustomComboBox(this.components);
            this.customTextbox1 = new CustomControls.CustomTextbox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.lblLinenCategory = new CustomControls.CustomLabel(this.components);
            this.lblItemcode = new CustomControls.CustomLabel(this.components);
            this.lblLinenItem = new CustomControls.CustomLabel(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.lblTitle = new CustomControls.CustomLabel(this.components);
            this.panel1.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.customDataGridView1);
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1124, 630);
            this.panel1.TabIndex = 0;
            // 
            // panel6
            // 
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.lblBarcode);
            this.panel6.Controls.Add(this.txtBarcodeValue);
            this.panel6.Controls.Add(this.btnClose);
            this.panel6.Controls.Add(this.txtDivision);
            this.panel6.Controls.Add(this.txtCustomerName);
            this.panel6.Controls.Add(this.btnReset);
            this.panel6.Controls.Add(this.btnSave);
            this.panel6.Controls.Add(this.customLabel4);
            this.panel6.Controls.Add(this.customLabel3);
            this.panel6.Controls.Add(this.customLabel2);
            this.panel6.Controls.Add(this.customLabel1);
            this.panel6.Controls.Add(this.customLabel5);
            this.panel6.Controls.Add(this.txtItemBarcode);
            this.panel6.Controls.Add(this.customComboBox1);
            this.panel6.Controls.Add(this.customTextbox1);
            this.panel6.Controls.Add(this.lblDivision);
            this.panel6.Controls.Add(this.lblLinenCategory);
            this.panel6.Controls.Add(this.lblItemcode);
            this.panel6.Controls.Add(this.lblLinenItem);
            this.panel6.Controls.Add(this.lblCustomerName);
            this.panel6.Location = new System.Drawing.Point(3, 37);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1118, 197);
            this.panel6.TabIndex = 8;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DimGray;
            this.panel2.Controls.Add(this.lblTitle);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1124, 36);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DimGray;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 610);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1124, 20);
            this.panel3.TabIndex = 2;
            // 
            // customDataGridView1
            // 
            this.customDataGridView1.AllowUserToAddRows = false;
            this.customDataGridView1.AllowUserToDeleteRows = false;
            this.customDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.customDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.customDataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.CustomerID,
            this.CustomerName,
            this.CustomerDivisionID,
            this.CustomerDivision,
            this.ItemID,
            this.ItemName,
            this.ItemTypeID,
            this.ItemType,
            this.Barcode,
            this.Description});
            this.customDataGridView1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customDataGridView1.Location = new System.Drawing.Point(4, 236);
            this.customDataGridView1.Name = "customDataGridView1";
            this.customDataGridView1.ReadOnly = true;
            this.customDataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.customDataGridView1.Size = new System.Drawing.Size(1117, 372);
            this.customDataGridView1.TabIndex = 9;
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Visible = false;
            // 
            // CustomerID
            // 
            this.CustomerID.HeaderText = "CustomerID";
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.ReadOnly = true;
            this.CustomerID.Visible = false;
            // 
            // CustomerName
            // 
            this.CustomerName.HeaderText = "Customer Name";
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.ReadOnly = true;
            // 
            // CustomerDivisionID
            // 
            this.CustomerDivisionID.HeaderText = "Customer Division ID";
            this.CustomerDivisionID.Name = "CustomerDivisionID";
            this.CustomerDivisionID.ReadOnly = true;
            this.CustomerDivisionID.Visible = false;
            // 
            // CustomerDivision
            // 
            this.CustomerDivision.HeaderText = "Customer Division";
            this.CustomerDivision.Name = "CustomerDivision";
            this.CustomerDivision.ReadOnly = true;
            // 
            // ItemID
            // 
            this.ItemID.HeaderText = "Item ID";
            this.ItemID.Name = "ItemID";
            this.ItemID.ReadOnly = true;
            this.ItemID.Visible = false;
            // 
            // ItemName
            // 
            this.ItemName.HeaderText = "Item Name";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            // 
            // ItemTypeID
            // 
            this.ItemTypeID.HeaderText = "Item Type ID";
            this.ItemTypeID.Name = "ItemTypeID";
            this.ItemTypeID.ReadOnly = true;
            this.ItemTypeID.Visible = false;
            // 
            // ItemType
            // 
            this.ItemType.HeaderText = "Item Type";
            this.ItemType.Name = "ItemType";
            this.ItemType.ReadOnly = true;
            // 
            // Barcode
            // 
            this.Barcode.HeaderText = "Barcode";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            // 
            // Description
            // 
            this.Description.HeaderText = "Description";
            this.Description.Name = "Description";
            this.Description.ReadOnly = true;
            // 
            // lblBarcode
            // 
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBarcode.Location = new System.Drawing.Point(22, 78);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Size = new System.Drawing.Size(55, 15);
            this.lblBarcode.TabIndex = 81;
            this.lblBarcode.Text = "BarCode";
            // 
            // txtBarcodeValue
            // 
            this.txtBarcodeValue.Font = new System.Drawing.Font("IDAutomationSC128L DEMO", 18F, System.Drawing.FontStyle.Bold);
            this.txtBarcodeValue.Location = new System.Drawing.Point(134, 71);
            this.txtBarcodeValue.Multiline = true;
            this.txtBarcodeValue.Name = "txtBarcodeValue";
            this.txtBarcodeValue.ReadOnly = true;
            this.txtBarcodeValue.Size = new System.Drawing.Size(118, 90);
            this.txtBarcodeValue.TabIndex = 80;
            this.txtBarcodeValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.LightSalmon;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(1006, 83);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(103, 33);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "C&lose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtDivision
            // 
            this.txtDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDivision.Location = new System.Drawing.Point(134, 43);
            this.txtDivision.Margin = new System.Windows.Forms.Padding(0);
            this.txtDivision.Name = "txtDivision";
            this.txtDivision.Size = new System.Drawing.Size(274, 21);
            this.txtDivision.TabIndex = 2;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCustomerName.Location = new System.Drawing.Point(134, 16);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(0);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(275, 21);
            this.txtCustomerName.TabIndex = 1;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.IndianRed;
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnReset.Location = new System.Drawing.Point(1006, 48);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(103, 33);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.PaleGreen;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSave.Location = new System.Drawing.Point(1006, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(103, 33);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "&Next Item";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(116, 170);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 0;
            this.customLabel4.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(501, 19);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(15, 20);
            this.customLabel3.TabIndex = 5;
            this.customLabel3.Text = "*";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(501, 48);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 3;
            this.customLabel2.Text = "*";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(117, 50);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 71;
            this.customLabel1.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(117, 18);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 70;
            this.customLabel5.Text = "*";
            // 
            // txtItemBarcode
            // 
            this.txtItemBarcode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtItemBarcode.Location = new System.Drawing.Point(134, 167);
            this.txtItemBarcode.Margin = new System.Windows.Forms.Padding(0);
            this.txtItemBarcode.MaxLength = 7;
            this.txtItemBarcode.Name = "txtItemBarcode";
            this.txtItemBarcode.Size = new System.Drawing.Size(276, 21);
            this.txtItemBarcode.TabIndex = 0;
            this.txtItemBarcode.TextChanged += new System.EventHandler(this.txtItemBarcode_TextChanged);
            this.txtItemBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItemBarcode_KeyDown);
            // 
            // customComboBox1
            // 
            this.customComboBox1.DropDownHeight = 25;
            this.customComboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customComboBox1.FormattingEnabled = true;
            this.customComboBox1.IntegralHeight = false;
            this.customComboBox1.ItemHeight = 15;
            this.customComboBox1.Items.AddRange(new object[] {
            "Chair Cover",
            "Round Tablecloth",
            "Runner",
            "Square Tablecloth",
            "Table Cover",
            "Table Skirt"});
            this.customComboBox1.Location = new System.Drawing.Point(518, 16);
            this.customComboBox1.Name = "customComboBox1";
            this.customComboBox1.Size = new System.Drawing.Size(184, 23);
            this.customComboBox1.Sorted = true;
            this.customComboBox1.TabIndex = 3;
            // 
            // customTextbox1
            // 
            this.customTextbox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customTextbox1.Location = new System.Drawing.Point(518, 46);
            this.customTextbox1.Margin = new System.Windows.Forms.Padding(0);
            this.customTextbox1.Name = "customTextbox1";
            this.customTextbox1.Size = new System.Drawing.Size(184, 21);
            this.customTextbox1.TabIndex = 6;
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(22, 46);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(50, 15);
            this.lblDivision.TabIndex = 10;
            this.lblDivision.Text = "Division";
            // 
            // lblLinenCategory
            // 
            this.lblLinenCategory.AutoSize = true;
            this.lblLinenCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenCategory.Location = new System.Drawing.Point(439, 18);
            this.lblLinenCategory.Name = "lblLinenCategory";
            this.lblLinenCategory.Size = new System.Drawing.Size(55, 15);
            this.lblLinenCategory.TabIndex = 8;
            this.lblLinenCategory.Text = "Category";
            // 
            // lblItemcode
            // 
            this.lblItemcode.AutoSize = true;
            this.lblItemcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItemcode.Location = new System.Drawing.Point(22, 170);
            this.lblItemcode.Name = "lblItemcode";
            this.lblItemcode.Size = new System.Drawing.Size(82, 15);
            this.lblItemcode.TabIndex = 7;
            this.lblItemcode.Text = "Item BarCode";
            // 
            // lblLinenItem
            // 
            this.lblLinenItem.AutoSize = true;
            this.lblLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenItem.Location = new System.Drawing.Point(439, 46);
            this.lblLinenItem.Name = "lblLinenItem";
            this.lblLinenItem.Size = new System.Drawing.Size(65, 15);
            this.lblLinenItem.TabIndex = 6;
            this.lblLinenItem.Text = "Linen Item";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerName.Location = new System.Drawing.Point(22, 16);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(97, 15);
            this.lblCustomerName.TabIndex = 5;
            this.lblCustomerName.Text = "Customer Name";
            // 
            // lblTitle
            // 
            this.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Transparent;
            this.lblTitle.Location = new System.Drawing.Point(490, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(144, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Tracked Items";
            // 
            // TrackedLinenItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1124, 630);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TrackedLinenItems";
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tracked Items";
            this.Load += new System.EventHandler(this.TrackedItems_Load);
            this.panel1.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.customDataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomLabel lblTitle;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel6;
        private CustomControls.CustomButton btnReset;
        private CustomControls.CustomButton btnSave;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomTextbox txtItemBarcode;
        private CustomControls.CustomComboBox customComboBox1;
        private CustomControls.CustomTextbox customTextbox1;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomLabel lblLinenCategory;
        private CustomControls.CustomLabel lblItemcode;
        private CustomControls.CustomLabel lblLinenItem;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomTextbox txtDivision;
        private CustomControls.CustomTextbox txtCustomerName;
        private CustomControls.CustomDataGridView customDataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerDivisionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerDivision;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemTypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Barcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomMultilineTextBox txtBarcodeValue;
        private CustomControls.CustomLabel lblBarcode;

    }
}