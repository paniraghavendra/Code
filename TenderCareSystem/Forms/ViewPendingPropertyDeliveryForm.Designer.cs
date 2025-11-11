namespace TenderCareSystem.Forms
{
    partial class ViewPendingPropertyDeliveryForm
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
            this.grpPendingDiscardDelivery = new System.Windows.Forms.GroupBox();
            this.dgvPendingDiscardDelivery = new CustomControls.CustomDataGridView(this.components);
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPropertyDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.customerDeliverToNameLookupTextBox1 = new TenderCareSystem.LookupControls.CustomerDeliverToNameLookupTextBox();
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnAddPropertiesToManifest = new CustomControls.CustomButton(this.components);
            this.grpPendingDiscardDelivery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingDiscardDelivery)).BeginInit();
            this.grpFilter.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPendingDiscardDelivery
            // 
            this.grpPendingDiscardDelivery.Controls.Add(this.dgvPendingDiscardDelivery);
            this.grpPendingDiscardDelivery.Location = new System.Drawing.Point(12, 72);
            this.grpPendingDiscardDelivery.Name = "grpPendingDiscardDelivery";
            this.grpPendingDiscardDelivery.Size = new System.Drawing.Size(797, 355);
            this.grpPendingDiscardDelivery.TabIndex = 1;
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
            this.colCustomer,
            this.colPropertyDescription,
            this.colNote,
            this.colDateTime});
            this.dgvPendingDiscardDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPendingDiscardDelivery.Location = new System.Drawing.Point(16, 21);
            this.dgvPendingDiscardDelivery.Name = "dgvPendingDiscardDelivery";
            this.dgvPendingDiscardDelivery.ReadOnly = true;
            this.dgvPendingDiscardDelivery.RowHeadersVisible = false;
            this.dgvPendingDiscardDelivery.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingDiscardDelivery.Size = new System.Drawing.Size(764, 319);
            this.dgvPendingDiscardDelivery.TabIndex = 0;
            // 
            // colSelect
            // 
            this.colSelect.HeaderText = "";
            this.colSelect.Name = "colSelect";
            this.colSelect.ReadOnly = true;
            this.colSelect.Width = 25;
            // 
            // colCustomer
            // 
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.Name = "colCustomer";
            this.colCustomer.ReadOnly = true;
            this.colCustomer.Width = 200;
            // 
            // colPropertyDescription
            // 
            this.colPropertyDescription.HeaderText = "Property Description";
            this.colPropertyDescription.Name = "colPropertyDescription";
            this.colPropertyDescription.ReadOnly = true;
            this.colPropertyDescription.Width = 220;
            // 
            // colNote
            // 
            this.colNote.HeaderText = "Note";
            this.colNote.Name = "colNote";
            this.colNote.ReadOnly = true;
            this.colNote.Width = 190;
            // 
            // colDateTime
            // 
            this.colDateTime.HeaderText = "Date Time";
            this.colDateTime.Name = "colDateTime";
            this.colDateTime.ReadOnly = true;
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.customerDeliverToNameLookupTextBox1);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(797, 53);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // customerDeliverToNameLookupTextBox1
            // 
            this.customerDeliverToNameLookupTextBox1.BackColor = System.Drawing.SystemColors.Window;
            this.customerDeliverToNameLookupTextBox1.EnsureExists = true;
            this.customerDeliverToNameLookupTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerDeliverToNameLookupTextBox1.IsDropDownPopulated = false;
            this.customerDeliverToNameLookupTextBox1.Location = new System.Drawing.Point(266, 19);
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
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(196, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Customer :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnAddPropertiesToManifest);
            this.grpButtons.Location = new System.Drawing.Point(9, 433);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(800, 55);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(428, 19);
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
            this.btnAddPropertiesToManifest.Size = new System.Drawing.Size(121, 23);
            this.btnAddPropertiesToManifest.TabIndex = 0;
            this.btnAddPropertiesToManifest.Text = "&Add To Manifest";
            //this.btnAddPropertiesToManifest.UseVisualStyleBackColor = true;
            // 
            // ViewPendingPropertyDeliveryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(825, 505);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpPendingDiscardDelivery);
            this.Controls.Add(this.grpFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ViewPendingPropertyDeliveryForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pending Property Delivery";
            this.Load += new System.EventHandler(this.ViewPendingPropertyDeliveryForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ViewPendingPropertyDeliveryForm_KeyPress);
            this.grpPendingDiscardDelivery.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingDiscardDelivery)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPendingDiscardDelivery;
        private CustomControls.CustomDataGridView dgvPendingDiscardDelivery;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomLabel lblCustomer;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnAddPropertiesToManifest;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPropertyDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDateTime;
        private LookupControls.CustomerDeliverToNameLookupTextBox customerDeliverToNameLookupTextBox1;
    }
}