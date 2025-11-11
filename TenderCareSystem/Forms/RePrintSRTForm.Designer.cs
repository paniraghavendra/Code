namespace TenderCareSystem.Forms
{
    partial class RePrintSRTForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvData = new CustomControls.CustomDataGridView(this.components);
            this.RePrint = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OCN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PlantId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PlantName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HumanReadableCartID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GrossWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TareWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NetWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateTimeProcessed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CCTNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvData);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(851, 327);
            this.panel1.TabIndex = 1;
            // 
            // dgvData
            // 
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.RePrint,
            this.ID,
            this.OCN,
            this.PlantId,
            this.CustomerID,
            this.PlantName,
            this.CustomerName,
            this.HumanReadableCartID,
            this.GrossWeight,
            this.TareWeight,
            this.NetWeight,
            this.UserName,
            this.DateTimeProcessed,
            this.CartColor,
            this.CCTNumber});
            this.dgvData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvData.Location = new System.Drawing.Point(4, 3);
            this.dgvData.MultiSelect = false;
            this.dgvData.Name = "dgvData";
            this.dgvData.ReadOnly = true;
            this.dgvData.RowHeadersVisible = false;
            this.dgvData.RowTemplate.Height = 24;
            this.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvData.Size = new System.Drawing.Size(844, 321);
            this.dgvData.TabIndex = 0;
            this.dgvData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvData_CellContentClick);
            // 
            // RePrint
            // 
            this.RePrint.HeaderText = "Re-Print";
            this.RePrint.Name = "RePrint";
            this.RePrint.ReadOnly = true;
            this.RePrint.Text = "Re-Print";
            this.RePrint.ToolTipText = "Re-Print";
            this.RePrint.UseColumnTextForButtonValue = true;
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Visible = false;
            // 
            // OCN
            // 
            this.OCN.HeaderText = "OutgoingCleanNumber";
            this.OCN.Name = "OCN";
            this.OCN.ReadOnly = true;
            this.OCN.Visible = false;
            // 
            // PlantId
            // 
            this.PlantId.HeaderText = "Plant Id";
            this.PlantId.Name = "PlantId";
            this.PlantId.ReadOnly = true;
            this.PlantId.Visible = false;
            // 
            // CustomerID
            // 
            this.CustomerID.HeaderText = "CustomerID";
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.ReadOnly = true;
            this.CustomerID.Visible = false;
            // 
            // PlantName
            // 
            this.PlantName.HeaderText = "PlantName";
            this.PlantName.Name = "PlantName";
            this.PlantName.ReadOnly = true;
            // 
            // CustomerName
            // 
            this.CustomerName.HeaderText = "Customer";
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.ReadOnly = true;
            // 
            // HumanReadableCartID
            // 
            this.HumanReadableCartID.HeaderText = "Cart ID";
            this.HumanReadableCartID.Name = "HumanReadableCartID";
            this.HumanReadableCartID.ReadOnly = true;
            // 
            // GrossWeight
            // 
            this.GrossWeight.HeaderText = "Gross Weight";
            this.GrossWeight.Name = "GrossWeight";
            this.GrossWeight.ReadOnly = true;
            // 
            // TareWeight
            // 
            this.TareWeight.HeaderText = "Tare Weight";
            this.TareWeight.Name = "TareWeight";
            this.TareWeight.ReadOnly = true;
            // 
            // NetWeight
            // 
            this.NetWeight.HeaderText = "Net Weight";
            this.NetWeight.Name = "NetWeight";
            this.NetWeight.ReadOnly = true;
            // 
            // UserName
            // 
            this.UserName.HeaderText = "Weightmaster";
            this.UserName.Name = "UserName";
            this.UserName.ReadOnly = true;
            // 
            // DateTimeProcessed
            // 
            this.DateTimeProcessed.HeaderText = "Date Time Processed";
            this.DateTimeProcessed.Name = "DateTimeProcessed";
            this.DateTimeProcessed.ReadOnly = true;
            // 
            // CartColor
            // 
            this.CartColor.HeaderText = "Cart Color";
            this.CartColor.Name = "CartColor";
            this.CartColor.ReadOnly = true;
            // 
            // CCTNumber
            // 
            this.CCTNumber.HeaderText = "CCT Number";
            this.CCTNumber.Name = "CCTNumber";
            this.CCTNumber.ReadOnly = true;
            // 
            // RePrintSRTForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(875, 351);
            this.Controls.Add(this.panel1);
            this.Name = "RePrintSRTForm";
            this.Text = "Re Print SRT";
            this.Load += new System.EventHandler(this.RePrintSRTForm_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private CustomControls.CustomDataGridView dgvData;
        private System.Windows.Forms.DataGridViewButtonColumn RePrint;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn OCN;
        private System.Windows.Forms.DataGridViewTextBoxColumn PlantId;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PlantName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn HumanReadableCartID;
        private System.Windows.Forms.DataGridViewTextBoxColumn GrossWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn TareWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn NetWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateTimeProcessed;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn CCTNumber;
    }
}