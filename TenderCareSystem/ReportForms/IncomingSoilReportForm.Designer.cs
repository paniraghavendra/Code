namespace TenderCareSystem.ReportForms
{
    partial class IncomingSoilReportForm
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
            this.txtRoomsQty = new CustomControls.CustomTextbox(this.components);
            this.lblRoomsQty = new CustomControls.CustomLabel(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.cboToTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.lblToTime = new CustomControls.CustomLabel(this.components);
            this.cboToTimeMins = new CustomControls.CustomComboBox(this.components);
            this.lblFromTime = new CustomControls.CustomLabel(this.components);
            this.cboToTimeAmPm = new CustomControls.CustomComboBox(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.cboFromTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.cboFromTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboFromTimeAmPm = new CustomControls.CustomComboBox(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblToDate = new CustomControls.CustomLabel(this.components);
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpOptions.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.txtRoomsQty);
            this.grpOptions.Controls.Add(this.lblRoomsQty);
            this.grpOptions.Controls.Add(this.cboDivision);
            this.grpOptions.Controls.Add(this.lblDivision);
            this.grpOptions.Controls.Add(this.cboToTimeHrs);
            this.grpOptions.Controls.Add(this.lblToTime);
            this.grpOptions.Controls.Add(this.cboToTimeMins);
            this.grpOptions.Controls.Add(this.lblFromTime);
            this.grpOptions.Controls.Add(this.cboToTimeAmPm);
            this.grpOptions.Controls.Add(this.cboCustomer);
            this.grpOptions.Controls.Add(this.cboFromTimeHrs);
            this.grpOptions.Controls.Add(this.lblCustomer);
            this.grpOptions.Controls.Add(this.cboFromTimeMins);
            this.grpOptions.Controls.Add(this.cboFromTimeAmPm);
            this.grpOptions.Controls.Add(this.dtpToDate);
            this.grpOptions.Controls.Add(this.lblToDate);
            this.grpOptions.Controls.Add(this.dtpFromDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(12, 0);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(395, 164);
            this.grpOptions.TabIndex = 4;
            this.grpOptions.TabStop = false;
            // 
            // txtRoomsQty
            // 
            this.txtRoomsQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtRoomsQty.Location = new System.Drawing.Point(94, 135);
            this.txtRoomsQty.Margin = new System.Windows.Forms.Padding(0);
            this.txtRoomsQty.MaxLength = 4;
            this.txtRoomsQty.Name = "txtRoomsQty";
            this.txtRoomsQty.Size = new System.Drawing.Size(100, 21);
            this.txtRoomsQty.TabIndex = 40;
            this.txtRoomsQty.Text = "0";
            this.txtRoomsQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblRoomsQty
            // 
            this.lblRoomsQty.AutoSize = true;
            this.lblRoomsQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRoomsQty.Location = new System.Drawing.Point(21, 135);
            this.lblRoomsQty.Name = "lblRoomsQty";
            this.lblRoomsQty.Size = new System.Drawing.Size(76, 15);
            this.lblRoomsQty.TabIndex = 39;
            this.lblRoomsQty.Text = "Rooms Qty. :";
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(92, 105);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(286, 23);
            this.cboDivision.TabIndex = 38;
            this.cboDivision.SelectionChangeCommitted += new System.EventHandler(this.cboDivision_SelectionChangeCommitted);
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(21, 107);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(56, 15);
            this.lblDivision.TabIndex = 37;
            this.lblDivision.Text = "Division :";
            // 
            // cboToTimeHrs
            // 
            this.cboToTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboToTimeHrs.FormattingEnabled = true;
            this.cboToTimeHrs.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.cboToTimeHrs.Location = new System.Drawing.Point(237, 48);
            this.cboToTimeHrs.Name = "cboToTimeHrs";
            this.cboToTimeHrs.Size = new System.Drawing.Size(45, 23);
            this.cboToTimeHrs.TabIndex = 9;
            // 
            // lblToTime
            // 
            this.lblToTime.AutoSize = true;
            this.lblToTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToTime.Location = new System.Drawing.Point(190, 51);
            this.lblToTime.Name = "lblToTime";
            this.lblToTime.Size = new System.Drawing.Size(41, 15);
            this.lblToTime.TabIndex = 36;
            this.lblToTime.Text = "Time :";
            // 
            // cboToTimeMins
            // 
            this.cboToTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboToTimeMins.FormattingEnabled = true;
            this.cboToTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboToTimeMins.Location = new System.Drawing.Point(285, 48);
            this.cboToTimeMins.Name = "cboToTimeMins";
            this.cboToTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboToTimeMins.TabIndex = 10;
            // 
            // lblFromTime
            // 
            this.lblFromTime.AutoSize = true;
            this.lblFromTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromTime.Location = new System.Drawing.Point(190, 23);
            this.lblFromTime.Name = "lblFromTime";
            this.lblFromTime.Size = new System.Drawing.Size(41, 15);
            this.lblFromTime.TabIndex = 35;
            this.lblFromTime.Text = "Time :";
            // 
            // cboToTimeAmPm
            // 
            this.cboToTimeAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToTimeAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboToTimeAmPm.FormattingEnabled = true;
            this.cboToTimeAmPm.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cboToTimeAmPm.Location = new System.Drawing.Point(333, 48);
            this.cboToTimeAmPm.Name = "cboToTimeAmPm";
            this.cboToTimeAmPm.Size = new System.Drawing.Size(45, 23);
            this.cboToTimeAmPm.TabIndex = 11;
            this.cboToTimeAmPm.Visible = false;
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(92, 76);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(286, 23);
            this.cboCustomer.TabIndex = 34;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // cboFromTimeHrs
            // 
            this.cboFromTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromTimeHrs.FormattingEnabled = true;
            this.cboFromTimeHrs.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.cboFromTimeHrs.Location = new System.Drawing.Point(237, 20);
            this.cboFromTimeHrs.Name = "cboFromTimeHrs";
            this.cboFromTimeHrs.Size = new System.Drawing.Size(45, 23);
            this.cboFromTimeHrs.TabIndex = 6;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(21, 79);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 33;
            this.lblCustomer.Text = "Customer :";
            // 
            // cboFromTimeMins
            // 
            this.cboFromTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromTimeMins.FormattingEnabled = true;
            this.cboFromTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboFromTimeMins.Location = new System.Drawing.Point(285, 20);
            this.cboFromTimeMins.Name = "cboFromTimeMins";
            this.cboFromTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboFromTimeMins.TabIndex = 7;
            // 
            // cboFromTimeAmPm
            // 
            this.cboFromTimeAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromTimeAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromTimeAmPm.FormattingEnabled = true;
            this.cboFromTimeAmPm.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cboFromTimeAmPm.Location = new System.Drawing.Point(333, 20);
            this.cboFromTimeAmPm.Name = "cboFromTimeAmPm";
            this.cboFromTimeAmPm.Size = new System.Drawing.Size(45, 23);
            this.cboFromTimeAmPm.TabIndex = 8;
            this.cboFromTimeAmPm.Visible = false;
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(92, 48);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(92, 21);
            this.dtpToDate.TabIndex = 22;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(21, 51);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(56, 15);
            this.lblToDate.TabIndex = 21;
            this.lblToDate.Text = "To Date :";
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
            this.lblFromDate.Location = new System.Drawing.Point(21, 23);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblFromDate.TabIndex = 19;
            this.lblFromDate.Text = "From Date :";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(200, 19);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 164);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(395, 52);
            this.grpButtons.TabIndex = 5;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(119, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // IncomingSoilReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(418, 228);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IncomingSoilReportForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Incoming Soil Report Settings";
            this.Load += new System.EventHandler(this.IncomingSoilReportForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.IncomingSoilReportForm_KeyDown);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpOptions;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel lblToDate;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
        private CustomControls.CustomButton btnClose;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel lblToTime;
        private CustomControls.CustomLabel lblFromTime;
        private CustomControls.CustomComboBox cboFromTimeHrs;
        private CustomControls.CustomComboBox cboFromTimeMins;
        private CustomControls.CustomComboBox cboFromTimeAmPm;
        private CustomControls.CustomComboBox cboToTimeHrs;
        private CustomControls.CustomComboBox cboToTimeMins;
        private CustomControls.CustomComboBox cboToTimeAmPm;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomLabel lblRoomsQty;
        private CustomControls.CustomTextbox txtRoomsQty;
    }
}