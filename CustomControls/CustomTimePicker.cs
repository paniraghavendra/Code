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
    /// Custome time picker control. Used it on UI everywhere. Making changes in future will become easy.
    /// The change can be made at one place and will be reflected everywhere.
    /// Created By  : Suvarna    Date :
    /// Modified By :            Date :
    /// </summary>

    public partial class CustomTimePicker : DateTimePicker
    {
        public CustomTimePicker()
        {
            InitializeComponent();

            Font myfont = new Font("Sans Serif", 9, FontStyle.Regular);
            this.Font = myfont;

            this.Format = DateTimePickerFormat.Time;
            
            this.Size = new Size(94, 21);
        }

        public CustomTimePicker(IContainer container)
        {
            container.Add(this);

            InitializeComponent();

            Font myfont = new Font("Sans Serif", 9, FontStyle.Regular);
            this.Font = myfont;

            this.Format = DateTimePickerFormat.Time;

            this.Size = new Size(94, 21);
        }        
    }
}
