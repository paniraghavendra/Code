namespace TenderCareSystem
{
    partial class TrackedItemScanForm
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTitle = new CustomControls.CustomLabel(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnViewItems = new CustomControls.CustomButton(this.components);
            this.btnDone = new CustomControls.CustomButton(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtItemBarcode = new CustomControls.CustomTextbox(this.components);
            this.txtItemBarcodeValue = new CustomControls.CustomTextbox(this.components);
            this.lblBarcodeText = new CustomControls.CustomLabel(this.components);
            this.lblTrackedDated = new CustomControls.CustomLabel(this.components);
            this.lblDriverName = new CustomControls.CustomLabel(this.components);
            this.lblTrackedItem = new CustomControls.CustomLabel(this.components);
            this.lblBarcodeValue = new CustomControls.CustomLabel(this.components);
            this.lblLinenTrackedItemCategory = new CustomControls.CustomLabel(this.components);
            this.lblCustomerDivision = new CustomControls.CustomLabel(this.components);
            this.lblCustomerName = new CustomControls.CustomLabel(this.components);
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DimGray;
            this.panel2.Controls.Add(this.lblTitle);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.ForeColor = System.Drawing.Color.Transparent;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1124, 52);
            this.panel2.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Magenta;
            this.lblTitle.Location = new System.Drawing.Point(407, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(356, 43);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Scan Tracked Item";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DimGray;
            this.panel3.Controls.Add(this.btnViewItems);
            this.panel3.Controls.Add(this.btnDone);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 576);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1124, 54);
            this.panel3.TabIndex = 2;
            // 
            // btnViewItems
            // 
            this.btnViewItems.AutoSize = true;
            this.btnViewItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F);
            this.btnViewItems.Location = new System.Drawing.Point(329, 4);
            this.btnViewItems.Name = "btnViewItems";
            this.btnViewItems.Size = new System.Drawing.Size(232, 45);
            this.btnViewItems.TabIndex = 11;
            this.btnViewItems.Text = "&View Items";
            this.btnViewItems.UseVisualStyleBackColor = true;
            this.btnViewItems.Click += new System.EventHandler(this.btnViewItems_Click);
            // 
            // btnDone
            // 
            this.btnDone.AutoSize = true;
            this.btnDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F);
            this.btnDone.Location = new System.Drawing.Point(581, 4);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(232, 45);
            this.btnDone.TabIndex = 7;
            this.btnDone.Text = "&Done";
            this.btnDone.UseVisualStyleBackColor = true;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            // 
            // panel1
            // 
            this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel1.BackColor = System.Drawing.SystemColors.ControlText;
            this.panel1.Controls.Add(this.txtItemBarcode);
            this.panel1.Controls.Add(this.txtItemBarcodeValue);
            this.panel1.Controls.Add(this.lblBarcodeText);
            this.panel1.Controls.Add(this.lblTrackedDated);
            this.panel1.Controls.Add(this.lblDriverName);
            this.panel1.Controls.Add(this.lblTrackedItem);
            this.panel1.Controls.Add(this.lblBarcodeValue);
            this.panel1.Controls.Add(this.lblLinenTrackedItemCategory);
            this.panel1.Controls.Add(this.lblCustomerDivision);
            this.panel1.Controls.Add(this.lblCustomerName);
            this.panel1.Location = new System.Drawing.Point(0, 52);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1123, 522);
            this.panel1.TabIndex = 1;
            // 
            // txtItemBarcode
            // 
            this.txtItemBarcode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.txtItemBarcode.Location = new System.Drawing.Point(213, 23);
            this.txtItemBarcode.Margin = new System.Windows.Forms.Padding(0);
            this.txtItemBarcode.MaxLength = 7;
            this.txtItemBarcode.Name = "txtItemBarcode";
            this.txtItemBarcode.Size = new System.Drawing.Size(527, 38);
            this.txtItemBarcode.TabIndex = 0;
            this.txtItemBarcode.TextChanged += new System.EventHandler(this.txtItemBarcode_TextChanged);
            this.txtItemBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItemBarcode_KeyDown);
            // 
            // txtItemBarcodeValue
            // 
            this.txtItemBarcodeValue.Font = new System.Drawing.Font("IDAutomationSC128L DEMO", 20F);
            this.txtItemBarcodeValue.Location = new System.Drawing.Point(453, 23);
            this.txtItemBarcodeValue.Margin = new System.Windows.Forms.Padding(0);
            this.txtItemBarcodeValue.Multiline = true;
            this.txtItemBarcodeValue.Name = "txtItemBarcodeValue";
            this.txtItemBarcodeValue.ReadOnly = true;
            this.txtItemBarcodeValue.Size = new System.Drawing.Size(120, 90);
            this.txtItemBarcodeValue.TabIndex = 10;
            this.txtItemBarcodeValue.Text = "Not in Use";
            this.txtItemBarcodeValue.Visible = false;
            // 
            // lblBarcodeText
            // 
            this.lblBarcodeText.AutoSize = true;
            this.lblBarcodeText.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.lblBarcodeText.ForeColor = System.Drawing.Color.Transparent;
            this.lblBarcodeText.Location = new System.Drawing.Point(29, 23);
            this.lblBarcodeText.Name = "lblBarcodeText";
            this.lblBarcodeText.Size = new System.Drawing.Size(163, 31);
            this.lblBarcodeText.TabIndex = 9;
            this.lblBarcodeText.Text = "Tracking #  :";
            // 
            // lblTrackedDated
            // 
            this.lblTrackedDated.AutoSize = true;
            this.lblTrackedDated.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, System.Drawing.FontStyle.Bold);
            this.lblTrackedDated.ForeColor = System.Drawing.Color.Transparent;
            this.lblTrackedDated.Location = new System.Drawing.Point(304, 455);
            this.lblTrackedDated.Name = "lblTrackedDated";
            this.lblTrackedDated.Size = new System.Drawing.Size(319, 39);
            this.lblTrackedDated.TabIndex = 6;
            this.lblTrackedDated.Text = "Tracked DateTime";
            // 
            // lblDriverName
            // 
            this.lblDriverName.AutoSize = true;
            this.lblDriverName.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, System.Drawing.FontStyle.Bold);
            this.lblDriverName.ForeColor = System.Drawing.Color.Transparent;
            this.lblDriverName.Location = new System.Drawing.Point(14, 455);
            this.lblDriverName.Name = "lblDriverName";
            this.lblDriverName.Size = new System.Drawing.Size(224, 39);
            this.lblDriverName.TabIndex = 5;
            this.lblDriverName.Text = "Driver Name";
            // 
            // lblTrackedItem
            // 
            this.lblTrackedItem.AutoSize = true;
            this.lblTrackedItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 70F, System.Drawing.FontStyle.Bold);
            this.lblTrackedItem.ForeColor = System.Drawing.Color.Transparent;
            this.lblTrackedItem.Location = new System.Drawing.Point(14, 324);
            this.lblTrackedItem.Name = "lblTrackedItem";
            this.lblTrackedItem.Size = new System.Drawing.Size(602, 107);
            this.lblTrackedItem.TabIndex = 4;
            this.lblTrackedItem.Text = "Tracked Item";
            // 
            // lblBarcodeValue
            // 
            this.lblBarcodeValue.AutoSize = true;
            this.lblBarcodeValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 70F, System.Drawing.FontStyle.Bold);
            this.lblBarcodeValue.ForeColor = System.Drawing.Color.Transparent;
            this.lblBarcodeValue.Location = new System.Drawing.Point(14, 204);
            this.lblBarcodeValue.Name = "lblBarcodeValue";
            this.lblBarcodeValue.Size = new System.Drawing.Size(672, 107);
            this.lblBarcodeValue.TabIndex = 3;
            this.lblBarcodeValue.Text = "Barcode Value";
            // 
            // lblLinenTrackedItemCategory
            // 
            this.lblLinenTrackedItemCategory.AutoSize = true;
            this.lblLinenTrackedItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold);
            this.lblLinenTrackedItemCategory.ForeColor = System.Drawing.Color.Transparent;
            this.lblLinenTrackedItemCategory.Location = new System.Drawing.Point(738, 76);
            this.lblLinenTrackedItemCategory.Name = "lblLinenTrackedItemCategory";
            this.lblLinenTrackedItemCategory.Size = new System.Drawing.Size(330, 110);
            this.lblLinenTrackedItemCategory.TabIndex = 2;
            this.lblLinenTrackedItemCategory.Text = "Tracked Item \r\nCategory";
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoSize = true;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold);
            this.lblCustomerDivision.ForeColor = System.Drawing.Color.Transparent;
            this.lblCustomerDivision.Location = new System.Drawing.Point(472, 76);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(213, 110);
            this.lblCustomerDivision.TabIndex = 1;
            this.lblCustomerDivision.Text = "Division \r\nName";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.ForeColor = System.Drawing.Color.Transparent;
            this.lblCustomerName.Location = new System.Drawing.Point(16, 76);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(388, 55);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Text = "Customer Name";
            // 
            // TrackedItemScanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1124, 630);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TrackedItemScanForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tracked Item";
            this.Load += new System.EventHandler(this.ScannedTrackeItemDetailsForm_Load);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomLabel lblTitle;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private CustomControls.CustomLabel lblLinenTrackedItemCategory;
        private CustomControls.CustomLabel lblCustomerDivision;
        private CustomControls.CustomLabel lblCustomerName;
        private CustomControls.CustomLabel lblBarcodeValue;
        private CustomControls.CustomLabel lblTrackedItem;
        private CustomControls.CustomButton btnDone;
        private CustomControls.CustomLabel lblTrackedDated;
        private CustomControls.CustomLabel lblDriverName;
        private CustomControls.CustomTextbox txtItemBarcodeValue;
        private CustomControls.CustomLabel lblBarcodeText;
        private CustomControls.CustomButton btnViewItems;
        private CustomControls.CustomTextbox txtItemBarcode;
    }
}