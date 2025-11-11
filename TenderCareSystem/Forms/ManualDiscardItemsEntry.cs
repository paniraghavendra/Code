using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class ManualDiscardItemsEntry : Form
    {
        public ManualDiscardItemsEntry()
        {
            InitializeComponent();
        }

        public ManualDiscardItemsEntry(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }

        private void ManualDiscardItemsEntry_Load(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);

            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboCostCentre, true, SelectAllEnum.Select, 0);
        }
    }
}
