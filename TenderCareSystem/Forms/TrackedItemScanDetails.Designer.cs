namespace TenderCareSystem.Forms
{
    partial class TrackedItemScanDetails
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
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblTitle = new CustomControls.CustomLabel(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblLinenItemName = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblcustomerName = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvTrackedItemsScanned = new CustomControls.CustomDataGridView(this.components);
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.pnlTitle.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrackedItemsScanned)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackColor = System.Drawing.Color.DimGray;
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.ForeColor = System.Drawing.Color.Transparent;
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(787, 44);
            this.pnlTitle.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(96, 1);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(543, 42);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Tracked Items List";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblLinenItemName);
            this.panel1.Controls.Add(this.lblDepartment);
            this.panel1.Controls.Add(this.lblcustomerName);
            this.panel1.Location = new System.Drawing.Point(2, 45);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(783, 148);
            this.panel1.TabIndex = 3;
            // 
            // lblLinenItemName
            // 
            this.lblLinenItemName.AutoEllipsis = true;
            this.lblLinenItemName.BackColor = System.Drawing.SystemColors.Highlight;
            this.lblLinenItemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLinenItemName.ForeColor = System.Drawing.Color.White;
            this.lblLinenItemName.Location = new System.Drawing.Point(257, 76);
            this.lblLinenItemName.Name = "lblLinenItemName";
            this.lblLinenItemName.Size = new System.Drawing.Size(377, 42);
            this.lblLinenItemName.TabIndex = 3;
            this.lblLinenItemName.Text = "Linen Item";
            this.lblLinenItemName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoEllipsis = true;
            this.lblDepartment.BackColor = System.Drawing.SystemColors.Highlight;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.Color.White;
            this.lblDepartment.Location = new System.Drawing.Point(358, 17);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(250, 37);
            this.lblDepartment.TabIndex = 2;
            this.lblDepartment.Text = "Department";
            this.lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblcustomerName
            // 
            this.lblcustomerName.AutoEllipsis = true;
            this.lblcustomerName.BackColor = System.Drawing.SystemColors.Highlight;
            this.lblcustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcustomerName.ForeColor = System.Drawing.Color.White;
            this.lblcustomerName.Location = new System.Drawing.Point(43, 17);
            this.lblcustomerName.Name = "lblcustomerName";
            this.lblcustomerName.Size = new System.Drawing.Size(250, 37);
            this.lblcustomerName.TabIndex = 0;
            this.lblcustomerName.Text = "Customer Name";
            this.lblcustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.panel2.AutoSize = true;
            this.panel2.Controls.Add(this.dgvTrackedItemsScanned);
            this.panel2.Location = new System.Drawing.Point(2, 199);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(782, 318);
            this.panel2.TabIndex = 4;
            // 
            // dgvTrackedItemsScanned
            // 
            this.dgvTrackedItemsScanned.AllowUserToAddRows = false;
            this.dgvTrackedItemsScanned.AllowUserToDeleteRows = false;
            this.dgvTrackedItemsScanned.AllowUserToResizeRows = false;
            this.dgvTrackedItemsScanned.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrackedItemsScanned.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Delete,
            this.Quantity});
            this.dgvTrackedItemsScanned.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvTrackedItemsScanned.Location = new System.Drawing.Point(10, 6);
            this.dgvTrackedItemsScanned.MultiSelect = false;
            this.dgvTrackedItemsScanned.Name = "dgvTrackedItemsScanned";
            this.dgvTrackedItemsScanned.ReadOnly = true;
            this.dgvTrackedItemsScanned.RowHeadersVisible = false;
            this.dgvTrackedItemsScanned.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrackedItemsScanned.Size = new System.Drawing.Size(763, 307);
            this.dgvTrackedItemsScanned.TabIndex = 1;
            this.dgvTrackedItemsScanned.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrackedItemsScanned_CellClick);
            // 
            // Delete
            // 
            this.Delete.HeaderText = "";
            this.Delete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.Delete.Name = "Delete";
            this.Delete.ReadOnly = true;
            this.Delete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Delete.Width = 30;
            // 
            // Quantity
            // 
            this.Quantity.HeaderText = "Qty.";
            this.Quantity.Name = "Quantity";
            this.Quantity.ReadOnly = true;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DimGray;
            this.panel3.Controls.Add(this.btnClose);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.ForeColor = System.Drawing.Color.Transparent;
            this.panel3.Location = new System.Drawing.Point(0, 518);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(787, 44);
            this.panel3.TabIndex = 5;
            // 
            // btnClose
            // 
            this.btnClose.AutoEllipsis = true;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(74)))), ((int)(((byte)(199)))));
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(305, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(165, 36);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // TrackedItemScanDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(787, 562);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlTitle);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TrackedItemScanDetails";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Scan Tracked Items";
            this.Load += new System.EventHandler(this.TrackedItemScanDetails_Load);
            this.pnlTitle.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrackedItemsScanned)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitle;
        private CustomControls.CustomLabel lblTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblcustomerName;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private CustomControls.CustomButton btnClose;
        private System.Windows.Forms.Label lblLinenItemName;
        private CustomControls.CustomDataGridView dgvTrackedItemsScanned;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
    }
}