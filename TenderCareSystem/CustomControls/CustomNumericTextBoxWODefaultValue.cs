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
    /// Custome numeric textbox control without default value. Used it on UI everywhere. Making changes in future will become easy.
    /// The change can be made at one place and will be reflected everywhere.
    /// Created By  : Suvarna    Date :
    /// Modified By :            Date :
    /// </summary>

    public partial class CustomNumericTextBoxWODefaultValue : TextBox
    {
        public CustomNumericTextBoxWODefaultValue()
        {
            InitializeComponent();
            
            this.TextAlign = HorizontalAlignment.Right;
        }

        public CustomNumericTextBoxWODefaultValue(IContainer container)
        {
            container.Add(this);

            InitializeComponent();

            this.TextAlign = HorizontalAlignment.Right;
        }

        private void CustomNumericTextBoxWODefaultValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 31 && (e.KeyChar < '0' || e.KeyChar > '9'))
            {
                e.Handled = true;
            } 
        }       

        private void CustomNumericTextBoxWODefaultValue_Enter(object sender, EventArgs e)
        {
            this.SelectAll();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (Keys.Tab == keyData)
            {
                return true;
            }

            return base.IsInputKey(keyData);
        }
    }
}