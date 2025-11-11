namespace TenderCareSystem.Forms
{
    partial class ManifestDetailPageForDX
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
            this.lblTruckNumberValue = new CustomControls.CustomLabel(this.components);
            this.lblTruckNumber = new CustomControls.CustomLabel(this.components);
            this.lblCostCenter = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.lblDeliveryTime = new CustomControls.CustomLabel(this.components);
            this.lblDateTimeProcessed = new CustomControls.CustomLabel(this.components);
            this.lblDriverValue = new CustomControls.CustomLabel(this.components);
            this.lblDriver = new CustomControls.CustomLabel(this.components);
            this.lblWeighmasterValue = new CustomControls.CustomLabel(this.components);
            this.lblWeighmaster = new CustomControls.CustomLabel(this.components);
            this.lblCustomerValue = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.lblDirectTransferNumber = new CustomControls.CustomLabel(this.components);
            this.lblIncomingSoilNumber = new CustomControls.CustomLabel(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvDarectTransferCarts = new CustomControls.CustomDataGridView(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDarectTransferCarts)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblTruckNumberValue);
            this.groupBox1.Controls.Add(this.lblTruckNumber);
            this.groupBox1.Controls.Add(this.lblCostCenter);
            this.groupBox1.Controls.Add(this.customLabel2);
            this.groupBox1.Controls.Add(this.lblDeliveryTime);
            this.groupBox1.Controls.Add(this.lblDateTimeProcessed);
            this.groupBox1.Controls.Add(this.lblDriverValue);
            this.groupBox1.Controls.Add(this.lblDriver);
            this.groupBox1.Controls.Add(this.lblWeighmasterValue);
            this.groupBox1.Controls.Add(this.lblWeighmaster);
            this.groupBox1.Controls.Add(this.lblCustomerValue);
            this.groupBox1.Controls.Add(this.lblCustomer);
            this.groupBox1.Controls.Add(this.lblDirectTransferNumber);
            this.groupBox1.Controls.Add(this.lblIncomingSoilNumber);
            this.groupBox1.Location = new System.Drawing.Point(10, 15);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(431, 530);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // lblTruckNumberValue
            // 
            this.lblTruckNumberValue.AutoSize = true;
            this.lblTruckNumberValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTruckNumberValue.Location = new System.Drawing.Point(183, 320);
            this.lblTruckNumberValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTruckNumberValue.Name = "lblTruckNumberValue";
            this.lblTruckNumberValue.Size = new System.Drawing.Size(26, 18);
            this.lblTruckNumberValue.TabIndex = 54;
            this.lblTruckNumberValue.Text = "<>";
            // 
            // lblTruckNumber
            // 
            this.lblTruckNumber.AutoSize = true;
            this.lblTruckNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTruckNumber.Location = new System.Drawing.Point(73, 320);
            this.lblTruckNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTruckNumber.Name = "lblTruckNumber";
            this.lblTruckNumber.Size = new System.Drawing.Size(90, 18);
            this.lblTruckNumber.TabIndex = 53;
            this.lblTruckNumber.Text = "Truck No.# :";
            // 
            // lblCostCenter
            // 
            this.lblCostCenter.AutoSize = true;
            this.lblCostCenter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCostCenter.Location = new System.Drawing.Point(183, 184);
            this.lblCostCenter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCostCenter.Name = "lblCostCenter";
            this.lblCostCenter.Size = new System.Drawing.Size(26, 18);
            this.lblCostCenter.TabIndex = 50;
            this.lblCostCenter.Text = "<>";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(67, 184);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(96, 18);
            this.customLabel2.TabIndex = 49;
            this.customLabel2.Text = "Cost Center :";
            // 
            // lblDeliveryTime
            // 
            this.lblDeliveryTime.AutoSize = true;
            this.lblDeliveryTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDeliveryTime.Location = new System.Drawing.Point(182, 359);
            this.lblDeliveryTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeliveryTime.Name = "lblDeliveryTime";
            this.lblDeliveryTime.Size = new System.Drawing.Size(26, 18);
            this.lblDeliveryTime.TabIndex = 46;
            this.lblDeliveryTime.Text = "<>";
            this.lblDeliveryTime.Visible = false;
            // 
            // lblDateTimeProcessed
            // 
            this.lblDateTimeProcessed.AutoSize = true;
            this.lblDateTimeProcessed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTimeProcessed.Location = new System.Drawing.Point(58, 359);
            this.lblDateTimeProcessed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTimeProcessed.Name = "lblDateTimeProcessed";
            this.lblDateTimeProcessed.Size = new System.Drawing.Size(105, 18);
            this.lblDateTimeProcessed.TabIndex = 45;
            this.lblDateTimeProcessed.Text = "Delivery Time :";
            this.lblDateTimeProcessed.Visible = false;
            // 
            // lblDriverValue
            // 
            this.lblDriverValue.AutoSize = true;
            this.lblDriverValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriverValue.Location = new System.Drawing.Point(183, 279);
            this.lblDriverValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriverValue.Name = "lblDriverValue";
            this.lblDriverValue.Size = new System.Drawing.Size(26, 18);
            this.lblDriverValue.TabIndex = 44;
            this.lblDriverValue.Text = "<>";
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(108, 279);
            this.lblDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(55, 18);
            this.lblDriver.TabIndex = 43;
            this.lblDriver.Text = "Driver :";
            // 
            // lblWeighmasterValue
            // 
            this.lblWeighmasterValue.AutoSize = true;
            this.lblWeighmasterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeighmasterValue.Location = new System.Drawing.Point(183, 231);
            this.lblWeighmasterValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWeighmasterValue.Name = "lblWeighmasterValue";
            this.lblWeighmasterValue.Size = new System.Drawing.Size(26, 18);
            this.lblWeighmasterValue.TabIndex = 42;
            this.lblWeighmasterValue.Text = "<>";
            // 
            // lblWeighmaster
            // 
            this.lblWeighmaster.AutoSize = true;
            this.lblWeighmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeighmaster.Location = new System.Drawing.Point(59, 231);
            this.lblWeighmaster.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWeighmaster.Name = "lblWeighmaster";
            this.lblWeighmaster.Size = new System.Drawing.Size(104, 18);
            this.lblWeighmaster.TabIndex = 41;
            this.lblWeighmaster.Text = "Weighmaster :";
            // 
            // lblCustomerValue
            // 
            this.lblCustomerValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerValue.Location = new System.Drawing.Point(183, 133);
            this.lblCustomerValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerValue.Name = "lblCustomerValue";
            this.lblCustomerValue.Size = new System.Drawing.Size(215, 50);
            this.lblCustomerValue.TabIndex = 40;
            this.lblCustomerValue.Text = "<>";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(81, 133);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(82, 18);
            this.lblCustomer.TabIndex = 39;
            this.lblCustomer.Text = "Customer :";
            // 
            // lblDirectTransferNumber
            // 
            this.lblDirectTransferNumber.AutoSize = true;
            this.lblDirectTransferNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDirectTransferNumber.Location = new System.Drawing.Point(183, 83);
            this.lblDirectTransferNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDirectTransferNumber.Name = "lblDirectTransferNumber";
            this.lblDirectTransferNumber.Size = new System.Drawing.Size(26, 18);
            this.lblDirectTransferNumber.TabIndex = 38;
            this.lblDirectTransferNumber.Text = "<>";
            // 
            // lblIncomingSoilNumber
            // 
            this.lblIncomingSoilNumber.AutoSize = true;
            this.lblIncomingSoilNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblIncomingSoilNumber.Location = new System.Drawing.Point(13, 83);
            this.lblIncomingSoilNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIncomingSoilNumber.Name = "lblIncomingSoilNumber";
            this.lblIncomingSoilNumber.Size = new System.Drawing.Size(150, 18);
            this.lblIncomingSoilNumber.TabIndex = 37;
            this.lblIncomingSoilNumber.Text = "Direct Transfer No.# :";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvDarectTransferCarts);
            this.panel2.Location = new System.Drawing.Point(451, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(828, 522);
            this.panel2.TabIndex = 1;
            // 
            // dgvDarectTransferCarts
            // 
            this.dgvDarectTransferCarts.AllowUserToAddRows = false;
            this.dgvDarectTransferCarts.AllowUserToDeleteRows = false;
            this.dgvDarectTransferCarts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDarectTransferCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvDarectTransferCarts.Location = new System.Drawing.Point(4, 3);
            this.dgvDarectTransferCarts.Name = "dgvDarectTransferCarts";
            this.dgvDarectTransferCarts.ReadOnly = true;
            this.dgvDarectTransferCarts.RowHeadersVisible = false;
            this.dgvDarectTransferCarts.RowTemplate.Height = 24;
            this.dgvDarectTransferCarts.Size = new System.Drawing.Size(821, 516);
            this.dgvDarectTransferCarts.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(7, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1294, 555);
            this.panel1.TabIndex = 0;
            // 
            // ManifestDetailPageForDX
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1313, 588);
            this.Controls.Add(this.panel1);
            this.Name = "ManifestDetailPageForDX";
            this.Text = "Delivery Manifest for Direct Transfer";
            this.Load += new System.EventHandler(this.ManifestDetailPageForDX_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDarectTransferCarts)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomLabel lblTruckNumberValue;
        private CustomControls.CustomLabel lblTruckNumber;
        private CustomControls.CustomLabel lblCostCenter;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel lblDeliveryTime;
        private CustomControls.CustomLabel lblDateTimeProcessed;
        private CustomControls.CustomLabel lblDriverValue;
        private CustomControls.CustomLabel lblDriver;
        private CustomControls.CustomLabel lblWeighmasterValue;
        private CustomControls.CustomLabel lblWeighmaster;
        private CustomControls.CustomLabel lblCustomerValue;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel lblDirectTransferNumber;
        private CustomControls.CustomLabel lblIncomingSoilNumber;
        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomDataGridView dgvDarectTransferCarts;
        private System.Windows.Forms.Panel panel1;

    }
}