namespace ReportAutomationScheduler
{
    partial class ReportViewer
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource22 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource23 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource24 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource25 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource26 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource27 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource28 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.rptViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // rptViewer
            // 
            this.rptViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptViewer.DocumentMapWidth = 83;
            reportDataSource22.Name = "dsRoomItemsByWeight";
            reportDataSource22.Value = null;
            reportDataSource23.Name = "dsRoomItemsByQty";
            reportDataSource23.Value = null;
            reportDataSource24.Name = "dsSpaItemsByWeight";
            reportDataSource24.Value = null;
            reportDataSource25.Name = "dsSpaItemsByQty";
            reportDataSource25.Value = null;
            reportDataSource26.Name = "dsFAndBItemsByWeight";
            reportDataSource26.Value = null;
            reportDataSource27.Name = "dsFAndBItemsByQty";
            reportDataSource27.Value = null;
            reportDataSource28.Name = "dsLinenItems";
            reportDataSource28.Value = null;
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource22);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource23);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource24);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource25);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource26);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource27);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource28);
            this.rptViewer.LocalReport.EnableExternalImages = true;
            this.rptViewer.LocalReport.ReportEmbeddedResource = "TenderCareSystem.bin.Debug.Reports.DM.rdlc";
            this.rptViewer.Location = new System.Drawing.Point(0, 0);
            this.rptViewer.Name = "rptViewer";
            this.rptViewer.ShowFindControls = false;
            this.rptViewer.ShowParameterPrompts = false;
            this.rptViewer.ShowRefreshButton = false;
            this.rptViewer.ShowStopButton = false;
            this.rptViewer.Size = new System.Drawing.Size(734, 676);
            this.rptViewer.TabIndex = 0;
            // 
            // ReportViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(852, 685);
            this.Name = "ReportViewer";
            this.Text = "ReportViewer";
            this.Load += new System.EventHandler(this.ReportViewer_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptViewer;
    }
}