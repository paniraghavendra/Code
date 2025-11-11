using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    public partial class BillingUnderConstructionForm : Form
    {
        public BillingUnderConstructionForm()
        {
            InitializeComponent();
        }

        public BillingUnderConstructionForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
