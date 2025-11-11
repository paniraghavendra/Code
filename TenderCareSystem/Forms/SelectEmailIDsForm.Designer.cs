namespace TenderCareSystem.Forms
{
    partial class SelectEmailIDsForm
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
            this.btnSendEmail = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.grpUsersList = new System.Windows.Forms.GroupBox();
            this.lblBCCCCMessage = new CustomControls.CustomLabel(this.components);
            this.chkCloseOpen = new CustomControls.CustomCheckBox(this.components);
            this.lblEmailSentAtValue = new CustomControls.CustomLabel(this.components);
            this.lblEmailSentAt = new CustomControls.CustomLabel(this.components);
            this.chkCheckUncheck = new CustomControls.CustomCheckBox(this.components);
            this.dgvDivisions = new CustomControls.CustomDataGridView(this.components);
            this.chkChecked = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtEmailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtEmailStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.grpButtons.SuspendLayout();
            this.grpUsersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDivisions)).BeginInit();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnSendEmail);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Location = new System.Drawing.Point(16, 502);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(585, 65);
            this.grpButtons.TabIndex = 7;
            this.grpButtons.TabStop = false;
            // 
            // btnSendEmail
            // 
            this.btnSendEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendEmail.Location = new System.Drawing.Point(85, 23);
            this.btnSendEmail.Margin = new System.Windows.Forms.Padding(4);
            this.btnSendEmail.Name = "btnSendEmail";
            this.btnSendEmail.Size = new System.Drawing.Size(172, 28);
            this.btnSendEmail.TabIndex = 6;
            this.btnSendEmail.Text = "Send &Email";
            this.btnSendEmail.Click += new System.EventHandler(this.btnSendEmail_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(265, 23);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 28);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpUsersList
            // 
            this.grpUsersList.Controls.Add(this.lblBCCCCMessage);
            this.grpUsersList.Controls.Add(this.chkCloseOpen);
            this.grpUsersList.Controls.Add(this.lblEmailSentAtValue);
            this.grpUsersList.Controls.Add(this.lblEmailSentAt);
            this.grpUsersList.Controls.Add(this.chkCheckUncheck);
            this.grpUsersList.Controls.Add(this.dgvDivisions);
            this.grpUsersList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUsersList.Location = new System.Drawing.Point(16, 15);
            this.grpUsersList.Margin = new System.Windows.Forms.Padding(4);
            this.grpUsersList.Name = "grpUsersList";
            this.grpUsersList.Padding = new System.Windows.Forms.Padding(4);
            this.grpUsersList.Size = new System.Drawing.Size(551, 480);
            this.grpUsersList.TabIndex = 6;
            this.grpUsersList.TabStop = false;
            // 
            // lblBCCCCMessage
            // 
            this.lblBCCCCMessage.AutoSize = true;
            this.lblBCCCCMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblBCCCCMessage.ForeColor = System.Drawing.Color.Red;
            this.lblBCCCCMessage.Location = new System.Drawing.Point(49, 50);
            this.lblBCCCCMessage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBCCCCMessage.Name = "lblBCCCCMessage";
            this.lblBCCCCMessage.Size = new System.Drawing.Size(431, 20);
            this.lblBCCCCMessage.TabIndex = 16;
            this.lblBCCCCMessage.Text = "Someday BCC and CC will switch the entire group";
            // 
            // chkCloseOpen
            // 
            this.chkCloseOpen.AutoSize = true;
            this.chkCloseOpen.Checked = true;
            this.chkCloseOpen.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCloseOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkCloseOpen.Location = new System.Drawing.Point(364, 23);
            this.chkCloseOpen.Margin = new System.Windows.Forms.Padding(4);
            this.chkCloseOpen.Name = "chkCloseOpen";
            this.chkCloseOpen.Size = new System.Drawing.Size(162, 22);
            this.chkCloseOpen.TabIndex = 15;
            this.chkCloseOpen.Text = "Keep Window Open";
            this.chkCloseOpen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkCloseOpen.UseVisualStyleBackColor = true;
            this.chkCloseOpen.CheckedChanged += new System.EventHandler(this.chkCloseOpen_CheckedChanged);
            // 
            // lblEmailSentAtValue
            // 
            this.lblEmailSentAtValue.AutoSize = true;
            this.lblEmailSentAtValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmailSentAtValue.Location = new System.Drawing.Point(171, 438);
            this.lblEmailSentAtValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmailSentAtValue.Name = "lblEmailSentAtValue";
            this.lblEmailSentAtValue.Size = new System.Drawing.Size(26, 18);
            this.lblEmailSentAtValue.TabIndex = 14;
            this.lblEmailSentAtValue.Text = "<>";
            // 
            // lblEmailSentAt
            // 
            this.lblEmailSentAt.AutoSize = true;
            this.lblEmailSentAt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblEmailSentAt.Location = new System.Drawing.Point(44, 438);
            this.lblEmailSentAt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmailSentAt.Name = "lblEmailSentAt";
            this.lblEmailSentAt.Size = new System.Drawing.Size(115, 18);
            this.lblEmailSentAt.TabIndex = 13;
            this.lblEmailSentAt.Text = "Email Last Sent:";
            // 
            // chkCheckUncheck
            // 
            this.chkCheckUncheck.AutoSize = true;
            this.chkCheckUncheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkCheckUncheck.Location = new System.Drawing.Point(19, 23);
            this.chkCheckUncheck.Margin = new System.Windows.Forms.Padding(4);
            this.chkCheckUncheck.Name = "chkCheckUncheck";
            this.chkCheckUncheck.Size = new System.Drawing.Size(92, 22);
            this.chkCheckUncheck.TabIndex = 7;
            this.chkCheckUncheck.Text = "Check All";
            this.chkCheckUncheck.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkCheckUncheck.UseVisualStyleBackColor = true;
            this.chkCheckUncheck.CheckedChanged += new System.EventHandler(this.chkCheckUncheck_CheckedChanged);
            this.chkCheckUncheck.Click += new System.EventHandler(this.chkCheckUncheck_Click);
            // 
            // dgvDivisions
            // 
            this.dgvDivisions.AllowUserToAddRows = false;
            this.dgvDivisions.AllowUserToDeleteRows = false;
            this.dgvDivisions.AllowUserToResizeRows = false;
            this.dgvDivisions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDivisions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkChecked,
            this.txtEmailID,
            this.txtEmailStatus});
            this.dgvDivisions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvDivisions.Location = new System.Drawing.Point(19, 80);
            this.dgvDivisions.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDivisions.MultiSelect = false;
            this.dgvDivisions.Name = "dgvDivisions";
            this.dgvDivisions.RowHeadersVisible = false;
            this.dgvDivisions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDivisions.Size = new System.Drawing.Size(512, 346);
            this.dgvDivisions.TabIndex = 2;
            this.dgvDivisions.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDivisions_CellClick);
            this.dgvDivisions.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDivisions_CellContentClick);
            // 
            // chkChecked
            // 
            this.chkChecked.HeaderText = "";
            this.chkChecked.Name = "chkChecked";
            this.chkChecked.Width = 30;
            // 
            // txtEmailID
            // 
            this.txtEmailID.HeaderText = "Email ID";
            this.txtEmailID.Name = "txtEmailID";
            this.txtEmailID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.txtEmailID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.txtEmailID.Width = 250;
            // 
            // txtEmailStatus
            // 
            this.txtEmailStatus.HeaderText = "Status";
            this.txtEmailStatus.Name = "txtEmailStatus";
            this.txtEmailStatus.ReadOnly = true;
            // 
            // SelectEmailIDsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 582);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpUsersList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SelectEmailIDsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Email IDs";
            this.Load += new System.EventHandler(this.SelectEmailIDsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SelectEmailIDsForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpUsersList.ResumeLayout(false);
            this.grpUsersList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDivisions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private System.Windows.Forms.GroupBox grpUsersList;
        private System.Windows.Forms.Timer timer1;
        private CustomControls.CustomDataGridView dgvDivisions;
        private CustomControls.CustomButton btnSendEmail;
        private CustomControls.CustomCheckBox chkCheckUncheck;
        private CustomControls.CustomLabel lblEmailSentAt;
        private CustomControls.CustomLabel lblEmailSentAtValue;
        private CustomControls.CustomCheckBox chkCloseOpen;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkChecked;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtEmailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtEmailStatus;
        private CustomControls.CustomLabel lblBCCCCMessage;
    }
}