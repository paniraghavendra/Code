namespace TenderCareSystem.Forms
{
    partial class OtherLinenDialogForm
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
            this.customLabel4 = new CustomControls.CustomLabel(this.components);
            this.customTextbox1 = new CustomControls.CustomTextbox(this.components);
            this.customLabel3 = new CustomControls.CustomLabel(this.components);
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.txtWeight = new CustomControls.CustomTextbox(this.components);
            this.customComboBox1 = new CustomControls.CustomComboBox(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.textSRTBarcode = new CustomControls.CustomTextbox(this.components);
            this.customLabel8 = new CustomControls.CustomLabel(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.customButton1 = new CustomControls.CustomButton(this.components);
            this.btnUpdate = new CustomControls.CustomButton(this.components);
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.customLabel4);
            this.panel1.Controls.Add(this.customTextbox1);
            this.panel1.Controls.Add(this.customLabel3);
            this.panel1.Controls.Add(this.customLabel2);
            this.panel1.Controls.Add(this.txtWeight);
            this.panel1.Controls.Add(this.customComboBox1);
            this.panel1.Controls.Add(this.customLabel1);
            this.panel1.Controls.Add(this.textSRTBarcode);
            this.panel1.Controls.Add(this.customLabel8);
            this.panel1.Location = new System.Drawing.Point(13, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(468, 196);
            this.panel1.TabIndex = 0;
            // 
            // customLabel4
            // 
            this.customLabel4.AutoSize = true;
            this.customLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel4.Location = new System.Drawing.Point(312, 94);
            this.customLabel4.Name = "customLabel4";
            this.customLabel4.Size = new System.Drawing.Size(30, 15);
            this.customLabel4.TabIndex = 96;
            this.customLabel4.Text = "Lbs.";
            // 
            // customTextbox1
            // 
            this.customTextbox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customTextbox1.Location = new System.Drawing.Point(138, 126);
            this.customTextbox1.Margin = new System.Windows.Forms.Padding(0);
            this.customTextbox1.MaxLength = 10000;
            this.customTextbox1.Multiline = true;
            this.customTextbox1.Name = "customTextbox1";
            this.customTextbox1.Size = new System.Drawing.Size(309, 57);
            this.customTextbox1.TabIndex = 95;
            // 
            // customLabel3
            // 
            this.customLabel3.AutoSize = true;
            this.customLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel3.Location = new System.Drawing.Point(55, 133);
            this.customLabel3.Name = "customLabel3";
            this.customLabel3.Size = new System.Drawing.Size(75, 15);
            this.customLabel3.TabIndex = 94;
            this.customLabel3.Text = "Description :";
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel2.Location = new System.Drawing.Point(54, 96);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(76, 15);
            this.customLabel2.TabIndex = 93;
            this.customLabel2.Text = "Net Weight  :";
            // 
            // txtWeight
            // 
            this.txtWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWeight.Location = new System.Drawing.Point(138, 91);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(0);
            this.txtWeight.MaxLength = 5;
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(169, 21);
            this.txtWeight.TabIndex = 92;
            this.txtWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customComboBox1
            // 
            this.customComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.customComboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customComboBox1.FormattingEnabled = true;
            this.customComboBox1.Items.AddRange(new object[] {
            "Type 1",
            "Type 2",
            "Type 3"});
            this.customComboBox1.Location = new System.Drawing.Point(138, 54);
            this.customComboBox1.Name = "customComboBox1";
            this.customComboBox1.Size = new System.Drawing.Size(169, 23);
            this.customComboBox1.TabIndex = 91;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(91, 59);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(39, 15);
            this.customLabel1.TabIndex = 90;
            this.customLabel1.Text = "Type :";
            // 
            // textSRTBarcode
            // 
            this.textSRTBarcode.Enabled = false;
            this.textSRTBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.textSRTBarcode.Location = new System.Drawing.Point(138, 19);
            this.textSRTBarcode.Margin = new System.Windows.Forms.Padding(0);
            this.textSRTBarcode.MaxLength = 15;
            this.textSRTBarcode.Name = "textSRTBarcode";
            this.textSRTBarcode.Size = new System.Drawing.Size(169, 21);
            this.textSRTBarcode.TabIndex = 86;
            this.textSRTBarcode.Text = "9998";
            this.textSRTBarcode.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // customLabel8
            // 
            this.customLabel8.AutoSize = true;
            this.customLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel8.Location = new System.Drawing.Point(41, 22);
            this.customLabel8.Name = "customLabel8";
            this.customLabel8.Size = new System.Drawing.Size(89, 15);
            this.customLabel8.TabIndex = 87;
            this.customLabel8.Text = "Cart / Bag Id # :";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.customButton1);
            this.panel2.Controls.Add(this.btnUpdate);
            this.panel2.Location = new System.Drawing.Point(13, 215);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(468, 45);
            this.panel2.TabIndex = 96;
            // 
            // customButton1
            // 
            this.customButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customButton1.Location = new System.Drawing.Point(249, 12);
            this.customButton1.Name = "customButton1";
            this.customButton1.Size = new System.Drawing.Size(86, 23);
            this.customButton1.TabIndex = 90;
            this.customButton1.Text = "&Cancel";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUpdate.Location = new System.Drawing.Point(138, 12);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(86, 23);
            this.btnUpdate.TabIndex = 89;
            this.btnUpdate.Text = "&Save";
            // 
            // OtherLinenDialogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(493, 272);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "OtherLinenDialogForm";
            this.Text = "Other Linen Item";
            this.Load += new System.EventHandler(this.OtherLinenDialogForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private CustomControls.CustomTextbox textSRTBarcode;
        private CustomControls.CustomLabel customLabel8;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomComboBox customComboBox1;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomTextbox txtWeight;
        private CustomControls.CustomLabel customLabel3;
        private CustomControls.CustomTextbox customTextbox1;
        private System.Windows.Forms.Panel panel2;
        private CustomControls.CustomButton customButton1;
        private CustomControls.CustomButton btnUpdate;
        private CustomControls.CustomLabel customLabel4;
    }
}