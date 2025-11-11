namespace TenderCareSystem.Forms
{
    partial class SerialCommunicationFrom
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
            this.grpRFIDData = new System.Windows.Forms.GroupBox();
            this.btnReadCartID = new CustomControls.CustomButton(this.components);
            this.txtCartID = new CustomControls.CustomTextbox(this.components);
            this.lblCartID = new CustomControls.CustomLabel(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnReadCartWeight = new CustomControls.CustomButton(this.components);
            this.grpScaleData = new System.Windows.Forms.GroupBox();
            this.grpScaleDataReceiving = new System.Windows.Forms.GroupBox();
            this.txtCharValueReceiving = new CustomControls.CustomTextbox(this.components);
            this.txtASCIIValueReceiving = new CustomControls.CustomTextbox(this.components);
            this.lblCharValueReceiving = new CustomControls.CustomLabel(this.components);
            this.lblASCIIValueReceiving = new CustomControls.CustomLabel(this.components);
            this.grpScaleDataSending = new System.Windows.Forms.GroupBox();
            this.lblCharValueSending = new CustomControls.CustomLabel(this.components);
            this.lblASCIIValueSending = new CustomControls.CustomLabel(this.components);
            this.txtCharValueSending = new CustomControls.CustomTextbox(this.components);
            this.txtASCIIValueSending = new CustomControls.CustomTextbox(this.components);
            this.lblAvailablePorts = new CustomControls.CustomLabel(this.components);
            this.grpRFIDData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.grpScaleData.SuspendLayout();
            this.grpScaleDataReceiving.SuspendLayout();
            this.grpScaleDataSending.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpRFIDData
            // 
            this.grpRFIDData.Controls.Add(this.btnReadCartID);
            this.grpRFIDData.Controls.Add(this.txtCartID);
            this.grpRFIDData.Controls.Add(this.lblCartID);
            this.grpRFIDData.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRFIDData.Location = new System.Drawing.Point(180, 225);
            this.grpRFIDData.Name = "grpRFIDData";
            this.grpRFIDData.Size = new System.Drawing.Size(497, 145);
            this.grpRFIDData.TabIndex = 1;
            this.grpRFIDData.TabStop = false;
            this.grpRFIDData.Text = "RFID Data";
            // 
            // btnReadCartID
            // 
            this.btnReadCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnReadCartID.Location = new System.Drawing.Point(162, 93);
            this.btnReadCartID.Name = "btnReadCartID";
            this.btnReadCartID.Size = new System.Drawing.Size(172, 46);
            this.btnReadCartID.TabIndex = 2;
            this.btnReadCartID.Text = "Read Transponder";
            this.btnReadCartID.Click += new System.EventHandler(this.btnReadCartID_Click);
            // 
            // txtCartID
            // 
            this.txtCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 27F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCartID.Location = new System.Drawing.Point(137, 26);
            this.txtCartID.Margin = new System.Windows.Forms.Padding(0);
            this.txtCartID.MaxLength = 250;
            this.txtCartID.Name = "txtCartID";
            this.txtCartID.Size = new System.Drawing.Size(339, 48);
            this.txtCartID.TabIndex = 1;
            // 
            // lblCartID
            // 
            this.lblCartID.AutoSize = true;
            this.lblCartID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCartID.Location = new System.Drawing.Point(19, 43);
            this.lblCartID.Name = "lblCartID";
            this.lblCartID.Size = new System.Drawing.Size(115, 15);
            this.lblCartID.TabIndex = 0;
            this.lblCartID.Text = "Transponder Code :";
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // btnReadCartWeight
            // 
            this.btnReadCartWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnReadCartWeight.Location = new System.Drawing.Point(330, 144);
            this.btnReadCartWeight.Name = "btnReadCartWeight";
            this.btnReadCartWeight.Size = new System.Drawing.Size(172, 46);
            this.btnReadCartWeight.TabIndex = 4;
            this.btnReadCartWeight.Text = "Read Cart Weight";
            this.btnReadCartWeight.Click += new System.EventHandler(this.btnReadCartWeight_Click);
            // 
            // grpScaleData
            // 
            this.grpScaleData.Controls.Add(this.grpScaleDataReceiving);
            this.grpScaleData.Controls.Add(this.grpScaleDataSending);
            this.grpScaleData.Controls.Add(this.btnReadCartWeight);
            this.grpScaleData.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpScaleData.Location = new System.Drawing.Point(12, 12);
            this.grpScaleData.Name = "grpScaleData";
            this.grpScaleData.Size = new System.Drawing.Size(832, 207);
            this.grpScaleData.TabIndex = 6;
            this.grpScaleData.TabStop = false;
            this.grpScaleData.Text = "Scale Data";
            // 
            // grpScaleDataReceiving
            // 
            this.grpScaleDataReceiving.Controls.Add(this.txtCharValueReceiving);
            this.grpScaleDataReceiving.Controls.Add(this.txtASCIIValueReceiving);
            this.grpScaleDataReceiving.Controls.Add(this.lblCharValueReceiving);
            this.grpScaleDataReceiving.Controls.Add(this.lblASCIIValueReceiving);
            this.grpScaleDataReceiving.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpScaleDataReceiving.Location = new System.Drawing.Point(280, 31);
            this.grpScaleDataReceiving.Name = "grpScaleDataReceiving";
            this.grpScaleDataReceiving.Size = new System.Drawing.Size(528, 98);
            this.grpScaleDataReceiving.TabIndex = 7;
            this.grpScaleDataReceiving.TabStop = false;
            this.grpScaleDataReceiving.Text = "Receiving";
            // 
            // txtCharValueReceiving
            // 
            this.txtCharValueReceiving.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCharValueReceiving.Location = new System.Drawing.Point(97, 61);
            this.txtCharValueReceiving.Margin = new System.Windows.Forms.Padding(0);
            this.txtCharValueReceiving.MaxLength = 250;
            this.txtCharValueReceiving.Name = "txtCharValueReceiving";
            this.txtCharValueReceiving.Size = new System.Drawing.Size(188, 21);
            this.txtCharValueReceiving.TabIndex = 11;
            // 
            // txtASCIIValueReceiving
            // 
            this.txtASCIIValueReceiving.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtASCIIValueReceiving.Location = new System.Drawing.Point(97, 30);
            this.txtASCIIValueReceiving.Margin = new System.Windows.Forms.Padding(0);
            this.txtASCIIValueReceiving.MaxLength = 50;
            this.txtASCIIValueReceiving.Name = "txtASCIIValueReceiving";
            this.txtASCIIValueReceiving.Size = new System.Drawing.Size(415, 21);
            this.txtASCIIValueReceiving.TabIndex = 9;
            // 
            // lblCharValueReceiving
            // 
            this.lblCharValueReceiving.AutoSize = true;
            this.lblCharValueReceiving.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCharValueReceiving.Location = new System.Drawing.Point(21, 64);
            this.lblCharValueReceiving.Name = "lblCharValueReceiving";
            this.lblCharValueReceiving.Size = new System.Drawing.Size(73, 15);
            this.lblCharValueReceiving.TabIndex = 10;
            this.lblCharValueReceiving.Text = "Char Value :";
            // 
            // lblASCIIValueReceiving
            // 
            this.lblASCIIValueReceiving.AutoSize = true;
            this.lblASCIIValueReceiving.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblASCIIValueReceiving.Location = new System.Drawing.Point(18, 33);
            this.lblASCIIValueReceiving.Name = "lblASCIIValueReceiving";
            this.lblASCIIValueReceiving.Size = new System.Drawing.Size(76, 15);
            this.lblASCIIValueReceiving.TabIndex = 8;
            this.lblASCIIValueReceiving.Text = "ASCII Value :";
            // 
            // grpScaleDataSending
            // 
            this.grpScaleDataSending.Controls.Add(this.lblCharValueSending);
            this.grpScaleDataSending.Controls.Add(this.lblASCIIValueSending);
            this.grpScaleDataSending.Controls.Add(this.txtCharValueSending);
            this.grpScaleDataSending.Controls.Add(this.txtASCIIValueSending);
            this.grpScaleDataSending.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpScaleDataSending.Location = new System.Drawing.Point(24, 30);
            this.grpScaleDataSending.Name = "grpScaleDataSending";
            this.grpScaleDataSending.Size = new System.Drawing.Size(246, 99);
            this.grpScaleDataSending.TabIndex = 6;
            this.grpScaleDataSending.TabStop = false;
            this.grpScaleDataSending.Text = "Sending";
            // 
            // lblCharValueSending
            // 
            this.lblCharValueSending.AutoSize = true;
            this.lblCharValueSending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCharValueSending.Location = new System.Drawing.Point(22, 64);
            this.lblCharValueSending.Name = "lblCharValueSending";
            this.lblCharValueSending.Size = new System.Drawing.Size(73, 15);
            this.lblCharValueSending.TabIndex = 10;
            this.lblCharValueSending.Text = "Char Value :";
            // 
            // lblASCIIValueSending
            // 
            this.lblASCIIValueSending.AutoSize = true;
            this.lblASCIIValueSending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblASCIIValueSending.Location = new System.Drawing.Point(19, 33);
            this.lblASCIIValueSending.Name = "lblASCIIValueSending";
            this.lblASCIIValueSending.Size = new System.Drawing.Size(76, 15);
            this.lblASCIIValueSending.TabIndex = 9;
            this.lblASCIIValueSending.Text = "ASCII Value :";
            // 
            // txtCharValueSending
            // 
            this.txtCharValueSending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtCharValueSending.Location = new System.Drawing.Point(99, 61);
            this.txtCharValueSending.Margin = new System.Windows.Forms.Padding(0);
            this.txtCharValueSending.MaxLength = 250;
            this.txtCharValueSending.Name = "txtCharValueSending";
            this.txtCharValueSending.Size = new System.Drawing.Size(131, 21);
            this.txtCharValueSending.TabIndex = 8;
            // 
            // txtASCIIValueSending
            // 
            this.txtASCIIValueSending.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtASCIIValueSending.Location = new System.Drawing.Point(99, 30);
            this.txtASCIIValueSending.Margin = new System.Windows.Forms.Padding(0);
            this.txtASCIIValueSending.MaxLength = 250;
            this.txtASCIIValueSending.Name = "txtASCIIValueSending";
            this.txtASCIIValueSending.Size = new System.Drawing.Size(131, 21);
            this.txtASCIIValueSending.TabIndex = 6;
            // 
            // lblAvailablePorts
            // 
            this.lblAvailablePorts.AutoSize = true;
            this.lblAvailablePorts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailablePorts.Location = new System.Drawing.Point(12, 389);
            this.lblAvailablePorts.Name = "lblAvailablePorts";
            this.lblAvailablePorts.Size = new System.Drawing.Size(138, 20);
            this.lblAvailablePorts.TabIndex = 12;
            this.lblAvailablePorts.Text = "Available Ports :";
            this.lblAvailablePorts.Visible = false;
            // 
            // SerialCommunicationFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(857, 428);
            this.Controls.Add(this.lblAvailablePorts);
            this.Controls.Add(this.grpScaleData);
            this.Controls.Add(this.grpRFIDData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SerialCommunicationFrom";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Serial Communication";
            this.Load += new System.EventHandler(this.SerialCommunicationFrom_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SerialCommunicationFrom_KeyDown);
            this.grpRFIDData.ResumeLayout(false);
            this.grpRFIDData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpScaleData.ResumeLayout(false);
            this.grpScaleDataReceiving.ResumeLayout(false);
            this.grpScaleDataReceiving.PerformLayout();
            this.grpScaleDataSending.ResumeLayout(false);
            this.grpScaleDataSending.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpRFIDData;
        private CustomControls.CustomTextbox txtCartID;
        private CustomControls.CustomLabel lblCartID;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private CustomControls.CustomButton btnReadCartID;
        private CustomControls.CustomButton btnReadCartWeight;
        private System.Windows.Forms.GroupBox grpScaleData;
        private System.Windows.Forms.GroupBox grpScaleDataReceiving;
        private CustomControls.CustomTextbox txtCharValueReceiving;
        private CustomControls.CustomTextbox txtASCIIValueReceiving;
        private CustomControls.CustomLabel lblCharValueReceiving;
        private CustomControls.CustomLabel lblASCIIValueReceiving;
        private System.Windows.Forms.GroupBox grpScaleDataSending;
        private CustomControls.CustomLabel lblCharValueSending;
        private CustomControls.CustomLabel lblASCIIValueSending;
        private CustomControls.CustomTextbox txtCharValueSending;
        private CustomControls.CustomTextbox txtASCIIValueSending;
        private CustomControls.CustomLabel lblAvailablePorts;
    }
}