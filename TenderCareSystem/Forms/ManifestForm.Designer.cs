namespace TenderCareSystem.Forms
{
    partial class ManifestForm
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
            this.grpManifestDetails = new System.Windows.Forms.GroupBox();
            this.btnPrintCCT = new CustomControls.CustomButton(this.components);
            this.btnVoidDM = new CustomControls.CustomButton(this.components);
            this.btnViewCart = new CustomControls.CustomButton(this.components);
            this.lblSpaNumber = new CustomControls.CustomLabel(this.components);
            this.lblFAndBNumber = new CustomControls.CustomLabel(this.components);
            this.lblRoomsNumber = new CustomControls.CustomLabel(this.components);
            this.lblSpa = new CustomControls.CustomLabel(this.components);
            this.lblFAndB = new CustomControls.CustomLabel(this.components);
            this.lblRooms = new CustomControls.CustomLabel(this.components);
            this.lblLoaded = new CustomControls.CustomLabel(this.components);
            this.lblTotalNetWtNumber = new CustomControls.CustomLabel(this.components);
            this.lblTotalNetWt = new CustomControls.CustomLabel(this.components);
            this.lblTotalNumber = new CustomControls.CustomLabel(this.components);
            this.lblTotal = new CustomControls.CustomLabel(this.components);
            this.lblEmptyNumber = new CustomControls.CustomLabel(this.components);
            this.lblEmpty = new CustomControls.CustomLabel(this.components);
            this.lblTotalLoadedNumber = new CustomControls.CustomLabel(this.components);
            this.dgvManifestedCarts = new CustomControls.CustomDataGridView(this.components);
            this.chkChecked = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblTotalLoaded = new CustomControls.CustomLabel(this.components);
            this.lblMessage = new CustomControls.CustomLabel(this.components);
            this.btnRefresh = new CustomControls.CustomButton(this.components);
            this.btnPrint = new CustomControls.CustomButton(this.components);
            this.grpManifest = new System.Windows.Forms.GroupBox();
            this.grbPlantFilter = new System.Windows.Forms.GroupBox();
            this.chkPlant3 = new System.Windows.Forms.CheckBox();
            this.chkPlant2 = new System.Windows.Forms.CheckBox();
            this.grpQuickTurnBillable = new System.Windows.Forms.GroupBox();
            this.isNonBillable = new System.Windows.Forms.CheckBox();
            this.IsBillable = new System.Windows.Forms.CheckBox();
            this.cboHelper = new CustomControls.CustomComboBox(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.txtTruckDetails = new CustomControls.CustomTextbox(this.components);
            this.cboTruckNumber = new CustomControls.CustomComboBox(this.components);
            this.lblTruckNumber = new CustomControls.CustomLabel(this.components);
            this.txtCustomerAltName = new CustomControls.CustomTextbox(this.components);
            this.lblDateTimeCreatedValue = new CustomControls.CustomLabel(this.components);
            this.lblDateTimeCreated = new CustomControls.CustomLabel(this.components);
            this.grpHandgerBar = new System.Windows.Forms.GroupBox();
            this.rdoPickupTimeCustom = new CustomControls.CustomRadioButton(this.components);
            this.rdoPickupTime3 = new CustomControls.CustomRadioButton(this.components);
            this.rdoPickupTime2 = new CustomControls.CustomRadioButton(this.components);
            this.rdoPickupTime1 = new CustomControls.CustomRadioButton(this.components);
            this.lblManifestNumber = new CustomControls.CustomLabel(this.components);
            this.txtManifestNumber = new CustomControls.CustomTextbox(this.components);
            this.btnGetCarts = new CustomControls.CustomButton(this.components);
            this.cboDriver = new CustomControls.CustomComboBox(this.components);
            this.cboWeighMaster = new CustomControls.CustomComboBox(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.lblCartsPickedupNumber = new CustomControls.CustomLabel(this.components);
            this.lblCartsPickedup = new CustomControls.CustomLabel(this.components);
            this.cboDeliveryTimeAmPm = new CustomControls.CustomComboBox(this.components);
            this.cboDeliveryTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboDeliveryTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.dtpDate = new CustomControls.CustomDateTimePicker(this.components);
            this.cboDeliveryMethod = new CustomControls.CustomComboBox(this.components);
            this.lblDriver = new CustomControls.CustomLabel(this.components);
            this.lblWeighmaster = new CustomControls.CustomLabel(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.lblDeliveryMethod = new CustomControls.CustomLabel(this.components);
            this.lblTime = new CustomControls.CustomLabel(this.components);
            this.lblDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.lblVoidDMMessage = new CustomControls.CustomLabel(this.components);
            this.grpManifestDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManifestedCarts)).BeginInit();
            this.grpManifest.SuspendLayout();
            this.grbPlantFilter.SuspendLayout();
            this.grpQuickTurnBillable.SuspendLayout();
            this.grpHandgerBar.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpManifestDetails
            // 
            this.grpManifestDetails.Controls.Add(this.btnPrintCCT);
            this.grpManifestDetails.Controls.Add(this.btnVoidDM);
            this.grpManifestDetails.Controls.Add(this.btnViewCart);
            this.grpManifestDetails.Controls.Add(this.lblSpaNumber);
            this.grpManifestDetails.Controls.Add(this.lblFAndBNumber);
            this.grpManifestDetails.Controls.Add(this.lblRoomsNumber);
            this.grpManifestDetails.Controls.Add(this.lblSpa);
            this.grpManifestDetails.Controls.Add(this.lblFAndB);
            this.grpManifestDetails.Controls.Add(this.lblRooms);
            this.grpManifestDetails.Controls.Add(this.lblLoaded);
            this.grpManifestDetails.Controls.Add(this.lblTotalNetWtNumber);
            this.grpManifestDetails.Controls.Add(this.lblTotalNetWt);
            this.grpManifestDetails.Controls.Add(this.lblTotalNumber);
            this.grpManifestDetails.Controls.Add(this.lblTotal);
            this.grpManifestDetails.Controls.Add(this.lblEmptyNumber);
            this.grpManifestDetails.Controls.Add(this.lblEmpty);
            this.grpManifestDetails.Controls.Add(this.lblTotalLoadedNumber);
            this.grpManifestDetails.Controls.Add(this.dgvManifestedCarts);
            this.grpManifestDetails.Controls.Add(this.lblTotalLoaded);
            this.grpManifestDetails.Controls.Add(this.lblMessage);
            this.grpManifestDetails.Controls.Add(this.btnRefresh);
            this.grpManifestDetails.Controls.Add(this.btnPrint);
            this.grpManifestDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpManifestDetails.Location = new System.Drawing.Point(6, 181);
            this.grpManifestDetails.Name = "grpManifestDetails";
            this.grpManifestDetails.Size = new System.Drawing.Size(972, 508);
            this.grpManifestDetails.TabIndex = 1;
            this.grpManifestDetails.TabStop = false;
            this.grpManifestDetails.Text = "Carts on this Delivery Manifest";
            this.grpManifestDetails.Enter += new System.EventHandler(this.grpManifestDetails_Enter);
            // 
            // btnPrintCCT
            // 
            this.btnPrintCCT.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPrintCCT.Location = new System.Drawing.Point(576, 468);
            this.btnPrintCCT.Name = "btnPrintCCT";
            this.btnPrintCCT.Size = new System.Drawing.Size(69, 25);
            this.btnPrintCCT.TabIndex = 27;
            this.btnPrintCCT.Text = "Print CCT";
            this.btnPrintCCT.Click += new System.EventHandler(this.btnPrintCCT_Click);
            // 
            // btnVoidDM
            // 
            this.btnVoidDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnVoidDM.Location = new System.Drawing.Point(649, 468);
            this.btnVoidDM.Name = "btnVoidDM";
            this.btnVoidDM.Size = new System.Drawing.Size(69, 25);
            this.btnVoidDM.TabIndex = 26;
            this.btnVoidDM.Text = "Void &DM";
            this.btnVoidDM.Click += new System.EventHandler(this.btnVoidDM_Click);
            // 
            // btnViewCart
            // 
            this.btnViewCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnViewCart.Location = new System.Drawing.Point(722, 468);
            this.btnViewCart.Name = "btnViewCart";
            this.btnViewCart.Size = new System.Drawing.Size(74, 25);
            this.btnViewCart.TabIndex = 25;
            this.btnViewCart.Text = "&View Cart";
            this.btnViewCart.Click += new System.EventHandler(this.btnViewCart_Click);
            // 
            // lblSpaNumber
            // 
            this.lblSpaNumber.AutoSize = true;
            this.lblSpaNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSpaNumber.Location = new System.Drawing.Point(383, 449);
            this.lblSpaNumber.Name = "lblSpaNumber";
            this.lblSpaNumber.Size = new System.Drawing.Size(14, 15);
            this.lblSpaNumber.TabIndex = 24;
            this.lblSpaNumber.Text = "0";
            // 
            // lblFAndBNumber
            // 
            this.lblFAndBNumber.AutoSize = true;
            this.lblFAndBNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFAndBNumber.Location = new System.Drawing.Point(300, 449);
            this.lblFAndBNumber.Name = "lblFAndBNumber";
            this.lblFAndBNumber.Size = new System.Drawing.Size(14, 15);
            this.lblFAndBNumber.TabIndex = 23;
            this.lblFAndBNumber.Text = "0";
            // 
            // lblRoomsNumber
            // 
            this.lblRoomsNumber.AutoSize = true;
            this.lblRoomsNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRoomsNumber.Location = new System.Drawing.Point(209, 449);
            this.lblRoomsNumber.Name = "lblRoomsNumber";
            this.lblRoomsNumber.Size = new System.Drawing.Size(14, 15);
            this.lblRoomsNumber.TabIndex = 22;
            this.lblRoomsNumber.Text = "0";
            // 
            // lblSpa
            // 
            this.lblSpa.AutoSize = true;
            this.lblSpa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpa.Location = new System.Drawing.Point(337, 449);
            this.lblSpa.Name = "lblSpa";
            this.lblSpa.Size = new System.Drawing.Size(40, 15);
            this.lblSpa.TabIndex = 21;
            this.lblSpa.Text = "Spa :";
            // 
            // lblFAndB
            // 
            this.lblFAndB.AutoSize = true;
            this.lblFAndB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFAndB.Location = new System.Drawing.Point(245, 449);
            this.lblFAndB.Name = "lblFAndB";
            this.lblFAndB.Size = new System.Drawing.Size(49, 15);
            this.lblFAndB.TabIndex = 20;
            this.lblFAndB.Text = "F && B :";
            // 
            // lblRooms
            // 
            this.lblRooms.AutoSize = true;
            this.lblRooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRooms.Location = new System.Drawing.Point(143, 449);
            this.lblRooms.Name = "lblRooms";
            this.lblRooms.Size = new System.Drawing.Size(60, 15);
            this.lblRooms.TabIndex = 19;
            this.lblRooms.Text = "Rooms :";
            // 
            // lblLoaded
            // 
            this.lblLoaded.AutoSize = true;
            this.lblLoaded.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoaded.Location = new System.Drawing.Point(82, 449);
            this.lblLoaded.Name = "lblLoaded";
            this.lblLoaded.Size = new System.Drawing.Size(55, 15);
            this.lblLoaded.TabIndex = 18;
            this.lblLoaded.Text = "Loaded";
            // 
            // lblTotalNetWtNumber
            // 
            this.lblTotalNetWtNumber.AutoSize = true;
            this.lblTotalNetWtNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTotalNetWtNumber.Location = new System.Drawing.Point(858, 449);
            this.lblTotalNetWtNumber.Name = "lblTotalNetWtNumber";
            this.lblTotalNetWtNumber.Size = new System.Drawing.Size(14, 15);
            this.lblTotalNetWtNumber.TabIndex = 17;
            this.lblTotalNetWtNumber.Text = "0";
            // 
            // lblTotalNetWt
            // 
            this.lblTotalNetWt.AutoSize = true;
            this.lblTotalNetWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalNetWt.Location = new System.Drawing.Point(755, 449);
            this.lblTotalNetWt.Name = "lblTotalNetWt";
            this.lblTotalNetWt.Size = new System.Drawing.Size(97, 15);
            this.lblTotalNetWt.TabIndex = 16;
            this.lblTotalNetWt.Text = "Total Net Wt. :";
            // 
            // lblTotalNumber
            // 
            this.lblTotalNumber.AutoSize = true;
            this.lblTotalNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTotalNumber.Location = new System.Drawing.Point(717, 449);
            this.lblTotalNumber.Name = "lblTotalNumber";
            this.lblTotalNumber.Size = new System.Drawing.Size(14, 15);
            this.lblTotalNumber.TabIndex = 15;
            this.lblTotalNumber.Text = "0";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(664, 449);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(47, 15);
            this.lblTotal.TabIndex = 14;
            this.lblTotal.Text = "Total :";
            // 
            // lblEmptyNumber
            // 
            this.lblEmptyNumber.AutoSize = true;
            this.lblEmptyNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmptyNumber.Location = new System.Drawing.Point(624, 449);
            this.lblEmptyNumber.Name = "lblEmptyNumber";
            this.lblEmptyNumber.Size = new System.Drawing.Size(14, 15);
            this.lblEmptyNumber.TabIndex = 13;
            this.lblEmptyNumber.Text = "0";
            // 
            // lblEmpty
            // 
            this.lblEmpty.AutoSize = true;
            this.lblEmpty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpty.Location = new System.Drawing.Point(564, 449);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(54, 15);
            this.lblEmpty.TabIndex = 12;
            this.lblEmpty.Text = "Empty :";
            // 
            // lblTotalLoadedNumber
            // 
            this.lblTotalLoadedNumber.AutoSize = true;
            this.lblTotalLoadedNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTotalLoadedNumber.Location = new System.Drawing.Point(526, 449);
            this.lblTotalLoadedNumber.Name = "lblTotalLoadedNumber";
            this.lblTotalLoadedNumber.Size = new System.Drawing.Size(14, 15);
            this.lblTotalLoadedNumber.TabIndex = 11;
            this.lblTotalLoadedNumber.Text = "0";
            // 
            // dgvManifestedCarts
            // 
            this.dgvManifestedCarts.AllowUserToAddRows = false;
            this.dgvManifestedCarts.AllowUserToDeleteRows = false;
            this.dgvManifestedCarts.AllowUserToResizeRows = false;
            this.dgvManifestedCarts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvManifestedCarts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkChecked});
            this.dgvManifestedCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvManifestedCarts.Location = new System.Drawing.Point(10, 18);
            this.dgvManifestedCarts.Name = "dgvManifestedCarts";
            this.dgvManifestedCarts.RowHeadersVisible = false;
            this.dgvManifestedCarts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvManifestedCarts.Size = new System.Drawing.Size(953, 428);
            this.dgvManifestedCarts.TabIndex = 9;
            this.dgvManifestedCarts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvManifestedCarts_CellContentClick);
            this.dgvManifestedCarts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvManifestedCarts_CellDoubleClick);
            this.dgvManifestedCarts.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvManifestedCarts_CellValueChanged);
            this.dgvManifestedCarts.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvManifestedCarts_CurrentCellDirtyStateChanged);
            // 
            // chkChecked
            // 
            this.chkChecked.HeaderText = "";
            this.chkChecked.Name = "chkChecked";
            this.chkChecked.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.chkChecked.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.chkChecked.Width = 25;
            // 
            // lblTotalLoaded
            // 
            this.lblTotalLoaded.AutoSize = true;
            this.lblTotalLoaded.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalLoaded.Location = new System.Drawing.Point(421, 449);
            this.lblTotalLoaded.Name = "lblTotalLoaded";
            this.lblTotalLoaded.Size = new System.Drawing.Size(99, 15);
            this.lblTotalLoaded.TabIndex = 10;
            this.lblTotalLoaded.Text = "Total Loaded :";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.Navy;
            this.lblMessage.Location = new System.Drawing.Point(82, 472);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(418, 16);
            this.lblMessage.TabIndex = 1;
            this.lblMessage.Text = "Please press Refresh button to get details for next manifest.";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnRefresh.Location = new System.Drawing.Point(508, 468);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(64, 25);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "&Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPrint.Location = new System.Drawing.Point(800, 468);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(119, 25);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Text = "View &Printable DM";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // grpManifest
            // 
            this.grpManifest.Controls.Add(this.grbPlantFilter);
            this.grpManifest.Controls.Add(this.grpQuickTurnBillable);
            this.grpManifest.Controls.Add(this.cboHelper);
            this.grpManifest.Controls.Add(this.customLabel1);
            this.grpManifest.Controls.Add(this.txtTruckDetails);
            this.grpManifest.Controls.Add(this.cboTruckNumber);
            this.grpManifest.Controls.Add(this.lblTruckNumber);
            this.grpManifest.Controls.Add(this.txtCustomerAltName);
            this.grpManifest.Controls.Add(this.lblDateTimeCreatedValue);
            this.grpManifest.Controls.Add(this.lblDateTimeCreated);
            this.grpManifest.Controls.Add(this.grpHandgerBar);
            this.grpManifest.Controls.Add(this.lblManifestNumber);
            this.grpManifest.Controls.Add(this.txtManifestNumber);
            this.grpManifest.Controls.Add(this.btnGetCarts);
            this.grpManifest.Controls.Add(this.cboDriver);
            this.grpManifest.Controls.Add(this.cboWeighMaster);
            this.grpManifest.Controls.Add(this.txtNotes);
            this.grpManifest.Controls.Add(this.lblCartsPickedupNumber);
            this.grpManifest.Controls.Add(this.lblCartsPickedup);
            this.grpManifest.Controls.Add(this.cboDeliveryTimeAmPm);
            this.grpManifest.Controls.Add(this.cboDeliveryTimeMins);
            this.grpManifest.Controls.Add(this.cboDeliveryTimeHrs);
            this.grpManifest.Controls.Add(this.cboCustomer);
            this.grpManifest.Controls.Add(this.lblNotes);
            this.grpManifest.Controls.Add(this.dtpDate);
            this.grpManifest.Controls.Add(this.cboDeliveryMethod);
            this.grpManifest.Controls.Add(this.lblDriver);
            this.grpManifest.Controls.Add(this.lblWeighmaster);
            this.grpManifest.Controls.Add(this.lblCustomerName);
            this.grpManifest.Controls.Add(this.lblDeliveryMethod);
            this.grpManifest.Controls.Add(this.lblTime);
            this.grpManifest.Controls.Add(this.lblDate);
            this.grpManifest.Location = new System.Drawing.Point(6, -1);
            this.grpManifest.Name = "grpManifest";
            this.grpManifest.Size = new System.Drawing.Size(969, 176);
            this.grpManifest.TabIndex = 0;
            this.grpManifest.TabStop = false;
            // 
            // grbPlantFilter
            // 
            this.grbPlantFilter.Controls.Add(this.chkPlant3);
            this.grbPlantFilter.Controls.Add(this.chkPlant2);
            this.grbPlantFilter.Location = new System.Drawing.Point(390, 9);
            this.grbPlantFilter.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.grbPlantFilter.Name = "grbPlantFilter";
            this.grbPlantFilter.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.grbPlantFilter.Size = new System.Drawing.Size(191, 36);
            this.grbPlantFilter.TabIndex = 42;
            this.grbPlantFilter.TabStop = false;
            this.grbPlantFilter.Text = "Plant filter";
            // 
            // chkPlant3
            // 
            this.chkPlant3.AutoSize = true;
            this.chkPlant3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPlant3.Location = new System.Drawing.Point(107, 10);
            this.chkPlant3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.chkPlant3.Name = "chkPlant3";
            this.chkPlant3.Size = new System.Drawing.Size(71, 21);
            this.chkPlant3.TabIndex = 41;
            this.chkPlant3.Text = "Plant 3";
            this.chkPlant3.UseVisualStyleBackColor = true;
            this.chkPlant3.CheckedChanged += new System.EventHandler(this.chkPlant3_CheckedChanged);
            // 
            // chkPlant2
            // 
            this.chkPlant2.AutoSize = true;
            this.chkPlant2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPlant2.Location = new System.Drawing.Point(6, 12);
            this.chkPlant2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.chkPlant2.Name = "chkPlant2";
            this.chkPlant2.Size = new System.Drawing.Size(71, 21);
            this.chkPlant2.TabIndex = 40;
            this.chkPlant2.Text = "Plant 2";
            this.chkPlant2.UseVisualStyleBackColor = true;
            this.chkPlant2.CheckedChanged += new System.EventHandler(this.chkPlant2_CheckedChanged);
            // 
            // grpQuickTurnBillable
            // 
            this.grpQuickTurnBillable.Controls.Add(this.isNonBillable);
            this.grpQuickTurnBillable.Controls.Add(this.IsBillable);
            this.grpQuickTurnBillable.Location = new System.Drawing.Point(277, 135);
            this.grpQuickTurnBillable.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.grpQuickTurnBillable.Name = "grpQuickTurnBillable";
            this.grpQuickTurnBillable.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.grpQuickTurnBillable.Size = new System.Drawing.Size(177, 34);
            this.grpQuickTurnBillable.TabIndex = 30;
            this.grpQuickTurnBillable.TabStop = false;
            this.grpQuickTurnBillable.Text = "Quick-Turn";
            // 
            // isNonBillable
            // 
            this.isNonBillable.AutoSize = true;
            this.isNonBillable.Location = new System.Drawing.Point(91, 13);
            this.isNonBillable.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.isNonBillable.Name = "isNonBillable";
            this.isNonBillable.Size = new System.Drawing.Size(81, 17);
            this.isNonBillable.TabIndex = 1;
            this.isNonBillable.Text = "Non-billable";
            this.isNonBillable.UseVisualStyleBackColor = true;
            this.isNonBillable.CheckedChanged += new System.EventHandler(this.isNonBillable_CheckedChanged);
            // 
            // IsBillable
            // 
            this.IsBillable.AutoSize = true;
            this.IsBillable.Location = new System.Drawing.Point(11, 13);
            this.IsBillable.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.IsBillable.Name = "IsBillable";
            this.IsBillable.Size = new System.Drawing.Size(60, 17);
            this.IsBillable.TabIndex = 0;
            this.IsBillable.Text = "BIllable";
            this.IsBillable.UseVisualStyleBackColor = true;
            this.IsBillable.CheckedChanged += new System.EventHandler(this.IsBillable_CheckedChanged);
            // 
            // cboHelper
            // 
            this.cboHelper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHelper.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboHelper.FormattingEnabled = true;
            this.cboHelper.Location = new System.Drawing.Point(855, 114);
            this.cboHelper.Name = "cboHelper";
            this.cboHelper.Size = new System.Drawing.Size(101, 23);
            this.cboHelper.TabIndex = 29;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(808, 114);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(50, 15);
            this.customLabel1.TabIndex = 28;
            this.customLabel1.Text = "Helper :";
            // 
            // txtTruckDetails
            // 
            this.txtTruckDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtTruckDetails.Location = new System.Drawing.Point(482, 146);
            this.txtTruckDetails.Margin = new System.Windows.Forms.Padding(0);
            this.txtTruckDetails.MaxLength = 5;
            this.txtTruckDetails.Name = "txtTruckDetails";
            this.txtTruckDetails.Size = new System.Drawing.Size(100, 21);
            this.txtTruckDetails.TabIndex = 27;
            this.txtTruckDetails.Visible = false;
            // 
            // cboTruckNumber
            // 
            this.cboTruckNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTruckNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTruckNumber.FormattingEnabled = true;
            this.cboTruckNumber.Location = new System.Drawing.Point(695, 144);
            this.cboTruckNumber.Name = "cboTruckNumber";
            this.cboTruckNumber.Size = new System.Drawing.Size(98, 23);
            this.cboTruckNumber.TabIndex = 26;
            this.cboTruckNumber.SelectionChangeCommitted += new System.EventHandler(this.cboTruckNumber_SelectionChangeCommitted);
            // 
            // lblTruckNumber
            // 
            this.lblTruckNumber.AutoSize = true;
            this.lblTruckNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTruckNumber.Location = new System.Drawing.Point(613, 144);
            this.lblTruckNumber.Name = "lblTruckNumber";
            this.lblTruckNumber.Size = new System.Drawing.Size(53, 15);
            this.lblTruckNumber.TabIndex = 25;
            this.lblTruckNumber.Text = "Truck # :";
            // 
            // txtCustomerAltName
            // 
            this.txtCustomerAltName.Enabled = false;
            this.txtCustomerAltName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCustomerAltName.Location = new System.Drawing.Point(126, 47);
            this.txtCustomerAltName.Margin = new System.Windows.Forms.Padding(0);
            this.txtCustomerAltName.Name = "txtCustomerAltName";
            this.txtCustomerAltName.Size = new System.Drawing.Size(329, 21);
            this.txtCustomerAltName.TabIndex = 24;
            this.txtCustomerAltName.Visible = false;
            // 
            // lblDateTimeCreatedValue
            // 
            this.lblDateTimeCreatedValue.AutoSize = true;
            this.lblDateTimeCreatedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTimeCreatedValue.Location = new System.Drawing.Point(124, 118);
            this.lblDateTimeCreatedValue.Name = "lblDateTimeCreatedValue";
            this.lblDateTimeCreatedValue.Size = new System.Drawing.Size(21, 15);
            this.lblDateTimeCreatedValue.TabIndex = 23;
            this.lblDateTimeCreatedValue.Text = "<>";
            // 
            // lblDateTimeCreated
            // 
            this.lblDateTimeCreated.AutoSize = true;
            this.lblDateTimeCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTimeCreated.Location = new System.Drawing.Point(11, 116);
            this.lblDateTimeCreated.Name = "lblDateTimeCreated";
            this.lblDateTimeCreated.Size = new System.Drawing.Size(109, 15);
            this.lblDateTimeCreated.TabIndex = 22;
            this.lblDateTimeCreated.Text = "Datetime Created :";
            // 
            // grpHandgerBar
            // 
            this.grpHandgerBar.Controls.Add(this.rdoPickupTimeCustom);
            this.grpHandgerBar.Controls.Add(this.rdoPickupTime3);
            this.grpHandgerBar.Controls.Add(this.rdoPickupTime2);
            this.grpHandgerBar.Controls.Add(this.rdoPickupTime1);
            this.grpHandgerBar.Location = new System.Drawing.Point(124, 69);
            this.grpHandgerBar.Name = "grpHandgerBar";
            this.grpHandgerBar.Size = new System.Drawing.Size(327, 43);
            this.grpHandgerBar.TabIndex = 7;
            this.grpHandgerBar.TabStop = false;
            // 
            // rdoPickupTimeCustom
            // 
            this.rdoPickupTimeCustom.AutoSize = true;
            this.rdoPickupTimeCustom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPickupTimeCustom.Location = new System.Drawing.Point(13, 14);
            this.rdoPickupTimeCustom.Name = "rdoPickupTimeCustom";
            this.rdoPickupTimeCustom.Size = new System.Drawing.Size(67, 19);
            this.rdoPickupTimeCustom.TabIndex = 3;
            this.rdoPickupTimeCustom.Text = "Custom";
            this.rdoPickupTimeCustom.UseVisualStyleBackColor = true;
            // 
            // rdoPickupTime3
            // 
            this.rdoPickupTime3.AutoSize = true;
            this.rdoPickupTime3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPickupTime3.Location = new System.Drawing.Point(241, 14);
            this.rdoPickupTime3.Name = "rdoPickupTime3";
            this.rdoPickupTime3.Size = new System.Drawing.Size(70, 19);
            this.rdoPickupTime3.TabIndex = 2;
            this.rdoPickupTime3.Text = "1:00 AM";
            this.rdoPickupTime3.UseVisualStyleBackColor = true;
            this.rdoPickupTime3.CheckedChanged += new System.EventHandler(this.rdoPickupTime3_CheckedChanged);
            // 
            // rdoPickupTime2
            // 
            this.rdoPickupTime2.AutoSize = true;
            this.rdoPickupTime2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPickupTime2.Location = new System.Drawing.Point(165, 14);
            this.rdoPickupTime2.Name = "rdoPickupTime2";
            this.rdoPickupTime2.Size = new System.Drawing.Size(70, 19);
            this.rdoPickupTime2.TabIndex = 1;
            this.rdoPickupTime2.Text = "1:00 AM";
            this.rdoPickupTime2.UseVisualStyleBackColor = true;
            this.rdoPickupTime2.CheckedChanged += new System.EventHandler(this.rdoPickupTime2_CheckedChanged);
            // 
            // rdoPickupTime1
            // 
            this.rdoPickupTime1.AutoSize = true;
            this.rdoPickupTime1.Checked = true;
            this.rdoPickupTime1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPickupTime1.Location = new System.Drawing.Point(89, 14);
            this.rdoPickupTime1.Name = "rdoPickupTime1";
            this.rdoPickupTime1.Size = new System.Drawing.Size(70, 19);
            this.rdoPickupTime1.TabIndex = 0;
            this.rdoPickupTime1.TabStop = true;
            this.rdoPickupTime1.Text = "1:00 AM";
            this.rdoPickupTime1.UseVisualStyleBackColor = true;
            this.rdoPickupTime1.CheckedChanged += new System.EventHandler(this.rdoPickupTime1_CheckedChanged);
            // 
            // lblManifestNumber
            // 
            this.lblManifestNumber.AutoSize = true;
            this.lblManifestNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifestNumber.Location = new System.Drawing.Point(7, 20);
            this.lblManifestNumber.Name = "lblManifestNumber";
            this.lblManifestNumber.Size = new System.Drawing.Size(113, 15);
            this.lblManifestNumber.TabIndex = 0;
            this.lblManifestNumber.Text = "Delivery Manifest# :";
            // 
            // txtManifestNumber
            // 
            this.txtManifestNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtManifestNumber.Location = new System.Drawing.Point(124, 17);
            this.txtManifestNumber.Margin = new System.Windows.Forms.Padding(0);
            this.txtManifestNumber.Name = "txtManifestNumber";
            this.txtManifestNumber.Size = new System.Drawing.Size(92, 21);
            this.txtManifestNumber.TabIndex = 1;
            // 
            // btnGetCarts
            // 
            this.btnGetCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnGetCarts.Location = new System.Drawing.Point(855, 144);
            this.btnGetCarts.Name = "btnGetCarts";
            this.btnGetCarts.Size = new System.Drawing.Size(101, 25);
            this.btnGetCarts.TabIndex = 21;
            this.btnGetCarts.Text = "&Get Carts";
            this.btnGetCarts.Click += new System.EventHandler(this.btnGetCarts_Click);
            // 
            // cboDriver
            // 
            this.cboDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDriver.FormattingEnabled = true;
            this.cboDriver.Location = new System.Drawing.Point(695, 114);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new System.Drawing.Size(98, 23);
            this.cboDriver.TabIndex = 14;
            this.cboDriver.SelectionChangeCommitted += new System.EventHandler(this.cboDriver_SelectionChangeCommitted);
            // 
            // cboWeighMaster
            // 
            this.cboWeighMaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWeighMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboWeighMaster.FormattingEnabled = true;
            this.cboWeighMaster.Location = new System.Drawing.Point(695, 78);
            this.cboWeighMaster.Name = "cboWeighMaster";
            this.cboWeighMaster.Size = new System.Drawing.Size(161, 23);
            this.cboWeighMaster.TabIndex = 12;
            this.cboWeighMaster.SelectionChangeCommitted += new System.EventHandler(this.cboWeighMaster_SelectionChangeCommitted);
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(695, 16);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(260, 49);
            this.txtNotes.TabIndex = 20;
            // 
            // lblCartsPickedupNumber
            // 
            this.lblCartsPickedupNumber.AutoSize = true;
            this.lblCartsPickedupNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartsPickedupNumber.Location = new System.Drawing.Point(398, 118);
            this.lblCartsPickedupNumber.Name = "lblCartsPickedupNumber";
            this.lblCartsPickedupNumber.Size = new System.Drawing.Size(14, 15);
            this.lblCartsPickedupNumber.TabIndex = 18;
            this.lblCartsPickedupNumber.Text = "0";
            this.lblCartsPickedupNumber.Visible = false;
            // 
            // lblCartsPickedup
            // 
            this.lblCartsPickedup.AutoSize = true;
            this.lblCartsPickedup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartsPickedup.Location = new System.Drawing.Point(293, 118);
            this.lblCartsPickedup.Name = "lblCartsPickedup";
            this.lblCartsPickedup.Size = new System.Drawing.Size(99, 15);
            this.lblCartsPickedup.TabIndex = 17;
            this.lblCartsPickedup.Text = "Carts Picked-up :";
            this.lblCartsPickedup.Visible = false;
            // 
            // cboDeliveryTimeAmPm
            // 
            this.cboDeliveryTimeAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeliveryTimeAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDeliveryTimeAmPm.FormattingEnabled = true;
            this.cboDeliveryTimeAmPm.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cboDeliveryTimeAmPm.Location = new System.Drawing.Point(554, 79);
            this.cboDeliveryTimeAmPm.Name = "cboDeliveryTimeAmPm";
            this.cboDeliveryTimeAmPm.Size = new System.Drawing.Size(43, 23);
            this.cboDeliveryTimeAmPm.TabIndex = 10;
            this.cboDeliveryTimeAmPm.Visible = false;
            this.cboDeliveryTimeAmPm.SelectionChangeCommitted += new System.EventHandler(this.cboDeliveryTimeAmPm_SelectionChangeCommitted);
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
            this.cboDeliveryTimeMins.Location = new System.Drawing.Point(508, 79);
            this.cboDeliveryTimeMins.Name = "cboDeliveryTimeMins";
            this.cboDeliveryTimeMins.Size = new System.Drawing.Size(43, 23);
            this.cboDeliveryTimeMins.TabIndex = 9;
            this.cboDeliveryTimeMins.SelectionChangeCommitted += new System.EventHandler(this.cboDeliveryTimeMins_SelectionChangeCommitted);
            // 
            // cboDeliveryTimeHrs
            // 
            this.cboDeliveryTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeliveryTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDeliveryTimeHrs.FormattingEnabled = true;
            this.cboDeliveryTimeHrs.Items.AddRange(new object[] {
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
            this.cboDeliveryTimeHrs.Location = new System.Drawing.Point(462, 79);
            this.cboDeliveryTimeHrs.Name = "cboDeliveryTimeHrs";
            this.cboDeliveryTimeHrs.Size = new System.Drawing.Size(43, 23);
            this.cboDeliveryTimeHrs.TabIndex = 8;
            this.cboDeliveryTimeHrs.SelectionChangeCommitted += new System.EventHandler(this.cboDeliveryTimeHrs_SelectionChangeCommitted);
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(124, 46);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(325, 23);
            this.cboCustomer.TabIndex = 5;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(613, 17);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 19;
            this.lblNotes.Text = "Notes :";
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "MM/dd/yyyy";
            this.dtpDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(274, 17);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(92, 21);
            this.dtpDate.TabIndex = 3;
            this.dtpDate.Leave += new System.EventHandler(this.dtpDate_Leave);
            // 
            // cboDeliveryMethod
            // 
            this.cboDeliveryMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeliveryMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDeliveryMethod.FormattingEnabled = true;
            this.cboDeliveryMethod.Items.AddRange(new object[] {
            "Laundry Truck",
            "Messenger",
            "Taxi",
            "Customer Pick-Up",
            "Personal Vehicle"});
            this.cboDeliveryMethod.Location = new System.Drawing.Point(124, 142);
            this.cboDeliveryMethod.Name = "cboDeliveryMethod";
            this.cboDeliveryMethod.Size = new System.Drawing.Size(138, 23);
            this.cboDeliveryMethod.TabIndex = 16;
            this.cboDeliveryMethod.SelectionChangeCommitted += new System.EventHandler(this.cboDeliveryMethod_SelectionChangeCommitted);
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(613, 114);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(45, 15);
            this.lblDriver.TabIndex = 13;
            this.lblDriver.Text = "Driver :";
            // 
            // lblWeighmaster
            // 
            this.lblWeighmaster.AutoSize = true;
            this.lblWeighmaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeighmaster.Location = new System.Drawing.Point(613, 78);
            this.lblWeighmaster.Name = "lblWeighmaster";
            this.lblWeighmaster.Size = new System.Drawing.Size(86, 15);
            this.lblWeighmaster.TabIndex = 11;
            this.lblWeighmaster.Text = "Weighmaster :";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerName.Location = new System.Drawing.Point(54, 49);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(66, 15);
            this.lblCustomerName.TabIndex = 4;
            this.lblCustomerName.Text = "Customer :";
            // 
            // lblDeliveryMethod
            // 
            this.lblDeliveryMethod.AutoSize = true;
            this.lblDeliveryMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDeliveryMethod.Location = new System.Drawing.Point(19, 142);
            this.lblDeliveryMethod.Name = "lblDeliveryMethod";
            this.lblDeliveryMethod.Size = new System.Drawing.Size(101, 15);
            this.lblDeliveryMethod.TabIndex = 15;
            this.lblDeliveryMethod.Text = "Delivery Method :";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTime.Location = new System.Drawing.Point(19, 84);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(99, 15);
            this.lblTime.TabIndex = 6;
            this.lblTime.Text = "Departure Time :";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDate.Location = new System.Drawing.Point(231, 20);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 15);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Date :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(9, 695);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(969, 49);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(542, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(462, 16);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(352, 16);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(105, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save/Email/Print";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblVoidDMMessage
            // 
            this.lblVoidDMMessage.AutoSize = true;
            this.lblVoidDMMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVoidDMMessage.ForeColor = System.Drawing.Color.Crimson;
            this.lblVoidDMMessage.Location = new System.Drawing.Point(429, 178);
            this.lblVoidDMMessage.Name = "lblVoidDMMessage";
            this.lblVoidDMMessage.Size = new System.Drawing.Size(128, 16);
            this.lblVoidDMMessage.TabIndex = 24;
            this.lblVoidDMMessage.Text = "This is a void DM";
            // 
            // ManifestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 749);
            this.Controls.Add(this.lblVoidDMMessage);
            this.Controls.Add(this.grpManifestDetails);
            this.Controls.Add(this.grpManifest);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ManifestForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manifest";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ManifestForm_FormClosing);
            this.Load += new System.EventHandler(this.ManifestForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ManifestForm_KeyDown);
            this.grpManifestDetails.ResumeLayout(false);
            this.grpManifestDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManifestedCarts)).EndInit();
            this.grpManifest.ResumeLayout(false);
            this.grpManifest.PerformLayout();
            this.grbPlantFilter.ResumeLayout(false);
            this.grbPlantFilter.PerformLayout();
            this.grpQuickTurnBillable.ResumeLayout(false);
            this.grpQuickTurnBillable.PerformLayout();
            this.grpHandgerBar.ResumeLayout(false);
            this.grpHandgerBar.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpManifestDetails;
        private System.Windows.Forms.GroupBox grpManifest;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel lblCartsPickedupNumber;
        private CustomControls.CustomLabel lblCartsPickedup;
        private CustomControls.CustomComboBox cboDeliveryTimeAmPm;
        private CustomControls.CustomComboBox cboDeliveryTimeMins;
        private CustomControls.CustomComboBox cboDeliveryTimeHrs;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomDateTimePicker dtpDate;
        private CustomControls.CustomComboBox cboDeliveryMethod;
        private CustomControls.CustomLabel lblDriver;
        private CustomControls.CustomLabel lblWeighmaster;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomLabel lblDeliveryMethod;
        private CustomControls.CustomLabel lblTime;
        private CustomControls.CustomLabel lblDate;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomComboBox cboDriver;
        private CustomControls.CustomComboBox cboWeighMaster;
        private CustomControls.CustomButton btnGetCarts;
        private CustomControls.CustomButton btnPrint;
        private CustomControls.CustomLabel lblManifestNumber;
        private CustomControls.CustomTextbox txtManifestNumber;
        private CustomControls.CustomButton btnRefresh;
        private CustomControls.CustomLabel lblMessage;
        private CustomControls.CustomButton btnClose;
        private System.Windows.Forms.GroupBox grpHandgerBar;
        private CustomControls.CustomRadioButton rdoPickupTime3;
        private CustomControls.CustomRadioButton rdoPickupTime2;
        private CustomControls.CustomRadioButton rdoPickupTime1;
        private CustomControls.CustomLabel lblTotalNetWtNumber;
        private CustomControls.CustomLabel lblTotalNetWt;
        private CustomControls.CustomLabel lblTotalNumber;
        private CustomControls.CustomLabel lblTotal;
        private CustomControls.CustomLabel lblEmptyNumber;
        private CustomControls.CustomLabel lblEmpty;
        private CustomControls.CustomLabel lblTotalLoadedNumber;
        private CustomControls.CustomDataGridView dgvManifestedCarts;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkChecked;
        private CustomControls.CustomLabel lblTotalLoaded;
        private CustomControls.CustomRadioButton rdoPickupTimeCustom;
        private CustomControls.CustomLabel lblSpaNumber;
        private CustomControls.CustomLabel lblFAndBNumber;
        private CustomControls.CustomLabel lblRoomsNumber;
        private CustomControls.CustomLabel lblSpa;
        private CustomControls.CustomLabel lblFAndB;
        private CustomControls.CustomLabel lblRooms;
        private CustomControls.CustomLabel lblLoaded;
        private CustomControls.CustomButton btnViewCart;
        private CustomControls.CustomLabel lblDateTimeCreatedValue;
        private CustomControls.CustomLabel lblDateTimeCreated;
        private CustomControls.CustomButton btnVoidDM;
        private CustomControls.CustomLabel lblVoidDMMessage;
        private CustomControls.CustomButton btnPrintCCT;
        private CustomControls.CustomTextbox txtCustomerAltName;
        private CustomControls.CustomComboBox cboTruckNumber;
        private CustomControls.CustomLabel lblTruckNumber;
        private CustomControls.CustomTextbox txtTruckDetails;
        private CustomControls.CustomComboBox cboHelper;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.GroupBox grpQuickTurnBillable;
        private System.Windows.Forms.CheckBox isNonBillable;
        private System.Windows.Forms.CheckBox IsBillable;
        private System.Windows.Forms.CheckBox chkPlant2;
        private System.Windows.Forms.CheckBox chkPlant3;
        private System.Windows.Forms.GroupBox grbPlantFilter;
    }
}