namespace TenderCareSystem
{
    partial class ActivateEmailingForm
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
            this.panel4 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvReportsList = new CustomControls.CustomDataGridView(this.components);
            this.chkMailStatus = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.grpbxCustomerSelection = new System.Windows.Forms.GroupBox();
            this.chkSelectAll = new CustomControls.CustomCheckBox(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnUpdate = new CustomControls.CustomButton(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportsList)).BeginInit();
            this.grpbxCustomerSelection.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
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
            this.panel1.Size = new System.Drawing.Size(379, 349);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.Control;
            this.panel4.Controls.Add(this.groupBox1);
            this.panel4.Controls.Add(this.grpbxCustomerSelection);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 34);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(379, 281);
            this.panel4.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.tlpRowLable);
            this.groupBox1.Controls.Add(this.dgvReportsList);
            this.groupBox1.Location = new System.Drawing.Point(2, 50);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(371, 227);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Reports List";
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(206, -7);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(156, 21);
            this.tlpRowLable.TabIndex = 5;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(3, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(150, 21);
            this.lblRowsOutOf.TabIndex = 3;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvReportsList
            // 
            this.dgvReportsList.AllowUserToAddRows = false;
            this.dgvReportsList.AllowUserToDeleteRows = false;
            this.dgvReportsList.AllowUserToResizeRows = false;
            this.dgvReportsList.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvReportsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReportsList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkMailStatus});
            this.dgvReportsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvReportsList.Location = new System.Drawing.Point(6, 17);
            this.dgvReportsList.Name = "dgvReportsList";
            this.dgvReportsList.RowHeadersVisible = false;
            this.dgvReportsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvReportsList.Size = new System.Drawing.Size(674, 202);
            this.dgvReportsList.TabIndex = 0;
            // 
            // chkMailStatus
            // 
            this.chkMailStatus.HeaderText = "Email Sending Status";
            this.chkMailStatus.Name = "chkMailStatus";
            // 
            // grpbxCustomerSelection
            // 
            this.grpbxCustomerSelection.BackColor = System.Drawing.SystemColors.Control;
            this.grpbxCustomerSelection.Controls.Add(this.chkSelectAll);
            this.grpbxCustomerSelection.Controls.Add(this.cboStatus);
            this.grpbxCustomerSelection.Controls.Add(this.lblStatus);
            this.grpbxCustomerSelection.Controls.Add(this.cboCustomer);
            this.grpbxCustomerSelection.Controls.Add(this.lblCustomer);
            this.grpbxCustomerSelection.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxCustomerSelection.Location = new System.Drawing.Point(6, 2);
            this.grpbxCustomerSelection.Name = "grpbxCustomerSelection";
            this.grpbxCustomerSelection.Size = new System.Drawing.Size(367, 46);
            this.grpbxCustomerSelection.TabIndex = 0;
            this.grpbxCustomerSelection.TabStop = false;
            this.grpbxCustomerSelection.Text = "Select Customer";
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.AutoSize = true;
            this.chkSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkSelectAll.Location = new System.Drawing.Point(512, 19);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(76, 19);
            this.chkSelectAll.TabIndex = 38;
            this.chkSelectAll.Text = "&Select All";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            this.chkSelectAll.Visible = false;
            // 
            // cboStatus
            // 
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "<ALL>",
            "Active",
            "Inactive"});
            this.cboStatus.Location = new System.Drawing.Point(369, 17);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(121, 23);
            this.cboStatus.TabIndex = 37;
            this.cboStatus.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(308, 22);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(59, 15);
            this.lblStatus.TabIndex = 36;
            this.lblStatus.Text = "Status : ";
            this.lblStatus.Visible = false;
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(86, 17);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(209, 23);
            this.cboCustomer.TabIndex = 35;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.Location = new System.Drawing.Point(6, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(80, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer : ";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Gray;
            this.panel3.Controls.Add(this.btnClose);
            this.panel3.Controls.Add(this.btnUpdate);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 315);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(379, 34);
            this.panel3.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(197, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "C&lose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUpdate.Location = new System.Drawing.Point(106, 6);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 0;
            this.btnUpdate.Text = "&Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(this.customLabel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(379, 34);
            this.panel2.TabIndex = 0;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Bold);
            this.customLabel1.ForeColor = System.Drawing.Color.White;
            this.customLabel1.Location = new System.Drawing.Point(29, 5);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(321, 24);
            this.customLabel1.TabIndex = 0;
            this.customLabel1.Text = "Activate Customer Wise Report Emailing";
            // 
            // ActivateEmailingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 349);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ActivateEmailingForm";
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Activate Report Emailing ";
            this.Load += new System.EventHandler(this.ActivateEmailingForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportsList)).EndInit();
            this.grpbxCustomerSelection.ResumeLayout(false);
            this.grpbxCustomerSelection.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox grpbxCustomerSelection;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomComboBox cboCustomer;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomDataGridView dgvReportsList;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnUpdate;
        private CustomControls.CustomCheckBox chkSelectAll;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkMailStatus;
    }
}