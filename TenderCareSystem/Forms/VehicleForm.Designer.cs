namespace TenderCareSystem.Forms
{
    partial class VehicleForm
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
            this.grpVehicle = new System.Windows.Forms.GroupBox();
            this.txtDriver = new CustomControls.CustomTextbox(this.components);
            this.cboDriver = new CustomControls.CustomComboBox(this.components);
            this.customLabel7 = new CustomControls.CustomLabel(this.components);
            this.customLabel6 = new CustomControls.CustomLabel(this.components);
            this.customLabel5 = new CustomControls.CustomLabel(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.customLabel11 = new CustomControls.CustomLabel(this.components);
            this.lblPhoneNumber1 = new CustomControls.CustomLabel(this.components);
            this.txtPhoneNumber1 = new CustomControls.CustomTextbox(this.components);
            this.lblDriver = new CustomControls.CustomLabel(this.components);
            this.lblState = new CustomControls.CustomLabel(this.components);
            this.txtState = new CustomControls.CustomTextbox(this.components);
            this.lblLicensePlate = new CustomControls.CustomLabel(this.components);
            this.txtLicensePlate = new CustomControls.CustomTextbox(this.components);
            this.lblDoors = new CustomControls.CustomLabel(this.components);
            this.txtDoors = new CustomControls.CustomTextbox(this.components);
            this.lblColor = new CustomControls.CustomLabel(this.components);
            this.txtColor = new CustomControls.CustomTextbox(this.components);
            this.lblStyle = new CustomControls.CustomLabel(this.components);
            this.txtStyle = new CustomControls.CustomTextbox(this.components);
            this.lblModel = new CustomControls.CustomLabel(this.components);
            this.txtModel = new CustomControls.CustomTextbox(this.components);
            this.lblMake = new CustomControls.CustomLabel(this.components);
            this.txtMake = new CustomControls.CustomTextbox(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnCancel = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpVehicle.SuspendLayout();
            this.grpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpVehicle
            // 
            this.grpVehicle.Controls.Add(this.txtDriver);
            this.grpVehicle.Controls.Add(this.cboDriver);
            this.grpVehicle.Controls.Add(this.customLabel7);
            this.grpVehicle.Controls.Add(this.customLabel6);
            this.grpVehicle.Controls.Add(this.customLabel5);
            this.grpVehicle.Controls.Add(this.customLabel1);
            this.grpVehicle.Controls.Add(this.customLabel11);
            this.grpVehicle.Controls.Add(this.lblPhoneNumber1);
            this.grpVehicle.Controls.Add(this.txtPhoneNumber1);
            this.grpVehicle.Controls.Add(this.lblDriver);
            this.grpVehicle.Controls.Add(this.lblState);
            this.grpVehicle.Controls.Add(this.txtState);
            this.grpVehicle.Controls.Add(this.lblLicensePlate);
            this.grpVehicle.Controls.Add(this.txtLicensePlate);
            this.grpVehicle.Controls.Add(this.lblDoors);
            this.grpVehicle.Controls.Add(this.txtDoors);
            this.grpVehicle.Controls.Add(this.lblColor);
            this.grpVehicle.Controls.Add(this.txtColor);
            this.grpVehicle.Controls.Add(this.lblStyle);
            this.grpVehicle.Controls.Add(this.txtStyle);
            this.grpVehicle.Controls.Add(this.lblModel);
            this.grpVehicle.Controls.Add(this.txtModel);
            this.grpVehicle.Controls.Add(this.lblMake);
            this.grpVehicle.Controls.Add(this.txtMake);
            this.grpVehicle.Location = new System.Drawing.Point(12, 12);
            this.grpVehicle.Name = "grpVehicle";
            this.grpVehicle.Size = new System.Drawing.Size(566, 279);
            this.grpVehicle.TabIndex = 0;
            this.grpVehicle.TabStop = false;
            // 
            // txtDriver
            // 
            this.txtDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDriver.Location = new System.Drawing.Point(121, 147);
            this.txtDriver.Margin = new System.Windows.Forms.Padding(0);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(418, 21);
            this.txtDriver.TabIndex = 15;
            this.txtDriver.TextChanged += new System.EventHandler(this.txtDriver_TextChanged);
            // 
            // cboDriver
            // 
            this.cboDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDriver.FormattingEnabled = true;
            this.cboDriver.Location = new System.Drawing.Point(121, 112);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new System.Drawing.Size(418, 23);
            this.cboDriver.TabIndex = 14;
            this.cboDriver.SelectionChangeCommitted += new System.EventHandler(this.cboDriver_SelectionChangeCommitted);
            // 
            // customLabel7
            // 
            this.customLabel7.AutoSize = true;
            this.customLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel7.ForeColor = System.Drawing.Color.Red;
            this.customLabel7.Location = new System.Drawing.Point(105, 113);
            this.customLabel7.Name = "customLabel7";
            this.customLabel7.Size = new System.Drawing.Size(15, 20);
            this.customLabel7.TabIndex = 13;
            this.customLabel7.Text = "*";
            // 
            // customLabel6
            // 
            this.customLabel6.AutoSize = true;
            this.customLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel6.ForeColor = System.Drawing.Color.Red;
            this.customLabel6.Location = new System.Drawing.Point(455, 81);
            this.customLabel6.Name = "customLabel6";
            this.customLabel6.Size = new System.Drawing.Size(15, 20);
            this.customLabel6.TabIndex = 10;
            this.customLabel6.Text = "*";
            // 
            // customLabel5
            // 
            this.customLabel5.AutoSize = true;
            this.customLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel5.ForeColor = System.Drawing.Color.Red;
            this.customLabel5.Location = new System.Drawing.Point(105, 81);
            this.customLabel5.Name = "customLabel5";
            this.customLabel5.Size = new System.Drawing.Size(15, 20);
            this.customLabel5.TabIndex = 7;
            this.customLabel5.Text = "*";
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel1.ForeColor = System.Drawing.Color.Red;
            this.customLabel1.Location = new System.Drawing.Point(105, 50);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(15, 20);
            this.customLabel1.TabIndex = 4;
            this.customLabel1.Text = "*";
            // 
            // customLabel11
            // 
            this.customLabel11.AutoSize = true;
            this.customLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customLabel11.ForeColor = System.Drawing.Color.Red;
            this.customLabel11.Location = new System.Drawing.Point(105, 19);
            this.customLabel11.Name = "customLabel11";
            this.customLabel11.Size = new System.Drawing.Size(15, 20);
            this.customLabel11.TabIndex = 1;
            this.customLabel11.Text = "*";
            // 
            // lblPhoneNumber1
            // 
            this.lblPhoneNumber1.AutoSize = true;
            this.lblPhoneNumber1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPhoneNumber1.Location = new System.Drawing.Point(16, 243);
            this.lblPhoneNumber1.Name = "lblPhoneNumber1";
            this.lblPhoneNumber1.Size = new System.Drawing.Size(94, 15);
            this.lblPhoneNumber1.TabIndex = 22;
            this.lblPhoneNumber1.Text = "PhoneNumber :";
            // 
            // txtPhoneNumber1
            // 
            this.txtPhoneNumber1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPhoneNumber1.Location = new System.Drawing.Point(121, 240);
            this.txtPhoneNumber1.Margin = new System.Windows.Forms.Padding(0);
            this.txtPhoneNumber1.Name = "txtPhoneNumber1";
            this.txtPhoneNumber1.Size = new System.Drawing.Size(418, 21);
            this.txtPhoneNumber1.TabIndex = 23;
            this.txtPhoneNumber1.TextChanged += new System.EventHandler(this.txtPhoneNumber1_TextChanged);
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDriver.Location = new System.Drawing.Point(65, 116);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(45, 15);
            this.lblDriver.TabIndex = 12;
            this.lblDriver.Text = "Driver :";
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblState.Location = new System.Drawing.Point(419, 84);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(41, 15);
            this.lblState.TabIndex = 9;
            this.lblState.Text = "State :";
            // 
            // txtState
            // 
            this.txtState.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtState.Location = new System.Drawing.Point(471, 81);
            this.txtState.Margin = new System.Windows.Forms.Padding(0);
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(68, 21);
            this.txtState.TabIndex = 11;
            this.txtState.Text = "IL";
            this.txtState.TextChanged += new System.EventHandler(this.txtState_TextChanged);
            // 
            // lblLicensePlate
            // 
            this.lblLicensePlate.AutoSize = true;
            this.lblLicensePlate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLicensePlate.Location = new System.Drawing.Point(23, 84);
            this.lblLicensePlate.Name = "lblLicensePlate";
            this.lblLicensePlate.Size = new System.Drawing.Size(87, 15);
            this.lblLicensePlate.TabIndex = 6;
            this.lblLicensePlate.Text = "License Plate :";
            // 
            // txtLicensePlate
            // 
            this.txtLicensePlate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtLicensePlate.Location = new System.Drawing.Point(121, 81);
            this.txtLicensePlate.Margin = new System.Windows.Forms.Padding(0);
            this.txtLicensePlate.Name = "txtLicensePlate";
            this.txtLicensePlate.Size = new System.Drawing.Size(205, 21);
            this.txtLicensePlate.TabIndex = 8;
            this.txtLicensePlate.TextChanged += new System.EventHandler(this.txtLicensePlate_TextChanged);
            // 
            // lblDoors
            // 
            this.lblDoors.AutoSize = true;
            this.lblDoors.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDoors.Location = new System.Drawing.Point(414, 180);
            this.lblDoors.Name = "lblDoors";
            this.lblDoors.Size = new System.Drawing.Size(46, 15);
            this.lblDoors.TabIndex = 20;
            this.lblDoors.Text = "Doors :";
            // 
            // txtDoors
            // 
            this.txtDoors.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDoors.Location = new System.Drawing.Point(471, 177);
            this.txtDoors.Margin = new System.Windows.Forms.Padding(0);
            this.txtDoors.Name = "txtDoors";
            this.txtDoors.Size = new System.Drawing.Size(68, 21);
            this.txtDoors.TabIndex = 21;
            this.txtDoors.TextChanged += new System.EventHandler(this.txtDoors_TextChanged);
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblColor.Location = new System.Drawing.Point(68, 211);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(42, 15);
            this.lblColor.TabIndex = 18;
            this.lblColor.Text = "Color :";
            // 
            // txtColor
            // 
            this.txtColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtColor.Location = new System.Drawing.Point(121, 208);
            this.txtColor.Margin = new System.Windows.Forms.Padding(0);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(418, 21);
            this.txtColor.TabIndex = 19;
            this.txtColor.TextChanged += new System.EventHandler(this.txtColor_TextChanged);
            // 
            // lblStyle
            // 
            this.lblStyle.AutoSize = true;
            this.lblStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStyle.Location = new System.Drawing.Point(71, 180);
            this.lblStyle.Name = "lblStyle";
            this.lblStyle.Size = new System.Drawing.Size(39, 15);
            this.lblStyle.TabIndex = 16;
            this.lblStyle.Text = "Style :";
            // 
            // txtStyle
            // 
            this.txtStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtStyle.Location = new System.Drawing.Point(121, 177);
            this.txtStyle.Margin = new System.Windows.Forms.Padding(0);
            this.txtStyle.Name = "txtStyle";
            this.txtStyle.Size = new System.Drawing.Size(205, 21);
            this.txtStyle.TabIndex = 17;
            this.txtStyle.TextChanged += new System.EventHandler(this.txtStyle_TextChanged);
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblModel.Location = new System.Drawing.Point(62, 53);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(48, 15);
            this.lblModel.TabIndex = 3;
            this.lblModel.Text = "Model :";
            // 
            // txtModel
            // 
            this.txtModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtModel.Location = new System.Drawing.Point(121, 50);
            this.txtModel.Margin = new System.Windows.Forms.Padding(0);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(418, 21);
            this.txtModel.TabIndex = 5;
            this.txtModel.TextChanged += new System.EventHandler(this.txtModel_TextChanged);
            // 
            // lblMake
            // 
            this.lblMake.AutoSize = true;
            this.lblMake.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMake.Location = new System.Drawing.Point(66, 22);
            this.lblMake.Name = "lblMake";
            this.lblMake.Size = new System.Drawing.Size(44, 15);
            this.lblMake.TabIndex = 0;
            this.lblMake.Text = "Make :";
            // 
            // txtMake
            // 
            this.txtMake.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtMake.Location = new System.Drawing.Point(121, 19);
            this.txtMake.Margin = new System.Windows.Forms.Padding(0);
            this.txtMake.Name = "txtMake";
            this.txtMake.Size = new System.Drawing.Size(205, 21);
            this.txtMake.TabIndex = 2;
            this.txtMake.TextChanged += new System.EventHandler(this.txtMake_TextChanged);
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnCancel);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 297);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(566, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Location = new System.Drawing.Point(286, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(205, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // VehicleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(591, 367);
            this.Controls.Add(this.grpVehicle);
            this.Controls.Add(this.grpButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VehicleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vehicle";
            this.Load += new System.EventHandler(this.VehicleForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VehicleForm_KeyDown);
            this.grpVehicle.ResumeLayout(false);
            this.grpVehicle.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpVehicle;
        private CustomControls.CustomLabel lblPhoneNumber1;
        private CustomControls.CustomTextbox txtPhoneNumber1;
        private CustomControls.CustomLabel lblDriver;
        private CustomControls.CustomLabel lblState;
        private CustomControls.CustomTextbox txtState;
        private CustomControls.CustomLabel lblLicensePlate;
        private CustomControls.CustomTextbox txtLicensePlate;
        private CustomControls.CustomLabel lblDoors;
        private CustomControls.CustomTextbox txtDoors;
        private CustomControls.CustomLabel lblColor;
        private CustomControls.CustomTextbox txtColor;
        private CustomControls.CustomLabel lblStyle;
        private CustomControls.CustomTextbox txtStyle;
        private CustomControls.CustomLabel lblModel;
        private CustomControls.CustomTextbox txtModel;
        private CustomControls.CustomLabel lblMake;
        private CustomControls.CustomTextbox txtMake;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnCancel;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomLabel customLabel7;
        private CustomControls.CustomLabel customLabel6;
        private CustomControls.CustomLabel customLabel5;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomLabel customLabel11;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomComboBox cboDriver;
        private CustomControls.CustomTextbox txtDriver;
    }
}