namespace TenderCareSystem.Forms
{
    partial class RemoveLinenFromCirculationForm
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
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.grpItemList = new System.Windows.Forms.GroupBox();
            this.btnSelectItems = new CustomControls.CustomButton(this.components);
            this.dgvItemList = new CustomControls.CustomDataGridView(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.grpQuantityBy = new System.Windows.Forms.GroupBox();
            this.rdoBoth = new CustomControls.CustomRadioButton(this.components);
            this.rdoCount = new CustomControls.CustomRadioButton(this.components);
            this.rdoWeight = new CustomControls.CustomRadioButton(this.components);
            this.lblQuantityBy = new CustomControls.CustomLabel(this.components);
            this.txtQuantity = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.lblQuantity = new CustomControls.CustomLabel(this.components);
            this.lblWeight = new CustomControls.CustomLabel(this.components);
            this.grpItemDetails = new System.Windows.Forms.GroupBox();
            this.txtWeight = new CustomControls.CustomTextbox(this.components);
            this.grpItemList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemList)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.grpQuantityBy.SuspendLayout();
            this.grpItemDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(85, 20);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(313, 23);
            this.cboCustomer.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(460, 20);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(13, 23);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // grpItemList
            // 
            this.grpItemList.Controls.Add(this.btnSelectItems);
            this.grpItemList.Controls.Add(this.dgvItemList);
            this.grpItemList.Controls.Add(this.cboCustomer);
            this.grpItemList.Controls.Add(this.lblCustomer);
            this.grpItemList.Location = new System.Drawing.Point(12, 17);
            this.grpItemList.Name = "grpItemList";
            this.grpItemList.Size = new System.Drawing.Size(499, 259);
            this.grpItemList.TabIndex = 0;
            this.grpItemList.TabStop = false;
            // 
            // btnSelectItems
            // 
            this.btnSelectItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectItems.Location = new System.Drawing.Point(411, 201);
            this.btnSelectItems.Name = "btnSelectItems";
            this.btnSelectItems.Size = new System.Drawing.Size(75, 45);
            this.btnSelectItems.TabIndex = 3;
            this.btnSelectItems.Text = "&Select Items";
            //this.btnSelectItems.UseVisualStyleBackColor = true;
            this.btnSelectItems.Click += new System.EventHandler(this.btnSelectItems_Click);
            // 
            // dgvItemList
            // 
            this.dgvItemList.AllowUserToAddRows = false;
            this.dgvItemList.AllowUserToDeleteRows = false;
            this.dgvItemList.AllowUserToResizeRows = false;
            this.dgvItemList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvItemList.Location = new System.Drawing.Point(16, 53);
            this.dgvItemList.Name = "dgvItemList";
            this.dgvItemList.ReadOnly = true;
            this.dgvItemList.RowHeadersVisible = false;
            this.dgvItemList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItemList.Size = new System.Drawing.Size(382, 193);
            this.dgvItemList.TabIndex = 2;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 283);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(914, 55);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(379, 20);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(91, 110);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(293, 130);
            this.txtNotes.TabIndex = 6;
            // 
            // grpQuantityBy
            // 
            this.grpQuantityBy.Controls.Add(this.rdoBoth);
            this.grpQuantityBy.Controls.Add(this.rdoCount);
            this.grpQuantityBy.Controls.Add(this.rdoWeight);
            this.grpQuantityBy.Location = new System.Drawing.Point(91, 16);
            this.grpQuantityBy.Name = "grpQuantityBy";
            this.grpQuantityBy.Size = new System.Drawing.Size(238, 43);
            this.grpQuantityBy.TabIndex = 1;
            this.grpQuantityBy.TabStop = false;
            // 
            // rdoBoth
            // 
            this.rdoBoth.AutoSize = true;
            this.rdoBoth.Checked = true;
            this.rdoBoth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoBoth.Location = new System.Drawing.Point(11, 15);
            this.rdoBoth.Name = "rdoBoth";
            this.rdoBoth.Size = new System.Drawing.Size(50, 19);
            this.rdoBoth.TabIndex = 0;
            this.rdoBoth.TabStop = true;
            this.rdoBoth.Text = "Both";
            this.rdoBoth.UseVisualStyleBackColor = true;
            // 
            // rdoCount
            // 
            this.rdoCount.AutoSize = true;
            this.rdoCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoCount.Location = new System.Drawing.Point(170, 15);
            this.rdoCount.Name = "rdoCount";
            this.rdoCount.Size = new System.Drawing.Size(57, 19);
            this.rdoCount.TabIndex = 2;
            this.rdoCount.Text = "Count";
            this.rdoCount.UseVisualStyleBackColor = true;
            // 
            // rdoWeight
            // 
            this.rdoWeight.AutoSize = true;
            this.rdoWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoWeight.Location = new System.Drawing.Point(91, 15);
            this.rdoWeight.Name = "rdoWeight";
            this.rdoWeight.Size = new System.Drawing.Size(42, 19);
            this.rdoWeight.TabIndex = 1;
            this.rdoWeight.Text = "Wt.";
            this.rdoWeight.UseVisualStyleBackColor = true;
            // 
            // lblQuantityBy
            // 
            this.lblQuantityBy.AutoSize = true;
            this.lblQuantityBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantityBy.Location = new System.Drawing.Point(15, 32);
            this.lblQuantityBy.Name = "lblQuantityBy";
            this.lblQuantityBy.Size = new System.Drawing.Size(73, 15);
            this.lblQuantityBy.TabIndex = 0;
            this.lblQuantityBy.Text = "Quantity By :";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtQuantity.Location = new System.Drawing.Point(273, 74);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(111, 21);
            this.txtQuantity.TabIndex = 4;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(43, 113);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 5;
            this.lblNotes.Text = "Notes :";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantity.Location = new System.Drawing.Point(236, 74);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(33, 15);
            this.lblQuantity.TabIndex = 3;
            this.lblQuantity.Text = "Qty. :";
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeight.Location = new System.Drawing.Point(58, 74);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(30, 15);
            this.lblWeight.TabIndex = 2;
            this.lblWeight.Text = "Wt. :";
            // 
            // grpItemDetails
            // 
            this.grpItemDetails.Controls.Add(this.txtWeight);
            this.grpItemDetails.Controls.Add(this.lblQuantityBy);
            this.grpItemDetails.Controls.Add(this.txtNotes);
            this.grpItemDetails.Controls.Add(this.lblWeight);
            this.grpItemDetails.Controls.Add(this.grpQuantityBy);
            this.grpItemDetails.Controls.Add(this.lblQuantity);
            this.grpItemDetails.Controls.Add(this.lblNotes);
            this.grpItemDetails.Controls.Add(this.txtQuantity);
            this.grpItemDetails.Location = new System.Drawing.Point(526, 17);
            this.grpItemDetails.Name = "grpItemDetails";
            this.grpItemDetails.Size = new System.Drawing.Size(400, 259);
            this.grpItemDetails.TabIndex = 1;
            this.grpItemDetails.TabStop = false;
            // 
            // txtWeight
            // 
            this.txtWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWeight.Location = new System.Drawing.Point(91, 74);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(0);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(111, 21);
            this.txtWeight.TabIndex = 7;
            // 
            // RemoveLinenFromCirculationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(942, 354);
            this.Controls.Add(this.grpItemDetails);
            this.Controls.Add(this.grpItemList);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RemoveLinenFromCirculationForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Remove Linen From Circulation";
            this.Load += new System.EventHandler(this.InventoryRemoveLinenFromCirculationForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InventoryRemoveLinenFromCirculationForm_KeyPress);
            this.grpItemList.ResumeLayout(false);
            this.grpItemList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemList)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.grpQuantityBy.ResumeLayout(false);
            this.grpQuantityBy.PerformLayout();
            this.grpItemDetails.ResumeLayout(false);
            this.grpItemDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomLabel lblCustomer;
        private System.Windows.Forms.GroupBox grpItemList;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomDataGridView dgvItemList;
        private CustomControls.CustomTextbox txtNotes;
        private System.Windows.Forms.GroupBox grpQuantityBy;
        private CustomControls.CustomRadioButton rdoBoth;
        private CustomControls.CustomRadioButton rdoCount;
        private CustomControls.CustomRadioButton rdoWeight;
        private CustomControls.CustomLabel lblQuantityBy;
        private CustomControls.CustomTextbox txtQuantity;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomLabel lblQuantity;
        private CustomControls.CustomLabel lblWeight;
        private System.Windows.Forms.GroupBox grpItemDetails;
        private CustomControls.CustomButton btnSelectItems;
        private CustomControls.CustomTextbox txtWeight;




    }
}