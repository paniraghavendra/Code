namespace TenderCareSystem.Forms
{
    partial class CleanCartAssignmentForm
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
            this.grpCleanCartAssignment = new System.Windows.Forms.GroupBox();
            this.txtHumanReadableCartID = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.lblHumanReadableCartID = new CustomControls.CustomLabel(this.components);
            this.txtMachineReadableCartID = new CustomControls.CustomTextbox(this.components);
            this.lblMachineReadableCartID = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpCleanCartAssignment.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCleanCartAssignment
            // 
            this.grpCleanCartAssignment.Controls.Add(this.txtHumanReadableCartID);
            this.grpCleanCartAssignment.Controls.Add(this.customLabel3);
            this.grpCleanCartAssignment.Controls.Add(this.customLabel2);
            this.grpCleanCartAssignment.Controls.Add(this.customLabel1);
            this.grpCleanCartAssignment.Controls.Add(this.lblHumanReadableCartID);
            this.grpCleanCartAssignment.Controls.Add(this.txtMachineReadableCartID);
            this.grpCleanCartAssignment.Controls.Add(this.lblMachineReadableCartID);
            this.grpCleanCartAssignment.Controls.Add(this.cboCustomer);
            this.grpCleanCartAssignment.Controls.Add(this.lblCustomer);
            this.grpCleanCartAssignment.Location = new System.Drawing.Point(12, 8);
            this.grpCleanCartAssignment.Name = "grpCleanCartAssignment";
            this.grpCleanCartAssignment.Size = new System.Drawing.Size(626, 95);
            this.grpCleanCartAssignment.TabIndex = 0;
            this.grpCleanCartAssignment.TabStop = false;
            // 
            // txtHumanReadableCartID
            // 
            this.txtHumanReadableCartID.Location = new System.Drawing.Point(193, 19);
            this.txtHumanReadableCartID.MaxLength = 4;
            this.txtHumanReadableCartID.Name = "txtHumanReadableCartID";
            this.txtHumanReadableCartID.Size = new System.Drawing.Size(77, 20);
            this.txtHumanReadableCartID.TabIndex = 2;
            this.txtHumanReadableCartID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtHumanReadableCartID.TextChanged += new System.EventHandler(this.txtHumanReadableCartID_TextChanged);
            this.txtHumanReadableCartID.Leave += new System.EventHandler(this.txtHumanReadableCartID_Leave);
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(172, 55);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(15, 20);
            this.customLabel3.TabIndex = 7;
            this.customLabel3.Text = "*";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(458, 19);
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
            this.customLabel1.Location = new System.Drawing.Point(172, 19);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 1;
            this.customLabel1.Text = "*";
            // 
            // lblHumanReadableCartID
            // 
            this.lblHumanReadableCartID.AutoSize = true;
            this.lblHumanReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHumanReadableCartID.Location = new System.Drawing.Point(12, 22);
            this.lblHumanReadableCartID.Name = "lblHumanReadableCartID";
            this.lblHumanReadableCartID.Size = new System.Drawing.Size(161, 15);
            this.lblHumanReadableCartID.TabIndex = 0;
            this.lblHumanReadableCartID.Text = "Human Readable Cart ID # :";
            // 
            // txtMachineReadableCartID
            // 
            this.txtMachineReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMachineReadableCartID.Location = new System.Drawing.Point(476, 19);
            this.txtMachineReadableCartID.Margin = new System.Windows.Forms.Padding(0);
            this.txtMachineReadableCartID.MaxLength = 10;
            this.txtMachineReadableCartID.Name = "txtMachineReadableCartID";
            this.txtMachineReadableCartID.Size = new System.Drawing.Size(123, 21);
            this.txtMachineReadableCartID.TabIndex = 5;
            this.txtMachineReadableCartID.TextChanged += new System.EventHandler(this.txtMachineReadableCartID_TextChanged);
            this.txtMachineReadableCartID.Leave += new System.EventHandler(this.txtMachineReadableCartID_Leave);
            // 
            // lblMachineReadableCartID
            // 
            this.lblMachineReadableCartID.AutoSize = true;
            this.lblMachineReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMachineReadableCartID.Location = new System.Drawing.Point(292, 22);
            this.lblMachineReadableCartID.Name = "lblMachineReadableCartID";
            this.lblMachineReadableCartID.Size = new System.Drawing.Size(168, 15);
            this.lblMachineReadableCartID.TabIndex = 3;
            this.lblMachineReadableCartID.Text = "Machine Readable Cart ID # :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(193, 55);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(405, 23);
            this.cboCustomer.TabIndex = 8;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(107, 58);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 6;
            this.lblCustomer.Text = "Customer :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 109);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(626, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(316, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(235, 16);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // CleanCartAssignmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(654, 176);
            this.Controls.Add(this.grpCleanCartAssignment);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CleanCartAssignmentForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clean Cart Assignment";
            this.Load += new System.EventHandler(this.PerformCleanCartAssignmentForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CleanCartAssignmentForm_KeyDown);
            this.grpCleanCartAssignment.ResumeLayout(false);
            this.grpCleanCartAssignment.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCleanCartAssignment;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblHumanReadableCartID;
        private CustomControls.CustomTextbox txtMachineReadableCartID;
        private CustomControls.CustomLabel lblMachineReadableCartID;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtHumanReadableCartID;
    }
}