namespace TenderCareSystem.Forms
{
    partial class LinenItemPercentVarianceTestEnabledForm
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
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.grpUsersList = new System.Windows.Forms.GroupBox();
            this.lblCurrentDMTotal = new CustomControls.CustomLabel(this.components);
            this.lblBasePercentVarianceTotal = new CustomControls.CustomLabel(this.components);
            this.lblTotals = new CustomControls.CustomLabel(this.components);
            this.dgvLinenItems = new CustomControls.CustomDataGridView(this.components);
            this.grpDMList = new System.Windows.Forms.GroupBox();
            this.dgvDMList = new CustomControls.CustomDataGridView(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.lblBaselineFromDateValue = new CustomControls.CustomLabel(this.components);
            this.lblBaselineToDateValue = new CustomControls.CustomLabel(this.components);
            this.lblBaselineFromDate = new CustomControls.CustomLabel(this.components);
            this.lblBaselineToDate = new CustomControls.CustomLabel(this.components);
            this.lblBaselinePeriod = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpUsersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinenItems)).BeginInit();
            this.grpDMList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDMList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Location = new System.Drawing.Point(12, 649);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(512, 53);
            this.grpButtons.TabIndex = 9;
            this.grpButtons.TabStop = false;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Location = new System.Drawing.Point(178, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 6;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(259, 19);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "&Edit";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpUsersList
            // 
            this.grpUsersList.Controls.Add(this.lblBaselinePeriod);
            this.grpUsersList.Controls.Add(this.lblBaselineFromDateValue);
            this.grpUsersList.Controls.Add(this.lblCurrentDMTotal);
            this.grpUsersList.Controls.Add(this.lblBasePercentVarianceTotal);
            this.grpUsersList.Controls.Add(this.lblTotals);
            this.grpUsersList.Controls.Add(this.lblBaselineToDateValue);
            this.grpUsersList.Controls.Add(this.dgvLinenItems);
            this.grpUsersList.Controls.Add(this.lblBaselineFromDate);
            this.grpUsersList.Controls.Add(this.lblBaselineToDate);
            this.grpUsersList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUsersList.Location = new System.Drawing.Point(12, 203);
            this.grpUsersList.Name = "grpUsersList";
            this.grpUsersList.Size = new System.Drawing.Size(512, 440);
            this.grpUsersList.TabIndex = 8;
            this.grpUsersList.TabStop = false;
            // 
            // lblCurrentDMTotal
            // 
            this.lblCurrentDMTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentDMTotal.Location = new System.Drawing.Point(329, 412);
            this.lblCurrentDMTotal.Name = "lblCurrentDMTotal";
            this.lblCurrentDMTotal.Size = new System.Drawing.Size(45, 15);
            this.lblCurrentDMTotal.TabIndex = 5;
            this.lblCurrentDMTotal.Text = "0";
            this.lblCurrentDMTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblBasePercentVarianceTotal
            // 
            this.lblBasePercentVarianceTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBasePercentVarianceTotal.Location = new System.Drawing.Point(213, 412);
            this.lblBasePercentVarianceTotal.Name = "lblBasePercentVarianceTotal";
            this.lblBasePercentVarianceTotal.Size = new System.Drawing.Size(45, 15);
            this.lblBasePercentVarianceTotal.TabIndex = 4;
            this.lblBasePercentVarianceTotal.Text = "0";
            this.lblBasePercentVarianceTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTotals
            // 
            this.lblTotals.AutoSize = true;
            this.lblTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotals.Location = new System.Drawing.Point(129, 412);
            this.lblTotals.Name = "lblTotals";
            this.lblTotals.Size = new System.Drawing.Size(63, 15);
            this.lblTotals.TabIndex = 3;
            this.lblTotals.Text = "Totals ->";
            // 
            // dgvLinenItems
            // 
            this.dgvLinenItems.AllowUserToAddRows = false;
            this.dgvLinenItems.AllowUserToDeleteRows = false;
            this.dgvLinenItems.AllowUserToResizeRows = false;
            this.dgvLinenItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLinenItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvLinenItems.Location = new System.Drawing.Point(14, 44);
            this.dgvLinenItems.MultiSelect = false;
            this.dgvLinenItems.Name = "dgvLinenItems";
            this.dgvLinenItems.RowHeadersVisible = false;
            this.dgvLinenItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLinenItems.Size = new System.Drawing.Size(482, 365);
            this.dgvLinenItems.TabIndex = 2;
            // 
            // grpDMList
            // 
            this.grpDMList.Controls.Add(this.dgvDMList);
            this.grpDMList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDMList.Location = new System.Drawing.Point(12, 12);
            this.grpDMList.Name = "grpDMList";
            this.grpDMList.Size = new System.Drawing.Size(512, 185);
            this.grpDMList.TabIndex = 10;
            this.grpDMList.TabStop = false;
            // 
            // dgvDMList
            // 
            this.dgvDMList.AllowUserToAddRows = false;
            this.dgvDMList.AllowUserToDeleteRows = false;
            this.dgvDMList.AllowUserToResizeRows = false;
            this.dgvDMList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDMList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvDMList.Location = new System.Drawing.Point(14, 23);
            this.dgvDMList.MultiSelect = false;
            this.dgvDMList.Name = "dgvDMList";
            this.dgvDMList.RowHeadersVisible = false;
            this.dgvDMList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDMList.Size = new System.Drawing.Size(482, 150);
            this.dgvDMList.TabIndex = 2;
            // 
            // lblBaselineFromDateValue
            // 
            this.lblBaselineFromDateValue.AutoSize = true;
            this.lblBaselineFromDateValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBaselineFromDateValue.Location = new System.Drawing.Point(232, 16);
            this.lblBaselineFromDateValue.Name = "lblBaselineFromDateValue";
            this.lblBaselineFromDateValue.Size = new System.Drawing.Size(21, 15);
            this.lblBaselineFromDateValue.TabIndex = 24;
            this.lblBaselineFromDateValue.Text = "<>";
            // 
            // lblBaselineToDateValue
            // 
            this.lblBaselineToDateValue.AutoSize = true;
            this.lblBaselineToDateValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBaselineToDateValue.Location = new System.Drawing.Point(400, 16);
            this.lblBaselineToDateValue.Name = "lblBaselineToDateValue";
            this.lblBaselineToDateValue.Size = new System.Drawing.Size(21, 15);
            this.lblBaselineToDateValue.TabIndex = 23;
            this.lblBaselineToDateValue.Text = "<>";
            // 
            // lblBaselineFromDate
            // 
            this.lblBaselineFromDate.AutoSize = true;
            this.lblBaselineFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBaselineFromDate.Location = new System.Drawing.Point(155, 16);
            this.lblBaselineFromDate.Name = "lblBaselineFromDate";
            this.lblBaselineFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblBaselineFromDate.TabIndex = 22;
            this.lblBaselineFromDate.Text = "From Date :";
            // 
            // lblBaselineToDate
            // 
            this.lblBaselineToDate.AutoSize = true;
            this.lblBaselineToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBaselineToDate.Location = new System.Drawing.Point(338, 16);
            this.lblBaselineToDate.Name = "lblBaselineToDate";
            this.lblBaselineToDate.Size = new System.Drawing.Size(56, 15);
            this.lblBaselineToDate.TabIndex = 21;
            this.lblBaselineToDate.Text = "To Date :";
            // 
            // lblBaselinePeriod
            // 
            this.lblBaselinePeriod.AutoSize = true;
            this.lblBaselinePeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblBaselinePeriod.Location = new System.Drawing.Point(51, 16);
            this.lblBaselinePeriod.Name = "lblBaselinePeriod";
            this.lblBaselinePeriod.Size = new System.Drawing.Size(100, 15);
            this.lblBaselinePeriod.TabIndex = 25;
            this.lblBaselinePeriod.Text = "Baseline Period :";
            // 
            // LinenItemPercentVarianceTestEnabledForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 714);
            this.Controls.Add(this.grpDMList);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpUsersList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LinenItemPercentVarianceTestEnabledForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "% Variance from Baseline - Key Items";
            this.Load += new System.EventHandler(this.LinenItemPercentVarianceTestEnabledForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LinenItemPercentVarianceTestEnabledForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpUsersList.ResumeLayout(false);
            this.grpUsersList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinenItems)).EndInit();
            this.grpDMList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDMList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomButton btnClose;
        private System.Windows.Forms.GroupBox grpUsersList;
        private CustomControls.CustomDataGridView dgvLinenItems;
        private CustomControls.CustomLabel lblBasePercentVarianceTotal;
        private CustomControls.CustomLabel lblTotals;
        private CustomControls.CustomLabel lblCurrentDMTotal;
        private System.Windows.Forms.GroupBox grpDMList;
        private CustomControls.CustomDataGridView dgvDMList;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private CustomControls.CustomLabel lblBaselinePeriod;
        private CustomControls.CustomLabel lblBaselineFromDateValue;
        private CustomControls.CustomLabel lblBaselineToDateValue;
        private CustomControls.CustomLabel lblBaselineFromDate;
        private CustomControls.CustomLabel lblBaselineToDate;
    }
}