namespace TenderCareSystem.Forms
{
    partial class AncillaryChargesCustomerwiseForm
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
            this.txtCharge = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.lblCharge = new CustomControls.CustomLabel(this.components);
            this.dgvAncillaryChargesList = new CustomControls.CustomDataGridView(this.components);
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpAncillaryChargesList = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAncillaryChargesList)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.grpAncillaryChargesList.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtCharge
            // 
            this.txtCharge.DecimalAfter = 0;
            this.txtCharge.DecimalBefore = 0;
            this.txtCharge.Location = new System.Drawing.Point(365, 79);
            this.txtCharge.Name = "txtCharge";
            this.txtCharge.Size = new System.Drawing.Size(108, 20);
            this.txtCharge.TabIndex = 9;
            this.txtCharge.Text = "0";
            this.txtCharge.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCharge.TextChanged += new System.EventHandler(this.txtCharge_TextChanged);
            // 
            // lblCharge
            // 
            this.lblCharge.AutoSize = true;
            this.lblCharge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCharge.Location = new System.Drawing.Point(305, 82);
            this.lblCharge.Name = "lblCharge";
            this.lblCharge.Size = new System.Drawing.Size(53, 15);
            this.lblCharge.TabIndex = 8;
            this.lblCharge.Text = "Charge :";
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
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 374);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(487, 53);
            this.grpButtons.TabIndex = 9;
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
            this.grpAncillaryChargesList.Controls.Add(this.txtCharge);
            this.grpAncillaryChargesList.Controls.Add(this.lblCharge);
            this.grpAncillaryChargesList.Controls.Add(this.dgvAncillaryChargesList);
            this.grpAncillaryChargesList.Location = new System.Drawing.Point(12, 12);
            this.grpAncillaryChargesList.Name = "grpAncillaryChargesList";
            this.grpAncillaryChargesList.Size = new System.Drawing.Size(487, 356);
            this.grpAncillaryChargesList.TabIndex = 8;
            this.grpAncillaryChargesList.TabStop = false;
            // 
            // AncillaryChargesCustomerwiseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(514, 441);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpAncillaryChargesList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AncillaryChargesCustomerwiseForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customerwise Ancillary Charges";
            this.Load += new System.EventHandler(this.AncillaryChargesCustomerwiseForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AncillaryChargesCustomerwiseForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAncillaryChargesList)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.grpAncillaryChargesList.ResumeLayout(false);
            this.grpAncillaryChargesList.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtCharge;
        private CustomControls.CustomLabel lblCharge;
        private CustomControls.CustomDataGridView dgvAncillaryChargesList;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpAncillaryChargesList;
    }
}