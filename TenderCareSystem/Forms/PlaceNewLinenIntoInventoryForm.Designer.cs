namespace TenderCareSystem.Forms
{
    partial class PlaceNewLinenIntoInventoryForm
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
            this.grpPlaceNewLinenIntoInventory = new System.Windows.Forms.GroupBox();
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.cboItem = new CustomControls.CustomComboBox(this.components);
            this.txtQuantity = new CustomControls.CustomTextbox(this.components);
            this.txtWeight = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.lblQuantity = new CustomControls.CustomLabel(this.components);
            this.lblWeight = new CustomControls.CustomLabel(this.components);
            this.lblItem = new CustomControls.CustomLabel(this.components);
            this.txtSecuritySealNo = new CustomControls.CustomTextbox(this.components);
            this.txtNewLinenTransportRecordNo = new CustomControls.CustomTextbox(this.components);
            this.lblSecuritySealNo = new CustomControls.CustomLabel(this.components);
            this.lblNewLinenTransportRecordNo = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpPlaceNewLinenIntoInventory.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPlaceNewLinenIntoInventory
            // 
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.txtNotes);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.cboCustomer);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.cboItem);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.txtQuantity);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.txtWeight);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.lblNotes);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.lblQuantity);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.lblWeight);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.lblItem);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.txtSecuritySealNo);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.txtNewLinenTransportRecordNo);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.lblSecuritySealNo);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.lblNewLinenTransportRecordNo);
            this.grpPlaceNewLinenIntoInventory.Controls.Add(this.lblCustomer);
            this.grpPlaceNewLinenIntoInventory.Location = new System.Drawing.Point(12, 12);
            this.grpPlaceNewLinenIntoInventory.Name = "grpPlaceNewLinenIntoInventory";
            this.grpPlaceNewLinenIntoInventory.Size = new System.Drawing.Size(559, 273);
            this.grpPlaceNewLinenIntoInventory.TabIndex = 0;
            this.grpPlaceNewLinenIntoInventory.TabStop = false;
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(205, 139);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(331, 118);
            this.txtNotes.TabIndex = 15;
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(205, 19);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(331, 23);
            this.cboCustomer.TabIndex = 1;
            // 
            // cboItem
            // 
            this.cboItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboItem.FormattingEnabled = true;
            this.cboItem.Location = new System.Drawing.Point(205, 79);
            this.cboItem.Name = "cboItem";
            this.cboItem.Size = new System.Drawing.Size(331, 23);
            this.cboItem.TabIndex = 9;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtQuantity.Location = new System.Drawing.Point(425, 108);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(111, 21);
            this.txtQuantity.TabIndex = 13;
            // 
            // txtWeight
            // 
            this.txtWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWeight.Location = new System.Drawing.Point(205, 109);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(0);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(111, 21);
            this.txtWeight.TabIndex = 11;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(155, 142);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 14;
            this.lblNotes.Text = "Notes :";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantity.Location = new System.Drawing.Point(367, 112);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(57, 15);
            this.lblQuantity.TabIndex = 12;
            this.lblQuantity.Text = "Quantity :";
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeight.Location = new System.Drawing.Point(170, 112);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(30, 15);
            this.lblWeight.TabIndex = 10;
            this.lblWeight.Text = "Wt. :";
            // 
            // lblItem
            // 
            this.lblItem.AutoSize = true;
            this.lblItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItem.Location = new System.Drawing.Point(163, 82);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(37, 15);
            this.lblItem.TabIndex = 8;
            this.lblItem.Text = "Item :";
            // 
            // txtSecuritySealNo
            // 
            this.txtSecuritySealNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSecuritySealNo.Location = new System.Drawing.Point(425, 49);
            this.txtSecuritySealNo.Margin = new System.Windows.Forms.Padding(0);
            this.txtSecuritySealNo.Name = "txtSecuritySealNo";
            this.txtSecuritySealNo.Size = new System.Drawing.Size(111, 21);
            this.txtSecuritySealNo.TabIndex = 5;
            // 
            // txtNewLinenTransportRecordNo
            // 
            this.txtNewLinenTransportRecordNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNewLinenTransportRecordNo.Location = new System.Drawing.Point(205, 49);
            this.txtNewLinenTransportRecordNo.Margin = new System.Windows.Forms.Padding(0);
            this.txtNewLinenTransportRecordNo.Name = "txtNewLinenTransportRecordNo";
            this.txtNewLinenTransportRecordNo.Size = new System.Drawing.Size(111, 21);
            this.txtNewLinenTransportRecordNo.TabIndex = 3;
            // 
            // lblSecuritySealNo
            // 
            this.lblSecuritySealNo.AutoSize = true;
            this.lblSecuritySealNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSecuritySealNo.Location = new System.Drawing.Point(318, 52);
            this.lblSecuritySealNo.Name = "lblSecuritySealNo";
            this.lblSecuritySealNo.Size = new System.Drawing.Size(106, 15);
            this.lblSecuritySealNo.TabIndex = 4;
            this.lblSecuritySealNo.Text = "Security Seal No. :";
            // 
            // lblNewLinenTransportRecordNo
            // 
            this.lblNewLinenTransportRecordNo.AutoSize = true;
            this.lblNewLinenTransportRecordNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNewLinenTransportRecordNo.Location = new System.Drawing.Point(8, 52);
            this.lblNewLinenTransportRecordNo.Name = "lblNewLinenTransportRecordNo";
            this.lblNewLinenTransportRecordNo.Size = new System.Drawing.Size(192, 15);
            this.lblNewLinenTransportRecordNo.TabIndex = 2;
            this.lblNewLinenTransportRecordNo.Text = "New Linen Transport Record No. :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(134, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(282, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 291);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(559, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(201, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // PlaceNewLinenIntoInventoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(583, 361);
            this.Controls.Add(this.grpPlaceNewLinenIntoInventory);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PlaceNewLinenIntoInventoryForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Place New Linen Into Inventory";
            this.Load += new System.EventHandler(this.InventoryPlaceNewLinenForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InventoryPlaceNewLinenForm_KeyPress);
            this.grpPlaceNewLinenIntoInventory.ResumeLayout(false);
            this.grpPlaceNewLinenIntoInventory.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPlaceNewLinenIntoInventory;
        private CustomControls.CustomTextbox txtQuantity;
        private CustomControls.CustomTextbox txtWeight;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomLabel lblQuantity;
        private CustomControls.CustomLabel lblWeight;
        private CustomControls.CustomLabel lblItem;
        private CustomControls.CustomTextbox txtSecuritySealNo;
        private CustomControls.CustomTextbox txtNewLinenTransportRecordNo;
        private CustomControls.CustomLabel lblSecuritySealNo;
        private CustomControls.CustomLabel lblNewLinenTransportRecordNo;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboItem;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomTextbox txtNotes;
    }
}