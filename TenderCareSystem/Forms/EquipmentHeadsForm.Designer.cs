namespace TenderCareSystem.Forms
{
    partial class EquipmentHeadsForm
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
            this.grpAssetGroup = new System.Windows.Forms.GroupBox();
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.txtAssetGroup = new CustomControls.CustomTextbox(this.components);
            this.lblAssetGroup = new CustomControls.CustomLabel(this.components);
            this.grpCategory = new System.Windows.Forms.GroupBox();
            this.cboAssetGroupCategory = new CustomControls.CustomComboBox(this.components);
            this.customLabel21 = new CustomControls.CustomLabel(this.components);
            this.txtCategory = new CustomControls.CustomTextbox(this.components);
            this.lblCategory = new CustomControls.CustomLabel(this.components);
            this.customLabel19 = new CustomControls.CustomLabel(this.components);
            this.lblAssetGroupCategory = new CustomControls.CustomLabel(this.components);
            this.grpType = new System.Windows.Forms.GroupBox();
            this.customLabel24 = new CustomControls.CustomLabel(this.components);
            this.lblType = new CustomControls.CustomLabel(this.components);
            this.txtType = new CustomControls.CustomTextbox(this.components);
            this.cboCategoryType = new CustomControls.CustomComboBox(this.components);
            this.cboAssetGroupType = new CustomControls.CustomComboBox(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.lblCategoryType = new CustomControls.CustomLabel(this.components);
            this.customLabel13 = new CustomControls.CustomLabel(this.components);
            this.lblAssetGroupType = new CustomControls.CustomLabel(this.components);
            this.grpSubassembly = new System.Windows.Forms.GroupBox();
            this.customLabel15 = new CustomControls.CustomLabel(this.components);
            this.lblSubassembly = new CustomControls.CustomLabel(this.components);
            this.txtSubassembly = new CustomControls.CustomTextbox(this.components);
            this.cboTypeSubassembly = new CustomControls.CustomComboBox(this.components);
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.lblTypeSubassembly = new CustomControls.CustomLabel(this.components);
            this.cboCategorySubassembly = new CustomControls.CustomComboBox(this.components);
            this.cboAssetGroupSubassembly = new CustomControls.CustomComboBox(this.components);
            this.customLabel9 = new CustomControls.CustomLabel(this.components);
            this.lblCategorySubassembly = new CustomControls.CustomLabel(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.lblAssetGroupSubassembly = new CustomControls.CustomLabel(this.components);
            this.grpDesignation = new System.Windows.Forms.GroupBox();
            this.cboSubassemblyDesignation = new CustomControls.CustomComboBox(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.lblSubassemblyDesignation = new CustomControls.CustomLabel(this.components);
            this.cboTypeDesignation = new CustomControls.CustomComboBox(this.components);
            this.customLabel26 = new CustomControls.CustomLabel(this.components);
            this.lblDesignation = new CustomControls.CustomLabel(this.components);
            this.txtDesignation = new CustomControls.CustomTextbox(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.lblTypeDesignation = new CustomControls.CustomLabel(this.components);
            this.cboCategoryDesignation = new CustomControls.CustomComboBox(this.components);
            this.cboAssetGroupDesignation = new CustomControls.CustomComboBox(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.lblCategoryDesignation = new CustomControls.CustomLabel(this.components);
            this.customLabel14 = new CustomControls.CustomLabel(this.components);
            this.lblAssetGroupDesignation = new CustomControls.CustomLabel(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpButtons.SuspendLayout();
            this.grpAssetGroup.SuspendLayout();
            this.grpCategory.SuspendLayout();
            this.grpType.SuspendLayout();
            this.grpSubassembly.SuspendLayout();
            this.grpDesignation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 198);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(339, 55);
            this.grpButtons.TabIndex = 5;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(172, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(91, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // grpAssetGroup
            // 
            this.grpAssetGroup.Controls.Add(this.customLabel2);
            this.grpAssetGroup.Controls.Add(this.txtAssetGroup);
            this.grpAssetGroup.Controls.Add(this.lblAssetGroup);
            this.grpAssetGroup.Location = new System.Drawing.Point(12, 12);
            this.grpAssetGroup.Name = "grpAssetGroup";
            this.grpAssetGroup.Size = new System.Drawing.Size(339, 180);
            this.grpAssetGroup.TabIndex = 0;
            this.grpAssetGroup.TabStop = false;
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(96, 83);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 1;
            this.customLabel2.Text = "*";
            // 
            // txtAssetGroup
            // 
            this.txtAssetGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAssetGroup.Location = new System.Drawing.Point(114, 83);
            this.txtAssetGroup.Margin = new System.Windows.Forms.Padding(0);
            this.txtAssetGroup.Name = "txtAssetGroup";
            this.txtAssetGroup.Size = new System.Drawing.Size(205, 21);
            this.txtAssetGroup.TabIndex = 2;
            this.txtAssetGroup.TextChanged += new System.EventHandler(this.txtAssetGroup_TextChanged);
            // 
            // lblAssetGroup
            // 
            this.lblAssetGroup.AutoSize = true;
            this.lblAssetGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAssetGroup.Location = new System.Drawing.Point(20, 86);
            this.lblAssetGroup.Name = "lblAssetGroup";
            this.lblAssetGroup.Size = new System.Drawing.Size(79, 15);
            this.lblAssetGroup.TabIndex = 0;
            this.lblAssetGroup.Text = "Asset Group :";
            // 
            // grpCategory
            // 
            this.grpCategory.Controls.Add(this.cboAssetGroupCategory);
            this.grpCategory.Controls.Add(this.customLabel21);
            this.grpCategory.Controls.Add(this.txtCategory);
            this.grpCategory.Controls.Add(this.lblCategory);
            this.grpCategory.Controls.Add(this.customLabel19);
            this.grpCategory.Controls.Add(this.lblAssetGroupCategory);
            this.grpCategory.Location = new System.Drawing.Point(12, 12);
            this.grpCategory.Name = "grpCategory";
            this.grpCategory.Size = new System.Drawing.Size(339, 180);
            this.grpCategory.TabIndex = 1;
            this.grpCategory.TabStop = false;
            // 
            // cboAssetGroupCategory
            // 
            this.cboAssetGroupCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssetGroupCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAssetGroupCategory.FormattingEnabled = true;
            this.cboAssetGroupCategory.Location = new System.Drawing.Point(114, 67);
            this.cboAssetGroupCategory.Name = "cboAssetGroupCategory";
            this.cboAssetGroupCategory.Size = new System.Drawing.Size(205, 23);
            this.cboAssetGroupCategory.TabIndex = 2;
            this.cboAssetGroupCategory.SelectedIndexChanged += new System.EventHandler(this.cboAssetGroupCategory_SelectedIndexChanged);
            // 
            // customLabel21
            // 
            this.customLabel21.AutoSize = true;
            this.customLabel21.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel21.ForeColor = System.Drawing.Color.Red;
            this.customLabel21.Location = new System.Drawing.Point(96, 98);
            this.customLabel21.Name = "customLabel21";
            this.customLabel21.Size = new System.Drawing.Size(15, 20);
            this.customLabel21.TabIndex = 4;
            this.customLabel21.Text = "*";
            // 
            // txtCategory
            // 
            this.txtCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCategory.Location = new System.Drawing.Point(114, 98);
            this.txtCategory.Margin = new System.Windows.Forms.Padding(0);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new System.Drawing.Size(205, 21);
            this.txtCategory.TabIndex = 5;
            this.txtCategory.TextChanged += new System.EventHandler(this.txtCategory_TextChanged);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategory.Location = new System.Drawing.Point(38, 101);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(61, 15);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Category :";
            // 
            // customLabel19
            // 
            this.customLabel19.AutoSize = true;
            this.customLabel19.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel19.ForeColor = System.Drawing.Color.Red;
            this.customLabel19.Location = new System.Drawing.Point(96, 68);
            this.customLabel19.Name = "customLabel19";
            this.customLabel19.Size = new System.Drawing.Size(15, 20);
            this.customLabel19.TabIndex = 1;
            this.customLabel19.Text = "*";
            // 
            // lblAssetGroupCategory
            // 
            this.lblAssetGroupCategory.AutoSize = true;
            this.lblAssetGroupCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAssetGroupCategory.Location = new System.Drawing.Point(20, 70);
            this.lblAssetGroupCategory.Name = "lblAssetGroupCategory";
            this.lblAssetGroupCategory.Size = new System.Drawing.Size(79, 15);
            this.lblAssetGroupCategory.TabIndex = 0;
            this.lblAssetGroupCategory.Text = "Asset Group :";
            // 
            // grpType
            // 
            this.grpType.Controls.Add(this.customLabel24);
            this.grpType.Controls.Add(this.lblType);
            this.grpType.Controls.Add(this.txtType);
            this.grpType.Controls.Add(this.cboCategoryType);
            this.grpType.Controls.Add(this.cboAssetGroupType);
            this.grpType.Controls.Add(this.customLabel1);
            this.grpType.Controls.Add(this.lblCategoryType);
            this.grpType.Controls.Add(this.customLabel13);
            this.grpType.Controls.Add(this.lblAssetGroupType);
            this.grpType.Location = new System.Drawing.Point(12, 12);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(339, 180);
            this.grpType.TabIndex = 2;
            this.grpType.TabStop = false;
            // 
            // customLabel24
            // 
            this.customLabel24.AutoSize = true;
            this.customLabel24.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel24.ForeColor = System.Drawing.Color.Red;
            this.customLabel24.Location = new System.Drawing.Point(96, 113);
            this.customLabel24.Name = "customLabel24";
            this.customLabel24.Size = new System.Drawing.Size(15, 20);
            this.customLabel24.TabIndex = 7;
            this.customLabel24.Text = "*";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblType.Location = new System.Drawing.Point(59, 116);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(39, 15);
            this.lblType.TabIndex = 6;
            this.lblType.Text = "Type :";
            // 
            // txtType
            // 
            this.txtType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtType.Location = new System.Drawing.Point(114, 113);
            this.txtType.Margin = new System.Windows.Forms.Padding(0);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(205, 21);
            this.txtType.TabIndex = 8;
            this.txtType.TextChanged += new System.EventHandler(this.txtType_TextChanged);
            // 
            // cboCategoryType
            // 
            this.cboCategoryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoryType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCategoryType.FormattingEnabled = true;
            this.cboCategoryType.Location = new System.Drawing.Point(114, 83);
            this.cboCategoryType.Name = "cboCategoryType";
            this.cboCategoryType.Size = new System.Drawing.Size(205, 23);
            this.cboCategoryType.TabIndex = 5;
            this.cboCategoryType.SelectedIndexChanged += new System.EventHandler(this.cboCategoryType_SelectedIndexChanged);
            // 
            // cboAssetGroupType
            // 
            this.cboAssetGroupType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssetGroupType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAssetGroupType.FormattingEnabled = true;
            this.cboAssetGroupType.Location = new System.Drawing.Point(114, 52);
            this.cboAssetGroupType.Name = "cboAssetGroupType";
            this.cboAssetGroupType.Size = new System.Drawing.Size(205, 23);
            this.cboAssetGroupType.TabIndex = 2;
            this.cboAssetGroupType.SelectedIndexChanged += new System.EventHandler(this.cboAssetGroupType_SelectedIndexChanged);
            this.cboAssetGroupType.SelectionChangeCommitted += new System.EventHandler(this.cboAssetGroupType_SelectionChangeCommitted);
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(96, 85);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 4;
            this.customLabel1.Text = "*";
            // 
            // lblCategoryType
            // 
            this.lblCategoryType.AutoSize = true;
            this.lblCategoryType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategoryType.Location = new System.Drawing.Point(37, 86);
            this.lblCategoryType.Name = "lblCategoryType";
            this.lblCategoryType.Size = new System.Drawing.Size(61, 15);
            this.lblCategoryType.TabIndex = 3;
            this.lblCategoryType.Text = "Category :";
            // 
            // customLabel13
            // 
            this.customLabel13.AutoSize = true;
            this.customLabel13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel13.ForeColor = System.Drawing.Color.Red;
            this.customLabel13.Location = new System.Drawing.Point(96, 53);
            this.customLabel13.Name = "customLabel13";
            this.customLabel13.Size = new System.Drawing.Size(15, 20);
            this.customLabel13.TabIndex = 1;
            this.customLabel13.Text = "*";
            // 
            // lblAssetGroupType
            // 
            this.lblAssetGroupType.AutoSize = true;
            this.lblAssetGroupType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAssetGroupType.Location = new System.Drawing.Point(19, 55);
            this.lblAssetGroupType.Name = "lblAssetGroupType";
            this.lblAssetGroupType.Size = new System.Drawing.Size(79, 15);
            this.lblAssetGroupType.TabIndex = 0;
            this.lblAssetGroupType.Text = "Asset Group :";
            // 
            // grpSubassembly
            // 
            this.grpSubassembly.Controls.Add(this.customLabel15);
            this.grpSubassembly.Controls.Add(this.lblSubassembly);
            this.grpSubassembly.Controls.Add(this.txtSubassembly);
            this.grpSubassembly.Controls.Add(this.cboTypeSubassembly);
            this.grpSubassembly.Controls.Add(this.customLabel7);
            this.grpSubassembly.Controls.Add(this.lblTypeSubassembly);
            this.grpSubassembly.Controls.Add(this.cboCategorySubassembly);
            this.grpSubassembly.Controls.Add(this.cboAssetGroupSubassembly);
            this.grpSubassembly.Controls.Add(this.customLabel9);
            this.grpSubassembly.Controls.Add(this.lblCategorySubassembly);
            this.grpSubassembly.Controls.Add(this.customLabel11);
            this.grpSubassembly.Controls.Add(this.lblAssetGroupSubassembly);
            this.grpSubassembly.Location = new System.Drawing.Point(12, 12);
            this.grpSubassembly.Name = "grpSubassembly";
            this.grpSubassembly.Size = new System.Drawing.Size(339, 180);
            this.grpSubassembly.TabIndex = 3;
            this.grpSubassembly.TabStop = false;
            // 
            // customLabel15
            // 
            this.customLabel15.AutoSize = true;
            this.customLabel15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel15.ForeColor = System.Drawing.Color.Red;
            this.customLabel15.Location = new System.Drawing.Point(100, 130);
            this.customLabel15.Name = "customLabel15";
            this.customLabel15.Size = new System.Drawing.Size(15, 20);
            this.customLabel15.TabIndex = 10;
            this.customLabel15.Text = "*";
            // 
            // lblSubassembly
            // 
            this.lblSubassembly.AutoSize = true;
            this.lblSubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSubassembly.Location = new System.Drawing.Point(15, 132);
            this.lblSubassembly.Name = "lblSubassembly";
            this.lblSubassembly.Size = new System.Drawing.Size(87, 15);
            this.lblSubassembly.TabIndex = 9;
            this.lblSubassembly.Text = "Subassembly :";
            // 
            // txtSubassembly
            // 
            this.txtSubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSubassembly.Location = new System.Drawing.Point(118, 129);
            this.txtSubassembly.Margin = new System.Windows.Forms.Padding(0);
            this.txtSubassembly.Name = "txtSubassembly";
            this.txtSubassembly.Size = new System.Drawing.Size(205, 21);
            this.txtSubassembly.TabIndex = 11;
            this.txtSubassembly.TextChanged += new System.EventHandler(this.txtSubassembly_TextChanged);
            // 
            // cboTypeSubassembly
            // 
            this.cboTypeSubassembly.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTypeSubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTypeSubassembly.FormattingEnabled = true;
            this.cboTypeSubassembly.Location = new System.Drawing.Point(118, 98);
            this.cboTypeSubassembly.Name = "cboTypeSubassembly";
            this.cboTypeSubassembly.Size = new System.Drawing.Size(205, 23);
            this.cboTypeSubassembly.TabIndex = 8;
            this.cboTypeSubassembly.SelectedIndexChanged += new System.EventHandler(this.cboTypeSubassembly_SelectedIndexChanged);
            this.cboTypeSubassembly.SelectionChangeCommitted += new System.EventHandler(this.cboTypeSubassembly_SelectionChangeCommitted);
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(100, 99);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(15, 20);
            this.customLabel7.TabIndex = 7;
            this.customLabel7.Text = "*";
            // 
            // lblTypeSubassembly
            // 
            this.lblTypeSubassembly.AutoSize = true;
            this.lblTypeSubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTypeSubassembly.Location = new System.Drawing.Point(63, 102);
            this.lblTypeSubassembly.Name = "lblTypeSubassembly";
            this.lblTypeSubassembly.Size = new System.Drawing.Size(39, 15);
            this.lblTypeSubassembly.TabIndex = 6;
            this.lblTypeSubassembly.Text = "Type :";
            // 
            // cboCategorySubassembly
            // 
            this.cboCategorySubassembly.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategorySubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCategorySubassembly.FormattingEnabled = true;
            this.cboCategorySubassembly.Location = new System.Drawing.Point(118, 68);
            this.cboCategorySubassembly.Name = "cboCategorySubassembly";
            this.cboCategorySubassembly.Size = new System.Drawing.Size(205, 23);
            this.cboCategorySubassembly.TabIndex = 5;
            this.cboCategorySubassembly.SelectedIndexChanged += new System.EventHandler(this.cboCategorySubassembly_SelectedIndexChanged);
            this.cboCategorySubassembly.SelectionChangeCommitted += new System.EventHandler(this.cboCategorySubassembly_SelectionChangeCommitted);
            // 
            // cboAssetGroupSubassembly
            // 
            this.cboAssetGroupSubassembly.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssetGroupSubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAssetGroupSubassembly.FormattingEnabled = true;
            this.cboAssetGroupSubassembly.Location = new System.Drawing.Point(118, 37);
            this.cboAssetGroupSubassembly.Name = "cboAssetGroupSubassembly";
            this.cboAssetGroupSubassembly.Size = new System.Drawing.Size(205, 23);
            this.cboAssetGroupSubassembly.TabIndex = 2;
            this.cboAssetGroupSubassembly.SelectedIndexChanged += new System.EventHandler(this.cboAssetGroupSubassembly_SelectedIndexChanged);
            this.cboAssetGroupSubassembly.SelectionChangeCommitted += new System.EventHandler(this.cboAssetGroupSubassembly_SelectionChangeCommitted);
            // 
            // customLabel9
            // 
            this.customLabel9.AutoSize = true;
            this.customLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel9.ForeColor = System.Drawing.Color.Red;
            this.customLabel9.Location = new System.Drawing.Point(100, 70);
            this.customLabel9.Name = "customLabel9";
            this.customLabel9.Size = new System.Drawing.Size(15, 20);
            this.customLabel9.TabIndex = 4;
            this.customLabel9.Text = "*";
            // 
            // lblCategorySubassembly
            // 
            this.lblCategorySubassembly.AutoSize = true;
            this.lblCategorySubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategorySubassembly.Location = new System.Drawing.Point(41, 73);
            this.lblCategorySubassembly.Name = "lblCategorySubassembly";
            this.lblCategorySubassembly.Size = new System.Drawing.Size(61, 15);
            this.lblCategorySubassembly.TabIndex = 3;
            this.lblCategorySubassembly.Text = "Category :";
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(100, 39);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(15, 20);
            this.customLabel11.TabIndex = 1;
            this.customLabel11.Text = "*";
            // 
            // lblAssetGroupSubassembly
            // 
            this.lblAssetGroupSubassembly.AutoSize = true;
            this.lblAssetGroupSubassembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAssetGroupSubassembly.Location = new System.Drawing.Point(23, 41);
            this.lblAssetGroupSubassembly.Name = "lblAssetGroupSubassembly";
            this.lblAssetGroupSubassembly.Size = new System.Drawing.Size(79, 15);
            this.lblAssetGroupSubassembly.TabIndex = 0;
            this.lblAssetGroupSubassembly.Text = "Asset Group :";
            // 
            // grpDesignation
            // 
            this.grpDesignation.Controls.Add(this.cboSubassemblyDesignation);
            this.grpDesignation.Controls.Add(this.customLabel3);
            this.grpDesignation.Controls.Add(this.lblSubassemblyDesignation);
            this.grpDesignation.Controls.Add(this.cboTypeDesignation);
            this.grpDesignation.Controls.Add(this.customLabel26);
            this.grpDesignation.Controls.Add(this.lblDesignation);
            this.grpDesignation.Controls.Add(this.txtDesignation);
            this.grpDesignation.Controls.Add(this.customLabel4);
            this.grpDesignation.Controls.Add(this.lblTypeDesignation);
            this.grpDesignation.Controls.Add(this.cboCategoryDesignation);
            this.grpDesignation.Controls.Add(this.cboAssetGroupDesignation);
            this.grpDesignation.Controls.Add(this.customLabel6);
            this.grpDesignation.Controls.Add(this.lblCategoryDesignation);
            this.grpDesignation.Controls.Add(this.customLabel14);
            this.grpDesignation.Controls.Add(this.lblAssetGroupDesignation);
            this.grpDesignation.Location = new System.Drawing.Point(12, 12);
            this.grpDesignation.Name = "grpDesignation";
            this.grpDesignation.Size = new System.Drawing.Size(339, 180);
            this.grpDesignation.TabIndex = 4;
            this.grpDesignation.TabStop = false;
            // 
            // cboSubassemblyDesignation
            // 
            this.cboSubassemblyDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubassemblyDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboSubassemblyDesignation.FormattingEnabled = true;
            this.cboSubassemblyDesignation.Location = new System.Drawing.Point(118, 113);
            this.cboSubassemblyDesignation.Name = "cboSubassemblyDesignation";
            this.cboSubassemblyDesignation.Size = new System.Drawing.Size(205, 23);
            this.cboSubassemblyDesignation.TabIndex = 11;
            this.cboSubassemblyDesignation.SelectedIndexChanged += new System.EventHandler(this.cboSubassemblyDesignation_SelectedIndexChanged);
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel3.ForeColor = System.Drawing.Color.Red;
            this.customLabel3.Location = new System.Drawing.Point(100, 114);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(15, 20);
            this.customLabel3.TabIndex = 10;
            this.customLabel3.Text = "*";
            // 
            // lblSubassemblyDesignation
            // 
            this.lblSubassemblyDesignation.AutoSize = true;
            this.lblSubassemblyDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSubassemblyDesignation.Location = new System.Drawing.Point(15, 116);
            this.lblSubassemblyDesignation.Name = "lblSubassemblyDesignation";
            this.lblSubassemblyDesignation.Size = new System.Drawing.Size(87, 15);
            this.lblSubassemblyDesignation.TabIndex = 9;
            this.lblSubassemblyDesignation.Text = "Subassembly :";
            // 
            // cboTypeDesignation
            // 
            this.cboTypeDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTypeDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTypeDesignation.FormattingEnabled = true;
            this.cboTypeDesignation.Location = new System.Drawing.Point(118, 83);
            this.cboTypeDesignation.Name = "cboTypeDesignation";
            this.cboTypeDesignation.Size = new System.Drawing.Size(205, 23);
            this.cboTypeDesignation.TabIndex = 8;
            this.cboTypeDesignation.SelectedIndexChanged += new System.EventHandler(this.cboTypeDesignation_SelectedIndexChanged);
            this.cboTypeDesignation.SelectionChangeCommitted += new System.EventHandler(this.cboTypeDesignation_SelectionChangeCommitted);
            // 
            // customLabel26
            // 
            this.customLabel26.AutoSize = true;
            this.customLabel26.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel26.ForeColor = System.Drawing.Color.Red;
            this.customLabel26.Location = new System.Drawing.Point(100, 143);
            this.customLabel26.Name = "customLabel26";
            this.customLabel26.Size = new System.Drawing.Size(15, 20);
            this.customLabel26.TabIndex = 13;
            this.customLabel26.Text = "*";
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDesignation.Location = new System.Drawing.Point(23, 145);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(79, 15);
            this.lblDesignation.TabIndex = 12;
            this.lblDesignation.Text = "Designation :";
            // 
            // txtDesignation
            // 
            this.txtDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDesignation.Location = new System.Drawing.Point(118, 143);
            this.txtDesignation.Margin = new System.Windows.Forms.Padding(0);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(205, 21);
            this.txtDesignation.TabIndex = 14;
            this.txtDesignation.TextChanged += new System.EventHandler(this.txtDesignation_TextChanged);
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel4.ForeColor = System.Drawing.Color.Red;
            this.customLabel4.Location = new System.Drawing.Point(100, 84);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(15, 20);
            this.customLabel4.TabIndex = 7;
            this.customLabel4.Text = "*";
            // 
            // lblTypeDesignation
            // 
            this.lblTypeDesignation.AutoSize = true;
            this.lblTypeDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTypeDesignation.Location = new System.Drawing.Point(63, 86);
            this.lblTypeDesignation.Name = "lblTypeDesignation";
            this.lblTypeDesignation.Size = new System.Drawing.Size(39, 15);
            this.lblTypeDesignation.TabIndex = 6;
            this.lblTypeDesignation.Text = "Type :";
            // 
            // cboCategoryDesignation
            // 
            this.cboCategoryDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoryDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCategoryDesignation.FormattingEnabled = true;
            this.cboCategoryDesignation.Location = new System.Drawing.Point(118, 53);
            this.cboCategoryDesignation.Name = "cboCategoryDesignation";
            this.cboCategoryDesignation.Size = new System.Drawing.Size(205, 23);
            this.cboCategoryDesignation.TabIndex = 5;
            this.cboCategoryDesignation.SelectedIndexChanged += new System.EventHandler(this.cboCategoryDesignation_SelectedIndexChanged);
            this.cboCategoryDesignation.SelectionChangeCommitted += new System.EventHandler(this.cboCategoryDesignation_SelectionChangeCommitted);
            // 
            // cboAssetGroupDesignation
            // 
            this.cboAssetGroupDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssetGroupDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboAssetGroupDesignation.FormattingEnabled = true;
            this.cboAssetGroupDesignation.Location = new System.Drawing.Point(118, 22);
            this.cboAssetGroupDesignation.Name = "cboAssetGroupDesignation";
            this.cboAssetGroupDesignation.Size = new System.Drawing.Size(205, 23);
            this.cboAssetGroupDesignation.TabIndex = 2;
            this.cboAssetGroupDesignation.SelectedIndexChanged += new System.EventHandler(this.cboAssetGroupDesignation_SelectedIndexChanged);
            this.cboAssetGroupDesignation.SelectionChangeCommitted += new System.EventHandler(this.cboAssetGroupDesignation_SelectionChangeCommitted);
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel6.ForeColor = System.Drawing.Color.Red;
            this.customLabel6.Location = new System.Drawing.Point(100, 55);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(15, 20);
            this.customLabel6.TabIndex = 4;
            this.customLabel6.Text = "*";
            // 
            // lblCategoryDesignation
            // 
            this.lblCategoryDesignation.AutoSize = true;
            this.lblCategoryDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategoryDesignation.Location = new System.Drawing.Point(41, 56);
            this.lblCategoryDesignation.Name = "lblCategoryDesignation";
            this.lblCategoryDesignation.Size = new System.Drawing.Size(61, 15);
            this.lblCategoryDesignation.TabIndex = 3;
            this.lblCategoryDesignation.Text = "Category :";
            // 
            // customLabel14
            // 
            this.customLabel14.AutoSize = true;
            this.customLabel14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel14.ForeColor = System.Drawing.Color.Red;
            this.customLabel14.Location = new System.Drawing.Point(100, 24);
            this.customLabel14.Name = "customLabel14";
            this.customLabel14.Size = new System.Drawing.Size(15, 20);
            this.customLabel14.TabIndex = 1;
            this.customLabel14.Text = "*";
            // 
            // lblAssetGroupDesignation
            // 
            this.lblAssetGroupDesignation.AutoSize = true;
            this.lblAssetGroupDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAssetGroupDesignation.Location = new System.Drawing.Point(23, 26);
            this.lblAssetGroupDesignation.Name = "lblAssetGroupDesignation";
            this.lblAssetGroupDesignation.Size = new System.Drawing.Size(79, 15);
            this.lblAssetGroupDesignation.TabIndex = 0;
            this.lblAssetGroupDesignation.Text = "Asset Group :";
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // EquipmentHeadsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(363, 265);
            this.Controls.Add(this.grpDesignation);
            this.Controls.Add(this.grpType);
            this.Controls.Add(this.grpCategory);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpAssetGroup);
            this.Controls.Add(this.grpSubassembly);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EquipmentHeadsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Equipment Heads";
            this.Load += new System.EventHandler(this.EquipmentHeadsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EquipmentHeadsForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpAssetGroup.ResumeLayout(false);
            this.grpAssetGroup.PerformLayout();
            this.grpCategory.ResumeLayout(false);
            this.grpCategory.PerformLayout();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.grpSubassembly.ResumeLayout(false);
            this.grpSubassembly.PerformLayout();
            this.grpDesignation.ResumeLayout(false);
            this.grpDesignation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private System.Windows.Forms.GroupBox grpAssetGroup;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomTextbox txtAssetGroup;
        private CustomControls.CustomLabel lblAssetGroup;
        private System.Windows.Forms.GroupBox grpCategory;
        private CustomControls.CustomComboBox cboAssetGroupCategory;
        private CustomControls.CustomLabel customLabel21;
        private CustomControls.CustomTextbox txtCategory;
        private CustomControls.CustomLabel lblCategory;
        private CustomControls.CustomLabel customLabel19;
        private CustomControls.CustomLabel lblAssetGroupCategory;
        private System.Windows.Forms.GroupBox grpType;
        private CustomControls.CustomLabel customLabel24;
        private CustomControls.CustomLabel lblType;
        private CustomControls.CustomTextbox txtType;
        private CustomControls.CustomComboBox cboCategoryType;
        private CustomControls.CustomComboBox cboAssetGroupType;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel lblCategoryType;
        private CustomControls.CustomLabel customLabel13;
        private CustomControls.CustomLabel lblAssetGroupType;
        private System.Windows.Forms.GroupBox grpDesignation;
        private CustomControls.CustomComboBox cboTypeDesignation;
        private CustomControls.CustomLabel customLabel26;
        private CustomControls.CustomLabel lblDesignation;
        private CustomControls.CustomTextbox txtDesignation;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel lblTypeDesignation;
        private CustomControls.CustomComboBox cboCategoryDesignation;
        private CustomControls.CustomComboBox cboAssetGroupDesignation;
        private CustomControls.CustomLabel customLabel6;
        private CustomControls.CustomLabel lblCategoryDesignation;
        private CustomControls.CustomLabel customLabel14;
        private CustomControls.CustomLabel lblAssetGroupDesignation;
        private System.Windows.Forms.GroupBox grpSubassembly;
        private CustomControls.CustomLabel customLabel15;
        private CustomControls.CustomLabel lblSubassembly;
        private CustomControls.CustomTextbox txtSubassembly;
        private CustomControls.CustomComboBox cboTypeSubassembly;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel lblTypeSubassembly;
        private CustomControls.CustomComboBox cboCategorySubassembly;
        private CustomControls.CustomComboBox cboAssetGroupSubassembly;
        private CustomControls.CustomLabel customLabel9;
        private CustomControls.CustomLabel lblCategorySubassembly;
        private CustomControls.CustomLabel customLabel11;
        private CustomControls.CustomLabel lblAssetGroupSubassembly;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomComboBox cboSubassemblyDesignation;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel lblSubassemblyDesignation;       
    }
}