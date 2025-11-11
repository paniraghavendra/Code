namespace TenderCareSystem.Forms
{
    partial class ChemicalsForm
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
            this.cboUnitType = new CustomControls.CustomComboBox(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.txtChemicalCost = new CustomControls.CustomDecimalTextBox(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.cboChemicalType = new CustomControls.CustomComboBox(this.components);
            this.customLabel10 = new CustomControls.CustomLabel(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.txtChemicalName = new CustomControls.CustomTextbox(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.customButton2 = new CustomControls.CustomButton(this.components);
            this.btnSave = new CustomControls.CustomButton(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboUnitType);
            this.groupBox1.Controls.Add(this.customLabel1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtChemicalCost);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cboChemicalType);
            this.groupBox1.Controls.Add(this.customLabel10);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtChemicalName);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(446, 241);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // cboUnitType
            // 
            this.cboUnitType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnitType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboUnitType.FormattingEnabled = true;
            this.cboUnitType.Items.AddRange(new object[] {
            "--Select Unit of measure--",
            "Ounce",
            "Gallon",
            "lb"});
            this.cboUnitType.Location = new System.Drawing.Point(157, 136);
            this.cboUnitType.Name = "cboUnitType";
            this.cboUnitType.Size = new System.Drawing.Size(144, 23);
            this.cboUnitType.TabIndex = 45;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(42, 137);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(100, 15);
            this.customLabel1.TabIndex = 44;
            this.customLabel1.Text = "Unit of Measure :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(262, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 43;
            this.label3.Text = "(in $ dollars)";
            // 
            // txtChemicalCost
            // 
            this.txtChemicalCost.Location = new System.Drawing.Point(157, 180);
            this.txtChemicalCost.Name = "txtChemicalCost";
            this.txtChemicalCost.Size = new System.Drawing.Size(100, 20);
            this.txtChemicalCost.TabIndex = 42;
            this.txtChemicalCost.Text = "0.00";
            this.txtChemicalCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 188);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 41;
            this.label2.Text = "Cost :";
            // 
            // cboChemicalType
            // 
            this.cboChemicalType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChemicalType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboChemicalType.FormattingEnabled = true;
            this.cboChemicalType.Items.AddRange(new object[] {
            "--Select Chemical Type--",
            "Type 1",
            "Type 2",
            "Type 3"});
            this.cboChemicalType.Location = new System.Drawing.Point(157, 90);
            this.cboChemicalType.Name = "cboChemicalType";
            this.cboChemicalType.Size = new System.Drawing.Size(144, 23);
            this.cboChemicalType.TabIndex = 40;
            // 
            // customLabel10
            // 
            this.customLabel10.AutoSize = true;
            this.customLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel10.Location = new System.Drawing.Point(42, 91);
            this.customLabel10.Name = "customLabel10";
            this.customLabel10.Size = new System.Drawing.Size(94, 15);
            this.customLabel10.TabIndex = 39;
            this.customLabel10.Text = "Chemical Type :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Chemical Name :";
            // 
            // txtChemicalName
            // 
            this.txtChemicalName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtChemicalName.Location = new System.Drawing.Point(157, 40);
            this.txtChemicalName.Margin = new System.Windows.Forms.Padding(0);
            this.txtChemicalName.Name = "txtChemicalName";
            this.txtChemicalName.Size = new System.Drawing.Size(257, 21);
            this.txtChemicalName.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.customButton2);
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Location = new System.Drawing.Point(12, 259);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(446, 41);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // customButton2
            // 
            this.customButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customButton2.Location = new System.Drawing.Point(234, 12);
            this.customButton2.Name = "customButton2";
            this.customButton2.Size = new System.Drawing.Size(75, 23);
            this.customButton2.TabIndex = 1;
            this.customButton2.Text = "Cancel";
            this.customButton2.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSave.Location = new System.Drawing.Point(146, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ChemicalsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 312);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "ChemicalsForm";
            this.Text = "Chemicals";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControls.CustomTextbox txtChemicalName;
        private System.Windows.Forms.Label label1;
        private CustomControls.CustomComboBox cboChemicalType;
        private CustomControls.CustomLabel customLabel10;
        private System.Windows.Forms.Label label2;
        private CustomControls.CustomDecimalTextBox txtChemicalCost;
        private CustomControls.CustomButton customButton2;
        private CustomControls.CustomButton btnSave;
        private System.Windows.Forms.Label label3;
        private CustomControls.CustomComboBox cboUnitType;
        private CustomControls.CustomLabel customLabel1;
    }
}