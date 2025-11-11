namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanSelectItemsForm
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
            this.timerWarning = new System.Windows.Forms.Timer(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.cmdSelectHanger = new CustomControls.CustomButton(this.components);
            this.btnHotelDamage = new CustomControls.CustomButton(this.components);
            this.btnLaundryDamange = new CustomControls.CustomButton(this.components);
            this.cmdTrash = new CustomControls.CustomButton(this.components);
            this.btnGuestProperty = new CustomControls.CustomButton(this.components);
            this.btnHotelProperty = new CustomControls.CustomButton(this.components);
            this.btnEmptyCart = new CustomControls.CustomButton(this.components);
            this.lstDiscardItems = new CustomControls.CustomListBox(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnAbused = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.btnWearOut = new CustomControls.CustomButton(this.components);
            this.btnViewImage = new CustomControls.CustomButton(this.components);
            this.chklstItems = new CustomControls.CustomListBox(this.components);
            this.lblStarQuantity = new CustomControls.CustomLabel(this.components);
            this.lblStarNetWeight = new CustomControls.CustomLabel(this.components);
            this.lblErrorProvider = new CustomControls.CustomLabel(this.components);
            this.txtNetWeight = new CustomControls.CustomDecimalTextBox(this.components);
            this.txtQuantity = new CustomControls.CustomNumericTextBox(this.components);
            this.lblItems = new CustomControls.CustomLabel(this.components);
            this.lblNetWeight = new CustomControls.CustomLabel(this.components);
            this.lblQuantity = new CustomControls.CustomLabel(this.components);
            this.lblWarning = new CustomControls.CustomLabel(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpItems.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Location = new System.Drawing.Point(12, 645);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(483, 53);
            this.grpButtons.TabIndex = 7;
            this.grpButtons.TabStop = false;
            this.grpButtons.Visible = false;
            // 
            // timerWarning
            // 
            this.timerWarning.Interval = 2000;
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // grpItems
            // 
            this.grpItems.Controls.Add(this.cmdSelectHanger);
            this.grpItems.Controls.Add(this.btnHotelDamage);
            this.grpItems.Controls.Add(this.btnLaundryDamange);
            this.grpItems.Controls.Add(this.cmdTrash);
            this.grpItems.Controls.Add(this.btnGuestProperty);
            this.grpItems.Controls.Add(this.btnHotelProperty);
            this.grpItems.Controls.Add(this.btnEmptyCart);
            this.grpItems.Controls.Add(this.lstDiscardItems);
            this.grpItems.Controls.Add(this.btnCancel);
            this.grpItems.Controls.Add(this.btnAbused);
            this.grpItems.Controls.Add(this.btnOK);
            this.grpItems.Controls.Add(this.btnWearOut);
            this.grpItems.Controls.Add(this.btnViewImage);
            this.grpItems.Controls.Add(this.chklstItems);
            this.grpItems.Controls.Add(this.lblStarQuantity);
            this.grpItems.Controls.Add(this.lblStarNetWeight);
            this.grpItems.Controls.Add(this.lblErrorProvider);
            this.grpItems.Controls.Add(this.txtNetWeight);
            this.grpItems.Controls.Add(this.txtQuantity);
            this.grpItems.Controls.Add(this.lblItems);
            this.grpItems.Controls.Add(this.lblNetWeight);
            this.grpItems.Controls.Add(this.lblQuantity);
            this.grpItems.Location = new System.Drawing.Point(8, 10);
            this.grpItems.Margin = new System.Windows.Forms.Padding(4);
            this.grpItems.Name = "grpItems";
            this.grpItems.Padding = new System.Windows.Forms.Padding(4);
            this.grpItems.Size = new System.Drawing.Size(537, 628);
            this.grpItems.TabIndex = 6;
            this.grpItems.TabStop = false;
            // 
            // cmdSelectHanger
            // 
            this.cmdSelectHanger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdSelectHanger.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.cmdSelectHanger.Location = new System.Drawing.Point(323, 355);
            this.cmdSelectHanger.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSelectHanger.Name = "cmdSelectHanger";
            this.cmdSelectHanger.Size = new System.Drawing.Size(197, 49);
            this.cmdSelectHanger.TabIndex = 20;
            this.cmdSelectHanger.Text = "&Hanger Bar";
            this.cmdSelectHanger.UseVisualStyleBackColor = false;
            this.cmdSelectHanger.Click += new System.EventHandler(this.cmdSelectHanger_Click);
            // 
            // btnHotelDamage
            // 
            this.btnHotelDamage.BackColor = System.Drawing.Color.Violet;
            this.btnHotelDamage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnHotelDamage.Location = new System.Drawing.Point(117, 571);
            this.btnHotelDamage.Margin = new System.Windows.Forms.Padding(4);
            this.btnHotelDamage.Name = "btnHotelDamage";
            this.btnHotelDamage.Size = new System.Drawing.Size(197, 47);
            this.btnHotelDamage.TabIndex = 19;
            this.btnHotelDamage.Text = "&Hotel damage";
            this.btnHotelDamage.UseVisualStyleBackColor = false;
            this.btnHotelDamage.Visible = false;
            // 
            // btnLaundryDamange
            // 
            this.btnLaundryDamange.BackColor = System.Drawing.Color.Red;
            this.btnLaundryDamange.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLaundryDamange.Location = new System.Drawing.Point(323, 145);
            this.btnLaundryDamange.Margin = new System.Windows.Forms.Padding(4);
            this.btnLaundryDamange.Name = "btnLaundryDamange";
            this.btnLaundryDamange.Size = new System.Drawing.Size(197, 49);
            this.btnLaundryDamange.TabIndex = 18;
            this.btnLaundryDamange.Text = "&Damage";
            this.btnLaundryDamange.UseVisualStyleBackColor = false;
            this.btnLaundryDamange.Click += new System.EventHandler(this.btnLaundryDamange_Click);
            // 
            // cmdTrash
            // 
            this.cmdTrash.BackColor = System.Drawing.Color.White;
            this.cmdTrash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.cmdTrash.ForeColor = System.Drawing.Color.Black;
            this.cmdTrash.Location = new System.Drawing.Point(323, 304);
            this.cmdTrash.Margin = new System.Windows.Forms.Padding(4);
            this.cmdTrash.Name = "cmdTrash";
            this.cmdTrash.Size = new System.Drawing.Size(197, 49);
            this.cmdTrash.TabIndex = 17;
            this.cmdTrash.Text = "&Trash";
            this.cmdTrash.UseVisualStyleBackColor = false;
            this.cmdTrash.Click += new System.EventHandler(this.cmdTrash_Click);
            // 
            // btnGuestProperty
            // 
            this.btnGuestProperty.BackColor = System.Drawing.Color.Green;
            this.btnGuestProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnGuestProperty.Location = new System.Drawing.Point(323, 251);
            this.btnGuestProperty.Margin = new System.Windows.Forms.Padding(4);
            this.btnGuestProperty.Name = "btnGuestProperty";
            this.btnGuestProperty.Size = new System.Drawing.Size(197, 49);
            this.btnGuestProperty.TabIndex = 16;
            this.btnGuestProperty.Text = "&Guest Property";
            this.btnGuestProperty.UseVisualStyleBackColor = false;
            this.btnGuestProperty.Click += new System.EventHandler(this.btnGuestProperty_Click);
            // 
            // btnHotelProperty
            // 
            this.btnHotelProperty.BackColor = System.Drawing.Color.Blue;
            this.btnHotelProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnHotelProperty.ForeColor = System.Drawing.Color.White;
            this.btnHotelProperty.Location = new System.Drawing.Point(323, 198);
            this.btnHotelProperty.Margin = new System.Windows.Forms.Padding(4);
            this.btnHotelProperty.Name = "btnHotelProperty";
            this.btnHotelProperty.Size = new System.Drawing.Size(197, 49);
            this.btnHotelProperty.TabIndex = 15;
            this.btnHotelProperty.Text = "&Hotel property";
            this.btnHotelProperty.UseVisualStyleBackColor = false;
            this.btnHotelProperty.Click += new System.EventHandler(this.btnHotelProperty_Click);
            // 
            // btnEmptyCart
            // 
            this.btnEmptyCart.BackColor = System.Drawing.Color.Black;
            this.btnEmptyCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEmptyCart.ForeColor = System.Drawing.Color.White;
            this.btnEmptyCart.Location = new System.Drawing.Point(323, 409);
            this.btnEmptyCart.Margin = new System.Windows.Forms.Padding(4);
            this.btnEmptyCart.Name = "btnEmptyCart";
            this.btnEmptyCart.Size = new System.Drawing.Size(197, 49);
            this.btnEmptyCart.TabIndex = 14;
            this.btnEmptyCart.Text = "&Empty Cart";
            this.btnEmptyCart.UseVisualStyleBackColor = false;
            this.btnEmptyCart.Click += new System.EventHandler(this.btnEmptyCart_Click);
            // 
            // lstDiscardItems
            // 
            this.lstDiscardItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lstDiscardItems.FormattingEnabled = true;
            this.lstDiscardItems.ItemHeight = 18;
            this.lstDiscardItems.Location = new System.Drawing.Point(32, 54);
            this.lstDiscardItems.Margin = new System.Windows.Forms.Padding(4);
            this.lstDiscardItems.Name = "lstDiscardItems";
            this.lstDiscardItems.Size = new System.Drawing.Size(276, 472);
            this.lstDiscardItems.TabIndex = 13;
            this.lstDiscardItems.Visible = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(323, 305);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(197, 49);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnAbused
            // 
            this.btnAbused.BackColor = System.Drawing.Color.Pink;
            this.btnAbused.Enabled = false;
            this.btnAbused.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAbused.Location = new System.Drawing.Point(21, 578);
            this.btnAbused.Margin = new System.Windows.Forms.Padding(4);
            this.btnAbused.Name = "btnAbused";
            this.btnAbused.Size = new System.Drawing.Size(172, 42);
            this.btnAbused.TabIndex = 11;
            this.btnAbused.Text = "&Abused";
            this.btnAbused.UseVisualStyleBackColor = false;
            this.btnAbused.Visible = false;
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.White;
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnOK.Location = new System.Drawing.Point(323, 39);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(197, 49);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Select";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnWearOut
            // 
            this.btnWearOut.BackColor = System.Drawing.Color.Yellow;
            this.btnWearOut.Enabled = false;
            this.btnWearOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnWearOut.Location = new System.Drawing.Point(323, 92);
            this.btnWearOut.Margin = new System.Windows.Forms.Padding(4);
            this.btnWearOut.Name = "btnWearOut";
            this.btnWearOut.Size = new System.Drawing.Size(197, 49);
            this.btnWearOut.TabIndex = 10;
            this.btnWearOut.Text = "&Wear-out";
            this.btnWearOut.UseVisualStyleBackColor = false;
            this.btnWearOut.Click += new System.EventHandler(this.btnWearOut_Click);
            // 
            // btnViewImage
            // 
            this.btnViewImage.BackColor = System.Drawing.Color.Transparent;
            this.btnViewImage.BackgroundImage = global::TenderCareSystem.Properties.Resources.camera_unmount2;
            this.btnViewImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnViewImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnViewImage.Location = new System.Drawing.Point(323, 459);
            this.btnViewImage.Margin = new System.Windows.Forms.Padding(4);
            this.btnViewImage.Name = "btnViewImage";
            this.btnViewImage.Size = new System.Drawing.Size(197, 87);
            this.btnViewImage.TabIndex = 9;
            this.btnViewImage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnViewImage.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnViewImage.UseVisualStyleBackColor = false;
            // 
            // chklstItems
            // 
            this.chklstItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chklstItems.FormattingEnabled = true;
            this.chklstItems.ItemHeight = 18;
            this.chklstItems.Location = new System.Drawing.Point(32, 54);
            this.chklstItems.Margin = new System.Windows.Forms.Padding(4);
            this.chklstItems.Name = "chklstItems";
            this.chklstItems.Size = new System.Drawing.Size(276, 400);
            this.chklstItems.TabIndex = 2;
            // 
            // lblStarQuantity
            // 
            this.lblStarQuantity.AutoSize = true;
            this.lblStarQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStarQuantity.ForeColor = System.Drawing.Color.Red;
            this.lblStarQuantity.Location = new System.Drawing.Point(100, 544);
            this.lblStarQuantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStarQuantity.Name = "lblStarQuantity";
            this.lblStarQuantity.Size = new System.Drawing.Size(20, 25);
            this.lblStarQuantity.TabIndex = 7;
            this.lblStarQuantity.Text = "*";
            this.lblStarQuantity.Visible = false;
            // 
            // lblStarNetWeight
            // 
            this.lblStarNetWeight.AutoSize = true;
            this.lblStarNetWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStarNetWeight.ForeColor = System.Drawing.Color.Red;
            this.lblStarNetWeight.Location = new System.Drawing.Point(100, 324);
            this.lblStarNetWeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStarNetWeight.Name = "lblStarNetWeight";
            this.lblStarNetWeight.Size = new System.Drawing.Size(20, 25);
            this.lblStarNetWeight.TabIndex = 4;
            this.lblStarNetWeight.Text = "*";
            this.lblStarNetWeight.Visible = false;
            // 
            // lblErrorProvider
            // 
            this.lblErrorProvider.AutoSize = true;
            this.lblErrorProvider.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorProvider.ForeColor = System.Drawing.Color.Red;
            this.lblErrorProvider.Location = new System.Drawing.Point(61, 34);
            this.lblErrorProvider.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblErrorProvider.Name = "lblErrorProvider";
            this.lblErrorProvider.Size = new System.Drawing.Size(20, 25);
            this.lblErrorProvider.TabIndex = 1;
            this.lblErrorProvider.Text = "*";
            // 
            // txtNetWeight
            // 
            this.txtNetWeight.Location = new System.Drawing.Point(124, 324);
            this.txtNetWeight.Margin = new System.Windows.Forms.Padding(4);
            this.txtNetWeight.Name = "txtNetWeight";
            this.txtNetWeight.Size = new System.Drawing.Size(148, 22);
            this.txtNetWeight.TabIndex = 5;
            this.txtNetWeight.Text = "0.00";
            this.txtNetWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtNetWeight.Visible = false;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.Location = new System.Drawing.Point(124, 544);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(148, 23);
            this.txtQuantity.TabIndex = 8;
            this.txtQuantity.Text = "0";
            this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQuantity.Visible = false;
            // 
            // lblItems
            // 
            this.lblItems.AutoSize = true;
            this.lblItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblItems.Location = new System.Drawing.Point(11, 33);
            this.lblItems.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblItems.Name = "lblItems";
            this.lblItems.Size = new System.Drawing.Size(52, 18);
            this.lblItems.TabIndex = 0;
            this.lblItems.Text = "Items :";
            // 
            // lblNetWeight
            // 
            this.lblNetWeight.AutoSize = true;
            this.lblNetWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNetWeight.Location = new System.Drawing.Point(17, 326);
            this.lblNetWeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNetWeight.Name = "lblNetWeight";
            this.lblNetWeight.Size = new System.Drawing.Size(85, 18);
            this.lblNetWeight.TabIndex = 3;
            this.lblNetWeight.Text = "Gross Wt. :";
            this.lblNetWeight.Visible = false;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblQuantity.Location = new System.Drawing.Point(28, 546);
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(70, 18);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "Quantity :";
            this.lblQuantity.Visible = false;
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = true;
            this.lblWarning.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblWarning.ForeColor = System.Drawing.Color.Red;
            this.lblWarning.Location = new System.Drawing.Point(8, 10);
            this.lblWarning.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(13, 17);
            this.lblWarning.TabIndex = 8;
            this.lblWarning.Text = ".";
            // 
            // OutgoingCleanSelectItemsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(552, 708);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpItems);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OutgoingCleanSelectItemsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cart Packer [Next Item]";
            this.Load += new System.EventHandler(this.OutgoingCleanSelectItemsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OutgoingCleanSelectItemsForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpItems.ResumeLayout(false);
            this.grpItems.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControls.CustomButton btnHotelDamage;
        private CustomControls.CustomButton btnLaundryDamange;
        private CustomControls.CustomButton cmdTrash;
        private CustomControls.CustomButton btnGuestProperty;
        private CustomControls.CustomButton btnHotelProperty;
        private CustomControls.CustomButton btnEmptyCart;
        private CustomControls.CustomLabel lblWarning;
        private System.Windows.Forms.GroupBox grpButtons;
        private System.Windows.Forms.Timer timerWarning;
        private CustomControls.CustomListBox lstDiscardItems;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnAbused;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomButton btnViewImage;
        private CustomControls.CustomListBox chklstItems;
        private CustomControls.CustomLabel lblStarQuantity;
        private CustomControls.CustomLabel lblErrorProvider;
        private CustomControls.CustomNumericTextBox txtQuantity;
        private CustomControls.CustomLabel lblItems;
        private CustomControls.CustomLabel lblQuantity;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox grpItems;
        private CustomControls.CustomButton btnWearOut;
        private CustomControls.CustomLabel lblStarNetWeight;
        private CustomControls.CustomDecimalTextBox txtNetWeight;
        private CustomControls.CustomLabel lblNetWeight;
        private CustomControls.CustomButton cmdSelectHanger;

    }
}