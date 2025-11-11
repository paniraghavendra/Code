namespace TenderCareSystem.Forms
{
    partial class IncomingSoilOtherItemsSelection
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
            this.grpBox = new System.Windows.Forms.GroupBox();
            this.cmdTrash = new CustomControls.CustomButton(this.components);
            this.customButton1 = new CustomControls.CustomButton(this.components);
            this.customButton2 = new CustomControls.CustomButton(this.components);
            this.customButton3 = new CustomControls.CustomButton(this.components);
            this.grpBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBox
            // 
            this.grpBox.Controls.Add(this.customButton3);
            this.grpBox.Controls.Add(this.customButton2);
            this.grpBox.Controls.Add(this.customButton1);
            this.grpBox.Controls.Add(this.cmdTrash);
            this.grpBox.Location = new System.Drawing.Point(12, 12);
            this.grpBox.Name = "grpBox";
            this.grpBox.Size = new System.Drawing.Size(396, 350);
            this.grpBox.TabIndex = 0;
            this.grpBox.TabStop = false;
            // 
            // cmdTrash
            // 
            this.cmdTrash.BackColor = System.Drawing.Color.White;
            this.cmdTrash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.cmdTrash.ForeColor = System.Drawing.Color.Black;
            this.cmdTrash.Location = new System.Drawing.Point(25, 22);
            this.cmdTrash.Margin = new System.Windows.Forms.Padding(4);
            this.cmdTrash.Name = "cmdTrash";
            this.cmdTrash.Size = new System.Drawing.Size(345, 49);
            this.cmdTrash.TabIndex = 18;
            this.cmdTrash.Text = "&DISCARD";
            this.cmdTrash.UseVisualStyleBackColor = false;
            // 
            // customButton1
            // 
            this.customButton1.BackColor = System.Drawing.Color.White;
            this.customButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.customButton1.ForeColor = System.Drawing.Color.Black;
            this.customButton1.Location = new System.Drawing.Point(25, 87);
            this.customButton1.Margin = new System.Windows.Forms.Padding(4);
            this.customButton1.Name = "customButton1";
            this.customButton1.Size = new System.Drawing.Size(345, 49);
            this.customButton1.TabIndex = 19;
            this.customButton1.Text = "&STAINS";
            this.customButton1.UseVisualStyleBackColor = false;
            // 
            // customButton2
            // 
            this.customButton2.BackColor = System.Drawing.Color.White;
            this.customButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.customButton2.ForeColor = System.Drawing.Color.Black;
            this.customButton2.Location = new System.Drawing.Point(25, 152);
            this.customButton2.Margin = new System.Windows.Forms.Padding(4);
            this.customButton2.Name = "customButton2";
            this.customButton2.Size = new System.Drawing.Size(345, 49);
            this.customButton2.TabIndex = 20;
            this.customButton2.Text = "&TRASH";
            this.customButton2.UseVisualStyleBackColor = false;
            // 
            // customButton3
            // 
            this.customButton3.BackColor = System.Drawing.Color.White;
            this.customButton3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.customButton3.ForeColor = System.Drawing.Color.Black;
            this.customButton3.Location = new System.Drawing.Point(25, 217);
            this.customButton3.Margin = new System.Windows.Forms.Padding(4);
            this.customButton3.Name = "customButton3";
            this.customButton3.Size = new System.Drawing.Size(345, 49);
            this.customButton3.TabIndex = 21;
            this.customButton3.Text = "&OTHER";
            this.customButton3.UseVisualStyleBackColor = false;
            // 
            // IncomingSoilOtherItemsSelection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 374);
            this.Controls.Add(this.grpBox);
            this.Name = "IncomingSoilOtherItemsSelection";
            this.Text = "Soil Receiving (Other items)";
            this.grpBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBox;
        private CustomControls.CustomButton customButton3;
        private CustomControls.CustomButton customButton2;
        private CustomControls.CustomButton customButton1;
        private CustomControls.CustomButton cmdTrash;
    }
}