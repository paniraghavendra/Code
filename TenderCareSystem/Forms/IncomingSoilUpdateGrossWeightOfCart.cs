using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    public partial class IncomingSoilUpdateGrossWeightOfCart : Form
    {

        private string caption = string.Empty;
        private string incomingSoilNumber = string.Empty;
        private string deliverToName = string.Empty;
        private string weighmasterName = string.Empty;
        private string driverName = string.Empty;
        private string dateTimeProcessed = string.Empty;
        private string pickupDateTime = string.Empty;
        public bool isCheck = false;
        private string grossWt = "0";
        private string tareWt = "0";
        private string NetWt = "0";
        private string Id = string.Empty;
        private string customerId = string.Empty;
        private string customerDivisionID = string.Empty;
        private int LinenTypeId;

        public IncomingSoilUpdateGrossWeightOfCart()
        {
            InitializeComponent();
        }

        private void IncomingSoilUpdateGrossWeightOfCart_Load(object sender, EventArgs e)
        {
            BindCostCenterComboBox();
            BindLinenTypeComboBox();
            txtGrossWeight.Text = Math.Round(Convert.ToDecimal(this.grossWt)).ToString();
            txtNetWt.Text = Math.Round(Convert.ToDecimal(this.NetWt)).ToString();
            txtTareWt.Text = this.tareWt;

        }
        private void BindCostCenterComboBox()
        {
            try
            {
                DataSet ds = Common.Inline_Process("select * from CustomerDivision");
                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    this.CostCenterCbo.DataSource = dt;
                    this.CostCenterCbo.DisplayMember = "Division";
                    this.CostCenterCbo.ValueMember = "ID";
                    this.CostCenterCbo.SelectedValue = this.customerDivisionID;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        private void BindLinenTypeComboBox()
        {
            this.LinenTypeCombo.DisplayMember = "Text";
            this.LinenTypeCombo.ValueMember = "Value";

            var items = new[] { 
                        new { Text = "Audit", Value = 12 }, 
                        new { Text = "Circulating", Value = 1 }, 
                        new { Text = "Discards", Value = 10 },
                        new { Text = "Hypoallergenic", Value = 5 },
                        new { Text = "Inventory", Value = 3 },
                        new { Text = "New Linen", Value = 2 }, 
                        new { Text = "Not Our Linen", Value = 9 }, 
                        new { Text = "Soil Counts", Value = 4 },
                        new { Text = "Stained", Value = 11 }
                        };

            this.LinenTypeCombo.DataSource = items;
            this.LinenTypeCombo.SelectedValue = LinenTypeId;
        }

        public IncomingSoilUpdateGrossWeightOfCart(string Id, string inSoilNumber, string grossWt, string netWt, string tareWt, string customerId, string CustomerDivisionID, int LinenTypeId)
        {
            InitializeComponent();
            this.Id = Id;
            this.incomingSoilNumber = inSoilNumber;
            this.grossWt = grossWt;
            this.NetWt = netWt;
            this.tareWt = tareWt;
            this.customerId = customerId;
            this.customerDivisionID = CustomerDivisionID;
            this.LinenTypeId = LinenTypeId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateCartDetails();
            }
            catch (Exception ex)
            {                
                Classes.Common.DisplayError(ex);
            }
        }

        private void UpdateCartDetails()
        {
            string grossVal = txtGrossWeight.Text;
            string TareWtVal = txtTareWt.Text;
            string NetWtVal = txtNetWt.Text;
            bool isValid = false;
            int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByCustomerId(Classes.VC.ToInt32(this.customerId));
            int CustomerDivisionID = CostCenterCbo.SelectedValue == null ? 0 : Convert.ToInt32(CostCenterCbo.SelectedValue);
            int LinenTypeId = LinenTypeCombo.SelectedValue == null ? 0 : Convert.ToInt32(LinenTypeCombo.SelectedValue);
            isValid = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, CustomerDivisionID, LinenTypeId);

            if (isValid)
            {
                BL.IncomingSoil.IncomingSoilDetailGrossWtUpdate(Classes.VC.ToInt32(this.Id), this.incomingSoilNumber, Classes.VC.ToDecimal(grossVal), Classes.VC.ToDecimal(NetWtVal), CustomerDivisionID,LinenTypeId);
                MessageBox.Show("Cart Details updated successfully!!!");
                this.Close();

                Form frm1 = Application.OpenForms["IncomingSoilUpdateGrossWeightOfCart"]; //it should works
                //frm.Load();
                frm1.Close();
                CloseAllInstancesOfForms(frm1);


                Form frm = Application.OpenForms["OutgoingCleanUpdateGrossWeight"]; //it should works
                //frm.Load();
                frm.Close();
                CloseAllInstancesOfForms(frm);

                this.EditClick();
            }

        }
        private bool ValidateGrossValue(string grossVal, string TareWtVal, int MaxCartWt,int CustomerDivisionID,int LinenTypeID)
        {
            bool validateFlag = true;
            if (Classes.VC.ToDecimal(grossVal) > MaxCartWt)
            {
                MessageBox.Show("Gross Weight cannot be greater than maximum cart weight!!!");
                validateFlag = false;
            }
            if ((string.IsNullOrEmpty(grossVal)) ||
                    (Classes.VC.ToDecimal(grossVal) == 0))
            {
                MessageBox.Show("Gross weight cannot be empty!!!" );
                validateFlag = false;
            }
            if (((VC.ToDecimal(grossVal) - VC.ToDecimal(TareWtVal)) <= -10))
            {
                MessageBox.Show("Gross Weight cannot be Less than the \nTare Weight beyond 10 Lbs, \n to Consider a Cart as Empty!!!");
                validateFlag = false;
            }
            if (CustomerDivisionID < 1)
            {
                MessageBox.Show("Please Select a Cost Center!!!");
                validateFlag = false;
            }
            if (LinenTypeID<1)
            {
                MessageBox.Show("Please Select a Type!!!");
                validateFlag = false;
            }
            return validateFlag;
        }

        private void txtGrossWeight_Leave(object sender, EventArgs e)
        {
            string grossVal = txtGrossWeight.Text;
            string TareWtVal = txtTareWt.Text;
            string NetWtVal = txtNetWt.Text;
            string calculatedNetValue = "0";
            int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByCustomerId(Classes.VC.ToInt32(this.customerId));
            int CustomerDivisionID = CostCenterCbo.SelectedValue == null ? 0 : Convert.ToInt32(CostCenterCbo.SelectedValue);
            int LinenTypeID = LinenTypeCombo.SelectedValue == null ? 0 : Convert.ToInt32(LinenTypeCombo.SelectedValue);
            bool isValid = false;
            try
            {
                isValid = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, CustomerDivisionID, LinenTypeID);
                if (isValid)
                {
                    calculatedNetValue = (Classes.VC.ToDecimal(grossVal) - Classes.VC.ToDecimal(TareWtVal)).ToString();
                    txtNetWt.Text = calculatedNetValue;
                }
                else
                {
                    txtGrossWeight.Focus();
                }
            }
            catch (Exception ex)
            {                
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtGrossWeight_Enter(object sender, EventArgs e)
        {
            //string grossVal = txtGrossWeight.Text;
            //string TareWtVal = txtTareWt.Text;
            //string NetWtVal = txtNetWt.Text;
            //string calculatedNetValue = "0";
            //int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByCustomerId(Classes.VC.ToInt32(this.customerId));
            //bool isValid = false;
            //try
            //{
            //    isValid = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt);
            //    if (isValid)
            //    {
            //        calculatedNetValue = (Classes.VC.ToDecimal(grossVal) - Classes.VC.ToDecimal(TareWtVal)).ToString();
            //        txtNetWt.Text = calculatedNetValue;
            //    }
            //    else
            //    {
            //        txtGrossWeight.Focus();
            //    }
            //}
            //catch (Exception ex)
            //{

            //    Classes.Common.DisplayError(ex);
            //}
        }

        private void txtGrossWeight_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string grossVal = txtGrossWeight.Text;
                string TareWtVal = txtTareWt.Text;
                string NetWtVal = txtNetWt.Text;
                string calculatedNetValue = "0";
                int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByCustomerId(Classes.VC.ToInt32(this.customerId));
                int CustomerDivisionID = CostCenterCbo.SelectedValue == null ? 0 : Convert.ToInt32(CostCenterCbo.SelectedValue);
                int LinenTypeID = LinenTypeCombo.SelectedValue == null ? 0 : Convert.ToInt32(LinenTypeCombo.SelectedValue);
                bool isValid = false;
                try
                {
                    isValid = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, CustomerDivisionID, LinenTypeID);
                    if (isValid)
                    {
                        calculatedNetValue = (Classes.VC.ToDecimal(grossVal) - Classes.VC.ToDecimal(TareWtVal)).ToString();
                        txtNetWt.Text = calculatedNetValue;
                    }
                    else
                    {
                        txtGrossWeight.Focus();
                    }
                }
                catch (Exception ex)
                {
                    Classes.Common.DisplayError(ex);
                }
            }                       
        }
        private void EditClick()
        {
         
                    string ID =this.Id;
                    string incomingSoilNumber =this.incomingSoilNumber;
                    string customerName =this.deliverToName;
                    string weighmasterName =this.weighmasterName;
                    string driverName = this.driverName;
                    string datetimeProcessed =this.dateTimeProcessed;
                    string datetimePickedup =this.pickupDateTime;
                    string customerId = this.customerId;

                    OutgoingCleanUpdateGrossWeight objIncomingSoilDisplayForm =
                        new OutgoingCleanUpdateGrossWeight(ID, incomingSoilNumber
                            , customerName, weighmasterName
                            , driverName, datetimeProcessed, datetimePickedup, customerId);
                    objIncomingSoilDisplayForm.ShowDialog();                            
        }

        private void CloseAllInstancesOfForms(Form obj)
        {
            Form frm1 = Application.OpenForms["IncomingSoilUpdateGrossWeightOfCart"]; //it should works

            List<Form> formsToClose = new List<Form>();
            foreach (Form form in Application.OpenForms)
            {
                if (form == frm1)
                {
                    formsToClose.Add(form);
                }
            }

            formsToClose.ForEach(f => f.Close());
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
            
        }

    }
}
