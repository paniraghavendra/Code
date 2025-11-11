using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CustomControls
{
    /// <summary>
    /// Custome multi line textbox control. Used it on UI everywhere. Making changes in future will become easy.
    /// The change can be made at one place and will be reflected everywhere.
    /// Created By  : Suvarna    Date :
    /// Modified By :            Date :
    /// </summary>

    public partial class CustomMultilineTextBox : TextBox
    {
        public CustomMultilineTextBox()
        {
            InitializeComponent();

            Font myfont = new Font("Sans Serif", 9, FontStyle.Regular);
            this.Font = myfont;
        }

        public CustomMultilineTextBox(IContainer container)
        {
            container.Add(this);

            InitializeComponent();

            Font myfont = new Font("Sans Serif", 9, FontStyle.Regular);
            this.Font = myfont;
        }     
    }
}
