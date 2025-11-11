namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanDisplayFormDetails_LinenUpdate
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
            this.lblDateAndTimeProcessed = new CustomControls.CustomLabel(this.components);
            this.lblType = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.EstimatedQtyLabel = new CustomControls.CustomLabel(this.components);
            this.DiscardTypeLabel = new CustomControls.CustomLabel(this.components);
            this.ActualNetWtLabel = new CustomControls.CustomLabel(this.components);
            this.CalculatedNetWtLabel = new CustomControls.CustomLabel(this.components);
            this.PhysicalCountLabel = new CustomControls.CustomLabel(this.components);
            this.EstimatedQty = new CustomControls.CustomLabel(this.components);
            this.DiscardType = new CustomControls.CustomLabel(this.components);
            this.cboLinenItem = new CustomControls.CustomComboBox(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.SaveBtn = new CustomControls.CustomButton(this.components);
            this.CloseBtn = new CustomControls.CustomButton(this.components);
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDateAndTimeProcessed
            // 
            this.lblDateAndTimeProcessed.AutoSize = true;
            this.lblDateAndTimeProcessed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateAndTimeProcessed.Location = new System.Drawing.Point(138, 33);
            this.lblDateAndTimeProcessed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateAndTimeProcessed.Name = "lblDateAndTimeProcessed";
            this.lblDateAndTimeProcessed.Size = new System.Drawing.Size(95, 18);
            this.lblDateAndTimeProcessed.TabIndex = 1;
            this.lblDateAndTimeProcessed.Text = "Linen Item :";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.Location = new System.Drawing.Point(116, 70);
            this.lblType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(117, 18);
            this.lblType.TabIndex = 19;
            this.lblType.Text = "Discard Type :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.Location = new System.Drawing.Point(109, 107);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(124, 18);
            this.customLabel1.TabIndex = 20;
            this.customLabel1.Text = "Estimated Qty :";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.Location = new System.Drawing.Point(102, 147);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(131, 18);
            this.customLabel2.TabIndex = 21;
            this.customLabel2.Text = "Physical Count :";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.Location = new System.Drawing.Point(79, 188);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(154, 18);
            this.customLabel3.TabIndex = 22;
            this.customLabel3.Text = "Calculated Net Wt :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.EstimatedQtyLabel);
            this.groupBox1.Controls.Add(this.DiscardTypeLabel);
            this.groupBox1.Controls.Add(this.ActualNetWtLabel);
            this.groupBox1.Controls.Add(this.CalculatedNetWtLabel);
            this.groupBox1.Controls.Add(this.PhysicalCountLabel);
            this.groupBox1.Controls.Add(this.EstimatedQty);
            this.groupBox1.Controls.Add(this.DiscardType);
            this.groupBox1.Controls.Add(this.cboLinenItem);
            this.groupBox1.Controls.Add(this.customLabel4);
            this.groupBox1.Controls.Add(this.lblDateAndTimeProcessed);
            this.groupBox1.Controls.Add(this.customLabel3);
            this.groupBox1.Controls.Add(this.lblType);
            this.groupBox1.Controls.Add(this.customLabel2);
            this.groupBox1.Controls.Add(this.customLabel1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(40, 28);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(622, 270);
            this.groupBox1.TabIndex = 23;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Update Linen Item";
            // 
            // EstimatedQtyLabel
            // 
            this.EstimatedQtyLabel.AutoSize = true;
            this.EstimatedQtyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EstimatedQtyLabel.Location = new System.Drawing.Point(252, 107);
            this.EstimatedQtyLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.EstimatedQtyLabel.Name = "EstimatedQtyLabel";
            this.EstimatedQtyLabel.Size = new System.Drawing.Size(31, 18);
            this.EstimatedQtyLabel.TabIndex = 31;
            this.EstimatedQtyLabel.Text = "txt2";
            // 
            // DiscardTypeLabel
            // 
            this.DiscardTypeLabel.AutoSize = true;
            this.DiscardTypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DiscardTypeLabel.Location = new System.Drawing.Point(252, 70);
            this.DiscardTypeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.DiscardTypeLabel.Name = "DiscardTypeLabel";
            this.DiscardTypeLabel.Size = new System.Drawing.Size(31, 18);
            this.DiscardTypeLabel.TabIndex = 30;
            this.DiscardTypeLabel.Text = "txt1";
            // 
            // ActualNetWtLabel
            // 
            this.ActualNetWtLabel.AutoSize = true;
            this.ActualNetWtLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActualNetWtLabel.Location = new System.Drawing.Point(252, 228);
            this.ActualNetWtLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ActualNetWtLabel.Name = "ActualNetWtLabel";
            this.ActualNetWtLabel.Size = new System.Drawing.Size(31, 18);
            this.ActualNetWtLabel.TabIndex = 29;
            this.ActualNetWtLabel.Text = "txt5";
            // 
            // CalculatedNetWtLabel
            // 
            this.CalculatedNetWtLabel.AutoSize = true;
            this.CalculatedNetWtLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CalculatedNetWtLabel.Location = new System.Drawing.Point(252, 188);
            this.CalculatedNetWtLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CalculatedNetWtLabel.Name = "CalculatedNetWtLabel";
            this.CalculatedNetWtLabel.Size = new System.Drawing.Size(31, 18);
            this.CalculatedNetWtLabel.TabIndex = 28;
            this.CalculatedNetWtLabel.Text = "txt4";
            // 
            // PhysicalCountLabel
            // 
            this.PhysicalCountLabel.AutoSize = true;
            this.PhysicalCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PhysicalCountLabel.Location = new System.Drawing.Point(252, 147);
            this.PhysicalCountLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.PhysicalCountLabel.Name = "PhysicalCountLabel";
            this.PhysicalCountLabel.Size = new System.Drawing.Size(31, 18);
            this.PhysicalCountLabel.TabIndex = 27;
            this.PhysicalCountLabel.Text = "txt3";
            // 
            // EstimatedQty
            // 
            this.EstimatedQty.AutoSize = true;
            this.EstimatedQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EstimatedQty.Location = new System.Drawing.Point(252, 107);
            this.EstimatedQty.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.EstimatedQty.Name = "EstimatedQty";
            this.EstimatedQty.Size = new System.Drawing.Size(0, 18);
            this.EstimatedQty.TabIndex = 26;
            // 
            // DiscardType
            // 
            this.DiscardType.AutoSize = true;
            this.DiscardType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DiscardType.Location = new System.Drawing.Point(252, 70);
            this.DiscardType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.DiscardType.Name = "DiscardType";
            this.DiscardType.Size = new System.Drawing.Size(0, 18);
            this.DiscardType.TabIndex = 25;
            // 
            // cboLinenItem
            // 
            this.cboLinenItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLinenItem.FormattingEnabled = true;
            this.cboLinenItem.Items.AddRange(new object[] {
            "Laundry Truck",
            "Messenger",
            "Taxi",
            "Customer Pick-Up",
            "Personal Vehicle"});
            this.cboLinenItem.Location = new System.Drawing.Point(255, 30);
            this.cboLinenItem.Margin = new System.Windows.Forms.Padding(4);
            this.cboLinenItem.Name = "cboLinenItem";
            this.cboLinenItem.Size = new System.Drawing.Size(360, 26);
            this.cboLinenItem.TabIndex = 24;
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.Location = new System.Drawing.Point(112, 228);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(121, 18);
            this.customLabel4.TabIndex = 23;
            this.customLabel4.Text = "Actual Net Wt :";
            // 
            // SaveBtn
            // 
            this.SaveBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.SaveBtn.Location = new System.Drawing.Point(167, 315);
            this.SaveBtn.Margin = new System.Windows.Forms.Padding(4);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Size = new System.Drawing.Size(140, 28);
            this.SaveBtn.TabIndex = 24;
            this.SaveBtn.Text = "Save";
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            // 
            // CloseBtn
            // 
            this.CloseBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.CloseBtn.Location = new System.Drawing.Point(332, 315);
            this.CloseBtn.Margin = new System.Windows.Forms.Padding(4);
            this.CloseBtn.Name = "CloseBtn";
            this.CloseBtn.Size = new System.Drawing.Size(140, 28);
            this.CloseBtn.TabIndex = 25;
            this.CloseBtn.Text = "Close";
            this.CloseBtn.Click += new System.EventHandler(this.CloseBtn_Click);
            // 
            // OutgoingCleanDisplayFormDetails_LinenUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 372);
            this.Controls.Add(this.CloseBtn);
            this.Controls.Add(this.SaveBtn);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OutgoingCleanDisplayFormDetails_LinenUpdate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OutgoingCleanDisplayFormDetails_LinenUpdate";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.OutgoingCleanDisplayFormDetails_LinenUpdate_FormClosed);
            this.Load += new System.EventHandler(this.OutgoingCleanDisplayFormDetails_LinenUpdate_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomLabel lblDateAndTimeProcessed;
        private CustomControls.CustomLabel lblType;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel3;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomComboBox cboLinenItem;
        private CustomControls.CustomLabel ActualNetWtLabel;
        private CustomControls.CustomLabel CalculatedNetWtLabel;
        private CustomControls.CustomLabel PhysicalCountLabel;
        private CustomControls.CustomLabel EstimatedQty;
        private CustomControls.CustomLabel DiscardType;
        private CustomControls.CustomButton SaveBtn;
        private CustomControls.CustomButton CloseBtn;
        private CustomControls.CustomLabel EstimatedQtyLabel;
        private CustomControls.CustomLabel DiscardTypeLabel;
    }
}