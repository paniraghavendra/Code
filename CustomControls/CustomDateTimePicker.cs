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
    /// Custome date time picker control. Used it on UI everywhere. Making changes in future will become easy.
    /// The change can be made at one place and will be reflected everywhere.
    /// Created By  : Suvarna    Date :
    /// Modified By :            Date :
    /// </summary>

    public partial class CustomDateTimePicker : DateTimePicker
    {
        public CustomDateTimePicker()
        {
            InitializeComponent();            

            Font myfont = new Font("Sans Serif", 9, FontStyle.Regular);
            this.Font = myfont;

            this.Format = DateTimePickerFormat.Custom;
            this.CustomFormat = "MM/dd/yyyy";

            this.Size = new Size(92, 21);
        }

        public CustomDateTimePicker(IContainer container)
        {
            container.Add(this);

            InitializeComponent();            

            Font myfont = new Font("Sans Serif", 9, FontStyle.Regular);
            this.Font = myfont;

            this.Format = DateTimePickerFormat.Custom;
            this.CustomFormat = "MM/dd/yyyy";

            this.Size = new Size(92, 21);
        }        
    }
}
