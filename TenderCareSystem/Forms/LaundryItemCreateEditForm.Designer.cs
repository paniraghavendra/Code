namespace TenderCareSystem.Forms
{
    partial class LaundryItemCreateEditForm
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
            this.grpItemDetails = new System.Windows.Forms.GroupBox();
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkKeyItem = new System.Windows.Forms.CheckBox();
            this.lblPercentVarianceTest = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.cboStatus = new CustomControls.CustomComboBox(this.components);
            this.lblStatus = new CustomControls.CustomLabel(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbNonContractedItems = new CustomControls.CustomRadioButton(this.components);
            this.rdoDryClean = new CustomControls.CustomRadioButton(this.components);
            this.rdoFullDry = new CustomControls.CustomRadioButton(this.components);
            this.rdoFlatwork = new CustomControls.CustomRadioButton(this.components);
            this.lblDepartment = new CustomControls.CustomLabel(this.components);
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.dtpCreated = new CustomControls.CustomDateTimePicker(this.components);
            this.dtpAudited = new CustomControls.CustomDateTimePicker(this.components);
            this.lblCreated = new CustomControls.CustomLabel(this.components);
            this.lblAudited = new CustomControls.CustomLabel(this.components);
            this.lblModified = new CustomControls.CustomLabel(this.components);
            this.dtpModified = new CustomControls.CustomDateTimePicker(this.components);
            this.txtAbbreviation = new CustomControls.CustomTextbox(this.components);
            this.lblAbbreviation = new CustomControls.CustomLabel(this.components);
            this.txtUnitCost = new CustomControls.CustomDecimalTextBoxWithFourDecimals(this.components);
            this.lblUnitCost = new CustomControls.CustomLabel(this.components);
            this.lblStar = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.grpHandgerBar = new System.Windows.Forms.GroupBox();
            this.rdoTenderCare = new CustomControls.CustomRadioButton(this.components);
            this.rdoCustomer = new CustomControls.CustomRadioButton(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.lblOwner = new CustomControls.CustomLabel(this.components);
            this.cboCustomerDivision = new CustomControls.CustomComboBox(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.cboItemCategory = new CustomControls.CustomComboBox(this.components);
            this.txtItem = new CustomControls.CustomTextbox(this.components);
            this.lblItem = new CustomControls.CustomLabel(this.components);
            this.lblItemCategory = new CustomControls.CustomLabel(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblLinenItemName = new CustomControls.CustomLabel(this.components);
            this.grpItemDetails.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpHandgerBar.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpItemDetails
            // 
            this.grpItemDetails.Controls.Add(this.customLabel5);
            this.grpItemDetails.Controls.Add(this.groupBox2);
            this.grpItemDetails.Controls.Add(this.lblPercentVarianceTest);
            this.grpItemDetails.Controls.Add(this.customLabel1);
            this.grpItemDetails.Controls.Add(this.cboStatus);
            this.grpItemDetails.Controls.Add(this.lblStatus);
            this.grpItemDetails.Controls.Add(this.groupBox1);
            this.grpItemDetails.Controls.Add(this.lblDepartment);
            this.grpItemDetails.Controls.Add(this.txtNotes);
            this.grpItemDetails.Controls.Add(this.lblNotes);
            this.grpItemDetails.Controls.Add(this.dtpCreated);
            this.grpItemDetails.Controls.Add(this.dtpAudited);
            this.grpItemDetails.Controls.Add(this.lblCreated);
            this.grpItemDetails.Controls.Add(this.lblAudited);
            this.grpItemDetails.Controls.Add(this.lblModified);
            this.grpItemDetails.Controls.Add(this.dtpModified);
            this.grpItemDetails.Controls.Add(this.txtAbbreviation);
            this.grpItemDetails.Controls.Add(this.lblAbbreviation);
            this.grpItemDetails.Controls.Add(this.txtUnitCost);
            this.grpItemDetails.Controls.Add(this.lblUnitCost);
            this.grpItemDetails.Controls.Add(this.lblStar);
            this.grpItemDetails.Controls.Add(this.cboCustomer);
            this.grpItemDetails.Controls.Add(this.grpHandgerBar);
            this.grpItemDetails.Controls.Add(this.lblCustomer);
            this.grpItemDetails.Controls.Add(this.lblOwner);
            this.grpItemDetails.Controls.Add(this.cboCustomerDivision);
            this.grpItemDetails.Controls.Add(this.customLabel4);
            this.grpItemDetails.Controls.Add(this.customLabel3);
            this.grpItemDetails.Controls.Add(this.lblCustomerDivision);
            this.grpItemDetails.Controls.Add(this.customLabel2);
            this.grpItemDetails.Controls.Add(this.cboItemCategory);
            this.grpItemDetails.Controls.Add(this.txtItem);
            this.grpItemDetails.Controls.Add(this.lblItem);
            this.grpItemDetails.Controls.Add(this.lblItemCategory);
            this.grpItemDetails.Location = new System.Drawing.Point(12, 41);
            this.grpItemDetails.Name = "grpItemDetails";
            this.grpItemDetails.Size = new System.Drawing.Size(699, 307);
            this.grpItemDetails.TabIndex = 0;
            this.grpItemDetails.TabStop = false;
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(133, 129);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 33;
            this.customLabel5.Text = "*";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkKeyItem);
            this.groupBox2.Location = new System.Drawing.Point(489, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(196, 43);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            // 
            // chkKeyItem
            // 
            this.chkKeyItem.AutoSize = true;
            this.chkKeyItem.Location = new System.Drawing.Point(3, 16);
            this.chkKeyItem.Name = "chkKeyItem";
            this.chkKeyItem.Size = new System.Drawing.Size(15, 14);
            this.chkKeyItem.TabIndex = 0;
            this.chkKeyItem.UseVisualStyleBackColor = true;
            // 
            // lblPercentVarianceTest
            // 
            this.lblPercentVarianceTest.AutoSize = true;
            this.lblPercentVarianceTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPercentVarianceTest.Location = new System.Drawing.Point(412, 30);
            this.lblPercentVarianceTest.Name = "lblPercentVarianceTest";
            this.lblPercentVarianceTest.Size = new System.Drawing.Size(60, 15);
            this.lblPercentVarianceTest.TabIndex = 2;
            this.lblPercentVarianceTest.Text = "Key Item :";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(320, 273);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 31;
            this.customLabel1.Text = "*";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(339, 272);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(104, 23);
            this.cboStatus.TabIndex = 32;
            this.cboStatus.SelectionChangeCommitted += new System.EventHandler(this.cboStatus_SelectionChangeCommitted);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.Location = new System.Drawing.Point(276, 275);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 30;
            this.lblStatus.Text = "Status :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbNonContractedItems);
            this.groupBox1.Controls.Add(this.rdoDryClean);
            this.groupBox1.Controls.Add(this.rdoFullDry);
            this.groupBox1.Controls.Add(this.rdoFlatwork);
            this.groupBox1.Location = new System.Drawing.Point(137, 153);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(455, 40);
            this.groupBox1.TabIndex = 23;
            this.groupBox1.TabStop = false;
            // 
            // rdbNonContractedItems
            // 
            this.rdbNonContractedItems.AutoSize = true;
            this.rdbNonContractedItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdbNonContractedItems.Location = new System.Drawing.Point(284, 15);
            this.rdbNonContractedItems.Name = "rdbNonContractedItems";
            this.rdbNonContractedItems.Size = new System.Drawing.Size(143, 19);
            this.rdbNonContractedItems.TabIndex = 3;
            this.rdbNonContractedItems.Text = "Non Contracted Items";
            this.rdbNonContractedItems.UseVisualStyleBackColor = true;
            // 
            // rdoDryClean
            // 
            this.rdoDryClean.AutoSize = true;
            this.rdoDryClean.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoDryClean.Location = new System.Drawing.Point(192, 14);
            this.rdoDryClean.Name = "rdoDryClean";
            this.rdoDryClean.Size = new System.Drawing.Size(78, 19);
            this.rdoDryClean.TabIndex = 2;
            this.rdoDryClean.Text = "Dry Clean";
            this.rdoDryClean.UseVisualStyleBackColor = true;
            // 
            // rdoFullDry
            // 
            this.rdoFullDry.AutoSize = true;
            this.rdoFullDry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoFullDry.Location = new System.Drawing.Point(113, 14);
            this.rdoFullDry.Name = "rdoFullDry";
            this.rdoFullDry.Size = new System.Drawing.Size(65, 19);
            this.rdoFullDry.TabIndex = 1;
            this.rdoFullDry.Text = "Full-dry";
            this.rdoFullDry.UseVisualStyleBackColor = true;
            // 
            // rdoFlatwork
            // 
            this.rdoFlatwork.AutoSize = true;
            this.rdoFlatwork.Checked = true;
            this.rdoFlatwork.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoFlatwork.Location = new System.Drawing.Point(28, 14);
            this.rdoFlatwork.Name = "rdoFlatwork";
            this.rdoFlatwork.Size = new System.Drawing.Size(71, 19);
            this.rdoFlatwork.TabIndex = 0;
            this.rdoFlatwork.TabStop = true;
            this.rdoFlatwork.Text = "Flatwork";
            this.rdoFlatwork.UseVisualStyleBackColor = true;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDepartment.Location = new System.Drawing.Point(55, 168);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(78, 15);
            this.lblDepartment.TabIndex = 22;
            this.lblDepartment.Text = "Department :";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(339, 209);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(346, 49);
            this.txtNotes.TabIndex = 27;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(278, 210);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 26;
            this.lblNotes.Text = "Notes :";
            // 
            // dtpCreated
            // 
            this.dtpCreated.CustomFormat = "MM/dd/yyyy";
            this.dtpCreated.Enabled = false;
            this.dtpCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpCreated.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreated.Location = new System.Drawing.Point(150, 204);
            this.dtpCreated.Name = "dtpCreated";
            this.dtpCreated.Size = new System.Drawing.Size(92, 21);
            this.dtpCreated.TabIndex = 21;
            // 
            // dtpAudited
            // 
            this.dtpAudited.CustomFormat = "MM/dd/yyyy";
            this.dtpAudited.Enabled = false;
            this.dtpAudited.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpAudited.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAudited.Location = new System.Drawing.Point(150, 272);
            this.dtpAudited.Name = "dtpAudited";
            this.dtpAudited.Size = new System.Drawing.Size(92, 21);
            this.dtpAudited.TabIndex = 29;
            this.dtpAudited.Visible = false;
            // 
            // lblCreated
            // 
            this.lblCreated.AutoSize = true;
            this.lblCreated.Enabled = false;
            this.lblCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCreated.Location = new System.Drawing.Point(77, 207);
            this.lblCreated.Name = "lblCreated";
            this.lblCreated.Size = new System.Drawing.Size(56, 15);
            this.lblCreated.TabIndex = 20;
            this.lblCreated.Text = "Created :";
            // 
            // lblAudited
            // 
            this.lblAudited.AutoSize = true;
            this.lblAudited.Enabled = false;
            this.lblAudited.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAudited.Location = new System.Drawing.Point(79, 275);
            this.lblAudited.Name = "lblAudited";
            this.lblAudited.Size = new System.Drawing.Size(54, 15);
            this.lblAudited.TabIndex = 28;
            this.lblAudited.Text = "Audited :";
            this.lblAudited.Visible = false;
            // 
            // lblModified
            // 
            this.lblModified.AutoSize = true;
            this.lblModified.Enabled = false;
            this.lblModified.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblModified.Location = new System.Drawing.Point(72, 241);
            this.lblModified.Name = "lblModified";
            this.lblModified.Size = new System.Drawing.Size(61, 15);
            this.lblModified.TabIndex = 24;
            this.lblModified.Text = "Modified :";
            this.lblModified.Visible = false;
            // 
            // dtpModified
            // 
            this.dtpModified.CustomFormat = "MM/dd/yyyy";
            this.dtpModified.Enabled = false;
            this.dtpModified.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpModified.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpModified.Location = new System.Drawing.Point(150, 238);
            this.dtpModified.Name = "dtpModified";
            this.dtpModified.Size = new System.Drawing.Size(92, 21);
            this.dtpModified.TabIndex = 25;
            this.dtpModified.Visible = false;
            // 
            // txtAbbreviation
            // 
            this.txtAbbreviation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAbbreviation.Location = new System.Drawing.Point(150, 127);
            this.txtAbbreviation.Margin = new System.Windows.Forms.Padding(0);
            this.txtAbbreviation.MaxLength = 17;
            this.txtAbbreviation.Name = "txtAbbreviation";
            this.txtAbbreviation.Size = new System.Drawing.Size(104, 21);
            this.txtAbbreviation.TabIndex = 17;
            this.txtAbbreviation.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAbbreviation_KeyDown);
            // 
            // lblAbbreviation
            // 
            this.lblAbbreviation.AutoSize = true;
            this.lblAbbreviation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAbbreviation.Location = new System.Drawing.Point(53, 129);
            this.lblAbbreviation.Name = "lblAbbreviation";
            this.lblAbbreviation.Size = new System.Drawing.Size(80, 15);
            this.lblAbbreviation.TabIndex = 16;
            this.lblAbbreviation.Text = "Abbreviation :";
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.DecimalAfter = 4;
            this.txtUnitCost.DecimalBefore = 0;
            this.txtUnitCost.Location = new System.Drawing.Point(489, 127);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(104, 20);
            this.txtUnitCost.TabIndex = 19;
            this.txtUnitCost.Text = "0.0000";
            this.txtUnitCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUnitCost.Location = new System.Drawing.Point(393, 129);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Size = new System.Drawing.Size(79, 15);
            this.lblUnitCost.TabIndex = 18;
            this.lblUnitCost.Text = "Unit $ Value :";
            // 
            // lblStar
            // 
            this.lblStar.AutoSize = true;
            this.lblStar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStar.ForeColor = System.Drawing.Color.Red;
            this.lblStar.Location = new System.Drawing.Point(133, 65);
            this.lblStar.Name = "lblStar";
            this.lblStar.Size = new System.Drawing.Size(15, 20);
            this.lblStar.TabIndex = 5;
            this.lblStar.Text = "*";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(150, 64);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(196, 23);
            this.cboCustomer.TabIndex = 6;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // grpHandgerBar
            // 
            this.grpHandgerBar.Controls.Add(this.rdoTenderCare);
            this.grpHandgerBar.Controls.Add(this.rdoCustomer);
            this.grpHandgerBar.Location = new System.Drawing.Point(150, 13);
            this.grpHandgerBar.Name = "grpHandgerBar";
            this.grpHandgerBar.Size = new System.Drawing.Size(196, 43);
            this.grpHandgerBar.TabIndex = 1;
            this.grpHandgerBar.TabStop = false;
            // 
            // rdoTenderCare
            // 
            this.rdoTenderCare.AutoSize = true;
            this.rdoTenderCare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoTenderCare.Location = new System.Drawing.Point(91, 15);
            this.rdoTenderCare.Name = "rdoTenderCare";
            this.rdoTenderCare.Size = new System.Drawing.Size(93, 19);
            this.rdoTenderCare.TabIndex = 1;
            this.rdoTenderCare.Text = "Tender Care";
            this.rdoTenderCare.UseVisualStyleBackColor = true;
            this.rdoTenderCare.CheckedChanged += new System.EventHandler(this.rdoTenderCare_CheckedChanged);
            // 
            // rdoCustomer
            // 
            this.rdoCustomer.AutoSize = true;
            this.rdoCustomer.Checked = true;
            this.rdoCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoCustomer.Location = new System.Drawing.Point(11, 15);
            this.rdoCustomer.Name = "rdoCustomer";
            this.rdoCustomer.Size = new System.Drawing.Size(78, 19);
            this.rdoCustomer.TabIndex = 0;
            this.rdoCustomer.TabStop = true;
            this.rdoCustomer.Text = "Customer";
            this.rdoCustomer.UseVisualStyleBackColor = true;
            this.rdoCustomer.CheckedChanged += new System.EventHandler(this.rdoCustomer_CheckedChanged);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(67, 68);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 4;
            this.lblCustomer.Text = "Customer :";
            // 
            // lblOwner
            // 
            this.lblOwner.AutoSize = true;
            this.lblOwner.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblOwner.Location = new System.Drawing.Point(84, 32);
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.Size = new System.Drawing.Size(49, 15);
            this.lblOwner.TabIndex = 0;
            this.lblOwner.Text = "Owner :";
            // 
            // cboCustomerDivision
            // 
            this.cboCustomerDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerDivision.FormattingEnabled = true;
            this.cboCustomerDivision.Location = new System.Drawing.Point(489, 64);
            this.cboCustomerDivision.Name = "cboCustomerDivision";
            this.cboCustomerDivision.Size = new System.Drawing.Size(196, 23);
            this.cboCustomerDivision.TabIndex = 9;
            this.cboCustomerDivision.SelectionChangeCommitted += new System.EventHandler(this.cboCustomerDivision_SelectionChangeCommitted);
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(473, 65);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 8;
            this.customLabel4.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(134, 97);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(15, 20);
            this.customLabel3.TabIndex = 11;
            this.customLabel3.Text = "*";
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomerDivision.Location = new System.Drawing.Point(393, 68);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(76, 15);
            this.lblCustomerDivision.TabIndex = 7;
            this.lblCustomerDivision.Text = "Cost Center :";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(472, 97);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 14;
            this.customLabel2.Text = "*";
            // 
            // cboItemCategory
            // 
            this.cboItemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboItemCategory.FormattingEnabled = true;
            this.cboItemCategory.Location = new System.Drawing.Point(150, 96);
            this.cboItemCategory.Name = "cboItemCategory";
            this.cboItemCategory.Size = new System.Drawing.Size(196, 23);
            this.cboItemCategory.TabIndex = 12;
            this.cboItemCategory.SelectionChangeCommitted += new System.EventHandler(this.cboItemCategory_SelectionChangeCommitted);
            // 
            // txtItem
            // 
            this.txtItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtItem.Location = new System.Drawing.Point(489, 97);
            this.txtItem.Margin = new System.Windows.Forms.Padding(0);
            this.txtItem.MaxLength = 256;
            this.txtItem.Name = "txtItem";
            this.txtItem.Size = new System.Drawing.Size(196, 21);
            this.txtItem.TabIndex = 15;
            this.txtItem.TextChanged += new System.EventHandler(this.txtItem_TextChanged);
            // 
            // lblItem
            // 
            this.lblItem.AutoSize = true;
            this.lblItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItem.Location = new System.Drawing.Point(401, 100);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(71, 15);
            this.lblItem.TabIndex = 13;
            this.lblItem.Text = "Linen Item :";
            // 
            // lblItemCategory
            // 
            this.lblItemCategory.AutoSize = true;
            this.lblItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItemCategory.Location = new System.Drawing.Point(11, 100);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(122, 15);
            this.lblItemCategory.TabIndex = 10;
            this.lblItemCategory.Text = "Linen Item Category :";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(355, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 353);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(699, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(274, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // lblLinenItemName
            // 
            this.lblLinenItemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLinenItemName.Location = new System.Drawing.Point(13, 12);
            this.lblLinenItemName.Name = "lblLinenItemName";
            this.lblLinenItemName.Size = new System.Drawing.Size(699, 24);
            this.lblLinenItemName.TabIndex = 34;
            this.lblLinenItemName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LaundryItemCreateEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(723, 420);
            this.Controls.Add(this.lblLinenItemName);
            this.Controls.Add(this.grpItemDetails);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LaundryItemCreateEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Editor";
            this.Load += new System.EventHandler(this.LaundryItemCreateEditForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LaundryItemCreateEditForm_KeyDown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.LaundryItemCreateEditForm_MouseClick);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.LaundryItemCreateEditForm_MouseMove);
            this.grpItemDetails.ResumeLayout(false);
            this.grpItemDetails.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpHandgerBar.ResumeLayout(false);
            this.grpHandgerBar.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpItemDetails;
        private CustomControls.CustomTextbox txtItem;
        private CustomControls.CustomLabel lblItem;
        private CustomControls.CustomLabel lblItemCategory;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomComboBox cboItemCategory;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel lblCustomerDivision;
        private CustomControls.CustomComboBox cboCustomerDivision;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomLabel lblOwner;
        private System.Windows.Forms.GroupBox grpHandgerBar;
        private CustomControls.CustomRadioButton rdoTenderCare;
        private CustomControls.CustomRadioButton rdoCustomer;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblStar;
        private CustomControls.CustomLabel lblUnitCost;
        private CustomControls.CustomDecimalTextBoxWithFourDecimals txtUnitCost;
        private CustomControls.CustomTextbox txtAbbreviation;
        private CustomControls.CustomLabel lblAbbreviation;
        private CustomControls.CustomTextbox txtNotes;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomDateTimePicker dtpCreated;
        private CustomControls.CustomDateTimePicker dtpAudited;
        private CustomControls.CustomLabel lblCreated;
        private CustomControls.CustomLabel lblAudited;
        private CustomControls.CustomLabel lblModified;
        private CustomControls.CustomDateTimePicker dtpModified;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomRadioButton rdoFullDry;
        private CustomControls.CustomRadioButton rdoFlatwork;
        private CustomControls.CustomLabel lblDepartment;
        private CustomControls.CustomRadioButton rdoDryClean;
        private CustomControls.CustomComboBox cboStatus;
        private CustomControls.CustomLabel lblStatus;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomLabel lblPercentVarianceTest;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomLabel lblLinenItemName;
        private CustomControls.CustomRadioButton rdbNonContractedItems;
        private CustomControls.CustomLabel customLabel5;
        private System.Windows.Forms.CheckBox chkKeyItem;
    }
}