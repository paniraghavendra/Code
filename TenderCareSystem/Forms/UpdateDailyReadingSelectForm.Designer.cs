namespace TenderCareSystem.Forms
{
    partial class UpdateDailyReadingSelectForm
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
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.grpUtilitiesAndSuppliesInfo = new System.Windows.Forms.GroupBox();
            this.cboUtilityItem = new CustomControls.CustomComboBox(this.components);
            this.txtMeterReading = new CustomControls.CustomTextbox(this.components);
            this.lblMeterReading = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.txtDaysBetweenInventories = new CustomControls.CustomNumericTextBox(this.components);
            this.txtReorderLevel = new CustomControls.CustomNumericTextBox(this.components);
            this.txtQuantityOnOrder = new CustomControls.CustomNumericTextBox(this.components);
            this.txtQuantityOnHand = new CustomControls.CustomNumericTextBox(this.components);
            this.dtpLastPhysicalInventory = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpDateExpected = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDaysBetweenInventories = new CustomControls.CustomLabel(this.components);
            this.lblLastPhysicalInventory = new CustomControls.CustomLabel(this.components);
            this.lblDateExpected = new CustomControls.CustomLabel(this.components);
            this.lblQuantityOnOrder = new CustomControls.CustomLabel(this.components);
            this.lblQuantityOnHand = new CustomControls.CustomLabel(this.components);
            this.lblReorderLevel = new CustomControls.CustomLabel(this.components);
            this.lblUtilityItem = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpUtilitiesAndSuppliesInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(137, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(13, 83);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(429, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(217, 19);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpUtilitiesAndSuppliesInfo
            // 
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.cboUtilityItem);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.txtMeterReading);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.lblMeterReading);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.customLabel5);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.customLabel4);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.customLabel3);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.customLabel1);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.customLabel9);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.txtDaysBetweenInventories);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.txtReorderLevel);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.txtQuantityOnOrder);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.txtQuantityOnHand);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.dtpLastPhysicalInventory);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.dtpDateExpected);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.lblDaysBetweenInventories);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.lblLastPhysicalInventory);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.lblDateExpected);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.lblQuantityOnOrder);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.lblQuantityOnHand);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.lblReorderLevel);
            this.grpUtilitiesAndSuppliesInfo.Controls.Add(this.lblUtilityItem);
            this.grpUtilitiesAndSuppliesInfo.Location = new System.Drawing.Point(13, 12);
            this.grpUtilitiesAndSuppliesInfo.Name = "grpUtilitiesAndSuppliesInfo";
            this.grpUtilitiesAndSuppliesInfo.Size = new System.Drawing.Size(429, 65);
            this.grpUtilitiesAndSuppliesInfo.TabIndex = 0;
            this.grpUtilitiesAndSuppliesInfo.TabStop = false;
            // 
            // cboUtilityItem
            // 
            this.cboUtilityItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUtilityItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboUtilityItem.FormattingEnabled = true;
            this.cboUtilityItem.Items.AddRange(new object[] {
            "<Select>",
            "1",
            ".1",
            ".01"});
            this.cboUtilityItem.Location = new System.Drawing.Point(105, 22);
            this.cboUtilityItem.Name = "cboUtilityItem";
            this.cboUtilityItem.Size = new System.Drawing.Size(305, 23);
            this.cboUtilityItem.TabIndex = 2;
            this.cboUtilityItem.SelectionChangeCommitted += new System.EventHandler(this.cboUtilityItem_SelectionChangeCommitted);
            // 
            // txtMeterReading
            // 
            this.txtMeterReading.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMeterReading.Location = new System.Drawing.Point(133, 174);
            this.txtMeterReading.Margin = new System.Windows.Forms.Padding(0);
            this.txtMeterReading.MaxLength = 256;
            this.txtMeterReading.Name = "txtMeterReading";
            this.txtMeterReading.Size = new System.Drawing.Size(343, 21);
            this.txtMeterReading.TabIndex = 26;
            this.txtMeterReading.Visible = false;
            // 
            // lblMeterReading
            // 
            this.lblMeterReading.AutoSize = true;
            this.lblMeterReading.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMeterReading.Location = new System.Drawing.Point(20, 177);
            this.lblMeterReading.Name = "lblMeterReading";
            this.lblMeterReading.Size = new System.Drawing.Size(95, 15);
            this.lblMeterReading.TabIndex = 25;
            this.lblMeterReading.Text = "Meter Reading :";
            this.lblMeterReading.Visible = false;
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(419, 262);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 24;
            this.customLabel5.Text = "*";
            this.customLabel5.Visible = false;
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(419, 232);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 23;
            this.customLabel4.Text = "*";
            this.customLabel4.Visible = false;
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(419, 202);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(15, 20);
            this.customLabel3.TabIndex = 22;
            this.customLabel3.Text = "*";
            this.customLabel3.Visible = false;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(168, 202);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 21;
            this.customLabel1.Text = "*";
            this.customLabel1.Visible = false;
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(87, 23);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(15, 20);
            this.customLabel9.TabIndex = 1;
            this.customLabel9.Text = "*";
            // 
            // txtDaysBetweenInventories
            // 
            this.txtDaysBetweenInventories.Location = new System.Drawing.Point(436, 262);
            this.txtDaysBetweenInventories.MaxLength = 3;
            this.txtDaysBetweenInventories.Name = "txtDaysBetweenInventories";
            this.txtDaysBetweenInventories.Size = new System.Drawing.Size(92, 20);
            this.txtDaysBetweenInventories.TabIndex = 19;
            this.txtDaysBetweenInventories.Text = "0";
            this.txtDaysBetweenInventories.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDaysBetweenInventories.Visible = false;
            // 
            // txtReorderLevel
            // 
            this.txtReorderLevel.Location = new System.Drawing.Point(436, 232);
            this.txtReorderLevel.MaxLength = 18;
            this.txtReorderLevel.Name = "txtReorderLevel";
            this.txtReorderLevel.Size = new System.Drawing.Size(92, 20);
            this.txtReorderLevel.TabIndex = 13;
            this.txtReorderLevel.Text = "0";
            this.txtReorderLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtReorderLevel.Visible = false;
            // 
            // txtQuantityOnOrder
            // 
            this.txtQuantityOnOrder.Location = new System.Drawing.Point(436, 202);
            this.txtQuantityOnOrder.MaxLength = 18;
            this.txtQuantityOnOrder.Name = "txtQuantityOnOrder";
            this.txtQuantityOnOrder.Size = new System.Drawing.Size(92, 20);
            this.txtQuantityOnOrder.TabIndex = 9;
            this.txtQuantityOnOrder.Text = "0";
            this.txtQuantityOnOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQuantityOnOrder.Visible = false;
            // 
            // txtQuantityOnHand
            // 
            this.txtQuantityOnHand.Location = new System.Drawing.Point(185, 202);
            this.txtQuantityOnHand.MaxLength = 18;
            this.txtQuantityOnHand.Name = "txtQuantityOnHand";
            this.txtQuantityOnHand.Size = new System.Drawing.Size(92, 20);
            this.txtQuantityOnHand.TabIndex = 7;
            this.txtQuantityOnHand.Text = "0";
            this.txtQuantityOnHand.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQuantityOnHand.Visible = false;
            // 
            // dtpLastPhysicalInventory
            // 
            this.dtpLastPhysicalInventory.CustomFormat = "MM/dd/yyyy";
            this.dtpLastPhysicalInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpLastPhysicalInventory.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLastPhysicalInventory.Location = new System.Drawing.Point(185, 262);
            this.dtpLastPhysicalInventory.Name = "dtpLastPhysicalInventory";
            this.dtpLastPhysicalInventory.Size = new System.Drawing.Size(92, 21);
            this.dtpLastPhysicalInventory.TabIndex = 15;
            this.dtpLastPhysicalInventory.Visible = false;
            // 
            // dtpDateExpected
            // 
            this.dtpDateExpected.CustomFormat = "MM/dd/yyyy";
            this.dtpDateExpected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateExpected.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateExpected.Location = new System.Drawing.Point(185, 232);
            this.dtpDateExpected.Name = "dtpDateExpected";
            this.dtpDateExpected.Size = new System.Drawing.Size(92, 21);
            this.dtpDateExpected.TabIndex = 11;
            this.dtpDateExpected.Visible = false;
            // 
            // lblDaysBetweenInventories
            // 
            this.lblDaysBetweenInventories.AutoSize = true;
            this.lblDaysBetweenInventories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDaysBetweenInventories.Location = new System.Drawing.Point(267, 265);
            this.lblDaysBetweenInventories.Name = "lblDaysBetweenInventories";
            this.lblDaysBetweenInventories.Size = new System.Drawing.Size(153, 15);
            this.lblDaysBetweenInventories.TabIndex = 18;
            this.lblDaysBetweenInventories.Text = "Days Between Inventories :";
            this.lblDaysBetweenInventories.Visible = false;
            // 
            // lblLastPhysicalInventory
            // 
            this.lblLastPhysicalInventory.AutoSize = true;
            this.lblLastPhysicalInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLastPhysicalInventory.Location = new System.Drawing.Point(34, 265);
            this.lblLastPhysicalInventory.Name = "lblLastPhysicalInventory";
            this.lblLastPhysicalInventory.Size = new System.Drawing.Size(135, 15);
            this.lblLastPhysicalInventory.TabIndex = 14;
            this.lblLastPhysicalInventory.Text = "Last Physical Inventory :";
            this.lblLastPhysicalInventory.Visible = false;
            // 
            // lblDateExpected
            // 
            this.lblDateExpected.AutoSize = true;
            this.lblDateExpected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateExpected.Location = new System.Drawing.Point(76, 235);
            this.lblDateExpected.Name = "lblDateExpected";
            this.lblDateExpected.Size = new System.Drawing.Size(93, 15);
            this.lblDateExpected.TabIndex = 10;
            this.lblDateExpected.Text = "Date Expected :";
            this.lblDateExpected.Visible = false;
            // 
            // lblQuantityOnOrder
            // 
            this.lblQuantityOnOrder.AutoSize = true;
            this.lblQuantityOnOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantityOnOrder.Location = new System.Drawing.Point(309, 205);
            this.lblQuantityOnOrder.Name = "lblQuantityOnOrder";
            this.lblQuantityOnOrder.Size = new System.Drawing.Size(110, 15);
            this.lblQuantityOnOrder.TabIndex = 8;
            this.lblQuantityOnOrder.Text = "Quantity On Order :";
            this.lblQuantityOnOrder.Visible = false;
            // 
            // lblQuantityOnHand
            // 
            this.lblQuantityOnHand.AutoSize = true;
            this.lblQuantityOnHand.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantityOnHand.Location = new System.Drawing.Point(60, 205);
            this.lblQuantityOnHand.Name = "lblQuantityOnHand";
            this.lblQuantityOnHand.Size = new System.Drawing.Size(109, 15);
            this.lblQuantityOnHand.TabIndex = 6;
            this.lblQuantityOnHand.Text = "Quantity On Hand :";
            this.lblQuantityOnHand.Visible = false;
            // 
            // lblReorderLevel
            // 
            this.lblReorderLevel.AutoSize = true;
            this.lblReorderLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblReorderLevel.Location = new System.Drawing.Point(329, 235);
            this.lblReorderLevel.Name = "lblReorderLevel";
            this.lblReorderLevel.Size = new System.Drawing.Size(90, 15);
            this.lblReorderLevel.TabIndex = 12;
            this.lblReorderLevel.Text = "Reorder Level :";
            this.lblReorderLevel.Visible = false;
            // 
            // lblUtilityItem
            // 
            this.lblUtilityItem.AutoSize = true;
            this.lblUtilityItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUtilityItem.Location = new System.Drawing.Point(19, 26);
            this.lblUtilityItem.Name = "lblUtilityItem";
            this.lblUtilityItem.Size = new System.Drawing.Size(69, 15);
            this.lblUtilityItem.TabIndex = 0;
            this.lblUtilityItem.Text = "Utility Item :";
            // 
            // UpdateDailyReadingSelectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(454, 151);
            this.Controls.Add(this.grpUtilitiesAndSuppliesInfo);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UpdateDailyReadingSelectForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Utility";
            this.Load += new System.EventHandler(this.UpdateDailyReadingSelectForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UpdateDailyReadingSelectForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpUtilitiesAndSuppliesInfo.ResumeLayout(false);
            this.grpUtilitiesAndSuppliesInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private System.Windows.Forms.GroupBox grpUtilitiesAndSuppliesInfo;
        private CustomControls.CustomComboBox cboUtilityItem;
        private CustomControls.CustomTextbox txtMeterReading;
        private CustomControls.CustomLabel lblMeterReading;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel9;
        private CustomControls.CustomNumericTextBox txtDaysBetweenInventories;
        private CustomControls.CustomNumericTextBox txtReorderLevel;
        private CustomControls.CustomNumericTextBox txtQuantityOnOrder;
        private CustomControls.CustomNumericTextBox txtQuantityOnHand;
        private CustomControls.CustomDateTimePicker dtpLastPhysicalInventory;
        private CustomControls.CustomDateTimePicker dtpDateExpected;
        private CustomControls.CustomLabel lblDaysBetweenInventories;
        private CustomControls.CustomLabel lblLastPhysicalInventory;
        private CustomControls.CustomLabel lblDateExpected;
        private CustomControls.CustomLabel lblQuantityOnOrder;
        private CustomControls.CustomLabel lblQuantityOnHand;
        private CustomControls.CustomLabel lblReorderLevel;
        private CustomControls.CustomLabel lblUtilityItem;
    }
}