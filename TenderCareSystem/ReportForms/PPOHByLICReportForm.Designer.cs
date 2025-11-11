namespace TenderCareSystem.ReportForms
{
    partial class PPOHByLICReportForm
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkPlant2 = new System.Windows.Forms.CheckBox();
            this.chkPlant3 = new System.Windows.Forms.CheckBox();
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.chkListSpa = new CustomControls.CustomCheckedListBox(this.components);
            this.chkListFandB = new CustomControls.CustomCheckedListBox(this.components);
            this.chkListRooms = new CustomControls.CustomCheckedListBox(this.components);
            this.chkListLinenItemCategory = new CustomControls.CustomCheckedListBox(this.components);
            this.chkListCostCenter = new CustomControls.CustomCheckedListBox(this.components);
            this.dtpSelectDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnOK);
            this.groupBox1.Location = new System.Drawing.Point(12, 479);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(573, 60);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(156, 19);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(274, 28);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "&Generate Report";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Controls.Add(this.dtpToDate);
            this.groupBox2.Controls.Add(this.customLabel1);
            this.groupBox2.Controls.Add(this.chkListSpa);
            this.groupBox2.Controls.Add(this.chkListFandB);
            this.groupBox2.Controls.Add(this.chkListRooms);
            this.groupBox2.Controls.Add(this.chkListLinenItemCategory);
            this.groupBox2.Controls.Add(this.chkListCostCenter);
            this.groupBox2.Controls.Add(this.dtpSelectDate);
            this.groupBox2.Controls.Add(this.lblFromDate);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(570, 461);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.chkPlant2);
            this.panel1.Controls.Add(this.chkPlant3);
            this.panel1.Location = new System.Drawing.Point(177, 69);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(360, 61);
            this.panel1.TabIndex = 32;
            // 
            // chkPlant2
            // 
            this.chkPlant2.AutoSize = true;
            this.chkPlant2.Location = new System.Drawing.Point(2, 0);
            this.chkPlant2.Name = "chkPlant2";
            this.chkPlant2.Size = new System.Drawing.Size(134, 21);
            this.chkPlant2.TabIndex = 30;
            this.chkPlant2.Text = "Plant 2- Chicago";
            this.chkPlant2.UseVisualStyleBackColor = true;
            // 
            // chkPlant3
            // 
            this.chkPlant3.AutoSize = true;
            this.chkPlant3.Location = new System.Drawing.Point(2, 21);
            this.chkPlant3.Name = "chkPlant3";
            this.chkPlant3.Size = new System.Drawing.Size(144, 21);
            this.chkPlant3.TabIndex = 31;
            this.chkPlant3.Text = "Plant 3- Northfield";
            this.chkPlant3.UseVisualStyleBackColor = true;
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(416, 25);
            this.dtpToDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(121, 24);
            this.dtpToDate.TabIndex = 29;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(338, 25);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(69, 18);
            this.customLabel1.TabIndex = 28;
            this.customLabel1.Text = "To Date :";
            // 
            // chkListSpa
            // 
            this.chkListSpa.CheckOnClick = true;
            this.chkListSpa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkListSpa.FormattingEnabled = true;
            this.chkListSpa.Location = new System.Drawing.Point(34, 369);
            this.chkListSpa.Name = "chkListSpa";
            this.chkListSpa.Size = new System.Drawing.Size(120, 23);
            this.chkListSpa.TabIndex = 27;
            this.chkListSpa.Visible = false;
            // 
            // chkListFandB
            // 
            this.chkListFandB.CheckOnClick = true;
            this.chkListFandB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkListFandB.FormattingEnabled = true;
            this.chkListFandB.Location = new System.Drawing.Point(34, 340);
            this.chkListFandB.Name = "chkListFandB";
            this.chkListFandB.Size = new System.Drawing.Size(120, 23);
            this.chkListFandB.TabIndex = 26;
            this.chkListFandB.Visible = false;
            // 
            // chkListRooms
            // 
            this.chkListRooms.CheckOnClick = true;
            this.chkListRooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkListRooms.FormattingEnabled = true;
            this.chkListRooms.Location = new System.Drawing.Point(34, 311);
            this.chkListRooms.Name = "chkListRooms";
            this.chkListRooms.Size = new System.Drawing.Size(120, 23);
            this.chkListRooms.TabIndex = 25;
            this.chkListRooms.Visible = false;
            // 
            // chkListLinenItemCategory
            // 
            this.chkListLinenItemCategory.CheckOnClick = true;
            this.chkListLinenItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkListLinenItemCategory.FormattingEnabled = true;
            this.chkListLinenItemCategory.Location = new System.Drawing.Point(177, 269);
            this.chkListLinenItemCategory.Name = "chkListLinenItemCategory";
            this.chkListLinenItemCategory.Size = new System.Drawing.Size(360, 175);
            this.chkListLinenItemCategory.TabIndex = 24;
            // 
            // chkListCostCenter
            // 
            this.chkListCostCenter.CheckOnClick = true;
            this.chkListCostCenter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkListCostCenter.FormattingEnabled = true;
            this.chkListCostCenter.Location = new System.Drawing.Point(177, 164);
            this.chkListCostCenter.Name = "chkListCostCenter";
            this.chkListCostCenter.Size = new System.Drawing.Size(360, 80);
            this.chkListCostCenter.TabIndex = 23;
            this.chkListCostCenter.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.chkListCostCenter_ItemCheck);
            this.chkListCostCenter.Click += new System.EventHandler(this.chkListCostCenter_Click);
            this.chkListCostCenter.SelectedIndexChanged += new System.EventHandler(this.chkListCostCenter_SelectedIndexChanged);
            this.chkListCostCenter.SelectedValueChanged += new System.EventHandler(this.chkListCostCenter_SelectedValueChanged);
            // 
            // dtpSelectDate
            // 
            this.dtpSelectDate.CustomFormat = "MM/dd/yyyy";
            this.dtpSelectDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpSelectDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSelectDate.Location = new System.Drawing.Point(177, 25);
            this.dtpSelectDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpSelectDate.Name = "dtpSelectDate";
            this.dtpSelectDate.Size = new System.Drawing.Size(121, 24);
            this.dtpSelectDate.TabIndex = 22;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(27, 25);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(87, 18);
            this.lblFromDate.TabIndex = 21;
            this.lblFromDate.Text = "From Date :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 262);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "Select LIC\'s:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Select Cost Center:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Plant:";
            // 
            // PPOHByLICReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(597, 548);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "PPOHByLICReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PPOH By LIC Report";
            this.Load += new System.EventHandler(this.PPOHByLICReportForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private CustomControls.CustomDateTimePicker dtpSelectDate;
        private CustomControls.CustomLabel lblFromDate;
        private CustomControls.CustomCheckedListBox chkListCostCenter;
        private CustomControls.CustomCheckedListBox chkListLinenItemCategory;
        private CustomControls.CustomCheckedListBox chkListSpa;
        private CustomControls.CustomCheckedListBox chkListFandB;
        private CustomControls.CustomCheckedListBox chkListRooms;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.CheckBox chkPlant3;
        private System.Windows.Forms.CheckBox chkPlant2;
        private System.Windows.Forms.Panel panel1;
    }
}