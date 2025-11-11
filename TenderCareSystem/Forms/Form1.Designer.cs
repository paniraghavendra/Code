namespace TenderCareSystem.Forms
{
    partial class Form1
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
            this.dgvData = new CustomControls.CustomDataGridView(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvMultiDM = new CustomControls.CustomDataGridView(this.components);
            this.cmdNegativeValue = new System.Windows.Forms.Button();
            this.cmdUpdateWrongValue = new System.Windows.Forms.Button();
            this.btnDeleteDuplicate = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvHeaderDetail = new System.Windows.Forms.DataGridView();
            this.btnOCNHeaderDetail = new System.Windows.Forms.Button();
            this.btnmanifestheaderanddetail = new System.Windows.Forms.Button();
            this.lblMultipleDMValue = new CustomControls.CustomLabel(this.components);
            this.lblDiff = new CustomControls.CustomLabel(this.components);
            this.lblLIC = new CustomControls.CustomLabel(this.components);
            this.lblCS = new CustomControls.CustomLabel(this.components);
            this.cboToTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.lblToTime = new CustomControls.CustomLabel(this.components);
            this.cboToTimeMins = new CustomControls.CustomComboBox(this.components);
            this.lblFromTime = new CustomControls.CustomLabel(this.components);
            this.cboFromTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboFromTimeMins = new CustomControls.CustomComboBox(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblToDate = new CustomControls.CustomLabel(this.components);
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.button2 = new System.Windows.Forms.Button();
            this.btnHBInsertforCS = new System.Windows.Forms.Button();
            this.btnHBDuplicate = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMultiDM)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeaderDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvData);
            this.panel1.Location = new System.Drawing.Point(12, 162);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(578, 317);
            this.panel1.TabIndex = 0;
            // 
            // dgvData
            // 
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvData.Location = new System.Drawing.Point(3, 7);
            this.dgvData.Name = "dgvData";
            this.dgvData.ReadOnly = true;
            this.dgvData.RowTemplate.Height = 24;
            this.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvData.Size = new System.Drawing.Size(572, 307);
            this.dgvData.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(854, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(93, 33);
            this.button1.TabIndex = 47;
            this.button1.Text = "Get Data";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvMultiDM);
            this.panel2.Location = new System.Drawing.Point(15, 527);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(580, 231);
            this.panel2.TabIndex = 51;
            // 
            // dgvMultiDM
            // 
            this.dgvMultiDM.AllowUserToAddRows = false;
            this.dgvMultiDM.AllowUserToDeleteRows = false;
            this.dgvMultiDM.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMultiDM.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvMultiDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvMultiDM.Location = new System.Drawing.Point(3, 3);
            this.dgvMultiDM.Name = "dgvMultiDM";
            this.dgvMultiDM.ReadOnly = true;
            this.dgvMultiDM.RowTemplate.Height = 24;
            this.dgvMultiDM.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMultiDM.Size = new System.Drawing.Size(569, 225);
            this.dgvMultiDM.TabIndex = 0;
            // 
            // cmdNegativeValue
            // 
            this.cmdNegativeValue.Location = new System.Drawing.Point(442, 71);
            this.cmdNegativeValue.Name = "cmdNegativeValue";
            this.cmdNegativeValue.Size = new System.Drawing.Size(129, 33);
            this.cmdNegativeValue.TabIndex = 53;
            this.cmdNegativeValue.Text = "Update -Ve value";
            this.cmdNegativeValue.UseVisualStyleBackColor = true;
            this.cmdNegativeValue.Click += new System.EventHandler(this.cmdNegativeValue_Click);
            // 
            // cmdUpdateWrongValue
            // 
            this.cmdUpdateWrongValue.Location = new System.Drawing.Point(635, 71);
            this.cmdUpdateWrongValue.Name = "cmdUpdateWrongValue";
            this.cmdUpdateWrongValue.Size = new System.Drawing.Size(180, 33);
            this.cmdUpdateWrongValue.TabIndex = 54;
            this.cmdUpdateWrongValue.Text = "Update wrong value";
            this.cmdUpdateWrongValue.UseVisualStyleBackColor = true;
            this.cmdUpdateWrongValue.Click += new System.EventHandler(this.cmdUpdateWrongValue_Click);
            // 
            // btnDeleteDuplicate
            // 
            this.btnDeleteDuplicate.Location = new System.Drawing.Point(872, 70);
            this.btnDeleteDuplicate.Name = "btnDeleteDuplicate";
            this.btnDeleteDuplicate.Size = new System.Drawing.Size(129, 33);
            this.btnDeleteDuplicate.TabIndex = 55;
            this.btnDeleteDuplicate.Text = "Delete Duplicate entries";
            this.btnDeleteDuplicate.UseVisualStyleBackColor = true;
            this.btnDeleteDuplicate.Click += new System.EventHandler(this.btnDeleteDuplicate_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dgvHeaderDetail);
            this.panel3.Location = new System.Drawing.Point(621, 162);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(641, 592);
            this.panel3.TabIndex = 56;
            // 
            // dgvHeaderDetail
            // 
            this.dgvHeaderDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHeaderDetail.Location = new System.Drawing.Point(3, 7);
            this.dgvHeaderDetail.Name = "dgvHeaderDetail";
            this.dgvHeaderDetail.RowTemplate.Height = 24;
            this.dgvHeaderDetail.Size = new System.Drawing.Size(635, 582);
            this.dgvHeaderDetail.TabIndex = 0;
            this.dgvHeaderDetail.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHeaderDetail_CellDoubleClick);
            // 
            // btnOCNHeaderDetail
            // 
            this.btnOCNHeaderDetail.Location = new System.Drawing.Point(967, 24);
            this.btnOCNHeaderDetail.Name = "btnOCNHeaderDetail";
            this.btnOCNHeaderDetail.Size = new System.Drawing.Size(75, 33);
            this.btnOCNHeaderDetail.TabIndex = 57;
            this.btnOCNHeaderDetail.Text = "OCN H &D";
            this.btnOCNHeaderDetail.UseVisualStyleBackColor = true;
            this.btnOCNHeaderDetail.Click += new System.EventHandler(this.btnOCNHeaderDetail_Click);
            // 
            // btnmanifestheaderanddetail
            // 
            this.btnmanifestheaderanddetail.Location = new System.Drawing.Point(1064, 25);
            this.btnmanifestheaderanddetail.Name = "btnmanifestheaderanddetail";
            this.btnmanifestheaderanddetail.Size = new System.Drawing.Size(137, 33);
            this.btnmanifestheaderanddetail.TabIndex = 58;
            this.btnmanifestheaderanddetail.Text = "Manifest H &D";
            this.btnmanifestheaderanddetail.UseVisualStyleBackColor = true;
            // 
            // lblMultipleDMValue
            // 
            this.lblMultipleDMValue.AutoSize = true;
            this.lblMultipleDMValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMultipleDMValue.Location = new System.Drawing.Point(345, 491);
            this.lblMultipleDMValue.Name = "lblMultipleDMValue";
            this.lblMultipleDMValue.Size = new System.Drawing.Size(245, 18);
            this.lblMultipleDMValue.TabIndex = 52;
            this.lblMultipleDMValue.Text = "CS - LIC difference for multiple DM- ";
            // 
            // lblDiff
            // 
            this.lblDiff.AutoSize = true;
            this.lblDiff.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiff.ForeColor = System.Drawing.Color.Red;
            this.lblDiff.Location = new System.Drawing.Point(796, 123);
            this.lblDiff.Name = "lblDiff";
            this.lblDiff.Size = new System.Drawing.Size(364, 18);
            this.lblDiff.TabIndex = 50;
            this.lblDiff.Text = "CS - LIC difference for Calculation Missmatch- ";
            // 
            // lblLIC
            // 
            this.lblLIC.AutoSize = true;
            this.lblLIC.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblLIC.ForeColor = System.Drawing.Color.Red;
            this.lblLIC.Location = new System.Drawing.Point(496, 123);
            this.lblLIC.Name = "lblLIC";
            this.lblLIC.Size = new System.Drawing.Size(180, 18);
            this.lblLIC.TabIndex = 49;
            this.lblLIC.Text = "LIC Total Net Weight - ";
            // 
            // lblCS
            // 
            this.lblCS.AutoSize = true;
            this.lblCS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblCS.ForeColor = System.Drawing.Color.Red;
            this.lblCS.Location = new System.Drawing.Point(29, 123);
            this.lblCS.Name = "lblCS";
            this.lblCS.Size = new System.Drawing.Size(267, 18);
            this.lblCS.TabIndex = 48;
            this.lblCS.Text = "Clean Shipping Total Net Weight - ";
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
            this.cboToTimeHrs.Location = new System.Drawing.Point(723, 27);
            this.cboToTimeHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboToTimeHrs.Name = "cboToTimeHrs";
            this.cboToTimeHrs.Size = new System.Drawing.Size(59, 26);
            this.cboToTimeHrs.TabIndex = 39;
            // 
            // lblToTime
            // 
            this.lblToTime.AutoSize = true;
            this.lblToTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToTime.Location = new System.Drawing.Point(660, 31);
            this.lblToTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToTime.Name = "lblToTime";
            this.lblToTime.Size = new System.Drawing.Size(49, 18);
            this.lblToTime.TabIndex = 46;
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
            this.cboToTimeMins.Location = new System.Drawing.Point(787, 27);
            this.cboToTimeMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboToTimeMins.Name = "cboToTimeMins";
            this.cboToTimeMins.Size = new System.Drawing.Size(59, 26);
            this.cboToTimeMins.TabIndex = 40;
            // 
            // lblFromTime
            // 
            this.lblFromTime.AutoSize = true;
            this.lblFromTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromTime.Location = new System.Drawing.Point(249, 26);
            this.lblFromTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFromTime.Name = "lblFromTime";
            this.lblFromTime.Size = new System.Drawing.Size(49, 18);
            this.lblFromTime.TabIndex = 45;
            this.lblFromTime.Text = "Time :";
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
            this.cboFromTimeHrs.Location = new System.Drawing.Point(300, 23);
            this.cboFromTimeHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboFromTimeHrs.Name = "cboFromTimeHrs";
            this.cboFromTimeHrs.Size = new System.Drawing.Size(59, 26);
            this.cboFromTimeHrs.TabIndex = 37;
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
            this.cboFromTimeMins.Location = new System.Drawing.Point(364, 23);
            this.cboFromTimeMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboFromTimeMins.Name = "cboFromTimeMins";
            this.cboFromTimeMins.Size = new System.Drawing.Size(59, 26);
            this.cboFromTimeMins.TabIndex = 38;
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(534, 27);
            this.dtpToDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(121, 24);
            this.dtpToDate.TabIndex = 44;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(439, 31);
            this.lblToDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(69, 18);
            this.lblToDate.TabIndex = 43;
            this.lblToDate.Text = "To Date :";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "MM/dd/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(119, 23);
            this.dtpFromDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(121, 24);
            this.dtpFromDate.TabIndex = 42;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(24, 26);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(87, 18);
            this.lblFromDate.TabIndex = 41;
            this.lblFromDate.Text = "From Date :";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(27, 70);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(175, 33);
            this.button2.TabIndex = 59;
            this.button2.Text = "Update manifest data";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnHBInsertforCS
            // 
            this.btnHBInsertforCS.Location = new System.Drawing.Point(1019, 70);
            this.btnHBInsertforCS.Name = "btnHBInsertforCS";
            this.btnHBInsertforCS.Size = new System.Drawing.Size(129, 33);
            this.btnHBInsertforCS.TabIndex = 60;
            this.btnHBInsertforCS.Text = "HB Insert for CS";
            this.btnHBInsertforCS.UseVisualStyleBackColor = true;
            this.btnHBInsertforCS.Click += new System.EventHandler(this.btnHBInsertforCS_Click);
            // 
            // btnHBDuplicate
            // 
            this.btnHBDuplicate.Location = new System.Drawing.Point(1130, 108);
            this.btnHBDuplicate.Name = "btnHBDuplicate";
            this.btnHBDuplicate.Size = new System.Drawing.Size(129, 33);
            this.btnHBDuplicate.TabIndex = 61;
            this.btnHBDuplicate.Text = "HB Duplicate";
            this.btnHBDuplicate.UseVisualStyleBackColor = true;
            this.btnHBDuplicate.Click += new System.EventHandler(this.btnHBDuplicate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1274, 766);
            this.Controls.Add(this.btnHBDuplicate);
            this.Controls.Add(this.btnHBInsertforCS);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnmanifestheaderanddetail);
            this.Controls.Add(this.btnOCNHeaderDetail);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnDeleteDuplicate);
            this.Controls.Add(this.cmdUpdateWrongValue);
            this.Controls.Add(this.cmdNegativeValue);
            this.Controls.Add(this.lblMultipleDMValue);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblDiff);
            this.Controls.Add(this.lblLIC);
            this.Controls.Add(this.lblCS);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cboToTimeHrs);
            this.Controls.Add(this.lblToTime);
            this.Controls.Add(this.cboToTimeMins);
            this.Controls.Add(this.lblFromTime);
            this.Controls.Add(this.cboFromTimeHrs);
            this.Controls.Add(this.cboFromTimeMins);
            this.Controls.Add(this.dtpToDate);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.dtpFromDate);
            this.Controls.Add(this.lblFromDate);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMultiDM)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeaderDetail)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private CustomControls.CustomDataGridView dgvData;
        private CustomControls.CustomComboBox cboToTimeHrs;
        private CustomControls.CustomLabel lblToTime;
        private CustomControls.CustomComboBox cboToTimeMins;
        private CustomControls.CustomLabel lblFromTime;
        private CustomControls.CustomComboBox cboFromTimeHrs;
        private CustomControls.CustomComboBox cboFromTimeMins;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel lblToDate;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
        private System.Windows.Forms.Button button1;
        private CustomControls.CustomLabel lblCS;
        private CustomControls.CustomLabel lblLIC;
        private CustomControls.CustomLabel lblDiff;
        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomDataGridView dgvMultiDM;
        private CustomControls.CustomLabel lblMultipleDMValue;
        private System.Windows.Forms.Button cmdNegativeValue;
        private System.Windows.Forms.Button cmdUpdateWrongValue;
        private System.Windows.Forms.Button btnDeleteDuplicate;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgvHeaderDetail;
        private System.Windows.Forms.Button btnOCNHeaderDetail;
        private System.Windows.Forms.Button btnmanifestheaderanddetail;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnHBInsertforCS;
        private System.Windows.Forms.Button btnHBDuplicate;
    }
}