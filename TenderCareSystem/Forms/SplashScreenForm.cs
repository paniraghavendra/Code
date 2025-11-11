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
    public partial class SplashScreenForm : BaseForm
    {        
        #region Constructor

        public SplashScreenForm()
        {
            InitializeComponent();
        }

        #endregion Constructor

        #region Form Events

        private void timer1_Tick(object sender, EventArgs e)
        {               
            this.Close();
        }

        #endregion Form Events
    }
}
