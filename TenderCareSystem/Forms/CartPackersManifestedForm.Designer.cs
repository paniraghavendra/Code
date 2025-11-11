namespace TenderCareSystem.Forms
{
    partial class CartPackersManifestedForm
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
            this.timerApplicationTimeOut = new System.Windows.Forms.Timer(this.components);
            this.grpCarts = new System.Windows.Forms.GroupBox();
            this.grpUsersList = new System.Windows.Forms.GroupBox();
            this.btnEditCartContents = new CustomControls.CustomButton(this.components);
            this.btnCreateDM = new CustomControls.CustomButton(this.components);
            this.dgvLinenItems = new CustomControls.CustomDataGridView(this.components);
            this.dgvPendingManifest = new CustomControls.CustomDataGridView(this.components);
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.lblNotManifestedNumberOfCarts = new CustomControls.CustomLabel(this.components);
            this.lblManifestedNumberOfCarts = new CustomControls.CustomLabel(this.components);
            this.lblNotManifested = new CustomControls.CustomLabel(this.components);
            this.lblManifested = new CustomControls.CustomLabel(this.components);
            this.btnSelectCustomer = new CustomControls.CustomButton(this.components);
            this.lblHeading = new CustomControls.CustomLabel(this.components);
            this.grpCarts.SuspendLayout();
            this.grpUsersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinenItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingManifest)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCarts
            // 
            this.grpCarts.Controls.Add(this.dgvPendingManifest);
            this.grpCarts.Controls.Add(this.lblNotManifestedNumberOfCarts);
            this.grpCarts.Controls.Add(this.lblManifestedNumberOfCarts);
            this.grpCarts.Controls.Add(this.lblNotManifested);
            this.grpCarts.Controls.Add(this.lblManifested);
            this.grpCarts.Controls.Add(this.btnSelectCustomer);
            this.grpCarts.Location = new System.Drawing.Point(12, 92);
            this.grpCarts.Name = "grpCarts";
            this.grpCarts.Size = new System.Drawing.Size(604, 568);
            this.grpCarts.TabIndex = 2;
            this.grpCarts.TabStop = false;
            // 
            // grpUsersList
            // 
            this.grpUsersList.Controls.Add(this.btnEditCartContents);
            this.grpUsersList.Controls.Add(this.btnCreateDM);
            this.grpUsersList.Controls.Add(this.dgvLinenItems);
            this.grpUsersList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUsersList.Location = new System.Drawing.Point(628, 92);
            this.grpUsersList.Name = "grpUsersList";
            this.grpUsersList.Size = new System.Drawing.Size(512, 568);
            this.grpUsersList.TabIndex = 9;
            this.grpUsersList.TabStop = false;
            // 
            // btnEditCartContents
            // 
            this.btnEditCartContents.BackColor = System.Drawing.Color.YellowGreen;
            this.btnEditCartContents.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditCartContents.Location = new System.Drawing.Point(286, 525);
            this.btnEditCartContents.Name = "btnEditCartContents";
            this.btnEditCartContents.Size = new System.Drawing.Size(146, 29);
            this.btnEditCartContents.TabIndex = 4;
            this.btnEditCartContents.Text = "Edit Cart Contents";
            this.btnEditCartContents.UseVisualStyleBackColor = false;
            // 
            // btnCreateDM
            // 
            this.btnCreateDM.BackColor = System.Drawing.Color.SkyBlue;
            this.btnCreateDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateDM.Location = new System.Drawing.Point(81, 525);
            this.btnCreateDM.Name = "btnCreateDM";
            this.btnCreateDM.Size = new System.Drawing.Size(199, 29);
            this.btnCreateDM.TabIndex = 3;
            this.btnCreateDM.Text = "Create Delivery Manifest";
            this.btnCreateDM.UseVisualStyleBackColor = false;
            // 
            // dgvLinenItems
            // 
            this.dgvLinenItems.AllowUserToAddRows = false;
            this.dgvLinenItems.AllowUserToDeleteRows = false;
            this.dgvLinenItems.AllowUserToResizeRows = false;
            this.dgvLinenItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLinenItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvLinenItems.Location = new System.Drawing.Point(14, 23);
            this.dgvLinenItems.MultiSelect = false;
            this.dgvLinenItems.Name = "dgvLinenItems";
            this.dgvLinenItems.RowHeadersVisible = false;
            this.dgvLinenItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLinenItems.Size = new System.Drawing.Size(482, 486);
            this.dgvLinenItems.TabIndex = 2;
            // 
            // dgvPendingManifest
            // 
            this.dgvPendingManifest.AllowUserToAddRows = false;
            this.dgvPendingManifest.AllowUserToDeleteRows = false;
            this.dgvPendingManifest.AllowUserToResizeRows = false;
            this.dgvPendingManifest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingManifest.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Delete});
            this.dgvPendingManifest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPendingManifest.Location = new System.Drawing.Point(15, 54);
            this.dgvPendingManifest.MultiSelect = false;
            this.dgvPendingManifest.Name = "dgvPendingManifest";
            this.dgvPendingManifest.ReadOnly = true;
            this.dgvPendingManifest.RowHeadersVisible = false;
            this.dgvPendingManifest.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingManifest.Size = new System.Drawing.Size(572, 455);
            this.dgvPendingManifest.TabIndex = 8;
            this.dgvPendingManifest.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPendingManifest_CellClick);
            // 
            // Delete
            // 
            this.Delete.HeaderText = "";
            this.Delete.Image = global::TenderCareSystem.Properties.Resources.delete;
            this.Delete.Name = "Delete";
            this.Delete.ReadOnly = true;
            this.Delete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Delete.Width = 35;
            // 
            // lblNotManifestedNumberOfCarts
            // 
            this.lblNotManifestedNumberOfCarts.AutoSize = true;
            this.lblNotManifestedNumberOfCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotManifestedNumberOfCarts.Location = new System.Drawing.Point(154, 520);
            this.lblNotManifestedNumberOfCarts.Name = "lblNotManifestedNumberOfCarts";
            this.lblNotManifestedNumberOfCarts.Size = new System.Drawing.Size(14, 15);
            this.lblNotManifestedNumberOfCarts.TabIndex = 6;
            this.lblNotManifestedNumberOfCarts.Text = "0";
            // 
            // lblManifestedNumberOfCarts
            // 
            this.lblManifestedNumberOfCarts.AutoSize = true;
            this.lblManifestedNumberOfCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifestedNumberOfCarts.Location = new System.Drawing.Point(154, 542);
            this.lblManifestedNumberOfCarts.Name = "lblManifestedNumberOfCarts";
            this.lblManifestedNumberOfCarts.Size = new System.Drawing.Size(14, 15);
            this.lblManifestedNumberOfCarts.TabIndex = 5;
            this.lblManifestedNumberOfCarts.Text = "0";
            // 
            // lblNotManifested
            // 
            this.lblNotManifested.AutoSize = true;
            this.lblNotManifested.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotManifested.Location = new System.Drawing.Point(44, 520);
            this.lblNotManifested.Name = "lblNotManifested";
            this.lblNotManifested.Size = new System.Drawing.Size(96, 15);
            this.lblNotManifested.TabIndex = 4;
            this.lblNotManifested.Text = "Not Manifested :";
            // 
            // lblManifested
            // 
            this.lblManifested.AutoSize = true;
            this.lblManifested.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblManifested.Location = new System.Drawing.Point(66, 542);
            this.lblManifested.Name = "lblManifested";
            this.lblManifested.Size = new System.Drawing.Size(74, 15);
            this.lblManifested.TabIndex = 3;
            this.lblManifested.Text = "Manifested :";
            // 
            // btnSelectCustomer
            // 
            this.btnSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSelectCustomer.Location = new System.Drawing.Point(19, 23);
            this.btnSelectCustomer.Name = "btnSelectCustomer";
            this.btnSelectCustomer.Size = new System.Drawing.Size(308, 25);
            this.btnSelectCustomer.TabIndex = 0;
            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomer.Click += new System.EventHandler(this.btnSelectCustomer_Click);
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.Turquoise;
            this.lblHeading.Location = new System.Drawing.Point(91, 22);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(372, 55);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Outgoing Clean";
            // 
            // CartPackersManifestedForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1153, 672);
            this.Controls.Add(this.grpUsersList);
            this.Controls.Add(this.grpCarts);
            this.Controls.Add(this.lblHeading);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartPackersManifestedForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Outgoing Clean [Create]";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CartPackersManifestedForm_FormClosing);
            this.Load += new System.EventHandler(this.CartPackersManifestedForm_Load);
            this.grpCarts.ResumeLayout(false);
            this.grpCarts.PerformLayout();
            this.grpUsersList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinenItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingManifest)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timerApplicationTimeOut;
        private CustomControls.CustomLabel lblHeading;
        private System.Windows.Forms.GroupBox grpCarts;
        private CustomControls.CustomButton btnSelectCustomer;
        private CustomControls.CustomLabel lblNotManifestedNumberOfCarts;
        private CustomControls.CustomLabel lblManifestedNumberOfCarts;
        private CustomControls.CustomLabel lblNotManifested;
        private CustomControls.CustomLabel lblManifested;
        private System.Windows.Forms.GroupBox grpUsersList;
        private CustomControls.CustomDataGridView dgvLinenItems;
        private CustomControls.CustomButton btnCreateDM;
        private CustomControls.CustomDataGridView dgvPendingManifest;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        private CustomControls.CustomButton btnEditCartContents;
    }
}