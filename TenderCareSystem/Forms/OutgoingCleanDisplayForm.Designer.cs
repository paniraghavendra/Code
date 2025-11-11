namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanDisplayForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCartColor = new CustomControls.CustomLabel(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.lblTareWt = new CustomControls.CustomLabel(this.components);
            this.grpOCItemList = new System.Windows.Forms.GroupBox();
            this.lblAvgCleanPCWtValue = new CustomControls.CustomLabel(this.components);
            this.lblBillingMethodValue = new CustomControls.CustomLabel(this.components);
            this.lblPriceValue = new CustomControls.CustomLabel(this.components);
            this.lblAvgCleanPCWt = new CustomControls.CustomLabel(this.components);
            this.lblBillingMethod = new CustomControls.CustomLabel(this.components);
            this.lblPrice = new CustomControls.CustomLabel(this.components);
            this.lblEmptyCart = new CustomControls.CustomLabel(this.components);
            this.dgvOCItemList = new CustomControls.CustomDataGridView(this.components);
            this.lblGrossWt = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.lblDateAndTimeProcessed = new CustomControls.CustomLabel(this.components);
            this.grpOCDetails = new System.Windows.Forms.GroupBox();
            this.lblHangerBarcode = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.lblTypeValue = new CustomControls.CustomLabel(this.components);
            this.lblType = new CustomControls.CustomLabel(this.components);
            this.lblNetWtNumber = new CustomControls.CustomLabel(this.components);
            this.lblNetWt = new CustomControls.CustomLabel(this.components);
            this.lblTareWtValue = new CustomControls.CustomLabel(this.components);
            this.lblCartColorValue = new CustomControls.CustomLabel(this.components);
            this.lblGrossWtValue = new CustomControls.CustomLabel(this.components);
            this.lblDateAndTimeProcessedValue = new CustomControls.CustomLabel(this.components);
            this.lblUsernameValue = new CustomControls.CustomLabel(this.components);
            this.lblCartIDValue = new CustomControls.CustomLabel(this.components);
            this.lblCustomerValue = new CustomControls.CustomLabel(this.components);
            this.lblDivisionValue = new CustomControls.CustomLabel(this.components);
            this.lblUsername = new CustomControls.CustomLabel(this.components);
            this.lblCartID = new CustomControls.CustomLabel(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.grpOCItemList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOCItemList)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.grpOCDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCartColor
            // 
            this.lblCartColor.AutoSize = true;
            this.lblCartColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartColor.Location = new System.Drawing.Point(147, 242);
            this.lblCartColor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartColor.Name = "lblCartColor";
            this.lblCartColor.Size = new System.Drawing.Size(97, 18);
            this.lblCartColor.TabIndex = 10;
            this.lblCartColor.Text = "Cart Color :";
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(681, 22);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 28);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Close";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblTareWt
            // 
            this.lblTareWt.AutoSize = true;
            this.lblTareWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTareWt.Location = new System.Drawing.Point(161, 313);
            this.lblTareWt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTareWt.Name = "lblTareWt";
            this.lblTareWt.Size = new System.Drawing.Size(83, 18);
            this.lblTareWt.TabIndex = 14;
            this.lblTareWt.Text = "Tare Wt. :";
            // 
            // grpOCItemList
            // 
            this.grpOCItemList.Controls.Add(this.lblAvgCleanPCWtValue);
            this.grpOCItemList.Controls.Add(this.lblBillingMethodValue);
            this.grpOCItemList.Controls.Add(this.lblPriceValue);
            this.grpOCItemList.Controls.Add(this.lblAvgCleanPCWt);
            this.grpOCItemList.Controls.Add(this.lblBillingMethod);
            this.grpOCItemList.Controls.Add(this.lblPrice);
            this.grpOCItemList.Controls.Add(this.lblEmptyCart);
            this.grpOCItemList.Controls.Add(this.dgvOCItemList);
            this.grpOCItemList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOCItemList.Location = new System.Drawing.Point(468, 14);
            this.grpOCItemList.Margin = new System.Windows.Forms.Padding(4);
            this.grpOCItemList.Name = "grpOCItemList";
            this.grpOCItemList.Padding = new System.Windows.Forms.Padding(4);
            this.grpOCItemList.Size = new System.Drawing.Size(1012, 401);
            this.grpOCItemList.TabIndex = 1;
            this.grpOCItemList.TabStop = false;
            this.grpOCItemList.Text = "Cart Contents";
            // 
            // lblAvgCleanPCWtValue
            // 
            this.lblAvgCleanPCWtValue.AutoSize = true;
            this.lblAvgCleanPCWtValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAvgCleanPCWtValue.Location = new System.Drawing.Point(940, 127);
            this.lblAvgCleanPCWtValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAvgCleanPCWtValue.Name = "lblAvgCleanPCWtValue";
            this.lblAvgCleanPCWtValue.Size = new System.Drawing.Size(26, 18);
            this.lblAvgCleanPCWtValue.TabIndex = 9;
            this.lblAvgCleanPCWtValue.Text = "<>";
            // 
            // lblBillingMethodValue
            // 
            this.lblBillingMethodValue.AutoSize = true;
            this.lblBillingMethodValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBillingMethodValue.Location = new System.Drawing.Point(940, 165);
            this.lblBillingMethodValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillingMethodValue.Name = "lblBillingMethodValue";
            this.lblBillingMethodValue.Size = new System.Drawing.Size(26, 18);
            this.lblBillingMethodValue.TabIndex = 11;
            this.lblBillingMethodValue.Text = "<>";
            // 
            // lblPriceValue
            // 
            this.lblPriceValue.AutoSize = true;
            this.lblPriceValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPriceValue.Location = new System.Drawing.Point(940, 202);
            this.lblPriceValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPriceValue.Name = "lblPriceValue";
            this.lblPriceValue.Size = new System.Drawing.Size(26, 18);
            this.lblPriceValue.TabIndex = 13;
            this.lblPriceValue.Text = "<>";
            // 
            // lblAvgCleanPCWt
            // 
            this.lblAvgCleanPCWt.AutoSize = true;
            this.lblAvgCleanPCWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgCleanPCWt.Location = new System.Drawing.Point(765, 127);
            this.lblAvgCleanPCWt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAvgCleanPCWt.Name = "lblAvgCleanPCWt";
            this.lblAvgCleanPCWt.Size = new System.Drawing.Size(156, 18);
            this.lblAvgCleanPCWt.TabIndex = 8;
            this.lblAvgCleanPCWt.Text = "Avg. clean Pc. Wt. :";
            // 
            // lblBillingMethod
            // 
            this.lblBillingMethod.AutoSize = true;
            this.lblBillingMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillingMethod.Location = new System.Drawing.Point(765, 165);
            this.lblBillingMethod.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillingMethod.Name = "lblBillingMethod";
            this.lblBillingMethod.Size = new System.Drawing.Size(124, 18);
            this.lblBillingMethod.TabIndex = 10;
            this.lblBillingMethod.Text = "Billing Method :";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.Location = new System.Drawing.Point(765, 202);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(156, 18);
            this.lblPrice.TabIndex = 12;
            this.lblPrice.Text = "/Lb. Proc. Charge. :";
            // 
            // lblEmptyCart
            // 
            this.lblEmptyCart.AutoSize = true;
            this.lblEmptyCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmptyCart.Location = new System.Drawing.Point(195, -2);
            this.lblEmptyCart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmptyCart.Name = "lblEmptyCart";
            this.lblEmptyCart.Size = new System.Drawing.Size(92, 18);
            this.lblEmptyCart.TabIndex = 3;
            this.lblEmptyCart.Text = "Empty Cart";
            // 
            // dgvOCItemList
            // 
            this.dgvOCItemList.AllowUserToAddRows = false;
            this.dgvOCItemList.AllowUserToDeleteRows = false;
            this.dgvOCItemList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOCItemList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOCItemList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOCItemList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvOCItemList.Location = new System.Drawing.Point(13, 23);
            this.dgvOCItemList.Margin = new System.Windows.Forms.Padding(4);
            this.dgvOCItemList.MultiSelect = false;
            this.dgvOCItemList.Name = "dgvOCItemList";
            this.dgvOCItemList.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOCItemList.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOCItemList.RowHeadersVisible = false;
            this.dgvOCItemList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOCItemList.Size = new System.Drawing.Size(737, 357);
            this.dgvOCItemList.TabIndex = 0;
            this.dgvOCItemList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOCItemList_CellDoubleClick);
            this.dgvOCItemList.SelectionChanged += new System.EventHandler(this.dgvOCItemList_SelectionChanged);
            // 
            // lblGrossWt
            // 
            this.lblGrossWt.AutoSize = true;
            this.lblGrossWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrossWt.Location = new System.Drawing.Point(148, 278);
            this.lblGrossWt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrossWt.Name = "lblGrossWt";
            this.lblGrossWt.Size = new System.Drawing.Size(96, 18);
            this.lblGrossWt.TabIndex = 12;
            this.lblGrossWt.Text = "Gross Wt. :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(16, 422);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(1463, 65);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // lblDateAndTimeProcessed
            // 
            this.lblDateAndTimeProcessed.AutoSize = true;
            this.lblDateAndTimeProcessed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateAndTimeProcessed.Location = new System.Drawing.Point(31, 27);
            this.lblDateAndTimeProcessed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateAndTimeProcessed.Name = "lblDateAndTimeProcessed";
            this.lblDateAndTimeProcessed.Size = new System.Drawing.Size(213, 18);
            this.lblDateAndTimeProcessed.TabIndex = 0;
            this.lblDateAndTimeProcessed.Text = "Date and Time Processed :";
            // 
            // grpOCDetails
            // 
            this.grpOCDetails.Controls.Add(this.lblHangerBarcode);
            this.grpOCDetails.Controls.Add(this.customLabel2);
            this.grpOCDetails.Controls.Add(this.lblTypeValue);
            this.grpOCDetails.Controls.Add(this.lblType);
            this.grpOCDetails.Controls.Add(this.lblNetWtNumber);
            this.grpOCDetails.Controls.Add(this.lblNetWt);
            this.grpOCDetails.Controls.Add(this.lblTareWtValue);
            this.grpOCDetails.Controls.Add(this.lblCartColorValue);
            this.grpOCDetails.Controls.Add(this.lblGrossWtValue);
            this.grpOCDetails.Controls.Add(this.lblDateAndTimeProcessedValue);
            this.grpOCDetails.Controls.Add(this.lblUsernameValue);
            this.grpOCDetails.Controls.Add(this.lblCartIDValue);
            this.grpOCDetails.Controls.Add(this.lblCustomerValue);
            this.grpOCDetails.Controls.Add(this.lblDivisionValue);
            this.grpOCDetails.Controls.Add(this.lblCartColor);
            this.grpOCDetails.Controls.Add(this.lblTareWt);
            this.grpOCDetails.Controls.Add(this.lblGrossWt);
            this.grpOCDetails.Controls.Add(this.lblDateAndTimeProcessed);
            this.grpOCDetails.Controls.Add(this.lblUsername);
            this.grpOCDetails.Controls.Add(this.lblCartID);
            this.grpOCDetails.Controls.Add(this.lblCustomer);
            this.grpOCDetails.Controls.Add(this.lblDivision);
            this.grpOCDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOCDetails.Location = new System.Drawing.Point(16, 14);
            this.grpOCDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpOCDetails.Name = "grpOCDetails";
            this.grpOCDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpOCDetails.Size = new System.Drawing.Size(441, 401);
            this.grpOCDetails.TabIndex = 0;
            this.grpOCDetails.TabStop = false;
            // 
            // lblHangerBarcode
            // 
            this.lblHangerBarcode.AutoSize = true;
            this.lblHangerBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHangerBarcode.Location = new System.Drawing.Point(276, 342);
            this.lblHangerBarcode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHangerBarcode.Name = "lblHangerBarcode";
            this.lblHangerBarcode.Size = new System.Drawing.Size(26, 18);
            this.lblHangerBarcode.TabIndex = 21;
            this.lblHangerBarcode.Text = "<>";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.Location = new System.Drawing.Point(146, 342);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(98, 18);
            this.customLabel2.TabIndex = 20;
            this.customLabel2.Text = "Hanger Bar:";
            // 
            // lblTypeValue
            // 
            this.lblTypeValue.AutoSize = true;
            this.lblTypeValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTypeValue.Location = new System.Drawing.Point(276, 100);
            this.lblTypeValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTypeValue.Name = "lblTypeValue";
            this.lblTypeValue.Size = new System.Drawing.Size(26, 18);
            this.lblTypeValue.TabIndex = 19;
            this.lblTypeValue.Text = "<>";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.Location = new System.Drawing.Point(190, 100);
            this.lblType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(54, 18);
            this.lblType.TabIndex = 18;
            this.lblType.Text = "Type :";
            // 
            // lblNetWtNumber
            // 
            this.lblNetWtNumber.AutoSize = true;
            this.lblNetWtNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNetWtNumber.Location = new System.Drawing.Point(276, 372);
            this.lblNetWtNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNetWtNumber.Name = "lblNetWtNumber";
            this.lblNetWtNumber.Size = new System.Drawing.Size(26, 18);
            this.lblNetWtNumber.TabIndex = 17;
            this.lblNetWtNumber.Text = "<>";
            // 
            // lblNetWt
            // 
            this.lblNetWt.AutoSize = true;
            this.lblNetWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetWt.Location = new System.Drawing.Point(169, 372);
            this.lblNetWt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNetWt.Name = "lblNetWt";
            this.lblNetWt.Size = new System.Drawing.Size(75, 18);
            this.lblNetWt.TabIndex = 16;
            this.lblNetWt.Text = "Net Wt. :";
            // 
            // lblTareWtValue
            // 
            this.lblTareWtValue.AutoSize = true;
            this.lblTareWtValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareWtValue.Location = new System.Drawing.Point(276, 313);
            this.lblTareWtValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTareWtValue.Name = "lblTareWtValue";
            this.lblTareWtValue.Size = new System.Drawing.Size(26, 18);
            this.lblTareWtValue.TabIndex = 15;
            this.lblTareWtValue.Text = "<>";
            // 
            // lblCartColorValue
            // 
            this.lblCartColorValue.AutoSize = true;
            this.lblCartColorValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartColorValue.Location = new System.Drawing.Point(276, 242);
            this.lblCartColorValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartColorValue.Name = "lblCartColorValue";
            this.lblCartColorValue.Size = new System.Drawing.Size(26, 18);
            this.lblCartColorValue.TabIndex = 11;
            this.lblCartColorValue.Text = "<>";
            // 
            // lblGrossWtValue
            // 
            this.lblGrossWtValue.AutoSize = true;
            this.lblGrossWtValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGrossWtValue.Location = new System.Drawing.Point(276, 278);
            this.lblGrossWtValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrossWtValue.Name = "lblGrossWtValue";
            this.lblGrossWtValue.Size = new System.Drawing.Size(26, 18);
            this.lblGrossWtValue.TabIndex = 13;
            this.lblGrossWtValue.Text = "<>";
            // 
            // lblDateAndTimeProcessedValue
            // 
            this.lblDateAndTimeProcessedValue.AutoSize = true;
            this.lblDateAndTimeProcessedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateAndTimeProcessedValue.Location = new System.Drawing.Point(276, 27);
            this.lblDateAndTimeProcessedValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateAndTimeProcessedValue.Name = "lblDateAndTimeProcessedValue";
            this.lblDateAndTimeProcessedValue.Size = new System.Drawing.Size(26, 18);
            this.lblDateAndTimeProcessedValue.TabIndex = 1;
            this.lblDateAndTimeProcessedValue.Text = "<>";
            // 
            // lblUsernameValue
            // 
            this.lblUsernameValue.AutoSize = true;
            this.lblUsernameValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUsernameValue.Location = new System.Drawing.Point(276, 63);
            this.lblUsernameValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsernameValue.Name = "lblUsernameValue";
            this.lblUsernameValue.Size = new System.Drawing.Size(26, 18);
            this.lblUsernameValue.TabIndex = 3;
            this.lblUsernameValue.Text = "<>";
            // 
            // lblCartIDValue
            // 
            this.lblCartIDValue.AutoSize = true;
            this.lblCartIDValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartIDValue.Location = new System.Drawing.Point(276, 207);
            this.lblCartIDValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartIDValue.Name = "lblCartIDValue";
            this.lblCartIDValue.Size = new System.Drawing.Size(26, 18);
            this.lblCartIDValue.TabIndex = 9;
            this.lblCartIDValue.Text = "<>";
            // 
            // lblCustomerValue
            // 
            this.lblCustomerValue.AutoSize = true;
            this.lblCustomerValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerValue.Location = new System.Drawing.Point(276, 135);
            this.lblCustomerValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerValue.Name = "lblCustomerValue";
            this.lblCustomerValue.Size = new System.Drawing.Size(26, 18);
            this.lblCustomerValue.TabIndex = 5;
            this.lblCustomerValue.Text = "<>";
            // 
            // lblDivisionValue
            // 
            this.lblDivisionValue.AutoSize = true;
            this.lblDivisionValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivisionValue.Location = new System.Drawing.Point(276, 171);
            this.lblDivisionValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivisionValue.Name = "lblDivisionValue";
            this.lblDivisionValue.Size = new System.Drawing.Size(26, 18);
            this.lblDivisionValue.TabIndex = 7;
            this.lblDivisionValue.Text = "<>";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Location = new System.Drawing.Point(127, 63);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(117, 18);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Weighmaster :";
            // 
            // lblCartID
            // 
            this.lblCartID.AutoSize = true;
            this.lblCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartID.Location = new System.Drawing.Point(159, 207);
            this.lblCartID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartID.Name = "lblCartID";
            this.lblCartID.Size = new System.Drawing.Size(85, 18);
            this.lblCartID.TabIndex = 8;
            this.lblCartID.Text = "Cart ID # :";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomer.Location = new System.Drawing.Point(152, 135);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(92, 18);
            this.lblCustomer.TabIndex = 4;
            this.lblCustomer.Text = "Customer :";
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDivision.Location = new System.Drawing.Point(166, 171);
            this.lblDivision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(78, 18);
            this.lblDivision.TabIndex = 6;
            this.lblDivision.Text = "Division :";
            // 
            // OutgoingCleanDisplayForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1495, 502);
            this.Controls.Add(this.grpOCItemList);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpOCDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OutgoingCleanDisplayForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manifested Cart Details";
            this.Load += new System.EventHandler(this.OutgoingCleanDisplayForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OutgoingCleanDisplayForm_KeyDown);
            this.grpOCItemList.ResumeLayout(false);
            this.grpOCItemList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOCItemList)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.grpOCDetails.ResumeLayout(false);
            this.grpOCDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomLabel lblCartColor;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblTareWt;
        private System.Windows.Forms.GroupBox grpOCItemList;
        private CustomControls.CustomLabel lblGrossWt;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomLabel lblDateAndTimeProcessed;
        private System.Windows.Forms.GroupBox grpOCDetails;
        private CustomControls.CustomLabel lblCartColorValue;
        private CustomControls.CustomLabel lblGrossWtValue;
        private CustomControls.CustomLabel lblDateAndTimeProcessedValue;
        private CustomControls.CustomLabel lblUsernameValue;
        private CustomControls.CustomLabel lblCartIDValue;
        private CustomControls.CustomLabel lblCustomerValue;
        private CustomControls.CustomLabel lblDivisionValue;
        private CustomControls.CustomLabel lblUsername;
        private CustomControls.CustomLabel lblCartID;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomLabel lblTareWtValue;
        private CustomControls.CustomDataGridView dgvOCItemList;
        private CustomControls.CustomLabel lblNetWtNumber;
        private CustomControls.CustomLabel lblNetWt;
        private CustomControls.CustomLabel lblEmptyCart;
        private CustomControls.CustomLabel lblAvgCleanPCWtValue;
        private CustomControls.CustomLabel lblBillingMethodValue;
        private CustomControls.CustomLabel lblPriceValue;
        private CustomControls.CustomLabel lblAvgCleanPCWt;
        private CustomControls.CustomLabel lblBillingMethod;
        private CustomControls.CustomLabel lblPrice;
        private CustomControls.CustomLabel lblTypeValue;
        private CustomControls.CustomLabel lblType;
        private CustomControls.CustomLabel lblHangerBarcode;
        private CustomControls.CustomLabel customLabel2;
    }
}