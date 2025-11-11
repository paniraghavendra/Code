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
    public partial class CartErrorLogForm : Form
    {
        public CartErrorLogForm()
        {
            InitializeComponent();
        }

        public CartErrorLogForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);

        }

        private void CartErrorLogForm_Load(object sender, EventArgs e)
        {
            this.FillGrid();
        }

        private void FillGrid()
        {
            DataTable dt = BL.Cart.GetCartRetiredErrorLog();

            dgvData.DataSource = dt;
        }
    }
}
