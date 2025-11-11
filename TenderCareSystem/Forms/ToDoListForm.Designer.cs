namespace TenderCareSystem.Forms
{
    partial class ToDoListForm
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
            this.btnUpdateDeliveryDelay = new CustomControls.CustomButton(this.components);
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnUpdateSortingLabor = new CustomControls.CustomButton(this.components);
            this.grpTaskList = new System.Windows.Forms.GroupBox();
            this.dgvTaskList = new CustomControls.CustomDataGridView(this.components);
            this.colTask = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpButtons.SuspendLayout();
            this.grpTaskList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaskList)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUpdateDeliveryDelay);
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnUpdateSortingLabor);
            this.grpButtons.Location = new System.Drawing.Point(12, 373);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(457, 53);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnUpdateDeliveryDelay
            // 
            this.btnUpdateDeliveryDelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUpdateDeliveryDelay.Location = new System.Drawing.Point(192, 18);
            this.btnUpdateDeliveryDelay.Name = "btnUpdateDeliveryDelay";
            this.btnUpdateDeliveryDelay.Size = new System.Drawing.Size(136, 23);
            this.btnUpdateDeliveryDelay.TabIndex = 1;
            this.btnUpdateDeliveryDelay.Text = "Update &Delivery Delay";
            //this.btnUpdateDeliveryDelay.UseVisualStyleBackColor = true;
            this.btnUpdateDeliveryDelay.Click += new System.EventHandler(this.btnUpdateDeliveryDelay_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(334, 18);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "&Cancel";
            //this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnUpdateSortingLabor
            // 
            this.btnUpdateSortingLabor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUpdateSortingLabor.Location = new System.Drawing.Point(48, 18);
            this.btnUpdateSortingLabor.Name = "btnUpdateSortingLabor";
            this.btnUpdateSortingLabor.Size = new System.Drawing.Size(138, 23);
            this.btnUpdateSortingLabor.TabIndex = 0;
            this.btnUpdateSortingLabor.Text = "Update &Sorting Labor";
            //this.btnUpdateSortingLabor.UseVisualStyleBackColor = true;
            this.btnUpdateSortingLabor.Click += new System.EventHandler(this.btnUpdateSortingLabor_Click);
            // 
            // grpTaskList
            // 
            this.grpTaskList.Controls.Add(this.dgvTaskList);
            this.grpTaskList.Location = new System.Drawing.Point(12, 12);
            this.grpTaskList.Name = "grpTaskList";
            this.grpTaskList.Size = new System.Drawing.Size(457, 355);
            this.grpTaskList.TabIndex = 0;
            this.grpTaskList.TabStop = false;
            // 
            // dgvTaskList
            // 
            this.dgvTaskList.AllowUserToAddRows = false;
            this.dgvTaskList.AllowUserToDeleteRows = false;
            this.dgvTaskList.AllowUserToResizeRows = false;
            this.dgvTaskList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTaskList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTask});
            this.dgvTaskList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvTaskList.Location = new System.Drawing.Point(17, 21);
            this.dgvTaskList.Name = "dgvTaskList";
            this.dgvTaskList.ReadOnly = true;
            this.dgvTaskList.RowHeadersVisible = false;
            this.dgvTaskList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTaskList.Size = new System.Drawing.Size(425, 319);
            this.dgvTaskList.TabIndex = 0;
            // 
            // colTask
            // 
            this.colTask.HeaderText = "Task";
            this.colTask.Name = "colTask";
            this.colTask.ReadOnly = true;
            this.colTask.Width = 400;
            // 
            // ToDoListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 444);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpTaskList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ToDoListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ToDo List";
            this.Load += new System.EventHandler(this.ToDoListForm_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ToDoListForm_KeyPress);
            this.grpButtons.ResumeLayout(false);
            this.grpTaskList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaskList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnUpdateSortingLabor;
        private System.Windows.Forms.GroupBox grpTaskList;
        private CustomControls.CustomDataGridView dgvTaskList;
        private CustomControls.CustomButton btnUpdateDeliveryDelay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTask;
    }
}