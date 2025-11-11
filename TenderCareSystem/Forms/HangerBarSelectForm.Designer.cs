namespace TenderCareSystem.Forms
{
    partial class HangerBarSelectForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvHangerBars = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtHangerBarcodeValue = new System.Windows.Forms.TextBox();
            this.lblTotalHangerBarsWeight = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangerBars)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dgvHangerBars);
            this.panel1.Location = new System.Drawing.Point(12, 102);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(487, 447);
            this.panel1.TabIndex = 0;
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
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Location = new System.Drawing.Point(12, 592);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(487, 51);
            this.groupBox1.TabIndex = 1;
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
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(137, 14);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 32);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtHangerBarcodeValue);
            this.groupBox2.Location = new System.Drawing.Point(13, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(486, 67);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Select Hanger Bar";
            // 
            // txtHangerBarcodeValue
            // 
            this.txtHangerBarcodeValue.Location = new System.Drawing.Point(11, 27);
            this.txtHangerBarcodeValue.Name = "txtHangerBarcodeValue";
            this.txtHangerBarcodeValue.Size = new System.Drawing.Size(227, 22);
            this.txtHangerBarcodeValue.TabIndex = 0;
            this.txtHangerBarcodeValue.Click += new System.EventHandler(this.txtHangerBarValue_Click);
            this.txtHangerBarcodeValue.TextChanged += new System.EventHandler(this.txtHangerBarcodeValue_TextChanged);
            // 
            // lblTotalHangerBarsWeight
            // 
            this.lblTotalHangerBarsWeight.AutoSize = true;
            this.lblTotalHangerBarsWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalHangerBarsWeight.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalHangerBarsWeight.Location = new System.Drawing.Point(195, 569);
            this.lblTotalHangerBarsWeight.Name = "lblTotalHangerBarsWeight";
            this.lblTotalHangerBarsWeight.Size = new System.Drawing.Size(266, 18);
            this.lblTotalHangerBarsWeight.TabIndex = 3;
            this.lblTotalHangerBarsWeight.Text = "Total Hanger bars Weight = 0 Lbs.";
            // 
            // HangerBarSelectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 651);
            this.Controls.Add(this.lblTotalHangerBarsWeight);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Name = "HangerBarSelectForm";
            this.Text = "Hanger Bars";
            this.Load += new System.EventHandler(this.HangerBarSelectForm_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangerBars)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvHangerBars;
        private System.Windows.Forms.TextBox txtHangerBarcodeValue;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblTotalHangerBarsWeight;
    }
}