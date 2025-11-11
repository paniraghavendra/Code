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

namespace TenderCareSystem.ReportForms
{
    public partial class CartDumpingStatusReportForm : Form
    {

        //private DateTime selectedDate;
        //private int customerId;
        //private int costCenter;
        private string pickUpNumber = string.Empty;

        public CartDumpingStatusReportForm()
        {
            InitializeComponent();
        }

        private void CartDumpingStatusReportForm_Load(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            //BL.Customer.FillDivisionComboboxForSelectedCustomer(
            //           this.cboDivision, true, SelectAllEnum.Select, 0);

        }

        private void cboDivision_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //private void LoadPickUpsBasedOnSelection()
        //{
        //    DataTable dt = new DataTable();

        //    BL.Cart.GetSRTNumberbySelection(this.selectedDate,this.customerId);



        //}

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }
    }
}
