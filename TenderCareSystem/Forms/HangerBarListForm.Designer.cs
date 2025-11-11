namespace TenderCareSystem.Forms
{
    partial class HangerBarListForm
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
            this.dgvHangerBars = new CustomControls.CustomDataGridView(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.cmdUnlockTransaction = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtHangerID = new System.Windows.Forms.TextBox();
            this.txtCity = new TenderCareSystem.LookupControls.CustomerCityLookupTextbox();
            this.lblLocationSearch = new CustomControls.CustomLabel(this.components);
            this.lblDeliverToName = new CustomControls.CustomLabel(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangerBars)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvHangerBars
            // 
            this.dgvHangerBars.AllowUserToAddRows = false;
            this.dgvHangerBars.AllowUserToDeleteRows = false;
            this.dgvHangerBars.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHangerBars.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvHangerBars.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvHangerBars.Location = new System.Drawing.Point(7, 18);
            this.dgvHangerBars.Margin = new System.Windows.Forms.Padding(4);
            this.dgvHangerBars.Name = "dgvHangerBars";
            this.dgvHangerBars.ReadOnly = true;
            this.dgvHangerBars.RowHeadersVisible = false;
            this.dgvHangerBars.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHangerBars.Size = new System.Drawing.Size(1284, 503);
            this.dgvHangerBars.TabIndex = 0;
            this.dgvHangerBars.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHangerBars_CellDoubleClick);
            this.dgvHangerBars.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvHangerBars_CellMouseDoubleClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvHangerBars);
            this.groupBox1.Location = new System.Drawing.Point(10, 75);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1300, 534);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(474, 24);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 28);
            this.btnCreate.TabIndex = 2;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(582, 24);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 28);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnClose);
            this.groupBox3.Controls.Add(this.cmdUnlockTransaction);
            this.groupBox3.Controls.Add(this.btnView);
            this.groupBox3.Controls.Add(this.btnCreate);
            this.groupBox3.Controls.Add(this.btnEdit);
            this.groupBox3.Location = new System.Drawing.Point(12, 612);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(1298, 65);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(870, 24);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 28);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // cmdUnlockTransaction
            // 
            this.cmdUnlockTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmdUnlockTransaction.Location = new System.Drawing.Point(690, 24);
            this.cmdUnlockTransaction.Margin = new System.Windows.Forms.Padding(4);
            this.cmdUnlockTransaction.Name = "cmdUnlockTransaction";
            this.cmdUnlockTransaction.Size = new System.Drawing.Size(172, 28);
            this.cmdUnlockTransaction.TabIndex = 4;
            this.cmdUnlockTransaction.Text = "&Unlock Transactions";
            this.cmdUnlockTransaction.UseVisualStyleBackColor = true;
            this.cmdUnlockTransaction.Click += new System.EventHandler(this.cmdUnlockTransaction_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(366, 24);
            this.btnView.Margin = new System.Windows.Forms.Padding(4);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(100, 28);
            this.btnView.TabIndex = 3;
            this.btnView.Text = "&View";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtHangerID);
            this.groupBox2.Controls.Add(this.txtCity);
            this.groupBox2.Controls.Add(this.lblLocationSearch);
            this.groupBox2.Controls.Add(this.lblDeliverToName);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(11, 11);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(1299, 63);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filter By";
            // 
            // txtHangerID
            // 
            this.txtHangerID.Location = new System.Drawing.Point(140, 24);
            this.txtHangerID.Name = "txtHangerID";
            this.txtHangerID.Size = new System.Drawing.Size(146, 23);
            this.txtHangerID.TabIndex = 6;
            this.txtHangerID.Leave += new System.EventHandler(this.txtHangerID_Leave);
            // 
            // txtCity
            // 
            this.txtCity.BackColor = System.Drawing.SystemColors.Window;
            this.txtCity.EnsureExists = true;
            this.txtCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCity.IsDropDownPopulated = false;
            this.txtCity.Location = new System.Drawing.Point(400, 25);
            this.txtCity.LookupDropDownSize = new System.Drawing.Size(274, 190);
            this.txtCity.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtCity.LookupParameter = null;
            this.txtCity.Margin = new System.Windows.Forms.Padding(4);
            this.txtCity.MaxLength = 30;
            this.txtCity.MinimumCharsForSearch = 0;
            this.txtCity.Name = "txtCity";
            this.txtCity.ReturnValueColumnIndex = 0;
            this.txtCity.Size = new System.Drawing.Size(264, 23);
            this.txtCity.TabIndex = 5;
            this.txtCity.TabStop = false;
            // 
            // lblLocationSearch
            // 
            this.lblLocationSearch.AutoSize = true;
            this.lblLocationSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLocationSearch.Location = new System.Drawing.Point(322, 27);
            this.lblLocationSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLocationSearch.Name = "lblLocationSearch";
            this.lblLocationSearch.Size = new System.Drawing.Size(73, 18);
            this.lblLocationSearch.TabIndex = 4;
            this.lblLocationSearch.Text = "Location :";
            // 
            // lblDeliverToName
            // 
            this.lblDeliverToName.AutoSize = true;
            this.lblDeliverToName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDeliverToName.Location = new System.Drawing.Point(26, 28);
            this.lblDeliverToName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeliverToName.Name = "lblDeliverToName";
            this.lblDeliverToName.Size = new System.Drawing.Size(109, 18);
            this.lblDeliverToName.TabIndex = 2;
            this.lblDeliverToName.Text = "Hanger Bar ID :";
            // 
            // HangerBarListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1334, 689);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Name = "HangerBarListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hanger Bar";
            this.Load += new System.EventHandler(this.HangerBarForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangerBars)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomDataGridView dgvHangerBars;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControls.CustomButton btnCreate;
        private CustomControls.CustomButton btnEdit;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomLabel lblDeliverToName;
        private CustomControls.CustomLabel lblLocationSearch;
        private CustomControls.CustomButton btnView;
        private CustomControls.CustomButton cmdUnlockTransaction;
        private CustomControls.CustomButton btnClose;
        private LookupControls.CustomerCityLookupTextbox txtCity;
        private System.Windows.Forms.TextBox txtHangerID;
    }
}