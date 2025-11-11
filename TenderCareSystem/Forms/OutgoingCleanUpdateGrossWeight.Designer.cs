namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanUpdateGrossWeight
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
            this.grpISCarts = new System.Windows.Forms.GroupBox();
            this.lblNetTotal = new CustomControls.CustomLabel(this.components);
            this.lblTareTotal = new CustomControls.CustomLabel(this.components);
            this.lblGrossTotal = new CustomControls.CustomLabel(this.components);
            this.lblTotals = new CustomControls.CustomLabel(this.components);
            this.dgvGrossWtCarts = new CustomControls.CustomDataGridView(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.customButton1 = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.grpISCarts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrossWtCarts)).BeginInit();
            this.SuspendLayout();
            // 
            // grpISCarts
            // 
            this.grpISCarts.Controls.Add(this.lblNetTotal);
            this.grpISCarts.Controls.Add(this.lblTareTotal);
            this.grpISCarts.Controls.Add(this.lblGrossTotal);
            this.grpISCarts.Controls.Add(this.lblTotals);
            this.grpISCarts.Controls.Add(this.dgvGrossWtCarts);
            this.grpISCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpISCarts.Location = new System.Drawing.Point(4, 48);
            this.grpISCarts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpISCarts.Name = "grpISCarts";
            this.grpISCarts.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpISCarts.Size = new System.Drawing.Size(1028, 330);
            this.grpISCarts.TabIndex = 5;
            this.grpISCarts.TabStop = false;
            this.grpISCarts.Text = "Carts";
            // 
            // lblNetTotal
            // 
            this.lblNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetTotal.Location = new System.Drawing.Point(952, 411);
            this.lblNetTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNetTotal.Name = "lblNetTotal";
            this.lblNetTotal.Size = new System.Drawing.Size(85, 18);
            this.lblNetTotal.TabIndex = 26;
            this.lblNetTotal.Text = "0";
            this.lblNetTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTareTotal
            // 
            this.lblTareTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTareTotal.Location = new System.Drawing.Point(869, 411);
            this.lblTareTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTareTotal.Name = "lblTareTotal";
            this.lblTareTotal.Size = new System.Drawing.Size(60, 18);
            this.lblTareTotal.TabIndex = 25;
            this.lblTareTotal.Text = "0";
            this.lblTareTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblTareTotal.Visible = false;
            // 
            // lblGrossTotal
            // 
            this.lblGrossTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrossTotal.Location = new System.Drawing.Point(777, 411);
            this.lblGrossTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrossTotal.Name = "lblGrossTotal";
            this.lblGrossTotal.Size = new System.Drawing.Size(84, 18);
            this.lblGrossTotal.TabIndex = 24;
            this.lblGrossTotal.Text = "0";
            this.lblGrossTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTotals
            // 
            this.lblTotals.AutoSize = true;
            this.lblTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotals.Location = new System.Drawing.Point(661, 411);
            this.lblTotals.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotals.Name = "lblTotals";
            this.lblTotals.Size = new System.Drawing.Size(76, 18);
            this.lblTotals.TabIndex = 23;
            this.lblTotals.Text = "Totals ->";
            // 
            // dgvGrossWtCarts
            // 
            this.dgvGrossWtCarts.AllowUserToAddRows = false;
            this.dgvGrossWtCarts.AllowUserToDeleteRows = false;
            this.dgvGrossWtCarts.AllowUserToResizeRows = false;
            this.dgvGrossWtCarts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGrossWtCarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvGrossWtCarts.Location = new System.Drawing.Point(8, 24);
            this.dgvGrossWtCarts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvGrossWtCarts.MultiSelect = false;
            this.dgvGrossWtCarts.Name = "dgvGrossWtCarts";
            this.dgvGrossWtCarts.ReadOnly = true;
            this.dgvGrossWtCarts.RowHeadersVisible = false;
            this.dgvGrossWtCarts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrossWtCarts.Size = new System.Drawing.Size(1012, 299);
            this.dgvGrossWtCarts.TabIndex = 0;
            this.dgvGrossWtCarts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrossWtCarts_CellContentClick);
            this.dgvGrossWtCarts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrossWtCarts_CellDoubleClick);
            this.dgvGrossWtCarts.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvGrossWtCarts_CellMouseClick);
            this.dgvGrossWtCarts.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrossWtCarts_CellValueChanged);
            this.dgvGrossWtCarts.Leave += new System.EventHandler(this.dgvGrossWtCarts_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(700, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(314, 17);
            this.label1.TabIndex = 8;
            this.label1.Text = "Highlight a cart to change its gross weight";
            // 
            // customButton1
            // 
            this.customButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customButton1.Location = new System.Drawing.Point(477, 400);
            this.customButton1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.customButton1.Name = "customButton1";
            this.customButton1.Size = new System.Drawing.Size(136, 28);
            this.customButton1.TabIndex = 7;
            this.customButton1.Text = "&Close";
            this.customButton1.Click += new System.EventHandler(this.customButton1_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(313, 400);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(136, 28);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // OutgoingCleanUpdateGrossWeight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 443);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.customButton1);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.grpISCarts);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "OutgoingCleanUpdateGrossWeight";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit";
            this.Load += new System.EventHandler(this.OutgoingCleanUpdateGrossWeight_Load);
            this.grpISCarts.ResumeLayout(false);
            this.grpISCarts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrossWtCarts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpISCarts;
        private CustomControls.CustomLabel lblNetTotal;
        private CustomControls.CustomLabel lblTareTotal;
        private CustomControls.CustomLabel lblGrossTotal;
        private CustomControls.CustomLabel lblTotals;
        private CustomControls.CustomDataGridView dgvGrossWtCarts;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton customButton1;
        private System.Windows.Forms.Label label1;
    }
}