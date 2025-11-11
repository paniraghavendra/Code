namespace TenderCareSystem.Forms
{
    partial class CleanShippingTrackedItemsScanForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTrackingNumber = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grpBoxItemGrid = new System.Windows.Forms.GroupBox();
            this.pnlInspection = new System.Windows.Forms.Panel();
            this.lblTrackedItem = new System.Windows.Forms.Label();
            this.lblCustomerDivision = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.TrackedItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolTipItemClick = new System.Windows.Forms.ToolTip(this.components);
            this.btnDone = new CustomControls.CustomButton(this.components);
            this.btnSelectCustomer = new CustomControls.CustomButton(this.components);
            this.lblTrackedDated = new CustomControls.CustomLabel(this.components);
            this.btnLabelMaintenance = new CustomControls.CustomButton(this.components);
            this.btnAbused = new CustomControls.CustomButton(this.components);
            this.btnWearOut = new CustomControls.CustomButton(this.components);
            this.btnRewash = new CustomControls.CustomButton(this.components);
            this.dgvTrackedItemsScanned = new CustomControls.CustomDataGridView(this.components);
            this.DeleteImage = new System.Windows.Forms.DataGridViewImageColumn();
            this.txtItemBarcode = new CustomControls.CustomTextbox(this.components);
            this.lbltotal = new CustomControls.CustomLabel(this.components);
            this.panel2.SuspendLayout();
            this.grpBoxItemGrid.SuspendLayout();
            this.pnlInspection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrackedItemsScanned)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Controls.Add(this.lblTrackingNumber);
            this.panel2.Controls.Add(this.btnDone);
            this.panel2.Controls.Add(this.btnSelectCustomer);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.lblTrackedDated);
            this.panel2.Controls.Add(this.grpBoxItemGrid);
            this.panel2.Controls.Add(this.txtItemBarcode);
            this.panel2.Controls.Add(this.lblTrackedItem);
            this.panel2.Controls.Add(this.lblCustomerDivision);
            this.panel2.Controls.Add(this.lblCustomerName);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.ForeColor = System.Drawing.Color.Transparent;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(802, 623);
            this.panel2.TabIndex = 2;
            // 
            // lblTrackingNumber
            // 
            this.lblTrackingNumber.AutoEllipsis = true;
            this.lblTrackingNumber.BackColor = System.Drawing.Color.Black;
            this.lblTrackingNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrackingNumber.ForeColor = System.Drawing.Color.Yellow;
            this.lblTrackingNumber.Location = new System.Drawing.Point(24, 117);
            this.lblTrackingNumber.Name = "lblTrackingNumber";
            this.lblTrackingNumber.Size = new System.Drawing.Size(173, 37);
            this.lblTrackingNumber.TabIndex = 21;
            this.lblTrackingNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 571);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(802, 52);
            this.panel1.TabIndex = 19;
            // 
            // grpBoxItemGrid
            // 
            this.grpBoxItemGrid.Controls.Add(this.pnlInspection);
            this.grpBoxItemGrid.Controls.Add(this.dgvTrackedItemsScanned);
            this.grpBoxItemGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxItemGrid.ForeColor = System.Drawing.Color.White;
            this.grpBoxItemGrid.Location = new System.Drawing.Point(4, 165);
            this.grpBoxItemGrid.Name = "grpBoxItemGrid";
            this.grpBoxItemGrid.Size = new System.Drawing.Size(795, 401);
            this.grpBoxItemGrid.TabIndex = 17;
            this.grpBoxItemGrid.TabStop = false;
            this.grpBoxItemGrid.Text = "Clean Shipping";
            // 
            // pnlInspection
            // 
            this.pnlInspection.Controls.Add(this.lbltotal);
            this.pnlInspection.Controls.Add(this.btnLabelMaintenance);
            this.pnlInspection.Controls.Add(this.btnAbused);
            this.pnlInspection.Controls.Add(this.btnWearOut);
            this.pnlInspection.Controls.Add(this.btnRewash);
            this.pnlInspection.Location = new System.Drawing.Point(210, 19);
            this.pnlInspection.Name = "pnlInspection";
            this.pnlInspection.Size = new System.Drawing.Size(579, 36);
            this.pnlInspection.TabIndex = 23;
            this.pnlInspection.Visible = false;
            // 
            // lblTrackedItem
            // 
            this.lblTrackedItem.AutoEllipsis = true;
            this.lblTrackedItem.BackColor = System.Drawing.Color.Black;
            this.lblTrackedItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblTrackedItem.ForeColor = System.Drawing.Color.White;
            this.lblTrackedItem.Location = new System.Drawing.Point(24, 77);
            this.lblTrackedItem.Name = "lblTrackedItem";
            this.lblTrackedItem.Size = new System.Drawing.Size(440, 31);
            this.lblTrackedItem.TabIndex = 14;
            this.lblTrackedItem.Text = "Linen Item";
            this.lblTrackedItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCustomerDivision
            // 
            this.lblCustomerDivision.AutoEllipsis = true;
            this.lblCustomerDivision.BackColor = System.Drawing.Color.Black;
            this.lblCustomerDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerDivision.ForeColor = System.Drawing.Color.White;
            this.lblCustomerDivision.Location = new System.Drawing.Point(326, 27);
            this.lblCustomerDivision.Name = "lblCustomerDivision";
            this.lblCustomerDivision.Size = new System.Drawing.Size(173, 37);
            this.lblCustomerDivision.TabIndex = 13;
            this.lblCustomerDivision.Text = "Division";
            this.lblCustomerDivision.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoEllipsis = true;
            this.lblCustomerName.BackColor = System.Drawing.Color.Black;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.ForeColor = System.Drawing.Color.White;
            this.lblCustomerName.Location = new System.Drawing.Point(11, 27);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(250, 37);
            this.lblCustomerName.TabIndex = 12;
            this.lblCustomerName.Text = "Customer Name";
            this.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Delete
            // 
            this.Delete.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Delete.HeaderText = "";
            this.Delete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.Delete.Name = "Delete";
            this.Delete.ReadOnly = true;
            this.Delete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // TrackedItem
            // 
            this.TrackedItem.HeaderText = "Tracked Item";
            this.TrackedItem.MinimumWidth = 10;
            this.TrackedItem.Name = "TrackedItem";
            this.TrackedItem.ReadOnly = true;
            // 
            // Quantity
            // 
            this.Quantity.HeaderText = "Qty.";
            this.Quantity.Name = "Quantity";
            this.Quantity.ReadOnly = true;
            // 
            // toolTipItemClick
            // 
            this.toolTipItemClick.AutomaticDelay = 100;
            this.toolTipItemClick.BackColor = System.Drawing.Color.Maroon;
            this.toolTipItemClick.ForeColor = System.Drawing.Color.White;
            this.toolTipItemClick.IsBalloon = true;
            this.toolTipItemClick.ShowAlways = true;
            this.toolTipItemClick.Tag = "Click the Item to View Tracking Numbers";
            this.toolTipItemClick.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.toolTipItemClick.ToolTipTitle = "View Tracking Numbers";
            // 
            // btnDone
            // 
            this.btnDone.AutoSize = true;
            this.btnDone.BackgroundImage = global::TenderCareSystem.Properties.Resources.redbtn2index;
            this.btnDone.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F);
            this.btnDone.ForeColor = System.Drawing.Color.Transparent;
            this.btnDone.Location = new System.Drawing.Point(618, 117);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(178, 45);
            this.btnDone.TabIndex = 16;
            this.btnDone.Text = "&Done";
            this.btnDone.UseVisualStyleBackColor = true;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            // 
            // btnSelectCustomer
            // 
            this.btnSelectCustomer.AutoSize = true;
            this.btnSelectCustomer.BackColor = System.Drawing.Color.Turquoise;
            this.btnSelectCustomer.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnSelectCustomer.ForeColor = System.Drawing.Color.White;
            this.btnSelectCustomer.Location = new System.Drawing.Point(30, 29);
            this.btnSelectCustomer.Name = "btnSelectCustomer";
            this.btnSelectCustomer.Size = new System.Drawing.Size(231, 36);
            this.btnSelectCustomer.TabIndex = 20;
            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomer.UseVisualStyleBackColor = false;
            this.btnSelectCustomer.Click += new System.EventHandler(this.btnSelectCustomer_Click);
            // 
            // lblTrackedDated
            // 
            this.lblTrackedDated.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblTrackedDated.ForeColor = System.Drawing.Color.Yellow;
            this.lblTrackedDated.Location = new System.Drawing.Point(600, 34);
            this.lblTrackedDated.Name = "lblTrackedDated";
            this.lblTrackedDated.Size = new System.Drawing.Size(190, 23);
            this.lblTrackedDated.TabIndex = 18;
            this.lblTrackedDated.Text = "Tracked DateTime";
            // 
            // btnLabelMaintenance
            // 
            this.btnLabelMaintenance.AutoSize = true;
            this.btnLabelMaintenance.BackgroundImage = global::TenderCareSystem.Properties.Resources.Orange;
            this.btnLabelMaintenance.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLabelMaintenance.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnLabelMaintenance.ForeColor = System.Drawing.Color.Transparent;
            this.btnLabelMaintenance.Location = new System.Drawing.Point(398, 1);
            this.btnLabelMaintenance.Name = "btnLabelMaintenance";
            this.btnLabelMaintenance.Size = new System.Drawing.Size(105, 35);
            this.btnLabelMaintenance.TabIndex = 25;
            this.btnLabelMaintenance.Text = "&Label";
            this.btnLabelMaintenance.UseVisualStyleBackColor = true;
            this.btnLabelMaintenance.Click += new System.EventHandler(this.btnLabelMaintenance_Click);
            // 
            // btnAbused
            // 
            this.btnAbused.AutoSize = true;
            this.btnAbused.BackgroundImage = global::TenderCareSystem.Properties.Resources.yellow;
            this.btnAbused.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAbused.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnAbused.ForeColor = System.Drawing.Color.Transparent;
            this.btnAbused.Location = new System.Drawing.Point(291, 1);
            this.btnAbused.Name = "btnAbused";
            this.btnAbused.Size = new System.Drawing.Size(101, 35);
            this.btnAbused.TabIndex = 24;
            this.btnAbused.Text = "&Abused";
            this.btnAbused.UseVisualStyleBackColor = true;
            this.btnAbused.Click += new System.EventHandler(this.btnAbused_Click);
            // 
            // btnWearOut
            // 
            this.btnWearOut.AutoSize = true;
            this.btnWearOut.BackgroundImage = global::TenderCareSystem.Properties.Resources.turquoiseyellow;
            this.btnWearOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnWearOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnWearOut.ForeColor = System.Drawing.Color.Transparent;
            this.btnWearOut.Location = new System.Drawing.Point(177, 1);
            this.btnWearOut.Name = "btnWearOut";
            this.btnWearOut.Size = new System.Drawing.Size(109, 35);
            this.btnWearOut.TabIndex = 23;
            this.btnWearOut.Text = "&Wear-Out";
            this.btnWearOut.UseVisualStyleBackColor = true;
            this.btnWearOut.Click += new System.EventHandler(this.btnWearOut_Click);
            // 
            // btnRewash
            // 
            this.btnRewash.AutoSize = true;
            this.btnRewash.BackgroundImage = global::TenderCareSystem.Properties.Resources.Blue;
            this.btnRewash.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRewash.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnRewash.ForeColor = System.Drawing.Color.Transparent;
            this.btnRewash.Location = new System.Drawing.Point(67, 1);
            this.btnRewash.Name = "btnRewash";
            this.btnRewash.Size = new System.Drawing.Size(106, 35);
            this.btnRewash.TabIndex = 20;
            this.btnRewash.Text = "&Rewash";
            this.btnRewash.UseVisualStyleBackColor = true;
            this.btnRewash.Click += new System.EventHandler(this.btnRewash_Click);
            // 
            // dgvTrackedItemsScanned
            // 
            this.dgvTrackedItemsScanned.AllowUserToAddRows = false;
            this.dgvTrackedItemsScanned.AllowUserToDeleteRows = false;
            this.dgvTrackedItemsScanned.AllowUserToResizeRows = false;
            this.dgvTrackedItemsScanned.BackgroundColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTrackedItemsScanned.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dgvTrackedItemsScanned.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrackedItemsScanned.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DeleteImage});
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            dataGridViewCellStyle16.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTrackedItemsScanned.DefaultCellStyle = dataGridViewCellStyle16;
            this.dgvTrackedItemsScanned.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvTrackedItemsScanned.Location = new System.Drawing.Point(7, 60);
            this.dgvTrackedItemsScanned.MultiSelect = false;
            this.dgvTrackedItemsScanned.Name = "dgvTrackedItemsScanned";
            this.dgvTrackedItemsScanned.ReadOnly = true;
            this.dgvTrackedItemsScanned.RowHeadersVisible = false;
            this.dgvTrackedItemsScanned.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrackedItemsScanned.Size = new System.Drawing.Size(780, 330);
            this.dgvTrackedItemsScanned.TabIndex = 5;
            this.toolTipItemClick.SetToolTip(this.dgvTrackedItemsScanned, "Click to View Tracking Numbers");
            this.dgvTrackedItemsScanned.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrackedItemsScanned_CellContentClick);
            this.dgvTrackedItemsScanned.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrackedItemsScanned_CellMouseEnter);
            // 
            // DeleteImage
            // 
            this.DeleteImage.HeaderText = "";
            this.DeleteImage.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.DeleteImage.Name = "DeleteImage";
            this.DeleteImage.ReadOnly = true;
            this.DeleteImage.Visible = false;
            // 
            // txtItemBarcode
            // 
            this.txtItemBarcode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.txtItemBarcode.Location = new System.Drawing.Point(332, 124);
            this.txtItemBarcode.Margin = new System.Windows.Forms.Padding(0);
            this.txtItemBarcode.MaxLength = 7;
            this.txtItemBarcode.Name = "txtItemBarcode";
            this.txtItemBarcode.Size = new System.Drawing.Size(270, 38);
            this.txtItemBarcode.TabIndex = 15;
            this.txtItemBarcode.TextChanged += new System.EventHandler(this.txtItemBarcode_TextChanged);
            this.txtItemBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItemBarcode_KeyDown);
            // 
            // lbltotal
            // 
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.Location = new System.Drawing.Point(515, 6);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(65, 27);
            this.lbltotal.TabIndex = 26;
            this.lbltotal.Text = "Total";
            // 
            // CleanShippingTrackedItemsScanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(802, 623);
            this.Controls.Add(this.panel2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CleanShippingTrackedItemsScanForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "CleanShipping Tracked Items Scan";
            this.Load += new System.EventHandler(this.CleanShippingTrackedItemsScanForm_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.grpBoxItemGrid.ResumeLayout(false);
            this.pnlInspection.ResumeLayout(false);
            this.pnlInspection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrackedItemsScanned)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrackedItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.ToolTip toolTipItemClick;
        private CustomControls.CustomLabel lblTrackedDated;
        private System.Windows.Forms.GroupBox grpBoxItemGrid;
        private CustomControls.CustomDataGridView dgvTrackedItemsScanned;
        private System.Windows.Forms.DataGridViewImageColumn DeleteImage;
        private CustomControls.CustomButton btnDone;
        private CustomControls.CustomTextbox txtItemBarcode;
        private System.Windows.Forms.Label lblTrackedItem;
        private System.Windows.Forms.Label lblCustomerDivision;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Panel panel1;
        private CustomControls.CustomButton btnSelectCustomer;
        private System.Windows.Forms.Label lblTrackingNumber;
        private System.Windows.Forms.Panel pnlInspection;
        private CustomControls.CustomButton btnAbused;
        private CustomControls.CustomButton btnWearOut;
        private CustomControls.CustomButton btnRewash;
        private CustomControls.CustomButton btnLabelMaintenance;
        private CustomControls.CustomLabel lbltotal;
    }
}