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
    /// Custome textbox control. Used it on UI everywhere. Making changes in future will become easy.
    /// The change can be made at one place and will be reflected everywhere.
    /// Created By  : Suvarna    Date :
    /// Modified By :            Date :
    /// </summary>

    public partial class CustomTextbox : TextBox
    {
        public CustomTextbox()
        {
            InitializeComponent();

            Font myfont = new Font("Sans Serif", 9, FontStyle.Regular);
            this.Font = myfont;
        }

        public CustomTextbox(IContainer container)
        {
            container.Add(this);

            InitializeComponent();                       
            
           
            Font myfont = new Font("Sans Serif", 9, FontStyle.Regular);
            this.Font = myfont;
        }           
    }
}
