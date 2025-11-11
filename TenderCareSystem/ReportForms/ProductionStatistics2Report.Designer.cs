namespace TenderCareSystem.ReportForms
{
    partial class ProductionStatistics2Report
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
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.txtSoilFactor = new CustomControls.CustomDecimalTextBox(this.components);
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.dtpSelectDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnGenerateReport = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpOptions.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.customLabel3);
            this.grpOptions.Controls.Add(this.txtSoilFactor);
            this.grpOptions.Controls.Add(this.textBox2);
            this.grpOptions.Controls.Add(this.customLabel2);
            this.grpOptions.Controls.Add(this.customLabel1);
            this.grpOptions.Controls.Add(this.cboCustomer);
            this.grpOptions.Controls.Add(this.lblCustomer);
            this.grpOptions.Controls.Add(this.dtpSelectDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(16, 15);
            this.grpOptions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpOptions.Size = new System.Drawing.Size(909, 155);
            this.grpOptions.TabIndex = 8;
            this.grpOptions.TabStop = false;
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(364, 91);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(21, 18);
            this.customLabel3.TabIndex = 43;
            this.customLabel3.Text = "%";
            // 
            // txtSoilFactor
            // 
            this.txtSoilFactor.Location = new System.Drawing.Point(239, 87);
            this.txtSoilFactor.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSoilFactor.Name = "txtSoilFactor";
            this.txtSoilFactor.Size = new System.Drawing.Size(120, 22);
            this.txtSoilFactor.TabIndex = 42;
            this.txtSoilFactor.Text = "10.0";
            this.txtSoilFactor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox2
            // 
            this.textBox2.Enabled = false;
            this.textBox2.Location = new System.Drawing.Point(684, 91);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(119, 22);
            this.textBox2.TabIndex = 40;
            this.textBox2.Text = "30 Days";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(425, 89);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(226, 18);
            this.customLabel2.TabIndex = 39;
            this.customLabel2.Text = "% Distribution Evaluation Period :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(136, 87);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(88, 18);
            this.customLabel1.TabIndex = 37;
            this.customLabel1.Text = "Soil Factor :";
            this.customLabel1.Click += new System.EventHandler(this.customLabel1_Click);
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Enabled = false;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(520, 25);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(380, 26);
            this.cboCustomer.TabIndex = 36;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(425, 28);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(82, 18);
            this.lblCustomer.TabIndex = 35;
            this.lblCustomer.Text = "Customer :";
            // 
            // dtpSelectDate
            // 
            this.dtpSelectDate.CustomFormat = "MM/dd/yyyy";
            this.dtpSelectDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpSelectDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSelectDate.Location = new System.Drawing.Point(237, 25);
            this.dtpSelectDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpSelectDate.Name = "dtpSelectDate";
            this.dtpSelectDate.Size = new System.Drawing.Size(121, 24);
            this.dtpSelectDate.TabIndex = 20;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(136, 28);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(92, 18);
            this.lblFromDate.TabIndex = 19;
            this.lblFromDate.Text = "Select Date :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnGenerateReport);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(16, 177);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Size = new System.Drawing.Size(909, 68);
            this.grpButtons.TabIndex = 9;
            this.grpButtons.TabStop = false;
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnGenerateReport.Location = new System.Drawing.Point(463, 23);
            this.btnGenerateReport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(163, 28);
            this.btnGenerateReport.TabIndex = 1;
            this.btnGenerateReport.Text = "&Generate Report";
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // btnOK
            // 
            this.btnOK.Enabled = false;
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(211, 23);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(184, 28);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Calculate Distribution";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // ProductionStatistics2Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(941, 260);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.grpButtons);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ProductionStatistics2Report";
            this.Text = "Production Statistics";
            this.Load += new System.EventHandler(this.ProductionStatistics2Report_Load);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpOptions;
        private CustomControls.CustomDateTimePicker dtpSelectDate;
        private CustomControls.CustomLabel lblFromDate;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnGenerateReport;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.TextBox textBox2;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomDecimalTextBox txtSoilFactor;
        private CustomControls.CustomLabel customLabel3;
    }
}