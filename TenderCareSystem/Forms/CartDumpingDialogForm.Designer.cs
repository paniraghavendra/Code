namespace TenderCareSystem.Forms
{
    partial class CartDumpingDialogForm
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
            this.lblScaledIn = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblDumped = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblNetWt = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCostCenter = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCartId = new System.Windows.Forms.Label();
            this.lblSRTNumber = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPickUp = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblPickUp);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblScaledIn);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.lblDumped);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblNetWt);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblCostCenter);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lblCustomerName);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblCartId);
            this.panel1.Controls.Add(this.lblSRTNumber);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(11, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(515, 374);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblScaledIn
            // 
            this.lblScaledIn.AutoSize = true;
            this.lblScaledIn.Location = new System.Drawing.Point(197, 284);
            this.lblScaledIn.Name = "lblScaledIn";
            this.lblScaledIn.Size = new System.Drawing.Size(40, 17);
            this.lblScaledIn.TabIndex = 13;
            this.lblScaledIn.Text = "Plant";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(91, 284);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(86, 17);
            this.label9.TabIndex = 12;
            this.label9.Text = "Scaled-In :";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // lblDumped
            // 
            this.lblDumped.AutoSize = true;
            this.lblDumped.Location = new System.Drawing.Point(197, 326);
            this.lblDumped.Name = "lblDumped";
            this.lblDumped.Size = new System.Drawing.Size(40, 17);
            this.lblDumped.TabIndex = 11;
            this.lblDumped.Text = "Plant";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(95, 326);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 17);
            this.label5.TabIndex = 10;
            this.label5.Text = "Dumped :";
            // 
            // lblNetWt
            // 
            this.lblNetWt.AutoSize = true;
            this.lblNetWt.Location = new System.Drawing.Point(197, 203);
            this.lblNetWt.Name = "lblNetWt";
            this.lblNetWt.Size = new System.Drawing.Size(47, 17);
            this.lblNetWt.TabIndex = 9;
            this.lblNetWt.Text = "0 Lbs.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(100, 203);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 17);
            this.label3.TabIndex = 8;
            this.label3.Text = "Net Wt. :";
            // 
            // lblCostCenter
            // 
            this.lblCostCenter.AutoSize = true;
            this.lblCostCenter.Location = new System.Drawing.Point(197, 161);
            this.lblCostCenter.Name = "lblCostCenter";
            this.lblCostCenter.Size = new System.Drawing.Size(82, 17);
            this.lblCostCenter.TabIndex = 7;
            this.lblCostCenter.Text = "Cost Center";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(71, 161);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 17);
            this.label7.TabIndex = 6;
            this.label7.Text = "Cost Center :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(89, 119);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 17);
            this.label6.TabIndex = 5;
            this.label6.Text = "Customer :";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(197, 119);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(109, 17);
            this.lblCustomerName.TabIndex = 4;
            this.lblCustomerName.Text = "Customer Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(108, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Cart Id :";
            // 
            // lblCartId
            // 
            this.lblCartId.AutoSize = true;
            this.lblCartId.Location = new System.Drawing.Point(197, 78);
            this.lblCartId.Name = "lblCartId";
            this.lblCartId.Size = new System.Drawing.Size(49, 17);
            this.lblCartId.TabIndex = 2;
            this.lblCartId.Text = "Cart Id";
            // 
            // lblSRTNumber
            // 
            this.lblSRTNumber.AutoSize = true;
            this.lblSRTNumber.Location = new System.Drawing.Point(197, 36);
            this.lblSRTNumber.Name = "lblSRTNumber";
            this.lblSRTNumber.Size = new System.Drawing.Size(49, 17);
            this.lblSRTNumber.TabIndex = 1;
            this.lblSRTNumber.Text = "SRT - ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(125, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "SRT :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(86, 244);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 17);
            this.label2.TabIndex = 14;
            this.label2.Text = "Picked Up :";
            // 
            // lblPickUp
            // 
            this.lblPickUp.AutoSize = true;
            this.lblPickUp.Location = new System.Drawing.Point(197, 244);
            this.lblPickUp.Name = "lblPickUp";
            this.lblPickUp.Size = new System.Drawing.Size(40, 17);
            this.lblPickUp.TabIndex = 15;
            this.lblPickUp.Text = "Plant";
            // 
            // CartDumpingDialogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(541, 395);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "CartDumpingDialogForm";
            this.Text = "Cart Dumping ";
            this.Load += new System.EventHandler(this.CartDumpingDialogForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblCostCenter;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCartId;
        private System.Windows.Forms.Label lblSRTNumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblNetWt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblScaledIn;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblDumped;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPickUp;
    }
}