namespace TenderCareSystem.Forms
{
    partial class PrinterNameUpdateForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ComputerNameLbl = new System.Windows.Forms.Label();
            this.SystemPrinterNameLbl = new System.Windows.Forms.Label();
            this.AssignedPrinterNameTxt = new System.Windows.Forms.TextBox();
            this.SavePrinterNameBtn = new System.Windows.Forms.Button();
            this.ClosePrinterUpdateFormBtn = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Computer Name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "System PrinterName :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 111);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(185, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Assigned PrinterName :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.AssignedPrinterNameTxt);
            this.groupBox1.Controls.Add(this.SystemPrinterNameLbl);
            this.groupBox1.Controls.Add(this.ComputerNameLbl);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(469, 167);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // ComputerNameLbl
            // 
            this.ComputerNameLbl.AutoSize = true;
            this.ComputerNameLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComputerNameLbl.Location = new System.Drawing.Point(197, 27);
            this.ComputerNameLbl.Name = "ComputerNameLbl";
            this.ComputerNameLbl.Size = new System.Drawing.Size(53, 20);
            this.ComputerNameLbl.TabIndex = 3;
            this.ComputerNameLbl.Text = "label4";
            // 
            // SystemPrinterNameLbl
            // 
            this.SystemPrinterNameLbl.AutoSize = true;
            this.SystemPrinterNameLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SystemPrinterNameLbl.Location = new System.Drawing.Point(197, 68);
            this.SystemPrinterNameLbl.Name = "SystemPrinterNameLbl";
            this.SystemPrinterNameLbl.Size = new System.Drawing.Size(53, 20);
            this.SystemPrinterNameLbl.TabIndex = 4;
            this.SystemPrinterNameLbl.Text = "label5";
            // 
            // AssignedPrinterNameTxt
            // 
            this.AssignedPrinterNameTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AssignedPrinterNameTxt.Location = new System.Drawing.Point(201, 111);
            this.AssignedPrinterNameTxt.Name = "AssignedPrinterNameTxt";
            this.AssignedPrinterNameTxt.Size = new System.Drawing.Size(248, 27);
            this.AssignedPrinterNameTxt.TabIndex = 5;
            // 
            // SavePrinterNameBtn
            // 
            this.SavePrinterNameBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SavePrinterNameBtn.Location = new System.Drawing.Point(121, 181);
            this.SavePrinterNameBtn.Name = "SavePrinterNameBtn";
            this.SavePrinterNameBtn.Size = new System.Drawing.Size(75, 27);
            this.SavePrinterNameBtn.TabIndex = 4;
            this.SavePrinterNameBtn.Text = "Save";
            this.SavePrinterNameBtn.UseVisualStyleBackColor = true;
            this.SavePrinterNameBtn.Click += new System.EventHandler(this.SavePrinterNameBtn_Click);
            // 
            // ClosePrinterUpdateFormBtn
            // 
            this.ClosePrinterUpdateFormBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClosePrinterUpdateFormBtn.Location = new System.Drawing.Point(206, 181);
            this.ClosePrinterUpdateFormBtn.Name = "ClosePrinterUpdateFormBtn";
            this.ClosePrinterUpdateFormBtn.Size = new System.Drawing.Size(75, 27);
            this.ClosePrinterUpdateFormBtn.TabIndex = 5;
            this.ClosePrinterUpdateFormBtn.Text = "Close";
            this.ClosePrinterUpdateFormBtn.UseVisualStyleBackColor = true;
            this.ClosePrinterUpdateFormBtn.Click += new System.EventHandler(this.ClosePrinterUpdateFormBtn_Click);
            // 
            // PrinterNameUpdateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(479, 220);
            this.Controls.Add(this.ClosePrinterUpdateFormBtn);
            this.Controls.Add(this.SavePrinterNameBtn);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PrinterNameUpdateForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PrinterNameUpdateForm";
            this.Load += new System.EventHandler(this.PrinterNameUpdateForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox AssignedPrinterNameTxt;
        private System.Windows.Forms.Label SystemPrinterNameLbl;
        private System.Windows.Forms.Label ComputerNameLbl;
        private System.Windows.Forms.Button SavePrinterNameBtn;
        private System.Windows.Forms.Button ClosePrinterUpdateFormBtn;
    }
}