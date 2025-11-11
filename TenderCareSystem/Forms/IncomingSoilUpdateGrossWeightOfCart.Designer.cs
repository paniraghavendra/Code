namespace TenderCareSystem.Forms
{
    partial class IncomingSoilUpdateGrossWeightOfCart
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
            this.btnSave = new CustomControls.CustomButton(this.components);
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.LinenTypeCombo = new System.Windows.Forms.ComboBox();
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.CostCenterCbo = new System.Windows.Forms.ComboBox();
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.txtNetWt = new CustomControls.CustomNumericTextBox(this.components);
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.txtTareWt = new CustomControls.CustomNumericTextBox(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.lblUOM = new CustomControls.CustomLabel(this.components);
            this.txtGrossWeight = new CustomControls.CustomNumericTextBox(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpItems.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnSave);
            this.grpButtons.Location = new System.Drawing.Point(16, 315);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(687, 68);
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
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSave.Location = new System.Drawing.Point(239, 23);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 28);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "&Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpItems
            // 
            this.grpItems.Controls.Add(this.LinenTypeCombo);
            this.grpItems.Controls.Add(this.customLabel8);
            this.grpItems.Controls.Add(this.CostCenterCbo);
            this.grpItems.Controls.Add(this.customLabel7);
            this.grpItems.Controls.Add(this.customLabel6);
            this.grpItems.Controls.Add(this.customLabel5);
            this.grpItems.Controls.Add(this.txtNetWt);
            this.grpItems.Controls.Add(this.customLabel4);
            this.grpItems.Controls.Add(this.txtTareWt);
            this.grpItems.Controls.Add(this.customLabel3);
            this.grpItems.Controls.Add(this.customLabel1);
            this.grpItems.Controls.Add(this.lblUOM);
            this.grpItems.Controls.Add(this.txtGrossWeight);
            this.grpItems.Controls.Add(this.customLabel2);
            this.grpItems.Location = new System.Drawing.Point(16, 15);
            this.grpItems.Margin = new System.Windows.Forms.Padding(4);
            this.grpItems.Name = "grpItems";
            this.grpItems.Padding = new System.Windows.Forms.Padding(4);
            this.grpItems.Size = new System.Drawing.Size(687, 292);
            this.grpItems.TabIndex = 2;
            this.grpItems.TabStop = false;
            // 
            // LinenTypeCombo
            // 
            this.LinenTypeCombo.FormattingEnabled = true;
            this.LinenTypeCombo.Items.AddRange(new object[] {
            "Rooms",
            "Spa",
            "F&B"});
            this.LinenTypeCombo.Location = new System.Drawing.Point(325, 248);
            this.LinenTypeCombo.Name = "LinenTypeCombo";
            this.LinenTypeCombo.Size = new System.Drawing.Size(148, 24);
            this.LinenTypeCombo.TabIndex = 21;
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel8.Location = new System.Drawing.Point(201, 249);
            this.customLabel8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(40, 18);
            this.customLabel8.TabIndex = 20;
            this.customLabel8.Text = "Type";
            // 
            // CostCenterCbo
            // 
            this.CostCenterCbo.FormattingEnabled = true;
            this.CostCenterCbo.Items.AddRange(new object[] {
            "Rooms",
            "Spa",
            "F&B"});
            this.CostCenterCbo.Location = new System.Drawing.Point(325, 192);
            this.CostCenterCbo.Name = "CostCenterCbo";
            this.CostCenterCbo.Size = new System.Drawing.Size(148, 24);
            this.CostCenterCbo.TabIndex = 19;
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel7.Location = new System.Drawing.Point(201, 193);
            this.customLabel7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(88, 18);
            this.customLabel7.TabIndex = 18;
            this.customLabel7.Text = "Cost Center";
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel6.Location = new System.Drawing.Point(504, 142);
            this.customLabel6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(36, 18);
            this.customLabel6.TabIndex = 17;
            this.customLabel6.Text = "Lbs.";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel5.Location = new System.Drawing.Point(504, 85);
            this.customLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(36, 18);
            this.customLabel5.TabIndex = 16;
            this.customLabel5.Text = "Lbs.";
            // 
            // txtNetWt
            // 
            this.txtNetWt.Enabled = false;
            this.txtNetWt.Location = new System.Drawing.Point(325, 135);
            this.txtNetWt.Margin = new System.Windows.Forms.Padding(4);
            this.txtNetWt.MaxLength = 18;
            this.txtNetWt.Name = "txtNetWt";
            this.txtNetWt.Size = new System.Drawing.Size(148, 22);
            this.txtNetWt.TabIndex = 15;
            this.txtNetWt.Text = "445";
            this.txtNetWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel4.Location = new System.Drawing.Point(201, 137);
            this.customLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(58, 18);
            this.customLabel4.TabIndex = 14;
            this.customLabel4.Text = "Net Wt.";
            // 
            // txtTareWt
            // 
            this.txtTareWt.Enabled = false;
            this.txtTareWt.Location = new System.Drawing.Point(325, 79);
            this.txtTareWt.Margin = new System.Windows.Forms.Padding(4);
            this.txtTareWt.MaxLength = 18;
            this.txtTareWt.Name = "txtTareWt";
            this.txtTareWt.Size = new System.Drawing.Size(148, 22);
            this.txtTareWt.TabIndex = 13;
            this.txtTareWt.Text = "100";
            this.txtTareWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(201, 79);
            this.customLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(65, 18);
            this.customLabel3.TabIndex = 12;
            this.customLabel3.Text = "Tare Wt.";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(201, 27);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(77, 18);
            this.customLabel1.TabIndex = 11;
            this.customLabel1.Text = "Gross Wt.";
            // 
            // lblUOM
            // 
            this.lblUOM.AutoSize = true;
            this.lblUOM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUOM.Location = new System.Drawing.Point(504, 27);
            this.lblUOM.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUOM.Name = "lblUOM";
            this.lblUOM.Size = new System.Drawing.Size(36, 18);
            this.lblUOM.TabIndex = 9;
            this.lblUOM.Text = "Lbs.";
            // 
            // txtGrossWeight
            // 
            this.txtGrossWeight.Location = new System.Drawing.Point(325, 26);
            this.txtGrossWeight.Margin = new System.Windows.Forms.Padding(4);
            this.txtGrossWeight.MaxLength = 18;
            this.txtGrossWeight.Name = "txtGrossWeight";
            this.txtGrossWeight.Size = new System.Drawing.Size(148, 22);
            this.txtGrossWeight.TabIndex = 2;
            this.txtGrossWeight.Text = "545";
            this.txtGrossWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtGrossWeight.Enter += new System.EventHandler(this.txtGrossWeight_Enter);
            this.txtGrossWeight.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGrossWeight_KeyDown);
            this.txtGrossWeight.Leave += new System.EventHandler(this.txtGrossWeight_Leave);
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(300, 26);
            this.customLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(20, 25);
            this.customLabel2.TabIndex = 1;
            this.customLabel2.Text = "*";
            // 
            // IncomingSoilUpdateGrossWeightOfCart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 396);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpItems);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "IncomingSoilUpdateGrossWeightOfCart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit Cart Details.";
            this.Load += new System.EventHandler(this.IncomingSoilUpdateGrossWeightOfCart_Load);
            this.grpButtons.ResumeLayout(false);
            this.grpItems.ResumeLayout(false);
            this.grpItems.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnSave;
        private System.Windows.Forms.GroupBox grpItems;
        private CustomControls.CustomNumericTextBox txtTareWt;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel lblUOM;
        private CustomControls.CustomNumericTextBox txtGrossWeight;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomNumericTextBox txtNetWt;
        private CustomControls.CustomLabel customLabel4;
        private CustomControls.CustomLabel customLabel6;
        private CustomControls.CustomLabel customLabel5;
        private System.Windows.Forms.ComboBox CostCenterCbo;
        private CustomControls.CustomLabel customLabel7;
        private System.Windows.Forms.ComboBox LinenTypeCombo;
        private CustomControls.CustomLabel customLabel8;
    }
}