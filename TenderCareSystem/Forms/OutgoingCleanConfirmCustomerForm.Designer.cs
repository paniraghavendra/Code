namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanConfirmCustomerForm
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
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.lblConfirmationRequired = new CustomControls.CustomLabel(this.components);
            this.lblSendToValue = new CustomControls.CustomLabel(this.components);
            this.lblSendTo = new CustomControls.CustomLabel(this.components);
            this.lblPrimaryCustomerValue = new CustomControls.CustomLabel(this.components);
            this.lblPrimaryCustomer = new CustomControls.CustomLabel(this.components);
            this.lblCartColorValue = new CustomControls.CustomLabel(this.components);
            this.lblCartColor = new CustomControls.CustomLabel(this.components);
            this.lblCartIDValue = new CustomControls.CustomLabel(this.components);
            this.lblCartID = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpItems.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpItems
            // 
            this.grpItems.Controls.Add(this.lblConfirmationRequired);
            this.grpItems.Controls.Add(this.lblSendToValue);
            this.grpItems.Controls.Add(this.lblSendTo);
            this.grpItems.Controls.Add(this.lblPrimaryCustomerValue);
            this.grpItems.Controls.Add(this.lblPrimaryCustomer);
            this.grpItems.Controls.Add(this.lblCartColorValue);
            this.grpItems.Controls.Add(this.lblCartColor);
            this.grpItems.Controls.Add(this.lblCartIDValue);
            this.grpItems.Controls.Add(this.lblCartID);
            this.grpItems.Location = new System.Drawing.Point(12, 12);
            this.grpItems.Name = "grpItems";
            this.grpItems.Size = new System.Drawing.Size(477, 185);
            this.grpItems.TabIndex = 2;
            this.grpItems.TabStop = false;
            // 
            // lblConfirmationRequired
            // 
            this.lblConfirmationRequired.AutoSize = true;
            this.lblConfirmationRequired.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblConfirmationRequired.Location = new System.Drawing.Point(22, 16);
            this.lblConfirmationRequired.Name = "lblConfirmationRequired";
            this.lblConfirmationRequired.Size = new System.Drawing.Size(439, 15);
            this.lblConfirmationRequired.TabIndex = 9;
            this.lblConfirmationRequired.Text = "Warning!  The primary customer does not match the customer being shipped to.";
            // 
            // lblSendToValue
            // 
            this.lblSendToValue.AutoSize = true;
            this.lblSendToValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSendToValue.Location = new System.Drawing.Point(161, 152);
            this.lblSendToValue.Name = "lblSendToValue";
            this.lblSendToValue.Size = new System.Drawing.Size(21, 15);
            this.lblSendToValue.TabIndex = 8;
            this.lblSendToValue.Text = "<>";
            // 
            // lblSendTo
            // 
            this.lblSendTo.AutoSize = true;
            this.lblSendTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSendTo.Location = new System.Drawing.Point(22, 152);
            this.lblSendTo.Name = "lblSendTo";
            this.lblSendTo.Size = new System.Drawing.Size(59, 15);
            this.lblSendTo.TabIndex = 7;
            this.lblSendTo.Text = "Send To :";
            // 
            // lblPrimaryCustomerValue
            // 
            this.lblPrimaryCustomerValue.AutoSize = true;
            this.lblPrimaryCustomerValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPrimaryCustomerValue.Location = new System.Drawing.Point(161, 112);
            this.lblPrimaryCustomerValue.Name = "lblPrimaryCustomerValue";
            this.lblPrimaryCustomerValue.Size = new System.Drawing.Size(21, 15);
            this.lblPrimaryCustomerValue.TabIndex = 6;
            this.lblPrimaryCustomerValue.Text = "<>";
            // 
            // lblPrimaryCustomer
            // 
            this.lblPrimaryCustomer.AutoSize = true;
            this.lblPrimaryCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPrimaryCustomer.Location = new System.Drawing.Point(22, 112);
            this.lblPrimaryCustomer.Name = "lblPrimaryCustomer";
            this.lblPrimaryCustomer.Size = new System.Drawing.Size(111, 15);
            this.lblPrimaryCustomer.TabIndex = 5;
            this.lblPrimaryCustomer.Text = "Primary Customer :";
            // 
            // lblCartColorValue
            // 
            this.lblCartColorValue.AutoSize = true;
            this.lblCartColorValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartColorValue.Location = new System.Drawing.Point(161, 87);
            this.lblCartColorValue.Name = "lblCartColorValue";
            this.lblCartColorValue.Size = new System.Drawing.Size(21, 15);
            this.lblCartColorValue.TabIndex = 4;
            this.lblCartColorValue.Text = "<>";
            // 
            // lblCartColor
            // 
            this.lblCartColor.AutoSize = true;
            this.lblCartColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartColor.Location = new System.Drawing.Point(22, 87);
            this.lblCartColor.Name = "lblCartColor";
            this.lblCartColor.Size = new System.Drawing.Size(67, 15);
            this.lblCartColor.TabIndex = 3;
            this.lblCartColor.Text = "Cart Color :";
            // 
            // lblCartIDValue
            // 
            this.lblCartIDValue.AutoSize = true;
            this.lblCartIDValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartIDValue.Location = new System.Drawing.Point(161, 62);
            this.lblCartIDValue.Name = "lblCartIDValue";
            this.lblCartIDValue.Size = new System.Drawing.Size(21, 15);
            this.lblCartIDValue.TabIndex = 2;
            this.lblCartIDValue.Text = "<>";
            // 
            // lblCartID
            // 
            this.lblCartID.AutoSize = true;
            this.lblCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartID.Location = new System.Drawing.Point(22, 62);
            this.lblCartID.Name = "lblCartID";
            this.lblCartID.Size = new System.Drawing.Size(50, 15);
            this.lblCartID.TabIndex = 1;
            this.lblCartID.Text = "Cart ID # :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 203);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(477, 57);
            this.grpButtons.TabIndex = 3;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(235, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(154, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // OutgoingCleanConfirmCustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(503, 274);
            this.Controls.Add(this.grpItems);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OutgoingCleanConfirmCustomerForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.OutgoingCleanConfirmCustomerForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OutgoingCleanConfirmCustomerForm_KeyDown);
            this.grpItems.ResumeLayout(false);
            this.grpItems.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpItems;
        private CustomControls.CustomLabel lblCartID;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblCartIDValue;
        private CustomControls.CustomLabel lblSendToValue;
        private CustomControls.CustomLabel lblSendTo;
        private CustomControls.CustomLabel lblPrimaryCustomerValue;
        private CustomControls.CustomLabel lblPrimaryCustomer;
        private CustomControls.CustomLabel lblCartColorValue;
        private CustomControls.CustomLabel lblCartColor;
        private CustomControls.CustomLabel lblConfirmationRequired;
    }
}