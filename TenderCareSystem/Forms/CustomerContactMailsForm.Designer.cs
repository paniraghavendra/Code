namespace TenderCareSystem.Forms
{
    partial class CustomerContactMailsForm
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.cboCostCentre = new CustomControls.CustomComboBox(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new CustomControls.CustomDataGridView(this.components);
            this.btn_Clear = new CustomControls.CustomButton(this.components);
            this.btn_Ok = new CustomControls.CustomButton(this.components);
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CostCenterId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContactId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Report1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Report2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Report3 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Report4 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Report5 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Report6 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Report7 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cboCustomer);
            this.groupBox1.Controls.Add(this.cboCostCentre);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(16, 15);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1380, 68);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter by:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 30);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Customer:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(864, 30);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Cost Center :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(117, 23);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(623, 26);
            this.cboCustomer.TabIndex = 0;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // cboCostCentre
            // 
            this.cboCostCentre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCostCentre.FormattingEnabled = true;
            this.cboCostCentre.Location = new System.Drawing.Point(980, 23);
            this.cboCostCentre.Margin = new System.Windows.Forms.Padding(4);
            this.cboCostCentre.Name = "cboCostCentre";
            this.cboCostCentre.Size = new System.Drawing.Size(340, 26);
            this.cboCostCentre.TabIndex = 1;
            this.cboCostCentre.SelectionChangeCommitted += new System.EventHandler(this.cboCostCentre_SelectionChangeCommitted);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Location = new System.Drawing.Point(17, 91);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(1379, 542);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column4,
            this.Column10,
            this.CustomerId,
            this.CostCenterId,
            this.ContactId,
            this.Report1,
            this.Report2,
            this.Report3,
            this.Report4,
            this.Report5,
            this.Report6,
            this.Report7});
            this.dataGridView1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dataGridView1.Location = new System.Drawing.Point(8, 12);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(1363, 522);
            this.dataGridView1.TabIndex = 2;
            // 
            // btn_Clear
            // 
            this.btn_Clear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_Clear.Location = new System.Drawing.Point(707, 645);
            this.btn_Clear.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(100, 28);
            this.btn_Clear.TabIndex = 4;
            this.btn_Clear.Text = "Clear";
            this.btn_Clear.UseVisualStyleBackColor = true;
            this.btn_Clear.Click += new System.EventHandler(this.customButton3_Click);
            // 
            // btn_Ok
            // 
            this.btn_Ok.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_Ok.Location = new System.Drawing.Point(580, 645);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(100, 28);
            this.btn_Ok.TabIndex = 3;
            this.btn_Ok.Text = "Save";
            this.btn_Ok.UseVisualStyleBackColor = true;
            this.btn_Ok.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Customer";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Visible = false;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Division";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Visible = false;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Contact";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 225;
            // 
            // Column10
            // 
            this.Column10.HeaderText = "Job Title";
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            this.Column10.Width = 190;
            // 
            // CustomerId
            // 
            this.CustomerId.HeaderText = "CustomerId";
            this.CustomerId.Name = "CustomerId";
            this.CustomerId.ReadOnly = true;
            this.CustomerId.Visible = false;
            // 
            // CostCenterId
            // 
            this.CostCenterId.HeaderText = "Column3";
            this.CostCenterId.Name = "CostCenterId";
            this.CostCenterId.ReadOnly = true;
            this.CostCenterId.Visible = false;
            // 
            // ContactId
            // 
            this.ContactId.HeaderText = "ContactId";
            this.ContactId.Name = "ContactId";
            this.ContactId.ReadOnly = true;
            this.ContactId.Visible = false;
            // 
            // Report1
            // 
            this.Report1.HeaderText = "CTR Report";
            this.Report1.Name = "Report1";
            this.Report1.Width = 150;
            // 
            // Report2
            // 
            this.Report2.HeaderText = "SR Pickup Report";
            this.Report2.Name = "Report2";
            this.Report2.Width = 150;
            // 
            // Report3
            // 
            this.Report3.HeaderText = "CSR";
            this.Report3.Name = "Report3";
            // 
            // Report4
            // 
            this.Report4.HeaderText = "Report4";
            this.Report4.Name = "Report4";
            this.Report4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Report4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Report4.Visible = false;
            // 
            // Report5
            // 
            this.Report5.HeaderText = "SR-CS Correlation ";
            this.Report5.Name = "Report5";
            this.Report5.Width = 150;
            // 
            // Report6
            // 
            this.Report6.HeaderText = "Delivery Manifest";
            this.Report6.Name = "Report6";
            this.Report6.Width = 150;
            // 
            // Report7
            // 
            this.Report7.HeaderText = "Direct Transfer";
            this.Report7.Name = "Report7";
            this.Report7.Width = 150;
            // 
            // CustomerContactMailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1412, 694);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_Clear);
            this.Controls.Add(this.btn_Ok);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CustomerContactMailsForm";
            this.Text = "Customer Contacts Mail";
            this.Load += new System.EventHandler(this.CustomerContactMailsForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomComboBox cboCostCentre;
        private CustomControls.CustomDataGridView dataGridView1;
        private CustomControls.CustomButton btn_Ok;
        private CustomControls.CustomButton btn_Clear;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerId;
        private System.Windows.Forms.DataGridViewTextBoxColumn CostCenterId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContactId;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Report1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Report2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Report3;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Report4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Report5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Report6;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Report7;
    }
}