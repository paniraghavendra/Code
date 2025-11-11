using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class NewLinenComparisionReportForm : Form
    {
        public NewLinenComparisionReportForm()
        {
            InitializeComponent();
        }

        private void NewLinenComparisionReportForm_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {
            BL.Customer.FillCustomerCombobox(
                      this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.CustomerDivision.FillDivisionCombobox(
            this.cboDivision, true, Enums.SelectAllEnum.Select);
        }
    }
}
