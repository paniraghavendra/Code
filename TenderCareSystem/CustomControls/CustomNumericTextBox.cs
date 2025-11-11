using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace CustomControls
{
    /// <summary>
    /// Custome numeric textbox control with default value. Used it on UI everywhere. Making changes in future will become easy.
    /// The change can be made at one place and will be reflected everywhere.
    /// Created By  : Suvarna    Date :
    /// Modified By :            Date :
    /// </summary>

    public partial class CustomNumericTextBox : TextBox
    {
        public CustomNumericTextBox()
        {
            InitializeComponent();

            this.TextAlign = HorizontalAlignment.Right;

            if (this.Text == "" || this.Text == "0")
            {
                this.Text = "0";
            }
        }

        public CustomNumericTextBox(IContainer container)
        {
            container.Add(this);

            InitializeComponent();

            this.TextAlign = HorizontalAlignment.Right;

            if (this.Text == "" || this.Text == "0")
            {
                this.Text = "0";
            }
        }

        private void CustomNumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 31 && (e.KeyChar < '0' || e.KeyChar > '9'))
            {
                e.Handled = true;
            } 
        }

        private void CustomNumericTextBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.Text.Trim()))
            {
                this.Text = "0";
            } 
        }

        private void CustomNumericTextBox_Enter(object sender, EventArgs e)
        {
            this.SelectAll();
        }
    }
}
