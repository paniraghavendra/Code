namespace TenderCareSystem.Forms
{
    partial class InventoryForm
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
            this.btnRemoveLinenFromCirculation = new CustomControls.CustomButton(this.components);
            this.btnExit = new CustomControls.CustomButton(this.components);
            this.btnInjectNewLinenIntoCirculation = new CustomControls.CustomButton(this.components);
            this.btnPlaceNewlinenIntoInventory = new CustomControls.CustomButton(this.components);
            this.SuspendLayout();
            // 
            // btnRemoveLinenFromCirculation
            // 
            this.btnRemoveLinenFromCirculation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnRemoveLinenFromCirculation.Location = new System.Drawing.Point(12, 98);
            this.btnRemoveLinenFromCirculation.Name = "btnRemoveLinenFromCirculation";
            this.btnRemoveLinenFromCirculation.Size = new System.Drawing.Size(267, 37);
            this.btnRemoveLinenFromCirculation.TabIndex = 2;
            this.btnRemoveLinenFromCirculation.Text = "&Remove Linen From Circulation";
            //this.btnRemoveLinenFromCirculation.UseVisualStyleBackColor = true;
            this.btnRemoveLinenFromCirculation.Click += new System.EventHandler(this.btnRemoveLinenFromCirculation_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnExit.Location = new System.Drawing.Point(12, 141);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(267, 37);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "&Exit";
            //this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnInjectNewLinenIntoCirculation
            // 
            this.btnInjectNewLinenIntoCirculation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnInjectNewLinenIntoCirculation.Location = new System.Drawing.Point(12, 55);
            this.btnInjectNewLinenIntoCirculation.Name = "btnInjectNewLinenIntoCirculation";
            this.btnInjectNewLinenIntoCirculation.Size = new System.Drawing.Size(267, 37);
            this.btnInjectNewLinenIntoCirculation.TabIndex = 1;
            this.btnInjectNewLinenIntoCirculation.Text = "&Inject New Linen Into Circulation";
            //this.btnInjectNewLinenIntoCirculation.UseVisualStyleBackColor = true;
            this.btnInjectNewLinenIntoCirculation.Click += new System.EventHandler(this.btnInjectNewLinenIntoCirculation_Click);
            // 
            // btnPlaceNewlinenIntoInventory
            // 
            this.btnPlaceNewlinenIntoInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPlaceNewlinenIntoInventory.Location = new System.Drawing.Point(12, 12);
            this.btnPlaceNewlinenIntoInventory.Name = "btnPlaceNewlinenIntoInventory";
            this.btnPlaceNewlinenIntoInventory.Size = new System.Drawing.Size(267, 37);
            this.btnPlaceNewlinenIntoInventory.TabIndex = 0;
            this.btnPlaceNewlinenIntoInventory.Text = "&Place New linen Into Inventory";
            //this.btnPlaceNewlinenIntoInventory.UseVisualStyleBackColor = true;
            this.btnPlaceNewlinenIntoInventory.Click += new System.EventHandler(this.btnPlaceNewlinenIntoInventory_Click);
            // 
            // InventoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 192);
            this.Controls.Add(this.btnRemoveLinenFromCirculation);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnInjectNewLinenIntoCirculation);
            this.Controls.Add(this.btnPlaceNewlinenIntoInventory);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InventoryForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory";
            this.Load += new System.EventHandler(this.InventoryForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InventoryForm_KeyPress);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.CustomButton btnRemoveLinenFromCirculation;
        private CustomControls.CustomButton btnExit;
        private CustomControls.CustomButton btnInjectNewLinenIntoCirculation;
        private CustomControls.CustomButton btnPlaceNewlinenIntoInventory;
    }
}