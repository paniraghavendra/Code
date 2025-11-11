namespace TenderCareSystem.Forms
{
    partial class CreateEventForm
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
            this.cboAssignedTo = new CustomControls.CustomComboBox(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.dtpEventTime = new CustomControls.CustomDateTimePicker(this.components);
            this.txtEventDescription = new CustomControls.CustomMultilineTextBox(this.components);
            this.cboEventCreator = new CustomControls.CustomComboBox(this.components);
            this.txtCSRNumber = new CustomControls.CustomTextbox(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnEmail = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.customLabel10);
            this.groupBox1.Controls.Add(this.customLabel9);
            this.groupBox1.Controls.Add(this.customLabel8);
            this.groupBox1.Controls.Add(this.customLabel7);
            this.groupBox1.Controls.Add(this.customLabel6);
            this.groupBox1.Controls.Add(this.cboAssignedTo);
            this.groupBox1.Controls.Add(this.customLabel5);
            this.groupBox1.Controls.Add(this.customLabel4);
            this.groupBox1.Controls.Add(this.customLabel3);
            this.groupBox1.Controls.Add(this.customLabel2);
            this.groupBox1.Controls.Add(this.customLabel1);
            this.groupBox1.Controls.Add(this.dtpEventTime);
            this.groupBox1.Controls.Add(this.txtEventDescription);
            this.groupBox1.Controls.Add(this.cboEventCreator);
            this.groupBox1.Controls.Add(this.txtCSRNumber);
            this.groupBox1.Location = new System.Drawing.Point(6, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(561, 277);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // cboAssignedTo
            // 
            this.cboAssignedTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAssignedTo.FormattingEnabled = true;
            this.cboAssignedTo.Location = new System.Drawing.Point(193, 117);
            this.cboAssignedTo.Name = "cboAssignedTo";
            this.cboAssignedTo.Size = new System.Drawing.Size(342, 23);
            this.cboAssignedTo.TabIndex = 9;
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel5.Location = new System.Drawing.Point(39, 119);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(80, 15);
            this.customLabel5.TabIndex = 8;
            this.customLabel5.Text = "Assigned To :";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel4.Location = new System.Drawing.Point(39, 159);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(101, 15);
            this.customLabel4.TabIndex = 7;
            this.customLabel4.Text = "Activity Datetime :";
            this.customLabel4.Click += new System.EventHandler(this.customLabel4_Click);
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(39, 199);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(113, 15);
            this.customLabel3.TabIndex = 6;
            this.customLabel3.Text = "Activity Description :";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(39, 79);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(72, 15);
            this.customLabel2.TabIndex = 5;
            this.customLabel2.Text = "Created By :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(39, 39);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(86, 15);
            this.customLabel1.TabIndex = 4;
            this.customLabel1.Text = "CSR Number :";
            // 
            // dtpEventTime
            // 
            this.dtpEventTime.CustomFormat = "MM/dd/yyyy HH:mm";
            this.dtpEventTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpEventTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEventTime.Location = new System.Drawing.Point(193, 157);
            this.dtpEventTime.Name = "dtpEventTime";
            this.dtpEventTime.Size = new System.Drawing.Size(138, 21);
            this.dtpEventTime.TabIndex = 3;
            // 
            // txtEventDescription
            // 
            this.txtEventDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtEventDescription.Location = new System.Drawing.Point(193, 195);
            this.txtEventDescription.MaxLength = 128;
            this.txtEventDescription.Multiline = true;
            this.txtEventDescription.Name = "txtEventDescription";
            this.txtEventDescription.Size = new System.Drawing.Size(342, 63);
            this.txtEventDescription.TabIndex = 2;
            // 
            // cboEventCreator
            // 
            this.cboEventCreator.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboEventCreator.FormattingEnabled = true;
            this.cboEventCreator.Location = new System.Drawing.Point(193, 77);
            this.cboEventCreator.Name = "cboEventCreator";
            this.cboEventCreator.Size = new System.Drawing.Size(342, 23);
            this.cboEventCreator.TabIndex = 1;
            // 
            // txtCSRNumber
            // 
            this.txtCSRNumber.Enabled = false;
            this.txtCSRNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCSRNumber.Location = new System.Drawing.Point(193, 39);
            this.txtCSRNumber.Margin = new System.Windows.Forms.Padding(0);
            this.txtCSRNumber.Name = "txtCSRNumber";
            this.txtCSRNumber.Size = new System.Drawing.Size(342, 21);
            this.txtCSRNumber.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnEmail);
            this.groupBox2.Controls.Add(this.btnCancel);
            this.groupBox2.Location = new System.Drawing.Point(6, 286);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(561, 48);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // btnEmail
            // 
            this.btnEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEmail.Location = new System.Drawing.Point(198, 16);
            this.btnEmail.Name = "btnEmail";
            this.btnEmail.Size = new System.Drawing.Size(88, 23);
            this.btnEmail.TabIndex = 2;
            this.btnEmail.Text = "Save &&  Mail";
            this.btnEmail.UseVisualStyleBackColor = true;
            this.btnEmail.Click += new System.EventHandler(this.btnEmail_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(306, 16);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel6.ForeColor = System.Drawing.Color.Red;
            this.customLabel6.Location = new System.Drawing.Point(175, 40);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(15, 20);
            this.customLabel6.TabIndex = 18;
            this.customLabel6.Text = "*";
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(175, 77);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(15, 20);
            this.customLabel7.TabIndex = 19;
            this.customLabel7.Text = "*";
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel8.ForeColor = System.Drawing.Color.Red;
            this.customLabel8.Location = new System.Drawing.Point(175, 117);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(15, 20);
            this.customLabel8.TabIndex = 20;
            this.customLabel8.Text = "*";
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(175, 159);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(15, 20);
            this.customLabel9.TabIndex = 21;
            this.customLabel9.Text = "*";
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel10.ForeColor = System.Drawing.Color.Red;
            this.customLabel10.Location = new System.Drawing.Point(175, 195);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(15, 20);
            this.customLabel10.TabIndex = 22;
            this.customLabel10.Text = "*";
            // 
            // CreateEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(574, 338);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "CreateEventForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Activity";
            this.Load += new System.EventHandler(this.CreateEventForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomTextbox txtCSRNumber;
        private CustomControls.CustomComboBox cboEventCreator;
        private CustomControls.CustomMultilineTextBox txtEventDescription;
        private CustomControls.CustomDateTimePicker dtpEventTime;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnEmail;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomComboBox cboAssignedTo;
        private CustomControls.CustomLabel customLabel10;
        private CustomControls.CustomLabel customLabel9;
        private CustomControls.CustomLabel customLabel8;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel6;
    }
}