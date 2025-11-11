namespace TenderCareSystem.Forms
{
    partial class NewLinenEditorForm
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvNewLinenItems = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnAddCarton = new System.Windows.Forms.Button();
            this.customComboBox1 = new CustomControls.CustomComboBox(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.cartontype = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grosswt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.linenitemcategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.linenItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNewLinenItems)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(630, 348);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvNewLinenItems);
            this.panel2.Location = new System.Drawing.Point(12, 155);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(605, 190);
            this.panel2.TabIndex = 1;
            // 
            // dgvNewLinenItems
            // 
            this.dgvNewLinenItems.AllowUserToAddRows = false;
            this.dgvNewLinenItems.AllowUserToDeleteRows = false;
            this.dgvNewLinenItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNewLinenItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cartontype,
            this.grosswt,
            this.linenitemcategory,
            this.linenItem});
            this.dgvNewLinenItems.Location = new System.Drawing.Point(3, 3);
            this.dgvNewLinenItems.Name = "dgvNewLinenItems";
            this.dgvNewLinenItems.ReadOnly = true;
            this.dgvNewLinenItems.RowHeadersVisible = false;
            this.dgvNewLinenItems.Size = new System.Drawing.Size(599, 184);
            this.dgvNewLinenItems.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAddCarton);
            this.groupBox1.Controls.Add(this.customComboBox1);
            this.groupBox1.Controls.Add(this.customLabel3);
            this.groupBox1.Controls.Add(this.cboDivision);
            this.groupBox1.Controls.Add(this.lblDivision);
            this.groupBox1.Controls.Add(this.cboCustomer);
            this.groupBox1.Controls.Add(this.lblCustomer);
            this.groupBox1.Location = new System.Drawing.Point(12, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(605, 131);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // btnAddCarton
            // 
            this.btnAddCarton.Location = new System.Drawing.Point(394, 90);
            this.btnAddCarton.Name = "btnAddCarton";
            this.btnAddCarton.Size = new System.Drawing.Size(75, 23);
            this.btnAddCarton.TabIndex = 0;
            this.btnAddCarton.Text = "Add Carton";
            this.btnAddCarton.UseVisualStyleBackColor = true;
            this.btnAddCarton.Click += new System.EventHandler(this.btnAddCarton_Click);
            // 
            // customComboBox1
            // 
            this.customComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.customComboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customComboBox1.FormattingEnabled = true;
            this.customComboBox1.Items.AddRange(new object[] {
            "Pallet 1",
            "Pallet 2",
            "Pallet 3"});
            this.customComboBox1.Location = new System.Drawing.Point(186, 90);
            this.customComboBox1.Name = "customComboBox1";
            this.customComboBox1.Size = new System.Drawing.Size(162, 23);
            this.customComboBox1.TabIndex = 49;
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(100, 93);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(69, 15);
            this.customLabel3.TabIndex = 42;
            this.customLabel3.Text = "Pallet type :";
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(186, 50);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(257, 23);
            this.cboDivision.TabIndex = 40;
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(93, 52);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(76, 15);
            this.lblDivision.TabIndex = 39;
            this.lblDivision.Text = "Cost Center :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(186, 19);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(259, 23);
            this.cboCustomer.TabIndex = 38;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(103, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 37;
            this.lblCustomer.Text = "Customer :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Location = new System.Drawing.Point(13, 367);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(629, 48);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(368, 16);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 52;
            this.button3.Text = "Close";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(266, 16);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 51;
            this.button2.Text = "Clear";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(164, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 50;
            this.button1.Text = "Save";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // cartontype
            // 
            this.cartontype.HeaderText = "Carton Type";
            this.cartontype.Name = "cartontype";
            this.cartontype.ReadOnly = true;
            // 
            // grosswt
            // 
            this.grosswt.HeaderText = "Gross Wt";
            this.grosswt.Name = "grosswt";
            this.grosswt.ReadOnly = true;
            // 
            // linenitemcategory
            // 
            this.linenitemcategory.HeaderText = "Linen Item Category";
            this.linenitemcategory.Name = "linenitemcategory";
            this.linenitemcategory.ReadOnly = true;
            this.linenitemcategory.Width = 150;
            // 
            // linenItem
            // 
            this.linenItem.HeaderText = "Linen Item";
            this.linenItem.Name = "linenItem";
            this.linenItem.ReadOnly = true;
            this.linenItem.Width = 200;
            // 
            // NewLinenEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(654, 422);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.panel1);
            this.Name = "NewLinenEditorForm";
            this.Text = "New Linen Editor";
            this.Load += new System.EventHandler(this.NewLinenEditorForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNewLinenItems)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomComboBox customComboBox1;
        private CustomControls.CustomLabel customLabel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvNewLinenItems;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnAddCarton;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn cartontype;
        private System.Windows.Forms.DataGridViewTextBoxColumn grosswt;
        private System.Windows.Forms.DataGridViewTextBoxColumn linenitemcategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn linenItem;
    }
}