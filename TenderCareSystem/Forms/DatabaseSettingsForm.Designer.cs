namespace TenderCareSystem.Forms
{
    partial class DatabaseSettingsForm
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
            this.grpDatabaseSettings = new System.Windows.Forms.GroupBox();
            this.customLabel2 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.txtDatabasePassword = new CustomControls.CustomTextbox(this.components);
            this.lblDatabasePassword = new CustomControls.CustomLabel(this.components);
            this.txtUserID = new CustomControls.CustomTextbox(this.components);
            this.lblUserID = new CustomControls.CustomLabel(this.components);
            this.txtServer = new CustomControls.CustomTextbox(this.components);
            this.lblDataSource = new CustomControls.CustomLabel(this.components);
            this.txtDatabase = new CustomControls.CustomTextbox(this.components);
            this.lblInitialCatalog = new CustomControls.CustomLabel(this.components);
            this.grpDatabaseSettingsButtons = new System.Windows.Forms.GroupBox();
            this.btnDatabaseSettingsClose = new CustomControls.CustomButton(this.components);
            this.btnDatabaseSettingsSave = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpDatabaseSettings.SuspendLayout();
            this.grpDatabaseSettingsButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDatabaseSettings
            // 
            this.grpDatabaseSettings.Controls.Add(this.customLabel2);
            this.grpDatabaseSettings.Controls.Add(this.customLabel1);
            this.grpDatabaseSettings.Controls.Add(this.txtDatabasePassword);
            this.grpDatabaseSettings.Controls.Add(this.lblDatabasePassword);
            this.grpDatabaseSettings.Controls.Add(this.txtUserID);
            this.grpDatabaseSettings.Controls.Add(this.lblUserID);
            this.grpDatabaseSettings.Controls.Add(this.txtServer);
            this.grpDatabaseSettings.Controls.Add(this.lblDataSource);
            this.grpDatabaseSettings.Controls.Add(this.txtDatabase);
            this.grpDatabaseSettings.Controls.Add(this.lblInitialCatalog);
            this.grpDatabaseSettings.Location = new System.Drawing.Point(12, 12);
            this.grpDatabaseSettings.Name = "grpDatabaseSettings";
            this.grpDatabaseSettings.Size = new System.Drawing.Size(338, 166);
            this.grpDatabaseSettings.TabIndex = 0;
            this.grpDatabaseSettings.TabStop = false;
            // 
            // customLabel2
            // 
            this.customLabel2.AutoSize = true;
            this.customLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel2.ForeColor = System.Drawing.Color.Red;
            this.customLabel2.Location = new System.Drawing.Point(126, 60);
            this.customLabel2.Name = "customLabel2";
            this.customLabel2.Size = new System.Drawing.Size(15, 20);
            this.customLabel2.TabIndex = 4;
            this.customLabel2.Text = "*";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(126, 26);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 1;
            this.customLabel1.Text = "*";
            // 
            // txtDatabasePassword
            // 
            this.txtDatabasePassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDatabasePassword.Location = new System.Drawing.Point(142, 128);
            this.txtDatabasePassword.Margin = new System.Windows.Forms.Padding(0);
            this.txtDatabasePassword.MaxLength = 30;
            this.txtDatabasePassword.Name = "txtDatabasePassword";
            this.txtDatabasePassword.PasswordChar = '*';
            this.txtDatabasePassword.Size = new System.Drawing.Size(178, 21);
            this.txtDatabasePassword.TabIndex = 9;
            this.txtDatabasePassword.Text = "clarion";
            // 
            // lblDatabasePassword
            // 
            this.lblDatabasePassword.AutoSize = true;
            this.lblDatabasePassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDatabasePassword.Location = new System.Drawing.Point(61, 131);
            this.lblDatabasePassword.Name = "lblDatabasePassword";
            this.lblDatabasePassword.Size = new System.Drawing.Size(67, 15);
            this.lblDatabasePassword.TabIndex = 8;
            this.lblDatabasePassword.Text = "Password :";
            // 
            // txtUserID
            // 
            this.txtUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtUserID.Location = new System.Drawing.Point(142, 94);
            this.txtUserID.Margin = new System.Windows.Forms.Padding(0);
            this.txtUserID.MaxLength = 30;
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.PasswordChar = '*';
            this.txtUserID.Size = new System.Drawing.Size(178, 21);
            this.txtUserID.TabIndex = 7;
            this.txtUserID.Text = "tcis";
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUserID.Location = new System.Drawing.Point(74, 97);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(54, 15);
            this.lblUserID.TabIndex = 6;
            this.lblUserID.Text = "User ID :";
            // 
            // txtServer
            // 
            this.txtServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtServer.Location = new System.Drawing.Point(142, 26);
            this.txtServer.Margin = new System.Windows.Forms.Padding(0);
            this.txtServer.MaxLength = 30;
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(178, 21);
            this.txtServer.TabIndex = 2;
            this.txtServer.TextChanged += new System.EventHandler(this.txtServer_TextChanged);
            // 
            // lblDataSource
            // 
            this.lblDataSource.AutoSize = true;
            this.lblDataSource.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDataSource.Location = new System.Drawing.Point(80, 29);
            this.lblDataSource.Name = "lblDataSource";
            this.lblDataSource.Size = new System.Drawing.Size(48, 15);
            this.lblDataSource.TabIndex = 0;
            this.lblDataSource.Text = "Server :";
            // 
            // txtDatabase
            // 
            this.txtDatabase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDatabase.Location = new System.Drawing.Point(142, 60);
            this.txtDatabase.Margin = new System.Windows.Forms.Padding(0);
            this.txtDatabase.MaxLength = 30;
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(178, 21);
            this.txtDatabase.TabIndex = 5;
            this.txtDatabase.TextChanged += new System.EventHandler(this.txtDatabase_TextChanged);
            // 
            // lblInitialCatalog
            // 
            this.lblInitialCatalog.AutoSize = true;
            this.lblInitialCatalog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblInitialCatalog.Location = new System.Drawing.Point(62, 63);
            this.lblInitialCatalog.Name = "lblInitialCatalog";
            this.lblInitialCatalog.Size = new System.Drawing.Size(66, 15);
            this.lblInitialCatalog.TabIndex = 3;
            this.lblInitialCatalog.Text = "Database :";
            // 
            // grpDatabaseSettingsButtons
            // 
            this.grpDatabaseSettingsButtons.Controls.Add(this.btnDatabaseSettingsClose);
            this.grpDatabaseSettingsButtons.Controls.Add(this.btnDatabaseSettingsSave);
            this.grpDatabaseSettingsButtons.Location = new System.Drawing.Point(12, 184);
            this.grpDatabaseSettingsButtons.Name = "grpDatabaseSettingsButtons";
            this.grpDatabaseSettingsButtons.Size = new System.Drawing.Size(338, 53);
            this.grpDatabaseSettingsButtons.TabIndex = 1;
            this.grpDatabaseSettingsButtons.TabStop = false;
            // 
            // btnDatabaseSettingsClose
            // 
            this.btnDatabaseSettingsClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDatabaseSettingsClose.Location = new System.Drawing.Point(171, 18);
            this.btnDatabaseSettingsClose.Name = "btnDatabaseSettingsClose";
            this.btnDatabaseSettingsClose.Size = new System.Drawing.Size(75, 23);
            this.btnDatabaseSettingsClose.TabIndex = 1;
            this.btnDatabaseSettingsClose.Text = "&Close";
            this.btnDatabaseSettingsClose.Click += new System.EventHandler(this.btnDatabaseSettingsClose_Click);
            // 
            // btnDatabaseSettingsSave
            // 
            this.btnDatabaseSettingsSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDatabaseSettingsSave.Location = new System.Drawing.Point(90, 18);
            this.btnDatabaseSettingsSave.Name = "btnDatabaseSettingsSave";
            this.btnDatabaseSettingsSave.Size = new System.Drawing.Size(75, 23);
            this.btnDatabaseSettingsSave.TabIndex = 0;
            this.btnDatabaseSettingsSave.Text = "&Save";
            this.btnDatabaseSettingsSave.Click += new System.EventHandler(this.btnDatabaseSettingsSave_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // DatabaseSettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(363, 252);
            this.Controls.Add(this.grpDatabaseSettings);
            this.Controls.Add(this.grpDatabaseSettingsButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DatabaseSettingsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Database Settings";
            this.Load += new System.EventHandler(this.DatabaseSettingsForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DatabaseSettingsForm_KeyDown);
            this.grpDatabaseSettings.ResumeLayout(false);
            this.grpDatabaseSettings.PerformLayout();
            this.grpDatabaseSettingsButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatabaseSettings;
        private CustomControls.CustomTextbox txtDatabasePassword;
        private CustomControls.CustomLabel lblDatabasePassword;
        private CustomControls.CustomTextbox txtUserID;
        private CustomControls.CustomLabel lblUserID;
        private CustomControls.CustomTextbox txtServer;
        private CustomControls.CustomLabel lblDataSource;
        private CustomControls.CustomTextbox txtDatabase;
        private CustomControls.CustomLabel lblInitialCatalog;
        private System.Windows.Forms.GroupBox grpDatabaseSettingsButtons;
        private CustomControls.CustomButton btnDatabaseSettingsClose;
        private CustomControls.CustomButton btnDatabaseSettingsSave;
        private CustomControls.CustomLabel customLabel2;
        private CustomControls.CustomLabel customLabel1;
        private System.Windows.Forms.ErrorProvider errorProvider;

    }
}