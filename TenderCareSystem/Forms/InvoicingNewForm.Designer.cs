namespace TenderCareSystem.Forms
{
    partial class InvoicingNewForm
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.customButton1 = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboTodateMins = new CustomControls.CustomComboBox(this.components);
            this.cboTodateHrs = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblToDate = new CustomControls.CustomLabel(this.components);
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(8, 8);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(584, 208);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.customButton1);
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Controls.Add(this.btnOK);
            this.panel2.Location = new System.Drawing.Point(3, 161);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(571, 44);
            this.panel2.TabIndex = 1;
            // 
            // customButton1
            // 
            this.customButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customButton1.Location = new System.Drawing.Point(147, 11);
            this.customButton1.Name = "customButton1";
            this.customButton1.Size = new System.Drawing.Size(75, 23);
            this.customButton1.TabIndex = 6;
            this.customButton1.Text = "&All";
            this.customButton1.Visible = false;
            this.customButton1.Click += new System.EventHandler(this.customButton1_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(309, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(228, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboTodateMins);
            this.groupBox1.Controls.Add(this.cboTodateHrs);
            this.groupBox1.Controls.Add(this.cboFromDateTimeMins);
            this.groupBox1.Controls.Add(this.cboFromDateTimeHrs);
            this.groupBox1.Controls.Add(this.cboDivision);
            this.groupBox1.Controls.Add(this.lblDivision);
            this.groupBox1.Controls.Add(this.cboCustomer);
            this.groupBox1.Controls.Add(this.lblCustomer);
            this.groupBox1.Controls.Add(this.dtpToDate);
            this.groupBox1.Controls.Add(this.lblToDate);
            this.groupBox1.Controls.Add(this.dtpFromDate);
            this.groupBox1.Controls.Add(this.lblFromDate);
            this.groupBox1.Location = new System.Drawing.Point(2, 2);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(572, 155);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // cboTodateMins
            // 
            this.cboTodateMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTodateMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTodateMins.FormattingEnabled = true;
            this.cboTodateMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboTodateMins.Location = new System.Drawing.Point(513, 29);
            this.cboTodateMins.Name = "cboTodateMins";
            this.cboTodateMins.Size = new System.Drawing.Size(43, 23);
            this.cboTodateMins.TabIndex = 48;
            // 
            // cboTodateHrs
            // 
            this.cboTodateHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTodateHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTodateHrs.FormattingEnabled = true;
            this.cboTodateHrs.Items.AddRange(new object[] {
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
            this.cboTodateHrs.Location = new System.Drawing.Point(469, 29);
            this.cboTodateHrs.Name = "cboTodateHrs";
            this.cboTodateHrs.Size = new System.Drawing.Size(43, 23);
            this.cboTodateHrs.TabIndex = 47;
            // 
            // cboFromDateTimeMins
            // 
            this.cboFromDateTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromDateTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromDateTimeMins.FormattingEnabled = true;
            this.cboFromDateTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboFromDateTimeMins.Location = new System.Drawing.Point(232, 29);
            this.cboFromDateTimeMins.Name = "cboFromDateTimeMins";
            this.cboFromDateTimeMins.Size = new System.Drawing.Size(43, 23);
            this.cboFromDateTimeMins.TabIndex = 46;
            // 
            // cboFromDateTimeHrs
            // 
            this.cboFromDateTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromDateTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromDateTimeHrs.FormattingEnabled = true;
            this.cboFromDateTimeHrs.Items.AddRange(new object[] {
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
            this.cboFromDateTimeHrs.Location = new System.Drawing.Point(187, 29);
            this.cboFromDateTimeHrs.Name = "cboFromDateTimeHrs";
            this.cboFromDateTimeHrs.Size = new System.Drawing.Size(43, 23);
            this.cboFromDateTimeHrs.TabIndex = 45;
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(173, 100);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(265, 23);
            this.cboDivision.TabIndex = 44;
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(93, 102);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(76, 15);
            this.lblDivision.TabIndex = 43;
            this.lblDivision.Text = "Cost Center :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(173, 66);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(265, 23);
            this.cboCustomer.TabIndex = 42;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(93, 68);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 41;
            this.lblCustomer.Text = "Customer :";
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(375, 29);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(92, 21);
            this.dtpToDate.TabIndex = 40;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(315, 29);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(56, 15);
            this.lblToDate.TabIndex = 39;
            this.lblToDate.Text = "To Date :";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "MM/dd/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(93, 29);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(92, 21);
            this.dtpFromDate.TabIndex = 38;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(16, 29);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblFromDate.TabIndex = 37;
            this.lblFromDate.Text = "From Date :";
            // 
            // InvoicingNewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 224);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "InvoicingNewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bulk Invoicing";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.InvoicingNewForm_FormClosing);
            this.Load += new System.EventHandler(this.InvoicingNewForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel lblToDate;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboFromDateTimeMins;
        private CustomControls.CustomComboBox cboFromDateTimeHrs;
        private CustomControls.CustomComboBox cboTodateMins;
        private CustomControls.CustomComboBox cboTodateHrs;
        private CustomControls.CustomButton customButton1;
    }
}