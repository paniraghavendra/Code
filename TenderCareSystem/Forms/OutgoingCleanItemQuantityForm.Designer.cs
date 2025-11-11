namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanItemQuantityForm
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
            this.lblErrorProviderQty = new CustomControls.CustomLabel(this.components);
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.txtDiscardTypeItemDescription = new System.Windows.Forms.TextBox();
            this.lblMandDiscardTypeItemDescription = new CustomControls.CustomLabel(this.components);
            this.lblDiscardTypeItemDescription = new CustomControls.CustomLabel(this.components);
            this.cboLinenItems = new CustomControls.CustomComboBox(this.components);
            this.txtItemGrossWt = new CustomControls.CustomNumericTextBox(this.components);
            this.lblMandSignGrossWt = new CustomControls.CustomLabel(this.components);
            this.lblGrossWt = new CustomControls.CustomLabel(this.components);
            this.lblLinenItem = new CustomControls.CustomLabel(this.components);
            this.txtPhysicalCount = new CustomControls.CustomNumericTextBox(this.components);
            this.lblErrorProviderPhysicalCount = new CustomControls.CustomLabel(this.components);
            this.lblPhysicalCount = new CustomControls.CustomLabel(this.components);
            this.lblItemName = new CustomControls.CustomLabel(this.components);
            this.txtQuantity = new CustomControls.CustomNumericTextBox(this.components);
            this.lblQuantity = new CustomControls.CustomLabel(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.grpItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblErrorProviderQty
            // 
            this.lblErrorProviderQty.AutoSize = true;
            this.lblErrorProviderQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorProviderQty.ForeColor = System.Drawing.Color.Red;
            this.lblErrorProviderQty.Location = new System.Drawing.Point(364, 65);
            this.lblErrorProviderQty.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblErrorProviderQty.Name = "lblErrorProviderQty";
            this.lblErrorProviderQty.Size = new System.Drawing.Size(20, 25);
            this.lblErrorProviderQty.TabIndex = 2;
            this.lblErrorProviderQty.Text = "*";
            // 
            // grpItems
            // 
            this.grpItems.Controls.Add(this.txtDiscardTypeItemDescription);
            this.grpItems.Controls.Add(this.lblMandDiscardTypeItemDescription);
            this.grpItems.Controls.Add(this.lblDiscardTypeItemDescription);
            this.grpItems.Controls.Add(this.cboLinenItems);
            this.grpItems.Controls.Add(this.txtItemGrossWt);
            this.grpItems.Controls.Add(this.lblMandSignGrossWt);
            this.grpItems.Controls.Add(this.lblGrossWt);
            this.grpItems.Controls.Add(this.lblLinenItem);
            this.grpItems.Controls.Add(this.txtPhysicalCount);
            this.grpItems.Controls.Add(this.lblErrorProviderPhysicalCount);
            this.grpItems.Controls.Add(this.lblPhysicalCount);
            this.grpItems.Controls.Add(this.lblItemName);
            this.grpItems.Controls.Add(this.txtQuantity);
            this.grpItems.Controls.Add(this.lblErrorProviderQty);
            this.grpItems.Controls.Add(this.lblQuantity);
            this.grpItems.Location = new System.Drawing.Point(9, 11);
            this.grpItems.Margin = new System.Windows.Forms.Padding(4);
            this.grpItems.Name = "grpItems";
            this.grpItems.Padding = new System.Windows.Forms.Padding(4);
            this.grpItems.Size = new System.Drawing.Size(594, 195);
            this.grpItems.TabIndex = 0;
            this.grpItems.TabStop = false;
            // 
            // txtDiscardTypeItemDescription
            // 
            this.txtDiscardTypeItemDescription.Location = new System.Drawing.Point(289, 122);
            this.txtDiscardTypeItemDescription.MaxLength = 128;
            this.txtDiscardTypeItemDescription.Multiline = true;
            this.txtDiscardTypeItemDescription.Name = "txtDiscardTypeItemDescription";
            this.txtDiscardTypeItemDescription.Size = new System.Drawing.Size(281, 61);
            this.txtDiscardTypeItemDescription.TabIndex = 49;
            this.txtDiscardTypeItemDescription.Visible = false;
            // 
            // lblMandDiscardTypeItemDescription
            // 
            this.lblMandDiscardTypeItemDescription.AutoSize = true;
            this.lblMandDiscardTypeItemDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMandDiscardTypeItemDescription.ForeColor = System.Drawing.Color.Red;
            this.lblMandDiscardTypeItemDescription.Location = new System.Drawing.Point(261, 125);
            this.lblMandDiscardTypeItemDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMandDiscardTypeItemDescription.Name = "lblMandDiscardTypeItemDescription";
            this.lblMandDiscardTypeItemDescription.Size = new System.Drawing.Size(20, 25);
            this.lblMandDiscardTypeItemDescription.TabIndex = 48;
            this.lblMandDiscardTypeItemDescription.Text = "*";
            this.lblMandDiscardTypeItemDescription.Visible = false;
            // 
            // lblDiscardTypeItemDescription
            // 
            this.lblDiscardTypeItemDescription.AutoSize = true;
            this.lblDiscardTypeItemDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscardTypeItemDescription.Location = new System.Drawing.Point(19, 122);
            this.lblDiscardTypeItemDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDiscardTypeItemDescription.Name = "lblDiscardTypeItemDescription";
            this.lblDiscardTypeItemDescription.Size = new System.Drawing.Size(189, 24);
            this.lblDiscardTypeItemDescription.TabIndex = 47;
            this.lblDiscardTypeItemDescription.Text = "Enter Description. :";
            this.lblDiscardTypeItemDescription.Visible = false;
            // 
            // cboLinenItems
            // 
            this.cboLinenItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenItems.FormattingEnabled = true;
            this.cboLinenItems.Location = new System.Drawing.Point(289, 18);
            this.cboLinenItems.Margin = new System.Windows.Forms.Padding(4);
            this.cboLinenItems.Name = "cboLinenItems";
            this.cboLinenItems.Size = new System.Drawing.Size(281, 26);
            this.cboLinenItems.TabIndex = 46;
            this.cboLinenItems.Visible = false;
            // 
            // txtItemGrossWt
            // 
            this.txtItemGrossWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemGrossWt.Location = new System.Drawing.Point(289, 85);
            this.txtItemGrossWt.Margin = new System.Windows.Forms.Padding(4);
            this.txtItemGrossWt.Name = "txtItemGrossWt";
            this.txtItemGrossWt.Size = new System.Drawing.Size(148, 23);
            this.txtItemGrossWt.TabIndex = 10;
            this.txtItemGrossWt.Text = "0";
            this.txtItemGrossWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtItemGrossWt.Visible = false;
            // 
            // lblMandSignGrossWt
            // 
            this.lblMandSignGrossWt.AutoSize = true;
            this.lblMandSignGrossWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMandSignGrossWt.ForeColor = System.Drawing.Color.Red;
            this.lblMandSignGrossWt.Location = new System.Drawing.Point(261, 85);
            this.lblMandSignGrossWt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMandSignGrossWt.Name = "lblMandSignGrossWt";
            this.lblMandSignGrossWt.Size = new System.Drawing.Size(20, 25);
            this.lblMandSignGrossWt.TabIndex = 9;
            this.lblMandSignGrossWt.Text = "*";
            this.lblMandSignGrossWt.Visible = false;
            // 
            // lblGrossWt
            // 
            this.lblGrossWt.AutoSize = true;
            this.lblGrossWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrossWt.Location = new System.Drawing.Point(19, 85);
            this.lblGrossWt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrossWt.Name = "lblGrossWt";
            this.lblGrossWt.Size = new System.Drawing.Size(164, 24);
            this.lblGrossWt.TabIndex = 8;
            this.lblGrossWt.Text = "Enter Gross wt. :";
            this.lblGrossWt.Visible = false;
            // 
            // lblLinenItem
            // 
            this.lblLinenItem.AutoSize = true;
            this.lblLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLinenItem.Location = new System.Drawing.Point(19, 20);
            this.lblLinenItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLinenItem.Name = "lblLinenItem";
            this.lblLinenItem.Size = new System.Drawing.Size(119, 24);
            this.lblLinenItem.TabIndex = 7;
            this.lblLinenItem.Text = "Linen Item: ";
            this.lblLinenItem.Visible = false;
            // 
            // txtPhysicalCount
            // 
            this.txtPhysicalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhysicalCount.Location = new System.Drawing.Point(289, 57);
            this.txtPhysicalCount.Margin = new System.Windows.Forms.Padding(4);
            this.txtPhysicalCount.Name = "txtPhysicalCount";
            this.txtPhysicalCount.Size = new System.Drawing.Size(148, 23);
            this.txtPhysicalCount.TabIndex = 6;
            this.txtPhysicalCount.Text = "0";
            this.txtPhysicalCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtPhysicalCount.Visible = false;
            this.txtPhysicalCount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPhysicalCount_KeyDown);
            // 
            // lblErrorProviderPhysicalCount
            // 
            this.lblErrorProviderPhysicalCount.AutoSize = true;
            this.lblErrorProviderPhysicalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorProviderPhysicalCount.ForeColor = System.Drawing.Color.Red;
            this.lblErrorProviderPhysicalCount.Location = new System.Drawing.Point(261, 57);
            this.lblErrorProviderPhysicalCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblErrorProviderPhysicalCount.Name = "lblErrorProviderPhysicalCount";
            this.lblErrorProviderPhysicalCount.Size = new System.Drawing.Size(20, 25);
            this.lblErrorProviderPhysicalCount.TabIndex = 5;
            this.lblErrorProviderPhysicalCount.Text = "*";
            this.lblErrorProviderPhysicalCount.Visible = false;
            // 
            // lblPhysicalCount
            // 
            this.lblPhysicalCount.AutoSize = true;
            this.lblPhysicalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhysicalCount.Location = new System.Drawing.Point(19, 57);
            this.lblPhysicalCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPhysicalCount.Name = "lblPhysicalCount";
            this.lblPhysicalCount.Size = new System.Drawing.Size(216, 24);
            this.lblPhysicalCount.TabIndex = 4;
            this.lblPhysicalCount.Text = "Enter Physical Count :";
            this.lblPhysicalCount.Visible = false;
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.Location = new System.Drawing.Point(153, 20);
            this.lblItemName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(38, 25);
            this.lblItemName.TabIndex = 0;
            this.lblItemName.Text = "<>";
            this.lblItemName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblItemName.Visible = false;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.Location = new System.Drawing.Point(392, 65);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(84, 23);
            this.txtQuantity.TabIndex = 3;
            this.txtQuantity.Text = "0";
            this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQuantity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQuantity_KeyDown);
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.Location = new System.Drawing.Point(12, 65);
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(323, 24);
            this.lblQuantity.TabIndex = 1;
            this.lblQuantity.Text = "Item Description - Enter Quantity :";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(321, 23);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(213, 23);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 28);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(9, 204);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(594, 66);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // OutgoingCleanItemQuantityForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(616, 278);
            this.Controls.Add(this.grpItems);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OutgoingCleanItemQuantityForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Outgoing Clean [Next Item]";
            this.Load += new System.EventHandler(this.OutgoingCleanItemQuantityForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OutgoingCleanItemQuantityForm_KeyDown);
            this.grpItems.ResumeLayout(false);
            this.grpItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomLabel lblErrorProviderQty;
        private System.Windows.Forms.GroupBox grpItems;
        private CustomControls.CustomLabel lblQuantity;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomNumericTextBox txtQuantity;
        private CustomControls.CustomLabel lblItemName;
        private CustomControls.CustomNumericTextBox txtPhysicalCount;
        private CustomControls.CustomLabel lblErrorProviderPhysicalCount;
        private CustomControls.CustomLabel lblPhysicalCount;
        private CustomControls.CustomLabel lblLinenItem;
        private CustomControls.CustomNumericTextBox txtItemGrossWt;
        private CustomControls.CustomLabel lblMandSignGrossWt;
        private CustomControls.CustomLabel lblGrossWt;
        private CustomControls.CustomComboBox cboLinenItems;
        private System.Windows.Forms.TextBox txtDiscardTypeItemDescription;
        private CustomControls.CustomLabel lblMandDiscardTypeItemDescription;
        private CustomControls.CustomLabel lblDiscardTypeItemDescription;

    }
}