namespace TenderCareSystem.Forms
{
    partial class DiscardForm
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
            this.grpItemList = new System.Windows.Forms.GroupBox();
            this.btnSelectItems = new CustomControls.CustomButton(this.components);
            this.dgvItemList = new CustomControls.CustomDataGridView(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.txtWeight = new CustomControls.CustomTextbox(this.components);
            this.grpItemDetails = new System.Windows.Forms.GroupBox();
            this.lblQuantityBy = new CustomControls.CustomLabel(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.lblWeight = new CustomControls.CustomLabel(this.components);
            this.grpQuantityBy = new System.Windows.Forms.GroupBox();
            this.rdoCount = new CustomControls.CustomRadioButton(this.components);
            this.rdoWeight = new CustomControls.CustomRadioButton(this.components);
            this.lblQuantity = new CustomControls.CustomLabel(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.txtQuantity = new CustomControls.CustomTextbox(this.components);
            this.grpButtons.SuspendLayout();
            this.grpItemList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemList)).BeginInit();
            this.grpItemDetails.SuspendLayout();
            this.grpQuantityBy.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 278);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(914, 55);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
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
            // grpItemList
            // 
            this.grpItemList.Controls.Add(this.btnSelectItems);
            this.grpItemList.Controls.Add(this.dgvItemList);
            this.grpItemList.Controls.Add(this.cboCustomer);
            this.grpItemList.Controls.Add(this.lblCustomer);
            this.grpItemList.Location = new System.Drawing.Point(12, 12);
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
            this.btnSelectItems.Text = "Select Items";
            //this.btnSelectItems.UseVisualStyleBackColor = true;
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
            // txtWeight
            // 
            this.txtWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWeight.Location = new System.Drawing.Point(91, 74);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(0);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(111, 21);
            this.txtWeight.TabIndex = 7;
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
            this.grpItemDetails.Location = new System.Drawing.Point(526, 12);
            this.grpItemDetails.Name = "grpItemDetails";
            this.grpItemDetails.Size = new System.Drawing.Size(400, 259);
            this.grpItemDetails.TabIndex = 1;
            this.grpItemDetails.TabStop = false;
            // 
            // lblQuantityBy
            // 
            this.lblQuantityBy.AutoSize = true;
            this.lblQuantityBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantityBy.Location = new System.Drawing.Point(12, 32);
            this.lblQuantityBy.Name = "lblQuantityBy";
            this.lblQuantityBy.Size = new System.Drawing.Size(73, 15);
            this.lblQuantityBy.TabIndex = 0;
            this.lblQuantityBy.Text = "Quantity By :";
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
            // grpQuantityBy
            // 
            this.grpQuantityBy.Controls.Add(this.rdoCount);
            this.grpQuantityBy.Controls.Add(this.rdoWeight);
            this.grpQuantityBy.Location = new System.Drawing.Point(91, 16);
            this.grpQuantityBy.Name = "grpQuantityBy";
            this.grpQuantityBy.Size = new System.Drawing.Size(160, 43);
            this.grpQuantityBy.TabIndex = 0;
            this.grpQuantityBy.TabStop = false;
            // 
            // rdoCount
            // 
            this.rdoCount.AutoSize = true;
            this.rdoCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoCount.Location = new System.Drawing.Point(90, 15);
            this.rdoCount.Name = "rdoCount";
            this.rdoCount.Size = new System.Drawing.Size(57, 19);
            this.rdoCount.TabIndex = 2;
            this.rdoCount.Text = "Count";
            this.rdoCount.UseVisualStyleBackColor = true;
            // 
            // rdoWeight
            // 
            this.rdoWeight.AutoSize = true;
            this.rdoWeight.Checked = true;
            this.rdoWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoWeight.Location = new System.Drawing.Point(11, 15);
            this.rdoWeight.Name = "rdoWeight";
            this.rdoWeight.Size = new System.Drawing.Size(42, 19);
            this.rdoWeight.TabIndex = 1;
            this.rdoWeight.TabStop = true;
            this.rdoWeight.Text = "Wt.";
            this.rdoWeight.UseVisualStyleBackColor = true;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantity.Location = new System.Drawing.Point(237, 74);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(33, 15);
            this.lblQuantity.TabIndex = 3;
            this.lblQuantity.Text = "Qty. :";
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
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtQuantity.Location = new System.Drawing.Point(273, 74);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(111, 21);
            this.txtQuantity.TabIndex = 4;
            // 
            // DiscardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(942, 346);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpItemList);
            this.Controls.Add(this.grpItemDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DiscardForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Perform Discard";
            this.Load += new System.EventHandler(this.PerformDiscardForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.PerformDiscardForm_KeyPress);
            this.grpButtons.ResumeLayout(false);
            this.grpItemList.ResumeLayout(false);
            this.grpItemList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemList)).EndInit();
            this.grpItemDetails.ResumeLayout(false);
            this.grpItemDetails.PerformLayout();
            this.grpQuantityBy.ResumeLayout(false);
            this.grpQuantityBy.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpItemList;
        private CustomControls.CustomButton btnSelectItems;
        private CustomControls.CustomDataGridView dgvItemList;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomTextbox txtWeight;
        private System.Windows.Forms.GroupBox grpItemDetails;
        private CustomControls.CustomLabel lblQuantityBy;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel lblWeight;
        private System.Windows.Forms.GroupBox grpQuantityBy;
        private CustomControls.CustomRadioButton rdoCount;
        private CustomControls.CustomRadioButton rdoWeight;
        private CustomControls.CustomLabel lblQuantity;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomTextbox txtQuantity;


    }
}