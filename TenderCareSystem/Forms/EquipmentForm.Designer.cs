namespace TenderCareSystem.Forms
{
    partial class EquipmentForm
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
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.txtDrainQty = new CustomControls.CustomNumericTextBox(this.components);
            this.txtDepth = new CustomControls.CustomNumericTextBox(this.components);
            this.txtWidth = new CustomControls.CustomNumericTextBox(this.components);
            this.txtWeight = new CustomControls.CustomNumericTextBox(this.components);
            this.txtHeight = new CustomControls.CustomNumericTextBox(this.components);
            this.txtDrainSize = new CustomControls.CustomTextbox(this.components);
            this.lblDrainQty = new CustomControls.CustomLabel(this.components);
            this.lblDrainSize = new CustomControls.CustomLabel(this.components);
            this.txtWaterMaxPressure = new CustomControls.CustomTextbox(this.components);
            this.txtSteamConsumption = new CustomControls.CustomTextbox(this.components);
            this.txtSteamConnectionSize = new CustomControls.CustomTextbox(this.components);
            this.txtNaturalGasIdealPnletPressure = new CustomControls.CustomTextbox(this.components);
            this.txtNaturalGasMinInletPressure = new CustomControls.CustomTextbox(this.components);
            this.txtWaterFlowRate = new CustomControls.CustomTextbox(this.components);
            this.txtWaterConnectionSize = new CustomControls.CustomTextbox(this.components);
            this.txtSteamMaxPressure = new CustomControls.CustomTextbox(this.components);
            this.txtNaturalGasConsumption = new CustomControls.CustomTextbox(this.components);
            this.txtNaturalGasMaxInletPressure = new CustomControls.CustomTextbox(this.components);
            this.txtNaturalGasConnectionSize = new CustomControls.CustomTextbox(this.components);
            this.txtCompressedAirConsumption = new CustomControls.CustomTextbox(this.components);
            this.txtCompressedAirNominalPressure = new CustomControls.CustomTextbox(this.components);
            this.txtCompressedAirMaxPressure = new CustomControls.CustomTextbox(this.components);
            this.txtCompressedAirMinPressure = new CustomControls.CustomTextbox(this.components);
            this.lblDepth = new CustomControls.CustomLabel(this.components);
            this.lblSteamConsumption = new CustomControls.CustomLabel(this.components);
            this.lblWeight = new CustomControls.CustomLabel(this.components);
            this.lblWidth = new CustomControls.CustomLabel(this.components);
            this.lblHeight = new CustomControls.CustomLabel(this.components);
            this.lblWaterMaxPressure = new CustomControls.CustomLabel(this.components);
            this.lblWaterFlowRate = new CustomControls.CustomLabel(this.components);
            this.lblWaterConnectionSize = new CustomControls.CustomLabel(this.components);
            this.lblNaturalGasConnectionSize = new CustomControls.CustomLabel(this.components);
            this.lblNaturalGasConsumption = new CustomControls.CustomLabel(this.components);
            this.lblSteamMaxPressure = new CustomControls.CustomLabel(this.components);
            this.lblSteamConnectionSize = new CustomControls.CustomLabel(this.components);
            this.lblNaturalGasMaxInletPressure = new CustomControls.CustomLabel(this.components);
            this.lblNaturalGasIdealPnletPressure = new CustomControls.CustomLabel(this.components);
            this.lblNaturalGasMinInletPressure = new CustomControls.CustomLabel(this.components);
            this.lblCompressedAirMaxPressure = new CustomControls.CustomLabel(this.components);
            this.lblCompressedAirConsumption = new CustomControls.CustomLabel(this.components);
            this.lblCompressedAirNominalPressure = new CustomControls.CustomLabel(this.components);
            this.lblCompressedAirMinPressure = new CustomControls.CustomLabel(this.components);
            this.grpEquipmentDetails = new System.Windows.Forms.GroupBox();
            this.tabEquipmentInfo = new System.Windows.Forms.TabControl();
            this.tpReferenceDocument = new System.Windows.Forms.TabPage();
            this.grpReferenceDocuments = new System.Windows.Forms.GroupBox();
            this.btnRemoveFile = new CustomControls.CustomButton(this.components);
            this.lblDisplayName = new CustomControls.CustomLabel(this.components);
            this.txtDisplayName = new CustomControls.CustomTextbox(this.components);
            this.lblInstructions2 = new CustomControls.CustomLabel(this.components);
            this.lblInstructions1 = new CustomControls.CustomLabel(this.components);
            this.lblInstructions = new CustomControls.CustomLabel(this.components);
            this.btnSelectFile = new CustomControls.CustomButton(this.components);
            this.btnAddFileToList = new CustomControls.CustomButton(this.components);
            this.txtSelectFile = new CustomControls.CustomTextbox(this.components);
            this.btnOpenFile = new CustomControls.CustomButton(this.components);
            this.lstFileList = new CustomControls.CustomListBox(this.components);
            this.tpGeneral = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cboVendorName = new CustomControls.CustomComboBox(this.components);
            this.lblVendorName = new CustomControls.CustomLabel(this.components);
            this.cboSubassembly = new CustomControls.CustomComboBox(this.components);
            this.lblSubassembly = new CustomControls.CustomLabel(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.lblManufacturer = new CustomControls.CustomLabel(this.components);
            this.txtManufacturer = new CustomControls.CustomTextbox(this.components);
            this.dtpDateDecommissioned = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateDecommissioned = new CustomControls.CustomLabel(this.components);
            this.dtpDateCommissioned = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateCommissioned = new CustomControls.CustomLabel(this.components);
            this.cboCategory = new CustomControls.CustomComboBox(this.components);
            this.lblCategory = new CustomControls.CustomLabel(this.components);
            this.cboType = new CustomControls.CustomComboBox(this.components);
            this.lblType = new CustomControls.CustomLabel(this.components);
            this.cboGroup = new CustomControls.CustomComboBox(this.components);
            this.lblGroup = new CustomControls.CustomLabel(this.components);
            this.cboDesignation = new CustomControls.CustomComboBox(this.components);
            this.lblDesignation = new CustomControls.CustomLabel(this.components);
            this.txtModelNo = new CustomControls.CustomTextbox(this.components);
            this.lblModelNo = new CustomControls.CustomLabel(this.components);
            this.txtSerialNo = new CustomControls.CustomTextbox(this.components);
            this.lblSerialNo = new CustomControls.CustomLabel(this.components);
            this.tpElectrical = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cboCircuitBreakerNo = new CustomControls.CustomComboBox(this.components);
            this.lblCircuitBreakerNo = new CustomControls.CustomLabel(this.components);
            this.cboBreakerPanel = new CustomControls.CustomComboBox(this.components);
            this.lblBreakerPanel = new CustomControls.CustomLabel(this.components);
            this.txtElectricityType = new CustomControls.CustomTextbox(this.components);
            this.lblElectricityType = new CustomControls.CustomLabel(this.components);
            this.txtMaxCurrentDraw = new CustomControls.CustomTextbox(this.components);
            this.lblMaxCurrentDraw = new CustomControls.CustomLabel(this.components);
            this.txtFuseSize = new CustomControls.CustomTextbox(this.components);
            this.lblCircuitBreakerSize = new CustomControls.CustomLabel(this.components);
            this.lblFuseSize = new CustomControls.CustomLabel(this.components);
            this.txtCircuitBreakerSize = new CustomControls.CustomTextbox(this.components);
            this.tpCompressedAir = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tpNaturalGas = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.tpWater = new System.Windows.Forms.TabPage();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.tpSteam = new System.Windows.Forms.TabPage();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.tpParts = new System.Windows.Forms.TabPage();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.tpTaskSchedule = new System.Windows.Forms.TabPage();
            this.tpHistory = new System.Windows.Forms.TabPage();
            this.tpStatistics = new System.Windows.Forms.TabPage();
            this.grpAsset = new System.Windows.Forms.GroupBox();
            this.lblVendorInfoValue = new CustomControls.CustomLabel(this.components);
            this.lblVendorInfo = new CustomControls.CustomLabel(this.components);
            this.lblSubassemblyInfoValue = new CustomControls.CustomLabel(this.components);
            this.lblSubassemblyInfo = new CustomControls.CustomLabel(this.components);
            this.lblSerialNoInfoValue = new CustomControls.CustomLabel(this.components);
            this.lblSerialNoInfo = new CustomControls.CustomLabel(this.components);
            this.lblModelInfoValue = new CustomControls.CustomLabel(this.components);
            this.lblModelInfo = new CustomControls.CustomLabel(this.components);
            this.lblDesignationInfoValue = new CustomControls.CustomLabel(this.components);
            this.lblDesignationInfo = new CustomControls.CustomLabel(this.components);
            this.lblTypeInfoValue = new CustomControls.CustomLabel(this.components);
            this.lblTypeInfo = new CustomControls.CustomLabel(this.components);
            this.lblCategoryInfoValue = new CustomControls.CustomLabel(this.components);
            this.lblCategoryInfo = new CustomControls.CustomLabel(this.components);
            this.lblAssetGroupInfoValue = new CustomControls.CustomLabel(this.components);
            this.lblAssetGroupInfo = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpEquipmentDetails.SuspendLayout();
            this.tabEquipmentInfo.SuspendLayout();
            this.tpReferenceDocument.SuspendLayout();
            this.grpReferenceDocuments.SuspendLayout();
            this.tpGeneral.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tpElectrical.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tpCompressedAir.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tpNaturalGas.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.tpWater.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.tpSteam.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.tpParts.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.grpAsset.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 507);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(1023, 55);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(514, 16);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(433, 16);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // txtDrainQty
            // 
            this.txtDrainQty.Location = new System.Drawing.Point(166, 169);
            this.txtDrainQty.MaxLength = 3;
            this.txtDrainQty.Name = "txtDrainQty";
            this.txtDrainQty.Size = new System.Drawing.Size(182, 20);
            this.txtDrainQty.TabIndex = 7;
            this.txtDrainQty.Text = "0";
            this.txtDrainQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtDepth
            // 
            this.txtDepth.Location = new System.Drawing.Point(166, 225);
            this.txtDepth.MaxLength = 3;
            this.txtDepth.Name = "txtDepth";
            this.txtDepth.Size = new System.Drawing.Size(182, 20);
            this.txtDepth.TabIndex = 11;
            this.txtDepth.Text = "0";
            this.txtDepth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtWidth
            // 
            this.txtWidth.Location = new System.Drawing.Point(166, 197);
            this.txtWidth.MaxLength = 3;
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(182, 20);
            this.txtWidth.TabIndex = 9;
            this.txtWidth.Text = "0";
            this.txtWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(166, 141);
            this.txtWeight.MaxLength = 3;
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(182, 20);
            this.txtWeight.TabIndex = 5;
            this.txtWeight.Text = "0";
            this.txtWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtHeight
            // 
            this.txtHeight.Location = new System.Drawing.Point(166, 113);
            this.txtHeight.MaxLength = 3;
            this.txtHeight.Name = "txtHeight";
            this.txtHeight.Size = new System.Drawing.Size(182, 20);
            this.txtHeight.TabIndex = 3;
            this.txtHeight.Text = "0";
            this.txtHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtDrainSize
            // 
            this.txtDrainSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDrainSize.Location = new System.Drawing.Point(166, 83);
            this.txtDrainSize.Margin = new System.Windows.Forms.Padding(0);
            this.txtDrainSize.Name = "txtDrainSize";
            this.txtDrainSize.Size = new System.Drawing.Size(182, 21);
            this.txtDrainSize.TabIndex = 1;
            // 
            // lblDrainQty
            // 
            this.lblDrainQty.AutoSize = true;
            this.lblDrainQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDrainQty.Location = new System.Drawing.Point(94, 170);
            this.lblDrainQty.Name = "lblDrainQty";
            this.lblDrainQty.Size = new System.Drawing.Size(66, 15);
            this.lblDrainQty.TabIndex = 6;
            this.lblDrainQty.Text = "Drain Qty. :";
            // 
            // lblDrainSize
            // 
            this.lblDrainSize.AutoSize = true;
            this.lblDrainSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDrainSize.Location = new System.Drawing.Point(90, 86);
            this.lblDrainSize.Name = "lblDrainSize";
            this.lblDrainSize.Size = new System.Drawing.Size(70, 15);
            this.lblDrainSize.TabIndex = 0;
            this.lblDrainSize.Text = "Drain Size :";
            // 
            // txtWaterMaxPressure
            // 
            this.txtWaterMaxPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWaterMaxPressure.Location = new System.Drawing.Point(200, 185);
            this.txtWaterMaxPressure.Margin = new System.Windows.Forms.Padding(0);
            this.txtWaterMaxPressure.Name = "txtWaterMaxPressure";
            this.txtWaterMaxPressure.Size = new System.Drawing.Size(182, 21);
            this.txtWaterMaxPressure.TabIndex = 5;
            this.txtWaterMaxPressure.Leave += new System.EventHandler(this.txtWaterMaxPressure_Leave);
            // 
            // txtSteamConsumption
            // 
            this.txtSteamConsumption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSteamConsumption.Location = new System.Drawing.Point(202, 184);
            this.txtSteamConsumption.Margin = new System.Windows.Forms.Padding(0);
            this.txtSteamConsumption.Name = "txtSteamConsumption";
            this.txtSteamConsumption.Size = new System.Drawing.Size(182, 21);
            this.txtSteamConsumption.TabIndex = 5;
            this.txtSteamConsumption.Leave += new System.EventHandler(this.txtSteamConsumption_Leave);
            // 
            // txtSteamConnectionSize
            // 
            this.txtSteamConnectionSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSteamConnectionSize.Location = new System.Drawing.Point(202, 123);
            this.txtSteamConnectionSize.Margin = new System.Windows.Forms.Padding(0);
            this.txtSteamConnectionSize.Name = "txtSteamConnectionSize";
            this.txtSteamConnectionSize.Size = new System.Drawing.Size(182, 21);
            this.txtSteamConnectionSize.TabIndex = 1;
            // 
            // txtNaturalGasIdealPnletPressure
            // 
            this.txtNaturalGasIdealPnletPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNaturalGasIdealPnletPressure.Location = new System.Drawing.Point(233, 215);
            this.txtNaturalGasIdealPnletPressure.Margin = new System.Windows.Forms.Padding(0);
            this.txtNaturalGasIdealPnletPressure.Name = "txtNaturalGasIdealPnletPressure";
            this.txtNaturalGasIdealPnletPressure.Size = new System.Drawing.Size(182, 21);
            this.txtNaturalGasIdealPnletPressure.TabIndex = 9;
            this.txtNaturalGasIdealPnletPressure.Leave += new System.EventHandler(this.txtNaturalGasIdealPnletPressure_Leave);
            // 
            // txtNaturalGasMinInletPressure
            // 
            this.txtNaturalGasMinInletPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNaturalGasMinInletPressure.Location = new System.Drawing.Point(233, 123);
            this.txtNaturalGasMinInletPressure.Margin = new System.Windows.Forms.Padding(0);
            this.txtNaturalGasMinInletPressure.Name = "txtNaturalGasMinInletPressure";
            this.txtNaturalGasMinInletPressure.Size = new System.Drawing.Size(182, 21);
            this.txtNaturalGasMinInletPressure.TabIndex = 3;
            // 
            // txtWaterFlowRate
            // 
            this.txtWaterFlowRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWaterFlowRate.Location = new System.Drawing.Point(200, 153);
            this.txtWaterFlowRate.Margin = new System.Windows.Forms.Padding(0);
            this.txtWaterFlowRate.Name = "txtWaterFlowRate";
            this.txtWaterFlowRate.Size = new System.Drawing.Size(182, 21);
            this.txtWaterFlowRate.TabIndex = 3;
            // 
            // txtWaterConnectionSize
            // 
            this.txtWaterConnectionSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWaterConnectionSize.Location = new System.Drawing.Point(200, 122);
            this.txtWaterConnectionSize.Margin = new System.Windows.Forms.Padding(0);
            this.txtWaterConnectionSize.Name = "txtWaterConnectionSize";
            this.txtWaterConnectionSize.Size = new System.Drawing.Size(182, 21);
            this.txtWaterConnectionSize.TabIndex = 1;
            // 
            // txtSteamMaxPressure
            // 
            this.txtSteamMaxPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSteamMaxPressure.Location = new System.Drawing.Point(202, 153);
            this.txtSteamMaxPressure.Margin = new System.Windows.Forms.Padding(0);
            this.txtSteamMaxPressure.Name = "txtSteamMaxPressure";
            this.txtSteamMaxPressure.Size = new System.Drawing.Size(182, 21);
            this.txtSteamMaxPressure.TabIndex = 3;
            // 
            // txtNaturalGasConsumption
            // 
            this.txtNaturalGasConsumption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNaturalGasConsumption.Location = new System.Drawing.Point(233, 184);
            this.txtNaturalGasConsumption.Margin = new System.Windows.Forms.Padding(0);
            this.txtNaturalGasConsumption.Name = "txtNaturalGasConsumption";
            this.txtNaturalGasConsumption.Size = new System.Drawing.Size(182, 21);
            this.txtNaturalGasConsumption.TabIndex = 7;
            // 
            // txtNaturalGasMaxInletPressure
            // 
            this.txtNaturalGasMaxInletPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNaturalGasMaxInletPressure.Location = new System.Drawing.Point(233, 154);
            this.txtNaturalGasMaxInletPressure.Margin = new System.Windows.Forms.Padding(0);
            this.txtNaturalGasMaxInletPressure.Name = "txtNaturalGasMaxInletPressure";
            this.txtNaturalGasMaxInletPressure.Size = new System.Drawing.Size(182, 21);
            this.txtNaturalGasMaxInletPressure.TabIndex = 5;
            // 
            // txtNaturalGasConnectionSize
            // 
            this.txtNaturalGasConnectionSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNaturalGasConnectionSize.Location = new System.Drawing.Point(233, 93);
            this.txtNaturalGasConnectionSize.Margin = new System.Windows.Forms.Padding(0);
            this.txtNaturalGasConnectionSize.Name = "txtNaturalGasConnectionSize";
            this.txtNaturalGasConnectionSize.Size = new System.Drawing.Size(182, 21);
            this.txtNaturalGasConnectionSize.TabIndex = 1;
            // 
            // txtCompressedAirConsumption
            // 
            this.txtCompressedAirConsumption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCompressedAirConsumption.Location = new System.Drawing.Point(231, 202);
            this.txtCompressedAirConsumption.Margin = new System.Windows.Forms.Padding(0);
            this.txtCompressedAirConsumption.Name = "txtCompressedAirConsumption";
            this.txtCompressedAirConsumption.Size = new System.Drawing.Size(182, 21);
            this.txtCompressedAirConsumption.TabIndex = 7;
            this.txtCompressedAirConsumption.Leave += new System.EventHandler(this.txtCompressedAirConsumption_Leave);
            // 
            // txtCompressedAirNominalPressure
            // 
            this.txtCompressedAirNominalPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCompressedAirNominalPressure.Location = new System.Drawing.Point(231, 170);
            this.txtCompressedAirNominalPressure.Margin = new System.Windows.Forms.Padding(0);
            this.txtCompressedAirNominalPressure.Name = "txtCompressedAirNominalPressure";
            this.txtCompressedAirNominalPressure.Size = new System.Drawing.Size(182, 21);
            this.txtCompressedAirNominalPressure.TabIndex = 5;
            // 
            // txtCompressedAirMaxPressure
            // 
            this.txtCompressedAirMaxPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCompressedAirMaxPressure.Location = new System.Drawing.Point(231, 138);
            this.txtCompressedAirMaxPressure.Margin = new System.Windows.Forms.Padding(0);
            this.txtCompressedAirMaxPressure.Name = "txtCompressedAirMaxPressure";
            this.txtCompressedAirMaxPressure.Size = new System.Drawing.Size(182, 21);
            this.txtCompressedAirMaxPressure.TabIndex = 3;
            // 
            // txtCompressedAirMinPressure
            // 
            this.txtCompressedAirMinPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCompressedAirMinPressure.Location = new System.Drawing.Point(231, 106);
            this.txtCompressedAirMinPressure.Margin = new System.Windows.Forms.Padding(0);
            this.txtCompressedAirMinPressure.Name = "txtCompressedAirMinPressure";
            this.txtCompressedAirMinPressure.Size = new System.Drawing.Size(182, 21);
            this.txtCompressedAirMinPressure.TabIndex = 1;
            // 
            // lblDepth
            // 
            this.lblDepth.AutoSize = true;
            this.lblDepth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDepth.Location = new System.Drawing.Point(114, 226);
            this.lblDepth.Name = "lblDepth";
            this.lblDepth.Size = new System.Drawing.Size(46, 15);
            this.lblDepth.TabIndex = 10;
            this.lblDepth.Text = "Depth :";
            // 
            // lblSteamConsumption
            // 
            this.lblSteamConsumption.AutoSize = true;
            this.lblSteamConsumption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSteamConsumption.Location = new System.Drawing.Point(71, 187);
            this.lblSteamConsumption.Name = "lblSteamConsumption";
            this.lblSteamConsumption.Size = new System.Drawing.Size(125, 15);
            this.lblSteamConsumption.TabIndex = 4;
            this.lblSteamConsumption.Text = "Steam Consumption :";
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeight.Location = new System.Drawing.Point(130, 142);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(30, 15);
            this.lblWeight.TabIndex = 4;
            this.lblWeight.Text = "Wt. :";
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWidth.Location = new System.Drawing.Point(116, 198);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(44, 15);
            this.lblWidth.TabIndex = 8;
            this.lblWidth.Text = "Width :";
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHeight.Location = new System.Drawing.Point(111, 114);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(49, 15);
            this.lblHeight.TabIndex = 2;
            this.lblHeight.Text = "Height :";
            // 
            // lblWaterMaxPressure
            // 
            this.lblWaterMaxPressure.AutoSize = true;
            this.lblWaterMaxPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWaterMaxPressure.Location = new System.Drawing.Point(67, 188);
            this.lblWaterMaxPressure.Name = "lblWaterMaxPressure";
            this.lblWaterMaxPressure.Size = new System.Drawing.Size(127, 15);
            this.lblWaterMaxPressure.TabIndex = 4;
            this.lblWaterMaxPressure.Text = "Water Max. Pressure :";
            // 
            // lblWaterFlowRate
            // 
            this.lblWaterFlowRate.AutoSize = true;
            this.lblWaterFlowRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWaterFlowRate.Location = new System.Drawing.Point(91, 156);
            this.lblWaterFlowRate.Name = "lblWaterFlowRate";
            this.lblWaterFlowRate.Size = new System.Drawing.Size(103, 15);
            this.lblWaterFlowRate.TabIndex = 2;
            this.lblWaterFlowRate.Text = "Water Flow Rate :";
            // 
            // lblWaterConnectionSize
            // 
            this.lblWaterConnectionSize.AutoSize = true;
            this.lblWaterConnectionSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWaterConnectionSize.Location = new System.Drawing.Point(57, 125);
            this.lblWaterConnectionSize.Name = "lblWaterConnectionSize";
            this.lblWaterConnectionSize.Size = new System.Drawing.Size(137, 15);
            this.lblWaterConnectionSize.TabIndex = 0;
            this.lblWaterConnectionSize.Text = "Water Connection Size :";
            // 
            // lblNaturalGasConnectionSize
            // 
            this.lblNaturalGasConnectionSize.AutoSize = true;
            this.lblNaturalGasConnectionSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNaturalGasConnectionSize.Location = new System.Drawing.Point(57, 96);
            this.lblNaturalGasConnectionSize.Name = "lblNaturalGasConnectionSize";
            this.lblNaturalGasConnectionSize.Size = new System.Drawing.Size(170, 15);
            this.lblNaturalGasConnectionSize.TabIndex = 0;
            this.lblNaturalGasConnectionSize.Text = "Natural Gas Connection Size :";
            // 
            // lblNaturalGasConsumption
            // 
            this.lblNaturalGasConsumption.AutoSize = true;
            this.lblNaturalGasConsumption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNaturalGasConsumption.Location = new System.Drawing.Point(77, 187);
            this.lblNaturalGasConsumption.Name = "lblNaturalGasConsumption";
            this.lblNaturalGasConsumption.Size = new System.Drawing.Size(154, 15);
            this.lblNaturalGasConsumption.TabIndex = 6;
            this.lblNaturalGasConsumption.Text = "Natural Gas Consumption :";
            // 
            // lblSteamMaxPressure
            // 
            this.lblSteamMaxPressure.AutoSize = true;
            this.lblSteamMaxPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSteamMaxPressure.Location = new System.Drawing.Point(65, 156);
            this.lblSteamMaxPressure.Name = "lblSteamMaxPressure";
            this.lblSteamMaxPressure.Size = new System.Drawing.Size(131, 15);
            this.lblSteamMaxPressure.TabIndex = 2;
            this.lblSteamMaxPressure.Text = "Steam Max. Pressure :";
            // 
            // lblSteamConnectionSize
            // 
            this.lblSteamConnectionSize.AutoSize = true;
            this.lblSteamConnectionSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSteamConnectionSize.Location = new System.Drawing.Point(55, 126);
            this.lblSteamConnectionSize.Name = "lblSteamConnectionSize";
            this.lblSteamConnectionSize.Size = new System.Drawing.Size(141, 15);
            this.lblSteamConnectionSize.TabIndex = 0;
            this.lblSteamConnectionSize.Text = "Steam Connection Size :";
            // 
            // lblNaturalGasMaxInletPressure
            // 
            this.lblNaturalGasMaxInletPressure.AutoSize = true;
            this.lblNaturalGasMaxInletPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNaturalGasMaxInletPressure.Location = new System.Drawing.Point(41, 157);
            this.lblNaturalGasMaxInletPressure.Name = "lblNaturalGasMaxInletPressure";
            this.lblNaturalGasMaxInletPressure.Size = new System.Drawing.Size(186, 15);
            this.lblNaturalGasMaxInletPressure.TabIndex = 4;
            this.lblNaturalGasMaxInletPressure.Text = "Natural Gas Max. Inlet Pressure :";
            // 
            // lblNaturalGasIdealPnletPressure
            // 
            this.lblNaturalGasIdealPnletPressure.AutoSize = true;
            this.lblNaturalGasIdealPnletPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNaturalGasIdealPnletPressure.Location = new System.Drawing.Point(24, 218);
            this.lblNaturalGasIdealPnletPressure.Name = "lblNaturalGasIdealPnletPressure";
            this.lblNaturalGasIdealPnletPressure.Size = new System.Drawing.Size(206, 15);
            this.lblNaturalGasIdealPnletPressure.TabIndex = 8;
            this.lblNaturalGasIdealPnletPressure.Text = "Natural Gas Nominal Inlet Pressure :";
            // 
            // lblNaturalGasMinInletPressure
            // 
            this.lblNaturalGasMinInletPressure.AutoSize = true;
            this.lblNaturalGasMinInletPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNaturalGasMinInletPressure.Location = new System.Drawing.Point(44, 126);
            this.lblNaturalGasMinInletPressure.Name = "lblNaturalGasMinInletPressure";
            this.lblNaturalGasMinInletPressure.Size = new System.Drawing.Size(183, 15);
            this.lblNaturalGasMinInletPressure.TabIndex = 2;
            this.lblNaturalGasMinInletPressure.Text = "Natural Gas Min. Inlet Pressure :";
            // 
            // lblCompressedAirMaxPressure
            // 
            this.lblCompressedAirMaxPressure.AutoSize = true;
            this.lblCompressedAirMaxPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCompressedAirMaxPressure.Location = new System.Drawing.Point(46, 141);
            this.lblCompressedAirMaxPressure.Name = "lblCompressedAirMaxPressure";
            this.lblCompressedAirMaxPressure.Size = new System.Drawing.Size(182, 15);
            this.lblCompressedAirMaxPressure.TabIndex = 2;
            this.lblCompressedAirMaxPressure.Text = "Compressed Air Max. Pressure :";
            // 
            // lblCompressedAirConsumption
            // 
            this.lblCompressedAirConsumption.AutoSize = true;
            this.lblCompressedAirConsumption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCompressedAirConsumption.Location = new System.Drawing.Point(52, 205);
            this.lblCompressedAirConsumption.Name = "lblCompressedAirConsumption";
            this.lblCompressedAirConsumption.Size = new System.Drawing.Size(176, 15);
            this.lblCompressedAirConsumption.TabIndex = 6;
            this.lblCompressedAirConsumption.Text = "Compressed Air Consumption :";
            // 
            // lblCompressedAirNominalPressure
            // 
            this.lblCompressedAirNominalPressure.AutoSize = true;
            this.lblCompressedAirNominalPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCompressedAirNominalPressure.Location = new System.Drawing.Point(26, 173);
            this.lblCompressedAirNominalPressure.Name = "lblCompressedAirNominalPressure";
            this.lblCompressedAirNominalPressure.Size = new System.Drawing.Size(202, 15);
            this.lblCompressedAirNominalPressure.TabIndex = 4;
            this.lblCompressedAirNominalPressure.Text = "Compressed Air Nominal Pressure :";
            // 
            // lblCompressedAirMinPressure
            // 
            this.lblCompressedAirMinPressure.AutoSize = true;
            this.lblCompressedAirMinPressure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCompressedAirMinPressure.Location = new System.Drawing.Point(49, 109);
            this.lblCompressedAirMinPressure.Name = "lblCompressedAirMinPressure";
            this.lblCompressedAirMinPressure.Size = new System.Drawing.Size(179, 15);
            this.lblCompressedAirMinPressure.TabIndex = 0;
            this.lblCompressedAirMinPressure.Text = "Compressed Air Min. Pressure :";
            // 
            // grpEquipmentDetails
            // 
            this.grpEquipmentDetails.Controls.Add(this.tabEquipmentInfo);
            this.grpEquipmentDetails.Location = new System.Drawing.Point(12, 90);
            this.grpEquipmentDetails.Name = "grpEquipmentDetails";
            this.grpEquipmentDetails.Size = new System.Drawing.Size(1023, 411);
            this.grpEquipmentDetails.TabIndex = 1;
            this.grpEquipmentDetails.TabStop = false;
            // 
            // tabEquipmentInfo
            // 
            this.tabEquipmentInfo.Controls.Add(this.tpReferenceDocument);
            this.tabEquipmentInfo.Controls.Add(this.tpGeneral);
            this.tabEquipmentInfo.Controls.Add(this.tpElectrical);
            this.tabEquipmentInfo.Controls.Add(this.tpCompressedAir);
            this.tabEquipmentInfo.Controls.Add(this.tpNaturalGas);
            this.tabEquipmentInfo.Controls.Add(this.tpWater);
            this.tabEquipmentInfo.Controls.Add(this.tpSteam);
            this.tabEquipmentInfo.Controls.Add(this.tpParts);
            this.tabEquipmentInfo.Controls.Add(this.tpTaskSchedule);
            this.tabEquipmentInfo.Controls.Add(this.tpHistory);
            this.tabEquipmentInfo.Controls.Add(this.tpStatistics);
            this.tabEquipmentInfo.Location = new System.Drawing.Point(14, 22);
            this.tabEquipmentInfo.Name = "tabEquipmentInfo";
            this.tabEquipmentInfo.SelectedIndex = 0;
            this.tabEquipmentInfo.Size = new System.Drawing.Size(991, 374);
            this.tabEquipmentInfo.TabIndex = 0;
            // 
            // tpReferenceDocument
            // 
            this.tpReferenceDocument.Controls.Add(this.grpReferenceDocuments);
            this.tpReferenceDocument.Location = new System.Drawing.Point(4, 22);
            this.tpReferenceDocument.Name = "tpReferenceDocument";
            this.tpReferenceDocument.Size = new System.Drawing.Size(983, 348);
            this.tpReferenceDocument.TabIndex = 10;
            this.tpReferenceDocument.Text = "Reference Documents";
            this.tpReferenceDocument.UseVisualStyleBackColor = true;
            // 
            // grpReferenceDocuments
            // 
            this.grpReferenceDocuments.Controls.Add(this.btnRemoveFile);
            this.grpReferenceDocuments.Controls.Add(this.lblDisplayName);
            this.grpReferenceDocuments.Controls.Add(this.txtDisplayName);
            this.grpReferenceDocuments.Controls.Add(this.lblInstructions2);
            this.grpReferenceDocuments.Controls.Add(this.lblInstructions1);
            this.grpReferenceDocuments.Controls.Add(this.lblInstructions);
            this.grpReferenceDocuments.Controls.Add(this.btnSelectFile);
            this.grpReferenceDocuments.Controls.Add(this.btnAddFileToList);
            this.grpReferenceDocuments.Controls.Add(this.txtSelectFile);
            this.grpReferenceDocuments.Controls.Add(this.btnOpenFile);
            this.grpReferenceDocuments.Controls.Add(this.lstFileList);
            this.grpReferenceDocuments.Location = new System.Drawing.Point(17, 8);
            this.grpReferenceDocuments.Name = "grpReferenceDocuments";
            this.grpReferenceDocuments.Size = new System.Drawing.Size(949, 332);
            this.grpReferenceDocuments.TabIndex = 0;
            this.grpReferenceDocuments.TabStop = false;
            // 
            // btnRemoveFile
            // 
            this.btnRemoveFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnRemoveFile.Location = new System.Drawing.Point(16, 286);
            this.btnRemoveFile.Name = "btnRemoveFile";
            this.btnRemoveFile.Size = new System.Drawing.Size(120, 32);
            this.btnRemoveFile.TabIndex = 10;
            this.btnRemoveFile.Text = "&Remove File";
            this.btnRemoveFile.UseVisualStyleBackColor = true;
            this.btnRemoveFile.Click += new System.EventHandler(this.btnRemoveFile_Click);
            // 
            // lblDisplayName
            // 
            this.lblDisplayName.AutoSize = true;
            this.lblDisplayName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDisplayName.Location = new System.Drawing.Point(303, 140);
            this.lblDisplayName.Name = "lblDisplayName";
            this.lblDisplayName.Size = new System.Drawing.Size(90, 15);
            this.lblDisplayName.TabIndex = 6;
            this.lblDisplayName.Text = "Display Name :";
            // 
            // txtDisplayName
            // 
            this.txtDisplayName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDisplayName.Location = new System.Drawing.Point(407, 137);
            this.txtDisplayName.Margin = new System.Windows.Forms.Padding(0);
            this.txtDisplayName.Name = "txtDisplayName";
            this.txtDisplayName.Size = new System.Drawing.Size(270, 21);
            this.txtDisplayName.TabIndex = 7;
            // 
            // lblInstructions2
            // 
            this.lblInstructions2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblInstructions2.Location = new System.Drawing.Point(282, 64);
            this.lblInstructions2.Name = "lblInstructions2";
            this.lblInstructions2.Size = new System.Drawing.Size(645, 22);
            this.lblInstructions2.TabIndex = 3;
            this.lblInstructions2.Text = "To open the selected file either double click on file in the list or click on \"Op" +
                "en File\" button.";
            // 
            // lblInstructions1
            // 
            this.lblInstructions1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblInstructions1.Location = new System.Drawing.Point(282, 44);
            this.lblInstructions1.Name = "lblInstructions1";
            this.lblInstructions1.Size = new System.Drawing.Size(645, 23);
            this.lblInstructions1.TabIndex = 2;
            this.lblInstructions1.Text = "Please click on \"Select File\" button and then click on \"Add File to List\" button." +
                "";
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblInstructions.Location = new System.Drawing.Point(282, 19);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(94, 16);
            this.lblInstructions.TabIndex = 1;
            this.lblInstructions.Text = "Instructions :";
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectFile.Location = new System.Drawing.Point(285, 105);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(108, 23);
            this.btnSelectFile.TabIndex = 4;
            this.btnSelectFile.Text = "Select &File";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnAddFileToList
            // 
            this.btnAddFileToList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddFileToList.Location = new System.Drawing.Point(407, 176);
            this.btnAddFileToList.Name = "btnAddFileToList";
            this.btnAddFileToList.Size = new System.Drawing.Size(165, 58);
            this.btnAddFileToList.TabIndex = 8;
            this.btnAddFileToList.Text = "&Add File to List";
            this.btnAddFileToList.UseVisualStyleBackColor = true;
            this.btnAddFileToList.Click += new System.EventHandler(this.btnAddFileToList_Click);
            // 
            // txtSelectFile
            // 
            this.txtSelectFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSelectFile.Location = new System.Drawing.Point(407, 105);
            this.txtSelectFile.Margin = new System.Windows.Forms.Padding(0);
            this.txtSelectFile.Name = "txtSelectFile";
            this.txtSelectFile.Size = new System.Drawing.Size(520, 21);
            this.txtSelectFile.TabIndex = 5;
            // 
            // btnOpenFile
            // 
            this.btnOpenFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOpenFile.Location = new System.Drawing.Point(141, 286);
            this.btnOpenFile.Name = "btnOpenFile";
            this.btnOpenFile.Size = new System.Drawing.Size(120, 32);
            this.btnOpenFile.TabIndex = 9;
            this.btnOpenFile.Text = "&Open File";
            this.btnOpenFile.UseVisualStyleBackColor = true;
            this.btnOpenFile.Click += new System.EventHandler(this.btnOpenFile_Click);
            // 
            // lstFileList
            // 
            this.lstFileList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lstFileList.FormattingEnabled = true;
            this.lstFileList.ItemHeight = 15;
            this.lstFileList.Location = new System.Drawing.Point(16, 19);
            this.lstFileList.Name = "lstFileList";
            this.lstFileList.Size = new System.Drawing.Size(245, 259);
            this.lstFileList.TabIndex = 0;
            this.lstFileList.SelectedIndexChanged += new System.EventHandler(this.lstFileList_SelectedIndexChanged);
            // 
            // tpGeneral
            // 
            this.tpGeneral.Controls.Add(this.groupBox2);
            this.tpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpGeneral.Name = "tpGeneral";
            this.tpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tpGeneral.Size = new System.Drawing.Size(983, 348);
            this.tpGeneral.TabIndex = 0;
            this.tpGeneral.Text = "General";
            this.tpGeneral.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cboVendorName);
            this.groupBox2.Controls.Add(this.lblVendorName);
            this.groupBox2.Controls.Add(this.cboSubassembly);
            this.groupBox2.Controls.Add(this.lblSubassembly);
            this.groupBox2.Controls.Add(this.txtNotes);
            this.groupBox2.Controls.Add(this.lblNotes);
            this.groupBox2.Controls.Add(this.lblManufacturer);
            this.groupBox2.Controls.Add(this.txtManufacturer);
            this.groupBox2.Controls.Add(this.dtpDateDecommissioned);
            this.groupBox2.Controls.Add(this.lblDateDecommissioned);
            this.groupBox2.Controls.Add(this.dtpDateCommissioned);
            this.groupBox2.Controls.Add(this.lblDateCommissioned);
            this.groupBox2.Controls.Add(this.cboCategory);
            this.groupBox2.Controls.Add(this.lblCategory);
            this.groupBox2.Controls.Add(this.cboType);
            this.groupBox2.Controls.Add(this.lblType);
            this.groupBox2.Controls.Add(this.cboGroup);
            this.groupBox2.Controls.Add(this.lblGroup);
            this.groupBox2.Controls.Add(this.cboDesignation);
            this.groupBox2.Controls.Add(this.lblDesignation);
            this.groupBox2.Controls.Add(this.txtModelNo);
            this.groupBox2.Controls.Add(this.lblModelNo);
            this.groupBox2.Controls.Add(this.txtSerialNo);
            this.groupBox2.Controls.Add(this.lblSerialNo);
            this.groupBox2.Location = new System.Drawing.Point(159, 8);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(664, 332);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // cboVendorName
            // 
            this.cboVendorName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVendorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboVendorName.FormattingEnabled = true;
            this.cboVendorName.Location = new System.Drawing.Point(160, 52);
            this.cboVendorName.Name = "cboVendorName";
            this.cboVendorName.Size = new System.Drawing.Size(182, 23);
            this.cboVendorName.TabIndex = 1;            
            this.cboVendorName.TextChanged += new System.EventHandler(this.cboVendorName_TextChanged);
            // 
            // lblVendorName
            // 
            this.lblVendorName.AutoSize = true;
            this.lblVendorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblVendorName.Location = new System.Drawing.Point(65, 55);
            this.lblVendorName.Name = "lblVendorName";
            this.lblVendorName.Size = new System.Drawing.Size(89, 15);
            this.lblVendorName.TabIndex = 0;
            this.lblVendorName.Text = "Vendor Name :";
            // 
            // cboSubassembly
            // 
            this.cboSubassembly.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboSubassembly.FormattingEnabled = true;
            this.cboSubassembly.Location = new System.Drawing.Point(160, 116);
            this.cboSubassembly.Name = "cboSubassembly";
            this.cboSubassembly.Size = new System.Drawing.Size(182, 23);
            this.cboSubassembly.TabIndex = 9;
            this.cboSubassembly.SelectionChangeCommitted += new System.EventHandler(this.cboSubassembly_SelectionChangeCommitted);
            this.cboSubassembly.TextChanged += new System.EventHandler(this.cboSubassembly_TextChanged);
            // 
            // lblSubassembly
            // 
            this.lblSubassembly.AutoSize = true;
            this.lblSubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSubassembly.Location = new System.Drawing.Point(67, 119);
            this.lblSubassembly.Name = "lblSubassembly";
            this.lblSubassembly.Size = new System.Drawing.Size(87, 15);
            this.lblSubassembly.TabIndex = 8;
            this.lblSubassembly.Text = "Subassembly :";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(160, 244);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(476, 36);
            this.txtNotes.TabIndex = 23;
            this.txtNotes.Leave += new System.EventHandler(this.txtNotes_Leave);
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(109, 247);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 22;
            this.lblNotes.Text = "Notes :";
            // 
            // lblManufacturer
            // 
            this.lblManufacturer.AutoSize = true;
            this.lblManufacturer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManufacturer.Location = new System.Drawing.Point(68, 151);
            this.lblManufacturer.Name = "lblManufacturer";
            this.lblManufacturer.Size = new System.Drawing.Size(86, 15);
            this.lblManufacturer.TabIndex = 12;
            this.lblManufacturer.Text = "Manufacturer :";
            // 
            // txtManufacturer
            // 
            this.txtManufacturer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtManufacturer.Location = new System.Drawing.Point(160, 148);
            this.txtManufacturer.Margin = new System.Windows.Forms.Padding(0);
            this.txtManufacturer.Name = "txtManufacturer";
            this.txtManufacturer.Size = new System.Drawing.Size(182, 21);
            this.txtManufacturer.TabIndex = 13;
            // 
            // dtpDateDecommissioned
            // 
            this.dtpDateDecommissioned.Checked = false;
            this.dtpDateDecommissioned.CustomFormat = "MM/dd/yyyy";
            this.dtpDateDecommissioned.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateDecommissioned.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateDecommissioned.Location = new System.Drawing.Point(454, 210);
            this.dtpDateDecommissioned.Name = "dtpDateDecommissioned";
            this.dtpDateDecommissioned.ShowCheckBox = true;
            this.dtpDateDecommissioned.Size = new System.Drawing.Size(103, 21);
            this.dtpDateDecommissioned.TabIndex = 21;
            // 
            // lblDateDecommissioned
            // 
            this.lblDateDecommissioned.AutoSize = true;
            this.lblDateDecommissioned.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateDecommissioned.Location = new System.Drawing.Point(320, 215);
            this.lblDateDecommissioned.Name = "lblDateDecommissioned";
            this.lblDateDecommissioned.Size = new System.Drawing.Size(128, 15);
            this.lblDateDecommissioned.TabIndex = 20;
            this.lblDateDecommissioned.Text = "Date Decomissioned :";
            // 
            // dtpDateCommissioned
            // 
            this.dtpDateCommissioned.CustomFormat = "MM/dd/yyyy";
            this.dtpDateCommissioned.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateCommissioned.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateCommissioned.Location = new System.Drawing.Point(160, 210);
            this.dtpDateCommissioned.Name = "dtpDateCommissioned";
            this.dtpDateCommissioned.Size = new System.Drawing.Size(92, 21);
            this.dtpDateCommissioned.TabIndex = 19;
            // 
            // lblDateCommissioned
            // 
            this.lblDateCommissioned.AutoSize = true;
            this.lblDateCommissioned.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateCommissioned.Location = new System.Drawing.Point(29, 215);
            this.lblDateCommissioned.Name = "lblDateCommissioned";
            this.lblDateCommissioned.Size = new System.Drawing.Size(125, 15);
            this.lblDateCommissioned.TabIndex = 18;
            this.lblDateCommissioned.Text = "Date Commissioned :";
            // 
            // cboCategory
            // 
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(160, 84);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(182, 23);
            this.cboCategory.TabIndex = 5;
            this.cboCategory.SelectionChangeCommitted += new System.EventHandler(this.cboCategory_SelectionChangeCommitted);
            this.cboCategory.TextChanged += new System.EventHandler(this.cboCategory_TextChanged);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategory.Location = new System.Drawing.Point(93, 87);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(61, 15);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "Category :";
            // 
            // cboType
            // 
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboType.FormattingEnabled = true;
            this.cboType.Location = new System.Drawing.Point(454, 84);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(182, 23);
            this.cboType.TabIndex = 7;
            this.cboType.SelectionChangeCommitted += new System.EventHandler(this.cboType_SelectionChangeCommitted);
            this.cboType.TextChanged += new System.EventHandler(this.cboType_TextChanged);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblType.Location = new System.Drawing.Point(409, 87);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(39, 15);
            this.lblType.TabIndex = 6;
            this.lblType.Text = "Type :";
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Location = new System.Drawing.Point(454, 52);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(182, 23);
            this.cboGroup.TabIndex = 3;
            this.cboGroup.SelectionChangeCommitted += new System.EventHandler(this.cboGroup_SelectionChangeCommitted);
            this.cboGroup.TextChanged += new System.EventHandler(this.cboGroup_TextChanged);
            // 
            // lblGroup
            // 
            this.lblGroup.AutoSize = true;
            this.lblGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblGroup.Location = new System.Drawing.Point(369, 55);
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.Size = new System.Drawing.Size(79, 15);
            this.lblGroup.TabIndex = 2;
            this.lblGroup.Text = "Asset Group :";
            // 
            // cboDesignation
            // 
            this.cboDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDesignation.FormattingEnabled = true;
            this.cboDesignation.Location = new System.Drawing.Point(454, 116);
            this.cboDesignation.Name = "cboDesignation";
            this.cboDesignation.Size = new System.Drawing.Size(182, 23);
            this.cboDesignation.TabIndex = 11;            
            this.cboDesignation.TextChanged += new System.EventHandler(this.cboDesignation_TextChanged);
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDesignation.Location = new System.Drawing.Point(369, 119);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(79, 15);
            this.lblDesignation.TabIndex = 10;
            this.lblDesignation.Text = "Designation :";
            // 
            // txtModelNo
            // 
            this.txtModelNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtModelNo.Location = new System.Drawing.Point(160, 180);
            this.txtModelNo.Margin = new System.Windows.Forms.Padding(0);
            this.txtModelNo.Name = "txtModelNo";
            this.txtModelNo.Size = new System.Drawing.Size(182, 21);
            this.txtModelNo.TabIndex = 15;
            this.txtModelNo.TextChanged += new System.EventHandler(this.txtModelNo_TextChanged);
            // 
            // lblModelNo
            // 
            this.lblModelNo.AutoSize = true;
            this.lblModelNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblModelNo.Location = new System.Drawing.Point(84, 183);
            this.lblModelNo.Name = "lblModelNo";
            this.lblModelNo.Size = new System.Drawing.Size(70, 15);
            this.lblModelNo.TabIndex = 14;
            this.lblModelNo.Text = "Model No. :";
            // 
            // txtSerialNo
            // 
            this.txtSerialNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSerialNo.Location = new System.Drawing.Point(454, 180);
            this.txtSerialNo.Margin = new System.Windows.Forms.Padding(0);
            this.txtSerialNo.Name = "txtSerialNo";
            this.txtSerialNo.Size = new System.Drawing.Size(182, 21);
            this.txtSerialNo.TabIndex = 17;
            this.txtSerialNo.TextChanged += new System.EventHandler(this.txtSerialNo_TextChanged);
            // 
            // lblSerialNo
            // 
            this.lblSerialNo.AutoSize = true;
            this.lblSerialNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSerialNo.Location = new System.Drawing.Point(381, 183);
            this.lblSerialNo.Name = "lblSerialNo";
            this.lblSerialNo.Size = new System.Drawing.Size(67, 15);
            this.lblSerialNo.TabIndex = 16;
            this.lblSerialNo.Text = "Serial No. :";
            // 
            // tpElectrical
            // 
            this.tpElectrical.Controls.Add(this.groupBox3);
            this.tpElectrical.Location = new System.Drawing.Point(4, 22);
            this.tpElectrical.Name = "tpElectrical";
            this.tpElectrical.Padding = new System.Windows.Forms.Padding(3);
            this.tpElectrical.Size = new System.Drawing.Size(983, 348);
            this.tpElectrical.TabIndex = 1;
            this.tpElectrical.Text = "Electrical";
            this.tpElectrical.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cboCircuitBreakerNo);
            this.groupBox3.Controls.Add(this.lblCircuitBreakerNo);
            this.groupBox3.Controls.Add(this.cboBreakerPanel);
            this.groupBox3.Controls.Add(this.lblBreakerPanel);
            this.groupBox3.Controls.Add(this.txtElectricityType);
            this.groupBox3.Controls.Add(this.lblElectricityType);
            this.groupBox3.Controls.Add(this.txtMaxCurrentDraw);
            this.groupBox3.Controls.Add(this.lblMaxCurrentDraw);
            this.groupBox3.Controls.Add(this.txtFuseSize);
            this.groupBox3.Controls.Add(this.lblCircuitBreakerSize);
            this.groupBox3.Controls.Add(this.lblFuseSize);
            this.groupBox3.Controls.Add(this.txtCircuitBreakerSize);
            this.groupBox3.Location = new System.Drawing.Point(272, 8);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(488, 332);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            // 
            // cboCircuitBreakerNo
            // 
            this.cboCircuitBreakerNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCircuitBreakerNo.FormattingEnabled = true;
            this.cboCircuitBreakerNo.Location = new System.Drawing.Point(191, 229);
            this.cboCircuitBreakerNo.Name = "cboCircuitBreakerNo";
            this.cboCircuitBreakerNo.Size = new System.Drawing.Size(182, 23);
            this.cboCircuitBreakerNo.TabIndex = 11;
            this.cboCircuitBreakerNo.Leave += new System.EventHandler(this.cboCircuitBreakerNo_Leave);
            // 
            // lblCircuitBreakerNo
            // 
            this.lblCircuitBreakerNo.AutoSize = true;
            this.lblCircuitBreakerNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCircuitBreakerNo.Location = new System.Drawing.Point(73, 232);
            this.lblCircuitBreakerNo.Name = "lblCircuitBreakerNo";
            this.lblCircuitBreakerNo.Size = new System.Drawing.Size(112, 15);
            this.lblCircuitBreakerNo.TabIndex = 10;
            this.lblCircuitBreakerNo.Text = "Circuit Breaker No :";
            // 
            // cboBreakerPanel
            // 
            this.cboBreakerPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboBreakerPanel.FormattingEnabled = true;
            this.cboBreakerPanel.Location = new System.Drawing.Point(191, 197);
            this.cboBreakerPanel.Name = "cboBreakerPanel";
            this.cboBreakerPanel.Size = new System.Drawing.Size(182, 23);
            this.cboBreakerPanel.TabIndex = 9;
            // 
            // lblBreakerPanel
            // 
            this.lblBreakerPanel.AutoSize = true;
            this.lblBreakerPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBreakerPanel.Location = new System.Drawing.Point(94, 200);
            this.lblBreakerPanel.Name = "lblBreakerPanel";
            this.lblBreakerPanel.Size = new System.Drawing.Size(91, 15);
            this.lblBreakerPanel.TabIndex = 8;
            this.lblBreakerPanel.Text = "Breaker Panel :";
            // 
            // txtElectricityType
            // 
            this.txtElectricityType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtElectricityType.Location = new System.Drawing.Point(191, 77);
            this.txtElectricityType.Margin = new System.Windows.Forms.Padding(0);
            this.txtElectricityType.Name = "txtElectricityType";
            this.txtElectricityType.Size = new System.Drawing.Size(182, 21);
            this.txtElectricityType.TabIndex = 1;
            // 
            // lblElectricityType
            // 
            this.lblElectricityType.AutoSize = true;
            this.lblElectricityType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblElectricityType.Location = new System.Drawing.Point(92, 80);
            this.lblElectricityType.Name = "lblElectricityType";
            this.lblElectricityType.Size = new System.Drawing.Size(93, 15);
            this.lblElectricityType.TabIndex = 0;
            this.lblElectricityType.Text = "Electricity Type :";
            // 
            // txtMaxCurrentDraw
            // 
            this.txtMaxCurrentDraw.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMaxCurrentDraw.Location = new System.Drawing.Point(191, 107);
            this.txtMaxCurrentDraw.Margin = new System.Windows.Forms.Padding(0);
            this.txtMaxCurrentDraw.Name = "txtMaxCurrentDraw";
            this.txtMaxCurrentDraw.Size = new System.Drawing.Size(182, 21);
            this.txtMaxCurrentDraw.TabIndex = 3;
            // 
            // lblMaxCurrentDraw
            // 
            this.lblMaxCurrentDraw.AutoSize = true;
            this.lblMaxCurrentDraw.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaxCurrentDraw.Location = new System.Drawing.Point(73, 110);
            this.lblMaxCurrentDraw.Name = "lblMaxCurrentDraw";
            this.lblMaxCurrentDraw.Size = new System.Drawing.Size(112, 15);
            this.lblMaxCurrentDraw.TabIndex = 2;
            this.lblMaxCurrentDraw.Text = "Max Current Draw :";
            // 
            // txtFuseSize
            // 
            this.txtFuseSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtFuseSize.Location = new System.Drawing.Point(191, 137);
            this.txtFuseSize.Margin = new System.Windows.Forms.Padding(0);
            this.txtFuseSize.Name = "txtFuseSize";
            this.txtFuseSize.Size = new System.Drawing.Size(182, 21);
            this.txtFuseSize.TabIndex = 5;
            // 
            // lblCircuitBreakerSize
            // 
            this.lblCircuitBreakerSize.AutoSize = true;
            this.lblCircuitBreakerSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCircuitBreakerSize.Location = new System.Drawing.Point(65, 170);
            this.lblCircuitBreakerSize.Name = "lblCircuitBreakerSize";
            this.lblCircuitBreakerSize.Size = new System.Drawing.Size(120, 15);
            this.lblCircuitBreakerSize.TabIndex = 6;
            this.lblCircuitBreakerSize.Text = "Circuit Breaker Size :";
            // 
            // lblFuseSize
            // 
            this.lblFuseSize.AutoSize = true;
            this.lblFuseSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFuseSize.Location = new System.Drawing.Point(118, 140);
            this.lblFuseSize.Name = "lblFuseSize";
            this.lblFuseSize.Size = new System.Drawing.Size(67, 15);
            this.lblFuseSize.TabIndex = 4;
            this.lblFuseSize.Text = "Fuse Size :";
            // 
            // txtCircuitBreakerSize
            // 
            this.txtCircuitBreakerSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCircuitBreakerSize.Location = new System.Drawing.Point(191, 167);
            this.txtCircuitBreakerSize.Margin = new System.Windows.Forms.Padding(0);
            this.txtCircuitBreakerSize.Name = "txtCircuitBreakerSize";
            this.txtCircuitBreakerSize.Size = new System.Drawing.Size(182, 21);
            this.txtCircuitBreakerSize.TabIndex = 7;
            // 
            // tpCompressedAir
            // 
            this.tpCompressedAir.Controls.Add(this.groupBox4);
            this.tpCompressedAir.Location = new System.Drawing.Point(4, 22);
            this.tpCompressedAir.Name = "tpCompressedAir";
            this.tpCompressedAir.Size = new System.Drawing.Size(983, 348);
            this.tpCompressedAir.TabIndex = 2;
            this.tpCompressedAir.Text = "Compressed Air";
            this.tpCompressedAir.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtCompressedAirMinPressure);
            this.groupBox4.Controls.Add(this.lblCompressedAirMinPressure);
            this.groupBox4.Controls.Add(this.txtCompressedAirMaxPressure);
            this.groupBox4.Controls.Add(this.lblCompressedAirMaxPressure);
            this.groupBox4.Controls.Add(this.txtCompressedAirNominalPressure);
            this.groupBox4.Controls.Add(this.lblCompressedAirNominalPressure);
            this.groupBox4.Controls.Add(this.txtCompressedAirConsumption);
            this.groupBox4.Controls.Add(this.lblCompressedAirConsumption);
            this.groupBox4.Location = new System.Drawing.Point(272, 8);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(488, 332);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            // 
            // tpNaturalGas
            // 
            this.tpNaturalGas.Controls.Add(this.groupBox5);
            this.tpNaturalGas.Location = new System.Drawing.Point(4, 22);
            this.tpNaturalGas.Name = "tpNaturalGas";
            this.tpNaturalGas.Size = new System.Drawing.Size(983, 348);
            this.tpNaturalGas.TabIndex = 3;
            this.tpNaturalGas.Text = "Natural Gas";
            this.tpNaturalGas.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtNaturalGasConnectionSize);
            this.groupBox5.Controls.Add(this.lblNaturalGasConnectionSize);
            this.groupBox5.Controls.Add(this.txtNaturalGasMinInletPressure);
            this.groupBox5.Controls.Add(this.lblNaturalGasMinInletPressure);
            this.groupBox5.Controls.Add(this.txtNaturalGasMaxInletPressure);
            this.groupBox5.Controls.Add(this.lblNaturalGasMaxInletPressure);
            this.groupBox5.Controls.Add(this.txtNaturalGasConsumption);
            this.groupBox5.Controls.Add(this.lblNaturalGasConsumption);
            this.groupBox5.Controls.Add(this.txtNaturalGasIdealPnletPressure);
            this.groupBox5.Controls.Add(this.lblNaturalGasIdealPnletPressure);
            this.groupBox5.Location = new System.Drawing.Point(272, 8);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(488, 332);
            this.groupBox5.TabIndex = 0;
            this.groupBox5.TabStop = false;
            // 
            // tpWater
            // 
            this.tpWater.Controls.Add(this.groupBox6);
            this.tpWater.Location = new System.Drawing.Point(4, 22);
            this.tpWater.Name = "tpWater";
            this.tpWater.Size = new System.Drawing.Size(983, 348);
            this.tpWater.TabIndex = 4;
            this.tpWater.Text = "Water";
            this.tpWater.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.txtWaterConnectionSize);
            this.groupBox6.Controls.Add(this.lblWaterConnectionSize);
            this.groupBox6.Controls.Add(this.txtWaterFlowRate);
            this.groupBox6.Controls.Add(this.lblWaterFlowRate);
            this.groupBox6.Controls.Add(this.txtWaterMaxPressure);
            this.groupBox6.Controls.Add(this.lblWaterMaxPressure);
            this.groupBox6.Location = new System.Drawing.Point(272, 8);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(488, 332);
            this.groupBox6.TabIndex = 0;
            this.groupBox6.TabStop = false;
            // 
            // tpSteam
            // 
            this.tpSteam.Controls.Add(this.groupBox7);
            this.tpSteam.Location = new System.Drawing.Point(4, 22);
            this.tpSteam.Name = "tpSteam";
            this.tpSteam.Size = new System.Drawing.Size(983, 348);
            this.tpSteam.TabIndex = 5;
            this.tpSteam.Text = "Steam";
            this.tpSteam.UseVisualStyleBackColor = true;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.txtSteamConnectionSize);
            this.groupBox7.Controls.Add(this.lblSteamConnectionSize);
            this.groupBox7.Controls.Add(this.lblSteamMaxPressure);
            this.groupBox7.Controls.Add(this.txtSteamMaxPressure);
            this.groupBox7.Controls.Add(this.txtSteamConsumption);
            this.groupBox7.Controls.Add(this.lblSteamConsumption);
            this.groupBox7.Location = new System.Drawing.Point(272, 8);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(488, 332);
            this.groupBox7.TabIndex = 0;
            this.groupBox7.TabStop = false;
            // 
            // tpParts
            // 
            this.tpParts.Controls.Add(this.groupBox8);
            this.tpParts.Location = new System.Drawing.Point(4, 22);
            this.tpParts.Name = "tpParts";
            this.tpParts.Size = new System.Drawing.Size(983, 348);
            this.tpParts.TabIndex = 6;
            this.tpParts.Text = "Parts";
            this.tpParts.UseVisualStyleBackColor = true;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.txtDrainQty);
            this.groupBox8.Controls.Add(this.txtDrainSize);
            this.groupBox8.Controls.Add(this.txtDepth);
            this.groupBox8.Controls.Add(this.lblHeight);
            this.groupBox8.Controls.Add(this.txtWidth);
            this.groupBox8.Controls.Add(this.lblWidth);
            this.groupBox8.Controls.Add(this.txtWeight);
            this.groupBox8.Controls.Add(this.lblWeight);
            this.groupBox8.Controls.Add(this.txtHeight);
            this.groupBox8.Controls.Add(this.lblDepth);
            this.groupBox8.Controls.Add(this.lblDrainSize);
            this.groupBox8.Controls.Add(this.lblDrainQty);
            this.groupBox8.Location = new System.Drawing.Point(272, 8);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(488, 332);
            this.groupBox8.TabIndex = 0;
            this.groupBox8.TabStop = false;
            // 
            // tpTaskSchedule
            // 
            this.tpTaskSchedule.Location = new System.Drawing.Point(4, 22);
            this.tpTaskSchedule.Name = "tpTaskSchedule";
            this.tpTaskSchedule.Size = new System.Drawing.Size(983, 348);
            this.tpTaskSchedule.TabIndex = 7;
            this.tpTaskSchedule.Text = "Task Schedule";
            this.tpTaskSchedule.UseVisualStyleBackColor = true;
            // 
            // tpHistory
            // 
            this.tpHistory.Location = new System.Drawing.Point(4, 22);
            this.tpHistory.Name = "tpHistory";
            this.tpHistory.Size = new System.Drawing.Size(983, 348);
            this.tpHistory.TabIndex = 8;
            this.tpHistory.Text = "History";
            this.tpHistory.UseVisualStyleBackColor = true;
            // 
            // tpStatistics
            // 
            this.tpStatistics.Location = new System.Drawing.Point(4, 22);
            this.tpStatistics.Name = "tpStatistics";
            this.tpStatistics.Size = new System.Drawing.Size(983, 348);
            this.tpStatistics.TabIndex = 9;
            this.tpStatistics.Text = "Statistics";
            this.tpStatistics.UseVisualStyleBackColor = true;
            // 
            // grpAsset
            // 
            this.grpAsset.Controls.Add(this.lblVendorInfoValue);
            this.grpAsset.Controls.Add(this.lblVendorInfo);
            this.grpAsset.Controls.Add(this.lblSubassemblyInfoValue);
            this.grpAsset.Controls.Add(this.lblSubassemblyInfo);
            this.grpAsset.Controls.Add(this.lblSerialNoInfoValue);
            this.grpAsset.Controls.Add(this.lblSerialNoInfo);
            this.grpAsset.Controls.Add(this.lblModelInfoValue);
            this.grpAsset.Controls.Add(this.lblModelInfo);
            this.grpAsset.Controls.Add(this.lblDesignationInfoValue);
            this.grpAsset.Controls.Add(this.lblDesignationInfo);
            this.grpAsset.Controls.Add(this.lblTypeInfoValue);
            this.grpAsset.Controls.Add(this.lblTypeInfo);
            this.grpAsset.Controls.Add(this.lblCategoryInfoValue);
            this.grpAsset.Controls.Add(this.lblCategoryInfo);
            this.grpAsset.Controls.Add(this.lblAssetGroupInfoValue);
            this.grpAsset.Controls.Add(this.lblAssetGroupInfo);
            this.grpAsset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAsset.Location = new System.Drawing.Point(12, 6);
            this.grpAsset.Name = "grpAsset";
            this.grpAsset.Size = new System.Drawing.Size(1023, 78);
            this.grpAsset.TabIndex = 0;
            this.grpAsset.TabStop = false;
            this.grpAsset.Text = "Asset";
            // 
            // lblVendorInfoValue
            // 
            this.lblVendorInfoValue.AutoSize = true;
            this.lblVendorInfoValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblVendorInfoValue.Location = new System.Drawing.Point(112, 25);
            this.lblVendorInfoValue.Name = "lblVendorInfoValue";
            this.lblVendorInfoValue.Size = new System.Drawing.Size(21, 15);
            this.lblVendorInfoValue.TabIndex = 15;
            this.lblVendorInfoValue.Text = "<>";
            // 
            // lblVendorInfo
            // 
            this.lblVendorInfo.AutoSize = true;
            this.lblVendorInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblVendorInfo.Location = new System.Drawing.Point(53, 25);
            this.lblVendorInfo.Name = "lblVendorInfo";
            this.lblVendorInfo.Size = new System.Drawing.Size(52, 15);
            this.lblVendorInfo.TabIndex = 14;
            this.lblVendorInfo.Text = "Vendor :";
            // 
            // lblSubassemblyInfoValue
            // 
            this.lblSubassemblyInfoValue.AutoSize = true;
            this.lblSubassemblyInfoValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSubassemblyInfoValue.Location = new System.Drawing.Point(112, 49);
            this.lblSubassemblyInfoValue.Name = "lblSubassemblyInfoValue";
            this.lblSubassemblyInfoValue.Size = new System.Drawing.Size(21, 15);
            this.lblSubassemblyInfoValue.TabIndex = 13;
            this.lblSubassemblyInfoValue.Text = "<>";
            // 
            // lblSubassemblyInfo
            // 
            this.lblSubassemblyInfo.AutoSize = true;
            this.lblSubassemblyInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSubassemblyInfo.Location = new System.Drawing.Point(18, 49);
            this.lblSubassemblyInfo.Name = "lblSubassemblyInfo";
            this.lblSubassemblyInfo.Size = new System.Drawing.Size(87, 15);
            this.lblSubassemblyInfo.TabIndex = 12;
            this.lblSubassemblyInfo.Text = "Subassembly :";
            // 
            // lblSerialNoInfoValue
            // 
            this.lblSerialNoInfoValue.AutoSize = true;
            this.lblSerialNoInfoValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSerialNoInfoValue.Location = new System.Drawing.Point(850, 49);
            this.lblSerialNoInfoValue.Name = "lblSerialNoInfoValue";
            this.lblSerialNoInfoValue.Size = new System.Drawing.Size(21, 15);
            this.lblSerialNoInfoValue.TabIndex = 11;
            this.lblSerialNoInfoValue.Text = "<>";
            // 
            // lblSerialNoInfo
            // 
            this.lblSerialNoInfo.AutoSize = true;
            this.lblSerialNoInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSerialNoInfo.Location = new System.Drawing.Point(779, 49);
            this.lblSerialNoInfo.Name = "lblSerialNoInfo";
            this.lblSerialNoInfo.Size = new System.Drawing.Size(64, 15);
            this.lblSerialNoInfo.TabIndex = 10;
            this.lblSerialNoInfo.Text = "Serial No :";
            // 
            // lblModelInfoValue
            // 
            this.lblModelInfoValue.AutoSize = true;
            this.lblModelInfoValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblModelInfoValue.Location = new System.Drawing.Point(615, 49);
            this.lblModelInfoValue.Name = "lblModelInfoValue";
            this.lblModelInfoValue.Size = new System.Drawing.Size(21, 15);
            this.lblModelInfoValue.TabIndex = 9;
            this.lblModelInfoValue.Text = "<>";
            // 
            // lblModelInfo
            // 
            this.lblModelInfo.AutoSize = true;
            this.lblModelInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblModelInfo.Location = new System.Drawing.Point(561, 49);
            this.lblModelInfo.Name = "lblModelInfo";
            this.lblModelInfo.Size = new System.Drawing.Size(48, 15);
            this.lblModelInfo.TabIndex = 8;
            this.lblModelInfo.Text = "Model :";
            // 
            // lblDesignationInfoValue
            // 
            this.lblDesignationInfoValue.AutoSize = true;
            this.lblDesignationInfoValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDesignationInfoValue.Location = new System.Drawing.Point(368, 49);
            this.lblDesignationInfoValue.Name = "lblDesignationInfoValue";
            this.lblDesignationInfoValue.Size = new System.Drawing.Size(21, 15);
            this.lblDesignationInfoValue.TabIndex = 7;
            this.lblDesignationInfoValue.Text = "<>";
            // 
            // lblDesignationInfo
            // 
            this.lblDesignationInfo.AutoSize = true;
            this.lblDesignationInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDesignationInfo.Location = new System.Drawing.Point(284, 49);
            this.lblDesignationInfo.Name = "lblDesignationInfo";
            this.lblDesignationInfo.Size = new System.Drawing.Size(79, 15);
            this.lblDesignationInfo.TabIndex = 6;
            this.lblDesignationInfo.Text = "Designation :";
            // 
            // lblTypeInfoValue
            // 
            this.lblTypeInfoValue.AutoSize = true;
            this.lblTypeInfoValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTypeInfoValue.Location = new System.Drawing.Point(850, 25);
            this.lblTypeInfoValue.Name = "lblTypeInfoValue";
            this.lblTypeInfoValue.Size = new System.Drawing.Size(21, 15);
            this.lblTypeInfoValue.TabIndex = 5;
            this.lblTypeInfoValue.Text = "<>";
            // 
            // lblTypeInfo
            // 
            this.lblTypeInfo.AutoSize = true;
            this.lblTypeInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTypeInfo.Location = new System.Drawing.Point(804, 25);
            this.lblTypeInfo.Name = "lblTypeInfo";
            this.lblTypeInfo.Size = new System.Drawing.Size(39, 15);
            this.lblTypeInfo.TabIndex = 4;
            this.lblTypeInfo.Text = "Type :";
            // 
            // lblCategoryInfoValue
            // 
            this.lblCategoryInfoValue.AutoSize = true;
            this.lblCategoryInfoValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategoryInfoValue.Location = new System.Drawing.Point(615, 25);
            this.lblCategoryInfoValue.Name = "lblCategoryInfoValue";
            this.lblCategoryInfoValue.Size = new System.Drawing.Size(21, 15);
            this.lblCategoryInfoValue.TabIndex = 3;
            this.lblCategoryInfoValue.Text = "<>";
            // 
            // lblCategoryInfo
            // 
            this.lblCategoryInfo.AutoSize = true;
            this.lblCategoryInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategoryInfo.Location = new System.Drawing.Point(548, 25);
            this.lblCategoryInfo.Name = "lblCategoryInfo";
            this.lblCategoryInfo.Size = new System.Drawing.Size(61, 15);
            this.lblCategoryInfo.TabIndex = 2;
            this.lblCategoryInfo.Text = "Category :";
            // 
            // lblAssetGroupInfoValue
            // 
            this.lblAssetGroupInfoValue.AutoSize = true;
            this.lblAssetGroupInfoValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAssetGroupInfoValue.Location = new System.Drawing.Point(368, 25);
            this.lblAssetGroupInfoValue.Name = "lblAssetGroupInfoValue";
            this.lblAssetGroupInfoValue.Size = new System.Drawing.Size(21, 15);
            this.lblAssetGroupInfoValue.TabIndex = 1;
            this.lblAssetGroupInfoValue.Text = "<>";
            // 
            // lblAssetGroupInfo
            // 
            this.lblAssetGroupInfo.AutoSize = true;
            this.lblAssetGroupInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAssetGroupInfo.Location = new System.Drawing.Point(284, 25);
            this.lblAssetGroupInfo.Name = "lblAssetGroupInfo";
            this.lblAssetGroupInfo.Size = new System.Drawing.Size(79, 15);
            this.lblAssetGroupInfo.TabIndex = 0;
            this.lblAssetGroupInfo.Text = "Asset Group :";
            // 
            // EquipmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1047, 574);
            this.Controls.Add(this.grpAsset);
            this.Controls.Add(this.grpEquipmentDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EquipmentForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Asset";
            this.Load += new System.EventHandler(this.EquipmentForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EquipmentForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpEquipmentDetails.ResumeLayout(false);
            this.tabEquipmentInfo.ResumeLayout(false);
            this.tpReferenceDocument.ResumeLayout(false);
            this.grpReferenceDocuments.ResumeLayout(false);
            this.grpReferenceDocuments.PerformLayout();
            this.tpGeneral.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tpElectrical.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tpCompressedAir.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.tpNaturalGas.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.tpWater.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.tpSteam.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.tpParts.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.grpAsset.ResumeLayout(false);
            this.grpAsset.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblDepth;
        private CustomControls.CustomLabel lblSteamConsumption;
        private CustomControls.CustomLabel lblWeight;
        private CustomControls.CustomLabel lblWidth;
        private CustomControls.CustomLabel lblHeight;
        private CustomControls.CustomLabel lblWaterMaxPressure;
        private CustomControls.CustomLabel lblWaterFlowRate;
        private CustomControls.CustomLabel lblWaterConnectionSize;
        private CustomControls.CustomLabel lblNaturalGasConnectionSize;
        private CustomControls.CustomLabel lblNaturalGasConsumption;
        private CustomControls.CustomLabel lblSteamMaxPressure;
        private CustomControls.CustomLabel lblSteamConnectionSize;
        private CustomControls.CustomLabel lblNaturalGasMaxInletPressure;
        private CustomControls.CustomLabel lblNaturalGasIdealPnletPressure;
        private CustomControls.CustomLabel lblNaturalGasMinInletPressure;
        private CustomControls.CustomLabel lblCompressedAirMaxPressure;
        private CustomControls.CustomLabel lblCompressedAirConsumption;
        private CustomControls.CustomLabel lblCompressedAirNominalPressure;
        private CustomControls.CustomLabel lblCompressedAirMinPressure;
        private CustomControls.CustomTextbox txtWaterMaxPressure;
        private CustomControls.CustomTextbox txtSteamConsumption;
        private CustomControls.CustomTextbox txtSteamConnectionSize;
        private CustomControls.CustomTextbox txtNaturalGasIdealPnletPressure;
        private CustomControls.CustomTextbox txtNaturalGasMinInletPressure;
        private CustomControls.CustomTextbox txtWaterFlowRate;
        private CustomControls.CustomTextbox txtWaterConnectionSize;
        private CustomControls.CustomTextbox txtSteamMaxPressure;
        private CustomControls.CustomTextbox txtNaturalGasConsumption;
        private CustomControls.CustomTextbox txtNaturalGasMaxInletPressure;
        private CustomControls.CustomTextbox txtNaturalGasConnectionSize;
        private CustomControls.CustomTextbox txtCompressedAirConsumption;
        private CustomControls.CustomTextbox txtCompressedAirNominalPressure;
        private CustomControls.CustomTextbox txtCompressedAirMaxPressure;
        private CustomControls.CustomTextbox txtCompressedAirMinPressure;
        private CustomControls.CustomTextbox txtDrainSize;
        private CustomControls.CustomLabel lblDrainQty;
        private CustomControls.CustomLabel lblDrainSize;
        private CustomControls.CustomNumericTextBox txtDrainQty;
        private CustomControls.CustomNumericTextBox txtDepth;
        private CustomControls.CustomNumericTextBox txtWidth;
        private CustomControls.CustomNumericTextBox txtWeight;
        private CustomControls.CustomNumericTextBox txtHeight;
        private System.Windows.Forms.GroupBox grpEquipmentDetails;
        private System.Windows.Forms.TabControl tabEquipmentInfo;
        private System.Windows.Forms.TabPage tpGeneral;
        private System.Windows.Forms.TabPage tpElectrical;
        private System.Windows.Forms.TabPage tpCompressedAir;
        private System.Windows.Forms.TabPage tpNaturalGas;
        private System.Windows.Forms.TabPage tpWater;
        private System.Windows.Forms.TabPage tpSteam;
        private System.Windows.Forms.TabPage tpParts;
        private System.Windows.Forms.TabPage tpTaskSchedule;
        private System.Windows.Forms.TabPage tpHistory;
        private System.Windows.Forms.TabPage tpStatistics;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomLabel lblManufacturer;
        private CustomControls.CustomTextbox txtManufacturer;
        private CustomControls.CustomDateTimePicker dtpDateDecommissioned;
        private CustomControls.CustomLabel lblDateDecommissioned;
        private CustomControls.CustomDateTimePicker dtpDateCommissioned;
        private CustomControls.CustomLabel lblDateCommissioned;
        private CustomControls.CustomComboBox cboCategory;
        private CustomControls.CustomLabel lblCategory;
        private CustomControls.CustomComboBox cboType;
        private CustomControls.CustomLabel lblType;
        private CustomControls.CustomComboBox cboGroup;
        private CustomControls.CustomLabel lblGroup;
        private CustomControls.CustomComboBox cboDesignation;
        private CustomControls.CustomLabel lblDesignation;
        private CustomControls.CustomTextbox txtModelNo;
        private CustomControls.CustomLabel lblModelNo;
        private CustomControls.CustomTextbox txtSerialNo;
        private CustomControls.CustomLabel lblSerialNo;
        private System.Windows.Forms.GroupBox groupBox3;
        private CustomControls.CustomTextbox txtElectricityType;
        private CustomControls.CustomLabel lblElectricityType;
        private CustomControls.CustomTextbox txtMaxCurrentDraw;
        private CustomControls.CustomLabel lblMaxCurrentDraw;
        private CustomControls.CustomTextbox txtFuseSize;
        private CustomControls.CustomLabel lblCircuitBreakerSize;
        private CustomControls.CustomLabel lblFuseSize;
        private CustomControls.CustomTextbox txtCircuitBreakerSize;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.GroupBox groupBox8;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel lblNotes;
        private System.Windows.Forms.TabPage tpReferenceDocument;
        private System.Windows.Forms.GroupBox grpReferenceDocuments;
        private CustomControls.CustomListBox lstFileList;
        private CustomControls.CustomButton btnOpenFile;
        private CustomControls.CustomLabel lblDisplayName;
        private CustomControls.CustomTextbox txtDisplayName;
        private CustomControls.CustomLabel lblInstructions2;
        private CustomControls.CustomLabel lblInstructions1;
        private CustomControls.CustomLabel lblInstructions;
        private CustomControls.CustomButton btnSelectFile;
        private CustomControls.CustomButton btnAddFileToList;
        private CustomControls.CustomTextbox txtSelectFile;
        private CustomControls.CustomButton btnRemoveFile;
        private CustomControls.CustomComboBox cboCircuitBreakerNo;
        private CustomControls.CustomLabel lblCircuitBreakerNo;
        private CustomControls.CustomComboBox cboBreakerPanel;
        private CustomControls.CustomLabel lblBreakerPanel;
        private System.Windows.Forms.GroupBox grpAsset;
        private CustomControls.CustomLabel lblSerialNoInfoValue;
        private CustomControls.CustomLabel lblSerialNoInfo;
        private CustomControls.CustomLabel lblModelInfoValue;
        private CustomControls.CustomLabel lblModelInfo;
        private CustomControls.CustomLabel lblDesignationInfoValue;
        private CustomControls.CustomLabel lblDesignationInfo;
        private CustomControls.CustomLabel lblTypeInfoValue;
        private CustomControls.CustomLabel lblTypeInfo;
        private CustomControls.CustomLabel lblCategoryInfoValue;
        private CustomControls.CustomLabel lblCategoryInfo;
        private CustomControls.CustomLabel lblAssetGroupInfoValue;
        private CustomControls.CustomLabel lblAssetGroupInfo;
        private CustomControls.CustomComboBox cboSubassembly;
        private CustomControls.CustomLabel lblSubassembly;
        private CustomControls.CustomLabel lblSubassemblyInfoValue;
        private CustomControls.CustomLabel lblSubassemblyInfo;
        private CustomControls.CustomComboBox cboVendorName;
        private CustomControls.CustomLabel lblVendorName;
        private CustomControls.CustomLabel lblVendorInfoValue;
        private CustomControls.CustomLabel lblVendorInfo;
    }
}