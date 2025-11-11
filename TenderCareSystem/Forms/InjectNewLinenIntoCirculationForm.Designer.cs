namespace TenderCareSystem.Forms
{
    partial class InjectNewLinenIntoCirculationForm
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
            this.txtQuantity = new CustomControls.CustomTextbox(this.components);
            this.txtWeight = new CustomControls.CustomTextbox(this.components);
            this.lblNotes = new CustomControls.CustomLabel(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.lblQuantity = new CustomControls.CustomLabel(this.components);
            this.lblWeight = new CustomControls.CustomLabel(this.components);
            this.lblItem = new CustomControls.CustomLabel(this.components);
            this.grpInjectNewLinenIntoCirculation = new System.Windows.Forms.GroupBox();
            this.txtNotes = new CustomControls.CustomTextbox(this.components);
            this.lblMessage2 = new CustomControls.CustomLabel(this.components);
            this.lblMessage1 = new CustomControls.CustomLabel(this.components);
            this.grpQuantityBy = new System.Windows.Forms.GroupBox();
            this.rdoCount = new CustomControls.CustomRadioButton(this.components);
            this.rdoWeight = new CustomControls.CustomRadioButton(this.components);
            this.lblQuantityBy = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.cboItem = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.grpInjectNewLinenIntoCirculation.SuspendLayout();
            this.grpQuantityBy.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtQuantity.Location = new System.Drawing.Point(313, 147);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(111, 21);
            this.txtQuantity.TabIndex = 11;
            // 
            // txtWeight
            // 
            this.txtWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWeight.Location = new System.Drawing.Point(93, 147);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(0);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(111, 21);
            this.txtWeight.TabIndex = 9;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNotes.Location = new System.Drawing.Point(42, 189);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 15);
            this.lblNotes.TabIndex = 12;
            this.lblNotes.Text = "Notes :";
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(140, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            //this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantity.Location = new System.Drawing.Point(277, 150);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(33, 15);
            this.lblQuantity.TabIndex = 10;
            this.lblQuantity.Text = "Qty. :";
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWeight.Location = new System.Drawing.Point(57, 147);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(30, 15);
            this.lblWeight.TabIndex = 8;
            this.lblWeight.Text = "Wt. :";
            // 
            // lblItem
            // 
            this.lblItem.AutoSize = true;
            this.lblItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItem.Location = new System.Drawing.Point(50, 63);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(37, 15);
            this.lblItem.TabIndex = 4;
            this.lblItem.Text = "Item :";
            // 
            // grpInjectNewLinenIntoCirculation
            // 
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.txtNotes);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.lblMessage2);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.lblMessage1);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.grpQuantityBy);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.lblQuantityBy);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.cboCustomer);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.cboItem);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.txtQuantity);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.txtWeight);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.lblNotes);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.lblQuantity);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.lblWeight);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.lblItem);
            this.grpInjectNewLinenIntoCirculation.Controls.Add(this.lblCustomer);
            this.grpInjectNewLinenIntoCirculation.Location = new System.Drawing.Point(12, 12);
            this.grpInjectNewLinenIntoCirculation.Name = "grpInjectNewLinenIntoCirculation";
            this.grpInjectNewLinenIntoCirculation.Size = new System.Drawing.Size(442, 349);
            this.grpInjectNewLinenIntoCirculation.TabIndex = 0;
            this.grpInjectNewLinenIntoCirculation.TabStop = false;
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotes.Location = new System.Drawing.Point(93, 186);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(0);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(331, 122);
            this.txtNotes.TabIndex = 13;
            // 
            // lblMessage2
            // 
            this.lblMessage2.AutoSize = true;
            this.lblMessage2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblMessage2.Location = new System.Drawing.Point(382, 320);
            this.lblMessage2.Name = "lblMessage2";
            this.lblMessage2.Size = new System.Drawing.Size(33, 15);
            this.lblMessage2.TabIndex = 15;
            this.lblMessage2.Text = "<N>";
            // 
            // lblMessage1
            // 
            this.lblMessage1.AutoSize = true;
            this.lblMessage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblMessage1.Location = new System.Drawing.Point(27, 320);
            this.lblMessage1.Name = "lblMessage1";
            this.lblMessage1.Size = new System.Drawing.Size(349, 15);
            this.lblMessage1.TabIndex = 14;
            this.lblMessage1.Text = "Maximum Number Of Item That Can Be Injected Are  :";
            // 
            // grpQuantityBy
            // 
            this.grpQuantityBy.Controls.Add(this.rdoCount);
            this.grpQuantityBy.Controls.Add(this.rdoWeight);
            this.grpQuantityBy.Location = new System.Drawing.Point(93, 88);
            this.grpQuantityBy.Name = "grpQuantityBy";
            this.grpQuantityBy.Size = new System.Drawing.Size(155, 43);
            this.grpQuantityBy.TabIndex = 7;
            this.grpQuantityBy.TabStop = false;
            // 
            // rdoCount
            // 
            this.rdoCount.AutoSize = true;
            this.rdoCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoCount.Location = new System.Drawing.Point(89, 15);
            this.rdoCount.Name = "rdoCount";
            this.rdoCount.Size = new System.Drawing.Size(57, 19);
            this.rdoCount.TabIndex = 1;
            this.rdoCount.Text = "Count";
            this.rdoCount.UseVisualStyleBackColor = true;
            // 
            // rdoWeight
            // 
            this.rdoWeight.AutoSize = true;
            this.rdoWeight.Checked = true;
            this.rdoWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoWeight.Location = new System.Drawing.Point(10, 15);
            this.rdoWeight.Name = "rdoWeight";
            this.rdoWeight.Size = new System.Drawing.Size(42, 19);
            this.rdoWeight.TabIndex = 0;
            this.rdoWeight.TabStop = true;
            this.rdoWeight.Text = "Wt.";
            this.rdoWeight.UseVisualStyleBackColor = true;
            // 
            // lblQuantityBy
            // 
            this.lblQuantityBy.AutoSize = true;
            this.lblQuantityBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantityBy.Location = new System.Drawing.Point(14, 105);
            this.lblQuantityBy.Name = "lblQuantityBy";
            this.lblQuantityBy.Size = new System.Drawing.Size(73, 15);
            this.lblQuantityBy.TabIndex = 6;
            this.lblQuantityBy.Text = "Quantity By :";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(93, 19);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(331, 23);
            this.cboCustomer.TabIndex = 1;
            // 
            // cboItem
            // 
            this.cboItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboItem.FormattingEnabled = true;
            this.cboItem.Location = new System.Drawing.Point(93, 60);
            this.cboItem.Name = "cboItem";
            this.cboItem.Size = new System.Drawing.Size(331, 23);
            this.cboItem.TabIndex = 5;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(21, 22);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer :";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(221, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(13, 367);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(442, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // InjectNewLinenIntoCirculationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 436);
            this.Controls.Add(this.grpInjectNewLinenIntoCirculation);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InjectNewLinenIntoCirculationForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inject New Linen Into Circulation";
            this.Load += new System.EventHandler(this.InventoryInjectNewLinenIntoCirculationForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InventoryInjectNewLinenIntoCirculationForm_KeyPress);
            this.grpInjectNewLinenIntoCirculation.ResumeLayout(false);
            this.grpInjectNewLinenIntoCirculation.PerformLayout();
            this.grpQuantityBy.ResumeLayout(false);
            this.grpQuantityBy.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomTextbox txtQuantity;
        private CustomControls.CustomTextbox txtWeight;
        private CustomControls.CustomLabel lblNotes;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel lblQuantity;
        private CustomControls.CustomLabel lblWeight;
        private CustomControls.CustomLabel lblItem;
        private System.Windows.Forms.GroupBox grpInjectNewLinenIntoCirculation;
        private CustomControls.CustomComboBox cboItem;
        private CustomControls.CustomLabel lblCustomer;
        private CustomControls.CustomButton btnCancel;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomComboBox cboCustomer;
        private System.Windows.Forms.GroupBox grpQuantityBy;
        private CustomControls.CustomRadioButton rdoCount;
        private CustomControls.CustomRadioButton rdoWeight;
        private CustomControls.CustomLabel lblQuantityBy;
        private CustomControls.CustomLabel lblMessage2;
        private CustomControls.CustomLabel lblMessage1;
        private CustomControls.CustomTextbox txtNotes;
    }
}