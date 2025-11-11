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
    public partial class DiagForm : Form
    {
        string[] grossWts;
        string tareWt = "";
        string netWt = "";

        public DiagForm(string[] grWts, string trWt, string ntWt)
        {
            InitializeComponent();
            this.grossWts = grWts;
            this.tareWt = trWt;
            this.netWt = ntWt;
        }

        private void DiagForm_Load(object sender, EventArgs e)
        {
            this.lblGrossWt1Value.Text = grossWts[0];
            this.lblGrossWt2Value.Text = grossWts[1];
            this.lblGrossWt3Value.Text = grossWts[2];
            this.lblGrossWt4Value.Text = grossWts[3];
            this.lblGrossWt5Value.Text = grossWts[4];
            this.lblGrossWt6Value.Text = grossWts[5];
            this.lblGrossWt7Value.Text = grossWts[6];
            this.lblGrossWt8Value.Text = grossWts[7];
            this.lblGrossWt9Value.Text = grossWts[8];
            this.lblGrossWt10Value.Text = grossWts[9];
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}