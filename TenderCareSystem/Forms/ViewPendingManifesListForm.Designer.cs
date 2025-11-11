namespace TenderCareSystem.Forms
{
    partial class ViewPendingManifesListForm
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
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnAddPropertiesToManifest = new CustomControls.CustomButton(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.grpPendingDiscardDelivery = new System.Windows.Forms.GroupBox();
            this.dgvPendingDiscardDelivery = new CustomControls.CustomDataGridView(this.components);
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddedDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBillingMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLinenItemCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLinenItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrossWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTareWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.customerDeliverToNameLookupTextBox1 = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.grpButtons.SuspendLayout();
            this.grpPendingDiscardDelivery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingDiscardDelivery)).BeginInit();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnAddPropertiesToManifest);
            this.grpButtons.Location = new System.Drawing.Point(9, 433);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(803, 55);
            this.grpButtons.TabIndex = 5;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(430, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(72, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAddPropertiesToManifest
            // 
            this.btnAddPropertiesToManifest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddPropertiesToManifest.Location = new System.Drawing.Point(301, 19);
            this.btnAddPropertiesToManifest.Name = "btnAddPropertiesToManifest";
            this.btnAddPropertiesToManifest.Size = new System.Drawing.Size(123, 23);
            this.btnAddPropertiesToManifest.TabIndex = 0;
            this.btnAddPropertiesToManifest.Text = "&Add To Manifest";
            //this.btnAddPropertiesToManifest.UseVisualStyleBackColor = true;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(198, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Customer :";
            // 
            // grpPendingDiscardDelivery
            // 
            this.grpPendingDiscardDelivery.Controls.Add(this.dgvPendingDiscardDelivery);
            this.grpPendingDiscardDelivery.Location = new System.Drawing.Point(12, 72);
            this.grpPendingDiscardDelivery.Name = "grpPendingDiscardDelivery";
            this.grpPendingDiscardDelivery.Size = new System.Drawing.Size(800, 355);
            this.grpPendingDiscardDelivery.TabIndex = 4;
            this.grpPendingDiscardDelivery.TabStop = false;
            // 
            // dgvPendingDiscardDelivery
            // 
            this.dgvPendingDiscardDelivery.AllowUserToAddRows = false;
            this.dgvPendingDiscardDelivery.AllowUserToDeleteRows = false;
            this.dgvPendingDiscardDelivery.AllowUserToResizeRows = false;
            this.dgvPendingDiscardDelivery.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingDiscardDelivery.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSelect,
            this.colCart,
            this.colAddedDateTime,
            this.colCustomer,
            this.colBillingMethod,
            this.colLinenItemCategory,
            this.colLinenItem,
            this.colGrossWeight,
            this.colTareWeight,
            this.colNetWeight,
            this.colCount});
            this.dgvPendingDiscardDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPendingDiscardDelivery.Location = new System.Drawing.Point(18, 19);
            this.dgvPendingDiscardDelivery.Name = "dgvPendingDiscardDelivery";
            this.dgvPendingDiscardDelivery.ReadOnly = true;
            this.dgvPendingDiscardDelivery.RowHeadersVisible = false;
            this.dgvPendingDiscardDelivery.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingDiscardDelivery.Size = new System.Drawing.Size(765, 319);
            this.dgvPendingDiscardDelivery.TabIndex = 0;
            // 
            // colSelect
            // 
            this.colSelect.HeaderText = "";
            this.colSelect.Name = "colSelect";
            this.colSelect.ReadOnly = true;
            this.colSelect.Width = 25;
            // 
            // colCart
            // 
            this.colCart.HeaderText = "Cart";
            this.colCart.Name = "colCart";
            this.colCart.ReadOnly = true;
            this.colCart.Width = 50;
            // 
            // colAddedDateTime
            // 
            this.colAddedDateTime.HeaderText = "Added Date And Time";
            this.colAddedDateTime.Name = "colAddedDateTime";
            this.colAddedDateTime.ReadOnly = true;
            // 
            // colCustomer
            // 
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.Name = "colCustomer";
            this.colCustomer.ReadOnly = true;
            // 
            // colBillingMethod
            // 
            this.colBillingMethod.HeaderText = "Billing Method";
            this.colBillingMethod.Name = "colBillingMethod";
            this.colBillingMethod.ReadOnly = true;
            this.colBillingMethod.Width = 60;
            // 
            // colLinenItemCategory
            // 
            this.colLinenItemCategory.HeaderText = "Linen Item Category";
            this.colLinenItemCategory.Name = "colLinenItemCategory";
            this.colLinenItemCategory.ReadOnly = true;
            this.colLinenItemCategory.Width = 75;
            // 
            // colLinenItem
            // 
            this.colLinenItem.HeaderText = "Linen Item";
            this.colLinenItem.Name = "colLinenItem";
            this.colLinenItem.ReadOnly = true;
            this.colLinenItem.Width = 65;
            // 
            // colGrossWeight
            // 
            this.colGrossWeight.HeaderText = "Gross Wt.";
            this.colGrossWeight.Name = "colGrossWeight";
            this.colGrossWeight.ReadOnly = true;
            this.colGrossWeight.Width = 70;
            // 
            // colTareWeight
            // 
            this.colTareWeight.HeaderText = "Tare Wt.";
            this.colTareWeight.Name = "colTareWeight";
            this.colTareWeight.ReadOnly = true;
            this.colTareWeight.Width = 70;
            // 
            // colNetWeight
            // 
            this.colNetWeight.HeaderText = "Net Wt.";
            this.colNetWeight.Name = "colNetWeight";
            this.colNetWeight.ReadOnly = true;
            this.colNetWeight.Width = 70;
            // 
            // colCount
            // 
            this.colCount.HeaderText = "Count";
            this.colCount.Name = "colCount";
            this.colCount.ReadOnly = true;
            this.colCount.Width = 50;
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.customerDeliverToNameLookupTextBox1);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(800, 53);
            this.grpFilter.TabIndex = 3;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // customerDeliverToNameLookupTextBox1
            // 
            this.customerDeliverToNameLookupTextBox1.BackColor = System.Drawing.SystemColors.Window;
            this.customerDeliverToNameLookupTextBox1.EnsureExists = true;
            this.customerDeliverToNameLookupTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerDeliverToNameLookupTextBox1.IsDropDownPopulated = false;
            this.customerDeliverToNameLookupTextBox1.Location = new System.Drawing.Point(268, 19);
            this.customerDeliverToNameLookupTextBox1.LookupDropDownSize = new System.Drawing.Size(335, 190);
            this.customerDeliverToNameLookupTextBox1.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.customerDeliverToNameLookupTextBox1.LookupParameter = null;
            this.customerDeliverToNameLookupTextBox1.MaxLength = 256;
            this.customerDeliverToNameLookupTextBox1.MinimumCharsForSearch = 0;
            this.customerDeliverToNameLookupTextBox1.Name = "customerDeliverToNameLookupTextBox1";
            this.customerDeliverToNameLookupTextBox1.ReturnValueColumnIndex = 0;
            this.customerDeliverToNameLookupTextBox1.Size = new System.Drawing.Size(335, 20);
            this.customerDeliverToNameLookupTextBox1.TabIndex = 12;
            // 
            // ViewPendingManifesListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 503);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpPendingDiscardDelivery);
            this.Controls.Add(this.grpFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ViewPendingManifesListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pending Manifest List";
            this.Load += new System.EventHandler(this.PendingManifesListForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.PendingManifesListForm_KeyPress);
            this.grpButtons.ResumeLayout(false);
            this.grpPendingDiscardDelivery.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingDiscardDelivery)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnAddPropertiesToManifest;
        private CustomControls.CustomLabel lblCustomer;
        private System.Windows.Forms.GroupBox grpPendingDiscardDelivery;
        private CustomControls.CustomDataGridView dgvPendingDiscardDelivery;
        private System.Windows.Forms.GroupBox grpFilter;
        private LookupControls.CustomerDeliverToNameLookupTextBox customerDeliverToNameLookupTextBox1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddedDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBillingMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLinenItemCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLinenItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrossWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTareWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCount;

    }
}