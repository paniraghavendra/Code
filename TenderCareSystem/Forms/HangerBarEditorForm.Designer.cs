namespace TenderCareSystem.Forms
{
    partial class HangerBarEditorForm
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
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.grpCartDetails = new System.Windows.Forms.GroupBox();
            this.txtDiameter = new CustomControls.CustomDecimalTextBox(this.components);
            this.textHangerBarcode = new CustomControls.CustomTextbox(this.components);
            this.textHangerWeight = new CustomControls.CustomNumericTextBox(this.components);
            this.customLabel13 = new CustomControls.CustomLabel(this.components);
            this.lblHangerWeight = new CustomControls.CustomLabel(this.components);
            this.btnRFIDTransponder = new CustomControls.CustomButton(this.components);
            this.txtLength = new CustomControls.CustomDecimalTextBox(this.components);
            this.customLabel12 = new CustomControls.CustomLabel(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.cboStyle = new CustomControls.CustomComboBox(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.grpCartStatus = new System.Windows.Forms.GroupBox();
            this.rdo_No_HangerStatus = new CustomControls.CustomRadioButton(this.components);
            this.rdo_Yes_HangerStatus = new CustomControls.CustomRadioButton(this.components);
            this.lblCartStatus = new CustomControls.CustomLabel(this.components);
            this.grpBranded = new System.Windows.Forms.GroupBox();
            this.rdoPaddedNo = new CustomControls.CustomRadioButton(this.components);
            this.rdoPaddedYes = new CustomControls.CustomRadioButton(this.components);
            this.lblBranded = new CustomControls.CustomLabel(this.components);
            this.dtpCreated = new CustomControls.CustomDateTimePicker(this.components);
            this.lblCreated = new CustomControls.CustomLabel(this.components);
            this.lblModified = new CustomControls.CustomLabel(this.components);
            this.dtpModified = new CustomControls.CustomDateTimePicker(this.components);
            this.cboLocation = new CustomControls.CustomComboBox(this.components);
            this.lblLoation = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.lblHumanReadableCartID = new CustomControls.CustomLabel(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.grpCartDetails.SuspendLayout();
            this.grpCartStatus.SuspendLayout();
            this.grpBranded.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.grpButtons);
            this.groupBox1.Controls.Add(this.grpCartDetails);
            this.groupBox1.Location = new System.Drawing.Point(16, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(706, 666);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(7, 598);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(692, 61);
            this.grpButtons.TabIndex = 3;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(347, 23);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(239, 23);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 28);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpCartDetails
            // 
            this.grpCartDetails.Controls.Add(this.txtDiameter);
            this.grpCartDetails.Controls.Add(this.textHangerBarcode);
            this.grpCartDetails.Controls.Add(this.textHangerWeight);
            this.grpCartDetails.Controls.Add(this.customLabel13);
            this.grpCartDetails.Controls.Add(this.lblHangerWeight);
            this.grpCartDetails.Controls.Add(this.btnRFIDTransponder);
            this.grpCartDetails.Controls.Add(this.txtLength);
            this.grpCartDetails.Controls.Add(this.customLabel12);
            this.grpCartDetails.Controls.Add(this.customLabel11);
            this.grpCartDetails.Controls.Add(this.customLabel10);
            this.grpCartDetails.Controls.Add(this.customLabel9);
            this.grpCartDetails.Controls.Add(this.customLabel8);
            this.grpCartDetails.Controls.Add(this.customLabel7);
            this.grpCartDetails.Controls.Add(this.customLabel5);
            this.grpCartDetails.Controls.Add(this.customLabel3);
            this.grpCartDetails.Controls.Add(this.customLabel6);
            this.grpCartDetails.Controls.Add(this.customLabel4);
            this.grpCartDetails.Controls.Add(this.cboStyle);
            this.grpCartDetails.Controls.Add(this.customLabel1);
            this.grpCartDetails.Controls.Add(this.grpCartStatus);
            this.grpCartDetails.Controls.Add(this.lblCartStatus);
            this.grpCartDetails.Controls.Add(this.grpBranded);
            this.grpCartDetails.Controls.Add(this.lblBranded);
            this.grpCartDetails.Controls.Add(this.dtpCreated);
            this.grpCartDetails.Controls.Add(this.lblCreated);
            this.grpCartDetails.Controls.Add(this.lblModified);
            this.grpCartDetails.Controls.Add(this.dtpModified);
            this.grpCartDetails.Controls.Add(this.cboLocation);
            this.grpCartDetails.Controls.Add(this.lblLoation);
            this.grpCartDetails.Controls.Add(this.customLabel2);
            this.grpCartDetails.Controls.Add(this.lblHumanReadableCartID);
            this.grpCartDetails.Location = new System.Drawing.Point(6, 16);
            this.grpCartDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpCartDetails.Name = "grpCartDetails";
            this.grpCartDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpCartDetails.Size = new System.Drawing.Size(694, 577);
            this.grpCartDetails.TabIndex = 2;
            this.grpCartDetails.TabStop = false;
            this.grpCartDetails.Enter += new System.EventHandler(this.grpCartDetails_Enter);
            // 
            // txtDiameter
            // 
            this.txtDiameter.Location = new System.Drawing.Point(308, 188);
            this.txtDiameter.Name = "txtDiameter";
            this.txtDiameter.Size = new System.Drawing.Size(214, 22);
            this.txtDiameter.TabIndex = 78;
            this.txtDiameter.Text = "0.00";
            this.txtDiameter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textHangerBarcode
            // 
            this.textHangerBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.textHangerBarcode.Location = new System.Drawing.Point(307, 96);
            this.textHangerBarcode.Margin = new System.Windows.Forms.Padding(0);
            this.textHangerBarcode.MaxLength = 5;
            this.textHangerBarcode.Name = "textHangerBarcode";
            this.textHangerBarcode.Size = new System.Drawing.Size(214, 24);
            this.textHangerBarcode.TabIndex = 77;
            this.textHangerBarcode.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textHangerBarcode.Leave += new System.EventHandler(this.textHangerBarcode_Leave_1);
            // 
            // textHangerWeight
            // 
            this.textHangerWeight.Location = new System.Drawing.Point(305, 516);
            this.textHangerWeight.Name = "textHangerWeight";
            this.textHangerWeight.Size = new System.Drawing.Size(216, 22);
            this.textHangerWeight.TabIndex = 76;
            this.textHangerWeight.Text = "0";
            this.textHangerWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel13
            // 
            this.customLabel13.AutoSize = true;
            this.customLabel13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel13.ForeColor = System.Drawing.Color.Red;
            this.customLabel13.Location = new System.Drawing.Point(279, 518);
            this.customLabel13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel13.Name = "customLabel13";
            this.customLabel13.Size = new System.Drawing.Size(20, 25);
            this.customLabel13.TabIndex = 75;
            this.customLabel13.Text = "*";
            // 
            // lblHangerWeight
            // 
            this.lblHangerWeight.AutoSize = true;
            this.lblHangerWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHangerWeight.Location = new System.Drawing.Point(111, 520);
            this.lblHangerWeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHangerWeight.Name = "lblHangerWeight";
            this.lblHangerWeight.Size = new System.Drawing.Size(62, 18);
            this.lblHangerWeight.TabIndex = 74;
            this.lblHangerWeight.Text = "Weight :";
            // 
            // btnRFIDTransponder
            // 
            this.btnRFIDTransponder.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnRFIDTransponder.Location = new System.Drawing.Point(305, 49);
            this.btnRFIDTransponder.Margin = new System.Windows.Forms.Padding(4);
            this.btnRFIDTransponder.Name = "btnRFIDTransponder";
            this.btnRFIDTransponder.Size = new System.Drawing.Size(216, 30);
            this.btnRFIDTransponder.TabIndex = 72;
            this.btnRFIDTransponder.Text = "RFID Transponder";
            this.btnRFIDTransponder.Visible = false;
            // 
            // txtLength
            // 
            this.txtLength.Location = new System.Drawing.Point(307, 141);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(214, 22);
            this.txtLength.TabIndex = 71;
            this.txtLength.Text = "0.00";
            this.txtLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel12
            // 
            this.customLabel12.AutoSize = true;
            this.customLabel12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel12.ForeColor = System.Drawing.Color.Red;
            this.customLabel12.Location = new System.Drawing.Point(279, 459);
            this.customLabel12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel12.Name = "customLabel12";
            this.customLabel12.Size = new System.Drawing.Size(20, 25);
            this.customLabel12.TabIndex = 68;
            this.customLabel12.Text = "*";
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(279, 415);
            this.customLabel11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(20, 25);
            this.customLabel11.TabIndex = 67;
            this.customLabel11.Text = "*";
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel10.ForeColor = System.Drawing.Color.Red;
            this.customLabel10.Location = new System.Drawing.Point(279, 361);
            this.customLabel10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(20, 25);
            this.customLabel10.TabIndex = 66;
            this.customLabel10.Text = "*";
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(279, 317);
            this.customLabel9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(20, 25);
            this.customLabel9.TabIndex = 65;
            this.customLabel9.Text = "*";
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel8.ForeColor = System.Drawing.Color.Red;
            this.customLabel8.Location = new System.Drawing.Point(279, 273);
            this.customLabel8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(20, 25);
            this.customLabel8.TabIndex = 64;
            this.customLabel8.Text = "*";
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(279, 229);
            this.customLabel7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(20, 25);
            this.customLabel7.TabIndex = 63;
            this.customLabel7.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(279, 185);
            this.customLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(20, 25);
            this.customLabel5.TabIndex = 62;
            this.customLabel5.Text = "*";
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(279, 141);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(20, 25);
            this.customLabel3.TabIndex = 61;
            this.customLabel3.Text = "*";
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel6.Location = new System.Drawing.Point(111, 187);
            this.customLabel6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(76, 18);
            this.customLabel6.TabIndex = 59;
            this.customLabel6.Text = "Diameter :";
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel4.Location = new System.Drawing.Point(111, 142);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(64, 18);
            this.customLabel4.TabIndex = 57;
            this.customLabel4.Text = "Length. :";
            // 
            // cboStyle
            // 
            this.cboStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboStyle.FormattingEnabled = true;
            this.cboStyle.Location = new System.Drawing.Point(305, 316);
            this.cboStyle.Margin = new System.Windows.Forms.Padding(4);
            this.cboStyle.Name = "cboStyle";
            this.cboStyle.Size = new System.Drawing.Size(213, 26);
            this.cboStyle.TabIndex = 56;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(111, 322);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(48, 18);
            this.customLabel1.TabIndex = 55;
            this.customLabel1.Text = "Style :";
            // 
            // grpCartStatus
            // 
            this.grpCartStatus.Controls.Add(this.rdo_No_HangerStatus);
            this.grpCartStatus.Controls.Add(this.rdo_Yes_HangerStatus);
            this.grpCartStatus.Location = new System.Drawing.Point(306, 451);
            this.grpCartStatus.Margin = new System.Windows.Forms.Padding(4);
            this.grpCartStatus.Name = "grpCartStatus";
            this.grpCartStatus.Padding = new System.Windows.Forms.Padding(4);
            this.grpCartStatus.Size = new System.Drawing.Size(215, 50);
            this.grpCartStatus.TabIndex = 53;
            this.grpCartStatus.TabStop = false;
            // 
            // rdo_No_HangerStatus
            // 
            this.rdo_No_HangerStatus.AutoSize = true;
            this.rdo_No_HangerStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_No_HangerStatus.Location = new System.Drawing.Point(100, 18);
            this.rdo_No_HangerStatus.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_No_HangerStatus.Name = "rdo_No_HangerStatus";
            this.rdo_No_HangerStatus.Size = new System.Drawing.Size(83, 22);
            this.rdo_No_HangerStatus.TabIndex = 1;
            this.rdo_No_HangerStatus.Text = "In Active";
            this.rdo_No_HangerStatus.UseVisualStyleBackColor = true;
            // 
            // rdo_Yes_HangerStatus
            // 
            this.rdo_Yes_HangerStatus.AutoSize = true;
            this.rdo_Yes_HangerStatus.Checked = true;
            this.rdo_Yes_HangerStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdo_Yes_HangerStatus.Location = new System.Drawing.Point(13, 18);
            this.rdo_Yes_HangerStatus.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_Yes_HangerStatus.Name = "rdo_Yes_HangerStatus";
            this.rdo_Yes_HangerStatus.Size = new System.Drawing.Size(68, 22);
            this.rdo_Yes_HangerStatus.TabIndex = 0;
            this.rdo_Yes_HangerStatus.TabStop = true;
            this.rdo_Yes_HangerStatus.Text = "Active";
            this.rdo_Yes_HangerStatus.UseVisualStyleBackColor = true;
            // 
            // lblCartStatus
            // 
            this.lblCartStatus.AutoSize = true;
            this.lblCartStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartStatus.Location = new System.Drawing.Point(111, 467);
            this.lblCartStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartStatus.Name = "lblCartStatus";
            this.lblCartStatus.Size = new System.Drawing.Size(58, 18);
            this.lblCartStatus.TabIndex = 52;
            this.lblCartStatus.Text = "Status :";
            // 
            // grpBranded
            // 
            this.grpBranded.Controls.Add(this.rdoPaddedNo);
            this.grpBranded.Controls.Add(this.rdoPaddedYes);
            this.grpBranded.Location = new System.Drawing.Point(306, 394);
            this.grpBranded.Margin = new System.Windows.Forms.Padding(4);
            this.grpBranded.Name = "grpBranded";
            this.grpBranded.Padding = new System.Windows.Forms.Padding(4);
            this.grpBranded.Size = new System.Drawing.Size(139, 50);
            this.grpBranded.TabIndex = 30;
            this.grpBranded.TabStop = false;
            // 
            // rdoPaddedNo
            // 
            this.rdoPaddedNo.AutoSize = true;
            this.rdoPaddedNo.Checked = true;
            this.rdoPaddedNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPaddedNo.Location = new System.Drawing.Point(76, 18);
            this.rdoPaddedNo.Margin = new System.Windows.Forms.Padding(4);
            this.rdoPaddedNo.Name = "rdoPaddedNo";
            this.rdoPaddedNo.Size = new System.Drawing.Size(49, 22);
            this.rdoPaddedNo.TabIndex = 1;
            this.rdoPaddedNo.TabStop = true;
            this.rdoPaddedNo.Text = "No";
            this.rdoPaddedNo.UseVisualStyleBackColor = true;
            // 
            // rdoPaddedYes
            // 
            this.rdoPaddedYes.AutoSize = true;
            this.rdoPaddedYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoPaddedYes.Location = new System.Drawing.Point(8, 18);
            this.rdoPaddedYes.Margin = new System.Windows.Forms.Padding(4);
            this.rdoPaddedYes.Name = "rdoPaddedYes";
            this.rdoPaddedYes.Size = new System.Drawing.Size(54, 22);
            this.rdoPaddedYes.TabIndex = 0;
            this.rdoPaddedYes.Text = "Yes";
            this.rdoPaddedYes.UseVisualStyleBackColor = true;
            // 
            // lblBranded
            // 
            this.lblBranded.AutoSize = true;
            this.lblBranded.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBranded.Location = new System.Drawing.Point(111, 422);
            this.lblBranded.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBranded.Name = "lblBranded";
            this.lblBranded.Size = new System.Drawing.Size(66, 18);
            this.lblBranded.TabIndex = 29;
            this.lblBranded.Text = "Padded :";
            // 
            // dtpCreated
            // 
            this.dtpCreated.CustomFormat = "MM/dd/yyyy";
            this.dtpCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpCreated.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreated.Location = new System.Drawing.Point(305, 229);
            this.dtpCreated.Margin = new System.Windows.Forms.Padding(4);
            this.dtpCreated.Name = "dtpCreated";
            this.dtpCreated.Size = new System.Drawing.Size(121, 24);
            this.dtpCreated.TabIndex = 34;
            // 
            // lblCreated
            // 
            this.lblCreated.AutoSize = true;
            this.lblCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCreated.Location = new System.Drawing.Point(111, 232);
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
            this.lblModified.Location = new System.Drawing.Point(111, 277);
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
            this.dtpModified.Location = new System.Drawing.Point(305, 275);
            this.dtpModified.Margin = new System.Windows.Forms.Padding(4);
            this.dtpModified.Name = "dtpModified";
            this.dtpModified.Size = new System.Drawing.Size(121, 24);
            this.dtpModified.TabIndex = 38;
            // 
            // cboLocation
            // 
            this.cboLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboLocation.FormattingEnabled = true;
            this.cboLocation.Location = new System.Drawing.Point(305, 359);
            this.cboLocation.Margin = new System.Windows.Forms.Padding(4);
            this.cboLocation.Name = "cboLocation";
            this.cboLocation.Size = new System.Drawing.Size(213, 26);
            this.cboLocation.TabIndex = 36;
            // 
            // lblLoation
            // 
            this.lblLoation.AutoSize = true;
            this.lblLoation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLoation.Location = new System.Drawing.Point(111, 367);
            this.lblLoation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoation.Name = "lblLoation";
            this.lblLoation.Size = new System.Drawing.Size(126, 18);
            this.lblLoation.TabIndex = 35;
            this.lblLoation.Text = "Current Location :";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(279, 97);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(20, 25);
            this.customLabel2.TabIndex = 2;
            this.customLabel2.Text = "*";
            // 
            // lblHumanReadableCartID
            // 
            this.lblHumanReadableCartID.AutoSize = true;
            this.lblHumanReadableCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblHumanReadableCartID.Location = new System.Drawing.Point(111, 97);
            this.lblHumanReadableCartID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHumanReadableCartID.Name = "lblHumanReadableCartID";
            this.lblHumanReadableCartID.Size = new System.Drawing.Size(102, 18);
            this.lblHumanReadableCartID.TabIndex = 1;
            this.lblHumanReadableCartID.Text = "Barcode ID # :";
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // HangerBarEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 690);
            this.Controls.Add(this.groupBox1);
            this.Name = "HangerBarEditorForm";
            this.Text = "Hanger Bar";
            this.Load += new System.EventHandler(this.HangerBarEditorForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.grpButtons.ResumeLayout(false);
            this.grpCartDetails.ResumeLayout(false);
            this.grpCartDetails.PerformLayout();
            this.grpCartStatus.ResumeLayout(false);
            this.grpCartStatus.PerformLayout();
            this.grpBranded.ResumeLayout(false);
            this.grpBranded.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpCartDetails;
        private System.Windows.Forms.GroupBox grpCartStatus;
        private CustomControls.CustomRadioButton rdo_No_HangerStatus;
        private CustomControls.CustomRadioButton rdo_Yes_HangerStatus;
        private CustomControls.CustomLabel lblCartStatus;
        private System.Windows.Forms.GroupBox grpBranded;
        private CustomControls.CustomRadioButton rdoPaddedNo;
        private CustomControls.CustomRadioButton rdoPaddedYes;
        private CustomControls.CustomLabel lblBranded;
        private CustomControls.CustomDateTimePicker dtpCreated;
        private CustomControls.CustomLabel lblCreated;
        private CustomControls.CustomLabel lblModified;
        private CustomControls.CustomDateTimePicker dtpModified;
        private CustomControls.CustomComboBox cboLocation;
        private CustomControls.CustomLabel lblLoation;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel lblHumanReadableCartID;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomComboBox cboStyle;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel6;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel12;
        private CustomControls.CustomLabel customLabel11;
        private CustomControls.CustomLabel customLabel10;
        private CustomControls.CustomLabel customLabel9;
        private CustomControls.CustomLabel customLabel8;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomDecimalTextBox txtLength;
        private CustomControls.CustomButton btnRFIDTransponder;
        private CustomControls.CustomNumericTextBox textHangerWeight;
        private CustomControls.CustomLabel customLabel13;
        private CustomControls.CustomLabel lblHangerWeight;
        private CustomControls.CustomTextbox textHangerBarcode;
        private CustomControls.CustomDecimalTextBox txtDiameter;
    }
}