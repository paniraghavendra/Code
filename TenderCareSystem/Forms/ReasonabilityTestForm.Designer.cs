namespace TenderCareSystem.Forms
{
    partial class ReasonabilityTestForm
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
            this.grpItemDetails = new System.Windows.Forms.GroupBox();
            this.btnShowManifestItemsFor = new CustomControls.CustomButton(this.components);
            this.grpShowManifestItemsFor = new System.Windows.Forms.GroupBox();
            this.rdoThrityDays = new CustomControls.CustomRadioButton(this.components);
            this.rdoNinetyDays = new CustomControls.CustomRadioButton(this.components);
            this.rdoSixtyDays = new CustomControls.CustomRadioButton(this.components);
            this.rdoCurrentDate = new CustomControls.CustomRadioButton(this.components);
            this.dgvItemDetails = new CustomControls.CustomDataGridView(this.components);
            this.colItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtTotalWeight = new CustomControls.CustomTextbox(this.components);
            this.lblTotalWeight = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpItemDetails.SuspendLayout();
            this.grpShowManifestItemsFor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemDetails)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpItemDetails
            // 
            this.grpItemDetails.Controls.Add(this.btnShowManifestItemsFor);
            this.grpItemDetails.Controls.Add(this.grpShowManifestItemsFor);
            this.grpItemDetails.Controls.Add(this.dgvItemDetails);
            this.grpItemDetails.Controls.Add(this.txtTotalWeight);
            this.grpItemDetails.Controls.Add(this.lblTotalWeight);
            this.grpItemDetails.Location = new System.Drawing.Point(12, 12);
            this.grpItemDetails.Name = "grpItemDetails";
            this.grpItemDetails.Size = new System.Drawing.Size(648, 347);
            this.grpItemDetails.TabIndex = 2;
            this.grpItemDetails.TabStop = false;
            // 
            // btnShowManifestItemsFor
            // 
            this.btnShowManifestItemsFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnShowManifestItemsFor.Location = new System.Drawing.Point(18, 294);
            this.btnShowManifestItemsFor.Name = "btnShowManifestItemsFor";
            this.btnShowManifestItemsFor.Size = new System.Drawing.Size(177, 32);
            this.btnShowManifestItemsFor.TabIndex = 34;
            this.btnShowManifestItemsFor.Text = "&Show Manifest Items For";
            //this.btnShowManifestItemsFor.UseVisualStyleBackColor = true;
            // 
            // grpShowManifestItemsFor
            // 
            this.grpShowManifestItemsFor.Controls.Add(this.rdoThrityDays);
            this.grpShowManifestItemsFor.Controls.Add(this.rdoNinetyDays);
            this.grpShowManifestItemsFor.Controls.Add(this.rdoSixtyDays);
            this.grpShowManifestItemsFor.Controls.Add(this.rdoCurrentDate);
            this.grpShowManifestItemsFor.Location = new System.Drawing.Point(231, 283);
            this.grpShowManifestItemsFor.Name = "grpShowManifestItemsFor";
            this.grpShowManifestItemsFor.Size = new System.Drawing.Size(398, 50);
            this.grpShowManifestItemsFor.TabIndex = 32;
            this.grpShowManifestItemsFor.TabStop = false;
            // 
            // rdoThrityDays
            // 
            this.rdoThrityDays.AutoSize = true;
            this.rdoThrityDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoThrityDays.Location = new System.Drawing.Point(125, 18);
            this.rdoThrityDays.Name = "rdoThrityDays";
            this.rdoThrityDays.Size = new System.Drawing.Size(69, 19);
            this.rdoThrityDays.TabIndex = 3;
            this.rdoThrityDays.Text = "30 Days";
            this.rdoThrityDays.UseVisualStyleBackColor = true;
            // 
            // rdoNinetyDays
            // 
            this.rdoNinetyDays.AutoSize = true;
            this.rdoNinetyDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoNinetyDays.Location = new System.Drawing.Point(306, 18);
            this.rdoNinetyDays.Name = "rdoNinetyDays";
            this.rdoNinetyDays.Size = new System.Drawing.Size(69, 19);
            this.rdoNinetyDays.TabIndex = 2;
            this.rdoNinetyDays.Text = "90 Days";
            this.rdoNinetyDays.UseVisualStyleBackColor = true;
            // 
            // rdoSixtyDays
            // 
            this.rdoSixtyDays.AutoSize = true;
            this.rdoSixtyDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoSixtyDays.Location = new System.Drawing.Point(214, 18);
            this.rdoSixtyDays.Name = "rdoSixtyDays";
            this.rdoSixtyDays.Size = new System.Drawing.Size(69, 19);
            this.rdoSixtyDays.TabIndex = 1;
            this.rdoSixtyDays.Text = "60 Days";
            this.rdoSixtyDays.UseVisualStyleBackColor = true;
            // 
            // rdoCurrentDate
            // 
            this.rdoCurrentDate.AutoSize = true;
            this.rdoCurrentDate.Checked = true;
            this.rdoCurrentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoCurrentDate.Location = new System.Drawing.Point(12, 18);
            this.rdoCurrentDate.Name = "rdoCurrentDate";
            this.rdoCurrentDate.Size = new System.Drawing.Size(94, 19);
            this.rdoCurrentDate.TabIndex = 0;
            this.rdoCurrentDate.TabStop = true;
            this.rdoCurrentDate.Text = "Current Date";
            this.rdoCurrentDate.UseVisualStyleBackColor = true;
            // 
            // dgvItemDetails
            // 
            this.dgvItemDetails.AllowUserToAddRows = false;
            this.dgvItemDetails.AllowUserToDeleteRows = false;
            this.dgvItemDetails.AllowUserToResizeRows = false;
            this.dgvItemDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItem,
            this.colWeight,
            this.colPercentage});
            this.dgvItemDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvItemDetails.Location = new System.Drawing.Point(18, 19);
            this.dgvItemDetails.Name = "dgvItemDetails";
            this.dgvItemDetails.ReadOnly = true;
            this.dgvItemDetails.RowHeadersVisible = false;
            this.dgvItemDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItemDetails.Size = new System.Drawing.Size(611, 214);
            this.dgvItemDetails.TabIndex = 4;
            // 
            // colItem
            // 
            this.colItem.HeaderText = "Item";
            this.colItem.Name = "colItem";
            this.colItem.ReadOnly = true;
            this.colItem.Width = 390;
            // 
            // colWeight
            // 
            this.colWeight.HeaderText = "Wt.";
            this.colWeight.Name = "colWeight";
            this.colWeight.ReadOnly = true;
            // 
            // colPercentage
            // 
            this.colPercentage.HeaderText = "Percentage";
            this.colPercentage.Name = "colPercentage";
            this.colPercentage.ReadOnly = true;
            // 
            // txtTotalWeight
            // 
            this.txtTotalWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtTotalWeight.Location = new System.Drawing.Point(408, 254);
            this.txtTotalWeight.Margin = new System.Windows.Forms.Padding(0);
            this.txtTotalWeight.Name = "txtTotalWeight";
            this.txtTotalWeight.Size = new System.Drawing.Size(107, 21);
            this.txtTotalWeight.TabIndex = 1;
            // 
            // lblTotalWeight
            // 
            this.lblTotalWeight.AutoSize = true;
            this.lblTotalWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTotalWeight.Location = new System.Drawing.Point(320, 257);
            this.lblTotalWeight.Name = "lblTotalWeight";
            this.lblTotalWeight.Size = new System.Drawing.Size(60, 15);
            this.lblTotalWeight.TabIndex = 0;
            this.lblTotalWeight.Text = "Total Wt. :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 365);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(648, 55);
            this.grpButtons.TabIndex = 3;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(327, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(246, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            // 
            // ReasonabilityTestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(675, 436);
            this.Controls.Add(this.grpItemDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReasonabilityTestForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reasonability Test";
            this.Load += new System.EventHandler(this.ReasonabilityTestForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ReasonabilityTestForm_KeyPress);
            this.grpItemDetails.ResumeLayout(false);
            this.grpItemDetails.PerformLayout();
            this.grpShowManifestItemsFor.ResumeLayout(false);
            this.grpShowManifestItemsFor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemDetails)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpItemDetails;
        private CustomControls.CustomTextbox txtTotalWeight;
        private CustomControls.CustomLabel lblTotalWeight;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomDataGridView dgvItemDetails;
        private System.Windows.Forms.GroupBox grpShowManifestItemsFor;
        private CustomControls.CustomRadioButton rdoNinetyDays;
        private CustomControls.CustomRadioButton rdoSixtyDays;
        private CustomControls.CustomRadioButton rdoCurrentDate;
        private CustomControls.CustomButton btnShowManifestItemsFor;
        private CustomControls.CustomRadioButton rdoThrityDays;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercentage;
    }
}