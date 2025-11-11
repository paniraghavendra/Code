namespace TenderCareSystem.Forms
{
    partial class CustomerCreateEditForm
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
            this.grpCustomerInfo = new System.Windows.Forms.GroupBox();
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.tabCustomerInfo = new System.Windows.Forms.TabControl();
            this.tabContractedItems = new System.Windows.Forms.TabPage();
            this.grpItemDetails = new System.Windows.Forms.GroupBox();
            this.txtlinenItemCategoryNameLookup = new TenderCareSystem.LookupControls.LinenItemCategoryNameLookupTextBox();
            this.lblLinenCategory = new CustomControls.CustomLabel(this.components);
            this.cboCustomerItemsDivision = new CustomControls.CustomComboBox(this.components);
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvItemDetails = new CustomControls.CustomDataGridView(this.components);
            this.customLabel13 = new CustomControls.CustomLabel(this.components);
            this.cboBillingMethod = new CustomControls.CustomComboBox(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.txtCustomerDivisionLookup = new TenderCareSystem.LookupControls.CustomerDivisionLookupTextBox();
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.btnDeleteLinenItemsExpected = new CustomControls.CustomButton(this.components);
            this.btnEditLinenItemsExpected = new CustomControls.CustomButton(this.components);
            this.btnAddLinenItemsExpected = new CustomControls.CustomButton(this.components);
            this.tabDeliverTo = new System.Windows.Forms.TabPage();
            this.grpBillToName = new System.Windows.Forms.GroupBox();
            this.lblContactFour = new CustomControls.CustomLabel(this.components);
            this.txtContactFour = new CustomControls.CustomTextbox(this.components);
            this.lblContactThree = new CustomControls.CustomLabel(this.components);
            this.txtContactThree = new CustomControls.CustomTextbox(this.components);
            this.customLabel15 = new CustomControls.CustomLabel(this.components);
            this.lblEmail = new CustomControls.CustomLabel(this.components);
            this.txtEmail = new CustomControls.CustomTextbox(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.txtBillToName = new CustomControls.CustomTextbox(this.components);
            this.lblBillToName = new CustomControls.CustomLabel(this.components);
            this.lblAttentionTo = new CustomControls.CustomLabel(this.components);
            this.txtAttentionTo = new CustomControls.CustomTextbox(this.components);
            this.txtZipCode1 = new CustomControls.CustomTextbox(this.components);
            this.cboState1 = new CustomControls.CustomComboBox(this.components);
            this.lblZipCode1 = new CustomControls.CustomLabel(this.components);
            this.lblState1 = new CustomControls.CustomLabel(this.components);
            this.lblAddLine2 = new CustomControls.CustomLabel(this.components);
            this.lblCity1 = new CustomControls.CustomLabel(this.components);
            this.txtCity1 = new CustomControls.CustomTextbox(this.components);
            this.txtAddLine2 = new CustomControls.CustomTextbox(this.components);
            this.txtAddLine1 = new CustomControls.CustomTextbox(this.components);
            this.lblAddLine1 = new CustomControls.CustomLabel(this.components);
            this.grpDeliverToName = new System.Windows.Forms.GroupBox();
            this.lblEmailRecipientsCount = new CustomControls.CustomLabel(this.components);
            this.lblEmailRecipients = new CustomControls.CustomLabel(this.components);
            this.lblContactTwo = new CustomControls.CustomLabel(this.components);
            this.txtContactTwo = new CustomControls.CustomTextbox(this.components);
            this.lblContactOne = new CustomControls.CustomLabel(this.components);
            this.txtContactOne = new CustomControls.CustomTextbox(this.components);
            this.customLabel14 = new CustomControls.CustomLabel(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.txtAddressLine1 = new CustomControls.CustomTextbox(this.components);
            this.lblAddressLine1 = new CustomControls.CustomLabel(this.components);
            this.txtZipCode = new CustomControls.CustomTextbox(this.components);
            this.cboState = new CustomControls.CustomComboBox(this.components);
            this.lblZipCode = new CustomControls.CustomLabel(this.components);
            this.lblState = new CustomControls.CustomLabel(this.components);
            this.lblAddressLine2 = new CustomControls.CustomLabel(this.components);
            this.lblCity = new CustomControls.CustomLabel(this.components);
            this.txtCity = new CustomControls.CustomTextbox(this.components);
            this.txtAddressLine2 = new CustomControls.CustomTextbox(this.components);
            this.txtDeliverToName = new CustomControls.CustomTextbox(this.components);
            this.lblDeliverToName = new CustomControls.CustomLabel(this.components);
            this.tabDivisions = new System.Windows.Forms.TabPage();
            this.grpDivisions = new System.Windows.Forms.GroupBox();
            this.lblDivNotice = new CustomControls.CustomLabel(this.components);
            this.btnAddEmailIDs = new CustomControls.CustomButton(this.components);
            this.txtDivisionEmail3 = new CustomControls.CustomTextbox(this.components);
            this.lblDivisionEmail3 = new CustomControls.CustomLabel(this.components);
            this.txtDivisionEmail2 = new CustomControls.CustomTextbox(this.components);
            this.lblDivisionEmail2 = new CustomControls.CustomLabel(this.components);
            this.txtBulkCost = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.dgvDivisions = new CustomControls.CustomDataGridView(this.components);
            this.txtDivisionEmail1 = new CustomControls.CustomTextbox(this.components);
            this.lblDivisionEmail1 = new CustomControls.CustomLabel(this.components);
            this.lblBulkCost = new CustomControls.CustomLabel(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.tabInvoicing = new System.Windows.Forms.TabPage();
            this.btnApplyAncillaryCharges = new CustomControls.CustomButton(this.components);
            this.grpInvoiceInformation = new System.Windows.Forms.GroupBox();
            this.lblSpiltBilling = new CustomControls.CustomLabel(this.components);
            this.btnUpdateInvoiceInformation = new CustomControls.CustomButton(this.components);
            this.lblNumberofDaysValue = new CustomControls.CustomLabel(this.components);
            this.lblStartDayValue = new CustomControls.CustomLabel(this.components);
            this.lblInvoiceFrequencyValue = new CustomControls.CustomLabel(this.components);
            this.chkSplitBilling = new CustomControls.CustomCheckBox(this.components);
            this.lblNumberofDays = new CustomControls.CustomLabel(this.components);
            this.lblInvoiceFrequency = new CustomControls.CustomLabel(this.components);
            this.lblStartDay = new CustomControls.CustomLabel(this.components);
            this.tabNotesAndStatus = new System.Windows.Forms.TabPage();
            this.grpLinenDetails = new System.Windows.Forms.GroupBox();
            this.txtRoomsQty = new CustomControls.CustomNumericTextBox(this.components);
            this.customLabel18 = new CustomControls.CustomLabel(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdo_General_LinenConditionFullySorted = new CustomControls.CustomRadioButton(this.components);
            this.rdo_General_LinenConditionHalfSorted = new CustomControls.CustomRadioButton(this.components);
            this.rdo_General_LinenConditionUnsorted = new CustomControls.CustomRadioButton(this.components);
            this.customLabel16 = new CustomControls.CustomLabel(this.components);
            this.starCustomerAbbreviation = new CustomControls.CustomLabel(this.components);
            this.txtCustomerAbbreviation = new CustomControls.CustomTextbox(this.components);
            this.lblAbbreviation = new CustomControls.CustomLabel(this.components);
            this.txtEmailISReports = new CustomControls.CustomTextbox(this.components);
            this.cboEmailISReports = new CustomControls.CustomComboBox(this.components);
            this.lblEmailISReports = new CustomControls.CustomLabel(this.components);
            this.txtPreferredCartColor5 = new CustomControls.CustomTextbox(this.components);
            this.txtPreferredCartColor4 = new CustomControls.CustomTextbox(this.components);
            this.txtPreferredCartColor3 = new CustomControls.CustomTextbox(this.components);
            this.txtPreferredCartColor2 = new CustomControls.CustomTextbox(this.components);
            this.txtPreferredCartColor1 = new CustomControls.CustomTextbox(this.components);
            this.lblSuppressAllWtInfoOnDMReprort = new CustomControls.CustomLabel(this.components);
            this.chkSuppressAllWtInfoOnDMReprort = new CustomControls.CustomCheckBox(this.components);
            this.cboPreferredCartColor5 = new CustomControls.CustomComboBox(this.components);
            this.lblPreferredCartColor5 = new CustomControls.CustomLabel(this.components);
            this.cboPreferredCartColor4 = new CustomControls.CustomComboBox(this.components);
            this.lblPreferredCartColor4 = new CustomControls.CustomLabel(this.components);
            this.cboPreferredCartColor2 = new CustomControls.CustomComboBox(this.components);
            this.lblPreferredCartColor2 = new CustomControls.CustomLabel(this.components);
            this.cboPreferredCartColor3 = new CustomControls.CustomComboBox(this.components);
            this.lblPreferredCartColor3 = new CustomControls.CustomLabel(this.components);
            this.cboPreferredCartColor1 = new CustomControls.CustomComboBox(this.components);
            this.lblPreferredCartColor1 = new CustomControls.CustomLabel(this.components);
            this.grpReasonabilityTest = new System.Windows.Forms.GroupBox();
            this.rdoReasonabilityTestNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoReasonabilityTestYes = new CustomControls.CustomRadioButton(this.components);
            this.lblReasonabilityTest = new CustomControls.CustomLabel(this.components);
            this.txtMaxWeightPerCart = new CustomControls.CustomNumericTextBox(this.components);
            this.customLabel12 = new CustomControls.CustomLabel(this.components);
            this.lblMaxWeightPerCart = new CustomControls.CustomLabel(this.components);
            this.grpSoiledLinenToArriveSorted = new System.Windows.Forms.GroupBox();
            this.rdoSoiledLinenToArriveSortedNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoSoiledLinenToArriveSortedYes = new CustomControls.CustomRadioButton(this.components);
            this.lblSoiledLinenToArriveSorted = new CustomControls.CustomLabel(this.components);
            this.txtSortingChargesPerHour = new CustomControls.CustomDecimalTextBox(this.components);
            this.starSortingCharges = new CustomControls.CustomLabel(this.components);
            this.lblSortingChargesPerHour = new CustomControls.CustomLabel(this.components);
            this.grpNotesAndStatus = new System.Windows.Forms.GroupBox();
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.tabReferenceDocuments = new System.Windows.Forms.TabPage();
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
            this.tabReports = new System.Windows.Forms.TabPage();
            this.pnlReports = new System.Windows.Forms.Panel();
            this.grpbxReports = new System.Windows.Forms.GroupBox();
            this.dgvReports = new CustomControls.CustomDataGridView(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpCustomerInfo.SuspendLayout();
            this.tabCustomerInfo.SuspendLayout();
            this.tabContractedItems.SuspendLayout();
            this.grpItemDetails.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemDetails)).BeginInit();
            this.tabDeliverTo.SuspendLayout();
            this.grpBillToName.SuspendLayout();
            this.grpDeliverToName.SuspendLayout();
            this.tabDivisions.SuspendLayout();
            this.grpDivisions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDivisions)).BeginInit();
            this.tabInvoicing.SuspendLayout();
            this.grpInvoiceInformation.SuspendLayout();
            this.tabNotesAndStatus.SuspendLayout();
            this.grpLinenDetails.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpReasonabilityTest.SuspendLayout();
            this.grpSoiledLinenToArriveSorted.SuspendLayout();
            this.grpNotesAndStatus.SuspendLayout();
            this.tabReferenceDocuments.SuspendLayout();
            this.grpReferenceDocuments.SuspendLayout();
            this.tabReports.SuspendLayout();
            this.pnlReports.SuspendLayout();
            this.grpbxReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCustomerInfo
            // 
            this.grpCustomerInfo.Controls.Add(this.lblCustomerName);
            this.grpCustomerInfo.Controls.Add(this.tabCustomerInfo);
            this.grpCustomerInfo.Location = new System.Drawing.Point(16, 15);
            this.grpCustomerInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCustomerInfo.Name = "grpCustomerInfo";
            this.grpCustomerInfo.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCustomerInfo.Size = new System.Drawing.Size(1341, 548);
            this.grpCustomerInfo.TabIndex = 0;
            this.grpCustomerInfo.TabStop = false;
            this.grpCustomerInfo.Text = "Customer Details";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.Location = new System.Drawing.Point(131, -2);
            this.lblCustomerName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(166, 20);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Text = "<Customer Name>";
            // 
            // tabCustomerInfo
            // 
            this.tabCustomerInfo.Controls.Add(this.tabContractedItems);
            this.tabCustomerInfo.Controls.Add(this.tabDeliverTo);
            this.tabCustomerInfo.Controls.Add(this.tabDivisions);
            this.tabCustomerInfo.Controls.Add(this.tabInvoicing);
            this.tabCustomerInfo.Controls.Add(this.tabNotesAndStatus);
            this.tabCustomerInfo.Controls.Add(this.tabReferenceDocuments);
            this.tabCustomerInfo.Controls.Add(this.tabReports);
            this.tabCustomerInfo.Location = new System.Drawing.Point(21, 23);
            this.tabCustomerInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabCustomerInfo.Name = "tabCustomerInfo";
            this.tabCustomerInfo.SelectedIndex = 0;
            this.tabCustomerInfo.Size = new System.Drawing.Size(1319, 506);
            this.tabCustomerInfo.TabIndex = 1;
            // 
            // tabContractedItems
            // 
            this.tabContractedItems.Controls.Add(this.grpItemDetails);
            this.tabContractedItems.Location = new System.Drawing.Point(4, 25);
            this.tabContractedItems.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabContractedItems.Name = "tabContractedItems";
            this.tabContractedItems.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabContractedItems.Size = new System.Drawing.Size(1311, 477);
            this.tabContractedItems.TabIndex = 5;
            this.tabContractedItems.Text = "Contracted Items";
            this.tabContractedItems.UseVisualStyleBackColor = true;
            // 
            // grpItemDetails
            // 
            this.grpItemDetails.Controls.Add(this.txtlinenItemCategoryNameLookup);
            this.grpItemDetails.Controls.Add(this.lblLinenCategory);
            this.grpItemDetails.Controls.Add(this.cboCustomerItemsDivision);
            this.grpItemDetails.Controls.Add(this.tlpRowLable);
            this.grpItemDetails.Controls.Add(this.dgvItemDetails);
            this.grpItemDetails.Controls.Add(this.customLabel13);
            this.grpItemDetails.Controls.Add(this.cboBillingMethod);
            this.grpItemDetails.Controls.Add(this.customLabel11);
            this.grpItemDetails.Controls.Add(this.txtCustomerDivisionLookup);
            this.grpItemDetails.Controls.Add(this.lblCustomerDivision);
            this.grpItemDetails.Controls.Add(this.btnDeleteLinenItemsExpected);
            this.grpItemDetails.Controls.Add(this.btnEditLinenItemsExpected);
            this.grpItemDetails.Controls.Add(this.btnAddLinenItemsExpected);
            this.grpItemDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItemDetails.Location = new System.Drawing.Point(11, 14);
            this.grpItemDetails.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpItemDetails.Name = "grpItemDetails";
            this.grpItemDetails.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpItemDetails.Size = new System.Drawing.Size(1288, 453);
            this.grpItemDetails.TabIndex = 2;
            this.grpItemDetails.TabStop = false;
            this.grpItemDetails.Text = "Filter";
            // 
            // txtlinenItemCategoryNameLookup
            // 
            this.txtlinenItemCategoryNameLookup.BackColor = System.Drawing.Color.White;
            this.txtlinenItemCategoryNameLookup.Division = "";
            this.txtlinenItemCategoryNameLookup.EnsureExists = true;
            this.txtlinenItemCategoryNameLookup.IsDropDownPopulated = false;
            this.txtlinenItemCategoryNameLookup.Location = new System.Drawing.Point(613, 23);
            this.txtlinenItemCategoryNameLookup.LookupDropDownSize = new System.Drawing.Size(423, 190);
            this.txtlinenItemCategoryNameLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtlinenItemCategoryNameLookup.LookupParameter = null;
            this.txtlinenItemCategoryNameLookup.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtlinenItemCategoryNameLookup.MinimumCharsForSearch = 3;
            this.txtlinenItemCategoryNameLookup.Name = "txtlinenItemCategoryNameLookup";
            this.txtlinenItemCategoryNameLookup.ReturnValueColumnIndex = 0;
            this.txtlinenItemCategoryNameLookup.Size = new System.Drawing.Size(243, 23);
            this.txtlinenItemCategoryNameLookup.TabIndex = 41;
            this.txtlinenItemCategoryNameLookup.TabStop = false;
            this.txtlinenItemCategoryNameLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtlinenItemCategoryNameLookup_LookupRecordSelected);
            // 
            // lblLinenCategory
            // 
            this.lblLinenCategory.AutoSize = true;
            this.lblLinenCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLinenCategory.Location = new System.Drawing.Point(443, 26);
            this.lblLinenCategory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLinenCategory.Name = "lblLinenCategory";
            this.lblLinenCategory.Size = new System.Drawing.Size(147, 18);
            this.lblLinenCategory.TabIndex = 40;
            this.lblLinenCategory.Text = "Linen Item Category :";
            // 
            // cboCustomerItemsDivision
            // 
            this.cboCustomerItemsDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerItemsDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerItemsDivision.FormattingEnabled = true;
            this.cboCustomerItemsDivision.Location = new System.Drawing.Point(179, 21);
            this.cboCustomerItemsDivision.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboCustomerItemsDivision.Name = "cboCustomerItemsDivision";
            this.cboCustomerItemsDivision.Size = new System.Drawing.Size(177, 26);
            this.cboCustomerItemsDivision.TabIndex = 39;
            this.cboCustomerItemsDivision.SelectionChangeCommitted += new System.EventHandler(this.cboCustomerItemsDivision_SelectionChangeCommitted);
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(1057, 68);
            this.tlpRowLable.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(252, 26);
            this.tlpRowLable.TabIndex = 9;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(65, 0);
            this.lblRowsOutOf.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(183, 26);
            this.lblRowsOutOf.TabIndex = 3;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvItemDetails
            // 
            this.dgvItemDetails.AllowUserToAddRows = false;
            this.dgvItemDetails.AllowUserToDeleteRows = false;
            this.dgvItemDetails.AllowUserToResizeRows = false;
            this.dgvItemDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvItemDetails.Location = new System.Drawing.Point(13, 103);
            this.dgvItemDetails.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvItemDetails.MultiSelect = false;
            this.dgvItemDetails.Name = "dgvItemDetails";
            this.dgvItemDetails.ReadOnly = true;
            this.dgvItemDetails.RowHeadersVisible = false;
            this.dgvItemDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItemDetails.Size = new System.Drawing.Size(1261, 337);
            this.dgvItemDetails.TabIndex = 7;
            this.dgvItemDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItemDetails_CellContentClick);
            this.dgvItemDetails.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvItemDetails_CellMouseDoubleClick);
            this.dgvItemDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvItemDetails_KeyDown);
            this.dgvItemDetails.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvItemDetails_KeyPress);
            // 
            // customLabel13
            // 
            this.customLabel13.AutoSize = true;
            this.customLabel13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel13.ForeColor = System.Drawing.Color.Crimson;
            this.customLabel13.Location = new System.Drawing.Point(35, 414);
            this.customLabel13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel13.Name = "customLabel13";
            this.customLabel13.Size = new System.Drawing.Size(427, 20);
            this.customLabel13.TabIndex = 8;
            this.customLabel13.Text = "Items with zero value won\'t be charged for billing.";
            this.customLabel13.Visible = false;
            // 
            // cboBillingMethod
            // 
            this.cboBillingMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBillingMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboBillingMethod.FormattingEnabled = true;
            this.cboBillingMethod.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10"});
            this.cboBillingMethod.Location = new System.Drawing.Point(1065, 22);
            this.cboBillingMethod.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboBillingMethod.Name = "cboBillingMethod";
            this.cboBillingMethod.Size = new System.Drawing.Size(164, 26);
            this.cboBillingMethod.TabIndex = 3;
            this.cboBillingMethod.SelectionChangeCommitted += new System.EventHandler(this.cboBillingMethod_SelectionChangeCommitted);
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel11.Location = new System.Drawing.Point(935, 25);
            this.customLabel11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(108, 18);
            this.customLabel11.TabIndex = 2;
            this.customLabel11.Text = "Billing Method :";
            // 
            // txtCustomerDivisionLookup
            // 
            this.txtCustomerDivisionLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerDivisionLookup.EnsureExists = true;
            this.txtCustomerDivisionLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerDivisionLookup.IsDropDownPopulated = false;
            this.txtCustomerDivisionLookup.Location = new System.Drawing.Point(177, 25);
            this.txtCustomerDivisionLookup.LookupDropDownSize = new System.Drawing.Size(334, 190);
            this.txtCustomerDivisionLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCustomerDivisionLookup.LookupParameter = null;
            this.txtCustomerDivisionLookup.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCustomerDivisionLookup.MaxLength = 30;
            this.txtCustomerDivisionLookup.MinimumCharsForSearch = 0;
            this.txtCustomerDivisionLookup.Name = "txtCustomerDivisionLookup";
            this.txtCustomerDivisionLookup.ReturnValueColumnIndex = 0;
            this.txtCustomerDivisionLookup.Size = new System.Drawing.Size(321, 23);
            this.txtCustomerDivisionLookup.TabIndex = 1;
            this.txtCustomerDivisionLookup.TabStop = false;
            this.txtCustomerDivisionLookup.Visible = false;
            this.txtCustomerDivisionLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtCustomerDivisionLookup_LookupRecordSelected);
            this.txtCustomerDivisionLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustomerDivisionLookup_KeyPress);
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(5, 25);
            this.lblCustomerDivision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(166, 18);
            this.lblCustomerDivision.TabIndex = 0;
            this.lblCustomerDivision.Text = "Customer Cost Center :";
            // 
            // btnDeleteLinenItemsExpected
            // 
            this.btnDeleteLinenItemsExpected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDeleteLinenItemsExpected.Location = new System.Drawing.Point(209, 63);
            this.btnDeleteLinenItemsExpected.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeleteLinenItemsExpected.Name = "btnDeleteLinenItemsExpected";
            this.btnDeleteLinenItemsExpected.Size = new System.Drawing.Size(100, 28);
            this.btnDeleteLinenItemsExpected.TabIndex = 6;
            this.btnDeleteLinenItemsExpected.Text = "Delete";
            this.btnDeleteLinenItemsExpected.Click += new System.EventHandler(this.btnDeleteLinenItemsExpected_Click);
            // 
            // btnEditLinenItemsExpected
            // 
            this.btnEditLinenItemsExpected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditLinenItemsExpected.Location = new System.Drawing.Point(125, 63);
            this.btnEditLinenItemsExpected.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEditLinenItemsExpected.Name = "btnEditLinenItemsExpected";
            this.btnEditLinenItemsExpected.Size = new System.Drawing.Size(72, 28);
            this.btnEditLinenItemsExpected.TabIndex = 5;
            this.btnEditLinenItemsExpected.Text = "Edit";
            this.btnEditLinenItemsExpected.Click += new System.EventHandler(this.btnEditLinenItemsExpected_Click);
            // 
            // btnAddLinenItemsExpected
            // 
            this.btnAddLinenItemsExpected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddLinenItemsExpected.Location = new System.Drawing.Point(41, 63);
            this.btnAddLinenItemsExpected.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddLinenItemsExpected.Name = "btnAddLinenItemsExpected";
            this.btnAddLinenItemsExpected.Size = new System.Drawing.Size(72, 28);
            this.btnAddLinenItemsExpected.TabIndex = 4;
            this.btnAddLinenItemsExpected.Text = "Add";
            this.btnAddLinenItemsExpected.Click += new System.EventHandler(this.btnAddLinenItemsExpected_Click);
            // 
            // tabDeliverTo
            // 
            this.tabDeliverTo.Controls.Add(this.grpBillToName);
            this.tabDeliverTo.Controls.Add(this.grpDeliverToName);
            this.tabDeliverTo.Location = new System.Drawing.Point(4, 25);
            this.tabDeliverTo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabDeliverTo.Name = "tabDeliverTo";
            this.tabDeliverTo.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabDeliverTo.Size = new System.Drawing.Size(1311, 477);
            this.tabDeliverTo.TabIndex = 0;
            this.tabDeliverTo.Text = "Physical Addresses";
            this.tabDeliverTo.UseVisualStyleBackColor = true;
            // 
            // grpBillToName
            // 
            this.grpBillToName.Controls.Add(this.lblContactFour);
            this.grpBillToName.Controls.Add(this.txtContactFour);
            this.grpBillToName.Controls.Add(this.lblContactThree);
            this.grpBillToName.Controls.Add(this.txtContactThree);
            this.grpBillToName.Controls.Add(this.customLabel15);
            this.grpBillToName.Controls.Add(this.lblEmail);
            this.grpBillToName.Controls.Add(this.txtEmail);
            this.grpBillToName.Controls.Add(this.customLabel9);
            this.grpBillToName.Controls.Add(this.customLabel8);
            this.grpBillToName.Controls.Add(this.customLabel7);
            this.grpBillToName.Controls.Add(this.customLabel6);
            this.grpBillToName.Controls.Add(this.customLabel5);
            this.grpBillToName.Controls.Add(this.txtBillToName);
            this.grpBillToName.Controls.Add(this.lblBillToName);
            this.grpBillToName.Controls.Add(this.lblAttentionTo);
            this.grpBillToName.Controls.Add(this.txtAttentionTo);
            this.grpBillToName.Controls.Add(this.txtZipCode1);
            this.grpBillToName.Controls.Add(this.cboState1);
            this.grpBillToName.Controls.Add(this.lblZipCode1);
            this.grpBillToName.Controls.Add(this.lblState1);
            this.grpBillToName.Controls.Add(this.lblAddLine2);
            this.grpBillToName.Controls.Add(this.lblCity1);
            this.grpBillToName.Controls.Add(this.txtCity1);
            this.grpBillToName.Controls.Add(this.txtAddLine2);
            this.grpBillToName.Controls.Add(this.txtAddLine1);
            this.grpBillToName.Controls.Add(this.lblAddLine1);
            this.grpBillToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBillToName.Location = new System.Drawing.Point(47, 203);
            this.grpBillToName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBillToName.Name = "grpBillToName";
            this.grpBillToName.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBillToName.Size = new System.Drawing.Size(1207, 244);
            this.grpBillToName.TabIndex = 4;
            this.grpBillToName.TabStop = false;
            this.grpBillToName.Text = "Bill To:";
            // 
            // lblContactFour
            // 
            this.lblContactFour.AutoSize = true;
            this.lblContactFour.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblContactFour.Location = new System.Drawing.Point(355, 202);
            this.lblContactFour.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContactFour.Name = "lblContactFour";
            this.lblContactFour.Size = new System.Drawing.Size(88, 18);
            this.lblContactFour.TabIndex = 24;
            this.lblContactFour.Text = "Contact #2 :";
            this.lblContactFour.Visible = false;
            // 
            // txtContactFour
            // 
            this.txtContactFour.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtContactFour.Location = new System.Drawing.Point(465, 198);
            this.txtContactFour.Margin = new System.Windows.Forms.Padding(0);
            this.txtContactFour.MaxLength = 256;
            this.txtContactFour.Name = "txtContactFour";
            this.txtContactFour.Size = new System.Drawing.Size(156, 24);
            this.txtContactFour.TabIndex = 25;
            this.txtContactFour.Visible = false;
            this.txtContactFour.Leave += new System.EventHandler(this.txtContactFour_Leave);
            // 
            // lblContactThree
            // 
            this.lblContactThree.AutoSize = true;
            this.lblContactThree.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblContactThree.Location = new System.Drawing.Point(53, 202);
            this.lblContactThree.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContactThree.Name = "lblContactThree";
            this.lblContactThree.Size = new System.Drawing.Size(88, 18);
            this.lblContactThree.TabIndex = 22;
            this.lblContactThree.Text = "Contact #1 :";
            this.lblContactThree.Visible = false;
            // 
            // txtContactThree
            // 
            this.txtContactThree.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtContactThree.Location = new System.Drawing.Point(176, 198);
            this.txtContactThree.Margin = new System.Windows.Forms.Padding(0);
            this.txtContactThree.MaxLength = 256;
            this.txtContactThree.Name = "txtContactThree";
            this.txtContactThree.Size = new System.Drawing.Size(156, 24);
            this.txtContactThree.TabIndex = 23;
            this.txtContactThree.Visible = false;
            // 
            // customLabel15
            // 
            this.customLabel15.AutoSize = true;
            this.customLabel15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel15.ForeColor = System.Drawing.Color.Red;
            this.customLabel15.Location = new System.Drawing.Point(301, 96);
            this.customLabel15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel15.Name = "customLabel15";
            this.customLabel15.Size = new System.Drawing.Size(20, 25);
            this.customLabel15.TabIndex = 12;
            this.customLabel15.Text = "*";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmail.Location = new System.Drawing.Point(88, 167);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(53, 18);
            this.lblEmail.TabIndex = 20;
            this.lblEmail.Text = "Email :";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtEmail.Location = new System.Drawing.Point(176, 164);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(0);
            this.txtEmail.MaxLength = 256;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(447, 24);
            this.txtEmail.TabIndex = 21;
            this.txtEmail.Leave += new System.EventHandler(this.txtEmail_Leave);
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(156, 129);
            this.customLabel9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(20, 25);
            this.customLabel9.TabIndex = 18;
            this.customLabel9.Text = "*";
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel8.ForeColor = System.Drawing.Color.Red;
            this.customLabel8.Location = new System.Drawing.Point(527, 96);
            this.customLabel8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(20, 25);
            this.customLabel8.TabIndex = 15;
            this.customLabel8.Text = "*";
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(156, 96);
            this.customLabel7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(20, 25);
            this.customLabel7.TabIndex = 9;
            this.customLabel7.Text = "*";
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel6.ForeColor = System.Drawing.Color.Red;
            this.customLabel6.Location = new System.Drawing.Point(156, 62);
            this.customLabel6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(20, 25);
            this.customLabel6.TabIndex = 4;
            this.customLabel6.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(156, 28);
            this.customLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(20, 25);
            this.customLabel5.TabIndex = 1;
            this.customLabel5.Text = "*";
            // 
            // txtBillToName
            // 
            this.txtBillToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtBillToName.Location = new System.Drawing.Point(176, 28);
            this.txtBillToName.Margin = new System.Windows.Forms.Padding(0);
            this.txtBillToName.MaxLength = 256;
            this.txtBillToName.Name = "txtBillToName";
            this.txtBillToName.Size = new System.Drawing.Size(447, 24);
            this.txtBillToName.TabIndex = 2;
            this.txtBillToName.TextChanged += new System.EventHandler(this.txtBillToName_TextChanged);
            // 
            // lblBillToName
            // 
            this.lblBillToName.AutoSize = true;
            this.lblBillToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBillToName.Location = new System.Drawing.Point(85, 32);
            this.lblBillToName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillToName.Name = "lblBillToName";
            this.lblBillToName.Size = new System.Drawing.Size(56, 18);
            this.lblBillToName.TabIndex = 0;
            this.lblBillToName.Text = "Name :";
            // 
            // lblAttentionTo
            // 
            this.lblAttentionTo.AutoSize = true;
            this.lblAttentionTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAttentionTo.Location = new System.Drawing.Point(45, 133);
            this.lblAttentionTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAttentionTo.Name = "lblAttentionTo";
            this.lblAttentionTo.Size = new System.Drawing.Size(95, 18);
            this.lblAttentionTo.TabIndex = 17;
            this.lblAttentionTo.Text = "Attention To :";
            // 
            // txtAttentionTo
            // 
            this.txtAttentionTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAttentionTo.Location = new System.Drawing.Point(176, 129);
            this.txtAttentionTo.Margin = new System.Windows.Forms.Padding(0);
            this.txtAttentionTo.MaxLength = 256;
            this.txtAttentionTo.Name = "txtAttentionTo";
            this.txtAttentionTo.Size = new System.Drawing.Size(447, 24);
            this.txtAttentionTo.TabIndex = 19;
            this.txtAttentionTo.TextChanged += new System.EventHandler(this.txtAttentionTo_TextChanged);
            // 
            // txtZipCode1
            // 
            this.txtZipCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtZipCode1.Location = new System.Drawing.Point(547, 96);
            this.txtZipCode1.Margin = new System.Windows.Forms.Padding(0);
            this.txtZipCode1.MaxLength = 10;
            this.txtZipCode1.Name = "txtZipCode1";
            this.txtZipCode1.Size = new System.Drawing.Size(76, 24);
            this.txtZipCode1.TabIndex = 16;
            this.txtZipCode1.TextChanged += new System.EventHandler(this.txtZipCode1_TextChanged);
            // 
            // cboState1
            // 
            this.cboState1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboState1.FormattingEnabled = true;
            this.cboState1.Location = new System.Drawing.Point(323, 96);
            this.cboState1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboState1.Name = "cboState1";
            this.cboState1.Size = new System.Drawing.Size(109, 26);
            this.cboState1.TabIndex = 13;
            this.cboState1.SelectedIndexChanged += new System.EventHandler(this.cboState1_SelectedIndexChanged);
            // 
            // lblZipCode1
            // 
            this.lblZipCode1.AutoSize = true;
            this.lblZipCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblZipCode1.Location = new System.Drawing.Point(445, 100);
            this.lblZipCode1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblZipCode1.Name = "lblZipCode1";
            this.lblZipCode1.Size = new System.Drawing.Size(76, 18);
            this.lblZipCode1.TabIndex = 14;
            this.lblZipCode1.Text = "Zip Code :";
            // 
            // lblState1
            // 
            this.lblState1.AutoSize = true;
            this.lblState1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblState1.Location = new System.Drawing.Point(253, 100);
            this.lblState1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblState1.Name = "lblState1";
            this.lblState1.Size = new System.Drawing.Size(50, 18);
            this.lblState1.TabIndex = 11;
            this.lblState1.Text = "State :";
            // 
            // lblAddLine2
            // 
            this.lblAddLine2.AutoSize = true;
            this.lblAddLine2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAddLine2.Location = new System.Drawing.Point(647, 62);
            this.lblAddLine2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddLine2.Name = "lblAddLine2";
            this.lblAddLine2.Size = new System.Drawing.Size(113, 18);
            this.lblAddLine2.TabIndex = 6;
            this.lblAddLine2.Text = "Address Line 2 :";
            // 
            // lblCity1
            // 
            this.lblCity1.AutoSize = true;
            this.lblCity1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCity1.Location = new System.Drawing.Point(105, 100);
            this.lblCity1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCity1.Name = "lblCity1";
            this.lblCity1.Size = new System.Drawing.Size(41, 18);
            this.lblCity1.TabIndex = 8;
            this.lblCity1.Text = "City :";
            // 
            // txtCity1
            // 
            this.txtCity1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCity1.Location = new System.Drawing.Point(176, 96);
            this.txtCity1.Margin = new System.Windows.Forms.Padding(0);
            this.txtCity1.MaxLength = 30;
            this.txtCity1.Name = "txtCity1";
            this.txtCity1.Size = new System.Drawing.Size(68, 24);
            this.txtCity1.TabIndex = 10;
            this.txtCity1.TextChanged += new System.EventHandler(this.txtCity1_TextChanged);
            // 
            // txtAddLine2
            // 
            this.txtAddLine2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAddLine2.Location = new System.Drawing.Point(784, 58);
            this.txtAddLine2.Margin = new System.Windows.Forms.Padding(0);
            this.txtAddLine2.MaxLength = 256;
            this.txtAddLine2.Name = "txtAddLine2";
            this.txtAddLine2.Size = new System.Drawing.Size(407, 24);
            this.txtAddLine2.TabIndex = 7;
            // 
            // txtAddLine1
            // 
            this.txtAddLine1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAddLine1.Location = new System.Drawing.Point(176, 62);
            this.txtAddLine1.Margin = new System.Windows.Forms.Padding(0);
            this.txtAddLine1.MaxLength = 256;
            this.txtAddLine1.Name = "txtAddLine1";
            this.txtAddLine1.Size = new System.Drawing.Size(447, 24);
            this.txtAddLine1.TabIndex = 5;
            this.txtAddLine1.TextChanged += new System.EventHandler(this.txtAddLine1_TextChanged);
            // 
            // lblAddLine1
            // 
            this.lblAddLine1.AutoSize = true;
            this.lblAddLine1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAddLine1.Location = new System.Drawing.Point(23, 65);
            this.lblAddLine1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddLine1.Name = "lblAddLine1";
            this.lblAddLine1.Size = new System.Drawing.Size(113, 18);
            this.lblAddLine1.TabIndex = 3;
            this.lblAddLine1.Text = "Address Line 1 :";
            // 
            // grpDeliverToName
            // 
            this.grpDeliverToName.Controls.Add(this.lblEmailRecipientsCount);
            this.grpDeliverToName.Controls.Add(this.lblEmailRecipients);
            this.grpDeliverToName.Controls.Add(this.lblContactTwo);
            this.grpDeliverToName.Controls.Add(this.txtContactTwo);
            this.grpDeliverToName.Controls.Add(this.lblContactOne);
            this.grpDeliverToName.Controls.Add(this.txtContactOne);
            this.grpDeliverToName.Controls.Add(this.customLabel14);
            this.grpDeliverToName.Controls.Add(this.customLabel4);
            this.grpDeliverToName.Controls.Add(this.customLabel3);
            this.grpDeliverToName.Controls.Add(this.customLabel2);
            this.grpDeliverToName.Controls.Add(this.customLabel1);
            this.grpDeliverToName.Controls.Add(this.txtAddressLine1);
            this.grpDeliverToName.Controls.Add(this.lblAddressLine1);
            this.grpDeliverToName.Controls.Add(this.txtZipCode);
            this.grpDeliverToName.Controls.Add(this.cboState);
            this.grpDeliverToName.Controls.Add(this.lblZipCode);
            this.grpDeliverToName.Controls.Add(this.lblState);
            this.grpDeliverToName.Controls.Add(this.lblAddressLine2);
            this.grpDeliverToName.Controls.Add(this.lblCity);
            this.grpDeliverToName.Controls.Add(this.txtCity);
            this.grpDeliverToName.Controls.Add(this.txtAddressLine2);
            this.grpDeliverToName.Controls.Add(this.txtDeliverToName);
            this.grpDeliverToName.Controls.Add(this.lblDeliverToName);
            this.grpDeliverToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDeliverToName.Location = new System.Drawing.Point(47, 27);
            this.grpDeliverToName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDeliverToName.Name = "grpDeliverToName";
            this.grpDeliverToName.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDeliverToName.Size = new System.Drawing.Size(1207, 169);
            this.grpDeliverToName.TabIndex = 3;
            this.grpDeliverToName.TabStop = false;
            this.grpDeliverToName.Text = "Deliver To:";
            // 
            // lblEmailRecipientsCount
            // 
            this.lblEmailRecipientsCount.AutoSize = true;
            this.lblEmailRecipientsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmailRecipientsCount.Location = new System.Drawing.Point(784, 94);
            this.lblEmailRecipientsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmailRecipientsCount.Name = "lblEmailRecipientsCount";
            this.lblEmailRecipientsCount.Size = new System.Drawing.Size(16, 18);
            this.lblEmailRecipientsCount.TabIndex = 22;
            this.lblEmailRecipientsCount.Text = "0";
            // 
            // lblEmailRecipients
            // 
            this.lblEmailRecipients.AutoSize = true;
            this.lblEmailRecipients.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmailRecipients.Location = new System.Drawing.Point(631, 94);
            this.lblEmailRecipients.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmailRecipients.Name = "lblEmailRecipients";
            this.lblEmailRecipients.Size = new System.Drawing.Size(126, 18);
            this.lblEmailRecipients.TabIndex = 21;
            this.lblEmailRecipients.Text = "Email Recipients :";
            // 
            // lblContactTwo
            // 
            this.lblContactTwo.AutoSize = true;
            this.lblContactTwo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblContactTwo.Location = new System.Drawing.Point(356, 128);
            this.lblContactTwo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContactTwo.Name = "lblContactTwo";
            this.lblContactTwo.Size = new System.Drawing.Size(88, 18);
            this.lblContactTwo.TabIndex = 19;
            this.lblContactTwo.Text = "Contact #2 :";
            this.lblContactTwo.Visible = false;
            // 
            // txtContactTwo
            // 
            this.txtContactTwo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtContactTwo.Location = new System.Drawing.Point(467, 124);
            this.txtContactTwo.Margin = new System.Windows.Forms.Padding(0);
            this.txtContactTwo.MaxLength = 256;
            this.txtContactTwo.Name = "txtContactTwo";
            this.txtContactTwo.Size = new System.Drawing.Size(156, 24);
            this.txtContactTwo.TabIndex = 20;
            this.txtContactTwo.Visible = false;
            // 
            // lblContactOne
            // 
            this.lblContactOne.AutoSize = true;
            this.lblContactOne.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblContactOne.Location = new System.Drawing.Point(53, 128);
            this.lblContactOne.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContactOne.Name = "lblContactOne";
            this.lblContactOne.Size = new System.Drawing.Size(88, 18);
            this.lblContactOne.TabIndex = 17;
            this.lblContactOne.Text = "Contact #1 :";
            this.lblContactOne.Visible = false;
            // 
            // txtContactOne
            // 
            this.txtContactOne.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtContactOne.Location = new System.Drawing.Point(177, 124);
            this.txtContactOne.Margin = new System.Windows.Forms.Padding(0);
            this.txtContactOne.MaxLength = 256;
            this.txtContactOne.Name = "txtContactOne";
            this.txtContactOne.Size = new System.Drawing.Size(156, 24);
            this.txtContactOne.TabIndex = 18;
            this.txtContactOne.Visible = false;
            // 
            // customLabel14
            // 
            this.customLabel14.AutoSize = true;
            this.customLabel14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel14.ForeColor = System.Drawing.Color.Red;
            this.customLabel14.Location = new System.Drawing.Point(301, 90);
            this.customLabel14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel14.Name = "customLabel14";
            this.customLabel14.Size = new System.Drawing.Size(20, 25);
            this.customLabel14.TabIndex = 12;
            this.customLabel14.Text = "*";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(527, 90);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(20, 25);
            this.customLabel4.TabIndex = 15;
            this.customLabel4.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(156, 90);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(20, 25);
            this.customLabel3.TabIndex = 9;
            this.customLabel3.Text = "*";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(156, 57);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(20, 25);
            this.customLabel2.TabIndex = 4;
            this.customLabel2.Text = "*";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(156, 23);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(20, 25);
            this.customLabel1.TabIndex = 1;
            this.customLabel1.Text = "*";
            // 
            // txtAddressLine1
            // 
            this.txtAddressLine1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAddressLine1.Location = new System.Drawing.Point(176, 57);
            this.txtAddressLine1.Margin = new System.Windows.Forms.Padding(0);
            this.txtAddressLine1.MaxLength = 256;
            this.txtAddressLine1.Name = "txtAddressLine1";
            this.txtAddressLine1.Size = new System.Drawing.Size(447, 24);
            this.txtAddressLine1.TabIndex = 5;
            this.txtAddressLine1.TextChanged += new System.EventHandler(this.txtAddressLine1_TextChanged);
            // 
            // lblAddressLine1
            // 
            this.lblAddressLine1.AutoSize = true;
            this.lblAddressLine1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAddressLine1.Location = new System.Drawing.Point(23, 60);
            this.lblAddressLine1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddressLine1.Name = "lblAddressLine1";
            this.lblAddressLine1.Size = new System.Drawing.Size(113, 18);
            this.lblAddressLine1.TabIndex = 3;
            this.lblAddressLine1.Text = "Address Line 1 :";
            // 
            // txtZipCode
            // 
            this.txtZipCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtZipCode.Location = new System.Drawing.Point(547, 90);
            this.txtZipCode.Margin = new System.Windows.Forms.Padding(0);
            this.txtZipCode.MaxLength = 10;
            this.txtZipCode.Name = "txtZipCode";
            this.txtZipCode.Size = new System.Drawing.Size(76, 24);
            this.txtZipCode.TabIndex = 16;
            this.txtZipCode.TextChanged += new System.EventHandler(this.txtZipCode_TextChanged);
            // 
            // cboState
            // 
            this.cboState.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboState.FormattingEnabled = true;
            this.cboState.Location = new System.Drawing.Point(323, 90);
            this.cboState.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboState.Name = "cboState";
            this.cboState.Size = new System.Drawing.Size(109, 26);
            this.cboState.TabIndex = 13;
            this.cboState.SelectedIndexChanged += new System.EventHandler(this.cboState_SelectedIndexChanged);
            // 
            // lblZipCode
            // 
            this.lblZipCode.AutoSize = true;
            this.lblZipCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblZipCode.Location = new System.Drawing.Point(445, 94);
            this.lblZipCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblZipCode.Name = "lblZipCode";
            this.lblZipCode.Size = new System.Drawing.Size(76, 18);
            this.lblZipCode.TabIndex = 14;
            this.lblZipCode.Text = "Zip Code :";
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblState.Location = new System.Drawing.Point(253, 94);
            this.lblState.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(50, 18);
            this.lblState.TabIndex = 11;
            this.lblState.Text = "State :";
            // 
            // lblAddressLine2
            // 
            this.lblAddressLine2.AutoSize = true;
            this.lblAddressLine2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAddressLine2.Location = new System.Drawing.Point(647, 60);
            this.lblAddressLine2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddressLine2.Name = "lblAddressLine2";
            this.lblAddressLine2.Size = new System.Drawing.Size(113, 18);
            this.lblAddressLine2.TabIndex = 6;
            this.lblAddressLine2.Text = "Address Line 2 :";
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCity.Location = new System.Drawing.Point(105, 94);
            this.lblCity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(41, 18);
            this.lblCity.TabIndex = 8;
            this.lblCity.Text = "City :";
            // 
            // txtCity
            // 
            this.txtCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCity.Location = new System.Drawing.Point(176, 90);
            this.txtCity.Margin = new System.Windows.Forms.Padding(0);
            this.txtCity.MaxLength = 30;
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(68, 24);
            this.txtCity.TabIndex = 10;
            this.txtCity.TextChanged += new System.EventHandler(this.txtCity_TextChanged);
            // 
            // txtAddressLine2
            // 
            this.txtAddressLine2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAddressLine2.Location = new System.Drawing.Point(784, 57);
            this.txtAddressLine2.Margin = new System.Windows.Forms.Padding(0);
            this.txtAddressLine2.MaxLength = 256;
            this.txtAddressLine2.Name = "txtAddressLine2";
            this.txtAddressLine2.Size = new System.Drawing.Size(407, 24);
            this.txtAddressLine2.TabIndex = 7;
            // 
            // txtDeliverToName
            // 
            this.txtDeliverToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDeliverToName.Location = new System.Drawing.Point(176, 23);
            this.txtDeliverToName.Margin = new System.Windows.Forms.Padding(0);
            this.txtDeliverToName.MaxLength = 256;
            this.txtDeliverToName.Name = "txtDeliverToName";
            this.txtDeliverToName.Size = new System.Drawing.Size(447, 24);
            this.txtDeliverToName.TabIndex = 2;
            this.txtDeliverToName.TextChanged += new System.EventHandler(this.txtDeliverToName_TextChanged);
            // 
            // lblDeliverToName
            // 
            this.lblDeliverToName.AutoSize = true;
            this.lblDeliverToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDeliverToName.Location = new System.Drawing.Point(85, 27);
            this.lblDeliverToName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeliverToName.Name = "lblDeliverToName";
            this.lblDeliverToName.Size = new System.Drawing.Size(56, 18);
            this.lblDeliverToName.TabIndex = 0;
            this.lblDeliverToName.Text = "Name :";
            // 
            // tabDivisions
            // 
            this.tabDivisions.Controls.Add(this.grpDivisions);
            this.tabDivisions.Location = new System.Drawing.Point(4, 25);
            this.tabDivisions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabDivisions.Name = "tabDivisions";
            this.tabDivisions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabDivisions.Size = new System.Drawing.Size(1311, 477);
            this.tabDivisions.TabIndex = 6;
            this.tabDivisions.Text = "Cost Centers";
            this.tabDivisions.UseVisualStyleBackColor = true;
            // 
            // grpDivisions
            // 
            this.grpDivisions.Controls.Add(this.lblDivNotice);
            this.grpDivisions.Controls.Add(this.btnAddEmailIDs);
            this.grpDivisions.Controls.Add(this.txtDivisionEmail3);
            this.grpDivisions.Controls.Add(this.lblDivisionEmail3);
            this.grpDivisions.Controls.Add(this.txtDivisionEmail2);
            this.grpDivisions.Controls.Add(this.lblDivisionEmail2);
            this.grpDivisions.Controls.Add(this.txtBulkCost);
            this.grpDivisions.Controls.Add(this.dgvDivisions);
            this.grpDivisions.Controls.Add(this.txtDivisionEmail1);
            this.grpDivisions.Controls.Add(this.lblDivisionEmail1);
            this.grpDivisions.Controls.Add(this.lblBulkCost);
            this.grpDivisions.Controls.Add(this.cboDivision);
            this.grpDivisions.Controls.Add(this.lblDivision);
            this.grpDivisions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDivisions.Location = new System.Drawing.Point(67, 16);
            this.grpDivisions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDivisions.Name = "grpDivisions";
            this.grpDivisions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDivisions.Size = new System.Drawing.Size(1236, 441);
            this.grpDivisions.TabIndex = 5;
            this.grpDivisions.TabStop = false;
            // 
            // lblDivNotice
            // 
            this.lblDivNotice.AutoSize = true;
            this.lblDivNotice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDivNotice.ForeColor = System.Drawing.Color.Red;
            this.lblDivNotice.Location = new System.Drawing.Point(63, 43);
            this.lblDivNotice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivNotice.Name = "lblDivNotice";
            this.lblDivNotice.Size = new System.Drawing.Size(1081, 20);
            this.lblDivNotice.TabIndex = 12;
            this.lblDivNotice.Text = "Adding email ids and different bill to information to divisions can not be done i" +
    "n create mode. Please save current information and edit customer.";
            // 
            // btnAddEmailIDs
            // 
            this.btnAddEmailIDs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddEmailIDs.Location = new System.Drawing.Point(2113, 364);
            this.btnAddEmailIDs.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddEmailIDs.Name = "btnAddEmailIDs";
            this.btnAddEmailIDs.Size = new System.Drawing.Size(167, 28);
            this.btnAddEmailIDs.TabIndex = 11;
            this.btnAddEmailIDs.Text = "&Add Email IDs";
            this.btnAddEmailIDs.Visible = false;
            this.btnAddEmailIDs.Click += new System.EventHandler(this.btnAddEmailIDs_Click);
            // 
            // txtDivisionEmail3
            // 
            this.txtDivisionEmail3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDivisionEmail3.Location = new System.Drawing.Point(1432, 367);
            this.txtDivisionEmail3.Margin = new System.Windows.Forms.Padding(0);
            this.txtDivisionEmail3.MaxLength = 256;
            this.txtDivisionEmail3.Name = "txtDivisionEmail3";
            this.txtDivisionEmail3.Size = new System.Drawing.Size(636, 24);
            this.txtDivisionEmail3.TabIndex = 10;
            this.txtDivisionEmail3.Visible = false;
            this.txtDivisionEmail3.TextChanged += new System.EventHandler(this.txtDivisionEmail3_TextChanged);
            this.txtDivisionEmail3.Leave += new System.EventHandler(this.txtDivisionEmail3_Leave);
            // 
            // lblDivisionEmail3
            // 
            this.lblDivisionEmail3.AutoSize = true;
            this.lblDivisionEmail3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivisionEmail3.Location = new System.Drawing.Point(1291, 370);
            this.lblDivisionEmail3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivisionEmail3.Name = "lblDivisionEmail3";
            this.lblDivisionEmail3.Size = new System.Drawing.Size(124, 18);
            this.lblDivisionEmail3.TabIndex = 9;
            this.lblDivisionEmail3.Text = "E-mail Address3 :";
            this.lblDivisionEmail3.Visible = false;
            // 
            // txtDivisionEmail2
            // 
            this.txtDivisionEmail2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDivisionEmail2.Location = new System.Drawing.Point(1432, 327);
            this.txtDivisionEmail2.Margin = new System.Windows.Forms.Padding(0);
            this.txtDivisionEmail2.MaxLength = 256;
            this.txtDivisionEmail2.Name = "txtDivisionEmail2";
            this.txtDivisionEmail2.Size = new System.Drawing.Size(636, 24);
            this.txtDivisionEmail2.TabIndex = 8;
            this.txtDivisionEmail2.Visible = false;
            this.txtDivisionEmail2.TextChanged += new System.EventHandler(this.txtDivisionEmail2_TextChanged);
            // 
            // lblDivisionEmail2
            // 
            this.lblDivisionEmail2.AutoSize = true;
            this.lblDivisionEmail2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivisionEmail2.Location = new System.Drawing.Point(1291, 331);
            this.lblDivisionEmail2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivisionEmail2.Name = "lblDivisionEmail2";
            this.lblDivisionEmail2.Size = new System.Drawing.Size(124, 18);
            this.lblDivisionEmail2.TabIndex = 7;
            this.lblDivisionEmail2.Text = "E-mail Address2 :";
            this.lblDivisionEmail2.Visible = false;
            // 
            // txtBulkCost
            // 
            this.txtBulkCost.DecimalAfter = 4;
            this.txtBulkCost.DecimalBefore = 0;
            this.txtBulkCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBulkCost.Location = new System.Drawing.Point(629, 336);
            this.txtBulkCost.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBulkCost.Name = "txtBulkCost";
            this.txtBulkCost.Size = new System.Drawing.Size(141, 23);
            this.txtBulkCost.TabIndex = 4;
            this.txtBulkCost.Text = "0.0000";
            this.txtBulkCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtBulkCost.TextChanged += new System.EventHandler(this.txtBulkCost_TextChanged);
            // 
            // dgvDivisions
            // 
            this.dgvDivisions.AllowUserToAddRows = false;
            this.dgvDivisions.AllowUserToDeleteRows = false;
            this.dgvDivisions.AllowUserToResizeRows = false;
            this.dgvDivisions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDivisions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvDivisions.Location = new System.Drawing.Point(27, 78);
            this.dgvDivisions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvDivisions.MultiSelect = false;
            this.dgvDivisions.Name = "dgvDivisions";
            this.dgvDivisions.RowHeadersVisible = false;
            this.dgvDivisions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDivisions.Size = new System.Drawing.Size(1180, 244);
            this.dgvDivisions.TabIndex = 1;
            this.dgvDivisions.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDivisions_CellClick);
            this.dgvDivisions.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDivisions_CellContentClick);
            this.dgvDivisions.SelectionChanged += new System.EventHandler(this.dgvDivisions_SelectionChanged);
            // 
            // txtDivisionEmail1
            // 
            this.txtDivisionEmail1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDivisionEmail1.Location = new System.Drawing.Point(1432, 288);
            this.txtDivisionEmail1.Margin = new System.Windows.Forms.Padding(0);
            this.txtDivisionEmail1.MaxLength = 256;
            this.txtDivisionEmail1.Name = "txtDivisionEmail1";
            this.txtDivisionEmail1.Size = new System.Drawing.Size(636, 24);
            this.txtDivisionEmail1.TabIndex = 6;
            this.txtDivisionEmail1.Visible = false;
            this.txtDivisionEmail1.TextChanged += new System.EventHandler(this.txtDivisionEmail_TextChanged);
            this.txtDivisionEmail1.Leave += new System.EventHandler(this.txtDivisionEmail_Leave);
            // 
            // lblDivisionEmail1
            // 
            this.lblDivisionEmail1.AutoSize = true;
            this.lblDivisionEmail1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivisionEmail1.Location = new System.Drawing.Point(1291, 292);
            this.lblDivisionEmail1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivisionEmail1.Name = "lblDivisionEmail1";
            this.lblDivisionEmail1.Size = new System.Drawing.Size(124, 18);
            this.lblDivisionEmail1.TabIndex = 5;
            this.lblDivisionEmail1.Text = "E-mail Address1 :";
            this.lblDivisionEmail1.Visible = false;
            // 
            // lblBulkCost
            // 
            this.lblBulkCost.AutoSize = true;
            this.lblBulkCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBulkCost.Location = new System.Drawing.Point(396, 340);
            this.lblBulkCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBulkCost.Name = "lblBulkCost";
            this.lblBulkCost.Size = new System.Drawing.Size(208, 18);
            this.lblBulkCost.TabIndex = 3;
            this.lblBulkCost.Text = "Bulk Per Lb. Process Charge :";
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10"});
            this.cboDivision.Location = new System.Drawing.Point(404, 388);
            this.cboDivision.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(211, 26);
            this.cboDivision.TabIndex = 2;
            this.cboDivision.Visible = false;
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(325, 391);
            this.lblDivision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(68, 18);
            this.lblDivision.TabIndex = 1;
            this.lblDivision.Text = "Division :";
            this.lblDivision.Visible = false;
            // 
            // tabInvoicing
            // 
            this.tabInvoicing.Controls.Add(this.btnApplyAncillaryCharges);
            this.tabInvoicing.Controls.Add(this.grpInvoiceInformation);
            this.tabInvoicing.Location = new System.Drawing.Point(4, 25);
            this.tabInvoicing.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabInvoicing.Name = "tabInvoicing";
            this.tabInvoicing.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabInvoicing.Size = new System.Drawing.Size(1311, 477);
            this.tabInvoicing.TabIndex = 3;
            this.tabInvoicing.Text = "Invoicing";
            this.tabInvoicing.UseVisualStyleBackColor = true;
            // 
            // btnApplyAncillaryCharges
            // 
            this.btnApplyAncillaryCharges.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnApplyAncillaryCharges.Location = new System.Drawing.Point(517, 281);
            this.btnApplyAncillaryCharges.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnApplyAncillaryCharges.Name = "btnApplyAncillaryCharges";
            this.btnApplyAncillaryCharges.Size = new System.Drawing.Size(241, 52);
            this.btnApplyAncillaryCharges.TabIndex = 9;
            this.btnApplyAncillaryCharges.Text = "Apply Ancillary Charges";
            this.btnApplyAncillaryCharges.Click += new System.EventHandler(this.btnApplyAncillaryCharges_Click);
            // 
            // grpInvoiceInformation
            // 
            this.grpInvoiceInformation.Controls.Add(this.lblSpiltBilling);
            this.grpInvoiceInformation.Controls.Add(this.btnUpdateInvoiceInformation);
            this.grpInvoiceInformation.Controls.Add(this.lblNumberofDaysValue);
            this.grpInvoiceInformation.Controls.Add(this.lblStartDayValue);
            this.grpInvoiceInformation.Controls.Add(this.lblInvoiceFrequencyValue);
            this.grpInvoiceInformation.Controls.Add(this.chkSplitBilling);
            this.grpInvoiceInformation.Controls.Add(this.lblNumberofDays);
            this.grpInvoiceInformation.Controls.Add(this.lblInvoiceFrequency);
            this.grpInvoiceInformation.Controls.Add(this.lblStartDay);
            this.grpInvoiceInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInvoiceInformation.Location = new System.Drawing.Point(296, 154);
            this.grpInvoiceInformation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpInvoiceInformation.Name = "grpInvoiceInformation";
            this.grpInvoiceInformation.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpInvoiceInformation.Size = new System.Drawing.Size(683, 90);
            this.grpInvoiceInformation.TabIndex = 6;
            this.grpInvoiceInformation.TabStop = false;
            // 
            // lblSpiltBilling
            // 
            this.lblSpiltBilling.AutoSize = true;
            this.lblSpiltBilling.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSpiltBilling.Location = new System.Drawing.Point(17, 59);
            this.lblSpiltBilling.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSpiltBilling.Name = "lblSpiltBilling";
            this.lblSpiltBilling.Size = new System.Drawing.Size(126, 18);
            this.lblSpiltBilling.TabIndex = 4;
            this.lblSpiltBilling.Text = "Split-week Billing :";
            // 
            // btnUpdateInvoiceInformation
            // 
            this.btnUpdateInvoiceInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUpdateInvoiceInformation.Location = new System.Drawing.Point(523, 23);
            this.btnUpdateInvoiceInformation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdateInvoiceInformation.Name = "btnUpdateInvoiceInformation";
            this.btnUpdateInvoiceInformation.Size = new System.Drawing.Size(115, 52);
            this.btnUpdateInvoiceInformation.TabIndex = 8;
            this.btnUpdateInvoiceInformation.Text = "Edit";
            this.btnUpdateInvoiceInformation.Click += new System.EventHandler(this.btnUpdateInvoiceInformation_Click);
            this.btnUpdateInvoiceInformation.Leave += new System.EventHandler(this.btnUpdateInvoiceInformation_Leave);
            // 
            // lblNumberofDaysValue
            // 
            this.lblNumberofDaysValue.AutoSize = true;
            this.lblNumberofDaysValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNumberofDaysValue.Location = new System.Drawing.Point(427, 59);
            this.lblNumberofDaysValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumberofDaysValue.Name = "lblNumberofDaysValue";
            this.lblNumberofDaysValue.Size = new System.Drawing.Size(16, 18);
            this.lblNumberofDaysValue.TabIndex = 7;
            this.lblNumberofDaysValue.Text = "0";
            this.lblNumberofDaysValue.Visible = false;
            // 
            // lblStartDayValue
            // 
            this.lblStartDayValue.AutoSize = true;
            this.lblStartDayValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStartDayValue.Location = new System.Drawing.Point(427, 30);
            this.lblStartDayValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStartDayValue.Name = "lblStartDayValue";
            this.lblStartDayValue.Size = new System.Drawing.Size(16, 18);
            this.lblStartDayValue.TabIndex = 3;
            this.lblStartDayValue.Text = "0";
            // 
            // lblInvoiceFrequencyValue
            // 
            this.lblInvoiceFrequencyValue.AutoSize = true;
            this.lblInvoiceFrequencyValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblInvoiceFrequencyValue.Location = new System.Drawing.Point(175, 30);
            this.lblInvoiceFrequencyValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvoiceFrequencyValue.Name = "lblInvoiceFrequencyValue";
            this.lblInvoiceFrequencyValue.Size = new System.Drawing.Size(16, 18);
            this.lblInvoiceFrequencyValue.TabIndex = 1;
            this.lblInvoiceFrequencyValue.Text = "0";
            // 
            // chkSplitBilling
            // 
            this.chkSplitBilling.AutoSize = true;
            this.chkSplitBilling.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkSplitBilling.Enabled = false;
            this.chkSplitBilling.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkSplitBilling.Location = new System.Drawing.Point(175, 59);
            this.chkSplitBilling.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkSplitBilling.Name = "chkSplitBilling";
            this.chkSplitBilling.Size = new System.Drawing.Size(18, 17);
            this.chkSplitBilling.TabIndex = 5;
            this.chkSplitBilling.UseVisualStyleBackColor = true;
            // 
            // lblNumberofDays
            // 
            this.lblNumberofDays.AutoSize = true;
            this.lblNumberofDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNumberofDays.Location = new System.Drawing.Point(276, 59);
            this.lblNumberofDays.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumberofDays.Name = "lblNumberofDays";
            this.lblNumberofDays.Size = new System.Drawing.Size(127, 18);
            this.lblNumberofDays.TabIndex = 6;
            this.lblNumberofDays.Text = "Number Of Days :";
            this.lblNumberofDays.Visible = false;
            // 
            // lblInvoiceFrequency
            // 
            this.lblInvoiceFrequency.AutoSize = true;
            this.lblInvoiceFrequency.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblInvoiceFrequency.Location = new System.Drawing.Point(12, 30);
            this.lblInvoiceFrequency.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvoiceFrequency.Name = "lblInvoiceFrequency";
            this.lblInvoiceFrequency.Size = new System.Drawing.Size(135, 18);
            this.lblInvoiceFrequency.TabIndex = 0;
            this.lblInvoiceFrequency.Text = "Invoice Frequency :";
            // 
            // lblStartDay
            // 
            this.lblStartDay.AutoSize = true;
            this.lblStartDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStartDay.Location = new System.Drawing.Point(331, 30);
            this.lblStartDay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStartDay.Name = "lblStartDay";
            this.lblStartDay.Size = new System.Drawing.Size(77, 18);
            this.lblStartDay.TabIndex = 2;
            this.lblStartDay.Text = "Start Day :";
            // 
            // tabNotesAndStatus
            // 
            this.tabNotesAndStatus.Controls.Add(this.grpLinenDetails);
            this.tabNotesAndStatus.Controls.Add(this.grpNotesAndStatus);
            this.tabNotesAndStatus.Location = new System.Drawing.Point(4, 25);
            this.tabNotesAndStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabNotesAndStatus.Name = "tabNotesAndStatus";
            this.tabNotesAndStatus.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabNotesAndStatus.Size = new System.Drawing.Size(1311, 477);
            this.tabNotesAndStatus.TabIndex = 2;
            this.tabNotesAndStatus.Text = "General";
            this.tabNotesAndStatus.UseVisualStyleBackColor = true;
            // 
            // grpLinenDetails
            // 
            this.grpLinenDetails.Controls.Add(this.txtRoomsQty);
            this.grpLinenDetails.Controls.Add(this.customLabel18);
            this.grpLinenDetails.Controls.Add(this.groupBox1);
            this.grpLinenDetails.Controls.Add(this.customLabel16);
            this.grpLinenDetails.Controls.Add(this.starCustomerAbbreviation);
            this.grpLinenDetails.Controls.Add(this.txtCustomerAbbreviation);
            this.grpLinenDetails.Controls.Add(this.lblAbbreviation);
            this.grpLinenDetails.Controls.Add(this.txtEmailISReports);
            this.grpLinenDetails.Controls.Add(this.cboEmailISReports);
            this.grpLinenDetails.Controls.Add(this.lblEmailISReports);
            this.grpLinenDetails.Controls.Add(this.txtPreferredCartColor5);
            this.grpLinenDetails.Controls.Add(this.txtPreferredCartColor4);
            this.grpLinenDetails.Controls.Add(this.txtPreferredCartColor3);
            this.grpLinenDetails.Controls.Add(this.txtPreferredCartColor2);
            this.grpLinenDetails.Controls.Add(this.txtPreferredCartColor1);
            this.grpLinenDetails.Controls.Add(this.lblSuppressAllWtInfoOnDMReprort);
            this.grpLinenDetails.Controls.Add(this.chkSuppressAllWtInfoOnDMReprort);
            this.grpLinenDetails.Controls.Add(this.cboPreferredCartColor5);
            this.grpLinenDetails.Controls.Add(this.lblPreferredCartColor5);
            this.grpLinenDetails.Controls.Add(this.cboPreferredCartColor4);
            this.grpLinenDetails.Controls.Add(this.lblPreferredCartColor4);
            this.grpLinenDetails.Controls.Add(this.cboPreferredCartColor2);
            this.grpLinenDetails.Controls.Add(this.lblPreferredCartColor2);
            this.grpLinenDetails.Controls.Add(this.cboPreferredCartColor3);
            this.grpLinenDetails.Controls.Add(this.lblPreferredCartColor3);
            this.grpLinenDetails.Controls.Add(this.cboPreferredCartColor1);
            this.grpLinenDetails.Controls.Add(this.lblPreferredCartColor1);
            this.grpLinenDetails.Controls.Add(this.grpReasonabilityTest);
            this.grpLinenDetails.Controls.Add(this.lblReasonabilityTest);
            this.grpLinenDetails.Controls.Add(this.txtMaxWeightPerCart);
            this.grpLinenDetails.Controls.Add(this.customLabel12);
            this.grpLinenDetails.Controls.Add(this.lblMaxWeightPerCart);
            this.grpLinenDetails.Controls.Add(this.grpSoiledLinenToArriveSorted);
            this.grpLinenDetails.Controls.Add(this.lblSoiledLinenToArriveSorted);
            this.grpLinenDetails.Controls.Add(this.txtSortingChargesPerHour);
            this.grpLinenDetails.Controls.Add(this.starSortingCharges);
            this.grpLinenDetails.Controls.Add(this.lblSortingChargesPerHour);
            this.grpLinenDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLinenDetails.Location = new System.Drawing.Point(8, 7);
            this.grpLinenDetails.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpLinenDetails.Name = "grpLinenDetails";
            this.grpLinenDetails.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpLinenDetails.Size = new System.Drawing.Size(1275, 304);
            this.grpLinenDetails.TabIndex = 7;
            this.grpLinenDetails.TabStop = false;
            // 
            // txtRoomsQty
            // 
            this.txtRoomsQty.Location = new System.Drawing.Point(343, 261);
            this.txtRoomsQty.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRoomsQty.Name = "txtRoomsQty";
            this.txtRoomsQty.Size = new System.Drawing.Size(132, 23);
            this.txtRoomsQty.TabIndex = 40;
            this.txtRoomsQty.Text = "0";
            this.txtRoomsQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel18
            // 
            this.customLabel18.AutoSize = true;
            this.customLabel18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel18.Location = new System.Drawing.Point(228, 263);
            this.customLabel18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel18.Name = "customLabel18";
            this.customLabel18.Size = new System.Drawing.Size(93, 18);
            this.customLabel18.TabIndex = 39;
            this.customLabel18.Text = "Rooms Qty :";
            this.customLabel18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdo_General_LinenConditionFullySorted);
            this.groupBox1.Controls.Add(this.rdo_General_LinenConditionHalfSorted);
            this.groupBox1.Controls.Add(this.rdo_General_LinenConditionUnsorted);
            this.groupBox1.Location = new System.Drawing.Point(343, 22);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(355, 44);
            this.groupBox1.TabIndex = 38;
            this.groupBox1.TabStop = false;
            // 
            // rdo_General_LinenConditionFullySorted
            // 
            this.rdo_General_LinenConditionFullySorted.AutoSize = true;
            this.rdo_General_LinenConditionFullySorted.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_General_LinenConditionFullySorted.Location = new System.Drawing.Point(232, 14);
            this.rdo_General_LinenConditionFullySorted.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdo_General_LinenConditionFullySorted.Name = "rdo_General_LinenConditionFullySorted";
            this.rdo_General_LinenConditionFullySorted.Size = new System.Drawing.Size(105, 22);
            this.rdo_General_LinenConditionFullySorted.TabIndex = 2;
            this.rdo_General_LinenConditionFullySorted.Text = "Fully sorted";
            this.rdo_General_LinenConditionFullySorted.UseVisualStyleBackColor = true;
            // 
            // rdo_General_LinenConditionHalfSorted
            // 
            this.rdo_General_LinenConditionHalfSorted.AutoSize = true;
            this.rdo_General_LinenConditionHalfSorted.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_General_LinenConditionHalfSorted.Location = new System.Drawing.Point(112, 14);
            this.rdo_General_LinenConditionHalfSorted.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdo_General_LinenConditionHalfSorted.Name = "rdo_General_LinenConditionHalfSorted";
            this.rdo_General_LinenConditionHalfSorted.Size = new System.Drawing.Size(101, 22);
            this.rdo_General_LinenConditionHalfSorted.TabIndex = 1;
            this.rdo_General_LinenConditionHalfSorted.Text = "Half sorted";
            this.rdo_General_LinenConditionHalfSorted.UseVisualStyleBackColor = true;
            // 
            // rdo_General_LinenConditionUnsorted
            // 
            this.rdo_General_LinenConditionUnsorted.AutoSize = true;
            this.rdo_General_LinenConditionUnsorted.Checked = true;
            this.rdo_General_LinenConditionUnsorted.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_General_LinenConditionUnsorted.Location = new System.Drawing.Point(5, 14);
            this.rdo_General_LinenConditionUnsorted.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdo_General_LinenConditionUnsorted.Name = "rdo_General_LinenConditionUnsorted";
            this.rdo_General_LinenConditionUnsorted.Size = new System.Drawing.Size(90, 22);
            this.rdo_General_LinenConditionUnsorted.TabIndex = 0;
            this.rdo_General_LinenConditionUnsorted.TabStop = true;
            this.rdo_General_LinenConditionUnsorted.Text = "Unsorted";
            this.rdo_General_LinenConditionUnsorted.UseVisualStyleBackColor = true;
            // 
            // customLabel16
            // 
            this.customLabel16.AutoSize = true;
            this.customLabel16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel16.Location = new System.Drawing.Point(36, 38);
            this.customLabel16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel16.Name = "customLabel16";
            this.customLabel16.Size = new System.Drawing.Size(261, 18);
            this.customLabel16.TabIndex = 37;
            this.customLabel16.Text = "Expected soiled linen arrival condition :";
            this.customLabel16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // starCustomerAbbreviation
            // 
            this.starCustomerAbbreviation.AutoSize = true;
            this.starCustomerAbbreviation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.starCustomerAbbreviation.ForeColor = System.Drawing.Color.Red;
            this.starCustomerAbbreviation.Location = new System.Drawing.Point(960, 220);
            this.starCustomerAbbreviation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.starCustomerAbbreviation.Name = "starCustomerAbbreviation";
            this.starCustomerAbbreviation.Size = new System.Drawing.Size(20, 25);
            this.starCustomerAbbreviation.TabIndex = 36;
            this.starCustomerAbbreviation.Text = "*";
            // 
            // txtCustomerAbbreviation
            // 
            this.txtCustomerAbbreviation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCustomerAbbreviation.Location = new System.Drawing.Point(993, 219);
            this.txtCustomerAbbreviation.Margin = new System.Windows.Forms.Padding(0);
            this.txtCustomerAbbreviation.MaxLength = 6;
            this.txtCustomerAbbreviation.Name = "txtCustomerAbbreviation";
            this.txtCustomerAbbreviation.Size = new System.Drawing.Size(180, 24);
            this.txtCustomerAbbreviation.TabIndex = 35;
            // 
            // lblAbbreviation
            // 
            this.lblAbbreviation.AutoSize = true;
            this.lblAbbreviation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAbbreviation.Location = new System.Drawing.Point(859, 217);
            this.lblAbbreviation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAbbreviation.Name = "lblAbbreviation";
            this.lblAbbreviation.Size = new System.Drawing.Size(96, 18);
            this.lblAbbreviation.TabIndex = 34;
            this.lblAbbreviation.Text = "Abbreviation :";
            // 
            // txtEmailISReports
            // 
            this.txtEmailISReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailISReports.Location = new System.Drawing.Point(343, 224);
            this.txtEmailISReports.Margin = new System.Windows.Forms.Padding(0);
            this.txtEmailISReports.MaxLength = 256;
            this.txtEmailISReports.Name = "txtEmailISReports";
            this.txtEmailISReports.ReadOnly = true;
            this.txtEmailISReports.Size = new System.Drawing.Size(153, 26);
            this.txtEmailISReports.TabIndex = 30;
            // 
            // cboEmailISReports
            // 
            this.cboEmailISReports.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmailISReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboEmailISReports.FormattingEnabled = true;
            this.cboEmailISReports.Items.AddRange(new object[] {
            "Enable",
            "Disable"});
            this.cboEmailISReports.Location = new System.Drawing.Point(343, 223);
            this.cboEmailISReports.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboEmailISReports.Name = "cboEmailISReports";
            this.cboEmailISReports.Size = new System.Drawing.Size(180, 26);
            this.cboEmailISReports.TabIndex = 29;
            this.cboEmailISReports.SelectionChangeCommitted += new System.EventHandler(this.cboEmailISReports_SelectionChangeCommitted);
            // 
            // lblEmailISReports
            // 
            this.lblEmailISReports.AutoSize = true;
            this.lblEmailISReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmailISReports.Location = new System.Drawing.Point(195, 225);
            this.lblEmailISReports.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmailISReports.Name = "lblEmailISReports";
            this.lblEmailISReports.Size = new System.Drawing.Size(121, 18);
            this.lblEmailISReports.TabIndex = 27;
            this.lblEmailISReports.Text = "Email IS reports :";
            // 
            // txtPreferredCartColor5
            // 
            this.txtPreferredCartColor5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreferredCartColor5.Location = new System.Drawing.Point(343, 187);
            this.txtPreferredCartColor5.Margin = new System.Windows.Forms.Padding(0);
            this.txtPreferredCartColor5.MaxLength = 256;
            this.txtPreferredCartColor5.Name = "txtPreferredCartColor5";
            this.txtPreferredCartColor5.ReadOnly = true;
            this.txtPreferredCartColor5.Size = new System.Drawing.Size(153, 26);
            this.txtPreferredCartColor5.TabIndex = 26;
            // 
            // txtPreferredCartColor4
            // 
            this.txtPreferredCartColor4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreferredCartColor4.Location = new System.Drawing.Point(993, 143);
            this.txtPreferredCartColor4.Margin = new System.Windows.Forms.Padding(0);
            this.txtPreferredCartColor4.MaxLength = 256;
            this.txtPreferredCartColor4.Name = "txtPreferredCartColor4";
            this.txtPreferredCartColor4.ReadOnly = true;
            this.txtPreferredCartColor4.Size = new System.Drawing.Size(153, 26);
            this.txtPreferredCartColor4.TabIndex = 25;
            // 
            // txtPreferredCartColor3
            // 
            this.txtPreferredCartColor3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreferredCartColor3.Location = new System.Drawing.Point(343, 150);
            this.txtPreferredCartColor3.Margin = new System.Windows.Forms.Padding(0);
            this.txtPreferredCartColor3.MaxLength = 256;
            this.txtPreferredCartColor3.Name = "txtPreferredCartColor3";
            this.txtPreferredCartColor3.ReadOnly = true;
            this.txtPreferredCartColor3.Size = new System.Drawing.Size(153, 26);
            this.txtPreferredCartColor3.TabIndex = 24;
            // 
            // txtPreferredCartColor2
            // 
            this.txtPreferredCartColor2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreferredCartColor2.Location = new System.Drawing.Point(993, 103);
            this.txtPreferredCartColor2.Margin = new System.Windows.Forms.Padding(0);
            this.txtPreferredCartColor2.MaxLength = 256;
            this.txtPreferredCartColor2.Name = "txtPreferredCartColor2";
            this.txtPreferredCartColor2.ReadOnly = true;
            this.txtPreferredCartColor2.Size = new System.Drawing.Size(153, 26);
            this.txtPreferredCartColor2.TabIndex = 23;
            // 
            // txtPreferredCartColor1
            // 
            this.txtPreferredCartColor1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreferredCartColor1.Location = new System.Drawing.Point(343, 114);
            this.txtPreferredCartColor1.Margin = new System.Windows.Forms.Padding(0);
            this.txtPreferredCartColor1.MaxLength = 256;
            this.txtPreferredCartColor1.Name = "txtPreferredCartColor1";
            this.txtPreferredCartColor1.ReadOnly = true;
            this.txtPreferredCartColor1.Size = new System.Drawing.Size(153, 26);
            this.txtPreferredCartColor1.TabIndex = 22;
            // 
            // lblSuppressAllWtInfoOnDMReprort
            // 
            this.lblSuppressAllWtInfoOnDMReprort.AutoSize = true;
            this.lblSuppressAllWtInfoOnDMReprort.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSuppressAllWtInfoOnDMReprort.Location = new System.Drawing.Point(701, 185);
            this.lblSuppressAllWtInfoOnDMReprort.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSuppressAllWtInfoOnDMReprort.Name = "lblSuppressAllWtInfoOnDMReprort";
            this.lblSuppressAllWtInfoOnDMReprort.Size = new System.Drawing.Size(244, 18);
            this.lblSuppressAllWtInfoOnDMReprort.TabIndex = 20;
            this.lblSuppressAllWtInfoOnDMReprort.Text = "Suppress All Wt Info On DM report :";
            // 
            // chkSuppressAllWtInfoOnDMReprort
            // 
            this.chkSuppressAllWtInfoOnDMReprort.AutoSize = true;
            this.chkSuppressAllWtInfoOnDMReprort.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkSuppressAllWtInfoOnDMReprort.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkSuppressAllWtInfoOnDMReprort.Location = new System.Drawing.Point(1008, 188);
            this.chkSuppressAllWtInfoOnDMReprort.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkSuppressAllWtInfoOnDMReprort.Name = "chkSuppressAllWtInfoOnDMReprort";
            this.chkSuppressAllWtInfoOnDMReprort.Size = new System.Drawing.Size(18, 17);
            this.chkSuppressAllWtInfoOnDMReprort.TabIndex = 21;
            this.chkSuppressAllWtInfoOnDMReprort.UseVisualStyleBackColor = true;
            // 
            // cboPreferredCartColor5
            // 
            this.cboPreferredCartColor5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPreferredCartColor5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPreferredCartColor5.FormattingEnabled = true;
            this.cboPreferredCartColor5.Location = new System.Drawing.Point(343, 187);
            this.cboPreferredCartColor5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPreferredCartColor5.Name = "cboPreferredCartColor5";
            this.cboPreferredCartColor5.Size = new System.Drawing.Size(180, 26);
            this.cboPreferredCartColor5.TabIndex = 19;
            this.cboPreferredCartColor5.SelectionChangeCommitted += new System.EventHandler(this.cboPreferredCartColor5_SelectionChangeCommitted);
            this.cboPreferredCartColor5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboPreferredCartColor5_KeyPress);
            // 
            // lblPreferredCartColor5
            // 
            this.lblPreferredCartColor5.AutoSize = true;
            this.lblPreferredCartColor5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPreferredCartColor5.Location = new System.Drawing.Point(157, 191);
            this.lblPreferredCartColor5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPreferredCartColor5.Name = "lblPreferredCartColor5";
            this.lblPreferredCartColor5.Size = new System.Drawing.Size(158, 18);
            this.lblPreferredCartColor5.TabIndex = 18;
            this.lblPreferredCartColor5.Text = "Preferred Cart Color5 :";
            // 
            // cboPreferredCartColor4
            // 
            this.cboPreferredCartColor4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPreferredCartColor4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPreferredCartColor4.FormattingEnabled = true;
            this.cboPreferredCartColor4.Location = new System.Drawing.Point(993, 143);
            this.cboPreferredCartColor4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPreferredCartColor4.Name = "cboPreferredCartColor4";
            this.cboPreferredCartColor4.Size = new System.Drawing.Size(180, 26);
            this.cboPreferredCartColor4.TabIndex = 17;
            this.cboPreferredCartColor4.SelectionChangeCommitted += new System.EventHandler(this.cboPreferredCartColor4_SelectionChangeCommitted);
            this.cboPreferredCartColor4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboPreferredCartColor4_KeyPress);
            // 
            // lblPreferredCartColor4
            // 
            this.lblPreferredCartColor4.AutoSize = true;
            this.lblPreferredCartColor4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPreferredCartColor4.Location = new System.Drawing.Point(795, 148);
            this.lblPreferredCartColor4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPreferredCartColor4.Name = "lblPreferredCartColor4";
            this.lblPreferredCartColor4.Size = new System.Drawing.Size(158, 18);
            this.lblPreferredCartColor4.TabIndex = 16;
            this.lblPreferredCartColor4.Text = "Preferred Cart Color4 :";
            // 
            // cboPreferredCartColor2
            // 
            this.cboPreferredCartColor2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPreferredCartColor2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPreferredCartColor2.FormattingEnabled = true;
            this.cboPreferredCartColor2.Location = new System.Drawing.Point(993, 103);
            this.cboPreferredCartColor2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPreferredCartColor2.Name = "cboPreferredCartColor2";
            this.cboPreferredCartColor2.Size = new System.Drawing.Size(180, 26);
            this.cboPreferredCartColor2.TabIndex = 13;
            this.cboPreferredCartColor2.SelectionChangeCommitted += new System.EventHandler(this.cboPreferredCartColor2_SelectionChangeCommitted);
            this.cboPreferredCartColor2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboPreferredCartColor2_KeyPress);
            // 
            // lblPreferredCartColor2
            // 
            this.lblPreferredCartColor2.AutoSize = true;
            this.lblPreferredCartColor2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPreferredCartColor2.Location = new System.Drawing.Point(795, 108);
            this.lblPreferredCartColor2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPreferredCartColor2.Name = "lblPreferredCartColor2";
            this.lblPreferredCartColor2.Size = new System.Drawing.Size(158, 18);
            this.lblPreferredCartColor2.TabIndex = 12;
            this.lblPreferredCartColor2.Text = "Preferred Cart Color2 :";
            // 
            // cboPreferredCartColor3
            // 
            this.cboPreferredCartColor3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPreferredCartColor3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPreferredCartColor3.FormattingEnabled = true;
            this.cboPreferredCartColor3.Location = new System.Drawing.Point(343, 150);
            this.cboPreferredCartColor3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPreferredCartColor3.Name = "cboPreferredCartColor3";
            this.cboPreferredCartColor3.Size = new System.Drawing.Size(180, 26);
            this.cboPreferredCartColor3.TabIndex = 15;
            this.cboPreferredCartColor3.SelectionChangeCommitted += new System.EventHandler(this.cboPreferredCartColor3_SelectionChangeCommitted);
            this.cboPreferredCartColor3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboPreferredCartColor3_KeyPress);
            // 
            // lblPreferredCartColor3
            // 
            this.lblPreferredCartColor3.AutoSize = true;
            this.lblPreferredCartColor3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPreferredCartColor3.Location = new System.Drawing.Point(157, 154);
            this.lblPreferredCartColor3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPreferredCartColor3.Name = "lblPreferredCartColor3";
            this.lblPreferredCartColor3.Size = new System.Drawing.Size(158, 18);
            this.lblPreferredCartColor3.TabIndex = 14;
            this.lblPreferredCartColor3.Text = "Preferred Cart Color3 :";
            // 
            // cboPreferredCartColor1
            // 
            this.cboPreferredCartColor1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPreferredCartColor1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboPreferredCartColor1.FormattingEnabled = true;
            this.cboPreferredCartColor1.Location = new System.Drawing.Point(343, 114);
            this.cboPreferredCartColor1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPreferredCartColor1.Name = "cboPreferredCartColor1";
            this.cboPreferredCartColor1.Size = new System.Drawing.Size(180, 26);
            this.cboPreferredCartColor1.TabIndex = 11;
            this.cboPreferredCartColor1.SelectionChangeCommitted += new System.EventHandler(this.cboPreferredCartColor1_SelectionChangeCommitted);
            this.cboPreferredCartColor1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboPreferredCartColor1_KeyPress);
            // 
            // lblPreferredCartColor1
            // 
            this.lblPreferredCartColor1.AutoSize = true;
            this.lblPreferredCartColor1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPreferredCartColor1.Location = new System.Drawing.Point(157, 118);
            this.lblPreferredCartColor1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPreferredCartColor1.Name = "lblPreferredCartColor1";
            this.lblPreferredCartColor1.Size = new System.Drawing.Size(158, 18);
            this.lblPreferredCartColor1.TabIndex = 10;
            this.lblPreferredCartColor1.Text = "Preferred Cart Color1 :";
            // 
            // grpReasonabilityTest
            // 
            this.grpReasonabilityTest.Controls.Add(this.rdoReasonabilityTestNo);
            this.grpReasonabilityTest.Controls.Add(this.rdoReasonabilityTestYes);
            this.grpReasonabilityTest.Location = new System.Drawing.Point(343, 63);
            this.grpReasonabilityTest.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReasonabilityTest.Name = "grpReasonabilityTest";
            this.grpReasonabilityTest.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReasonabilityTest.Size = new System.Drawing.Size(181, 44);
            this.grpReasonabilityTest.TabIndex = 6;
            this.grpReasonabilityTest.TabStop = false;
            // 
            // rdoReasonabilityTestNo
            // 
            this.rdoReasonabilityTestNo.AutoSize = true;
            this.rdoReasonabilityTestNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoReasonabilityTestNo.Location = new System.Drawing.Point(88, 14);
            this.rdoReasonabilityTestNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoReasonabilityTestNo.Name = "rdoReasonabilityTestNo";
            this.rdoReasonabilityTestNo.Size = new System.Drawing.Size(78, 22);
            this.rdoReasonabilityTestNo.TabIndex = 1;
            this.rdoReasonabilityTestNo.Text = "Disable";
            this.rdoReasonabilityTestNo.UseVisualStyleBackColor = true;
            // 
            // rdoReasonabilityTestYes
            // 
            this.rdoReasonabilityTestYes.AutoSize = true;
            this.rdoReasonabilityTestYes.Checked = true;
            this.rdoReasonabilityTestYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoReasonabilityTestYes.Location = new System.Drawing.Point(5, 14);
            this.rdoReasonabilityTestYes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoReasonabilityTestYes.Name = "rdoReasonabilityTestYes";
            this.rdoReasonabilityTestYes.Size = new System.Drawing.Size(74, 22);
            this.rdoReasonabilityTestYes.TabIndex = 0;
            this.rdoReasonabilityTestYes.TabStop = true;
            this.rdoReasonabilityTestYes.Text = "Enable";
            this.rdoReasonabilityTestYes.UseVisualStyleBackColor = true;
            // 
            // lblReasonabilityTest
            // 
            this.lblReasonabilityTest.AutoSize = true;
            this.lblReasonabilityTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblReasonabilityTest.Location = new System.Drawing.Point(177, 76);
            this.lblReasonabilityTest.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReasonabilityTest.Name = "lblReasonabilityTest";
            this.lblReasonabilityTest.Size = new System.Drawing.Size(137, 18);
            this.lblReasonabilityTest.TabIndex = 5;
            this.lblReasonabilityTest.Text = "Reasonability Test :";
            this.lblReasonabilityTest.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMaxWeightPerCart
            // 
            this.txtMaxWeightPerCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaxWeightPerCart.Location = new System.Drawing.Point(993, 70);
            this.txtMaxWeightPerCart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMaxWeightPerCart.MaxLength = 4;
            this.txtMaxWeightPerCart.Name = "txtMaxWeightPerCart";
            this.txtMaxWeightPerCart.Size = new System.Drawing.Size(180, 23);
            this.txtMaxWeightPerCart.TabIndex = 9;
            this.txtMaxWeightPerCart.Text = "0";
            this.txtMaxWeightPerCart.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMaxWeightPerCart.TextChanged += new System.EventHandler(this.txtMaxWeightPerCart_TextChanged);
            this.txtMaxWeightPerCart.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMaxWeightPerCart_KeyPress);
            this.txtMaxWeightPerCart.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtMaxWeightPerCart_KeyUp);
            // 
            // customLabel12
            // 
            this.customLabel12.AutoSize = true;
            this.customLabel12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel12.ForeColor = System.Drawing.Color.Red;
            this.customLabel12.Location = new System.Drawing.Point(959, 69);
            this.customLabel12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel12.Name = "customLabel12";
            this.customLabel12.Size = new System.Drawing.Size(20, 25);
            this.customLabel12.TabIndex = 8;
            this.customLabel12.Text = "*";
            // 
            // lblMaxWeightPerCart
            // 
            this.lblMaxWeightPerCart.AutoSize = true;
            this.lblMaxWeightPerCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaxWeightPerCart.Location = new System.Drawing.Point(771, 71);
            this.lblMaxWeightPerCart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaxWeightPerCart.Name = "lblMaxWeightPerCart";
            this.lblMaxWeightPerCart.Size = new System.Drawing.Size(185, 18);
            this.lblMaxWeightPerCart.TabIndex = 7;
            this.lblMaxWeightPerCart.Text = "Max. Cart Gross Wt. Lbs. :";
            // 
            // grpSoiledLinenToArriveSorted
            // 
            this.grpSoiledLinenToArriveSorted.Controls.Add(this.rdoSoiledLinenToArriveSortedNo);
            this.grpSoiledLinenToArriveSorted.Controls.Add(this.rdoSoiledLinenToArriveSortedYes);
            this.grpSoiledLinenToArriveSorted.Location = new System.Drawing.Point(944, 247);
            this.grpSoiledLinenToArriveSorted.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpSoiledLinenToArriveSorted.Name = "grpSoiledLinenToArriveSorted";
            this.grpSoiledLinenToArriveSorted.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpSoiledLinenToArriveSorted.Size = new System.Drawing.Size(181, 39);
            this.grpSoiledLinenToArriveSorted.TabIndex = 1;
            this.grpSoiledLinenToArriveSorted.TabStop = false;
            this.grpSoiledLinenToArriveSorted.Visible = false;
            // 
            // rdoSoiledLinenToArriveSortedNo
            // 
            this.rdoSoiledLinenToArriveSortedNo.AutoSize = true;
            this.rdoSoiledLinenToArriveSortedNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoSoiledLinenToArriveSortedNo.Location = new System.Drawing.Point(105, 11);
            this.rdoSoiledLinenToArriveSortedNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoSoiledLinenToArriveSortedNo.Name = "rdoSoiledLinenToArriveSortedNo";
            this.rdoSoiledLinenToArriveSortedNo.Size = new System.Drawing.Size(49, 22);
            this.rdoSoiledLinenToArriveSortedNo.TabIndex = 1;
            this.rdoSoiledLinenToArriveSortedNo.Text = "No";
            this.rdoSoiledLinenToArriveSortedNo.UseVisualStyleBackColor = true;
            this.rdoSoiledLinenToArriveSortedNo.Visible = false;
            // 
            // rdoSoiledLinenToArriveSortedYes
            // 
            this.rdoSoiledLinenToArriveSortedYes.AutoSize = true;
            this.rdoSoiledLinenToArriveSortedYes.Checked = true;
            this.rdoSoiledLinenToArriveSortedYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoSoiledLinenToArriveSortedYes.Location = new System.Drawing.Point(23, 11);
            this.rdoSoiledLinenToArriveSortedYes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoSoiledLinenToArriveSortedYes.Name = "rdoSoiledLinenToArriveSortedYes";
            this.rdoSoiledLinenToArriveSortedYes.Size = new System.Drawing.Size(54, 22);
            this.rdoSoiledLinenToArriveSortedYes.TabIndex = 0;
            this.rdoSoiledLinenToArriveSortedYes.TabStop = true;
            this.rdoSoiledLinenToArriveSortedYes.Text = "Yes";
            this.rdoSoiledLinenToArriveSortedYes.UseVisualStyleBackColor = true;
            this.rdoSoiledLinenToArriveSortedYes.CheckedChanged += new System.EventHandler(this.rdoSoiledLinenToArriveSortedYes_CheckedChanged);
            // 
            // lblSoiledLinenToArriveSorted
            // 
            this.lblSoiledLinenToArriveSorted.AutoSize = true;
            this.lblSoiledLinenToArriveSorted.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSoiledLinenToArriveSorted.Location = new System.Drawing.Point(701, 260);
            this.lblSoiledLinenToArriveSorted.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoiledLinenToArriveSorted.Name = "lblSoiledLinenToArriveSorted";
            this.lblSoiledLinenToArriveSorted.Size = new System.Drawing.Size(207, 18);
            this.lblSoiledLinenToArriveSorted.TabIndex = 0;
            this.lblSoiledLinenToArriveSorted.Text = "Soiled Linen To Arrive Sorted :";
            this.lblSoiledLinenToArriveSorted.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSoiledLinenToArriveSorted.Visible = false;
            // 
            // txtSortingChargesPerHour
            // 
            this.txtSortingChargesPerHour.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSortingChargesPerHour.Location = new System.Drawing.Point(993, 37);
            this.txtSortingChargesPerHour.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSortingChargesPerHour.MaxLength = 21;
            this.txtSortingChargesPerHour.Name = "txtSortingChargesPerHour";
            this.txtSortingChargesPerHour.Size = new System.Drawing.Size(180, 23);
            this.txtSortingChargesPerHour.TabIndex = 4;
            this.txtSortingChargesPerHour.Text = "0.00";
            this.txtSortingChargesPerHour.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSortingChargesPerHour.TextChanged += new System.EventHandler(this.txtSortingChargesPerHour_TextChanged);
            // 
            // starSortingCharges
            // 
            this.starSortingCharges.AutoSize = true;
            this.starSortingCharges.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.starSortingCharges.ForeColor = System.Drawing.Color.Red;
            this.starSortingCharges.Location = new System.Drawing.Point(960, 38);
            this.starSortingCharges.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.starSortingCharges.Name = "starSortingCharges";
            this.starSortingCharges.Size = new System.Drawing.Size(20, 25);
            this.starSortingCharges.TabIndex = 3;
            this.starSortingCharges.Text = "*";
            // 
            // lblSortingChargesPerHour
            // 
            this.lblSortingChargesPerHour.AutoSize = true;
            this.lblSortingChargesPerHour.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSortingChargesPerHour.Location = new System.Drawing.Point(800, 38);
            this.lblSortingChargesPerHour.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSortingChargesPerHour.Name = "lblSortingChargesPerHour";
            this.lblSortingChargesPerHour.Size = new System.Drawing.Size(151, 18);
            this.lblSortingChargesPerHour.TabIndex = 2;
            this.lblSortingChargesPerHour.Text = "Sorting Charge $/Hr. :";
            this.lblSortingChargesPerHour.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpNotesAndStatus
            // 
            this.grpNotesAndStatus.Controls.Add(this.customLabel10);
            this.grpNotesAndStatus.Controls.Add(this.txtNotes);
            this.grpNotesAndStatus.Controls.Add(this.cboStatus);
            this.grpNotesAndStatus.Controls.Add(this.lblStatus);
            this.grpNotesAndStatus.Controls.Add(this.lblNotes);
            this.grpNotesAndStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpNotesAndStatus.Location = new System.Drawing.Point(244, 319);
            this.grpNotesAndStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpNotesAndStatus.Name = "grpNotesAndStatus";
            this.grpNotesAndStatus.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpNotesAndStatus.Size = new System.Drawing.Size(812, 146);
            this.grpNotesAndStatus.TabIndex = 8;
            this.grpNotesAndStatus.TabStop = false;
            this.grpNotesAndStatus.Text = "Notes && Status";
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel10.ForeColor = System.Drawing.Color.Red;
            this.customLabel10.Location = new System.Drawing.Point(69, 106);
            this.customLabel10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(20, 25);
            this.customLabel10.TabIndex = 3;
            this.customLabel10.Text = "*";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(92, 22);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(544, 73);
            this.txtNotes.TabIndex = 1;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "Select",
            "Active",
            "Inactive"});
            this.cboStatus.Location = new System.Drawing.Point(92, 106);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(152, 26);
            this.cboStatus.TabIndex = 4;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.cboStatus_SelectedIndexChanged);
            this.cboStatus.Leave += new System.EventHandler(this.cboStatus_Leave);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(12, 110);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(58, 18);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status :";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(15, 25);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(56, 18);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "Notes :";
            // 
            // tabReferenceDocuments
            // 
            this.tabReferenceDocuments.Controls.Add(this.grpReferenceDocuments);
            this.tabReferenceDocuments.Location = new System.Drawing.Point(4, 25);
            this.tabReferenceDocuments.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabReferenceDocuments.Name = "tabReferenceDocuments";
            this.tabReferenceDocuments.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabReferenceDocuments.Size = new System.Drawing.Size(1311, 477);
            this.tabReferenceDocuments.TabIndex = 7;
            this.tabReferenceDocuments.Text = "Reference Documents ";
            this.tabReferenceDocuments.UseVisualStyleBackColor = true;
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
            this.grpReferenceDocuments.Location = new System.Drawing.Point(25, 18);
            this.grpReferenceDocuments.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReferenceDocuments.Name = "grpReferenceDocuments";
            this.grpReferenceDocuments.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReferenceDocuments.Size = new System.Drawing.Size(1265, 436);
            this.grpReferenceDocuments.TabIndex = 10;
            this.grpReferenceDocuments.TabStop = false;
            // 
            // btnRemoveFile
            // 
            this.btnRemoveFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnRemoveFile.Location = new System.Drawing.Point(21, 368);
            this.btnRemoveFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRemoveFile.Name = "btnRemoveFile";
            this.btnRemoveFile.Size = new System.Drawing.Size(160, 49);
            this.btnRemoveFile.TabIndex = 10;
            this.btnRemoveFile.Text = "&Remove File";
            this.btnRemoveFile.UseVisualStyleBackColor = true;
            this.btnRemoveFile.Click += new System.EventHandler(this.btnRemoveFile_Click);
            // 
            // lblDisplayName
            // 
            this.lblDisplayName.AutoSize = true;
            this.lblDisplayName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDisplayName.Location = new System.Drawing.Point(404, 172);
            this.lblDisplayName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDisplayName.Name = "lblDisplayName";
            this.lblDisplayName.Size = new System.Drawing.Size(108, 18);
            this.lblDisplayName.TabIndex = 6;
            this.lblDisplayName.Text = "Display Name :";
            // 
            // txtDisplayName
            // 
            this.txtDisplayName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDisplayName.Location = new System.Drawing.Point(543, 169);
            this.txtDisplayName.Margin = new System.Windows.Forms.Padding(0);
            this.txtDisplayName.Name = "txtDisplayName";
            this.txtDisplayName.Size = new System.Drawing.Size(359, 24);
            this.txtDisplayName.TabIndex = 7;
            // 
            // lblInstructions2
            // 
            this.lblInstructions2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblInstructions2.Location = new System.Drawing.Point(376, 79);
            this.lblInstructions2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInstructions2.Name = "lblInstructions2";
            this.lblInstructions2.Size = new System.Drawing.Size(860, 27);
            this.lblInstructions2.TabIndex = 3;
            this.lblInstructions2.Text = "To open the selected file either double click on file in the list or click on \"Op" +
    "en File\" button.";
            // 
            // lblInstructions1
            // 
            this.lblInstructions1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblInstructions1.Location = new System.Drawing.Point(376, 54);
            this.lblInstructions1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInstructions1.Name = "lblInstructions1";
            this.lblInstructions1.Size = new System.Drawing.Size(860, 28);
            this.lblInstructions1.TabIndex = 2;
            this.lblInstructions1.Text = "Please click on \"Select File\" button and then click on \"Add File to List\" button." +
    "";
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblInstructions.Location = new System.Drawing.Point(376, 23);
            this.lblInstructions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(120, 20);
            this.lblInstructions.TabIndex = 1;
            this.lblInstructions.Text = "Instructions :";
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectFile.Location = new System.Drawing.Point(380, 129);
            this.btnSelectFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(144, 28);
            this.btnSelectFile.TabIndex = 4;
            this.btnSelectFile.Text = "Select &File";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnAddFileToList
            // 
            this.btnAddFileToList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddFileToList.Location = new System.Drawing.Point(543, 217);
            this.btnAddFileToList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddFileToList.Name = "btnAddFileToList";
            this.btnAddFileToList.Size = new System.Drawing.Size(220, 71);
            this.btnAddFileToList.TabIndex = 8;
            this.btnAddFileToList.Text = "&Add File to List";
            this.btnAddFileToList.UseVisualStyleBackColor = true;
            this.btnAddFileToList.Click += new System.EventHandler(this.btnAddFileToList_Click);
            // 
            // txtSelectFile
            // 
            this.txtSelectFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSelectFile.Location = new System.Drawing.Point(543, 129);
            this.txtSelectFile.Margin = new System.Windows.Forms.Padding(0);
            this.txtSelectFile.Name = "txtSelectFile";
            this.txtSelectFile.Size = new System.Drawing.Size(692, 24);
            this.txtSelectFile.TabIndex = 5;
            // 
            // btnOpenFile
            // 
            this.btnOpenFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOpenFile.Location = new System.Drawing.Point(188, 368);
            this.btnOpenFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnOpenFile.Name = "btnOpenFile";
            this.btnOpenFile.Size = new System.Drawing.Size(160, 49);
            this.btnOpenFile.TabIndex = 9;
            this.btnOpenFile.Text = "&Open File";
            this.btnOpenFile.UseVisualStyleBackColor = true;
            this.btnOpenFile.Click += new System.EventHandler(this.btnOpenFile_Click);
            // 
            // lstFileList
            // 
            this.lstFileList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lstFileList.FormattingEnabled = true;
            this.lstFileList.ItemHeight = 18;
            this.lstFileList.Location = new System.Drawing.Point(21, 23);
            this.lstFileList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstFileList.Name = "lstFileList";
            this.lstFileList.Size = new System.Drawing.Size(325, 292);
            this.lstFileList.TabIndex = 0;
            this.lstFileList.SelectedIndexChanged += new System.EventHandler(this.lstFileList_SelectedIndexChanged);
            // 
            // tabReports
            // 
            this.tabReports.Controls.Add(this.pnlReports);
            this.tabReports.Location = new System.Drawing.Point(4, 25);
            this.tabReports.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabReports.Name = "tabReports";
            this.tabReports.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabReports.Size = new System.Drawing.Size(1311, 477);
            this.tabReports.TabIndex = 8;
            this.tabReports.Text = "Reports";
            this.tabReports.UseVisualStyleBackColor = true;
            // 
            // pnlReports
            // 
            this.pnlReports.AutoSize = true;
            this.pnlReports.Controls.Add(this.grpbxReports);
            this.pnlReports.Location = new System.Drawing.Point(4, 4);
            this.pnlReports.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlReports.Name = "pnlReports";
            this.pnlReports.Size = new System.Drawing.Size(1300, 470);
            this.pnlReports.TabIndex = 0;
            // 
            // grpbxReports
            // 
            this.grpbxReports.BackColor = System.Drawing.SystemColors.Control;
            this.grpbxReports.Controls.Add(this.dgvReports);
            this.grpbxReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxReports.Location = new System.Drawing.Point(0, 0);
            this.grpbxReports.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpbxReports.Name = "grpbxReports";
            this.grpbxReports.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpbxReports.Size = new System.Drawing.Size(1296, 466);
            this.grpbxReports.TabIndex = 1;
            this.grpbxReports.TabStop = false;
            this.grpbxReports.Text = "Division Wise Reports";
            // 
            // dgvReports
            // 
            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.AllowUserToDeleteRows = false;
            this.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvReports.Location = new System.Drawing.Point(8, 49);
            this.dgvReports.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.Size = new System.Drawing.Size(1279, 406);
            this.dgvReports.TabIndex = 73;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(16, 570);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpButtons.Size = new System.Drawing.Size(1335, 68);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(720, 23);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(612, 23);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            // CustomerCreateEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1360, 654);
            this.Controls.Add(this.grpCustomerInfo);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerCreateEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customers\\Editor";
            this.Load += new System.EventHandler(this.ManageCustomersAMDForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerCreateEditForm_KeyDown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.CustomerCreateEditForm_MouseClick);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.CustomerCreateEditForm_MouseMove);
            this.grpCustomerInfo.ResumeLayout(false);
            this.grpCustomerInfo.PerformLayout();
            this.tabCustomerInfo.ResumeLayout(false);
            this.tabContractedItems.ResumeLayout(false);
            this.grpItemDetails.ResumeLayout(false);
            this.grpItemDetails.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemDetails)).EndInit();
            this.tabDeliverTo.ResumeLayout(false);
            this.grpBillToName.ResumeLayout(false);
            this.grpBillToName.PerformLayout();
            this.grpDeliverToName.ResumeLayout(false);
            this.grpDeliverToName.PerformLayout();
            this.tabDivisions.ResumeLayout(false);
            this.grpDivisions.ResumeLayout(false);
            this.grpDivisions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDivisions)).EndInit();
            this.tabInvoicing.ResumeLayout(false);
            this.grpInvoiceInformation.ResumeLayout(false);
            this.grpInvoiceInformation.PerformLayout();
            this.tabNotesAndStatus.ResumeLayout(false);
            this.grpLinenDetails.ResumeLayout(false);
            this.grpLinenDetails.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpReasonabilityTest.ResumeLayout(false);
            this.grpReasonabilityTest.PerformLayout();
            this.grpSoiledLinenToArriveSorted.ResumeLayout(false);
            this.grpSoiledLinenToArriveSorted.PerformLayout();
            this.grpNotesAndStatus.ResumeLayout(false);
            this.grpNotesAndStatus.PerformLayout();
            this.tabReferenceDocuments.ResumeLayout(false);
            this.grpReferenceDocuments.ResumeLayout(false);
            this.grpReferenceDocuments.PerformLayout();
            this.tabReports.ResumeLayout(false);
            this.tabReports.PerformLayout();
            this.pnlReports.ResumeLayout(false);
            this.grpbxReports.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox grpCustomerInfo;
        private System.Windows.Forms.TabControl tabCustomerInfo;
        private System.Windows.Forms.TabPage tabDeliverTo;
        private System.Windows.Forms.GroupBox grpBillToName;
        private CustomControls.CustomLabel lblEmail;
        private CustomControls.CustomTextbox txtEmail;
        private CustomControls.CustomLabel customLabel9;
        private CustomControls.CustomLabel customLabel8;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel6;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomTextbox txtBillToName;
        private CustomControls.CustomLabel lblBillToName;
        private CustomControls.CustomLabel lblAttentionTo;
        private CustomControls.CustomTextbox txtAttentionTo;
        private CustomControls.CustomTextbox txtZipCode1;
        private CustomControls.CustomComboBox cboState1;
        private CustomControls.CustomLabel lblZipCode1;
        private CustomControls.CustomLabel lblState1;
        private CustomControls.CustomLabel lblAddLine2;
        private CustomControls.CustomLabel lblCity1;
        private CustomControls.CustomTextbox txtCity1;
        private CustomControls.CustomTextbox txtAddLine2;
        private CustomControls.CustomTextbox txtAddLine1;
        private CustomControls.CustomLabel lblAddLine1;
        private System.Windows.Forms.GroupBox grpDeliverToName;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomTextbox txtAddressLine1;
        private CustomControls.CustomLabel lblAddressLine1;
        private CustomControls.CustomTextbox txtZipCode;
        private CustomControls.CustomComboBox cboState;
        private CustomControls.CustomLabel lblZipCode;
        private CustomControls.CustomLabel lblState;
        private CustomControls.CustomLabel lblAddressLine2;
        private CustomControls.CustomLabel lblCity;
        private CustomControls.CustomTextbox txtCity;
        private CustomControls.CustomTextbox txtAddressLine2;
        private CustomControls.CustomTextbox txtDeliverToName;
        private CustomControls.CustomLabel lblDeliverToName;
        private System.Windows.Forms.TabPage tabNotesAndStatus;
        private System.Windows.Forms.GroupBox grpLinenDetails;
        private CustomControls.CustomLabel customLabel12;
        private CustomControls.CustomLabel lblMaxWeightPerCart;
        private System.Windows.Forms.GroupBox grpSoiledLinenToArriveSorted;
        private CustomControls.CustomRadioButton rdoSoiledLinenToArriveSortedNo;
        private CustomControls.CustomRadioButton rdoSoiledLinenToArriveSortedYes;
        private CustomControls.CustomLabel lblSoiledLinenToArriveSorted;
        private CustomControls.CustomDecimalTextBox txtSortingChargesPerHour;
        private CustomControls.CustomLabel starSortingCharges;
        private CustomControls.CustomLabel lblSortingChargesPerHour;
        private System.Windows.Forms.GroupBox grpNotesAndStatus;
        private CustomControls.CustomLabel customLabel10;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomLabel lblNotes;
        private System.Windows.Forms.TabPage tabInvoicing;
        private System.Windows.Forms.GroupBox grpInvoiceInformation;
        private CustomControls.CustomLabel lblSpiltBilling;
        private CustomControls.CustomButton btnUpdateInvoiceInformation;
        private CustomControls.CustomLabel lblNumberofDaysValue;
        private CustomControls.CustomLabel lblStartDayValue;
        private CustomControls.CustomLabel lblInvoiceFrequencyValue;
        private CustomControls.CustomCheckBox chkSplitBilling;
        private CustomControls.CustomLabel lblNumberofDays;
        private CustomControls.CustomLabel lblInvoiceFrequency;
        private CustomControls.CustomLabel lblStartDay;
        private System.Windows.Forms.TabPage tabContractedItems;
        private System.Windows.Forms.GroupBox grpItemDetails;
        private LookupControls.CustomerDivisionLookupTextBox txtCustomerDivisionLookup;
        private CustomControls.CustomLabel lblCustomerDivision;
        private CustomControls.CustomButton btnDeleteLinenItemsExpected;
        private CustomControls.CustomButton btnEditLinenItemsExpected;
        private CustomControls.CustomButton btnAddLinenItemsExpected;
        private CustomControls.CustomDataGridView dgvItemDetails;
        private CustomControls.CustomNumericTextBox txtMaxWeightPerCart;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomComboBox cboBillingMethod;
        private CustomControls.CustomLabel customLabel11;
        private System.Windows.Forms.TabPage tabDivisions;
        private System.Windows.Forms.GroupBox grpDivisions;
        private CustomControls.CustomLabel lblBulkCost;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtBulkCost;
        private System.Windows.Forms.GroupBox grpReasonabilityTest;
        private CustomControls.CustomRadioButton rdoReasonabilityTestNo;
        private CustomControls.CustomRadioButton rdoReasonabilityTestYes;
        private CustomControls.CustomLabel lblReasonabilityTest;
        private CustomControls.CustomComboBox cboPreferredCartColor1;
        private CustomControls.CustomLabel lblPreferredCartColor1;
        private System.Windows.Forms.TabPage tabReferenceDocuments;
        private System.Windows.Forms.GroupBox grpReferenceDocuments;
        private CustomControls.CustomButton btnRemoveFile;
        private CustomControls.CustomLabel lblDisplayName;
        private CustomControls.CustomTextbox txtDisplayName;
        private CustomControls.CustomLabel lblInstructions2;
        private CustomControls.CustomLabel lblInstructions1;
        private CustomControls.CustomLabel lblInstructions;
        private CustomControls.CustomButton btnSelectFile;
        private CustomControls.CustomButton btnAddFileToList;
        private CustomControls.CustomTextbox txtSelectFile;
        private CustomControls.CustomButton btnOpenFile;
        private CustomControls.CustomListBox lstFileList;
        private CustomControls.CustomLabel customLabel13;
        private CustomControls.CustomLabel customLabel15;
        private CustomControls.CustomLabel customLabel14;
        private CustomControls.CustomComboBox cboPreferredCartColor2;
        private CustomControls.CustomLabel lblPreferredCartColor2;
        private CustomControls.CustomComboBox cboPreferredCartColor3;
        private CustomControls.CustomLabel lblPreferredCartColor3;
        private CustomControls.CustomComboBox cboPreferredCartColor5;
        private CustomControls.CustomLabel lblPreferredCartColor5;
        private CustomControls.CustomComboBox cboPreferredCartColor4;
        private CustomControls.CustomLabel lblPreferredCartColor4;
        private CustomControls.CustomLabel lblSuppressAllWtInfoOnDMReprort;
        private CustomControls.CustomCheckBox chkSuppressAllWtInfoOnDMReprort;
        private CustomControls.CustomTextbox txtPreferredCartColor1;
        private CustomControls.CustomTextbox txtPreferredCartColor5;
        private CustomControls.CustomTextbox txtPreferredCartColor4;
        private CustomControls.CustomTextbox txtPreferredCartColor3;
        private CustomControls.CustomTextbox txtPreferredCartColor2;
        private CustomControls.CustomLabel lblContactFour;
        private CustomControls.CustomTextbox txtContactFour;
        private CustomControls.CustomLabel lblContactThree;
        private CustomControls.CustomTextbox txtContactThree;
        private CustomControls.CustomLabel lblContactTwo;
        private CustomControls.CustomTextbox txtContactTwo;
        private CustomControls.CustomLabel lblContactOne;
        private CustomControls.CustomTextbox txtContactOne;
        private CustomControls.CustomButton btnAddEmailIDs;
        private CustomControls.CustomTextbox txtDivisionEmail3;
        private CustomControls.CustomLabel lblDivisionEmail3;
        private CustomControls.CustomTextbox txtDivisionEmail2;
        private CustomControls.CustomLabel lblDivisionEmail2;
        private CustomControls.CustomTextbox txtDivisionEmail1;
        private CustomControls.CustomLabel lblDivisionEmail1;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private CustomControls.CustomLabel lblEmailRecipientsCount;
        private CustomControls.CustomLabel lblEmailRecipients;
        private CustomControls.CustomDataGridView dgvDivisions;
        private CustomControls.CustomButton btnApplyAncillaryCharges;
        private CustomControls.CustomLabel lblDivNotice;
        private CustomControls.CustomComboBox cboEmailISReports;
        private CustomControls.CustomLabel lblEmailISReports;
        private CustomControls.CustomTextbox txtEmailISReports;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.Panel pnlReports;
        private System.Windows.Forms.GroupBox grpbxReports;
        private CustomControls.CustomDataGridView dgvReports;
        private CustomControls.CustomComboBox cboCustomerItemsDivision;
        private CustomControls.CustomLabel lblLinenCategory;
        private LookupControls.LinenItemCategoryNameLookupTextBox txtlinenItemCategoryNameLookup;
        private CustomControls.CustomLabel starCustomerAbbreviation;
        private CustomControls.CustomTextbox txtCustomerAbbreviation;
        private CustomControls.CustomLabel lblAbbreviation;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomRadioButton rdo_General_LinenConditionHalfSorted;
        private CustomControls.CustomRadioButton rdo_General_LinenConditionUnsorted;
        private CustomControls.CustomLabel customLabel16;
        private CustomControls.CustomRadioButton rdo_General_LinenConditionFullySorted;
        private CustomControls.CustomLabel customLabel18;
        private CustomControls.CustomNumericTextBox txtRoomsQty;
    }
}