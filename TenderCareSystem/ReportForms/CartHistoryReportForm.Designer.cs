namespace TenderCareSystem.ReportForms
{
    partial class CartHistoryReportForm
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
            this.cboCart = new CustomControls.CustomComboBox(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.lblCart = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblToDate = new CustomControls.CustomLabel(this.components);
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboCart
            // 
            this.cboCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCart.FormattingEnabled = true;
            this.cboCart.Location = new System.Drawing.Point(92, 50);
            this.cboCart.Name = "cboCart";
            this.cboCart.Size = new System.Drawing.Size(259, 23);
            this.cboCart.TabIndex = 36;
            this.cboCart.SelectedValueChanged += new System.EventHandler(this.cboCart_SelectedValueChanged);
            this.cboCart.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboCart_KeyDown);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(105, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblCart
            // 
            this.lblCart.AutoSize = true;
            this.lblCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCart.Location = new System.Drawing.Point(33, 53);
            this.lblCart.Name = "lblCart";
            this.lblCart.Size = new System.Drawing.Size(54, 15);
            this.lblCart.TabIndex = 35;
            this.lblCart.Text = "Cart ID#:";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 104);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(367, 55);
            this.grpButtons.TabIndex = 5;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(186, 19);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(259, 20);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(92, 21);
            this.dtpToDate.TabIndex = 22;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(198, 23);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(56, 15);
            this.lblToDate.TabIndex = 21;
            this.lblToDate.Text = "To Date :";
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.cboCart);
            this.grpOptions.Controls.Add(this.lblCart);
            this.grpOptions.Controls.Add(this.dtpToDate);
            this.grpOptions.Controls.Add(this.lblToDate);
            this.grpOptions.Controls.Add(this.dtpFromDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(12, 12);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(367, 86);
            this.grpOptions.TabIndex = 4;
            this.grpOptions.TabStop = false;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "MM/dd/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(92, 20);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(92, 21);
            this.dtpFromDate.TabIndex = 20;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(16, 23);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblFromDate.TabIndex = 19;
            this.lblFromDate.Text = "From Date :";
            // 
            // CartHistoryReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(392, 173);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpOptions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartHistoryReportForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cart History Report  Settings";
            this.Load += new System.EventHandler(this.CartHistoryReportForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CartHistoryReportForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomComboBox cboCart;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblCart;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel lblToDate;
        private System.Windows.Forms.GroupBox grpOptions;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
    }
}