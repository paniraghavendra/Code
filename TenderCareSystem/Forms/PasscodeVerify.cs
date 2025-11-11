using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    public partial class PasscodeVerify : Form
    {
        public bool isVerify = false;

        public PasscodeVerify()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string passcode = TenderCareInformationSystemForm.UserName + DateTime.Now.ToString("MM/dd/yyyy");
            passcode = passcode.Replace("/", "");

            if (txtPasscode.Text.Trim() == passcode)
            {
                isVerify = true;
                this.Close();
            }
            else
            {
                isVerify = false;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            isVerify = false;
            this.Close();
        }
    }
}
