namespace TenderCareSystem.Forms
{
    partial class HangerBarViewForm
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
            this.lblTotalHangerBarsWeight = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtHangerBarcodeValue = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvHangerBars = new System.Windows.Forms.DataGridView();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangerBars)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTotalHangerBarsWeight
            // 
            this.lblTotalHangerBarsWeight.AutoSize = true;
            this.lblTotalHangerBarsWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalHangerBarsWeight.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalHangerBarsWeight.Location = new System.Drawing.Point(192, 571);
            this.lblTotalHangerBarsWeight.Name = "lblTotalHangerBarsWeight";
            this.lblTotalHangerBarsWeight.Size = new System.Drawing.Size(266, 18);
            this.lblTotalHangerBarsWeight.TabIndex = 7;
            this.lblTotalHangerBarsWeight.Text = "Total Hanger bars Weight = 0 Lbs.";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtHangerBarcodeValue);
            this.groupBox2.Enabled = false;
            this.groupBox2.Location = new System.Drawing.Point(10, 15);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(486, 67);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Select Hanger Bar";
            // 
            // txtHangerBarcodeValue
            // 
            this.txtHangerBarcodeValue.Location = new System.Drawing.Point(11, 26);
            this.txtHangerBarcodeValue.Name = "txtHangerBarcodeValue";
            this.txtHangerBarcodeValue.Size = new System.Drawing.Size(227, 22);
            this.txtHangerBarcodeValue.TabIndex = 0;
            this.txtHangerBarcodeValue.TextChanged += new System.EventHandler(this.txtHangerBarcodeValue_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Enabled = false;
            this.groupBox1.Location = new System.Drawing.Point(9, 594);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(487, 51);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(252, 14);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(91, 32);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(137, 14);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 32);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dgvHangerBars);
            this.panel1.Location = new System.Drawing.Point(9, 104);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(487, 447);
            this.panel1.TabIndex = 4;
            // 
            // dgvHangerBars
            // 
            this.dgvHangerBars.AllowUserToAddRows = false;
            this.dgvHangerBars.AllowUserToDeleteRows = false;
            this.dgvHangerBars.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHangerBars.Location = new System.Drawing.Point(3, 3);
            this.dgvHangerBars.Name = "dgvHangerBars";
            this.dgvHangerBars.RowHeadersVisible = false;
            this.dgvHangerBars.RowTemplate.Height = 24;
            this.dgvHangerBars.Size = new System.Drawing.Size(479, 439);
            this.dgvHangerBars.TabIndex = 0;
            // 
            // HangerBarViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(505, 660);
            this.Controls.Add(this.lblTotalHangerBarsWeight);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Name = "HangerBarViewForm";
            this.Text = "Hanger Bar View";
            this.Load += new System.EventHandler(this.HangerBarViewForm_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangerBars)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalHangerBarsWeight;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtHangerBarcodeValue;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvHangerBars;
    }
}