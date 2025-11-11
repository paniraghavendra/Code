namespace TenderCareSystem.Forms
{
    partial class ManualDiscardItemsEntry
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btn_Ok = new CustomControls.CustomButton(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.customTextbox1 = new CustomControls.CustomTextbox(this.components);
            this.customLabel12 = new CustomControls.CustomLabel(this.components);
            this.txtMailSubject = new CustomControls.CustomTextbox(this.components);
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.txtDescription = new CustomControls.CustomMultilineTextBox(this.components);
            this.cboTimeDueTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboTimeDueTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.dtpTimeDue = new CustomControls.CustomDateTimePicker(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.cboCostCentre = new CustomControls.CustomComboBox(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(699, 484);
            this.panel1.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnCancel);
            this.groupBox2.Controls.Add(this.btn_Ok);
            this.groupBox2.Location = new System.Drawing.Point(12, 411);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(674, 63);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.customLabel1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.customTextbox1);
            this.groupBox1.Controls.Add(this.customLabel12);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtMailSubject);
            this.groupBox1.Controls.Add(this.customLabel10);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtDescription);
            this.groupBox1.Controls.Add(this.cboTimeDueTimeMins);
            this.groupBox1.Controls.Add(this.cboTimeDueTimeHrs);
            this.groupBox1.Controls.Add(this.customLabel9);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.dtpTimeDue);
            this.groupBox1.Controls.Add(this.customLabel5);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cboCostCentre);
            this.groupBox1.Controls.Add(this.customLabel4);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cboCustomer);
            this.groupBox1.Location = new System.Drawing.Point(12, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(674, 396);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 333);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 17);
            this.label1.TabIndex = 58;
            this.label1.Text = "Net Wt. :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(44, 288);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(69, 17);
            this.label13.TabIndex = 55;
            this.label13.Text = "Quantity :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(44, 207);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(117, 17);
            this.label11.TabIndex = 52;
            this.label11.Text = "Item Description :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(44, 140);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 17);
            this.label9.TabIndex = 47;
            this.label9.Text = "Date time :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(44, 92);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 17);
            this.label5.TabIndex = 27;
            this.label5.Text = "Cost Center :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(44, 35);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 17);
            this.label4.TabIndex = 24;
            this.label4.Text = "Customer :";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(366, 21);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btn_Ok
            // 
            this.btn_Ok.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_Ok.Location = new System.Drawing.Point(242, 21);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(100, 28);
            this.btn_Ok.TabIndex = 22;
            this.btn_Ok.Text = "Save";
            this.btn_Ok.UseVisualStyleBackColor = true;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(165, 333);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(20, 25);
            this.customLabel1.TabIndex = 59;
            this.customLabel1.Text = "*";
            // 
            // customTextbox1
            // 
            this.customTextbox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customTextbox1.Location = new System.Drawing.Point(192, 333);
            this.customTextbox1.Margin = new System.Windows.Forms.Padding(0);
            this.customTextbox1.MaxLength = 100;
            this.customTextbox1.Name = "customTextbox1";
            this.customTextbox1.Size = new System.Drawing.Size(122, 24);
            this.customTextbox1.TabIndex = 57;
            // 
            // customLabel12
            // 
            this.customLabel12.AutoSize = true;
            this.customLabel12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel12.ForeColor = System.Drawing.Color.Red;
            this.customLabel12.Location = new System.Drawing.Point(165, 288);
            this.customLabel12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel12.Name = "customLabel12";
            this.customLabel12.Size = new System.Drawing.Size(20, 25);
            this.customLabel12.TabIndex = 56;
            this.customLabel12.Text = "*";
            // 
            // txtMailSubject
            // 
            this.txtMailSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMailSubject.Location = new System.Drawing.Point(192, 288);
            this.txtMailSubject.Margin = new System.Windows.Forms.Padding(0);
            this.txtMailSubject.MaxLength = 100;
            this.txtMailSubject.Name = "txtMailSubject";
            this.txtMailSubject.Size = new System.Drawing.Size(122, 24);
            this.txtMailSubject.TabIndex = 54;
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel10.ForeColor = System.Drawing.Color.Red;
            this.customLabel10.Location = new System.Drawing.Point(165, 208);
            this.customLabel10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(20, 25);
            this.customLabel10.TabIndex = 53;
            this.customLabel10.Text = "*";
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDescription.Location = new System.Drawing.Point(192, 202);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(4);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(398, 54);
            this.txtDescription.TabIndex = 51;
            // 
            // cboTimeDueTimeMins
            // 
            this.cboTimeDueTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeDueTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTimeDueTimeMins.FormattingEnabled = true;
            this.cboTimeDueTimeMins.Items.AddRange(new object[] {
            "MM",
            "00",
            "15",
            "30",
            "45"});
            this.cboTimeDueTimeMins.Location = new System.Drawing.Point(385, 138);
            this.cboTimeDueTimeMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboTimeDueTimeMins.Name = "cboTimeDueTimeMins";
            this.cboTimeDueTimeMins.Size = new System.Drawing.Size(62, 26);
            this.cboTimeDueTimeMins.TabIndex = 50;
            // 
            // cboTimeDueTimeHrs
            // 
            this.cboTimeDueTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeDueTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTimeDueTimeHrs.FormattingEnabled = true;
            this.cboTimeDueTimeHrs.Items.AddRange(new object[] {
            "HH",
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
            this.cboTimeDueTimeHrs.Location = new System.Drawing.Point(324, 138);
            this.cboTimeDueTimeHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboTimeDueTimeHrs.Name = "cboTimeDueTimeHrs";
            this.cboTimeDueTimeHrs.Size = new System.Drawing.Size(56, 26);
            this.cboTimeDueTimeHrs.TabIndex = 49;
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(165, 140);
            this.customLabel9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(20, 25);
            this.customLabel9.TabIndex = 48;
            this.customLabel9.Text = "*";
            // 
            // dtpTimeDue
            // 
            this.dtpTimeDue.CustomFormat = "MM/dd/yyyy";
            this.dtpTimeDue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpTimeDue.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeDue.Location = new System.Drawing.Point(192, 138);
            this.dtpTimeDue.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTimeDue.Name = "dtpTimeDue";
            this.dtpTimeDue.Size = new System.Drawing.Size(122, 24);
            this.dtpTimeDue.TabIndex = 46;
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(166, 90);
            this.customLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(20, 25);
            this.customLabel5.TabIndex = 28;
            this.customLabel5.Text = "*";
            // 
            // cboCostCentre
            // 
            this.cboCostCentre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCostCentre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCostCentre.FormattingEnabled = true;
            this.cboCostCentre.Location = new System.Drawing.Point(192, 92);
            this.cboCostCentre.Margin = new System.Windows.Forms.Padding(4);
            this.cboCostCentre.Name = "cboCostCentre";
            this.cboCostCentre.Size = new System.Drawing.Size(398, 26);
            this.cboCostCentre.TabIndex = 26;
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(166, 35);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(20, 25);
            this.customLabel4.TabIndex = 25;
            this.customLabel4.Text = "*";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(192, 35);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(398, 26);
            this.cboCustomer.TabIndex = 23;
            // 
            // ManualDiscardItemsEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(722, 508);
            this.Controls.Add(this.panel1);
            this.Name = "ManualDiscardItemsEntry";
            this.Text = "Discard items entry";
            this.Load += new System.EventHandler(this.ManualDiscardItemsEntry_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomLabel customLabel4;
        private System.Windows.Forms.Label label4;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel customLabel5;
        private System.Windows.Forms.Label label5;
        private CustomControls.CustomComboBox cboCostCentre;
        private CustomControls.CustomComboBox cboTimeDueTimeMins;
        private CustomControls.CustomComboBox cboTimeDueTimeHrs;
        private CustomControls.CustomLabel customLabel9;
        private System.Windows.Forms.Label label9;
        private CustomControls.CustomDateTimePicker dtpTimeDue;
        private CustomControls.CustomLabel customLabel10;
        private System.Windows.Forms.Label label11;
        private CustomControls.CustomMultilineTextBox txtDescription;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.Label label1;
        private CustomControls.CustomTextbox customTextbox1;
        private CustomControls.CustomLabel customLabel12;
        private System.Windows.Forms.Label label13;
        private CustomControls.CustomTextbox txtMailSubject;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btn_Ok;
    }
}