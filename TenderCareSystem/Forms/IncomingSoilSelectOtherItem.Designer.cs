namespace TenderCareSystem.Forms
{
    partial class IncomingSoilSelectOtherItem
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboOthertems = new CustomControls.CustomComboBox(this.components);
            this.txtItemGrossWt = new CustomControls.CustomNumericTextBox(this.components);
            this.lblMandSignGrossWt = new CustomControls.CustomLabel(this.components);
            this.lblGrossWt = new CustomControls.CustomLabel(this.components);
            this.lblLinenItem = new CustomControls.CustomLabel(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboOthertems);
            this.groupBox1.Controls.Add(this.txtItemGrossWt);
            this.groupBox1.Controls.Add(this.lblMandSignGrossWt);
            this.groupBox1.Controls.Add(this.lblGrossWt);
            this.groupBox1.Controls.Add(this.lblLinenItem);
            this.groupBox1.Location = new System.Drawing.Point(11, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(505, 136);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // cboOthertems
            // 
            this.cboOthertems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOthertems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboOthertems.FormattingEnabled = true;
            this.cboOthertems.Items.AddRange(new object[] {
            "--Please select item type--",
            "DISCARD",
            "STAINS",
            "TRASH",
            "OTHER"});
            this.cboOthertems.Location = new System.Drawing.Point(214, 24);
            this.cboOthertems.Margin = new System.Windows.Forms.Padding(4);
            this.cboOthertems.Name = "cboOthertems";
            this.cboOthertems.Size = new System.Drawing.Size(281, 26);
            this.cboOthertems.TabIndex = 52;
            // 
            // txtItemGrossWt
            // 
            this.txtItemGrossWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemGrossWt.Location = new System.Drawing.Point(215, 83);
            this.txtItemGrossWt.Margin = new System.Windows.Forms.Padding(4);
            this.txtItemGrossWt.Name = "txtItemGrossWt";
            this.txtItemGrossWt.Size = new System.Drawing.Size(148, 23);
            this.txtItemGrossWt.TabIndex = 51;
            this.txtItemGrossWt.Text = "0";
            this.txtItemGrossWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblMandSignGrossWt
            // 
            this.lblMandSignGrossWt.AutoSize = true;
            this.lblMandSignGrossWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMandSignGrossWt.ForeColor = System.Drawing.Color.Red;
            this.lblMandSignGrossWt.Location = new System.Drawing.Point(187, 83);
            this.lblMandSignGrossWt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMandSignGrossWt.Name = "lblMandSignGrossWt";
            this.lblMandSignGrossWt.Size = new System.Drawing.Size(20, 25);
            this.lblMandSignGrossWt.TabIndex = 50;
            this.lblMandSignGrossWt.Text = "*";
            // 
            // lblGrossWt
            // 
            this.lblGrossWt.AutoSize = true;
            this.lblGrossWt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrossWt.Location = new System.Drawing.Point(21, 80);
            this.lblGrossWt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrossWt.Name = "lblGrossWt";
            this.lblGrossWt.Size = new System.Drawing.Size(164, 24);
            this.lblGrossWt.TabIndex = 49;
            this.lblGrossWt.Text = "Enter Gross wt. :";
            // 
            // lblLinenItem
            // 
            this.lblLinenItem.AutoSize = true;
            this.lblLinenItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLinenItem.Location = new System.Drawing.Point(21, 31);
            this.lblLinenItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLinenItem.Name = "lblLinenItem";
            this.lblLinenItem.Size = new System.Drawing.Size(61, 24);
            this.lblLinenItem.TabIndex = 48;
            this.lblLinenItem.Text = "Item: ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.btnOk);
            this.groupBox2.Location = new System.Drawing.Point(11, 153);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(505, 65);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(309, 22);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 30);
            this.button2.TabIndex = 1;
            this.button2.Text = "Cancel";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(213, 22);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 30);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.button1_Click);
            // 
            // IncomingSoilSelectOtherItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(527, 227);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "IncomingSoilSelectOtherItem";
            this.Text = "Incoming Soil [Other Item]";
            this.Load += new System.EventHandler(this.IncomingSoilSelectOtherItem_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomComboBox cboOthertems;
        private CustomControls.CustomNumericTextBox txtItemGrossWt;
        private CustomControls.CustomLabel lblMandSignGrossWt;
        private CustomControls.CustomLabel lblGrossWt;
        private CustomControls.CustomLabel lblLinenItem;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnOk;

    }
}