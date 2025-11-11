namespace TenderCareSystem.ReportForms
{
    partial class PPOHReportForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.dtpSelectDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnGenerateNewReport = new CustomControls.CustomButton(this.components);
            this.btnGenerateReport = new CustomControls.CustomButton(this.components);
            this.panel1.SuspendLayout();
            this.grpOptions.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.grpOptions);
            this.panel1.Controls.Add(this.grpButtons);
            this.panel1.Location = new System.Drawing.Point(16, 15);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(532, 212);
            this.panel1.TabIndex = 0;
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.dtpSelectDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(4, 26);
            this.grpOptions.Margin = new System.Windows.Forms.Padding(4);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Padding = new System.Windows.Forms.Padding(4);
            this.grpOptions.Size = new System.Drawing.Size(521, 100);
            this.grpOptions.TabIndex = 10;
            this.grpOptions.TabStop = false;
            // 
            // dtpSelectDate
            // 
            this.dtpSelectDate.CustomFormat = "MM/dd/yyyy";
            this.dtpSelectDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpSelectDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSelectDate.Location = new System.Drawing.Point(231, 41);
            this.dtpSelectDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpSelectDate.Name = "dtpSelectDate";
            this.dtpSelectDate.Size = new System.Drawing.Size(121, 24);
            this.dtpSelectDate.TabIndex = 20;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(129, 44);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(92, 18);
            this.lblFromDate.TabIndex = 19;
            this.lblFromDate.Text = "Select Date :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnGenerateNewReport);
            this.grpButtons.Controls.Add(this.btnGenerateReport);
            this.grpButtons.Location = new System.Drawing.Point(4, 133);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(521, 68);
            this.grpButtons.TabIndex = 11;
            this.grpButtons.TabStop = false;
            this.grpButtons.Enter += new System.EventHandler(this.grpButtons_Enter);
            // 
            // btnGenerateNewReport
            // 
            this.btnGenerateNewReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnGenerateNewReport.Location = new System.Drawing.Point(180, 23);
            this.btnGenerateNewReport.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerateNewReport.Name = "btnGenerateNewReport";
            this.btnGenerateNewReport.Size = new System.Drawing.Size(163, 28);
            this.btnGenerateNewReport.TabIndex = 2;
            this.btnGenerateNewReport.Text = "Generate Report";
            this.btnGenerateNewReport.Click += new System.EventHandler(this.customButton1_Click);
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnGenerateReport.Location = new System.Drawing.Point(27, 23);
            this.btnGenerateReport.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(51, 28);
            this.btnGenerateReport.TabIndex = 1;
            this.btnGenerateReport.Text = "&Generate Report";
            this.btnGenerateReport.Visible = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // PPOHReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(556, 240);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PPOHReportForm";
            this.Text = "Labor Projection Report";
            this.Load += new System.EventHandler(this.PPOHReportForm_Load);
            this.panel1.ResumeLayout(false);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox grpOptions;
        private CustomControls.CustomDateTimePicker dtpSelectDate;
        private CustomControls.CustomLabel lblFromDate;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnGenerateReport;
        private CustomControls.CustomButton btnGenerateNewReport;
    }
}