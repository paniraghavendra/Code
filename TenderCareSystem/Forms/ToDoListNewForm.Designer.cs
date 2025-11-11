namespace TenderCareSystem.Forms
{
    partial class ToDoListNewForm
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
            this.dgvCustomerServiceRequestsList = new CustomControls.CustomDataGridView(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.cbo_CostCenter = new CustomControls.CustomComboBox(this.components);
            this.cbo_Customer = new CustomControls.CustomComboBox(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerServiceRequestsList)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvCustomerServiceRequestsList);
            this.groupBox1.Location = new System.Drawing.Point(3, 62);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1042, 430);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            // 
            // dgvCustomerServiceRequestsList
            // 
            this.dgvCustomerServiceRequestsList.AllowUserToAddRows = false;
            this.dgvCustomerServiceRequestsList.AllowUserToDeleteRows = false;
            this.dgvCustomerServiceRequestsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomerServiceRequestsList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvCustomerServiceRequestsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvCustomerServiceRequestsList.Location = new System.Drawing.Point(6, 10);
            this.dgvCustomerServiceRequestsList.Name = "dgvCustomerServiceRequestsList";
            this.dgvCustomerServiceRequestsList.ReadOnly = true;
            this.dgvCustomerServiceRequestsList.RowHeadersVisible = false;
            this.dgvCustomerServiceRequestsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomerServiceRequestsList.Size = new System.Drawing.Size(1030, 414);
            this.dgvCustomerServiceRequestsList.TabIndex = 0;
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(508, 19);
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
            this.btnEdit.Location = new System.Drawing.Point(376, 19);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Customer";
            // 
            // cbo_CostCenter
            // 
            this.cbo_CostCenter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cbo_CostCenter.FormattingEnabled = true;
            this.cbo_CostCenter.Location = new System.Drawing.Point(569, 18);
            this.cbo_CostCenter.Name = "cbo_CostCenter";
            this.cbo_CostCenter.Size = new System.Drawing.Size(203, 23);
            this.cbo_CostCenter.TabIndex = 6;
            // 
            // cbo_Customer
            // 
            this.cbo_Customer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cbo_Customer.FormattingEnabled = true;
            this.cbo_Customer.Location = new System.Drawing.Point(75, 18);
            this.cbo_Customer.Name = "cbo_Customer";
            this.cbo_Customer.Size = new System.Drawing.Size(362, 23);
            this.cbo_Customer.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(489, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Cost Center";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnCreate);
            this.groupBox3.Controls.Add(this.btnEdit);
            this.groupBox3.Location = new System.Drawing.Point(9, 498);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1036, 53);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cbo_CostCenter);
            this.groupBox2.Controls.Add(this.cbo_Customer);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(3, 10);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1042, 51);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filter By";
            // 
            // ToDoListNewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 560);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Name = "ToDoListNewForm";
            this.Text = "To Do\'s";
            this.Load += new System.EventHandler(this.ToDoListNewForm_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerServiceRequestsList)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomDataGridView dgvCustomerServiceRequestsList;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnEdit;
        private System.Windows.Forms.Label label1;
        private CustomControls.CustomComboBox cbo_CostCenter;
        private CustomControls.CustomComboBox cbo_Customer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}