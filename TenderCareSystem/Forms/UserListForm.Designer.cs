namespace TenderCareSystem.Forms
{
    partial class UserListForm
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
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tlpRowLable = new System.Windows.Forms.TableLayoutPanel();
            this.lblRowsOutOf = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnUnlock = new CustomControls.CustomButton(this.components);
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnEditAccessPrivileges = new CustomControls.CustomButton(this.components);
            this.btnDelete = new CustomControls.CustomButton(this.components);
            this.btnEdit = new CustomControls.CustomButton(this.components);
            this.btnCreate = new CustomControls.CustomButton(this.components);
            this.btnView = new CustomControls.CustomButton(this.components);
            this.grpUsersList = new System.Windows.Forms.GroupBox();
            this.dgvUsersList = new CustomControls.CustomDataGridView(this.components);
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.customChkBoxUnHideInactiveUsers = new CustomControls.CustomCheckBox(this.components);
            this.txtUsernameLookup = new TenderCareSystem.LookupControls.UserUsernameLookupTextBox();
            this.txtUserLookup = new TenderCareSystem.LookupControls.UserNameLookupTextBox();
            this.lblLoginID = new CustomControls.CustomLabel(this.components);
            this.lblUsername = new CustomControls.CustomLabel(this.components);
            this.cmdRefreshList = new CustomControls.CustomButton(this.components);
            this.tlpRowLable.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.grpUsersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersList)).BeginInit();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRowLable
            // 
            this.tlpRowLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRowLable.AutoSize = true;
            this.tlpRowLable.ColumnCount = 1;
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Controls.Add(this.lblRowsOutOf, 0, 0);
            this.tlpRowLable.Location = new System.Drawing.Point(1064, 67);
            this.tlpRowLable.Name = "tlpRowLable";
            this.tlpRowLable.RowCount = 1;
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRowLable.Size = new System.Drawing.Size(156, 21);
            this.tlpRowLable.TabIndex = 4;
            // 
            // lblRowsOutOf
            // 
            this.lblRowsOutOf.AutoSize = true;
            this.lblRowsOutOf.BackColor = System.Drawing.SystemColors.Control;
            this.lblRowsOutOf.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRowsOutOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRowsOutOf.Location = new System.Drawing.Point(3, 0);
            this.lblRowsOutOf.Name = "lblRowsOutOf";
            this.lblRowsOutOf.Size = new System.Drawing.Size(150, 21);
            this.lblRowsOutOf.TabIndex = 3;
            this.lblRowsOutOf.Text = "Displaying n rows out of m";
            this.lblRowsOutOf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnUnlock);
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnEditAccessPrivileges);
            this.grpButtons.Controls.Add(this.btnDelete);
            this.grpButtons.Controls.Add(this.btnEdit);
            this.grpButtons.Controls.Add(this.btnCreate);
            this.grpButtons.Controls.Add(this.btnView);
            this.grpButtons.Location = new System.Drawing.Point(12, 436);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(1221, 53);
            this.grpButtons.TabIndex = 2;
            this.grpButtons.TabStop = false;
            // 
            // btnUnlock
            // 
            this.btnUnlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnUnlock.Location = new System.Drawing.Point(693, 18);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(136, 23);
            this.btnUnlock.TabIndex = 7;
            this.btnUnlock.Text = "&Unlock Transactions";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(835, 18);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnEditAccessPrivileges
            // 
            this.btnEditAccessPrivileges.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditAccessPrivileges.Location = new System.Drawing.Point(447, 18);
            this.btnEditAccessPrivileges.Name = "btnEditAccessPrivileges";
            this.btnEditAccessPrivileges.Size = new System.Drawing.Size(159, 23);
            this.btnEditAccessPrivileges.TabIndex = 3;
            this.btnEditAccessPrivileges.Text = "Edit &Access Privileges";
            this.btnEditAccessPrivileges.Click += new System.EventHandler(this.btnEditAccessPrivileges_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDelete.Location = new System.Drawing.Point(612, 18);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEdit.Location = new System.Drawing.Point(366, 18);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCreate.Location = new System.Drawing.Point(285, 18);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "C&reate";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnView.Location = new System.Drawing.Point(204, 18);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 23);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "&View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // grpUsersList
            // 
            this.grpUsersList.Controls.Add(this.dgvUsersList);
            this.grpUsersList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUsersList.Location = new System.Drawing.Point(12, 72);
            this.grpUsersList.Name = "grpUsersList";
            this.grpUsersList.Size = new System.Drawing.Size(1221, 355);
            this.grpUsersList.TabIndex = 1;
            this.grpUsersList.TabStop = false;
            // 
            // dgvUsersList
            // 
            this.dgvUsersList.AllowUserToAddRows = false;
            this.dgvUsersList.AllowUserToDeleteRows = false;
            this.dgvUsersList.AllowUserToResizeRows = false;
            this.dgvUsersList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsersList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvUsersList.Location = new System.Drawing.Point(17, 21);
            this.dgvUsersList.MultiSelect = false;
            this.dgvUsersList.Name = "dgvUsersList";
            this.dgvUsersList.ReadOnly = true;
            this.dgvUsersList.RowHeadersVisible = false;
            this.dgvUsersList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsersList.Size = new System.Drawing.Size(1188, 319);
            this.dgvUsersList.TabIndex = 0;
            this.dgvUsersList.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvUsersList_CellMouseDoubleClick);
            this.dgvUsersList.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvUsersList_CellMouseDown);
            this.dgvUsersList.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvUsersList_CellMouseUp);
            this.dgvUsersList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvUsersList_KeyDown);
            this.dgvUsersList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvUsersList_KeyPress);
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.cmdRefreshList);
            this.grpFilter.Controls.Add(this.customChkBoxUnHideInactiveUsers);
            this.grpFilter.Controls.Add(this.txtUsernameLookup);
            this.grpFilter.Controls.Add(this.txtUserLookup);
            this.grpFilter.Controls.Add(this.lblLoginID);
            this.grpFilter.Controls.Add(this.lblUsername);
            this.grpFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(1221, 53);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter By";
            // 
            // customChkBoxUnHideInactiveUsers
            // 
            this.customChkBoxUnHideInactiveUsers.AutoSize = true;
            this.customChkBoxUnHideInactiveUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customChkBoxUnHideInactiveUsers.Location = new System.Drawing.Point(654, 19);
            this.customChkBoxUnHideInactiveUsers.Name = "customChkBoxUnHideInactiveUsers";
            this.customChkBoxUnHideInactiveUsers.Size = new System.Drawing.Size(145, 19);
            this.customChkBoxUnHideInactiveUsers.TabIndex = 5;
            this.customChkBoxUnHideInactiveUsers.Text = "Unhide &Inactive Users";
            this.customChkBoxUnHideInactiveUsers.UseVisualStyleBackColor = true;
            this.customChkBoxUnHideInactiveUsers.CheckedChanged += new System.EventHandler(this.customChkBoxUnHideInactiveUsers_CheckedChanged);
            // 
            // txtUsernameLookup
            // 
            this.txtUsernameLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtUsernameLookup.EnsureExists = true;
            this.txtUsernameLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsernameLookup.IsDropDownPopulated = false;
            this.txtUsernameLookup.Location = new System.Drawing.Point(462, 19);
            this.txtUsernameLookup.LookupDropDownSize = new System.Drawing.Size(141, 190);
            this.txtUsernameLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtUsernameLookup.LookupParameter = null;
            this.txtUsernameLookup.MaxLength = 50;
            this.txtUsernameLookup.MinimumCharsForSearch = 0;
            this.txtUsernameLookup.Name = "txtUsernameLookup";
            this.txtUsernameLookup.ReturnValueColumnIndex = 0;
            this.txtUsernameLookup.Size = new System.Drawing.Size(141, 20);
            this.txtUsernameLookup.TabIndex = 4;
            this.txtUsernameLookup.TabStop = false;
            this.txtUsernameLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtUsernameLookup_LookupRecordSelected);
            this.txtUsernameLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUserLookup_KeyPress);
            // 
            // txtUserLookup
            // 
            this.txtUserLookup.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserLookup.EnsureExists = true;
            this.txtUserLookup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserLookup.IsDropDownPopulated = false;
            this.txtUserLookup.Location = new System.Drawing.Point(70, 19);
            this.txtUserLookup.LookupDropDownSize = new System.Drawing.Size(273, 190);
            this.txtUserLookup.LookupLocationMargin = new System.Drawing.Size(0, 0);
            this.txtUserLookup.LookupParameter = null;
            this.txtUserLookup.MaxLength = 256;
            this.txtUserLookup.MinimumCharsForSearch = 0;
            this.txtUserLookup.Name = "txtUserLookup";
            this.txtUserLookup.ReturnValueColumnIndex = 0;
            this.txtUserLookup.Size = new System.Drawing.Size(273, 20);
            this.txtUserLookup.TabIndex = 0;
            this.txtUserLookup.TabStop = false;
            this.txtUserLookup.LookupRecordSelected += new CustomControls.LookupRecordSelectedEventHandler(this.txtUserLookup_LookupRecordSelected);
            this.txtUserLookup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUserLookup_KeyPress);
            // 
            // lblLoginID
            // 
            this.lblLoginID.AutoSize = true;
            this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLoginID.Location = new System.Drawing.Point(386, 22);
            this.lblLoginID.Name = "lblLoginID";
            this.lblLoginID.Size = new System.Drawing.Size(71, 15);
            this.lblLoginID.TabIndex = 2;
            this.lblLoginID.Text = "Username :";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUsername.Location = new System.Drawing.Point(17, 22);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(47, 15);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "Name :";
            // 
            // cmdRefreshList
            // 
            this.cmdRefreshList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmdRefreshList.Location = new System.Drawing.Point(822, 19);
            this.cmdRefreshList.Name = "cmdRefreshList";
            this.cmdRefreshList.Size = new System.Drawing.Size(97, 23);
            this.cmdRefreshList.TabIndex = 6;
            this.cmdRefreshList.Text = "&Refresh List";
            this.cmdRefreshList.Click += new System.EventHandler(this.cmdRefreshList_Click);
            // 
            // UserListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1245, 502);
            this.Controls.Add(this.tlpRowLable);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpUsersList);
            this.Controls.Add(this.grpFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Users";
            this.Load += new System.EventHandler(this.ManageUsersForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UserListForm_KeyDown);
            this.tlpRowLable.ResumeLayout(false);
            this.tlpRowLable.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.grpUsersList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersList)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnEdit;
        private CustomControls.CustomButton btnCreate;
        private System.Windows.Forms.GroupBox grpUsersList;
        private CustomControls.CustomDataGridView dgvUsersList;
        private System.Windows.Forms.GroupBox grpFilter;
        private CustomControls.CustomLabel lblUsername;
        private CustomControls.CustomButton btnDelete;
        private CustomControls.CustomLabel lblLoginID;
        private CustomControls.CustomButton btnEditAccessPrivileges;
        private CustomControls.CustomButton btnClose;
        private LookupControls.UserNameLookupTextBox txtUserLookup;
        private LookupControls.UserUsernameLookupTextBox txtUsernameLookup;
        private CustomControls.CustomLabel lblRowsOutOf;
        private System.Windows.Forms.TableLayoutPanel tlpRowLable;
        private CustomControls.CustomButton btnView;
        private System.Windows.Forms.Timer timer1;
        private CustomControls.CustomButton btnUnlock;
        private CustomControls.CustomCheckBox customChkBoxUnHideInactiveUsers;
        private CustomControls.CustomButton cmdRefreshList;

    }
}