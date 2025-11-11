namespace TenderCareSystem.Forms
{
    partial class ManifestListForm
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
            this.grpManifestsList = new System.Windows.Forms.GroupBox();
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.lblTotalHBCount = new CustomControls.CustomLabel(this.components);
            this.lblTotalBagsTotal = new CustomControls.CustomLabel(this.components);
            this.lblTotalCartsTotal = new CustomControls.CustomLabel(this.components);
            this.lblTotalNetWtTotal = new CustomControls.CustomLabel(this.components);
            this.lblEmptyCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblLoadedCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblSpaCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblFAndBCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblRoomCartTotal = new CustomControls.CustomLabel(this.components);
            this.lblTotals = new CustomControls.CustomLabel(this.components);
            this.dgvManifestsList = new CustomControls.CustomDataGridView(this.components);
            this.btnRefresh = new CustomControls.CustomButton(this.components);
            this.btnPercentVariance = new CustomControls.CustomButton(this.components);
            this.btnEditDM = new CustomControls.CustomButton(this.components);
            this.btnPrint = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.cboToDateTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboToDateTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.DMRight = new CustomControls.CustomLabel(this.components);
            this.DMLeft = new CustomControls.CustomLabel(this.components);
            this.cboCustomerDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.lblSameAsDateFrom = new CustomControls.CustomLabel(this.components);
            this.chkSameAsDateFrom = new CustomControls.CustomCheckBox(this.components);
            this.txtManifestNumberTo = new CustomControls.CustomTextbox(this.components);
            this.lblManifestNumberTo = new CustomControls.CustomLabel(this.components);
            this.dtpDateTo = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateTo = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.cboDriver = new CustomControls.CustomComboBox(this.components);
            this.lblDriver = new CustomControls.CustomLabel(this.components);
            this.cboWeighMaster = new CustomControls.CustomComboBox(this.components);
            this.lblWeighMaster = new CustomControls.CustomLabel(this.components);
            this.lblManifestNumberFrom = new CustomControls.CustomLabel(this.components);
            this.txtManifestNumberFrom = new CustomControls.CustomTextbox(this.components);
            this.dtpDateFrom = new CustomControls.CustomDateTimePicker(this.components);
            this.lblDateFrom = new CustomControls.CustomLabel(this.components);
            this.grpManifestsList.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.tlpRowLable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManifestsList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpManifestsList
            // 
            this.grpManifestsList.Controls.Add(this.lblTotalHBCount);
            this.grpManifestsList.Controls.Add(this.lblTotalBagsTotal);
            this.grpManifestsList.Controls.Add(this.lblTotalCartsTotal);
            this.grpManifestsList.Controls.Add(this.lblTotalNetWtTotal);
            this.grpManifestsList.Controls.Add(this.lblEmptyCartTotal);
            this.grpManifestsList.Controls.Add(this.lblLoadedCartTotal);
            this.grpManifestsList.Controls.Add(this.lblSpaCartTotal);
            this.grpManifestsList.Controls.Add(this.lblFAndBCartTotal);
            this.grpManifestsList.Controls.Add(this.lblRoomCartTotal);
            this.grpManifestsList.Controls.Add(this.lblTotals);
            this.grpManifestsList.Controls.Add(this.dgvManifestsList);
            this.grpManifestsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpManifestsList.Location = new System.Drawing.Point(18, 166);
            this.grpManifestsList.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpManifestsList.Name = "grpManifestsList";
            this.grpManifestsList.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpManifestsList.Size = new System.Drawing.Size(1707, 551);
            this.grpManifestsList.TabIndex = 1;
            this.grpManifestsList.TabStop = false;
            this.grpManifestsList.Text = "Recent Deliveries";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnRefresh);
            this.grpButtons.Controls.Add(this.btnPercentVariance);
            this.grpButtons.Controls.Add(this.btnEditDM);
            this.grpButtons.Controls.Add(this.btnPrint);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(18, 726);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpButtons.Size = new System.Drawing.Size(1707, 81);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.cboToDateTimeMins);
            this.grpFilter.Controls.Add(this.cboToDateTimeHrs);
            this.grpFilter.Controls.Add(this.cboFromDateTimeMins);
            this.grpFilter.Controls.Add(this.cboFromDateTimeHrs);
            this.grpFilter.Controls.Add(this.DMRight);
            this.grpFilter.Controls.Add(this.DMLeft);
            this.grpFilter.Controls.Add(this.cboCustomerDivision);
            this.grpFilter.Controls.Add(this.lblDivision);
            this.grpFilter.Controls.Add(this.lblSameAsDateFrom);
            this.grpFilter.Controls.Add(this.chkSameAsDateFrom);
            this.grpFilter.Controls.Add(this.txtManifestNumberTo);
            this.grpFilter.Controls.Add(this.lblManifestNumberTo);
            this.grpFilter.Controls.Add(this.dtpDateTo);
            this.grpFilter.Controls.Add(this.lblDateTo);
            this.grpFilter.Controls.Add(this.cboCustomer);
            this.grpFilter.Controls.Add(this.lblCustomer);
            this.grpFilter.Controls.Add(this.cboDriver);
            this.grpFilter.Controls.Add(this.lblDriver);
            this.grpFilter.Controls.Add(this.cboWeighMaster);
            this.grpFilter.Controls.Add(this.lblWeighMaster);
            this.grpFilter.Controls.Add(this.lblManifestNumberFrom);
            this.grpFilter.Controls.Add(this.txtManifestNumberFrom);
            this.grpFilter.Controls.Add(this.dtpDateFrom);
            this.grpFilter.Controls.Add(this.lblDateFrom);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(20, 8);
            this.grpFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpFilter.Size = new System.Drawing.Size(1704, 139);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(1477, 158);
            this.tlpRowLable.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(234, 32);
            this.tlpRowLable.TabIndex = 3;
            this.tlpRowLable.Visible = false;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(10, 0);
            this.lblRowsOutOf.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(220, 32);
            this.lblRowsOutOf.TabIndex = 0;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRowsOutOf.Visible = false;
            // 
            // lblTotalHBCount
            // 
            this.lblTotalHBCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalHBCount.Location = new System.Drawing.Point(1163, 511);
            this.lblTotalHBCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalHBCount.Name = "lblTotalHBCount";
            this.lblTotalHBCount.Size = new System.Drawing.Size(46, 22);
            this.lblTotalHBCount.TabIndex = 10;
            this.lblTotalHBCount.Text = "0";
            this.lblTotalHBCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalBagsTotal
            // 
            this.lblTotalBagsTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBagsTotal.Location = new System.Drawing.Point(966, 511);
            this.lblTotalBagsTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalBagsTotal.Name = "lblTotalBagsTotal";
            this.lblTotalBagsTotal.Size = new System.Drawing.Size(70, 22);
            this.lblTotalBagsTotal.TabIndex = 9;
            this.lblTotalBagsTotal.Text = "0";
            this.lblTotalBagsTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTotalCartsTotal
            // 
            this.lblTotalCartsTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCartsTotal.Location = new System.Drawing.Point(1242, 509);
            this.lblTotalCartsTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCartsTotal.Name = "lblTotalCartsTotal";
            this.lblTotalCartsTotal.Size = new System.Drawing.Size(46, 22);
            this.lblTotalCartsTotal.TabIndex = 7;
            this.lblTotalCartsTotal.Text = "0";
            this.lblTotalCartsTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblTotalCartsTotal.Visible = false;
            // 
            // lblTotalNetWtTotal
            // 
            this.lblTotalNetWtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalNetWtTotal.Location = new System.Drawing.Point(1035, 510);
            this.lblTotalNetWtTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalNetWtTotal.Name = "lblTotalNetWtTotal";
            this.lblTotalNetWtTotal.Size = new System.Drawing.Size(98, 22);
            this.lblTotalNetWtTotal.TabIndex = 8;
            this.lblTotalNetWtTotal.Text = "0";
            this.lblTotalNetWtTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmptyCartTotal
            // 
            this.lblEmptyCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmptyCartTotal.Location = new System.Drawing.Point(856, 509);
            this.lblEmptyCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmptyCartTotal.Name = "lblEmptyCartTotal";
            this.lblEmptyCartTotal.Size = new System.Drawing.Size(73, 22);
            this.lblEmptyCartTotal.TabIndex = 6;
            this.lblEmptyCartTotal.Text = "0";
            this.lblEmptyCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblLoadedCartTotal
            // 
            this.lblLoadedCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoadedCartTotal.Location = new System.Drawing.Point(820, 509);
            this.lblLoadedCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoadedCartTotal.Name = "lblLoadedCartTotal";
            this.lblLoadedCartTotal.Size = new System.Drawing.Size(87, 22);
            this.lblLoadedCartTotal.TabIndex = 5;
            this.lblLoadedCartTotal.Text = "0";
            this.lblLoadedCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblLoadedCartTotal.UseWaitCursor = true;
            this.lblLoadedCartTotal.Visible = false;
            // 
            // lblSpaCartTotal
            // 
            this.lblSpaCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpaCartTotal.Location = new System.Drawing.Point(777, 509);
            this.lblSpaCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSpaCartTotal.Name = "lblSpaCartTotal";
            this.lblSpaCartTotal.Size = new System.Drawing.Size(68, 22);
            this.lblSpaCartTotal.TabIndex = 4;
            this.lblSpaCartTotal.Text = "0";
            this.lblSpaCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblFAndBCartTotal
            // 
            this.lblFAndBCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFAndBCartTotal.Location = new System.Drawing.Point(699, 509);
            this.lblFAndBCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFAndBCartTotal.Name = "lblFAndBCartTotal";
            this.lblFAndBCartTotal.Size = new System.Drawing.Size(68, 22);
            this.lblFAndBCartTotal.TabIndex = 3;
            this.lblFAndBCartTotal.Text = "0";
            this.lblFAndBCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblRoomCartTotal
            // 
            this.lblRoomCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomCartTotal.Location = new System.Drawing.Point(575, 509);
            this.lblRoomCartTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRoomCartTotal.Name = "lblRoomCartTotal";
            this.lblRoomCartTotal.Size = new System.Drawing.Size(112, 22);
            this.lblRoomCartTotal.TabIndex = 2;
            this.lblRoomCartTotal.Text = "0";
            this.lblRoomCartTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTotals
            // 
            this.lblTotals.AutoSize = true;
            this.lblTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotals.Location = new System.Drawing.Point(449, 509);
            this.lblTotals.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotals.Name = "lblTotals";
            this.lblTotals.Size = new System.Drawing.Size(91, 22);
            this.lblTotals.TabIndex = 1;
            this.lblTotals.Text = "Totals ->";
            // 
            // dgvManifestsList
            // 
            this.dgvManifestsList.AllowUserToAddRows = false;
            this.dgvManifestsList.AllowUserToDeleteRows = false;
            this.dgvManifestsList.AllowUserToResizeRows = false;
            this.dgvManifestsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvManifestsList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvManifestsList.Location = new System.Drawing.Point(21, 29);
            this.dgvManifestsList.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvManifestsList.MultiSelect = false;
            this.dgvManifestsList.Name = "dgvManifestsList";
            this.dgvManifestsList.ReadOnly = true;
            this.dgvManifestsList.RowHeadersVisible = false;
            this.dgvManifestsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvManifestsList.Size = new System.Drawing.Size(1671, 459);
            this.dgvManifestsList.TabIndex = 0;
            this.dgvManifestsList.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvManifestsList_CellMouseClick);
            this.dgvManifestsList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvManifestsList_CellMouseDoubleClick);
            this.dgvManifestsList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvManifestsList_KeyDown);
            this.dgvManifestsList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvManifestsList_KeyPress);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnRefresh.Location = new System.Drawing.Point(955, 28);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(156, 35);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "&Refresh DM List";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnPercentVariance
            // 
            this.btnPercentVariance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPercentVariance.Location = new System.Drawing.Point(413, 28);
            this.btnPercentVariance.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPercentVariance.Name = "btnPercentVariance";
            this.btnPercentVariance.Size = new System.Drawing.Size(158, 35);
            this.btnPercentVariance.TabIndex = 5;
            this.btnPercentVariance.Text = "% V&ariance";
            this.btnPercentVariance.Click += new System.EventHandler(this.btnPercentVariance_Click);
            // 
            // btnEditDM
            // 
            this.btnEditDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditDM.Location = new System.Drawing.Point(1120, 28);
            this.btnEditDM.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEditDM.Name = "btnEditDM";
            this.btnEditDM.Size = new System.Drawing.Size(112, 35);
            this.btnEditDM.TabIndex = 4;
            this.btnEditDM.Text = "&Edit DM";
            this.btnEditDM.Visible = false;
            this.btnEditDM.Click += new System.EventHandler(this.btnEditDM_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPrint.Location = new System.Drawing.Point(955, 28);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(112, 35);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Text = "&Print";
            this.btnPrint.Visible = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(831, 28);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(112, 35);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(706, 29);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(112, 35);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(582, 28);
            this.btnView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(112, 35);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View DM";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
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
            this.cboToDateTimeMins.Location = new System.Drawing.Point(705, 40);
            this.cboToDateTimeMins.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboToDateTimeMins.Name = "cboToDateTimeMins";
            this.cboToDateTimeMins.Size = new System.Drawing.Size(62, 30);
            this.cboToDateTimeMins.TabIndex = 36;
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
            this.cboToDateTimeHrs.Location = new System.Drawing.Point(632, 40);
            this.cboToDateTimeHrs.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboToDateTimeHrs.Name = "cboToDateTimeHrs";
            this.cboToDateTimeHrs.Size = new System.Drawing.Size(62, 30);
            this.cboToDateTimeHrs.TabIndex = 35;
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
            this.cboFromDateTimeMins.Location = new System.Drawing.Point(344, 40);
            this.cboFromDateTimeMins.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboFromDateTimeMins.Name = "cboFromDateTimeMins";
            this.cboFromDateTimeMins.Size = new System.Drawing.Size(62, 30);
            this.cboFromDateTimeMins.TabIndex = 34;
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
            this.cboFromDateTimeHrs.Location = new System.Drawing.Point(273, 40);
            this.cboFromDateTimeHrs.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboFromDateTimeHrs.Name = "cboFromDateTimeHrs";
            this.cboFromDateTimeHrs.Size = new System.Drawing.Size(62, 30);
            this.cboFromDateTimeHrs.TabIndex = 33;
            // 
            // DMRight
            // 
            this.DMRight.AutoSize = true;
            this.DMRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.DMRight.Location = new System.Drawing.Point(1497, 40);
            this.DMRight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.DMRight.Name = "DMRight";
            this.DMRight.Size = new System.Drawing.Size(43, 22);
            this.DMRight.TabIndex = 19;
            this.DMRight.Text = "DM-";
            // 
            // DMLeft
            // 
            this.DMLeft.AutoSize = true;
            this.DMLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.DMLeft.Location = new System.Drawing.Point(1239, 40);
            this.DMLeft.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.DMLeft.Name = "DMLeft";
            this.DMLeft.Size = new System.Drawing.Size(43, 22);
            this.DMLeft.TabIndex = 18;
            this.DMLeft.Text = "DM-";
            // 
            // cboCustomerDivision
            // 
            this.cboCustomerDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomerDivision.FormattingEnabled = true;
            this.cboCustomerDivision.Location = new System.Drawing.Point(674, 82);
            this.cboCustomerDivision.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboCustomerDivision.Name = "cboCustomerDivision";
            this.cboCustomerDivision.Size = new System.Drawing.Size(239, 30);
            this.cboCustomerDivision.TabIndex = 13;
            this.cboCustomerDivision.SelectionChangeCommitted += new System.EventHandler(this.cboCustomerDivision_SelectionChangeCommitted);
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(552, 88);
            this.lblDivision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(116, 22);
            this.lblDivision.TabIndex = 12;
            this.lblDivision.Text = "Cost Center :";
            // 
            // lblSameAsDateFrom
            // 
            this.lblSameAsDateFrom.AutoSize = true;
            this.lblSameAsDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSameAsDateFrom.Location = new System.Drawing.Point(790, 40);
            this.lblSameAsDateFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSameAsDateFrom.Name = "lblSameAsDateFrom";
            this.lblSameAsDateFrom.Size = new System.Drawing.Size(126, 22);
            this.lblSameAsDateFrom.TabIndex = 3;
            this.lblSameAsDateFrom.Text = "Same as From";
            // 
            // chkSameAsDateFrom
            // 
            this.chkSameAsDateFrom.AutoSize = true;
            this.chkSameAsDateFrom.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkSameAsDateFrom.Checked = true;
            this.chkSameAsDateFrom.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSameAsDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkSameAsDateFrom.Location = new System.Drawing.Point(917, 41);
            this.chkSameAsDateFrom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkSameAsDateFrom.Name = "chkSameAsDateFrom";
            this.chkSameAsDateFrom.Size = new System.Drawing.Size(22, 21);
            this.chkSameAsDateFrom.TabIndex = 4;
            this.chkSameAsDateFrom.UseVisualStyleBackColor = true;
            this.chkSameAsDateFrom.CheckedChanged += new System.EventHandler(this.chkSameAsDateFrom_CheckedChanged);
            // 
            // txtManifestNumberTo
            // 
            this.txtManifestNumberTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtManifestNumberTo.Location = new System.Drawing.Point(1548, 40);
            this.txtManifestNumberTo.Margin = new System.Windows.Forms.Padding(0);
            this.txtManifestNumberTo.Name = "txtManifestNumberTo";
            this.txtManifestNumberTo.Size = new System.Drawing.Size(136, 28);
            this.txtManifestNumberTo.TabIndex = 9;
            this.txtManifestNumberTo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtManifestNumberTo_KeyPress);
            // 
            // lblManifestNumberTo
            // 
            this.lblManifestNumberTo.AutoSize = true;
            this.lblManifestNumberTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifestNumberTo.Location = new System.Drawing.Point(1457, 40);
            this.lblManifestNumberTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManifestNumberTo.Name = "lblManifestNumberTo";
            this.lblManifestNumberTo.Size = new System.Drawing.Size(42, 22);
            this.lblManifestNumberTo.TabIndex = 8;
            this.lblManifestNumberTo.Text = "To :";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "MM/dd/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(489, 40);
            this.dtpDateTo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(136, 28);
            this.dtpDateTo.TabIndex = 5;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            this.dtpDateTo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dtpDateTo_KeyPress);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateTo.Location = new System.Drawing.Point(441, 40);
            this.lblDateTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(42, 22);
            this.lblDateTo.TabIndex = 2;
            this.lblDateTo.Text = "To :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(130, 82);
            this.cboCustomer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(340, 30);
            this.cboCustomer.TabIndex = 11;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(22, 88);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(97, 22);
            this.lblCustomer.TabIndex = 10;
            this.lblCustomer.Text = "Customer :";
            // 
            // cboDriver
            // 
            this.cboDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDriver.FormattingEnabled = true;
            this.cboDriver.Location = new System.Drawing.Point(1434, 82);
            this.cboDriver.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new System.Drawing.Size(255, 30);
            this.cboDriver.TabIndex = 17;
            this.cboDriver.SelectionChangeCommitted += new System.EventHandler(this.cboDriver_SelectionChangeCommitted);
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(1359, 88);
            this.lblDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(68, 22);
            this.lblDriver.TabIndex = 16;
            this.lblDriver.Text = "Driver :";
            // 
            // cboWeighMaster
            // 
            this.cboWeighMaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWeighMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboWeighMaster.FormattingEnabled = true;
            this.cboWeighMaster.Location = new System.Drawing.Point(1083, 82);
            this.cboWeighMaster.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboWeighMaster.Name = "cboWeighMaster";
            this.cboWeighMaster.Size = new System.Drawing.Size(239, 30);
            this.cboWeighMaster.TabIndex = 15;
            this.cboWeighMaster.SelectionChangeCommitted += new System.EventHandler(this.cboWeighMaster_SelectionChangeCommitted);
            // 
            // lblWeighMaster
            // 
            this.lblWeighMaster.AutoSize = true;
            this.lblWeighMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeighMaster.Location = new System.Drawing.Point(946, 88);
            this.lblWeighMaster.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWeighMaster.Name = "lblWeighMaster";
            this.lblWeighMaster.Size = new System.Drawing.Size(125, 22);
            this.lblWeighMaster.TabIndex = 14;
            this.lblWeighMaster.Text = "Weighmaster :";
            // 
            // lblManifestNumberFrom
            // 
            this.lblManifestNumberFrom.AutoSize = true;
            this.lblManifestNumberFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifestNumberFrom.Location = new System.Drawing.Point(1072, 40);
            this.lblManifestNumberFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManifestNumberFrom.Name = "lblManifestNumberFrom";
            this.lblManifestNumberFrom.Size = new System.Drawing.Size(167, 22);
            this.lblManifestNumberFrom.TabIndex = 6;
            this.lblManifestNumberFrom.Text = "Delivery Manifest# :";
            // 
            // txtManifestNumberFrom
            // 
            this.txtManifestNumberFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtManifestNumberFrom.Location = new System.Drawing.Point(1287, 40);
            this.txtManifestNumberFrom.Margin = new System.Windows.Forms.Padding(0);
            this.txtManifestNumberFrom.Name = "txtManifestNumberFrom";
            this.txtManifestNumberFrom.Size = new System.Drawing.Size(136, 28);
            this.txtManifestNumberFrom.TabIndex = 7;
            this.txtManifestNumberFrom.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtManifestNumberFrom_KeyPress);
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "MM/dd/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(130, 40);
            this.dtpDateFrom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(136, 28);
            this.dtpDateFrom.TabIndex = 1;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            this.dtpDateFrom.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dtpDateFrom_KeyPress);
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDateFrom.Location = new System.Drawing.Point(15, 40);
            this.lblDateFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(104, 22);
            this.lblDateFrom.TabIndex = 0;
            this.lblDateFrom.Text = "Date From :";
            // 
            // ManifestListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1737, 826);
            this.Controls.Add(this.tlpRowLable);
            this.Controls.Add(this.grpManifestsList);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ManifestListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Delivery Manifests - Recent Deliveries";
            this.Load += new System.EventHandler(this.ManifestListForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ManifestListForm_KeyDown);
            this.grpManifestsList.ResumeLayout(false);
            this.grpManifestsList.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManifestsList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomLabel lblDateTo;
        private System.Windows.Forms.GroupBox grpManifestsList;
        private CustomControls.CustomDataGridView dgvManifestsList;
        private CustomControls.CustomDateTimePicker dtpDateTo;
        private CustomControls.CustomButton btnPrint;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnView;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomComboBox cboDriver;
        private CustomControls.CustomLabel lblDriver;
        private CustomControls.CustomComboBox cboWeighMaster;
        private CustomControls.CustomLabel lblWeighMaster;
        private CustomControls.CustomDateTimePicker dtpDateFrom;
        private CustomControls.CustomLabel lblDateFrom;
        private CustomControls.CustomTextbox txtManifestNumberTo;
        private CustomControls.CustomLabel lblManifestNumberTo;
        private CustomControls.CustomLabel lblManifestNumberFrom;
        private CustomControls.CustomTextbox txtManifestNumberFrom;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomLabel lblRowsOutOf;
        private CustomControls.CustomLabel lblTotalNetWtTotal;
        private CustomControls.CustomLabel lblEmptyCartTotal;
        private CustomControls.CustomLabel lblLoadedCartTotal;
        private CustomControls.CustomLabel lblSpaCartTotal;
        private CustomControls.CustomLabel lblFAndBCartTotal;
        private CustomControls.CustomLabel lblRoomCartTotal;
        private CustomControls.CustomLabel lblTotals;
        private CustomControls.CustomLabel lblTotalCartsTotal;
        private CustomControls.CustomLabel lblSameAsDateFrom;
        private CustomControls.CustomCheckBox chkSameAsDateFrom;
        private CustomControls.CustomButton btnEditDM;
        private CustomControls.CustomComboBox cboCustomerDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomButton btnPercentVariance;
        private CustomControls.CustomButton btnRefresh;
        private CustomControls.CustomLabel DMRight;
        private CustomControls.CustomLabel DMLeft;
        private CustomControls.CustomComboBox cboFromDateTimeMins;
        private CustomControls.CustomComboBox cboFromDateTimeHrs;
        private CustomControls.CustomComboBox cboToDateTimeMins;
        private CustomControls.CustomComboBox cboToDateTimeHrs;
        private CustomControls.CustomLabel lblTotalBagsTotal;
        private CustomControls.CustomLabel lblTotalHBCount;
    }
}