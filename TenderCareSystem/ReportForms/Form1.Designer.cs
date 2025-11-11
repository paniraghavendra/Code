namespace TenderCareSystem.ReportForms
{
    partial class Form1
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
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.checkBoxListLICSpa = new CustomControls.CustomCheckedListBox(this.components);
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.checkBoxListLICFandB = new CustomControls.CustomCheckedListBox(this.components);
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.checkBoxListLICRooms = new CustomControls.CustomCheckedListBox(this.components);
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.checkBoxListLICSpa);
            this.groupBox5.Location = new System.Drawing.Point(518, 78);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(239, 287);
            this.groupBox5.TabIndex = 13;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Cost Center - Spa";
            // 
            // checkBoxListLICSpa
            // 
            this.checkBoxListLICSpa.CheckOnClick = true;
            this.checkBoxListLICSpa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.checkBoxListLICSpa.FormattingEnabled = true;
            this.checkBoxListLICSpa.Location = new System.Drawing.Point(6, 28);
            this.checkBoxListLICSpa.Name = "checkBoxListLICSpa";
            this.checkBoxListLICSpa.Size = new System.Drawing.Size(227, 251);
            this.checkBoxListLICSpa.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.checkBoxListLICFandB);
            this.groupBox4.Location = new System.Drawing.Point(269, 78);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(239, 287);
            this.groupBox4.TabIndex = 12;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Cost Center - F&&B";
            // 
            // checkBoxListLICFandB
            // 
            this.checkBoxListLICFandB.CheckOnClick = true;
            this.checkBoxListLICFandB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.checkBoxListLICFandB.FormattingEnabled = true;
            this.checkBoxListLICFandB.Location = new System.Drawing.Point(6, 28);
            this.checkBoxListLICFandB.Name = "checkBoxListLICFandB";
            this.checkBoxListLICFandB.Size = new System.Drawing.Size(227, 251);
            this.checkBoxListLICFandB.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.checkBoxListLICRooms);
            this.groupBox3.Location = new System.Drawing.Point(13, 78);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(239, 287);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Cost Center - Rooms";
            // 
            // checkBoxListLICRooms
            // 
            this.checkBoxListLICRooms.CheckOnClick = true;
            this.checkBoxListLICRooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.checkBoxListLICRooms.FormattingEnabled = true;
            this.checkBoxListLICRooms.Location = new System.Drawing.Point(6, 28);
            this.checkBoxListLICRooms.Name = "checkBoxListLICRooms";
            this.checkBoxListLICRooms.Size = new System.Drawing.Size(227, 251);
            this.checkBoxListLICRooms.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 443);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox5.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox5;
        private CustomControls.CustomCheckedListBox checkBoxListLICSpa;
        private System.Windows.Forms.GroupBox groupBox4;
        private CustomControls.CustomCheckedListBox checkBoxListLICFandB;
        private System.Windows.Forms.GroupBox groupBox3;
        private CustomControls.CustomCheckedListBox checkBoxListLICRooms;
    }
}