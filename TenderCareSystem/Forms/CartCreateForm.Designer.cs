namespace TenderCareSystem.Forms
{
    partial class CartCreateForm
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
            this.grpCartDetails = new System.Windows.Forms.GroupBox();
            this.lbl_CartStatusWarning = new CustomControls.CustomLabel(this.components);
            this.grpCartStatus = new System.Windows.Forms.GroupBox();
            this.rdo_OnLoan_CartStatus = new CustomControls.CustomRadioButton(this.components);
            this.rdo_Interplant_CartStatus = new CustomControls.CustomRadioButton(this.components);
            this.rdo_Sold_CartStatus = new CustomControls.CustomRadioButton(this.components);
            this.rdo_InService_CartStatus = new CustomControls.CustomRadioButton(this.components);
            this.rdo_Retired_CartStatus = new CustomControls.CustomRadioButton(this.components);
            this.lblCartStatus = new CustomControls.CustomLabel(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.txtLinenMaster = new CustomControls.CustomTextbox(this.components);
            this.lblLinenMaster = new CustomControls.CustomLabel(this.components);
            this.txtBarcodeAssetTag = new System.Windows.Forms.TextBox();
            this.btnBarcodeAssetTag = new System.Windows.Forms.Button();
            this.grpBranded = new System.Windows.Forms.GroupBox();
            this.rdoBrandedNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoBrandedYes = new CustomControls.CustomRadioButton(this.components);
            this.lblBranded = new CustomControls.CustomLabel(this.components);
            this.dtpCreated = new CustomControls.CustomDateTimePicker(this.components);
            this.lblCreated = new CustomControls.CustomLabel(this.components);
            this.lblModified = new CustomControls.CustomLabel(this.components);
            this.dtpModified = new CustomControls.CustomDateTimePicker(this.components);
            this.lblWaiting = new CustomControls.CustomLabel(this.components);
            this.lblStarNotes = new CustomControls.CustomLabel(this.components);
            this.txtColor = new CustomControls.CustomTextbox(this.components);
            this.btnColor = new CustomControls.CustomButton(this.components);
            this.cboLocation = new CustomControls.CustomComboBox(this.components);
            this.btnRFIDTransponder = new CustomControls.CustomButton(this.components);
            this.txtHumanReadableCartID = new CustomControls.CustomNumericTextBoxWODefaultValue(this.components);
            this.txtModelNo = new CustomControls.CustomTextbox(this.components);
            this.lblModelNo = new CustomControls.CustomLabel(this.components);
            this.cboManufacturer = new CustomControls.CustomComboBox(this.components);
            this.lblManufacturer = new CustomControls.CustomLabel(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoYes = new CustomControls.CustomRadioButton(this.components);
            this.lblMaintenanceHold = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.lblLoation = new CustomControls.CustomLabel(this.components);
            this.txtTareWeightPounds = new CustomControls.CustomNumericTextBox(this.components);
            this.cboSize = new CustomControls.CustomComboBox(this.components);
            this.grpSwivelQty = new System.Windows.Forms.GroupBox();
            this.rdo2 = new CustomControls.CustomRadioButton(this.components);
            this.rdo4 = new CustomControls.CustomRadioButton(this.components);
            this.rdo3 = new CustomControls.CustomRadioButton(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.cboColor = new CustomControls.CustomComboBox(this.components);
            this.grpHandgerBar = new System.Windows.Forms.GroupBox();
            this.rdoHandgerBarNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoHandgerBarYes = new CustomControls.CustomRadioButton(this.components);
            this.lblHangerBar = new CustomControls.CustomLabel(this.components);
            this.dtpDateInspected = new CustomControls.CustomDateTimePicker(this.components);
            this.lblHumanReadableCartID = new CustomControls.CustomLabel(this.components);
            this.dtpDateTareWeightVerified = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpDateOutOfService = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpDateInService = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateInspected = new CustomControls.CustomLabel(this.components);
            this.lblDateTareWeightVerified = new CustomControls.CustomLabel(this.components);
            this.lblSwivelQuantity = new CustomControls.CustomLabel(this.components);
            this.lblColor = new CustomControls.CustomLabel(this.components);
            this.lblDateOutOfService = new CustomControls.CustomLabel(this.components);
            this.lblDateInService = new CustomControls.CustomLabel(this.components);
            this.lblSize = new CustomControls.CustomLabel(this.components);
            this.txtReadRFIDTransponder = new CustomControls.CustomTextbox(this.components);
            this.lblTareWeightPounds = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpCartDetails.SuspendLayout();
            this.grpCartStatus.SuspendLayout();
            this.grpBranded.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpSwivelQty.SuspendLayout();
            this.grpHandgerBar.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCartDetails
            // 
            this.grpCartDetails.Controls.Add(this.lbl_CartStatusWarning);
            this.grpCartDetails.Controls.Add(this.grpCartStatus);
            this.grpCartDetails.Controls.Add(this.lblCartStatus);
            this.grpCartDetails.Controls.Add(this.customLabel4);
            this.grpCartDetails.Controls.Add(this.txtLinenMaster);
            this.grpCartDetails.Controls.Add(this.lblLinenMaster);
            this.grpCartDetails.Controls.Add(this.txtBarcodeAssetTag);
            this.grpCartDetails.Controls.Add(this.btnBarcodeAssetTag);
            this.grpCartDetails.Controls.Add(this.grpBranded);
            this.grpCartDetails.Controls.Add(this.lblBranded);
            this.grpCartDetails.Controls.Add(this.dtpCreated);
            this.grpCartDetails.Controls.Add(this.lblCreated);
            this.grpCartDetails.Controls.Add(this.lblModified);
            this.grpCartDetails.Controls.Add(this.dtpModified);
            this.grpCartDetails.Controls.Add(this.lblWaiting);
            this.grpCartDetails.Controls.Add(this.lblStarNotes);
            this.grpCartDetails.Controls.Add(this.txtColor);
            this.grpCartDetails.Controls.Add(this.btnColor);
            this.grpCartDetails.Controls.Add(this.cboLocation);
            this.grpCartDetails.Controls.Add(this.btnRFIDTransponder);
            this.grpCartDetails.Controls.Add(this.txtHumanReadableCartID);
            this.grpCartDetails.Controls.Add(this.txtModelNo);
            this.grpCartDetails.Controls.Add(this.lblModelNo);
            this.grpCartDetails.Controls.Add(this.cboManufacturer);
            this.grpCartDetails.Controls.Add(this.lblManufacturer);
            this.grpCartDetails.Controls.Add(this.txtNotes);
            this.grpCartDetails.Controls.Add(this.lblNotes);
            this.grpCartDetails.Controls.Add(this.groupBox1);
            this.grpCartDetails.Controls.Add(this.lblMaintenanceHold);
            this.grpCartDetails.Controls.Add(this.cboCustomer);
            this.grpCartDetails.Controls.Add(this.lblCustomer);
            this.grpCartDetails.Controls.Add(this.lblLoation);
            this.grpCartDetails.Controls.Add(this.txtTareWeightPounds);
            this.grpCartDetails.Controls.Add(this.cboSize);
            this.grpCartDetails.Controls.Add(this.grpSwivelQty);
            this.grpCartDetails.Controls.Add(this.customLabel5);
            this.grpCartDetails.Controls.Add(this.customLabel3);
            this.grpCartDetails.Controls.Add(this.customLabel2);
            this.grpCartDetails.Controls.Add(this.cboColor);
            this.grpCartDetails.Controls.Add(this.grpHandgerBar);
            this.grpCartDetails.Controls.Add(this.lblHangerBar);
            this.grpCartDetails.Controls.Add(this.dtpDateInspected);
            this.grpCartDetails.Controls.Add(this.lblHumanReadableCartID);
            this.grpCartDetails.Controls.Add(this.dtpDateTareWeightVerified);
            this.grpCartDetails.Controls.Add(this.dtpDateOutOfService);
            this.grpCartDetails.Controls.Add(this.dtpDateInService);
            this.grpCartDetails.Controls.Add(this.lblDateInspected);
            this.grpCartDetails.Controls.Add(this.lblDateTareWeightVerified);
            this.grpCartDetails.Controls.Add(this.lblSwivelQuantity);
            this.grpCartDetails.Controls.Add(this.lblColor);
            this.grpCartDetails.Controls.Add(this.lblDateOutOfService);
            this.grpCartDetails.Controls.Add(this.lblDateInService);
            this.grpCartDetails.Controls.Add(this.lblSize);
            this.grpCartDetails.Controls.Add(this.txtReadRFIDTransponder);
            this.grpCartDetails.Controls.Add(this.lblTareWeightPounds);
            this.grpCartDetails.Location = new System.Drawing.Point(16, 16);
            this.grpCartDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpCartDetails.Name = "grpCartDetails";
            this.grpCartDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpCartDetails.Size = new System.Drawing.Size(1047, 609);
            this.grpCartDetails.TabIndex = 0;
            this.grpCartDetails.TabStop = false;
            // 
            // lbl_CartStatusWarning
            // 
            this.lbl_CartStatusWarning.AutoSize = true;
            this.lbl_CartStatusWarning.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_CartStatusWarning.ForeColor = System.Drawing.Color.Red;
            this.lbl_CartStatusWarning.Location = new System.Drawing.Point(405, 62);
            this.lbl_CartStatusWarning.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_CartStatusWarning.Name = "lbl_CartStatusWarning";
            this.lbl_CartStatusWarning.Size = new System.Drawing.Size(89, 18);
            this.lbl_CartStatusWarning.TabIndex = 54;
            this.lbl_CartStatusWarning.Text = "RETIRED !";
            this.lbl_CartStatusWarning.Visible = false;
            // 
            // grpCartStatus
            // 
            this.grpCartStatus.Controls.Add(this.rdo_OnLoan_CartStatus);
            this.grpCartStatus.Controls.Add(this.rdo_Interplant_CartStatus);
            this.grpCartStatus.Controls.Add(this.rdo_Sold_CartStatus);
            this.grpCartStatus.Controls.Add(this.rdo_InService_CartStatus);
            this.grpCartStatus.Controls.Add(this.rdo_Retired_CartStatus);
            this.grpCartStatus.Enabled = false;
            this.grpCartStatus.Location = new System.Drawing.Point(240, 86);
            this.grpCartStatus.Margin = new System.Windows.Forms.Padding(4);
            this.grpCartStatus.Name = "grpCartStatus";
            this.grpCartStatus.Padding = new System.Windows.Forms.Padding(4);
            this.grpCartStatus.Size = new System.Drawing.Size(306, 84);
            this.grpCartStatus.TabIndex = 53;
            this.grpCartStatus.TabStop = false;
            // 
            // rdo_OnLoan_CartStatus
            // 
            this.rdo_OnLoan_CartStatus.AutoSize = true;
            this.rdo_OnLoan_CartStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_OnLoan_CartStatus.ForeColor = System.Drawing.Color.RoyalBlue;
            this.rdo_OnLoan_CartStatus.Location = new System.Drawing.Point(120, 54);
            this.rdo_OnLoan_CartStatus.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_OnLoan_CartStatus.Name = "rdo_OnLoan_CartStatus";
            this.rdo_OnLoan_CartStatus.Size = new System.Drawing.Size(86, 22);
            this.rdo_OnLoan_CartStatus.TabIndex = 4;
            this.rdo_OnLoan_CartStatus.Text = "On Loan";
            this.rdo_OnLoan_CartStatus.UseVisualStyleBackColor = true;
            // 
            // rdo_Interplant_CartStatus
            // 
            this.rdo_Interplant_CartStatus.AutoSize = true;
            this.rdo_Interplant_CartStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_Interplant_CartStatus.ForeColor = System.Drawing.Color.Goldenrod;
            this.rdo_Interplant_CartStatus.Location = new System.Drawing.Point(13, 54);
            this.rdo_Interplant_CartStatus.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_Interplant_CartStatus.Name = "rdo_Interplant_CartStatus";
            this.rdo_Interplant_CartStatus.Size = new System.Drawing.Size(90, 22);
            this.rdo_Interplant_CartStatus.TabIndex = 3;
            this.rdo_Interplant_CartStatus.Text = "InterPlant";
            this.rdo_Interplant_CartStatus.UseVisualStyleBackColor = true;
            // 
            // rdo_Sold_CartStatus
            // 
            this.rdo_Sold_CartStatus.AutoSize = true;
            this.rdo_Sold_CartStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_Sold_CartStatus.ForeColor = System.Drawing.Color.Green;
            this.rdo_Sold_CartStatus.Location = new System.Drawing.Point(208, 18);
            this.rdo_Sold_CartStatus.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_Sold_CartStatus.Name = "rdo_Sold_CartStatus";
            this.rdo_Sold_CartStatus.Size = new System.Drawing.Size(59, 22);
            this.rdo_Sold_CartStatus.TabIndex = 2;
            this.rdo_Sold_CartStatus.Text = "Sold";
            this.rdo_Sold_CartStatus.UseVisualStyleBackColor = true;
            // 
            // rdo_InService_CartStatus
            // 
            this.rdo_InService_CartStatus.AutoSize = true;
            this.rdo_InService_CartStatus.Checked = true;
            this.rdo_InService_CartStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_InService_CartStatus.Location = new System.Drawing.Point(102, 18);
            this.rdo_InService_CartStatus.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_InService_CartStatus.Name = "rdo_InService_CartStatus";
            this.rdo_InService_CartStatus.Size = new System.Drawing.Size(98, 22);
            this.rdo_InService_CartStatus.TabIndex = 1;
            this.rdo_InService_CartStatus.TabStop = true;
            this.rdo_InService_CartStatus.Text = "Circulating";
            this.rdo_InService_CartStatus.UseVisualStyleBackColor = true;
            // 
            // rdo_Retired_CartStatus
            // 
            this.rdo_Retired_CartStatus.AutoSize = true;
            this.rdo_Retired_CartStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_Retired_CartStatus.ForeColor = System.Drawing.Color.Red;
            this.rdo_Retired_CartStatus.Location = new System.Drawing.Point(13, 18);
            this.rdo_Retired_CartStatus.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_Retired_CartStatus.Name = "rdo_Retired_CartStatus";
            this.rdo_Retired_CartStatus.Size = new System.Drawing.Size(76, 22);
            this.rdo_Retired_CartStatus.TabIndex = 0;
            this.rdo_Retired_CartStatus.Text = "Retired";
            this.rdo_Retired_CartStatus.UseVisualStyleBackColor = true;
            // 
            // lblCartStatus
            // 
            this.lblCartStatus.AutoSize = true;
            this.lblCartStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartStatus.Location = new System.Drawing.Point(157, 107);
            this.lblCartStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartStatus.Name = "lblCartStatus";
            this.lblCartStatus.Size = new System.Drawing.Size(58, 18);
            this.lblCartStatus.TabIndex = 52;
            this.lblCartStatus.Text = "Status :";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel4.Location = new System.Drawing.Point(71, 183);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(138, 18);
            this.customLabel4.TabIndex = 51;
            this.customLabel4.Text = "TCIS Barcode Tag :";
            // 
            // txtLinenMaster
            // 
            this.txtLinenMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtLinenMaster.Location = new System.Drawing.Point(240, 210);
            this.txtLinenMaster.Margin = new System.Windows.Forms.Padding(0);
            this.txtLinenMaster.MaxLength = 12;
            this.txtLinenMaster.Name = "txtLinenMaster";
            this.txtLinenMaster.Size = new System.Drawing.Size(213, 24);
            this.txtLinenMaster.TabIndex = 4;
            // 
            // lblLinenMaster
            // 
            this.lblLinenMaster.AutoSize = true;
            this.lblLinenMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenMaster.Location = new System.Drawing.Point(44, 213);
            this.lblLinenMaster.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLinenMaster.Name = "lblLinenMaster";
            this.lblLinenMaster.Size = new System.Drawing.Size(161, 18);
            this.lblLinenMaster.TabIndex = 48;
            this.lblLinenMaster.Text = "Linen Master Barcode :";
            // 
            // txtBarcodeAssetTag
            // 
            this.txtBarcodeAssetTag.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBarcodeAssetTag.Location = new System.Drawing.Point(240, 178);
            this.txtBarcodeAssetTag.Margin = new System.Windows.Forms.Padding(4);
            this.txtBarcodeAssetTag.MaxLength = 5;
            this.txtBarcodeAssetTag.Name = "txtBarcodeAssetTag";
            this.txtBarcodeAssetTag.Size = new System.Drawing.Size(212, 22);
            this.txtBarcodeAssetTag.TabIndex = 47;
            this.txtBarcodeAssetTag.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtBarcodeAssetTag.TextChanged += new System.EventHandler(this.txtBarcodeAssetTag_TextChanged);
            // 
            // btnBarcodeAssetTag
            // 
            this.btnBarcodeAssetTag.Location = new System.Drawing.Point(8, 20);
            this.btnBarcodeAssetTag.Margin = new System.Windows.Forms.Padding(4);
            this.btnBarcodeAssetTag.Name = "btnBarcodeAssetTag";
            this.btnBarcodeAssetTag.Size = new System.Drawing.Size(201, 28);
            this.btnBarcodeAssetTag.TabIndex = 46;
            this.btnBarcodeAssetTag.Text = "Barcode Asset Tag";
            this.btnBarcodeAssetTag.UseVisualStyleBackColor = true;
            this.btnBarcodeAssetTag.Visible = false;
            this.btnBarcodeAssetTag.Click += new System.EventHandler(this.btnBarcodeAssetTag_Click);
            // 
            // grpBranded
            // 
            this.grpBranded.Controls.Add(this.rdoBrandedNo);
            this.grpBranded.Controls.Add(this.rdoBrandedYes);
            this.grpBranded.Location = new System.Drawing.Point(812, 324);
            this.grpBranded.Margin = new System.Windows.Forms.Padding(4);
            this.grpBranded.Name = "grpBranded";
            this.grpBranded.Padding = new System.Windows.Forms.Padding(4);
            this.grpBranded.Size = new System.Drawing.Size(139, 50);
            this.grpBranded.TabIndex = 30;
            this.grpBranded.TabStop = false;
            // 
            // rdoBrandedNo
            // 
            this.rdoBrandedNo.AutoSize = true;
            this.rdoBrandedNo.Checked = true;
            this.rdoBrandedNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoBrandedNo.Location = new System.Drawing.Point(76, 18);
            this.rdoBrandedNo.Margin = new System.Windows.Forms.Padding(4);
            this.rdoBrandedNo.Name = "rdoBrandedNo";
            this.rdoBrandedNo.Size = new System.Drawing.Size(49, 22);
            this.rdoBrandedNo.TabIndex = 1;
            this.rdoBrandedNo.TabStop = true;
            this.rdoBrandedNo.Text = "No";
            this.rdoBrandedNo.UseVisualStyleBackColor = true;
            // 
            // rdoBrandedYes
            // 
            this.rdoBrandedYes.AutoSize = true;
            this.rdoBrandedYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoBrandedYes.Location = new System.Drawing.Point(12, 18);
            this.rdoBrandedYes.Margin = new System.Windows.Forms.Padding(4);
            this.rdoBrandedYes.Name = "rdoBrandedYes";
            this.rdoBrandedYes.Size = new System.Drawing.Size(54, 22);
            this.rdoBrandedYes.TabIndex = 0;
            this.rdoBrandedYes.Text = "Yes";
            this.rdoBrandedYes.UseVisualStyleBackColor = true;
            // 
            // lblBranded
            // 
            this.lblBranded.AutoSize = true;
            this.lblBranded.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBranded.Location = new System.Drawing.Point(715, 345);
            this.lblBranded.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBranded.Name = "lblBranded";
            this.lblBranded.Size = new System.Drawing.Size(71, 18);
            this.lblBranded.TabIndex = 29;
            this.lblBranded.Text = "Branded :";
            // 
            // dtpCreated
            // 
            this.dtpCreated.CustomFormat = "MM/dd/yyyy";
            this.dtpCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpCreated.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreated.Location = new System.Drawing.Point(240, 387);
            this.dtpCreated.Margin = new System.Windows.Forms.Padding(4);
            this.dtpCreated.Name = "dtpCreated";
            this.dtpCreated.Size = new System.Drawing.Size(121, 24);
            this.dtpCreated.TabIndex = 34;
            // 
            // lblCreated
            // 
            this.lblCreated.AutoSize = true;
            this.lblCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCreated.Location = new System.Drawing.Point(145, 391);
            this.lblCreated.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCreated.Name = "lblCreated";
            this.lblCreated.Size = new System.Drawing.Size(68, 18);
            this.lblCreated.TabIndex = 33;
            this.lblCreated.Text = "Created :";
            // 
            // lblModified
            // 
            this.lblModified.AutoSize = true;
            this.lblModified.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblModified.Location = new System.Drawing.Point(139, 425);
            this.lblModified.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblModified.Name = "lblModified";
            this.lblModified.Size = new System.Drawing.Size(72, 18);
            this.lblModified.TabIndex = 37;
            this.lblModified.Text = "Modified :";
            // 
            // dtpModified
            // 
            this.dtpModified.CustomFormat = "MM/dd/yyyy";
            this.dtpModified.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpModified.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpModified.Location = new System.Drawing.Point(240, 421);
            this.dtpModified.Margin = new System.Windows.Forms.Padding(4);
            this.dtpModified.Name = "dtpModified";
            this.dtpModified.Size = new System.Drawing.Size(121, 24);
            this.dtpModified.TabIndex = 38;
            // 
            // lblWaiting
            // 
            this.lblWaiting.AutoSize = true;
            this.lblWaiting.BackColor = System.Drawing.Color.Magenta;
            this.lblWaiting.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWaiting.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblWaiting.Location = new System.Drawing.Point(224, 15);
            this.lblWaiting.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWaiting.Name = "lblWaiting";
            this.lblWaiting.Size = new System.Drawing.Size(416, 31);
            this.lblWaiting.TabIndex = 0;
            this.lblWaiting.Text = "Waiting for transponder code...";
            // 
            // lblStarNotes
            // 
            this.lblStarNotes.AutoSize = true;
            this.lblStarNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStarNotes.ForeColor = System.Drawing.Color.Red;
            this.lblStarNotes.Location = new System.Drawing.Point(216, 535);
            this.lblStarNotes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStarNotes.Name = "lblStarNotes";
            this.lblStarNotes.Size = new System.Drawing.Size(20, 25);
            this.lblStarNotes.TabIndex = 42;
            this.lblStarNotes.Text = "*";
            // 
            // txtColor
            // 
            this.txtColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColor.Location = new System.Drawing.Point(812, 58);
            this.txtColor.Margin = new System.Windows.Forms.Padding(0);
            this.txtColor.MaxLength = 256;
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(132, 26);
            this.txtColor.TabIndex = 8;
            // 
            // btnColor
            // 
            this.btnColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnColor.Location = new System.Drawing.Point(980, 58);
            this.btnColor.Margin = new System.Windows.Forms.Padding(4);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(36, 28);
            this.btnColor.TabIndex = 9;
            this.btnColor.Text = "...";
            this.btnColor.Visible = false;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            // 
            // cboLocation
            // 
            this.cboLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLocation.FormattingEnabled = true;
            this.cboLocation.Location = new System.Drawing.Point(240, 494);
            this.cboLocation.Margin = new System.Windows.Forms.Padding(4);
            this.cboLocation.Name = "cboLocation";
            this.cboLocation.Size = new System.Drawing.Size(213, 26);
            this.cboLocation.TabIndex = 36;
            this.cboLocation.SelectionChangeCommitted += new System.EventHandler(this.cboLocation_SelectionChangeCommitted);
            // 
            // btnRFIDTransponder
            // 
            this.btnRFIDTransponder.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnRFIDTransponder.Location = new System.Drawing.Point(16, 89);
            this.btnRFIDTransponder.Margin = new System.Windows.Forms.Padding(4);
            this.btnRFIDTransponder.Name = "btnRFIDTransponder";
            this.btnRFIDTransponder.Size = new System.Drawing.Size(201, 30);
            this.btnRFIDTransponder.TabIndex = 4;
            this.btnRFIDTransponder.Text = "RFID Transponder";
            this.btnRFIDTransponder.Visible = false;
            this.btnRFIDTransponder.Click += new System.EventHandler(this.btnRFIDTransponder_Click);
            // 
            // txtHumanReadableCartID
            // 
            this.txtHumanReadableCartID.Location = new System.Drawing.Point(240, 58);
            this.txtHumanReadableCartID.Margin = new System.Windows.Forms.Padding(4);
            this.txtHumanReadableCartID.MaxLength = 4;
            this.txtHumanReadableCartID.Name = "txtHumanReadableCartID";
            this.txtHumanReadableCartID.Size = new System.Drawing.Size(156, 22);
            this.txtHumanReadableCartID.TabIndex = 3;
            this.txtHumanReadableCartID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtHumanReadableCartID.TextChanged += new System.EventHandler(this.txtHumanReadableCartID_TextChanged);
            this.txtHumanReadableCartID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtHumanReadableCartID_KeyDown);
            this.txtHumanReadableCartID.Leave += new System.EventHandler(this.txtHumanReadableCartID_Leave);
            // 
            // txtModelNo
            // 
            this.txtModelNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtModelNo.Location = new System.Drawing.Point(811, 159);
            this.txtModelNo.Margin = new System.Windows.Forms.Padding(0);
            this.txtModelNo.MaxLength = 10;
            this.txtModelNo.Name = "txtModelNo";
            this.txtModelNo.Size = new System.Drawing.Size(213, 24);
            this.txtModelNo.TabIndex = 16;
            // 
            // lblModelNo
            // 
            this.lblModelNo.AutoSize = true;
            this.lblModelNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblModelNo.Location = new System.Drawing.Point(682, 162);
            this.lblModelNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblModelNo.Name = "lblModelNo";
            this.lblModelNo.Size = new System.Drawing.Size(105, 18);
            this.lblModelNo.TabIndex = 15;
            this.lblModelNo.Text = "Model No.      :";
            // 
            // cboManufacturer
            // 
            this.cboManufacturer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboManufacturer.FormattingEnabled = true;
            this.cboManufacturer.Location = new System.Drawing.Point(812, 124);
            this.cboManufacturer.Margin = new System.Windows.Forms.Padding(4);
            this.cboManufacturer.Name = "cboManufacturer";
            this.cboManufacturer.Size = new System.Drawing.Size(213, 26);
            this.cboManufacturer.TabIndex = 11;
            // 
            // lblManufacturer
            // 
            this.lblManufacturer.AutoSize = true;
            this.lblManufacturer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManufacturer.Location = new System.Drawing.Point(678, 128);
            this.lblManufacturer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManufacturer.Name = "lblManufacturer";
            this.lblManufacturer.Size = new System.Drawing.Size(103, 18);
            this.lblManufacturer.TabIndex = 10;
            this.lblManufacturer.Text = "Manufacturer :";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(240, 535);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(785, 62);
            this.txtNotes.TabIndex = 43;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(160, 538);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(56, 18);
            this.lblNotes.TabIndex = 41;
            this.lblNotes.Text = "Notes :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdoNo);
            this.groupBox1.Controls.Add(this.rdoYes);
            this.groupBox1.Location = new System.Drawing.Point(811, 375);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(140, 53);
            this.groupBox1.TabIndex = 40;
            this.groupBox1.TabStop = false;
            // 
            // rdoNo
            // 
            this.rdoNo.AutoSize = true;
            this.rdoNo.Checked = true;
            this.rdoNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoNo.Location = new System.Drawing.Point(80, 18);
            this.rdoNo.Margin = new System.Windows.Forms.Padding(4);
            this.rdoNo.Name = "rdoNo";
            this.rdoNo.Size = new System.Drawing.Size(49, 22);
            this.rdoNo.TabIndex = 1;
            this.rdoNo.TabStop = true;
            this.rdoNo.Text = "No";
            this.rdoNo.UseVisualStyleBackColor = true;
            // 
            // rdoYes
            // 
            this.rdoYes.AutoSize = true;
            this.rdoYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoYes.Location = new System.Drawing.Point(13, 18);
            this.rdoYes.Margin = new System.Windows.Forms.Padding(4);
            this.rdoYes.Name = "rdoYes";
            this.rdoYes.Size = new System.Drawing.Size(54, 22);
            this.rdoYes.TabIndex = 0;
            this.rdoYes.Text = "Yes";
            this.rdoYes.UseVisualStyleBackColor = true;
            // 
            // lblMaintenanceHold
            // 
            this.lblMaintenanceHold.AutoSize = true;
            this.lblMaintenanceHold.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaintenanceHold.Location = new System.Drawing.Point(639, 396);
            this.lblMaintenanceHold.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaintenanceHold.Name = "lblMaintenanceHold";
            this.lblMaintenanceHold.Size = new System.Drawing.Size(135, 18);
            this.lblMaintenanceHold.TabIndex = 39;
            this.lblMaintenanceHold.Text = "Maintenance Hold :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(240, 457);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(213, 26);
            this.cboCustomer.TabIndex = 45;
            this.cboCustomer.Visible = false;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(72, 461);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(137, 18);
            this.lblCustomer.TabIndex = 44;
            this.lblCustomer.Text = "Primary Customer :";
            this.lblCustomer.Visible = false;
            // 
            // lblLoation
            // 
            this.lblLoation.AutoSize = true;
            this.lblLoation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLoation.Location = new System.Drawing.Point(84, 498);
            this.lblLoation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoation.Name = "lblLoation";
            this.lblLoation.Size = new System.Drawing.Size(126, 18);
            this.lblLoation.TabIndex = 35;
            this.lblLoation.Text = "Current Location :";
            // 
            // txtTareWeightPounds
            // 
            this.txtTareWeightPounds.Location = new System.Drawing.Point(812, 92);
            this.txtTareWeightPounds.Margin = new System.Windows.Forms.Padding(4);
            this.txtTareWeightPounds.MaxLength = 5;
            this.txtTareWeightPounds.Name = "txtTareWeightPounds";
            this.txtTareWeightPounds.Size = new System.Drawing.Size(156, 22);
            this.txtTareWeightPounds.TabIndex = 14;
            this.txtTareWeightPounds.Text = "0";
            this.txtTareWeightPounds.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTareWeightPounds.TextChanged += new System.EventHandler(this.txtTareWeightPounds_TextChanged);
            // 
            // cboSize
            // 
            this.cboSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboSize.FormattingEnabled = true;
            this.cboSize.Location = new System.Drawing.Point(812, 190);
            this.cboSize.Margin = new System.Windows.Forms.Padding(4);
            this.cboSize.Name = "cboSize";
            this.cboSize.Size = new System.Drawing.Size(156, 26);
            this.cboSize.TabIndex = 18;
            this.cboSize.SelectionChangeCommitted += new System.EventHandler(this.cboSize_SelectionChangeCommitted);
            // 
            // grpSwivelQty
            // 
            this.grpSwivelQty.Controls.Add(this.rdo2);
            this.grpSwivelQty.Controls.Add(this.rdo4);
            this.grpSwivelQty.Controls.Add(this.rdo3);
            this.grpSwivelQty.Location = new System.Drawing.Point(812, 272);
            this.grpSwivelQty.Margin = new System.Windows.Forms.Padding(4);
            this.grpSwivelQty.Name = "grpSwivelQty";
            this.grpSwivelQty.Padding = new System.Windows.Forms.Padding(4);
            this.grpSwivelQty.Size = new System.Drawing.Size(164, 50);
            this.grpSwivelQty.TabIndex = 26;
            this.grpSwivelQty.TabStop = false;
            // 
            // rdo2
            // 
            this.rdo2.AutoSize = true;
            this.rdo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo2.Location = new System.Drawing.Point(12, 17);
            this.rdo2.Margin = new System.Windows.Forms.Padding(4);
            this.rdo2.Name = "rdo2";
            this.rdo2.Size = new System.Drawing.Size(37, 22);
            this.rdo2.TabIndex = 2;
            this.rdo2.Text = "2";
            this.rdo2.UseVisualStyleBackColor = true;
            // 
            // rdo4
            // 
            this.rdo4.AutoSize = true;
            this.rdo4.Checked = true;
            this.rdo4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo4.Location = new System.Drawing.Point(113, 17);
            this.rdo4.Margin = new System.Windows.Forms.Padding(4);
            this.rdo4.Name = "rdo4";
            this.rdo4.Size = new System.Drawing.Size(37, 22);
            this.rdo4.TabIndex = 1;
            this.rdo4.TabStop = true;
            this.rdo4.Text = "4";
            this.rdo4.UseVisualStyleBackColor = true;
            // 
            // rdo3
            // 
            this.rdo3.AutoSize = true;
            this.rdo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo3.Location = new System.Drawing.Point(63, 17);
            this.rdo3.Margin = new System.Windows.Forms.Padding(4);
            this.rdo3.Name = "rdo3";
            this.rdo3.Size = new System.Drawing.Size(37, 22);
            this.rdo3.TabIndex = 0;
            this.rdo3.Text = "3";
            this.rdo3.UseVisualStyleBackColor = true;
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(791, 92);
            this.customLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(20, 25);
            this.customLabel5.TabIndex = 13;
            this.customLabel5.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(791, 58);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(20, 25);
            this.customLabel3.TabIndex = 7;
            this.customLabel3.Text = "*";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(219, 58);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(20, 25);
            this.customLabel2.TabIndex = 2;
            this.customLabel2.Text = "*";
            // 
            // cboColor
            // 
            this.cboColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboColor.FormattingEnabled = true;
            this.cboColor.Location = new System.Drawing.Point(812, 58);
            this.cboColor.Margin = new System.Windows.Forms.Padding(4);
            this.cboColor.Name = "cboColor";
            this.cboColor.Size = new System.Drawing.Size(156, 26);
            this.cboColor.TabIndex = 7;
            this.cboColor.SelectionChangeCommitted += new System.EventHandler(this.cboColor_SelectionChangeCommitted);
            this.cboColor.TextChanged += new System.EventHandler(this.cboColor_TextChanged);
            // 
            // grpHandgerBar
            // 
            this.grpHandgerBar.Controls.Add(this.rdoHandgerBarNo);
            this.grpHandgerBar.Controls.Add(this.rdoHandgerBarYes);
            this.grpHandgerBar.Location = new System.Drawing.Point(811, 218);
            this.grpHandgerBar.Margin = new System.Windows.Forms.Padding(4);
            this.grpHandgerBar.Name = "grpHandgerBar";
            this.grpHandgerBar.Padding = new System.Windows.Forms.Padding(4);
            this.grpHandgerBar.Size = new System.Drawing.Size(139, 50);
            this.grpHandgerBar.TabIndex = 22;
            this.grpHandgerBar.TabStop = false;
            // 
            // rdoHandgerBarNo
            // 
            this.rdoHandgerBarNo.AutoSize = true;
            this.rdoHandgerBarNo.Checked = true;
            this.rdoHandgerBarNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoHandgerBarNo.Location = new System.Drawing.Point(81, 18);
            this.rdoHandgerBarNo.Margin = new System.Windows.Forms.Padding(4);
            this.rdoHandgerBarNo.Name = "rdoHandgerBarNo";
            this.rdoHandgerBarNo.Size = new System.Drawing.Size(49, 22);
            this.rdoHandgerBarNo.TabIndex = 1;
            this.rdoHandgerBarNo.TabStop = true;
            this.rdoHandgerBarNo.Text = "No";
            this.rdoHandgerBarNo.UseVisualStyleBackColor = true;
            // 
            // rdoHandgerBarYes
            // 
            this.rdoHandgerBarYes.AutoSize = true;
            this.rdoHandgerBarYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoHandgerBarYes.Location = new System.Drawing.Point(13, 18);
            this.rdoHandgerBarYes.Margin = new System.Windows.Forms.Padding(4);
            this.rdoHandgerBarYes.Name = "rdoHandgerBarYes";
            this.rdoHandgerBarYes.Size = new System.Drawing.Size(54, 22);
            this.rdoHandgerBarYes.TabIndex = 0;
            this.rdoHandgerBarYes.Text = "Yes";
            this.rdoHandgerBarYes.UseVisualStyleBackColor = true;
            // 
            // lblHangerBar
            // 
            this.lblHangerBar.AutoSize = true;
            this.lblHangerBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHangerBar.Location = new System.Drawing.Point(692, 238);
            this.lblHangerBar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHangerBar.Name = "lblHangerBar";
            this.lblHangerBar.Size = new System.Drawing.Size(91, 18);
            this.lblHangerBar.TabIndex = 21;
            this.lblHangerBar.Text = "Hanger Bar :";
            // 
            // dtpDateInspected
            // 
            this.dtpDateInspected.Checked = false;
            this.dtpDateInspected.CustomFormat = "MM/dd/yyyy";
            this.dtpDateInspected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateInspected.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateInspected.Location = new System.Drawing.Point(240, 354);
            this.dtpDateInspected.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateInspected.Name = "dtpDateInspected";
            this.dtpDateInspected.ShowCheckBox = true;
            this.dtpDateInspected.Size = new System.Drawing.Size(135, 24);
            this.dtpDateInspected.TabIndex = 32;
            // 
            // lblHumanReadableCartID
            // 
            this.lblHumanReadableCartID.AutoSize = true;
            this.lblHumanReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHumanReadableCartID.Location = new System.Drawing.Point(11, 58);
            this.lblHumanReadableCartID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHumanReadableCartID.Name = "lblHumanReadableCartID";
            this.lblHumanReadableCartID.Size = new System.Drawing.Size(192, 18);
            this.lblHumanReadableCartID.TabIndex = 1;
            this.lblHumanReadableCartID.Text = "Human Readable Cart ID # :";
            // 
            // dtpDateTareWeightVerified
            // 
            this.dtpDateTareWeightVerified.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTareWeightVerified.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTareWeightVerified.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTareWeightVerified.Location = new System.Drawing.Point(240, 318);
            this.dtpDateTareWeightVerified.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateTareWeightVerified.Name = "dtpDateTareWeightVerified";
            this.dtpDateTareWeightVerified.Size = new System.Drawing.Size(135, 24);
            this.dtpDateTareWeightVerified.TabIndex = 28;
            // 
            // dtpDateOutOfService
            // 
            this.dtpDateOutOfService.Checked = false;
            this.dtpDateOutOfService.CustomFormat = "MM/dd/yyyy";
            this.dtpDateOutOfService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateOutOfService.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateOutOfService.Location = new System.Drawing.Point(240, 281);
            this.dtpDateOutOfService.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateOutOfService.Name = "dtpDateOutOfService";
            this.dtpDateOutOfService.ShowCheckBox = true;
            this.dtpDateOutOfService.Size = new System.Drawing.Size(135, 24);
            this.dtpDateOutOfService.TabIndex = 24;
            // 
            // dtpDateInService
            // 
            this.dtpDateInService.CustomFormat = "MM/dd/yyyy";
            this.dtpDateInService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateInService.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateInService.Location = new System.Drawing.Point(240, 244);
            this.dtpDateInService.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateInService.Name = "dtpDateInService";
            this.dtpDateInService.Size = new System.Drawing.Size(121, 24);
            this.dtpDateInService.TabIndex = 20;
            // 
            // lblDateInspected
            // 
            this.lblDateInspected.AutoSize = true;
            this.lblDateInspected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateInspected.Location = new System.Drawing.Point(97, 357);
            this.lblDateInspected.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateInspected.Name = "lblDateInspected";
            this.lblDateInspected.Size = new System.Drawing.Size(110, 18);
            this.lblDateInspected.TabIndex = 31;
            this.lblDateInspected.Text = "Full Inspection :";
            // 
            // lblDateTareWeightVerified
            // 
            this.lblDateTareWeightVerified.AutoSize = true;
            this.lblDateTareWeightVerified.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTareWeightVerified.Location = new System.Drawing.Point(84, 322);
            this.lblDateTareWeightVerified.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTareWeightVerified.Name = "lblDateTareWeightVerified";
            this.lblDateTareWeightVerified.Size = new System.Drawing.Size(125, 18);
            this.lblDateTareWeightVerified.TabIndex = 27;
            this.lblDateTareWeightVerified.Text = "Tare Wt. Verified :";
            // 
            // lblSwivelQuantity
            // 
            this.lblSwivelQuantity.AutoSize = true;
            this.lblSwivelQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSwivelQuantity.Location = new System.Drawing.Point(704, 293);
            this.lblSwivelQuantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSwivelQuantity.Name = "lblSwivelQuantity";
            this.lblSwivelQuantity.Size = new System.Drawing.Size(85, 18);
            this.lblSwivelQuantity.TabIndex = 25;
            this.lblSwivelQuantity.Text = "Swivel Qty :";
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblColor.Location = new System.Drawing.Point(739, 62);
            this.lblColor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(53, 18);
            this.lblColor.TabIndex = 6;
            this.lblColor.Text = "Color :";
            // 
            // lblDateOutOfService
            // 
            this.lblDateOutOfService.AutoSize = true;
            this.lblDateOutOfService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateOutOfService.Location = new System.Drawing.Point(103, 285);
            this.lblDateOutOfService.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateOutOfService.Name = "lblDateOutOfService";
            this.lblDateOutOfService.Size = new System.Drawing.Size(110, 18);
            this.lblDateOutOfService.TabIndex = 23;
            this.lblDateOutOfService.Text = "Out of Service :";
            // 
            // lblDateInService
            // 
            this.lblDateInService.AutoSize = true;
            this.lblDateInService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateInService.Location = new System.Drawing.Point(119, 248);
            this.lblDateInService.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateInService.Name = "lblDateInService";
            this.lblDateInService.Size = new System.Drawing.Size(93, 18);
            this.lblDateInService.TabIndex = 19;
            this.lblDateInService.Text = "Into Service :";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSize.Location = new System.Drawing.Point(747, 197);
            this.lblSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(45, 18);
            this.lblSize.TabIndex = 17;
            this.lblSize.Text = "Size :";
            // 
            // txtReadRFIDTransponder
            // 
            this.txtReadRFIDTransponder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtReadRFIDTransponder.Location = new System.Drawing.Point(240, 94);
            this.txtReadRFIDTransponder.Margin = new System.Windows.Forms.Padding(0);
            this.txtReadRFIDTransponder.MaxLength = 10;
            this.txtReadRFIDTransponder.Name = "txtReadRFIDTransponder";
            this.txtReadRFIDTransponder.Size = new System.Drawing.Size(213, 24);
            this.txtReadRFIDTransponder.TabIndex = 5;
            this.txtReadRFIDTransponder.Visible = false;
            // 
            // lblTareWeightPounds
            // 
            this.lblTareWeightPounds.AutoSize = true;
            this.lblTareWeightPounds.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTareWeightPounds.Location = new System.Drawing.Point(672, 96);
            this.lblTareWeightPounds.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTareWeightPounds.Name = "lblTareWeightPounds";
            this.lblTareWeightPounds.Size = new System.Drawing.Size(115, 18);
            this.lblTareWeightPounds.TabIndex = 12;
            this.lblTareWeightPounds.Text = "Tare Wt. (Lbs.) :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(16, 633);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(1047, 48);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(524, 16);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(416, 16);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 28);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // CartCreateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1076, 690);
            this.Controls.Add(this.grpCartDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartCreateForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Cart";
            this.Load += new System.EventHandler(this.ManageCartsAForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CartCreateForm_KeyDown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.CartCreateForm_MouseClick);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.CartCreateForm_MouseMove);
            this.grpCartDetails.ResumeLayout(false);
            this.grpCartDetails.PerformLayout();
            this.grpCartStatus.ResumeLayout(false);
            this.grpCartStatus.PerformLayout();
            this.grpBranded.ResumeLayout(false);
            this.grpBranded.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpSwivelQty.ResumeLayout(false);
            this.grpSwivelQty.PerformLayout();
            this.grpHandgerBar.ResumeLayout(false);
            this.grpHandgerBar.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCartDetails;
        private CustomControls.CustomLabel lblTareWeightPounds;
        private CustomControls.CustomLabel lblHumanReadableCartID;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblDateInspected;
        private CustomControls.CustomLabel lblDateTareWeightVerified;
        private CustomControls.CustomLabel lblSwivelQuantity;
        private CustomControls.CustomLabel lblColor;
        private CustomControls.CustomLabel lblDateOutOfService;
        private CustomControls.CustomLabel lblDateInService;
        private CustomControls.CustomLabel lblSize;
        private CustomControls.CustomTextbox txtReadRFIDTransponder;
        private CustomControls.CustomDateTimePicker dtpDateInspected;
        private CustomControls.CustomDateTimePicker dtpDateTareWeightVerified;
        private CustomControls.CustomDateTimePicker dtpDateOutOfService;
        private CustomControls.CustomDateTimePicker dtpDateInService;
        private System.Windows.Forms.GroupBox grpHandgerBar;
        private CustomControls.CustomRadioButton rdoHandgerBarNo;
        private CustomControls.CustomRadioButton rdoHandgerBarYes;
        private CustomControls.CustomLabel lblHangerBar;
        private CustomControls.CustomComboBox cboColor;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel5;
        private System.Windows.Forms.GroupBox grpSwivelQty;
        private CustomControls.CustomRadioButton rdo4;
        private CustomControls.CustomRadioButton rdo3;
        private CustomControls.CustomComboBox cboSize;
        private CustomControls.CustomNumericTextBox txtTareWeightPounds;
        private CustomControls.CustomLabel lblLoation;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomRadioButton rdoNo;
        private CustomControls.CustomRadioButton rdoYes;
        private CustomControls.CustomLabel lblMaintenanceHold;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomTextbox txtModelNo;
        private CustomControls.CustomLabel lblModelNo;
        private CustomControls.CustomComboBox cboManufacturer;
        private CustomControls.CustomLabel lblManufacturer;
        private CustomControls.CustomNumericTextBoxWODefaultValue txtHumanReadableCartID;
        private CustomControls.CustomButton btnRFIDTransponder;
        private CustomControls.CustomComboBox cboLocation;
        private CustomControls.CustomButton btnColor;
        private CustomControls.CustomTextbox txtColor;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel lblStarNotes;
        private CustomControls.CustomLabel lblWaiting;
        private CustomControls.CustomDateTimePicker dtpCreated;
        private CustomControls.CustomLabel lblCreated;
        private CustomControls.CustomLabel lblModified;
        private CustomControls.CustomDateTimePicker dtpModified;
        private System.Windows.Forms.GroupBox grpBranded;
        private CustomControls.CustomRadioButton rdoBrandedNo;
        private CustomControls.CustomRadioButton rdoBrandedYes;
        private CustomControls.CustomLabel lblBranded;
        private System.Windows.Forms.Button btnBarcodeAssetTag;
        private System.Windows.Forms.TextBox txtBarcodeAssetTag;
        private CustomControls.CustomRadioButton rdo2;
        private CustomControls.CustomTextbox txtLinenMaster;
        private CustomControls.CustomLabel lblLinenMaster;
        private CustomControls.CustomLabel customLabel4;
        private System.Windows.Forms.GroupBox grpCartStatus;
        private CustomControls.CustomRadioButton rdo_InService_CartStatus;
        private CustomControls.CustomRadioButton rdo_Retired_CartStatus;
        private CustomControls.CustomLabel lblCartStatus;
        private CustomControls.CustomLabel lbl_CartStatusWarning;
        private CustomControls.CustomRadioButton rdo_Sold_CartStatus;
        private CustomControls.CustomRadioButton rdo_Interplant_CartStatus;
        private CustomControls.CustomRadioButton rdo_OnLoan_CartStatus;
    }
}