namespace TenderCareSystem.Forms
{
    partial class IncomingSoilListForm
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
            this.grpISList = new System.Windows.Forms.GroupBox();
            this.lblSpaCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblFAndBCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblRoomCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblTotalNetWtTotal = new CustomControls.CustomLabel(this.components);
            this.lblTotalCartsTotal = new CustomControls.CustomLabel(this.components);
            this.lblEmptyCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblLoadedCarts = new CustomControls.CustomLabel(this.components);
            this.lblTotals = new CustomControls.CustomLabel(this.components);
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.dgvISList = new CustomControls.CustomDataGridView(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnAdditionalCarts = new CustomControls.CustomButton(this.components);
            this.btnBackgroundWorker = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.customCheckBox1 = new CustomControls.CustomCheckBox(this.components);
            this.cboToDateTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboToDateTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboCustomerDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.lblSameAsDateFrom = new CustomControls.CustomLabel(this.components);
            this.chkSameAsDateFrom = new CustomControls.CustomCheckBox(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.cboDriver = new CustomControls.CustomComboBox(this.components);
            this.lblDriver = new CustomControls.CustomLabel(this.components);
            this.cboWeighMaster = new CustomControls.CustomComboBox(this.components);
            this.lblWeighMaster = new CustomControls.CustomLabel(this.components);
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.lblTotalHBCount = new CustomControls.CustomLabel(this.components);
            this.grpISList.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvISList)).BeginInit();
            this.grpButtons.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpISList
            // 
            this.grpISList.Controls.Add(this.lblTotalHBCount);
            this.grpISList.Controls.Add(this.lblSpaCartTotal);
            this.grpISList.Controls.Add(this.lblFAndBCartTotal);
            this.grpISList.Controls.Add(this.lblRoomCartTotal);
            this.grpISList.Controls.Add(this.lblTotalNetWtTotal);
            this.grpISList.Controls.Add(this.lblTotalCartsTotal);
            this.grpISList.Controls.Add(this.lblEmptyCartTotal);
            this.grpISList.Controls.Add(this.lblLoadedCarts);
            this.grpISList.Controls.Add(this.lblTotals);
            this.grpISList.Controls.Add(this.tlpRowLable);
            this.grpISList.Controls.Add(this.dgvISList);
            this.grpISList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpISList.Location = new System.Drawing.Point(16, 119);
            this.grpISList.Margin = new System.Windows.Forms.Padding(4);
            this.grpISList.Name = "grpISList";
            this.grpISList.Padding = new System.Windows.Forms.Padding(4);
            this.grpISList.Size = new System.Drawing.Size(1261, 417);
            this.grpISList.TabIndex = 3;
            this.grpISList.TabStop = false;
            this.grpISList.Text = "Recent Soil Receiving Pick-ups";
            // 
            // lblSpaCartTotal
            // 
            this.lblSpaCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpaCartTotal.Location = new System.Drawing.Point(558, 385);
            this.lblSpaCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSpaCartTotal.Name = "lblSpaCartTotal";
            this.lblSpaCartTotal.Size = new System.Drawing.Size(60, 18);
            this.lblSpaCartTotal.TabIndex = 26;
            this.lblSpaCartTotal.Text = "0";
            this.lblSpaCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblFAndBCartTotal
            // 
            this.lblFAndBCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFAndBCartTotal.Location = new System.Drawing.Point(514, 385);
            this.lblFAndBCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFAndBCartTotal.Name = "lblFAndBCartTotal";
            this.lblFAndBCartTotal.Size = new System.Drawing.Size(41, 18);
            this.lblFAndBCartTotal.TabIndex = 25;
            this.lblFAndBCartTotal.Text = "0";
            this.lblFAndBCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblRoomCartTotal
            // 
            this.lblRoomCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomCartTotal.Location = new System.Drawing.Point(436, 385);
            this.lblRoomCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRoomCartTotal.Name = "lblRoomCartTotal";
            this.lblRoomCartTotal.Size = new System.Drawing.Size(63, 18);
            this.lblRoomCartTotal.TabIndex = 24;
            this.lblRoomCartTotal.Text = "0";
            this.lblRoomCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTotalNetWtTotal
            // 
            this.lblTotalNetWtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalNetWtTotal.Location = new System.Drawing.Point(747, 385);
            this.lblTotalNetWtTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalNetWtTotal.Name = "lblTotalNetWtTotal";
            this.lblTotalNetWtTotal.Size = new System.Drawing.Size(97, 18);
            this.lblTotalNetWtTotal.TabIndex = 23;
            this.lblTotalNetWtTotal.Text = "0";
            this.lblTotalNetWtTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTotalCartsTotal
            // 
            this.lblTotalCartsTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCartsTotal.Location = new System.Drawing.Point(695, 385);
            this.lblTotalCartsTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCartsTotal.Name = "lblTotalCartsTotal";
            this.lblTotalCartsTotal.Size = new System.Drawing.Size(55, 18);
            this.lblTotalCartsTotal.TabIndex = 22;
            this.lblTotalCartsTotal.Text = "0";
            this.lblTotalCartsTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblEmptyCartTotal
            // 
            this.lblEmptyCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmptyCartTotal.Location = new System.Drawing.Point(639, 385);
            this.lblEmptyCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmptyCartTotal.Name = "lblEmptyCartTotal";
            this.lblEmptyCartTotal.Size = new System.Drawing.Size(43, 18);
            this.lblEmptyCartTotal.TabIndex = 21;
            this.lblEmptyCartTotal.Text = "0";
            this.lblEmptyCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblLoadedCarts
            // 
            this.lblLoadedCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoadedCarts.Location = new System.Drawing.Point(1176, 388);
            this.lblLoadedCarts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoadedCarts.Name = "lblLoadedCarts";
            this.lblLoadedCarts.Size = new System.Drawing.Size(60, 18);
            this.lblLoadedCarts.TabIndex = 20;
            this.lblLoadedCarts.Text = "0";
            this.lblLoadedCarts.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblLoadedCarts.Visible = false;
            // 
            // lblTotals
            // 
            this.lblTotals.AutoSize = true;
            this.lblTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotals.Location = new System.Drawing.Point(356, 385);
            this.lblTotals.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotals.Name = "lblTotals";
            this.lblTotals.Size = new System.Drawing.Size(73, 17);
            this.lblTotals.TabIndex = 19;
            this.lblTotals.Text = "Totals ->";
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(984, -4);
            this.tlpRowLable.Margin = new System.Windows.Forms.Padding(4);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(252, 26);
            this.tlpRowLable.TabIndex = 6;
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
            // dgvISList
            // 
            this.dgvISList.AllowUserToAddRows = false;
            this.dgvISList.AllowUserToDeleteRows = false;
            this.dgvISList.AllowUserToResizeRows = false;
            this.dgvISList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvISList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvISList.Location = new System.Drawing.Point(20, 23);
            this.dgvISList.Margin = new System.Windows.Forms.Padding(4);
            this.dgvISList.MultiSelect = false;
            this.dgvISList.Name = "dgvISList";
            this.dgvISList.ReadOnly = true;
            this.dgvISList.RowHeadersVisible = false;
            this.dgvISList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvISList.Size = new System.Drawing.Size(1217, 347);
            this.dgvISList.TabIndex = 0;
            this.dgvISList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvISList_CellDoubleClick);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnAdditionalCarts);
            this.grpButtons.Controls.Add(this.btnBackgroundWorker);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Location = new System.Drawing.Point(16, 544);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(1261, 65);
            this.grpButtons.TabIndex = 4;
            this.grpButtons.TabStop = false;
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(663, 22);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 28);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnAdditionalCarts
            // 
            this.btnAdditionalCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAdditionalCarts.Location = new System.Drawing.Point(392, 22);
            this.btnAdditionalCarts.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdditionalCarts.Name = "btnAdditionalCarts";
            this.btnAdditionalCarts.Size = new System.Drawing.Size(155, 28);
            this.btnAdditionalCarts.TabIndex = 5;
            this.btnAdditionalCarts.Text = "&Additional Carts";
            this.btnAdditionalCarts.Click += new System.EventHandler(this.btnAdditionalCarts_Click);
            // 
            // btnBackgroundWorker
            // 
            this.btnBackgroundWorker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnBackgroundWorker.Location = new System.Drawing.Point(771, 22);
            this.btnBackgroundWorker.Margin = new System.Windows.Forms.Padding(4);
            this.btnBackgroundWorker.Name = "btnBackgroundWorker";
            this.btnBackgroundWorker.Size = new System.Drawing.Size(100, 28);
            this.btnBackgroundWorker.TabIndex = 4;
            this.btnBackgroundWorker.Text = "&Create";
            this.btnBackgroundWorker.Click += new System.EventHandler(this.customButton1_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(555, 22);
            this.btnView.Margin = new System.Windows.Forms.Padding(4);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(100, 28);
            this.btnView.TabIndex = 2;
            this.btnView.Text = "&View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(879, 22);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Close";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(20, 22);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 28);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "Create";
            this.btnCreate.Visible = false;
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.customCheckBox1);
            this.grpFilter.Controls.Add(this.cboToDateTimeMins);
            this.grpFilter.Controls.Add(this.cboToDateTimeHrs);
            this.grpFilter.Controls.Add(this.cboFromDateTimeMins);
            this.grpFilter.Controls.Add(this.cboFromDateTimeHrs);
            this.grpFilter.Controls.Add(this.cboCustomerDivision);
            this.grpFilter.Controls.Add(this.lblDivision);
            this.grpFilter.Controls.Add(this.lblSameAsDateFrom);
            this.grpFilter.Controls.Add(this.chkSameAsDateFrom);
            this.grpFilter.Controls.Add(this.cboCustomer);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.cboDriver);
            this.grpFilter.Controls.Add(this.lblDriver);
            this.grpFilter.Controls.Add(this.cboWeighMaster);
            this.grpFilter.Controls.Add(this.lblWeighMaster);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(16, 7);
            this.grpFilter.Margin = new System.Windows.Forms.Padding(4);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Padding = new System.Windows.Forms.Padding(4);
            this.grpFilter.Size = new System.Drawing.Size(1261, 101);
            this.grpFilter.TabIndex = 5;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter - By";
            // 
            // customCheckBox1
            // 
            this.customCheckBox1.AutoSize = true;
            this.customCheckBox1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.customCheckBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customCheckBox1.Location = new System.Drawing.Point(878, 65);
            this.customCheckBox1.Margin = new System.Windows.Forms.Padding(4);
            this.customCheckBox1.Name = "customCheckBox1";
            this.customCheckBox1.Size = new System.Drawing.Size(18, 17);
            this.customCheckBox1.TabIndex = 39;
            this.customCheckBox1.UseVisualStyleBackColor = true;
            // 
            // cboToDateTimeMins
            // 
            this.cboToDateTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToDateTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboToDateTimeMins.FormattingEnabled = true;
            this.cboToDateTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboToDateTimeMins.Location = new System.Drawing.Point(608, 25);
            this.cboToDateTimeMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboToDateTimeMins.Name = "cboToDateTimeMins";
            this.cboToDateTimeMins.Size = new System.Drawing.Size(56, 26);
            this.cboToDateTimeMins.TabIndex = 38;
            // 
            // cboToDateTimeHrs
            // 
            this.cboToDateTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToDateTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboToDateTimeHrs.FormattingEnabled = true;
            this.cboToDateTimeHrs.Items.AddRange(new object[] {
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
            this.cboToDateTimeHrs.Location = new System.Drawing.Point(543, 25);
            this.cboToDateTimeHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboToDateTimeHrs.Name = "cboToDateTimeHrs";
            this.cboToDateTimeHrs.Size = new System.Drawing.Size(56, 26);
            this.cboToDateTimeHrs.TabIndex = 37;
            // 
            // cboFromDateTimeMins
            // 
            this.cboFromDateTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromDateTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromDateTimeMins.FormattingEnabled = true;
            this.cboFromDateTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboFromDateTimeMins.Location = new System.Drawing.Point(287, 25);
            this.cboFromDateTimeMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboFromDateTimeMins.Name = "cboFromDateTimeMins";
            this.cboFromDateTimeMins.Size = new System.Drawing.Size(56, 26);
            this.cboFromDateTimeMins.TabIndex = 36;
            // 
            // cboFromDateTimeHrs
            // 
            this.cboFromDateTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromDateTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromDateTimeHrs.FormattingEnabled = true;
            this.cboFromDateTimeHrs.Items.AddRange(new object[] {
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
            this.cboFromDateTimeHrs.Location = new System.Drawing.Point(224, 25);
            this.cboFromDateTimeHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboFromDateTimeHrs.Name = "cboFromDateTimeHrs";
            this.cboFromDateTimeHrs.Size = new System.Drawing.Size(56, 26);
            this.cboFromDateTimeHrs.TabIndex = 35;
            // 
            // cboCustomerDivision
            // 
            this.cboCustomerDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerDivision.FormattingEnabled = true;
            this.cboCustomerDivision.Location = new System.Drawing.Point(984, 25);
            this.cboCustomerDivision.Margin = new System.Windows.Forms.Padding(4);
            this.cboCustomerDivision.Name = "cboCustomerDivision";
            this.cboCustomerDivision.Size = new System.Drawing.Size(271, 26);
            this.cboCustomerDivision.TabIndex = 23;
            this.cboCustomerDivision.SelectionChangeCommitted += new System.EventHandler(this.cboCustomerDivision_SelectionChangeCommitted);
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(884, 25);
            this.lblDivision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(96, 18);
            this.lblDivision.TabIndex = 22;
            this.lblDivision.Text = "Cost Center :";
            // 
            // lblSameAsDateFrom
            // 
            this.lblSameAsDateFrom.AutoSize = true;
            this.lblSameAsDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSameAsDateFrom.Location = new System.Drawing.Point(674, 25);
            this.lblSameAsDateFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSameAsDateFrom.Name = "lblSameAsDateFrom";
            this.lblSameAsDateFrom.Size = new System.Drawing.Size(142, 18);
            this.lblSameAsDateFrom.TabIndex = 20;
            this.lblSameAsDateFrom.Text = "Same as Date From";
            // 
            // chkSameAsDateFrom
            // 
            this.chkSameAsDateFrom.AutoSize = true;
            this.chkSameAsDateFrom.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkSameAsDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkSameAsDateFrom.Location = new System.Drawing.Point(830, 27);
            this.chkSameAsDateFrom.Margin = new System.Windows.Forms.Padding(4);
            this.chkSameAsDateFrom.Name = "chkSameAsDateFrom";
            this.chkSameAsDateFrom.Size = new System.Drawing.Size(18, 17);
            this.chkSameAsDateFrom.TabIndex = 21;
            this.chkSameAsDateFrom.UseVisualStyleBackColor = true;
            this.chkSameAsDateFrom.CheckedChanged += new System.EventHandler(this.chkSameAsDateFrom_CheckedChanged);
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(99, 60);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(299, 26);
            this.cboCustomer.TabIndex = 15;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(4, 63);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(82, 18);
            this.lblCustomer.TabIndex = 14;
            this.lblCustomer.Text = "Customer :";
            // 
            // cboDriver
            // 
            this.cboDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDriver.FormattingEnabled = true;
            this.cboDriver.Location = new System.Drawing.Point(984, 60);
            this.cboDriver.Margin = new System.Windows.Forms.Padding(4);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new System.Drawing.Size(268, 26);
            this.cboDriver.TabIndex = 19;
            this.cboDriver.SelectionChangeCommitted += new System.EventHandler(this.cboDriver_SelectionChangeCommitted);
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(925, 63);
            this.lblDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(55, 18);
            this.lblDriver.TabIndex = 18;
            this.lblDriver.Text = "Driver :";
            // 
            // cboWeighMaster
            // 
            this.cboWeighMaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWeighMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboWeighMaster.FormattingEnabled = true;
            this.cboWeighMaster.Location = new System.Drawing.Point(549, 60);
            this.cboWeighMaster.Margin = new System.Windows.Forms.Padding(4);
            this.cboWeighMaster.Name = "cboWeighMaster";
            this.cboWeighMaster.Size = new System.Drawing.Size(299, 26);
            this.cboWeighMaster.TabIndex = 17;
            this.cboWeighMaster.SelectionChangeCommitted += new System.EventHandler(this.cboWeighMaster_SelectionChangeCommitted);
            // 
            // lblWeighMaster
            // 
            this.lblWeighMaster.AutoSize = true;
            this.lblWeighMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeighMaster.Location = new System.Drawing.Point(432, 63);
            this.lblWeighMaster.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWeighMaster.Name = "lblWeighMaster";
            this.lblWeighMaster.Size = new System.Drawing.Size(104, 18);
            this.lblWeighMaster.TabIndex = 16;
            this.lblWeighMaster.Text = "Weighmaster :";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(414, 25);
            this.dtpDateTo.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(121, 24);
            this.dtpDateTo.TabIndex = 7;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(377, 25);
            this.lblDateTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(34, 18);
            this.lblDateTo.TabIndex = 6;
            this.lblDateTo.Text = "To :";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(96, 25);
            this.dtpDateFrom.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(121, 24);
            this.dtpDateFrom.TabIndex = 5;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(4, 25);
            this.lblDateFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(87, 18);
            this.lblDateFrom.TabIndex = 4;
            this.lblDateFrom.Text = "Date From :";
            // 
            // lblTotalHBCount
            // 
            this.lblTotalHBCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalHBCount.Location = new System.Drawing.Point(862, 384);
            this.lblTotalHBCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalHBCount.Name = "lblTotalHBCount";
            this.lblTotalHBCount.Size = new System.Drawing.Size(44, 18);
            this.lblTotalHBCount.TabIndex = 27;
            this.lblTotalHBCount.Text = "0";
            this.lblTotalHBCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // IncomingSoilListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1293, 624);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpISList);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IncomingSoilListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Program - Recent Delivery Manifests";
            this.Load += new System.EventHandler(this.IncomingSoilListForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.IncomingSoilListForm_KeyDown);
            this.grpISList.ResumeLayout(false);
            this.grpISList.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvISList)).EndInit();
            this.grpButtons.ResumeLayout(false);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpISList;
        private CustomControls.CustomDataGridView dgvISList;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnCreate;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomLabel lblDateTo;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomLabel lblDateFrom;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private CustomControls.CustomButton btnView;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomComboBox cboDriver;
        private CustomControls.CustomLabel lblDriver;
        private CustomControls.CustomComboBox cboWeighMaster;
        private CustomControls.CustomLabel lblWeighMaster;
        private CustomControls.CustomLabel lblTotalNetWtTotal;
        private CustomControls.CustomLabel lblTotalCartsTotal;
        private CustomControls.CustomLabel lblEmptyCartTotal;
        private CustomControls.CustomLabel lblLoadedCarts;
        private CustomControls.CustomLabel lblTotals;
        private CustomControls.CustomLabel lblSpaCartTotal;
        private CustomControls.CustomLabel lblFAndBCartTotal;
        private CustomControls.CustomLabel lblRoomCartTotal;
        private CustomControls.CustomButton btnBackgroundWorker;
        private CustomControls.CustomLabel lblSameAsDateFrom;
        private CustomControls.CustomCheckBox chkSameAsDateFrom;
        private CustomControls.CustomButton btnAdditionalCarts;
        private CustomControls.CustomComboBox cboCustomerDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomComboBox cboFromDateTimeMins;
        private CustomControls.CustomComboBox cboFromDateTimeHrs;
        private CustomControls.CustomComboBox cboToDateTimeMins;
        private CustomControls.CustomComboBox cboToDateTimeHrs;
        private CustomControls.CustomCheckBox customCheckBox1;
        private CustomControls.CustomLabel lblTotalHBCount;
    }
}