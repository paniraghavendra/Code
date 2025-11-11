namespace TenderCareSystem.Forms
{
    partial class CartMaintenanceForm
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
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.grpCartMaintenance = new System.Windows.Forms.GroupBox();
            this.txtHumanReadableCartID = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.lblHumanReadableCartID = new CustomControls.CustomLabel(this.components);
            this.txtMachineReadableCartID = new CustomControls.CustomTextbox(this.components);
            this.lblMachineReadableCartID = new CustomControls.CustomLabel(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.lblFinalCart = new CustomControls.CustomLabel(this.components);
            this.lblNote = new CustomControls.CustomLabel(this.components);
            this.lblPhysicalTag = new CustomControls.CustomLabel(this.components);
            this.lblActivity = new CustomControls.CustomLabel(this.components);
            this.grpActivity = new System.Windows.Forms.GroupBox();
            this.rdoMaintenanceRequested = new CustomControls.CustomRadioButton(this.components);
            this.rdoMaintenanceCompleted = new CustomControls.CustomRadioButton(this.components);
            this.grpFinalTag = new System.Windows.Forms.GroupBox();
            this.rdoFinalTagNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoFinalTagYes = new CustomControls.CustomRadioButton(this.components);
            this.grpPhysicalTag = new System.Windows.Forms.GroupBox();
            this.rdoPhysicalTagNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoPhysicalTagYes = new CustomControls.CustomRadioButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpCartMaintenance.SuspendLayout();
            this.grpActivity.SuspendLayout();
            this.grpFinalTag.SuspendLayout();
            this.grpPhysicalTag.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            //this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(230, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // grpCartMaintenance
            // 
            this.grpCartMaintenance.Controls.Add(this.txtHumanReadableCartID);
            this.grpCartMaintenance.Controls.Add(this.customLabel2);
            this.grpCartMaintenance.Controls.Add(this.customLabel1);
            this.grpCartMaintenance.Controls.Add(this.lblHumanReadableCartID);
            this.grpCartMaintenance.Controls.Add(this.txtMachineReadableCartID);
            this.grpCartMaintenance.Controls.Add(this.lblMachineReadableCartID);
            this.grpCartMaintenance.Controls.Add(this.txtNotes);
            this.grpCartMaintenance.Controls.Add(this.lblFinalCart);
            this.grpCartMaintenance.Controls.Add(this.lblNote);
            this.grpCartMaintenance.Controls.Add(this.lblPhysicalTag);
            this.grpCartMaintenance.Controls.Add(this.lblActivity);
            this.grpCartMaintenance.Controls.Add(this.grpActivity);
            this.grpCartMaintenance.Controls.Add(this.grpFinalTag);
            this.grpCartMaintenance.Controls.Add(this.grpPhysicalTag);
            this.grpCartMaintenance.Location = new System.Drawing.Point(12, 12);
            this.grpCartMaintenance.Name = "grpCartMaintenance";
            this.grpCartMaintenance.Size = new System.Drawing.Size(455, 348);
            this.grpCartMaintenance.TabIndex = 0;
            this.grpCartMaintenance.TabStop = false;
            // 
            // txtHumanReadableCartID
            // 
            this.txtHumanReadableCartID.Location = new System.Drawing.Point(182, 29);
            this.txtHumanReadableCartID.MaxLength = 4;
            this.txtHumanReadableCartID.Name = "txtHumanReadableCartID";
            this.txtHumanReadableCartID.Size = new System.Drawing.Size(92, 20);
            this.txtHumanReadableCartID.TabIndex = 2;
            this.txtHumanReadableCartID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtHumanReadableCartID.TextChanged += new System.EventHandler(this.txtHumanReadableCartID_TextChanged);
            this.txtHumanReadableCartID.Leave += new System.EventHandler(this.txtHumanReadableCartID_Leave);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(166, 62);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 4;
            this.customLabel2.Text = "*";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(166, 29);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 1;
            this.customLabel1.Text = "*";
            // 
            // lblHumanReadableCartID
            // 
            this.lblHumanReadableCartID.AutoSize = true;
            this.lblHumanReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHumanReadableCartID.Location = new System.Drawing.Point(17, 30);
            this.lblHumanReadableCartID.Name = "lblHumanReadableCartID";
            this.lblHumanReadableCartID.Size = new System.Drawing.Size(151, 15);
            this.lblHumanReadableCartID.TabIndex = 0;
            this.lblHumanReadableCartID.Text = "Human Readable Cart ID # :";
            // 
            // txtMachineReadableCartID
            // 
            this.txtMachineReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMachineReadableCartID.Location = new System.Drawing.Point(182, 62);
            this.txtMachineReadableCartID.Margin = new System.Windows.Forms.Padding(0);
            this.txtMachineReadableCartID.MaxLength = 10;
            this.txtMachineReadableCartID.Name = "txtMachineReadableCartID";
            this.txtMachineReadableCartID.Size = new System.Drawing.Size(179, 21);
            this.txtMachineReadableCartID.TabIndex = 5;
            this.txtMachineReadableCartID.TextChanged += new System.EventHandler(this.txtMachineReadableCartID_TextChanged);
            this.txtMachineReadableCartID.Leave += new System.EventHandler(this.txtMachineReadableCartID_Leave);
            // 
            // lblMachineReadableCartID
            // 
            this.lblMachineReadableCartID.AutoSize = true;
            this.lblMachineReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMachineReadableCartID.Location = new System.Drawing.Point(10, 65);
            this.lblMachineReadableCartID.Name = "lblMachineReadableCartID";
            this.lblMachineReadableCartID.Size = new System.Drawing.Size(158, 15);
            this.lblMachineReadableCartID.TabIndex = 3;
            this.lblMachineReadableCartID.Text = "Machine Readable Cart ID # :";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(182, 204);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(267, 69);
            this.txtNotes.TabIndex = 11;
            // 
            // lblFinalCart
            // 
            this.lblFinalCart.AutoSize = true;
            this.lblFinalCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFinalCart.Location = new System.Drawing.Point(103, 292);
            this.lblFinalCart.Name = "lblFinalCart";
            this.lblFinalCart.Size = new System.Drawing.Size(65, 15);
            this.lblFinalCart.TabIndex = 12;
            this.lblFinalCart.Text = "Final Cart :";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNote.Location = new System.Drawing.Point(129, 207);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(39, 15);
            this.lblNote.TabIndex = 10;
            this.lblNote.Text = "Note :";
            // 
            // lblPhysicalTag
            // 
            this.lblPhysicalTag.AutoSize = true;
            this.lblPhysicalTag.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPhysicalTag.Location = new System.Drawing.Point(86, 172);
            this.lblPhysicalTag.Name = "lblPhysicalTag";
            this.lblPhysicalTag.Size = new System.Drawing.Size(82, 15);
            this.lblPhysicalTag.TabIndex = 8;
            this.lblPhysicalTag.Text = "Physical Tag :";
            // 
            // lblActivity
            // 
            this.lblActivity.AutoSize = true;
            this.lblActivity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblActivity.Location = new System.Drawing.Point(120, 101);
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(48, 15);
            this.lblActivity.TabIndex = 6;
            this.lblActivity.Text = "Activity :";
            // 
            // grpActivity
            // 
            this.grpActivity.Controls.Add(this.rdoMaintenanceRequested);
            this.grpActivity.Controls.Add(this.rdoMaintenanceCompleted);
            this.grpActivity.Location = new System.Drawing.Point(182, 86);
            this.grpActivity.Name = "grpActivity";
            this.grpActivity.Size = new System.Drawing.Size(179, 66);
            this.grpActivity.TabIndex = 7;
            this.grpActivity.TabStop = false;
            // 
            // rdoMaintenanceRequested
            // 
            this.rdoMaintenanceRequested.AutoSize = true;
            this.rdoMaintenanceRequested.Checked = true;
            this.rdoMaintenanceRequested.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoMaintenanceRequested.Location = new System.Drawing.Point(9, 13);
            this.rdoMaintenanceRequested.Name = "rdoMaintenanceRequested";
            this.rdoMaintenanceRequested.Size = new System.Drawing.Size(160, 19);
            this.rdoMaintenanceRequested.TabIndex = 0;
            this.rdoMaintenanceRequested.TabStop = true;
            this.rdoMaintenanceRequested.Text = "Maintenance Requested";
            this.rdoMaintenanceRequested.UseVisualStyleBackColor = true;
            // 
            // rdoMaintenanceCompleted
            // 
            this.rdoMaintenanceCompleted.AutoSize = true;
            this.rdoMaintenanceCompleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoMaintenanceCompleted.Location = new System.Drawing.Point(9, 39);
            this.rdoMaintenanceCompleted.Name = "rdoMaintenanceCompleted";
            this.rdoMaintenanceCompleted.Size = new System.Drawing.Size(160, 19);
            this.rdoMaintenanceCompleted.TabIndex = 1;
            this.rdoMaintenanceCompleted.Text = "Maintenance Completed";
            this.rdoMaintenanceCompleted.UseVisualStyleBackColor = true;
            // 
            // grpFinalTag
            // 
            this.grpFinalTag.Controls.Add(this.rdoFinalTagNo);
            this.grpFinalTag.Controls.Add(this.rdoFinalTagYes);
            this.grpFinalTag.Location = new System.Drawing.Point(182, 276);
            this.grpFinalTag.Name = "grpFinalTag";
            this.grpFinalTag.Size = new System.Drawing.Size(118, 43);
            this.grpFinalTag.TabIndex = 13;
            this.grpFinalTag.TabStop = false;
            // 
            // rdoFinalTagNo
            // 
            this.rdoFinalTagNo.AutoSize = true;
            this.rdoFinalTagNo.Checked = true;
            this.rdoFinalTagNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoFinalTagNo.Location = new System.Drawing.Point(63, 14);
            this.rdoFinalTagNo.Name = "rdoFinalTagNo";
            this.rdoFinalTagNo.Size = new System.Drawing.Size(41, 19);
            this.rdoFinalTagNo.TabIndex = 1;
            this.rdoFinalTagNo.TabStop = true;
            this.rdoFinalTagNo.Text = "No";
            this.rdoFinalTagNo.UseVisualStyleBackColor = true;
            // 
            // rdoFinalTagYes
            // 
            this.rdoFinalTagYes.AutoSize = true;
            this.rdoFinalTagYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoFinalTagYes.Location = new System.Drawing.Point(9, 14);
            this.rdoFinalTagYes.Name = "rdoFinalTagYes";
            this.rdoFinalTagYes.Size = new System.Drawing.Size(45, 19);
            this.rdoFinalTagYes.TabIndex = 0;
            this.rdoFinalTagYes.Text = "Yes";
            this.rdoFinalTagYes.UseVisualStyleBackColor = true;
            // 
            // grpPhysicalTag
            // 
            this.grpPhysicalTag.Controls.Add(this.rdoPhysicalTagNo);
            this.grpPhysicalTag.Controls.Add(this.rdoPhysicalTagYes);
            this.grpPhysicalTag.Location = new System.Drawing.Point(182, 155);
            this.grpPhysicalTag.Name = "grpPhysicalTag";
            this.grpPhysicalTag.Size = new System.Drawing.Size(118, 43);
            this.grpPhysicalTag.TabIndex = 9;
            this.grpPhysicalTag.TabStop = false;
            // 
            // rdoPhysicalTagNo
            // 
            this.rdoPhysicalTagNo.AutoSize = true;
            this.rdoPhysicalTagNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPhysicalTagNo.Location = new System.Drawing.Point(63, 15);
            this.rdoPhysicalTagNo.Name = "rdoPhysicalTagNo";
            this.rdoPhysicalTagNo.Size = new System.Drawing.Size(41, 19);
            this.rdoPhysicalTagNo.TabIndex = 1;
            this.rdoPhysicalTagNo.Text = "No";
            this.rdoPhysicalTagNo.UseVisualStyleBackColor = true;
            // 
            // rdoPhysicalTagYes
            // 
            this.rdoPhysicalTagYes.AutoSize = true;
            this.rdoPhysicalTagYes.Checked = true;
            this.rdoPhysicalTagYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPhysicalTagYes.Location = new System.Drawing.Point(9, 15);
            this.rdoPhysicalTagYes.Name = "rdoPhysicalTagYes";
            this.rdoPhysicalTagYes.Size = new System.Drawing.Size(45, 19);
            this.rdoPhysicalTagYes.TabIndex = 0;
            this.rdoPhysicalTagYes.TabStop = true;
            this.rdoPhysicalTagYes.Text = "Yes";
            this.rdoPhysicalTagYes.UseVisualStyleBackColor = true;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 368);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(455, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(149, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // CartMaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            //this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(481, 435);
            this.Controls.Add(this.grpCartMaintenance);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartMaintenanceForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Maintenance";
            this.Load += new System.EventHandler(this.PerformCartMaintenanceForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CartMaintenanceForm_KeyDown);
            this.grpCartMaintenance.ResumeLayout(false);
            this.grpCartMaintenance.PerformLayout();
            this.grpActivity.ResumeLayout(false);
            this.grpActivity.PerformLayout();
            this.grpFinalTag.ResumeLayout(false);
            this.grpFinalTag.PerformLayout();
            this.grpPhysicalTag.ResumeLayout(false);
            this.grpPhysicalTag.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCartMaintenance;
        private System.Windows.Forms.GroupBox grpButtons;
        private System.Windows.Forms.GroupBox grpPhysicalTag;
        private System.Windows.Forms.GroupBox grpFinalTag;
        private System.Windows.Forms.GroupBox grpActivity;
        private CustomControls.CustomLabel lblFinalCart;
        private CustomControls.CustomLabel lblNote;
        private CustomControls.CustomLabel lblPhysicalTag;
        private CustomControls.CustomLabel lblActivity;
        private CustomControls.CustomRadioButton rdoMaintenanceRequested;
        private CustomControls.CustomRadioButton rdoMaintenanceCompleted;
        private CustomControls.CustomRadioButton rdoFinalTagNo;
        private CustomControls.CustomRadioButton rdoFinalTagYes;
        private CustomControls.CustomRadioButton rdoPhysicalTagNo;
        private CustomControls.CustomRadioButton rdoPhysicalTagYes;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel lblHumanReadableCartID;
        private CustomControls.CustomTextbox txtMachineReadableCartID;
        private CustomControls.CustomLabel lblMachineReadableCartID;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtHumanReadableCartID;
    }
}