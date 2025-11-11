namespace TenderCareSystem.Forms
{
    partial class OutgoingCleanDiscardSelectedItemsForm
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
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.btnAbused = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnViewImage = new CustomControls.CustomButton(this.components);
            this.lstDiscardItems = new CustomControls.CustomListBox(this.components);
            this.chklstItems = new CustomControls.CustomListBox(this.components);
            this.btnEmptyCart = new CustomControls.CustomButton(this.components);
            this.btnDiscard = new CustomControls.CustomButton(this.components);
            this.cmdTrash = new CustomControls.CustomButton(this.components);
            this.btnGuestProperty = new CustomControls.CustomButton(this.components);
            this.btnHotelProperty = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.btnWearOut = new CustomControls.CustomButton(this.components);
            this.timerWarning = new System.Windows.Forms.Timer(this.components);
            this.lblWarning = new CustomControls.CustomLabel(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpItems.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // grpItems
            // 
            this.grpItems.Controls.Add(this.btnAbused);
            this.grpItems.Controls.Add(this.btnCancel);
            this.grpItems.Controls.Add(this.btnViewImage);
            this.grpItems.Controls.Add(this.lstDiscardItems);
            this.grpItems.Controls.Add(this.chklstItems);
            this.grpItems.Controls.Add(this.btnEmptyCart);
            this.grpItems.Controls.Add(this.btnDiscard);
            this.grpItems.Controls.Add(this.cmdTrash);
            this.grpItems.Controls.Add(this.btnGuestProperty);
            this.grpItems.Controls.Add(this.btnHotelProperty);
            this.grpItems.Controls.Add(this.btnOK);
            this.grpItems.Controls.Add(this.btnWearOut);
            this.grpItems.Location = new System.Drawing.Point(9, 8);
            this.grpItems.Name = "grpItems";
            this.grpItems.Size = new System.Drawing.Size(300, 289);
            this.grpItems.TabIndex = 3;
            this.grpItems.TabStop = false;
            // 
            // btnAbused
            // 
            this.btnAbused.BackColor = System.Drawing.Color.Pink;
            this.btnAbused.Enabled = false;
            this.btnAbused.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAbused.Location = new System.Drawing.Point(140, 11);
            this.btnAbused.Name = "btnAbused";
            this.btnAbused.Size = new System.Drawing.Size(18, 15);
            this.btnAbused.TabIndex = 24;
            this.btnAbused.Text = "&Abused";
            this.btnAbused.UseVisualStyleBackColor = false;
            this.btnAbused.Visible = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(106, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(28, 19);
            this.btnCancel.TabIndex = 22;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Visible = false;
            // 
            // btnViewImage
            // 
            this.btnViewImage.BackColor = System.Drawing.Color.Transparent;
            this.btnViewImage.BackgroundImage = global::TenderCareSystem.Properties.Resources.camera_unmount2;
            this.btnViewImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnViewImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnViewImage.Location = new System.Drawing.Point(72, 7);
            this.btnViewImage.Name = "btnViewImage";
            this.btnViewImage.Size = new System.Drawing.Size(28, 22);
            this.btnViewImage.TabIndex = 23;
            this.btnViewImage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnViewImage.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnViewImage.UseVisualStyleBackColor = false;
            this.btnViewImage.Visible = false;
            // 
            // lstDiscardItems
            // 
            this.lstDiscardItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lstDiscardItems.FormattingEnabled = true;
            this.lstDiscardItems.ItemHeight = 15;
            this.lstDiscardItems.Location = new System.Drawing.Point(41, 7);
            this.lstDiscardItems.Name = "lstDiscardItems";
            this.lstDiscardItems.Size = new System.Drawing.Size(25, 19);
            this.lstDiscardItems.TabIndex = 21;
            this.lstDiscardItems.Visible = false;
            // 
            // chklstItems
            // 
            this.chklstItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chklstItems.FormattingEnabled = true;
            this.chklstItems.ItemHeight = 15;
            this.chklstItems.Location = new System.Drawing.Point(6, 7);
            this.chklstItems.Name = "chklstItems";
            this.chklstItems.Size = new System.Drawing.Size(29, 19);
            this.chklstItems.TabIndex = 20;
            this.chklstItems.Visible = false;
            // 
            // btnEmptyCart
            // 
            this.btnEmptyCart.BackColor = System.Drawing.Color.Black;
            this.btnEmptyCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEmptyCart.ForeColor = System.Drawing.Color.White;
            this.btnEmptyCart.Location = new System.Drawing.Point(20, 238);
            this.btnEmptyCart.Name = "btnEmptyCart";
            this.btnEmptyCart.Size = new System.Drawing.Size(259, 40);
            this.btnEmptyCart.TabIndex = 19;
            this.btnEmptyCart.Text = "&Empty Cart";
            this.btnEmptyCart.UseVisualStyleBackColor = false;
            this.btnEmptyCart.Click += new System.EventHandler(this.btnEmptyCart_Click);
            // 
            // btnDiscard
            // 
            this.btnDiscard.BackColor = System.Drawing.Color.Red;
            this.btnDiscard.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnDiscard.ForeColor = System.Drawing.Color.White;
            this.btnDiscard.Location = new System.Drawing.Point(20, 66);
            this.btnDiscard.Name = "btnDiscard";
            this.btnDiscard.Size = new System.Drawing.Size(259, 40);
            this.btnDiscard.TabIndex = 18;
            this.btnDiscard.Text = "&Discards";
            this.btnDiscard.UseVisualStyleBackColor = false;
            this.btnDiscard.Click += new System.EventHandler(this.btnDiscard_Click);
            // 
            // cmdTrash
            // 
            this.cmdTrash.BackColor = System.Drawing.Color.White;
            this.cmdTrash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.cmdTrash.ForeColor = System.Drawing.Color.Black;
            this.cmdTrash.Location = new System.Drawing.Point(20, 195);
            this.cmdTrash.Name = "cmdTrash";
            this.cmdTrash.Size = new System.Drawing.Size(259, 40);
            this.cmdTrash.TabIndex = 17;
            this.cmdTrash.Text = "&Trash";
            this.cmdTrash.UseVisualStyleBackColor = false;
            this.cmdTrash.Click += new System.EventHandler(this.cmdTrash_Click);
            // 
            // btnGuestProperty
            // 
            this.btnGuestProperty.BackColor = System.Drawing.Color.Green;
            this.btnGuestProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnGuestProperty.ForeColor = System.Drawing.Color.White;
            this.btnGuestProperty.Location = new System.Drawing.Point(20, 152);
            this.btnGuestProperty.Name = "btnGuestProperty";
            this.btnGuestProperty.Size = new System.Drawing.Size(259, 40);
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
            this.btnHotelProperty.Location = new System.Drawing.Point(20, 109);
            this.btnHotelProperty.Name = "btnHotelProperty";
            this.btnHotelProperty.Size = new System.Drawing.Size(259, 40);
            this.btnHotelProperty.TabIndex = 15;
            this.btnHotelProperty.Text = "&Hotel Property";
            this.btnHotelProperty.UseVisualStyleBackColor = false;
            this.btnHotelProperty.Click += new System.EventHandler(this.btnHotelProperty_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.White;
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnOK.Location = new System.Drawing.Point(164, 12);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(15, 14);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Select";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Visible = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnWearOut
            // 
            this.btnWearOut.BackColor = System.Drawing.Color.Violet;
            this.btnWearOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnWearOut.Location = new System.Drawing.Point(20, 23);
            this.btnWearOut.Name = "btnWearOut";
            this.btnWearOut.Size = new System.Drawing.Size(259, 40);
            this.btnWearOut.TabIndex = 10;
            this.btnWearOut.Text = "&Wear-out";
            this.btnWearOut.UseVisualStyleBackColor = false;
            this.btnWearOut.Visible = false;
            this.btnWearOut.Click += new System.EventHandler(this.btnWearOut_Click);
            // 
            // timerWarning
            // 
            this.timerWarning.Interval = 2000;
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = true;
            this.lblWarning.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblWarning.ForeColor = System.Drawing.Color.Red;
            this.lblWarning.Location = new System.Drawing.Point(6, 8);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(11, 13);
            this.lblWarning.TabIndex = 5;
            this.lblWarning.Text = ".";
            // 
            // OutgoingCleanDiscardSelectedItemsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(315, 304);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.grpItems);
            this.Name = "OutgoingCleanDiscardSelectedItemsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cart Packer [Other]";
            this.Load += new System.EventHandler(this.OutgoingCleanDiscardSelectedItemsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpItems.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox grpItems;
        private CustomControls.CustomButton btnDiscard;
        private CustomControls.CustomButton cmdTrash;
        private CustomControls.CustomButton btnGuestProperty;
        private CustomControls.CustomButton btnHotelProperty;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomButton btnWearOut;
        private System.Windows.Forms.Timer timerWarning;
        private CustomControls.CustomLabel lblWarning;
        private CustomControls.CustomButton btnEmptyCart;
        private CustomControls.CustomListBox chklstItems;
        private CustomControls.CustomListBox lstDiscardItems;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnViewImage;
        private CustomControls.CustomButton btnAbused;
    }
}