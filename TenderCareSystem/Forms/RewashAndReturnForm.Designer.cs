namespace TenderCareSystem.Forms
{
    partial class RewashAndReturnForm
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
            this.btnReturnProperty = new CustomControls.CustomButton(this.components);
            this.btnViewPendingDiscardDelivery = new CustomControls.CustomButton(this.components);
            this.btnPerformDiscard = new CustomControls.CustomButton(this.components);
            this.btnPerformRewash = new CustomControls.CustomButton(this.components);
            this.btnViewPendingPropertyDelivery = new CustomControls.CustomButton(this.components);
            this.btnExit = new CustomControls.CustomButton(this.components);
            this.SuspendLayout();
            // 
            // btnReturnProperty
            // 
            this.btnReturnProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnReturnProperty.Location = new System.Drawing.Point(73, 98);
            this.btnReturnProperty.Name = "btnReturnProperty";
            this.btnReturnProperty.Size = new System.Drawing.Size(267, 37);
            this.btnReturnProperty.TabIndex = 2;
            this.btnReturnProperty.Text = "Return &Property";
            //this.btnReturnProperty.UseVisualStyleBackColor = true;
            this.btnReturnProperty.Click += new System.EventHandler(this.btnReturnProperty_Click);
            // 
            // btnViewPendingDiscardDelivery
            // 
            this.btnViewPendingDiscardDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnViewPendingDiscardDelivery.Location = new System.Drawing.Point(73, 141);
            this.btnViewPendingDiscardDelivery.Name = "btnViewPendingDiscardDelivery";
            this.btnViewPendingDiscardDelivery.Size = new System.Drawing.Size(267, 37);
            this.btnViewPendingDiscardDelivery.TabIndex = 3;
            this.btnViewPendingDiscardDelivery.Text = "&View Pending Discard Delivery";
            //this.btnViewPendingDiscardDelivery.UseVisualStyleBackColor = true;
            this.btnViewPendingDiscardDelivery.Click += new System.EventHandler(this.btnViewPendingDiscardDelivery_Click);
            // 
            // btnPerformDiscard
            // 
            this.btnPerformDiscard.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPerformDiscard.Location = new System.Drawing.Point(73, 55);
            this.btnPerformDiscard.Name = "btnPerformDiscard";
            this.btnPerformDiscard.Size = new System.Drawing.Size(267, 37);
            this.btnPerformDiscard.TabIndex = 1;
            this.btnPerformDiscard.Text = "Perform &Discard";
            //this.btnPerformDiscard.UseVisualStyleBackColor = true;
            this.btnPerformDiscard.Click += new System.EventHandler(this.btnPerformDiscard_Click);
            // 
            // btnPerformRewash
            // 
            this.btnPerformRewash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPerformRewash.Location = new System.Drawing.Point(73, 12);
            this.btnPerformRewash.Name = "btnPerformRewash";
            this.btnPerformRewash.Size = new System.Drawing.Size(267, 37);
            this.btnPerformRewash.TabIndex = 0;
            this.btnPerformRewash.Text = "Perform &Rewash";
            //this.btnPerformRewash.UseVisualStyleBackColor = true;
            this.btnPerformRewash.Click += new System.EventHandler(this.btnPerformRewash_Click);
            // 
            // btnViewPendingPropertyDelivery
            // 
            this.btnViewPendingPropertyDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnViewPendingPropertyDelivery.Location = new System.Drawing.Point(73, 184);
            this.btnViewPendingPropertyDelivery.Name = "btnViewPendingPropertyDelivery";
            this.btnViewPendingPropertyDelivery.Size = new System.Drawing.Size(267, 37);
            this.btnViewPendingPropertyDelivery.TabIndex = 4;
            this.btnViewPendingPropertyDelivery.Text = "V&iew Pending Property Delivery";
            //this.btnViewPendingPropertyDelivery.UseVisualStyleBackColor = true;
            this.btnViewPendingPropertyDelivery.Click += new System.EventHandler(this.btnViewPendingPropertyDelivery_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnExit.Location = new System.Drawing.Point(73, 227);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(267, 37);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "&Exit";
            //this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.customButton2_Click);
            // 
            // RewashAndReturnForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(413, 277);
            this.Controls.Add(this.btnViewPendingPropertyDelivery);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReturnProperty);
            this.Controls.Add(this.btnViewPendingDiscardDelivery);
            this.Controls.Add(this.btnPerformDiscard);
            this.Controls.Add(this.btnPerformRewash);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RewashAndReturnForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rewash And Return";
            this.Load += new System.EventHandler(this.ManageRewashAndReturnForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ManageRewashAndReturnForm_KeyPress);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnReturnProperty;
        private CustomControls.CustomButton btnViewPendingDiscardDelivery;
        private CustomControls.CustomButton btnPerformDiscard;
        private CustomControls.CustomButton btnPerformRewash;
        private CustomControls.CustomButton btnViewPendingPropertyDelivery;
        private CustomControls.CustomButton btnExit;
    }
}