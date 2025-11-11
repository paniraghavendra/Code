namespace TenderCareSystem.Forms
{
    partial class CartColorEditorForm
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
            this.btnEditColor = new CustomControls.CustomButton(this.components);
            this.btnEditText = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.grpColor = new System.Windows.Forms.GroupBox();
            this.dgvColors = new CustomControls.CustomDataGridView(this.components);
            this.grpButtons.SuspendLayout();
            this.grpColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvColors)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnEditColor);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnEditText);
            this.grpButtons.Location = new System.Drawing.Point(12, 430);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(403, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(282, 20);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(71, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Close";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnEditColor
            // 
            this.btnEditColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditColor.Location = new System.Drawing.Point(131, 20);
            this.btnEditColor.Name = "btnEditColor";
            this.btnEditColor.Size = new System.Drawing.Size(75, 23);
            this.btnEditColor.TabIndex = 2;
            this.btnEditColor.Text = "&Edit Color";
            this.btnEditColor.Click += new System.EventHandler(this.btnEditColor_Click);
            // 
            // btnEditText
            // 
            this.btnEditText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditText.Location = new System.Drawing.Point(50, 20);
            this.btnEditText.Name = "btnEditText";
            this.btnEditText.Size = new System.Drawing.Size(75, 23);
            this.btnEditText.TabIndex = 1;
            this.btnEditText.Text = "Edit &Text";
            this.btnEditText.Click += new System.EventHandler(this.btnEditText_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(212, 20);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(64, 23);
            this.btnCreate.TabIndex = 3;
            this.btnCreate.Text = "&Create";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // grpColor
            // 
            this.grpColor.Controls.Add(this.dgvColors);
            this.grpColor.Location = new System.Drawing.Point(12, 12);
            this.grpColor.Name = "grpColor";
            this.grpColor.Size = new System.Drawing.Size(403, 412);
            this.grpColor.TabIndex = 0;
            this.grpColor.TabStop = false;
            // 
            // dgvColors
            // 
            this.dgvColors.AllowUserToAddRows = false;
            this.dgvColors.AllowUserToDeleteRows = false;
            this.dgvColors.AllowUserToResizeRows = false;
            this.dgvColors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvColors.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvColors.Location = new System.Drawing.Point(16, 19);
            this.dgvColors.MultiSelect = false;
            this.dgvColors.Name = "dgvColors";
            this.dgvColors.ReadOnly = true;
            this.dgvColors.RowHeadersVisible = false;
            this.dgvColors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvColors.Size = new System.Drawing.Size(370, 378);
            this.dgvColors.TabIndex = 0;
            this.dgvColors.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCustomers_CellMouseDoubleClick);
            // 
            // CartColorEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(428, 497);
            this.Controls.Add(this.grpColor);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartColorEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cart Colors Editor";
            this.Load += new System.EventHandler(this.CartColorEditorForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CartColorEditorForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvColors)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpColor;
        private CustomControls.CustomDataGridView dgvColors;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnEditColor;
        private CustomControls.CustomButton btnEditText;


    }
}