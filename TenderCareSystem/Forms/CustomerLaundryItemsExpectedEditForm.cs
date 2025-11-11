using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using Entities;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UpdateLaundryItemsExpectedForm.cs - File name : This class file is the code behind file 
    /// for UpdateLaundryItemsExpectedForm, 
    /// which is used to Update Laundry Items Expected
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12/13/2010(MM/dd/yyyy)
    /// Modified By     : Suvarna S.
    /// Modified Date   : 02-Jan-2012
    /// Modified Reason : Added data tracking history to tracking table only if there are changes in data.
    /// </history>

    public partial class CustomerLaundryItemsExpectedEditForm : BaseForm
    {
        #region Private variables

        private OperationEnum operation;
        private LinenItemsExpected linenItemsExpected;
        private LinenItemUpdateHistory linenItemsExpectedHistory;
        private DialogResult drResult;
        private int divisionID;
        private int categoryID;
        private int itemID;
        private string divisionName;
        private string categoryName;
        private string itemName;
        private int customerID;
        private int initialBillingMethod = 0;
        private decimal initialProcessChargePerLB = 0;
        private decimal initialProcessChargePerUnit = 0;
        private int initialAuditorWt = 0;
        private int initialAuditorPrices = 0;
        private decimal initialAvgCleanPcWt = 0;
        private int initialSampleSize = 0;
        private bool trakChangesFlag = false;
        private int initialTrackedItemStatus = 0;
        #endregion Private variables

        #region Public properties

        public LinenItemsExpected LinenItemsExpected
        {
            set
            {
                linenItemsExpected = value;
            }
            get
            {
                return linenItemsExpected;
            }
        }

        public LinenItemUpdateHistory LinenItemsExpectedHistory
        {
            set
            {
                this.linenItemsExpectedHistory = value;
            }
            get
            {
                return this.linenItemsExpectedHistory;
            }
        }

        public DialogResult DrResult
        {
            set
            {
                drResult = value;
            }
            get
            {
                return drResult;
            }
        }

        public bool TrakChangesFlag
        {
            set
            {
                this.trakChangesFlag = value;
            }
            get
            {
                return this.trakChangesFlag;
            }
        }

        #endregion Public properties

        #region Constructors

        public CustomerLaundryItemsExpectedEditForm()
        {
            InitializeComponent();
        }

        public CustomerLaundryItemsExpectedEditForm(OperationEnum Mode
            , int CategoryID, string CategoryName, int ItemID, string ItemName
            , int DivisionID, string DivisionName)
        {
            InitializeComponent();
            operation = Mode;
            categoryID = CategoryID;
            categoryName = CategoryName.Replace("&", "&&");
            itemID = ItemID;
            itemName = ItemName.Replace("&", "&&");
            divisionID = DivisionID;
            divisionName = DivisionName.Replace("&", "&&");
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function fills dropdown boxes with user list for autitor selection.
        /// Created By  : Suvarna S.    Date : 18-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillAuditorDropdowns()
        {
            BL.User.FillUserCombobox(this.cboAuditorWeight, true, SelectAllEnum.Select);
            BL.User.FillUserCombobox(this.cboAuditorPrices, true, SelectAllEnum.Select);
        }

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// Modified By : Suvarna S.    Date : 18-Nov-2011
        /// Mod Reason  : Added auditor and date controls
        /// </summary>
        public void FillControls(bool BillingMethod, double UnitCost, int NoOfItems
            , decimal CostPerPound, decimal AvgCleanPcWt, int custID
            , int auditorIDWeight, int auditorIDPrices
            , DateTime dtWeightAuditDate, DateTime dtPricesAuditDate
            , int sampleSize, bool isTrackedItem)
        {
            this.FillAuditorDropdowns();

            this.dtpPricesAuditDate.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2011"));
            this.dtpWeightAuditDate.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2011"));

            customerID = custID;

            if (BillingMethod)
            {
                rdoWeight.Checked = true;
                rdoCount.Checked = false;
                txtCostPerPound.Text = string.Format("{0:F4}", CostPerPound);
                txtAvgCleanPcWt.Text = string.Format("{0:F4}", AvgCleanPcWt);

                txtUnitCost.Text = "0.0000";
                txtUnitCost.Enabled = false;
                //Added by Ravi K on 05th Feb 2014 to keep the check box disabled when the 
                //billmethod is of items billed by weight.
                this.chkTrackedItem.Enabled = false;
            }
            else
            {
                rdoWeight.Checked = false;
                rdoCount.Checked = true;

                txtUnitCost.Text = string.Format("{0:F4}", UnitCost);
                txtAvgCleanPcWt.Text = string.Format("{0:F4}", AvgCleanPcWt);
                txtCostPerPound.Text = "0.0000";
                txtCostPerPound.Enabled = false;
                //Added by Ravi K on 05th Feb 2014 to keep the check box disabled when the 
                //billmethod is of items billed by Count.
                this.chkTrackedItem.Enabled = true;
            }

            this.cboAuditorWeight.SelectedValue = auditorIDWeight;
            this.cboAuditorPrices.SelectedValue = auditorIDPrices;
            this.dtpWeightAuditDate.Value = dtWeightAuditDate;
            this.dtpPricesAuditDate.Value = dtPricesAuditDate;

            this.txtSampleSize.Text = VC.ToString(sampleSize);
            //Added by Ravi K on 05th Feb 2014 to disply whether the item is a tracked or non tracked item.
            if (isTrackedItem)
            {
                this.chkTrackedItem.Checked = true;
            }
            else
            {
                this.chkTrackedItem.Checked = false;
            }
        }

        /// <summary>
        /// Function validates form for input.
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (rdoWeight.Checked)
            {
                if (VC.ToDecimal(txtCostPerPound.Text.Trim()) == 0)
                {
                    errorProvider.SetError(txtCostPerPound, "Please enter Rate Per Lbs.");
                    txtCostPerPound.Focus();
                    validateFlag = false;
                }

                if (VC.ToDecimal(txtAvgCleanPcWt.Text.Trim()) == 0)
                {
                    errorProvider.SetError(txtAvgCleanPcWt, "Please enter Avg. Clean. Pc. Wt.");
                    txtAvgCleanPcWt.Focus();
                    validateFlag = false;
                }

                if (this.cboAuditorWeight.SelectedIndex == 0)
                {
                    errorProvider.SetError(this.cboAuditorWeight, "Please select auditor");
                    this.cboAuditorWeight.Focus();
                    validateFlag = false;
                }
            }

            if (rdoCount.Checked)
            {
                if (VC.ToDecimal(txtUnitCost.Text.Trim()) == 0)
                {
                    errorProvider.SetError(txtUnitCost, "Please enter unit cost");
                    txtUnitCost.Focus();
                    validateFlag = false;
                }

                if (VC.ToDecimal(txtAvgCleanPcWt.Text.Trim()) == 0)
                {
                    errorProvider.SetError(txtAvgCleanPcWt, "Please enter Avg. Clean. Pc. Wt.");
                    txtAvgCleanPcWt.Focus();
                    validateFlag = false;
                }

                if (this.cboAuditorPrices.SelectedIndex == 0)
                {
                    errorProvider.SetError(this.cboAuditorPrices, "Please select auditor");
                    this.cboAuditorPrices.Focus();
                    validateFlag = false;
                }
            }

            if ((string.IsNullOrEmpty(this.txtSampleSize.Text))
                && (this.txtSampleSize.Text == "0"))
            {
                this.errorProvider.SetError(this.txtSampleSize, "Please enter sample size.");
                this.txtSampleSize.Focus();
                validateFlag = false;
            }

            return validateFlag;
        }

        private void SetValues()
        {
            List<Entities.LinenItem> objLinenItem =
                   new List<Entities.LinenItem>();
            objLinenItem = BL.LinenItem.LinenItemSelectSingleID(this.itemID);

            this.linenItemsExpectedHistory = new LinenItemUpdateHistory();

            if (!string.IsNullOrEmpty(Convert.ToString(this.itemID)))
            {
                this.linenItemsExpectedHistory.LinenItemID = this.itemID;
            }
            else
            {
                this.linenItemsExpectedHistory.LinenItemID = 0;
            }

            if ((objLinenItem.Count > 0) && (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].Name))))
            {
                this.linenItemsExpectedHistory.Name = objLinenItem[0].Name;
            }
            else
            {
                this.linenItemsExpectedHistory.Name = string.Empty;
            }

            if ((objLinenItem.Count > 0) && (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].Abbreviation))))
            {
                this.linenItemsExpectedHistory.Abbreviation = objLinenItem[0].Abbreviation;
            }
            else
            {
                this.linenItemsExpectedHistory.Abbreviation = string.Empty;
            }

            if ((objLinenItem.Count > 0) && (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].LinenItemCategoryID))))
            {
                this.linenItemsExpectedHistory.LinenItemCategoryID = objLinenItem[0].LinenItemCategoryID;
            }
            else
            {
                this.linenItemsExpectedHistory.LinenItemCategoryID = 0;
            }

            if ((objLinenItem.Count > 0) && (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].CustomerDivisionID))))
            {
                this.linenItemsExpectedHistory.CustomerDivisionID = objLinenItem[0].CustomerDivisionID;
            }
            else
            {
                this.linenItemsExpectedHistory.CustomerDivisionID = 0;
            }

            if ((objLinenItem.Count > 0) && (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].CustomerID))))
            {
                this.linenItemsExpectedHistory.CustomerID = objLinenItem[0].CustomerID;
            }
            else
            {
                this.linenItemsExpectedHistory.CustomerID = 0;
            }

            if ((objLinenItem.Count > 0) && (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].Notes))))
            {
                this.linenItemsExpectedHistory.Notes = objLinenItem[0].Notes;
            }
            else
            {
                this.linenItemsExpectedHistory.Notes = "User Updated";
            }

            if (!string.IsNullOrEmpty(Convert.ToString(this.txtAvgCleanPcWt.Text.Trim())))
            {
                this.linenItemsExpectedHistory.AvgCleanPcWeight = Convert.ToDecimal(this.txtAvgCleanPcWt.Text.Trim());
            }
            else
            {
                this.linenItemsExpectedHistory.AvgCleanPcWeight = 0;
            }

            if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToInt32(cboAuditorWeight.SelectedValue))))
            {
                this.linenItemsExpectedHistory.AuditorWeight = Convert.ToInt32(cboAuditorWeight.SelectedValue);
            }
            else
            {
                this.linenItemsExpectedHistory.AuditorWeight = 0;
            }

            if (!string.IsNullOrEmpty(Convert.ToString(this.txtSampleSize.Text.Trim())))
            {
                this.linenItemsExpectedHistory.SampleSize = Convert.ToInt32(this.txtSampleSize.Text.Trim());
            }
            else
            {
                this.linenItemsExpectedHistory.SampleSize = 0;
            }

            if (this.rdoWeight.Checked)
            {
                this.linenItemsExpectedHistory.BillingMethod = 0;
            }
            else
            {
                this.linenItemsExpectedHistory.BillingMethod = 1;
            }

            if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToInt32(cboAuditorPrices.SelectedValue))))
            {
                this.linenItemsExpectedHistory.AuditorPrices = Convert.ToInt32(this.cboAuditorPrices.SelectedValue);
            }
            else
            {
                this.linenItemsExpectedHistory.AuditorPrices = 0;
            }

            if (!string.IsNullOrEmpty(Convert.ToString(this.txtCostPerPound.Text.Trim())))
            {
                this.linenItemsExpectedHistory.CostPerPoundInDollar = Convert.ToDecimal(this.txtCostPerPound.Text.Trim());
            }
            else
            {
                this.linenItemsExpectedHistory.CostPerPoundInDollar = 0;
            }

            if (!string.IsNullOrEmpty(Convert.ToString(this.txtUnitCost.Text.Trim())))
            {
                this.linenItemsExpectedHistory.UnitCostInDollar = Convert.ToDecimal(this.txtUnitCost.Text.Trim());
            }
            else
            {
                this.linenItemsExpectedHistory.UnitCostInDollar = 0;
            }

            if ((objLinenItem.Count > 0) && (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].CreatedDate))))
            {
                this.linenItemsExpectedHistory.CreatedDate = objLinenItem[0].CreatedDate;
            }

            //Added by Ravi K on 06th Feb 2014 to add the item whether it is tracked ot non tracked item to the db.
            if (this.chkTrackedItem.Checked)
            {
                this.linenItemsExpectedHistory.IsTrackedItem = 1;
            }
            else
            {
                this.linenItemsExpectedHistory.IsTrackedItem = 0;
            }
            this.linenItemsExpectedHistory.ModifiedDate = DateTime.Now;
            this.linenItemsExpectedHistory.UserID = TenderCareInformationSystemForm.UserID;
            #region Commented
            //List<Entities.LinenItem> objLinenItem =
            //       new List<Entities.LinenItem>();
            //objLinenItem = BL.LinenItem.LinenItemSelectSingleID(this.itemID);

            //if (!string.IsNullOrEmpty(Convert.ToString(this.itemID)))
            //{
            //    objList.LinenItemID = this.itemID;
            //}
            //else
            //{
            //    objList.LinenItemID = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].Name)))
            //{
            //    objList.Name = objLinenItem[0].Name;
            //}
            //else
            //{
            //    objList.Name = string.Empty;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].Abbreviation)))
            //{
            //    objList.Abbreviation = objLinenItem[0].Abbreviation;
            //}
            //else
            //{
            //    objList.Abbreviation = string.Empty;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].LinenItemCategoryID)))
            //{
            //    objList.LinenItemCategoryID = objLinenItem[0].LinenItemCategoryID;
            //}
            //else
            //{
            //    objList.LinenItemCategoryID = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].CustomerDivisionID)))
            //{
            //    objList.CustomerDivisionID = objLinenItem[0].CustomerDivisionID;
            //}
            //else
            //{
            //    objList.CustomerDivisionID = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].CustomerID)))
            //{
            //    objList.CustomerID = objLinenItem[0].CustomerID;
            //}
            //else
            //{
            //    objList.CustomerID = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].Notes)))
            //{
            //    objList.Notes = objLinenItem[0].Notes;
            //}
            //else
            //{
            //    objList.Notes = "User Updated";
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(this.txtAvgCleanPcWt.Text.Trim())))
            //{
            //    objList.AvgCleanPcWeight = Convert.ToDecimal(this.txtAvgCleanPcWt.Text.Trim());
            //}
            //else
            //{
            //    objList.AvgCleanPcWeight = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToInt32(cboAuditorWeight.SelectedValue))))
            //{
            //    objList.AuditorWeight = Convert.ToInt32(cboAuditorWeight.SelectedValue);
            //}
            //else
            //{
            //    objList.AuditorWeight = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(this.txtSampleSize.Text.Trim())))
            //{
            //    objList.SampleSize = Convert.ToInt32(this.txtSampleSize.Text.Trim());
            //}
            //else
            //{
            //    objList.SampleSize = 0;
            //}

            //if(this.rdoWeight.Checked)
            //{
            //    objList.BillingMethod = 0;
            //}
            //else
            //{
            //    objList.BillingMethod = 1;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToInt32(cboAuditorPrices.SelectedValue))))
            //{
            //    objList.AuditorPrices = Convert.ToInt32(this.cboAuditorPrices.SelectedValue);
            //}
            //else
            //{
            //    objList.AuditorPrices = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(this.txtCostPerPound.Text.Trim())))
            //{
            //    objList.CostPerPoundInDollar = Convert.ToDecimal(this.txtCostPerPound.Text.Trim());
            //}
            //else
            //{
            //    objList.CostPerPoundInDollar = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(this.txtUnitCost.Text.Trim())))
            //{
            //    objList.UnitCostInDollar = Convert.ToDecimal(this.txtUnitCost.Text.Trim());
            //}
            //else
            //{
            //    objList.UnitCostInDollar = 0;
            //}

            //if (!string.IsNullOrEmpty(Convert.ToString(objLinenItem[0].CreatedDate)))
            //{
            //    objList.CreatedDate = objLinenItem[0].CreatedDate;
            //}

            //objList.ModifiedDate = DateTime.Now;
            //objList.UserID = TenderCareInformationSystemForm.UserID;

            //return objList;
            #endregion Commented
        }

        /// <summary>
        /// Function inserts record into linen item history table.
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void LinenItemHistoryTableInsert()
        {
            //Entities.LinenItemUpdateHistory objLinenItemUpdateHistoryInsert =
            //            new Entities.LinenItemUpdateHistory();

            //objLinenItemUpdateHistoryInsert = this.SetValues(objLinenItemUpdateHistoryInsert);

            //int id = BL.LinenItem.LinenItemDataTrackingInsert(objLinenItemUpdateHistoryInsert);
        }

        /// <summary>
        /// Modified by Ravi K      Date: 05 Feb 2014
        /// Remarks: Added New feild for identifying the item to be tracked or non tracked item.
        /// </summary>
        /// <returns></returns>
        private bool TrackChanges()
        {
            this.trakChangesFlag = false;

            // Check whether initial scan is performed.
            // If yes then check for data change. 
            // If data is changed then insert record to tracking table
            // Else do not
            string isScannedValue = BL.SystemSettings.SystemSettingsSelectValue(
                VC.ToString(Enums.SystemSettingsEnum.InitialScanPerformed), false);

            if ((!string.IsNullOrEmpty(isScannedValue)) && (Convert.ToInt32(isScannedValue) == 1))
            {
                // Check whether these is any change in data.
                if (this.CheckValueDifference())
                {
                    this.trakChangesFlag = true;

                    this.SetValues();
                }
            }

            return this.trakChangesFlag;
        }

        /// <summary>
        /// Function performs ok click actions
        /// </summary>
        /// <returns></returns>
        private bool OnOkClick()
        {
            bool OkClickflag = false;

            switch (operation)
            {
                case OperationEnum.Create:
                    if (ValidateForm())
                    {
                        OkClickflag = PickupDeliveryInsert();
                    }
                    else
                    {
                        OkClickflag = false;
                    }
                    break;

                case OperationEnum.Edit:
                    if (ValidateForm())
                    {
                        OkClickflag = PickupDeliveryUpdate();

                        this.TrackChanges();
                    }
                    else
                    {
                        OkClickflag = false;
                    }
                    break;

                default:
                    OkClickflag = true;
                    break;
            }

            return OkClickflag;
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// </summary>
        private bool PickupDeliveryInsert()
        {
            linenItemsExpected = new Entities.LinenItemsExpected();
            linenItemsExpected.LinenItemCategoryID = categoryID;
            linenItemsExpected.LinenItemID = itemID;

            bool billingMethod = false;

            if (rdoWeight.Checked)
            {
                billingMethod = true;
            }
            else
            {
                billingMethod = false;
            }

            //Added by Ravi K on 05th Feb 2014 to capture the item if it is 
            //tracked item or non tracked item.
            bool isTrackedItem = false;

            if (chkTrackedItem.Checked)
            {
                isTrackedItem = true;
            }
            else
            {
                isTrackedItem = false;
            }

            linenItemsExpected.CustomerDivisionID = divisionID;
            linenItemsExpected.BillingMethod = VC.ToByte(billingMethod);
            linenItemsExpected.UnitCostInDollar = VC.ToDecimal(txtUnitCost.Text.Trim());
            linenItemsExpected.NoOfItems = 0;
            linenItemsExpected.AvgCleanPcWeight = VC.ToDecimal(txtAvgCleanPcWt.Text.Trim());
            linenItemsExpected.CostPerPoundInDollar = VC.ToDecimal(txtCostPerPound.Text.Trim());
            linenItemsExpected.AuditorWeight = VC.ToInt32(this.cboAuditorWeight.SelectedValue);
            linenItemsExpected.AuditorPrices = VC.ToInt32(this.cboAuditorPrices.SelectedValue);
            linenItemsExpected.WeightAuditDate = this.dtpWeightAuditDate.Value;
            linenItemsExpected.PricesAuditDate = this.dtpPricesAuditDate.Value;
            linenItemsExpected.SampleSize = VC.ToInt32(this.txtSampleSize.Text.Trim());
            //Added by Ravi K on 05th Feb 2014 to save the staus if the item is tracked item or non tracked item
            linenItemsExpected.IsTrackedItem = VC.ToByte(isTrackedItem);
            return true;
        }

        /// <summary>
        /// Function checks if the values are changed.
        /// If changed then returns true
        /// else returns false
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckValueDifference()
        {
            bool isDiffrent = false;

            if (!isDiffrent)
            {
                int currentBillingMethod = 0;

                if (this.rdoWeight.Checked)
                {
                    currentBillingMethod = 0;
                }
                else
                {
                    currentBillingMethod = 1;
                }

                if (this.initialBillingMethod != currentBillingMethod)
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialProcessChargePerLB != Convert.ToDecimal(this.txtCostPerPound.Text.Trim()))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialProcessChargePerUnit != Convert.ToDecimal(this.txtUnitCost.Text.Trim()))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialAuditorWt != Convert.ToInt32(this.cboAuditorWeight.SelectedValue))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialAuditorPrices != Convert.ToInt32(this.cboAuditorPrices.SelectedValue))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialAvgCleanPcWt != Convert.ToDecimal(this.txtAvgCleanPcWt.Text.Trim()))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialSampleSize != Convert.ToInt32(this.txtSampleSize.Text.Trim()))
                {
                    isDiffrent = true;
                }
            }
            //Added by Ravi K on 05th Feb 2014 to verify if the previous value for the Tracked item is same or different.
            if (!isDiffrent)
            {
                if (this.initialTrackedItemStatus != Convert.ToInt32(this.chkTrackedItem.Checked))
                {
                    isDiffrent = true;
                }
            }

            return isDiffrent;
        }

        /// <summary>
        /// Function updates data to database through form EDM
        /// </summary>
        private bool PickupDeliveryUpdate()
        {
            linenItemsExpected = new Entities.LinenItemsExpected();

            bool billingMethod = false;

            if (rdoWeight.Checked)
            {
                billingMethod = false;
                //written by  Ravi K on 06th Feb 2014 to make the check property false
                //when billing methos is items billed by weight.
                this.chkTrackedItem.Checked = false;
            }
            else
            {
                billingMethod = true;
            }
            //Added by Ravi K on 05th Feb 2014 to mark the item as Tracked Item
            bool isTrackedItem = false;

            if (chkTrackedItem.Checked)
            {
                isTrackedItem = true;
            }
            else
            {
                isTrackedItem = false;
            }

            linenItemsExpected.BillingMethod = Convert.ToByte(billingMethod);
            linenItemsExpected.UnitCostInDollar = VC.ToDecimal(txtUnitCost.Text.Trim());
            linenItemsExpected.NoOfItems = 0;
            linenItemsExpected.AvgCleanPcWeight = VC.ToDecimal(txtAvgCleanPcWt.Text.Trim());
            linenItemsExpected.CostPerPoundInDollar = VC.ToDecimal(txtCostPerPound.Text.Trim());
            linenItemsExpected.AuditorWeight = VC.ToInt32(this.cboAuditorWeight.SelectedValue);
            linenItemsExpected.AuditorPrices = VC.ToInt32(this.cboAuditorPrices.SelectedValue);
            linenItemsExpected.WeightAuditDate = this.dtpWeightAuditDate.Value;
            linenItemsExpected.PricesAuditDate = this.dtpPricesAuditDate.Value;
            linenItemsExpected.SampleSize = VC.ToInt32(this.txtSampleSize.Text.Trim());
            //Added by Ravi K on 05th Feb 2014 to mark the item as tracked item.x
            linenItemsExpected.IsTrackedItem = Convert.ToByte(isTrackedItem);
            return true;
        }

        #endregion Functions

        #region Events
        /// <summary>
        /// Modified by: Ravi K     Date: 05th Feb 2014
        /// Remarks: Added the  functionality to pickup the inital value for Tracked Item
        ///          check box status to cross check at the time of updating the Item details.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateLaundryItemsExpectedDetailsForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = "Customers\\Editor\\Contracted Items [Edit]";
                grpItemDetails.Text = "Customer Cost Center: " + divisionName +
                    "       Linen Item Category: " + categoryName + "       Linen Item: " + itemName;

                rdoWeight_CheckedChanged(sender, e);

                if (rdoWeight.Checked)
                {
                    this.initialBillingMethod = 0;
                }
                else
                {
                    this.initialBillingMethod = 1;
                }

                this.initialProcessChargePerLB = Convert.ToDecimal(this.txtCostPerPound.Text.Trim());
                this.initialProcessChargePerUnit = Convert.ToDecimal(this.txtUnitCost.Text.Trim());
                this.initialAuditorWt = Convert.ToInt32(this.cboAuditorWeight.SelectedValue);
                this.initialAuditorPrices = Convert.ToInt32(this.cboAuditorPrices.SelectedValue);
                //this.initialAuditDateWt = this.dtpWeightAuditDate.Value;
                //this.initialAuditDatePc = this.dtpPricesAuditDate.Value;
                this.initialAvgCleanPcWt = Convert.ToDecimal(this.txtAvgCleanPcWt.Text.Trim());
                this.initialSampleSize = Convert.ToInt32(this.txtSampleSize.Text);
                //this.initialNoOfItems = Convert.ToInt32(this.txtNumberOfItems.Text);

                //Added by Ravi K on 05th Feb 2014 to Idenfity the initial value for item being marked as tracked or non tracked item.
                if (this.chkTrackedItem.Checked)
                {
                    this.initialTrackedItemStatus = 1;
                }
                else
                {
                    this.initialTrackedItemStatus = 0;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (OnOkClick())
                {
                    drResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    drResult = DialogResult.Cancel;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                drResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtRatePerItem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtUnitCost, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtWeightPerItem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtAvgCleanPcWt, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtRatePerPound_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtCostPerPound, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CustomerLaundryItemsExpectedEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    btnCancel.PerformClick();
                }
            }
            catch (Exception)
            {
                // Exception is not displayed
                // Becouse its will display message for every key press.
            }
        }

        private void rdoWeight_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtCostPerPound, string.Empty);
                errorProvider.SetError(txtAvgCleanPcWt, string.Empty);
                errorProvider.SetError(txtUnitCost, string.Empty);

                if (rdoWeight.Checked)
                {
                    txtCostPerPound.Enabled = true;
                    txtUnitCost.Enabled = false;

                    if (VC.ToDecimal(txtCostPerPound.Text) == 0)
                    {
                        decimal bulkCost = BL.Customer.GetBulkCost(customerID, divisionID);
                        txtCostPerPound.Text = string.Format("{0:F4}", bulkCost);
                    }
                    txtUnitCost.Text = "0.0000";
                    //this.cboAuditorPrices.SelectedIndex = 0;
                    lblStarUnitProcessCharge.Visible = false;
                    lblStarPerLbProcessCharge.Visible = true;
                    //Added by Ravi K to uncheck the Tracked Item check box when the item is billed by weight.
                    this.chkTrackedItem.Checked = false;
                    this.grpChargeAudit.Enabled = false;
                    this.grpWeightAudit.Enabled = true;
                }
                else
                {
                    this.grpChargeAudit.Enabled = true;
                    this.grpWeightAudit.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void rdoCount_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdoCount.Checked)
                {
                    txtCostPerPound.Enabled = false;
                    txtUnitCost.Enabled = true;

                    txtUnitCost.Text = VC.ToString(BL.LinenItem.GetUnitCost(itemID));
                    txtCostPerPound.Text = "0.0000";
                    //txtAvgCleanPcWt.Text = "0.0000";
                    //txtSampleSize.Text = "0";
                    //this.cboAuditorWeight.SelectedIndex = 0;
                    lblStarUnitProcessCharge.Visible = true;
                    lblStarPerLbProcessCharge.Visible = false;

                    this.grpWeightAudit.Enabled = false;
                    this.grpChargeAudit.Enabled = true;
                    //Added by Ravi K on 05th Feb 2014 to keep the check box disabled when the 
                    //billmethod is of items billed by weight.
                    this.chkTrackedItem.Enabled = true;

                    if (this.initialTrackedItemStatus == 1)
                    {
                        this.chkTrackedItem.Checked = true;
                    }
                    else
                    {
                        this.chkTrackedItem.Checked = false;
                    }
                    //Written by Ravi K on 29th Apr 2014 to default the Auditor to current logged in user and
                    //Audit date to current DateTime.
                    this.cboAuditorPrices.SelectedValue = TenderCareInformationSystemForm.UserID;
                    this.dtpPricesAuditDate.Value = DateTime.Now;
                }
                else
                {
                    this.grpWeightAudit.Enabled = true;
                    this.grpChargeAudit.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void chkUseDivisionsBulkProcessCharge_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkUseDivisionsBulkProcessCharge.Checked)
                {
                    decimal bulkCost = BL.Customer.GetBulkCost(this.customerID, this.divisionID);
                    this.txtCostPerPound.Text = string.Format("{0:F4}", bulkCost);
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboAuditorWeight_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboAuditorWeight, string.Empty);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboAuditorPrices_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboAuditorPrices, string.Empty);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtAvgCleanPcWt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtAvgCleanPcWt, string.Empty);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUnitCost_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtUnitCost, string.Empty);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}