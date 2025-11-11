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
    public partial class VersionInfoForm : Form
    {
        #region Variables

        private string caption = string.Empty;

        #endregion

        #region Public Properties

        public string Caption
        {
            set
            {
                this.caption = value;
            }
            get
            {
                return this.caption;
            }
        }

        #endregion

        #region Constructors

        public VersionInfoForm()
        {
            InitializeComponent();
        }

        public VersionInfoForm(string menu)
        {
            InitializeComponent();
            this.caption = menu;
        }

        #endregion Constructors

        #region Form Events

        private void btnOk_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion Form Events
    }
}
