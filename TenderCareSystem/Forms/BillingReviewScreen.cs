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
    public partial class BillingReviewScreen : Form
    {
        #region Private variable declarations
        private DateTime fromDate;
        private DateTime toDate;
        private int custId;
        private int costCenterId;
        #endregion


        public BillingReviewScreen()
        {
            InitializeComponent();
        }

        #region form event methods
       

        private void BillingReviewScreen_Load(object sender, EventArgs e)
        {
            //Load the combo box of customer and cost center
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, SelectAllEnum.All, 0);


            //setting the default values for selectors
            this.cboFromDateTimeHrs.SelectedIndex = 5;
            this.cboFromDateTimeMins.SelectedIndex = 0;
            this.cboTodateHrs.SelectedIndex = 5;
            this.cboTodateMins.SelectedIndex = 0;
            this.dtpToDate.Value = DateTime.Now.AddDays(+1);

            this.dtpFromDate.Value = DateTime.Now;

            if (DateTime.Now.Hour < 5)
            {
                this.dtpFromDate.Value = DateTime.Now.AddDays(-1);
                this.dtpToDate.Value = DateTime.Now;
            }



            //setting the values from setting.config file
            if (Properties.Settings.Default.FromDate >= dtpFromDate.MinDate &&
              Properties.Settings.Default.FromDate <= dtpFromDate.MaxDate)
            {
                dtpFromDate.Value = Properties.Settings.Default.FromDate;
            }
            else
            {
                dtpFromDate.Value = DateTime.Now; // Assign a fallback value
            }

            // Validate and assign ToDate
            if (Properties.Settings.Default.ToDate >= dtpToDate.MinDate &&
                Properties.Settings.Default.ToDate <= dtpToDate.MaxDate)
            {
                dtpToDate.Value = Properties.Settings.Default.ToDate;
            }
            else
            {
                dtpToDate.Value = DateTime.Now; // Assign a fallback value
            }

            if (Properties.Settings.Default.CustomerId > 0)
            {
                cboCustomer.SelectedIndex = Properties.Settings.Default.CustomerId;
            }
            if (Properties.Settings.Default.CostCenterId > 0)
            {
                cboDivision.SelectedIndex = Properties.Settings.Default.CostCenterId;
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (!validateData())
                return;

            this.setValues();





        }
        #endregion

        #region user defined methods

        private bool validateData()
        {

            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date cannot be greater than to date.");
                return false;
            }

            return true;
        }

        private void setValues()
        {
            string dtFromDateTime = cboFromDateTimeHrs.Text + ":" + cboFromDateTimeMins.Text + ":00";
            string dtToDateTime = cboTodateHrs.Text + ":" + cboTodateMins.Text + ":00";

            this.fromDate = Convert.ToDateTime(this.dtpFromDate.Value.Date.ToString("MM/dd/yyyy HH:mm:ss"));
            this.toDate = Convert.ToDateTime(this.dtpToDate.Value.Date.ToString("MM/dd/yyyy HH:mm:ss"));

            this.fromDate = this.fromDate.Add(TimeSpan.Parse(dtFromDateTime));
            this.toDate = this.toDate.Add(TimeSpan.Parse(dtToDateTime));

            this.custId = Convert.ToInt32(this.cboCustomer.SelectedValue);
            this.costCenterId = Convert.ToInt32(this.cboDivision.SelectedValue);



        }


        #endregion

    }
}
