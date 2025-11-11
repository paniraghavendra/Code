namespace TenderCareSystem.Forms
{
    partial class ReturnPropertyForm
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
            this.grpReturnProperty = new System.Windows.Forms.GroupBox();
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.txtPropertyDescription = new CustomControls.CustomTextbox(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.txtNoOfProperty = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.lblPropertyDescription = new CustomControls.CustomLabel(this.components);
            this.lblNoOfProperty = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpReturnProperty.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReturnProperty
            // 
            this.grpReturnProperty.Controls.Add(this.txtNotes);
            this.grpReturnProperty.Controls.Add(this.txtPropertyDescription);
            this.grpReturnProperty.Controls.Add(this.cboCustomer);
            this.grpReturnProperty.Controls.Add(this.txtNoOfProperty);
            this.grpReturnProperty.Controls.Add(this.lblNotes);
            this.grpReturnProperty.Controls.Add(this.lblPropertyDescription);
            this.grpReturnProperty.Controls.Add(this.lblNoOfProperty);
            this.grpReturnProperty.Controls.Add(this.lblCustomer);
            this.grpReturnProperty.Location = new System.Drawing.Point(12, 12);
            this.grpReturnProperty.Name = "grpReturnProperty";
            this.grpReturnProperty.Size = new System.Drawing.Size(492, 272);
            this.grpReturnProperty.TabIndex = 0;
            this.grpReturnProperty.TabStop = false;
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(146, 170);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(331, 92);
            this.txtNotes.TabIndex = 7;
            // 
            // txtPropertyDescription
            // 
            this.txtPropertyDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPropertyDescription.Location = new System.Drawing.Point(146, 73);
            this.txtPropertyDescription.Margin = new System.Windows.Forms.Padding(0);
            this.txtPropertyDescription.Multiline = true;
            this.txtPropertyDescription.Name = "txtPropertyDescription";
            this.txtPropertyDescription.Size = new System.Drawing.Size(331, 90);
            this.txtPropertyDescription.TabIndex = 5;
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(146, 19);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(331, 23);
            this.cboCustomer.TabIndex = 1;
            // 
            // txtNoOfProperty
            // 
            this.txtNoOfProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNoOfProperty.Location = new System.Drawing.Point(146, 46);
            this.txtNoOfProperty.Margin = new System.Windows.Forms.Padding(0);
            this.txtNoOfProperty.Name = "txtNoOfProperty";
            this.txtNoOfProperty.Size = new System.Drawing.Size(111, 21);
            this.txtNoOfProperty.TabIndex = 3;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(95, 173);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 6;
            this.lblNotes.Text = "Notes :";
            // 
            // lblPropertyDescription
            // 
            this.lblPropertyDescription.AutoSize = true;
            this.lblPropertyDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPropertyDescription.Location = new System.Drawing.Point(17, 76);
            this.lblPropertyDescription.Name = "lblPropertyDescription";
            this.lblPropertyDescription.Size = new System.Drawing.Size(123, 15);
            this.lblPropertyDescription.TabIndex = 4;
            this.lblPropertyDescription.Text = "Property Description :";
            // 
            // lblNoOfProperty
            // 
            this.lblNoOfProperty.AutoSize = true;
            this.lblNoOfProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNoOfProperty.Location = new System.Drawing.Point(45, 49);
            this.lblNoOfProperty.Name = "lblNoOfProperty";
            this.lblNoOfProperty.Size = new System.Drawing.Size(95, 15);
            this.lblNoOfProperty.TabIndex = 2;
            this.lblNoOfProperty.Text = "No. Of Property :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(74, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(249, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 290);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(492, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(168, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // ReturnPropertyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 359);
            this.Controls.Add(this.grpReturnProperty);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReturnPropertyForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Return Property";
            this.Load += new System.EventHandler(this.ReturnPropertyForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ReturnPropertyForm_KeyPress);
            this.grpReturnProperty.ResumeLayout(false);
            this.grpReturnProperty.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReturnProperty;
        private CustomControls.CustomTextbox txtNoOfProperty;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomLabel lblPropertyDescription;
        private CustomControls.CustomLabel lblNoOfProperty;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomTextbox txtPropertyDescription;
    }
}