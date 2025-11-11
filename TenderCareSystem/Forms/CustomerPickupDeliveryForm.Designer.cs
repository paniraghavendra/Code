namespace TenderCareSystem.Forms
{
    partial class CustomerPickupDeliveryForm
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
            this.grpPickupDetails = new System.Windows.Forms.GroupBox();
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.cboDeliveryTimeAmPm = new CustomControls.CustomComboBox(this.components);
            this.lblDeliveryTime = new CustomControls.CustomLabel(this.components);
            this.cboPickupTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.lblDeliveryNumber = new CustomControls.CustomLabel(this.components);
            this.cboDeliveryTimeMins = new CustomControls.CustomComboBox(this.components);
            this.lblPickupNumber = new CustomControls.CustomLabel(this.components);
            this.cboPickupTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboDeliveryTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.lblPickupTime = new CustomControls.CustomLabel(this.components);
            this.cboPickupTimeAmPm = new CustomControls.CustomComboBox(this.components);
            this.txtPickupNumber = new CustomControls.CustomTextbox(this.components);
            this.txtDeliveryNumber = new CustomControls.CustomTextbox(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpPickupDetails.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPickupDetails
            // 
            this.grpPickupDetails.Controls.Add(this.customLabel2);
            this.grpPickupDetails.Controls.Add(this.customLabel1);
            this.grpPickupDetails.Controls.Add(this.cboDeliveryTimeAmPm);
            this.grpPickupDetails.Controls.Add(this.lblDeliveryTime);
            this.grpPickupDetails.Controls.Add(this.cboPickupTimeHrs);
            this.grpPickupDetails.Controls.Add(this.lblDeliveryNumber);
            this.grpPickupDetails.Controls.Add(this.cboDeliveryTimeMins);
            this.grpPickupDetails.Controls.Add(this.lblPickupNumber);
            this.grpPickupDetails.Controls.Add(this.cboPickupTimeMins);
            this.grpPickupDetails.Controls.Add(this.cboDeliveryTimeHrs);
            this.grpPickupDetails.Controls.Add(this.lblPickupTime);
            this.grpPickupDetails.Controls.Add(this.cboPickupTimeAmPm);
            this.grpPickupDetails.Controls.Add(this.txtPickupNumber);
            this.grpPickupDetails.Controls.Add(this.txtDeliveryNumber);
            this.grpPickupDetails.Location = new System.Drawing.Point(12, 12);
            this.grpPickupDetails.Name = "grpPickupDetails";
            this.grpPickupDetails.Size = new System.Drawing.Size(491, 86);
            this.grpPickupDetails.TabIndex = 0;
            this.grpPickupDetails.TabStop = false;
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(125, 48);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 6;
            this.customLabel2.Text = "*";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(125, 20);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 1;
            this.customLabel1.Text = "*";
            // 
            // cboDeliveryTimeAmPm
            // 
            this.cboDeliveryTimeAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeliveryTimeAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDeliveryTimeAmPm.FormattingEnabled = true;
            this.cboDeliveryTimeAmPm.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cboDeliveryTimeAmPm.Location = new System.Drawing.Point(472, 48);
            this.cboDeliveryTimeAmPm.Name = "cboDeliveryTimeAmPm";
            this.cboDeliveryTimeAmPm.Size = new System.Drawing.Size(45, 23);
            this.cboDeliveryTimeAmPm.TabIndex = 11;
            this.cboDeliveryTimeAmPm.Visible = false;
            // 
            // lblDeliveryTime
            // 
            this.lblDeliveryTime.AutoSize = true;
            this.lblDeliveryTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDeliveryTime.Location = new System.Drawing.Point(283, 51);
            this.lblDeliveryTime.Name = "lblDeliveryTime";
            this.lblDeliveryTime.Size = new System.Drawing.Size(87, 15);
            this.lblDeliveryTime.TabIndex = 8;
            this.lblDeliveryTime.Text = "Delivery Time :";
            // 
            // cboPickupTimeHrs
            // 
            this.cboPickupTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPickupTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPickupTimeHrs.FormattingEnabled = true;
            this.cboPickupTimeHrs.Items.AddRange(new object[] {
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
            this.cboPickupTimeHrs.Location = new System.Drawing.Point(376, 17);
            this.cboPickupTimeHrs.Name = "cboPickupTimeHrs";
            this.cboPickupTimeHrs.Size = new System.Drawing.Size(45, 23);
            this.cboPickupTimeHrs.TabIndex = 3;
            // 
            // lblDeliveryNumber
            // 
            this.lblDeliveryNumber.AutoSize = true;
            this.lblDeliveryNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDeliveryNumber.Location = new System.Drawing.Point(15, 51);
            this.lblDeliveryNumber.Name = "lblDeliveryNumber";
            this.lblDeliveryNumber.Size = new System.Drawing.Size(104, 15);
            this.lblDeliveryNumber.TabIndex = 5;
            this.lblDeliveryNumber.Text = "Delivery Number :";
            // 
            // cboDeliveryTimeMins
            // 
            this.cboDeliveryTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeliveryTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDeliveryTimeMins.FormattingEnabled = true;
            this.cboDeliveryTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboDeliveryTimeMins.Location = new System.Drawing.Point(424, 48);
            this.cboDeliveryTimeMins.Name = "cboDeliveryTimeMins";
            this.cboDeliveryTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboDeliveryTimeMins.TabIndex = 10;
            // 
            // lblPickupNumber
            // 
            this.lblPickupNumber.AutoSize = true;
            this.lblPickupNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickupNumber.Location = new System.Drawing.Point(20, 23);
            this.lblPickupNumber.Name = "lblPickupNumber";
            this.lblPickupNumber.Size = new System.Drawing.Size(102, 15);
            this.lblPickupNumber.TabIndex = 0;
            this.lblPickupNumber.Text = "Pick-up Number :";
            // 
            // cboPickupTimeMins
            // 
            this.cboPickupTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPickupTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPickupTimeMins.FormattingEnabled = true;
            this.cboPickupTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboPickupTimeMins.Location = new System.Drawing.Point(424, 17);
            this.cboPickupTimeMins.Name = "cboPickupTimeMins";
            this.cboPickupTimeMins.Size = new System.Drawing.Size(45, 23);
            this.cboPickupTimeMins.TabIndex = 4;
            // 
            // cboDeliveryTimeHrs
            // 
            this.cboDeliveryTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeliveryTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDeliveryTimeHrs.FormattingEnabled = true;
            this.cboDeliveryTimeHrs.Items.AddRange(new object[] {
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
            this.cboDeliveryTimeHrs.Location = new System.Drawing.Point(376, 48);
            this.cboDeliveryTimeHrs.Name = "cboDeliveryTimeHrs";
            this.cboDeliveryTimeHrs.Size = new System.Drawing.Size(45, 23);
            this.cboDeliveryTimeHrs.TabIndex = 9;
            // 
            // lblPickupTime
            // 
            this.lblPickupTime.AutoSize = true;
            this.lblPickupTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPickupTime.Location = new System.Drawing.Point(283, 20);
            this.lblPickupTime.Name = "lblPickupTime";
            this.lblPickupTime.Size = new System.Drawing.Size(85, 15);
            this.lblPickupTime.TabIndex = 3;
            this.lblPickupTime.Text = "Pick-up Time :";
            // 
            // cboPickupTimeAmPm
            // 
            this.cboPickupTimeAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPickupTimeAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPickupTimeAmPm.FormattingEnabled = true;
            this.cboPickupTimeAmPm.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cboPickupTimeAmPm.Location = new System.Drawing.Point(472, 17);
            this.cboPickupTimeAmPm.Name = "cboPickupTimeAmPm";
            this.cboPickupTimeAmPm.Size = new System.Drawing.Size(45, 23);
            this.cboPickupTimeAmPm.TabIndex = 5;
            this.cboPickupTimeAmPm.Visible = false;
            // 
            // txtPickupNumber
            // 
            this.txtPickupNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPickupNumber.Location = new System.Drawing.Point(142, 20);
            this.txtPickupNumber.Margin = new System.Windows.Forms.Padding(0);
            this.txtPickupNumber.MaxLength = 30;
            this.txtPickupNumber.Name = "txtPickupNumber";
            this.txtPickupNumber.Size = new System.Drawing.Size(128, 21);
            this.txtPickupNumber.TabIndex = 2;
            this.txtPickupNumber.TextChanged += new System.EventHandler(this.txtPickupNumber_TextChanged);
            // 
            // txtDeliveryNumber
            // 
            this.txtDeliveryNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDeliveryNumber.Location = new System.Drawing.Point(142, 48);
            this.txtDeliveryNumber.Margin = new System.Windows.Forms.Padding(0);
            this.txtDeliveryNumber.MaxLength = 30;
            this.txtDeliveryNumber.Name = "txtDeliveryNumber";
            this.txtDeliveryNumber.Size = new System.Drawing.Size(128, 21);
            this.txtDeliveryNumber.TabIndex = 7;
            this.txtDeliveryNumber.TextChanged += new System.EventHandler(this.txtDeliveryNumber_TextChanged);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 104);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(491, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(248, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(167, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // CustomerPickupDeliveryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(515, 170);
            this.Controls.Add(this.grpPickupDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerPickupDeliveryForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daily Pick-ups/Delivery Details";
            this.Load += new System.EventHandler(this.ManageCustomersPickupDeliveryForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerPickupDeliveryForm_KeyDown);
            this.grpPickupDetails.ResumeLayout(false);
            this.grpPickupDetails.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPickupDetails;
        private CustomControls.CustomComboBox cboDeliveryTimeAmPm;
        private CustomControls.CustomComboBox cboDeliveryTimeMins;
        private CustomControls.CustomComboBox cboDeliveryTimeHrs;
        private CustomControls.CustomComboBox cboPickupTimeAmPm;
        private CustomControls.CustomComboBox cboPickupTimeMins;
        private CustomControls.CustomComboBox cboPickupTimeHrs;
        private CustomControls.CustomLabel lblDeliveryTime;
        private CustomControls.CustomLabel lblDeliveryNumber;
        private CustomControls.CustomLabel lblPickupNumber;
        private CustomControls.CustomLabel lblPickupTime;
        private CustomControls.CustomTextbox txtPickupNumber;
        private CustomControls.CustomTextbox txtDeliveryNumber;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}