namespace TenderCareSystem.Forms
{
    partial class ReportViewerForm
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource4 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource5 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource6 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource7 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.rptViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlViewer = new System.Windows.Forms.Panel();
            this.pnlEmail = new System.Windows.Forms.Panel();
            this.btnSendEmail = new CustomControls.CustomButton(this.components);
            this.btnCreatePDF = new CustomControls.CustomButton(this.components);
            this.btnCreateAndEmailPDF = new CustomControls.CustomButton(this.components);
            this.pnlPrintDM = new System.Windows.Forms.Panel();
            this.btnPrintDM = new CustomControls.CustomButton(this.components);
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.prnDlgDM = new System.Windows.Forms.PrintDialog();
            this.DMBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlViewer.SuspendLayout();
            this.pnlEmail.SuspendLayout();
            this.pnlPrintDM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DMBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // rptViewer
            // 
            this.rptViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptViewer.DocumentMapWidth = 83;
            reportDataSource1.Name = "dsRoomItemsByWeight";
            reportDataSource1.Value = this.DMBindingSource;
            reportDataSource2.Name = "dsRoomItemsByQty";
            reportDataSource2.Value = this.DMBindingSource;
            reportDataSource3.Name = "dsSpaItemsByWeight";
            reportDataSource3.Value = this.DMBindingSource;
            reportDataSource4.Name = "dsSpaItemsByQty";
            reportDataSource4.Value = this.DMBindingSource;
            reportDataSource5.Name = "dsFAndBItemsByWeight";
            reportDataSource5.Value = this.DMBindingSource;
            reportDataSource6.Name = "dsFAndBItemsByQty";
            reportDataSource6.Value = this.DMBindingSource;
            reportDataSource7.Name = "dsLinenItems";
            reportDataSource7.Value = this.DMBindingSource;
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource1);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource2);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource3);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource4);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource5);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource6);
            this.rptViewer.LocalReport.DataSources.Add(reportDataSource7);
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
            this.rptViewer.Print += new Microsoft.Reporting.WinForms.ReportPrintEventHandler(this.rptViewer_Print);
            // 
            // pnlViewer
            // 
            this.pnlViewer.Controls.Add(this.rptViewer);
            this.pnlViewer.Location = new System.Drawing.Point(2, 5);
            this.pnlViewer.Name = "pnlViewer";
            this.pnlViewer.Size = new System.Drawing.Size(734, 676);
            this.pnlViewer.TabIndex = 17;
            // 
            // pnlEmail
            // 
            this.pnlEmail.Controls.Add(this.btnSendEmail);
            this.pnlEmail.Controls.Add(this.btnCreatePDF);
            this.pnlEmail.Controls.Add(this.btnCreateAndEmailPDF);
            this.pnlEmail.Location = new System.Drawing.Point(742, 5);
            this.pnlEmail.Name = "pnlEmail";
            this.pnlEmail.Size = new System.Drawing.Size(127, 128);
            this.pnlEmail.TabIndex = 18;
            // 
            // btnSendEmail
            // 
            this.btnSendEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSendEmail.Location = new System.Drawing.Point(112, 66);
            this.btnSendEmail.Name = "btnSendEmail";
            this.btnSendEmail.Size = new System.Drawing.Size(60, 53);
            this.btnSendEmail.TabIndex = 19;
            this.btnSendEmail.Text = "&Send Email";
            this.btnSendEmail.Visible = false;
            this.btnSendEmail.Click += new System.EventHandler(this.btnSendEmail_Click);
            // 
            // btnCreatePDF
            // 
            this.btnCreatePDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreatePDF.Location = new System.Drawing.Point(178, 66);
            this.btnCreatePDF.Name = "btnCreatePDF";
            this.btnCreatePDF.Size = new System.Drawing.Size(67, 53);
            this.btnCreatePDF.TabIndex = 18;
            this.btnCreatePDF.Text = "&Create PDF";
            this.btnCreatePDF.Visible = false;
            this.btnCreatePDF.Click += new System.EventHandler(this.btnCreatePDF_Click);
            // 
            // btnCreateAndEmailPDF
            // 
            this.btnCreateAndEmailPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateAndEmailPDF.Location = new System.Drawing.Point(3, 3);
            this.btnCreateAndEmailPDF.Name = "btnCreateAndEmailPDF";
            this.btnCreateAndEmailPDF.Size = new System.Drawing.Size(102, 53);
            this.btnCreateAndEmailPDF.TabIndex = 17;
            this.btnCreateAndEmailPDF.Text = "&Email DM";
            this.btnCreateAndEmailPDF.Click += new System.EventHandler(this.btnCreateAndEmailPDF_Click);
            // 
            // pnlPrintDM
            // 
            this.pnlPrintDM.Controls.Add(this.btnPrintDM);
            this.pnlPrintDM.Location = new System.Drawing.Point(745, 139);
            this.pnlPrintDM.Name = "pnlPrintDM";
            this.pnlPrintDM.Size = new System.Drawing.Size(112, 86);
            this.pnlPrintDM.TabIndex = 20;
            this.pnlPrintDM.Visible = false;
            // 
            // btnPrintDM
            // 
            this.btnPrintDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrintDM.Location = new System.Drawing.Point(3, 10);
            this.btnPrintDM.Name = "btnPrintDM";
            this.btnPrintDM.Size = new System.Drawing.Size(102, 33);
            this.btnPrintDM.TabIndex = 0;
            this.btnPrintDM.Text = "&Print DM";
            this.btnPrintDM.UseVisualStyleBackColor = true;
            this.btnPrintDM.Visible = false;
            this.btnPrintDM.Click += new System.EventHandler(this.btnPrintDM_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // prnDlgDM
            // 
            this.prnDlgDM.AllowCurrentPage = true;
            this.prnDlgDM.AllowSelection = true;
            this.prnDlgDM.AllowSomePages = true;
            this.prnDlgDM.PrintToFile = true;
            this.prnDlgDM.UseEXDialog = true;
            // 
            // DMBindingSource
            // 
            this.DMBindingSource.DataMember = "DM";
            // 
            // ReportViewerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(852, 685);
            this.Controls.Add(this.pnlPrintDM);
            this.Controls.Add(this.pnlEmail);
            this.Controls.Add(this.pnlViewer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Name = "ReportViewerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report Viewer";
            this.Load += new System.EventHandler(this.ReportViewerForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ReportViewerForm_KeyDown);
            this.pnlViewer.ResumeLayout(false);
            this.pnlEmail.ResumeLayout(false);
            this.pnlPrintDM.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DMBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptViewer;
        private System.Windows.Forms.Panel pnlViewer;
        private CustomControls.CustomButton btnCreatePDF;
        private CustomControls.CustomButton btnCreateAndEmailPDF;
        private System.Windows.Forms.Panel pnlEmail;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintDialog prnDlgDM;
        private CustomControls.CustomButton btnSendEmail;
        private System.Windows.Forms.Panel pnlPrintDM;
        private CustomControls.CustomButton btnPrintDM;
        private System.Windows.Forms.BindingSource DMBindingSource;
    }
}