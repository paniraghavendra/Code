namespace TenderCareSystem.Forms
{
    partial class CustomerServiceRequestForm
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabOpenCSR = new System.Windows.Forms.TabPage();
            this.dgvOpenData = new CustomControls.CustomDataGridView(this.components);
            this.tabInProcessCSR = new System.Windows.Forms.TabPage();
            this.dgvInProcessData = new CustomControls.CustomDataGridView(this.components);
            this.tabClosedCSR = new System.Windows.Forms.TabPage();
            this.dgvClosedData = new CustomControls.CustomDataGridView(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cboQuickTurn = new CustomControls.CustomComboBox(this.components);
            this.dgvCustomerServiceRequestsList = new CustomControls.CustomDataGridView(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.cbo_CostCenter = new CustomControls.CustomComboBox(this.components);
            this.cbo_Customer = new CustomControls.CustomComboBox(this.components);
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.groupBox1.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabOpenCSR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenData)).BeginInit();
            this.tabInProcessCSR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInProcessData)).BeginInit();
            this.tabClosedCSR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClosedData)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerServiceRequestsList)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tabControl);
            this.groupBox1.Location = new System.Drawing.Point(10, 71);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1111, 424);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabOpenCSR);
            this.tabControl.Controls.Add(this.tabInProcessCSR);
            this.tabControl.Controls.Add(this.tabClosedCSR);
            this.tabControl.Location = new System.Drawing.Point(5, 10);
            this.tabControl.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1101, 409);
            this.tabControl.TabIndex = 0;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // tabOpenCSR
            // 
            this.tabOpenCSR.Controls.Add(this.dgvOpenData);
            this.tabOpenCSR.Location = new System.Drawing.Point(4, 22);
            this.tabOpenCSR.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tabOpenCSR.Name = "tabOpenCSR";
            this.tabOpenCSR.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tabOpenCSR.Size = new System.Drawing.Size(1093, 383);
            this.tabOpenCSR.TabIndex = 0;
            this.tabOpenCSR.Text = "Open";
            this.tabOpenCSR.UseVisualStyleBackColor = true;
            // 
            // dgvOpenData
            // 
            this.dgvOpenData.AllowUserToAddRows = false;
            this.dgvOpenData.AllowUserToDeleteRows = false;
            this.dgvOpenData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOpenData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvOpenData.Location = new System.Drawing.Point(5, 5);
            this.dgvOpenData.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvOpenData.Name = "dgvOpenData";
            this.dgvOpenData.ReadOnly = true;
            this.dgvOpenData.RowHeadersVisible = false;
            this.dgvOpenData.RowTemplate.Height = 24;
            this.dgvOpenData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOpenData.Size = new System.Drawing.Size(1084, 378);
            this.dgvOpenData.TabIndex = 0;
            this.dgvOpenData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOpenData_CellContentClick);
            this.dgvOpenData.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOpenData_CellDoubleClick);
            // 
            // tabInProcessCSR
            // 
            this.tabInProcessCSR.Controls.Add(this.dgvInProcessData);
            this.tabInProcessCSR.Location = new System.Drawing.Point(4, 22);
            this.tabInProcessCSR.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tabInProcessCSR.Name = "tabInProcessCSR";
            this.tabInProcessCSR.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tabInProcessCSR.Size = new System.Drawing.Size(1093, 383);
            this.tabInProcessCSR.TabIndex = 1;
            this.tabInProcessCSR.Text = "In Process";
            this.tabInProcessCSR.UseVisualStyleBackColor = true;
            // 
            // dgvInProcessData
            // 
            this.dgvInProcessData.AllowUserToAddRows = false;
            this.dgvInProcessData.AllowUserToDeleteRows = false;
            this.dgvInProcessData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInProcessData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvInProcessData.Location = new System.Drawing.Point(5, 5);
            this.dgvInProcessData.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvInProcessData.Name = "dgvInProcessData";
            this.dgvInProcessData.ReadOnly = true;
            this.dgvInProcessData.RowHeadersVisible = false;
            this.dgvInProcessData.RowTemplate.Height = 24;
            this.dgvInProcessData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInProcessData.Size = new System.Drawing.Size(1084, 378);
            this.dgvInProcessData.TabIndex = 1;
            this.dgvInProcessData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInProcessData_CellContentClick);
            // 
            // tabClosedCSR
            // 
            this.tabClosedCSR.Controls.Add(this.dgvClosedData);
            this.tabClosedCSR.Location = new System.Drawing.Point(4, 22);
            this.tabClosedCSR.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tabClosedCSR.Name = "tabClosedCSR";
            this.tabClosedCSR.Size = new System.Drawing.Size(1093, 383);
            this.tabClosedCSR.TabIndex = 2;
            this.tabClosedCSR.Text = "Closed";
            this.tabClosedCSR.UseVisualStyleBackColor = true;
            // 
            // dgvClosedData
            // 
            this.dgvClosedData.AllowUserToAddRows = false;
            this.dgvClosedData.AllowUserToDeleteRows = false;
            this.dgvClosedData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClosedData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvClosedData.Location = new System.Drawing.Point(5, 5);
            this.dgvClosedData.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvClosedData.Name = "dgvClosedData";
            this.dgvClosedData.ReadOnly = true;
            this.dgvClosedData.RowHeadersVisible = false;
            this.dgvClosedData.RowTemplate.Height = 24;
            this.dgvClosedData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClosedData.Size = new System.Drawing.Size(1086, 378);
            this.dgvClosedData.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Customer";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(489, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Cost Center";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cboQuickTurn);
            this.groupBox2.Controls.Add(this.dgvCustomerServiceRequestsList);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cbo_CostCenter);
            this.groupBox2.Controls.Add(this.cbo_Customer);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(3, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1122, 51);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filter By";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // cboQuickTurn
            // 
            this.cboQuickTurn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQuickTurn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboQuickTurn.FormattingEnabled = true;
            this.cboQuickTurn.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.cboQuickTurn.Location = new System.Drawing.Point(871, 21);
            this.cboQuickTurn.Name = "cboQuickTurn";
            this.cboQuickTurn.Size = new System.Drawing.Size(76, 23);
            this.cboQuickTurn.TabIndex = 8;
            this.cboQuickTurn.SelectedIndexChanged += new System.EventHandler(this.cboQuickTurn_SelectedIndexChanged);
            this.cboQuickTurn.SelectionChangeCommitted += new System.EventHandler(this.cboQuickTurn_SelectionChangeCommitted);
            // 
            // dgvCustomerServiceRequestsList
            // 
            this.dgvCustomerServiceRequestsList.AllowUserToAddRows = false;
            this.dgvCustomerServiceRequestsList.AllowUserToDeleteRows = false;
            this.dgvCustomerServiceRequestsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomerServiceRequestsList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvCustomerServiceRequestsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvCustomerServiceRequestsList.Location = new System.Drawing.Point(993, 18);
            this.dgvCustomerServiceRequestsList.Name = "dgvCustomerServiceRequestsList";
            this.dgvCustomerServiceRequestsList.ReadOnly = true;
            this.dgvCustomerServiceRequestsList.RowHeadersVisible = false;
            this.dgvCustomerServiceRequestsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomerServiceRequestsList.Size = new System.Drawing.Size(24, 19);
            this.dgvCustomerServiceRequestsList.TabIndex = 0;
            this.dgvCustomerServiceRequestsList.Visible = false;
            this.dgvCustomerServiceRequestsList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomerServiceRequestsList_CellContentClick_1);
            this.dgvCustomerServiceRequestsList.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomerServiceRequestsList_CellDoubleClick);
            this.dgvCustomerServiceRequestsList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomerServiceRequestsList_CellDoubleClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(791, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Quick-Turn";
            // 
            // cbo_CostCenter
            // 
            this.cbo_CostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_CostCenter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cbo_CostCenter.FormattingEnabled = true;
            this.cbo_CostCenter.Location = new System.Drawing.Point(569, 18);
            this.cbo_CostCenter.Name = "cbo_CostCenter";
            this.cbo_CostCenter.Size = new System.Drawing.Size(203, 23);
            this.cbo_CostCenter.TabIndex = 6;
            this.cbo_CostCenter.SelectedIndexChanged += new System.EventHandler(this.cbo_CostCenter_SelectedIndexChanged);
            this.cbo_CostCenter.SelectionChangeCommitted += new System.EventHandler(this.cbo_CostCenter_SelectionChangeCommitted);
            // 
            // cbo_Customer
            // 
            this.cbo_Customer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_Customer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cbo_Customer.FormattingEnabled = true;
            this.cbo_Customer.Location = new System.Drawing.Point(75, 18);
            this.cbo_Customer.Name = "cbo_Customer";
            this.cbo_Customer.Size = new System.Drawing.Size(362, 23);
            this.cbo_Customer.TabIndex = 4;
            this.cbo_Customer.SelectedIndexChanged += new System.EventHandler(this.cbo_Customer_SelectedIndexChanged);
            this.cbo_Customer.SelectionChangeCommitted += new System.EventHandler(this.cbo_Customer_SelectionChangeCommitted);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnCreate);
            this.groupBox3.Controls.Add(this.btnEdit);
            this.groupBox3.Location = new System.Drawing.Point(9, 501);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1112, 53);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(563, 19);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 2;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(467, 18);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // CustomerServiceRequestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1137, 560);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "CustomerServiceRequestForm";
            this.Text = "Customer Service Requests";
            this.Load += new System.EventHandler(this.CustomerServiceRequestForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabOpenCSR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenData)).EndInit();
            this.tabInProcessCSR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInProcessData)).EndInit();
            this.tabClosedCSR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClosedData)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerServiceRequestsList)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomDataGridView dgvCustomerServiceRequestsList;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private System.Windows.Forms.Label label1;
        private CustomControls.CustomComboBox cbo_Customer;
        private CustomControls.CustomComboBox cbo_CostCenter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabOpenCSR;
        private System.Windows.Forms.TabPage tabInProcessCSR;
        private System.Windows.Forms.TabPage tabClosedCSR;
        private CustomControls.CustomDataGridView dgvOpenData;
        private CustomControls.CustomDataGridView dgvInProcessData;
        private CustomControls.CustomDataGridView dgvClosedData;
        private CustomControls.CustomComboBox cboQuickTurn;
        private System.Windows.Forms.Label label3;
    }
}