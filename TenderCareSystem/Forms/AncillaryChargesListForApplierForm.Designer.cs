namespace TenderCareSystem.Forms
{
    partial class AncillaryChargesListForApplierForm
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
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpAncillaryChargesList = new System.Windows.Forms.GroupBox();
            this.txtQuantity = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.lblQuantity = new CustomControls.CustomLabel(this.components);
            this.dgvAncillaryChargesList = new CustomControls.CustomDataGridView(this.components);
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.grpButtons.SuspendLayout();
            this.grpAncillaryChargesList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAncillaryChargesList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 374);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(487, 53);
            this.grpButtons.TabIndex = 7;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(246, 18);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(165, 18);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpAncillaryChargesList
            // 
            this.grpAncillaryChargesList.Controls.Add(this.txtQuantity);
            this.grpAncillaryChargesList.Controls.Add(this.lblQuantity);
            this.grpAncillaryChargesList.Controls.Add(this.dgvAncillaryChargesList);
            this.grpAncillaryChargesList.Location = new System.Drawing.Point(12, 12);
            this.grpAncillaryChargesList.Name = "grpAncillaryChargesList";
            this.grpAncillaryChargesList.Size = new System.Drawing.Size(487, 356);
            this.grpAncillaryChargesList.TabIndex = 6;
            this.grpAncillaryChargesList.TabStop = false;
            // 
            // txtQuantity
            // 
            this.txtQuantity.DecimalAfter = 4;
            this.txtQuantity.DecimalBefore = 0;
            this.txtQuantity.Location = new System.Drawing.Point(365, 79);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(108, 20);
            this.txtQuantity.TabIndex = 9;
            this.txtQuantity.Text = "0";
            this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);
            this.txtQuantity.Leave += new System.EventHandler(this.txtQuantity_Leave);
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantity.Location = new System.Drawing.Point(305, 82);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(57, 15);
            this.lblQuantity.TabIndex = 8;
            this.lblQuantity.Text = "Quantity :";
            // 
            // dgvAncillaryChargesList
            // 
            this.dgvAncillaryChargesList.AllowUserToAddRows = false;
            this.dgvAncillaryChargesList.AllowUserToDeleteRows = false;
            this.dgvAncillaryChargesList.AllowUserToResizeRows = false;
            this.dgvAncillaryChargesList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAncillaryChargesList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Delete});
            this.dgvAncillaryChargesList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvAncillaryChargesList.Location = new System.Drawing.Point(17, 21);
            this.dgvAncillaryChargesList.MultiSelect = false;
            this.dgvAncillaryChargesList.Name = "dgvAncillaryChargesList";
            this.dgvAncillaryChargesList.ReadOnly = true;
            this.dgvAncillaryChargesList.RowHeadersVisible = false;
            this.dgvAncillaryChargesList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAncillaryChargesList.Size = new System.Drawing.Size(272, 316);
            this.dgvAncillaryChargesList.TabIndex = 0;
            this.dgvAncillaryChargesList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAncillaryChargesList_CellClick);
            this.dgvAncillaryChargesList.SelectionChanged += new System.EventHandler(this.dgvAncillaryChargesList_SelectionChanged);
            // 
            // Delete
            // 
            this.Delete.HeaderText = "";
            this.Delete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.Delete.Name = "Delete";
            this.Delete.ReadOnly = true;
            this.Delete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Delete.Width = 35;
            // 
            // AncillaryChargesListForApplierForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(513, 440);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpAncillaryChargesList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AncillaryChargesListForApplierForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ancillary Charges";
            this.Load += new System.EventHandler(this.AncillaryChargesListForApplierForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AncillaryChargesListForApplierForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpAncillaryChargesList.ResumeLayout(false);
            this.grpAncillaryChargesList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAncillaryChargesList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpAncillaryChargesList;
        private CustomControls.CustomDataGridView dgvAncillaryChargesList;
        private CustomControls.CustomLabel lblQuantity;
        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtQuantity;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
    }
}