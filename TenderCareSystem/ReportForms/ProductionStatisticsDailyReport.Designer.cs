namespace TenderCareSystem.ReportForms
{
    partial class ProductionStatisticsDailyReport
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
            this.dtpSelectDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpOptions.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.dtpSelectDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(13, 12);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(367, 57);
            this.grpOptions.TabIndex = 6;
            this.grpOptions.TabStop = false;
            // 
            // dtpSelectDate
            // 
            this.dtpSelectDate.CustomFormat = "MM/dd/yyyy";
            this.dtpSelectDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpSelectDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSelectDate.Location = new System.Drawing.Point(178, 20);
            this.dtpSelectDate.Name = "dtpSelectDate";
            this.dtpSelectDate.Size = new System.Drawing.Size(92, 21);
            this.dtpSelectDate.TabIndex = 20;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(102, 23);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(76, 15);
            this.lblFromDate.TabIndex = 19;
            this.lblFromDate.Text = "Select Date :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(13, 75);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(367, 55);
            this.grpButtons.TabIndex = 7;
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
            // ProductionStatisticsDailyReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 142);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.grpButtons);
            this.Name = "ProductionStatisticsDailyReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProductionStatisticsDailyReport";
            this.Load += new System.EventHandler(this.ProductionStatisticsDailyReport_Load);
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
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnOK;
    }
}