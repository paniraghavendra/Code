using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Enums;
using System.Reflection;
using TenderCareSystem.Classes;
using System.IO;
using System.Text.RegularExpressions;
using System.Configuration;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CustomersCreateEditDeleteForm.cs - File name : This class file is the code behind file 
    /// for CustomersCreateEditDeleteForm, 
    /// which is used to view, create, edit and delete Customers
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/09/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --CustomerLinenItemsExpectedUpdate
    /// Modified Reason :
    /// </history>

    public partial class CustomerCreateEditForm : BaseForm
    {
        #region Private variables

        private int id = 0;
        private OperationEnum operation;
        private string name = string.Empty;
        private DialogResult drResult;
        private Customer customer;
        private string itemIDs = string.Empty;
        private string categoryIDs = string.Empty;
        //private DataTable dtDeliveryDetails;
        private DataTable dtLinenItemsExpected;
        private DataTable dtItems;
        private int invFrequency = 0;
        private int startDay = 0;
        private int startDay1 = 0;
        private int selectedIndexDivisions;
        private bool enterFlag = false;
        private bool downFlag = false;
        private bool handleFlag;
        private int divisionID = 0;
        private string preservedInitialDirectory = string.Empty;
        private OpenFileDialog dialog = new OpenFileDialog();
        private DataTable dtFileList;
        private bool IsTabPressed;
        private DataTable dtNewLinenItems;
        private Entities.LinenItemUpdateHistory objLinenItemUpdateHistoryInsert;
        private bool trakChangesFlag = false;
        private int callFrom = 0;
        private int itemID = 0;
        private int categoryID = 0;
        private string itemName = string.Empty;
        private string categoryName = string.Empty;
        private string divisionName = string.Empty;

        private Byte CustomerStatus=0;
        private DataTable dtReportList;
        private int reportID = 0;
        private bool fAndBFlag = false;
        private bool roomsFlag = false;
        private bool spaFlag = false;
        private byte customerPrevStatus;

        private SoilLinenArrivalConditionEnum soilArrivalEnum = SoilLinenArrivalConditionEnum.UnSorted;
        #endregion Private variables

        #region Public properties

        public int Id
        {
            set
            {
                id = value;
            }
            get
            {
                return id;
            }
        }

        public int CallFrom
        {
            set
            {
                this.callFrom = value;
            }
            get
            {
                return this.callFrom;
            }
        }

        public int ItemID
        {
            set
            {
                this.itemID = value;
            }
            get
            {
                return this.itemID;
            }
        }

        public int CategoryID
        {
            set
            {
                this.categoryID = value;
            }
            get
            {
                return this.categoryID;
            }
        }

        public int DivisionID
        {
            set
            {
                this.divisionID = value;
            }
            get
            {
                return this.divisionID;
            }
        }

        public string ItemName
        {
            set
            {
                this.itemName = value;
            }
            get
            {
                return this.itemName;
            }
        }

        public string CategoryName
        {
            set
            {
                this.categoryName = value;
            }
            get
            {
                return this.categoryName;
            }
        }

        public string DivisionName
        {
            set
            {
                this.divisionName = value;
            }
            get
            {
                return this.divisionName;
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

        public Customer Customer
        {
            set
            {
                customer = value;
            }
            get
            {
                return customer;
            }
        }

        public int ReportId
        {
            set
            {
                reportID = value;
            }
            get
            {
                return reportID;
            }
        }

        public bool FAndBFlag
        {
            set
            {
                fAndBFlag = value;
            }
            get
            {
                return fAndBFlag;
            }
        }

        public bool RoomsFlag
        {
            set
            {
                roomsFlag = value;
            }
            get
            {
                return roomsFlag;
            }
        }

        public bool SpaFlag
        {
            set
            {
                spaFlag = value;
            }
            get
            {
                return spaFlag;
            }
        }
        #endregion Public properties

        #region Constructors

        public CustomerCreateEditForm()
        {
            InitializeComponent();
        }

        public CustomerCreateEditForm(OperationEnum Mode)
        {
            InitializeComponent();
            operation = Mode;
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date: 13th Feb 2013
        /// Remarks: Added a new constructor for Customer Status 
        /// </summary>
        /// <param name="Mode"></param>
        public CustomerCreateEditForm(OperationEnum Mode, Byte CustomerStatus)
        {
            InitializeComponent();
            operation = Mode;
        }

        #endregion Constructors

        #region General Functions

        public void ResolveCodeSmellIssue(){
            if (this.IsTabPressed || this.CustomerStatus == 1) { }
        }


        /// <summary>
        /// Function makes entry in event log.
        /// Created By  : Suvarna S.    Date : 02-December-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
        {
            int gridviewRowCount = 0;

            if (this.dgvItemDetails.Rows.Count > 0)
            {
                gridviewRowCount = this.dgvItemDetails.Rows.Count;
            }

            int datatableRowCount = 0;

            if ((this.dgvItemDetails != null) && (this.dgvItemDetails.Rows.Count > 0))
            {
                datatableRowCount = this.dgvItemDetails.Rows.Count;
            }

            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Customer CRUD";
            objEventLog.OperationType = VC.ToString(this.operation);
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = id + " " +
                " this.dgvItemDetails row count - " + gridviewRowCount + " " +
                " dtFinalTable row count - " + datatableRowCount + " " +
                " Main Operation - " + VC.ToString(this.operation) + " " +
                " Sub Operation - " + id;

            BL.EventLog.EventLogInsert(objEventLog);
        }

        /// <summary>
        /// Function disables group boxes in view mode
        /// </summary>        
        public void DisableInViewMode()
        {
            btnAddLinenItemsExpected.Enabled = false;
            btnEditLinenItemsExpected.Enabled = false;
            btnDeleteLinenItemsExpected.Enabled = false;
            txtCustomerDivisionLookup.Enabled = false;
            cboBillingMethod.Enabled = false;

            if (operation == OperationEnum.View)
            {
                txtDeliverToName.Enabled = false;
                txtAddressLine1.Enabled = false;
                txtAddressLine2.Enabled = false;
                txtCity.Enabled = false;
                cboPreferredCartColor1.Enabled = false;
                txtPreferredCartColor1.Enabled = false;
                cboPreferredCartColor2.Enabled = false;
                txtPreferredCartColor2.Enabled = false;
                cboPreferredCartColor3.Enabled = false;
                txtPreferredCartColor3.Enabled = false;
                cboPreferredCartColor4.Enabled = false;
                txtPreferredCartColor4.Enabled = false;
                cboPreferredCartColor5.Enabled = false;
                txtPreferredCartColor5.Enabled = false;
                chkSuppressAllWtInfoOnDMReprort.Enabled = false;
                cboState.Enabled = false;
                txtZipCode.Enabled = false;
                txtBillToName.Enabled = false;
                txtAddLine1.Enabled = false;
                txtAddLine2.Enabled = false;
                txtCity1.Enabled = false;
                cboState1.Enabled = false;
                txtZipCode1.Enabled = false;
                txtAttentionTo.Enabled = false;
                //btnAdd.Enabled = false;
                //btnEdit.Enabled = false;
                //btnDelete.Enabled = false;
                txtNotes.Enabled = false;
                //Added by Umesh 
                txtCustomerAbbreviation.Enabled = false;

                cboStatus.Enabled = false;
                btnUpdateInvoiceInformation.Enabled = false;
                //cboNumberOfPickupDeliveries.Enabled = false;
                txtEmail.Enabled = false;
                btnOK.Enabled = false;
                rdoSoiledLinenToArriveSortedYes.Enabled = false;
                rdoSoiledLinenToArriveSortedNo.Enabled = false;
                rdoReasonabilityTestYes.Enabled = false;
                rdoReasonabilityTestNo.Enabled = false;
                txtMaxWeightPerCart.Enabled = false;
                txtSortingChargesPerHour.Enabled = false;
                btnCancel.Text = "Close";
                txtBulkCost.Enabled = false;
                txtDivisionEmail1.Enabled = false;
                txtDivisionEmail2.Enabled = false;
                txtDivisionEmail3.Enabled = false;
                lstFileList.Enabled = false;
                btnSelectFile.Enabled = false;
                txtSelectFile.Enabled = false;
                txtDisplayName.Enabled = false;
                btnAddFileToList.Enabled = false;
                btnRemoveFile.Enabled = false;
                btnOpenFile.Enabled = false;
                this.txtContactOne.Enabled = false;
                this.txtContactTwo.Enabled = false;
                this.txtContactThree.Enabled = false;
                this.txtContactFour.Enabled = false;
            }
        }

        /// <summary>
        /// Function validates form for input.
        /// Modified By: Ravi K     Date: 14th Mar 2013
        /// Remarks: Added a flag for validating the selection of EmailISReports
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (string.IsNullOrEmpty(txtAttentionTo.Text.Trim()))
            {
                errorProvider.SetError(txtAttentionTo, "Please enter Attention To");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtAttentionTo.Focus();
                validateFlag = false;
            }

            if (txtZipCode1.Text.Trim().Length < 5)
            {
                errorProvider.SetError(txtZipCode1, "Zip Code should be minimum of 5 digits.");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtZipCode1.Focus();
                validateFlag = false;
            }
            else if (string.IsNullOrEmpty(txtZipCode1.Text.Trim()))
            {
                errorProvider.SetError(txtZipCode1, "Please enter Zip Code");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtZipCode1.Focus();
                validateFlag = false;
            }

            if (cboState1.SelectedIndex == 0)
            {
                errorProvider.SetError(cboState1, "Please select State");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                cboState1.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtCity1.Text.Trim()))
            {
                errorProvider.SetError(txtCity1, "Please enter City");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtCity1.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtAddLine1.Text.Trim()))
            {
                errorProvider.SetError(txtAddLine1, "Please enter Address");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtAddLine1.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtBillToName.Text.Trim()))
            {
                errorProvider.SetError(txtBillToName, "Please enter Bill To Name");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtBillToName.Focus();
                validateFlag = false;
            }

            if (txtZipCode.Text.Trim().Length < 5)
            {
                errorProvider.SetError(txtZipCode, "Zip Code should be minimum of 5 digits.");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtZipCode.Focus();
                validateFlag = false;
            }
            else if (string.IsNullOrEmpty(txtZipCode.Text.Trim()))
            {
                errorProvider.SetError(txtZipCode, "Please enter Zip Code");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtZipCode.Focus();
                validateFlag = false;
            }

            if (cboState.SelectedIndex == 0)
            {
                errorProvider.SetError(cboState, "Please select State");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                cboState.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtCity.Text.Trim()))
            {
                errorProvider.SetError(txtCity, "Please enter City");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtCity.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtAddressLine1.Text.Trim()))
            {
                errorProvider.SetError(txtAddressLine1, "Please enter Address");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtAddressLine1.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtDeliverToName.Text.Trim()))
            {
                errorProvider.SetError(txtDeliverToName, "Please enter Deliver To Name");
                this.tabCustomerInfo.SelectedTab = tabDeliverTo;
                txtDeliverToName.Focus();
                validateFlag = false;
            }

            if ((string.IsNullOrEmpty(txtMaxWeightPerCart.Text.Trim().Replace(",",""))
                || VC.ToInt32(txtMaxWeightPerCart.Text.Trim().Replace(",", "")) == 0))
            {
                errorProvider.SetError(txtMaxWeightPerCart, "Please enter max weight per cart");
                this.tabCustomerInfo.SelectedTab = tabNotesAndStatus;
                txtMaxWeightPerCart.Focus();
                validateFlag = false;
            }

            if (rdoSoiledLinenToArriveSortedYes.Checked)
            {
                if ((string.IsNullOrEmpty(txtSortingChargesPerHour.Text.Trim())
                    || VC.ToDecimal(txtSortingChargesPerHour.Text.Trim()) == 0))
                {
                    errorProvider.SetError(txtSortingChargesPerHour, "Please enter Sorting Charges");
                    this.tabCustomerInfo.SelectedTab = tabNotesAndStatus;
                    txtSortingChargesPerHour.Focus();
                    validateFlag = false;
                }
            }

            //written By Umesh W on 5th May 2022 for validating the abbreviation field - Alphanumeric with (1-6) length and should be unique for each customer
            if (validateFlag)
            {

            if (!string.IsNullOrEmpty(txtCustomerAbbreviation.Text.Trim()))
            {
                if (txtCustomerAbbreviation.Text.Trim().Length > 6)
                {
                    errorProvider.SetError(txtCustomerAbbreviation, "Please enter proper abbreviation");
                    this.tabCustomerInfo.SelectedTab = tabNotesAndStatus;
                    txtCustomerAbbreviation.Focus();
                    validateFlag = false;
                }
                if (!CheckDuplicateAbbreviation(id))
                {
                    errorProvider.SetError(txtCustomerAbbreviation, "This abbreviation is already used for another customer");
                    this.tabCustomerInfo.SelectedTab = tabNotesAndStatus;
                    txtCustomerAbbreviation.Focus();
                    validateFlag = false;
                }
            }
            else
            {
                errorProvider.SetError(txtCustomerAbbreviation, "Please enter the abbreviation");
                this.tabCustomerInfo.SelectedTab = tabNotesAndStatus;
                txtCustomerAbbreviation.Focus();
                validateFlag = false;
            }

            }

            //if (validateFlag)
            //{
            //    if (dgvPickupAndDeliveryList.Rows.Count <= 0)
            //    {
            //        this.tabCustomerInfo.SelectedTab = tabPickupDeliveryDetails;
            //        btnAdd.Focus();
            //        Classes.Common.ShowMessage("Please check pickup number of deliveries");
            //        validateFlag = false;
            //    }
            //}

            //if (validateFlag)
            //{
            //    if (Convert.ToInt32(cboNumberOfPickupDeliveries.Text)
            //        != dgvPickupAndDeliveryList.Rows.Count)
            //    {
            //        this.tabCustomerInfo.SelectedTab = tabPickupDeliveryDetails;
            //        btnAdd.Focus();
            //        Classes.Common.ShowMessage("Please check pickup number of deliveries");
            //        validateFlag = false;
            //    }
            //}

            if (validateFlag)
            {
                if (cboStatus.SelectedIndex == 0)
                {
                    errorProvider.SetError(cboStatus, "Please select status");
                    this.tabCustomerInfo.SelectedTab = tabNotesAndStatus;
                    cboStatus.Focus();
                    validateFlag = false;
                }
            }

            //written By Ravi K on 14th Mar 2013 for validating the selection of EmailISReports
            if (validateFlag)
            {
                if (cboEmailISReports.SelectedIndex == 0)
                {
                    errorProvider.SetError(cboStatus, "Please Check, Emailing is Enabled for \n IS Reports.");
                    this.tabCustomerInfo.SelectedTab = tabNotesAndStatus;
                    cboEmailISReports.Focus();
                    validateFlag = false;
                }
            }

          

            if (validateFlag)
            {
                if (operation != OperationEnum.Create)
                {
                    if (this.dgvItemDetails.Rows.Count > 0)
                    {
                        this.dgvItemDetails.Columns.Add("LinenItemCategoryID", "Category ID");
                        this.dgvItemDetails.Columns.Add("CustomerDivisionID", "Division ID");
                        this.dgvItemDetails.Columns.Add("LinenItemID", "Item ID");
                        this.dgvItemDetails.Columns.Add("DivisionName", "Cost Center");
                        this.dgvItemDetails.Columns.Add("CategoryName", "Linen Item Category");
                        this.dgvItemDetails.Columns.Add("ItemName", "Linen Item");
                        this.dgvItemDetails.Columns.Add("BillingMethod", "Billing Method");
                        this.dgvItemDetails.Columns.Add("CostPerPoundInDollar", "Cost Per Pound");
                        this.dgvItemDetails.Columns.Add("AvgCleanPcWeight", "Avg. Clean Pc. Wt.");
                        this.dgvItemDetails.Columns.Add("UnitCostInDollar", "Unit Cost");
                        this.dgvItemDetails.Columns.Add("NoOfItems", "No. of Items");
                        this.dgvItemDetails.Columns.Add("RushOrderChargesInDollar", "Rush Order Charges");

                        foreach (DataGridViewRow dgvRow in this.dgvItemDetails.Rows)
                        {
                            if (dgvRow.Cells["UnitCostInDollar"].Value == null ||
                                            dgvRow.Cells["NoOfItems"].Value == null ||
                                            dgvRow.Cells["CostPerPoundInDollar"].Value == null ||
                                            dgvRow.Cells["AvgCleanPcWeight"].Value == null)
                            {
                                Classes.Common.ShowMessage("Please enter item details");
                                this.tabCustomerInfo.SelectedTab = tabContractedItems;
                                this.dgvItemDetails.Focus();
                                validateFlag = false;
                            }
                        }
                    }
                }
            }

            if (validateFlag)
            {
                int index = 0;
                foreach (DataGridViewRow dgvRow in dgvDivisions.Rows)
                {
                    if (dgvRow.Cells[0].Value != null)
                    {
                        if (dgvRow.Cells[0].Value.ToString() == "True")
                        {
                            if ((dgvRow.Cells["BulkCost"].Value == null)
                                || (VC.ToString(dgvRow.Cells["BulkCost"].Value) == string.Empty)
                                || (VC.ToDecimal(dgvRow.Cells["BulkCost"].Value)) == 0)
                            {
                                string devision = VC.ToString(dgvRow.Cells["DivisionName"].Value);

                                if (devision == "Hotel Management")
                                {

                                }
                                else
                                {
                                    index = dgvRow.Index;



                                    MessageBox.Show("Please enter bulk per lb. process charge for " +
                                        devision + " Division.");
                                    this.tabCustomerInfo.SelectedTab = tabDivisions;
                                    this.dgvDivisions.Rows[index].Selected = true;
                                    validateFlag = false;
                                    break;
                                }

                            }
                        }
                    }
                }
            }

            return validateFlag;
        }

        /// <summary>
        /// Function checks for necessary duplicate values
        /// </summary>
        /// <returns></returns>
        private bool CheckDuplicateName()
        {
            List<Customer> objCustomer = new List<Customer>();
            objCustomer = BL.Customer.CustomerSelect();

            Entities.Customer Customer = objCustomer.Find(
                         delegate(Entities.Customer c)
                         {
                             return c.DeliverToName == txtDeliverToName.Text.Trim();
                         }
                         );

            if (Customer != null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Function to set Item Deatils Grid
        /// </summary>
        private void SetItemDetailsGrid()
        {
            if (this.dgvItemDetails != null)
            {
                this.dgvItemDetails.Columns["ID"].Visible = false;
                this.dgvItemDetails.Columns["CustomerID"].Visible = false;
                this.dgvItemDetails.Columns["CustomerName"].Visible = false;
                this.dgvItemDetails.Columns["LinenItemID"].Visible = false;
                this.dgvItemDetails.Columns["CustomerDivisionID"].Visible = false;
                this.dgvItemDetails.Columns["LinenItemCategoryID"].Visible = false;
                this.dgvItemDetails.Columns["NoOfItems"].Visible = false;
                this.dgvItemDetails.Columns["IsDeleted"].Visible = false;
                this.dgvItemDetails.Columns["Created"].Visible = false;
                this.dgvItemDetails.Columns["Modified"].Visible = false;
                this.dgvItemDetails.Columns["AuditorWeight"].Visible = false;
                this.dgvItemDetails.Columns["AuditorPrices"].Visible = false;
                this.dgvItemDetails.Columns["BillingMethod"].Visible = false;
                //Added by ravi K on 05th feb 2014 to avoid displaying the item identity of tracked or non tracked item.
                this.dgvItemDetails.Columns["IsTrackedItem"].Visible = false;

                this.dgvItemDetails.Columns["CustomerDivisionName"].HeaderText =
                    "Cost Center";
                this.dgvItemDetails.Columns["LinenItemCategoryName"].HeaderText = "Category";
                this.dgvItemDetails.Columns["LinenItemName"].HeaderText = "Linen Item";
                this.dgvItemDetails.Columns["BillMethod"].HeaderText = "Billing Method";
                this.dgvItemDetails.Columns["CostPerPoundInDollar"].HeaderText =
                    "Per Lb. Process Charge";
                this.dgvItemDetails.Columns["AvgCleanPcWeight"].HeaderText = "Avg. Clean Pc. Wt.";
                this.dgvItemDetails.Columns["UnitCostInDollar"].HeaderText = "Unit Process Charge";
                this.dgvItemDetails.Columns["SampleSize"].HeaderText = "Sample Size";
                this.dgvItemDetails.Columns["WeightAuditorName"].HeaderText = "Auditor(Wt.)";
                this.dgvItemDetails.Columns["PriceAuditorName"].HeaderText = "Auditor(Pr.)";
                this.dgvItemDetails.Columns["WeightAuditDate"].HeaderText = "Audit(Wt.) Date";
                this.dgvItemDetails.Columns["PricesAuditDate"].HeaderText = "Audit(Pr.) Date";

                this.dgvItemDetails.Columns["CustomerDivisionName"].DisplayIndex = 0;
                this.dgvItemDetails.Columns["LinenItemCategoryName"].DisplayIndex = 1;
                this.dgvItemDetails.Columns["LinenItemName"].DisplayIndex = 2;
                this.dgvItemDetails.Columns["AvgCleanPcWeight"].DisplayIndex = 3;
                this.dgvItemDetails.Columns["BillMethod"].DisplayIndex = 4;
                this.dgvItemDetails.Columns["CostPerPoundInDollar"].DisplayIndex = 5;
                this.dgvItemDetails.Columns["UnitCostInDollar"].DisplayIndex = 6;
                this.dgvItemDetails.Columns["SampleSize"].DisplayIndex = 7;
                this.dgvItemDetails.Columns["IsTrackedItem"].DisplayIndex = 8;

                this.dgvItemDetails.Columns["UnitCostInDollar"].ValueType = typeof(System.Double);
                this.dgvItemDetails.Columns["UnitCostInDollar"].DefaultCellStyle.Format = "0.0000";

                this.dgvItemDetails.Columns["AvgCleanPcWeight"].ValueType = typeof(System.Double);
                this.dgvItemDetails.Columns["AvgCleanPcWeight"].DefaultCellStyle.Format = "0.0000";

                this.dgvItemDetails.Columns["CostPerPoundInDollar"].ValueType = typeof(System.Double);
                this.dgvItemDetails.Columns["CostPerPoundInDollar"].DefaultCellStyle.Format = "0.0000";

                this.dgvItemDetails.Columns["SampleSize"].ValueType = typeof(System.Int32);
                this.dgvItemDetails.Columns["SampleSize"].DefaultCellStyle.Format = "0";
                //Addedd by rAvi K for identifying the ite to be tracked or non tracked item on 05th Feb 2014

                this.dgvItemDetails.Columns["IsTrackedItem"].ValueType = typeof(System.Int32);
                this.dgvItemDetails.Columns["IsTrackedItem"].DefaultCellStyle.Format = "0";

                this.dgvItemDetails.Columns["CostPerPoundInDollar"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                this.dgvItemDetails.Columns["AvgCleanPcWeight"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                this.dgvItemDetails.Columns["UnitCostInDollar"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                this.dgvItemDetails.Columns["SampleSize"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                this.dgvItemDetails.Columns["IsTrackedItem"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                this.dgvItemDetails.Columns["LinenItemCategoryName"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["CustomerDivisionName"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["LinenItemName"].Width =
                    ((this.dgvItemDetails.Width * 17) / 100);
                this.dgvItemDetails.Columns["BillMethod"].Width =
                    ((this.dgvItemDetails.Width * 6) / 100);
                this.dgvItemDetails.Columns["UnitCostInDollar"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["AvgCleanPcWeight"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["CostPerPoundInDollar"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["SampleSize"].Width =
                    ((this.dgvItemDetails.Width * 6) / 100);
                this.dgvItemDetails.Columns["WeightAuditorName"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["PriceAuditorName"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["WeightAuditDate"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["PricesAuditDate"].Width =
                    ((this.dgvItemDetails.Width * 7) / 100);
                this.dgvItemDetails.Columns["Department"].Width =
                    ((this.dgvItemDetails.Width * 6) / 100);
            }
        }

        /// <summary>
        /// Written By: Ravi K
        /// Date: 05th Apr 2013
        /// Remarks: Formatting functionality for the 
        ///          Grid Datat for Reports
        /// </summary>
        private void SetReportsGrid()
        {
            
            dgvReports.Columns["ID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["CustomerID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["CustomerName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["ReportID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["ReportName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["ReportDisplayName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["DivisionID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            
            dgvReports.Columns[7].HeaderText = "F&B";
            dgvReports.Columns[7].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvReports.Columns[8].HeaderText = "Rooms";
            dgvReports.Columns[8].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvReports.Columns[9].HeaderText = "Spa";
            dgvReports.Columns[9].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            

            dgvReports.Columns["ID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvReports.Columns["CustomerID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["CustomerName"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["ReportID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["ReportName"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["ReportDisplayName"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns["DivisionID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvReports.Columns[7].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvReports.Columns[8].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvReports.Columns[9].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvReports.Columns["ID"].Width =
                ((dgvReports.Width * 12) / 100);
            dgvReports.Columns["CustomerID"].Width =
                ((dgvReports.Width * 12) / 100);
            dgvReports.Columns["CustomerName"].Width =
                ((dgvReports.Width * 12) / 100);
            dgvReports.Columns["ReportID"].Width =
                ((dgvReports.Width * 12) / 100);
            dgvReports.Columns["ReportName"].Width =
                ((dgvReports.Width * 12) / 100);

            dgvReports.Columns["ReportDisplayName"].Width =
                ((dgvReports.Width * 12) / 100);
            dgvReports.Columns["DivisionID"].Width =
                ((dgvReports.Width * 12) / 100);
            dgvReports.Columns[7].Width =
                ((dgvReports.Width * 12) / 100);
            dgvReports.Columns[8].Width =
                ((dgvReports.Width * 12) / 100);
            dgvReports.Columns[9].Width =
                ((dgvReports.Width * 12) / 100);

            SetReportsGridColumnVisibility();

        }

        /// <summary>
        /// Created By: Ravi K      Date: 09th Apr 2013
        /// Remarks: Function sets the visibility of the Columns
        ///          in the Reports Grid.
        /// </summary>
        private void SetReportsGridColumnVisibility()
        {
            dgvReports.Columns["ID"].Visible = false;
            dgvReports.Columns["CustomerID"].Visible = false;
            dgvReports.Columns["CustomerName"].Visible = false;
            dgvReports.Columns["ReportID"].Visible = false;
            dgvReports.Columns["ReportName"].Visible = false;
            dgvReports.Columns["DivisionID"].Visible = false;
        }

        /// <summary>
        /// Function to set Pickup and Delivery Grid
        /// </summary>
        private void SetPickupAndDeliveryGrid()
        {
            //dgvPickupAndDeliveryList.Columns["No"].DefaultCellStyle.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //dgvPickupAndDeliveryList.Columns["PickupNumber"].DefaultCellStyle.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //dgvPickupAndDeliveryList.Columns["PickupTime"].DefaultCellStyle.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //dgvPickupAndDeliveryList.Columns["DeliveryNumber"].DefaultCellStyle.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //dgvPickupAndDeliveryList.Columns["DeliveryTime"].DefaultCellStyle.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;

            //dgvPickupAndDeliveryList.Columns["No"].HeaderCell.Style.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //dgvPickupAndDeliveryList.Columns["PickupNumber"].HeaderCell.Style.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //dgvPickupAndDeliveryList.Columns["PickupTime"].HeaderCell.Style.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //dgvPickupAndDeliveryList.Columns["DeliveryNumber"].HeaderCell.Style.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //dgvPickupAndDeliveryList.Columns["DeliveryTime"].HeaderCell.Style.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;

            //dgvPickupAndDeliveryList.Columns["No"].Width =
            //    ((dgvPickupAndDeliveryList.Width * 8) / 100);
            //dgvPickupAndDeliveryList.Columns["PickupNumber"].Width =
            //    ((dgvPickupAndDeliveryList.Width * 21) / 100);
            //dgvPickupAndDeliveryList.Columns["PickupTime"].Width =
            //    ((dgvPickupAndDeliveryList.Width * 22) / 100);
            //dgvPickupAndDeliveryList.Columns["DeliveryNumber"].Width =
            //    ((dgvPickupAndDeliveryList.Width * 23) / 100);
            //dgvPickupAndDeliveryList.Columns["DeliveryTime"].Width =
            //    ((dgvPickupAndDeliveryList.Width * 22) / 100);
        }

        /// <summary>
        /// Function to set Divsions grid
        /// Created By : Suvarna S. Date : 17-Mar-2011
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Mod Reason  : Changes in SetDivisionsGrid() function to make grid settings.
        /// Modified By : Ravi K.    Date : 04-Jan-2013
        /// Mod Reason  : As per the discussion over skype, it was informed that the 
        ///               print Separate DM field is not working and implemented the changes
        ///               by adding the columns required for Print Separate DM.
        /// </summary>
        private void SetDivisionsGrid()
        {
            dgvDivisions.Columns["CustomerDivisionID"].Visible = false;
            dgvDivisions.Columns["EmailID1"].Visible = false;
            dgvDivisions.Columns["EmailID2"].Visible = false;
            dgvDivisions.Columns["EmailID3"].Visible = false;
            dgvDivisions.Columns["EmailCount"].Visible = false;
            dgvDivisions.Columns[1].Visible = false;

            if (operation == OperationEnum.View)
            {
                dgvDivisions.Columns[0].ReadOnly = true;
                dgvDivisions.Columns[1].ReadOnly = true;
            }

            dgvDivisions.Columns["DivisionName"].ReadOnly = true;
            dgvDivisions.Columns["BulkCost"].ReadOnly = true;
            dgvDivisions.Columns["EmailID1"].ReadOnly = true;
            dgvDivisions.Columns["EmailID2"].ReadOnly = true;
            dgvDivisions.Columns["EmailID3"].ReadOnly = true;
            //dgvDivisions.Columns[1].HeaderText = "Print as separate DM";
            dgvDivisions.Columns[0].HeaderText = "Enabled";
            dgvDivisions.Columns["EmailIDs"].HeaderText = "Contacts  ";

            dgvDivisions.Columns[0].DisplayIndex = 0;
            //dgvDivisions.Columns[1].DisplayIndex = 1;
            dgvDivisions.Columns["DivisionName"].DisplayIndex = 2;
            dgvDivisions.Columns[10].DisplayIndex = 3;
            dgvDivisions.Columns["BulkCost"].DisplayIndex = 4;
            dgvDivisions.Columns["EmailIDs"].DisplayIndex = 5;

            dgvDivisions.Columns[0].Width =
                ((dgvDivisions.Width * 7) / 100);
            //dgvDivisions.Columns[1].Width =
            //    ((dgvDivisions.Width * 15) / 100);
            dgvDivisions.Columns["DivisionName"].Width =
                ((dgvDivisions.Width * 25) / 100);
            dgvDivisions.Columns["BulkCost"].Width =
                ((dgvDivisions.Width * 25) / 100);
            dgvDivisions.Columns["EmailIDs"].Width =
                ((dgvDivisions.Width * 15) / 100);
            dgvDivisions.Columns[10].Width =
                ((dgvDivisions.Width * 20) / 100);
            dgvDivisions.Columns["DifferentBillTo"].Width =
                ((dgvDivisions.Width * 10) / 100);

            this.dgvDivisions.Columns["EmailIDs"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvDivisions.Columns["EmailIDs"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDivisions.Columns["EmailCount"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvDivisions.Columns["EmailCount"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        /// <summary>
        /// Function fills state comboboxes and sets it's selected index as 0
        /// </summary>
        private void FillComboboxes()
        {
            BL.Customer.FillStateComboBox(cboState, true, SelectAllEnum.Select);
            BL.Customer.FillState1ComboBox(cboState1, true, SelectAllEnum.Select);
            BL.CustomerDivision.FillDivisionCombobox(cboDivision, false, SelectAllEnum.Select);
            BL.Common.FillBillingMethodComboBox(cboBillingMethod, true, SelectAllEnum.Select);
            BL.Cart.FillColorComboBox(cboPreferredCartColor1, true, SelectAllEnum.Select);

            if (this.cboPreferredCartColor1.SelectedIndex != 0)
            {
                this.txtPreferredCartColor1.Text = cboPreferredCartColor1.Text.Trim();
            }
            else
            {
                this.txtPreferredCartColor1.Text = "<" + Enums.SelectAllEnum.Select + ">";
            }

            BL.Cart.FillColorComboBox(cboPreferredCartColor2, true, SelectAllEnum.Select);

            if (this.cboPreferredCartColor2.SelectedIndex != 0)
            {
                this.txtPreferredCartColor2.Text = cboPreferredCartColor2.Text.Trim();
            }
            else
            {
                this.txtPreferredCartColor2.Text = "<" + Enums.SelectAllEnum.Select + ">";
            }

            BL.Cart.FillColorComboBox(cboPreferredCartColor3, true, SelectAllEnum.Select);

            if (this.cboPreferredCartColor3.SelectedIndex != 0)
            {
                this.txtPreferredCartColor3.Text = cboPreferredCartColor3.Text.Trim();
            }
            else
            {
                this.txtPreferredCartColor3.Text = "<" + Enums.SelectAllEnum.Select + ">";
            }

            BL.Cart.FillColorComboBox(cboPreferredCartColor4, true, SelectAllEnum.Select);

            if (this.cboPreferredCartColor4.SelectedIndex != 0)
            {
                this.txtPreferredCartColor4.Text = cboPreferredCartColor4.Text.Trim();
            }
            else
            {
                this.txtPreferredCartColor4.Text = "<" + Enums.SelectAllEnum.Select + ">";
            }

            BL.Cart.FillColorComboBox(cboPreferredCartColor5, true, SelectAllEnum.Select);

            if (this.cboPreferredCartColor5.SelectedIndex != 0)
            {
                this.txtPreferredCartColor5.Text = cboPreferredCartColor5.Text.Trim();
            }
            else
            {
                this.txtPreferredCartColor5.Text = "<" + Enums.SelectAllEnum.Select + ">";
            }
        }

        /// <summary>
        /// Function is created to call CustomersPickupDeliveryForm
        /// </summary>
        private void CallPickupDeliveryForm()
        {
            //CustomerPickupDeliveryForm objManageCustomersPickupDeliveryForm =
            //    new CustomerPickupDeliveryForm();
            //objManageCustomersPickupDeliveryForm.ShowDialog();

            //drResult = objManageCustomersPickupDeliveryForm.DrResult;
            //if (drResult != DialogResult.No)
            //{
            //    if (objManageCustomersPickupDeliveryForm.CustomerPickupDelivery != null)
            //    {
            //        dgvPickupAndDeliveryList.Rows.Add();

            //        int RowIndex = dgvPickupAndDeliveryList.RowCount - 1;
            //        DataGridViewRow dgvRow = dgvPickupAndDeliveryList.Rows[RowIndex];
            //        dgvRow.Cells["No"].Value = RowIndex + 1;
            //        dgvRow.Cells["PickupNumber"].Value =
            //            objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupNumber;
            //        dgvRow.Cells["PickupTime"].Value =
            //            objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeHrs + ":" +
            //            objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeMins + " " +
            //            objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeAmPm;
            //        dgvRow.Cells["DeliveryNumber"].Value =
            //            objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryNumber;
            //        dgvRow.Cells["DeliveryTime"].Value =
            //            objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeHrs + ":" +
            //            objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeMins + " " +
            //            objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeAmPm;
            //    }
            //}
        }

        /// <summary>
        /// Function checks whether item exists in ItemDetails Grid view control
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private bool ItemExists(int id)
        {
            bool flagExists = false;

            foreach (DataGridViewRow gridRow in this.dgvItemDetails.Rows)
            {
                if (Convert.ToInt32(gridRow.Cells["LinenItemID"].Value) == id)
                {
                    flagExists = true;
                }
            }
            return flagExists;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 07th Feb 2014
        /// Remarks: This functionality opens the Tracked Items Editor 
        ///          by validating if the item is marked as Tracked Item.
        /// </summary>
        private void OpenTrackedItemsEditor()
        {
            try
            {
                if (this.dgvItemDetails.Rows.Count > 0)
                {
                    if (this.dgvItemDetails.Columns.Contains("IsTrackedItem"))
                    {
                        if (VC.ToInt32(this.dgvItemDetails.Rows[this.dgvItemDetails.SelectedRows[0].Index].Cells["IsTrackedItem"].Value) == 1)
                        {


                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        
        }
        #endregion General Functions

        #region Insert Functions

        /// <summary>
        /// Function performs insert, update and delete operation.
        /// It calls ValidateForm(). if Input is valid, 
        /// It will check for necessary duplicate values and ask for user confirmation
        /// If user confirms input then appropriate operation takes place.
        /// Function returns true if operation is performed 
        /// else returns false;
        /// </summary>
        /// <returns></returns>
        private bool OnOkClick()
        {
            bool flagPerformInsert = false;

            switch (operation)
            {
                case OperationEnum.Create:
                    if (ValidateForm())
                    {
                        flagPerformInsert = CustomerInsert();
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                case OperationEnum.Edit:
                    if (ValidateForm())
                    {
                        flagPerformInsert = CustomerUpdate();
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                case OperationEnum.Delete:
                    drResult = Classes.Common.ConfirmMessageYesNo(Properties.Resources.DeleteMessage);
                    if (drResult == DialogResult.Yes)
                    {
                        CustomerDelete();
                        flagPerformInsert = true;
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                default:
                    flagPerformInsert = true;
                    break;
            }

            return flagPerformInsert;
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// </summary>
        private bool CustomerInsert()
        {
            bool flagPerformInsert = false;

            if (CheckDuplicateName())
            {
                SetValues();
                CustomerMasterInsert(customer);
                CustomerPickupDeliveryInsert();
                CustomerInvoiceInfoInsert();
                CustomerLinenItemsExpectedInsert();
                CustomerDivisionInsert();
                OptionLastUsedTab();
                CustomerLinenArrivalCondition(customer.ID);
                flagPerformInsert = true;

            }
            else
            {
                Classes.Common.DuplicateRecordMessage();
                txtDeliverToName.Text = string.Empty;
                txtDeliverToName.Select();
                flagPerformInsert = false;
            }

            return flagPerformInsert;
        }

        private void CustomerRoomsQtyUpdate(int custId)
        {
            int RoomsQty = Convert.ToInt32(this.txtRoomsQty.Text);
            BL.Customer.UpdateRoomsQtyByCustomerId(custId, RoomsQty);
        }
        private void CustomerLinenArrivalCondition(int custId)
        {
            // Determine the selected linen condition based on radio button selection
            if (rdo_General_LinenConditionFullySorted.Checked)
            {
                soilArrivalEnum = SoilLinenArrivalConditionEnum.FullySorted;
            }
            else if (rdo_General_LinenConditionHalfSorted.Checked)
            {
                soilArrivalEnum = SoilLinenArrivalConditionEnum.HalfSorted;
            }
            else if (rdo_General_LinenConditionUnsorted.Checked)
            {
                soilArrivalEnum = SoilLinenArrivalConditionEnum.UnSorted;
            }
            else
            {
                // Handle cases where no radio button is selected
                throw new InvalidOperationException("No linen condition is selected.");
            }

            // Update the customer's linen arrival condition in the database
            BL.Customer.UpdateLinenArrivalConditionByCustomerId(this.customer.ID, Convert.ToInt32(soilArrivalEnum));
        }

        private void OptionLastUsedTab()
        {
            BL.Options.SetOptionValue(VC.ToString(OptionsEnum.UserwiseTabOnCustomer)
                , VC.ToString(tabCustomerInfo.SelectedTab.Name)
                , TenderCareInformationSystemForm.UserID);
        }

        /// <summary>
        /// Function Inserts recored in Customer table
        /// </summary>
        private void CustomerMasterInsert(Entities.Customer customer)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<CustomerInsert_Result> objResult;
            objResult = objCon.objTenderCareSystemContainer.CustomerInsert(customer.DeliverToName
                , customer.AddressLine1, customer.AddressLine2, customer.City, customer.State
                , customer.ZipCode, customer.BillToName, customer.AddLine1, customer.AddLine2
                , customer.City1, customer.State1, customer.ZipCode1, customer.AttentionTo
                , customer.Email, customer.Notes, customer.Abbreviation, customer.Status, Classes.Common.GetServerDate()
                , customer.NoOfPickupDeliveries, customer.SoliedLinenToArriveSorted
                , customer.MaxWeightPerCartInPounds, customer.SortingChargesPerHourInDollar
                , customer.ReasonabilityTest, customer.PreferredCartColor1
                , customer.PreferredCartColor2, customer.PreferredCartColor3
                , customer.PreferredCartColor4, customer.PreferredCartColor5
                , customer.RefDocPath, customer.SuppressAllWtInfoOnDMReprort
                , customer.ContactNumber1, customer.ContactNumber2
                , customer.ContactNumber3, customer.ContactNumber4
                , customer.ContactNumber5, customer.EmailISReport);

            customer.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
            id = customer.ID;

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.Customer, VC.ToString(customer.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            if (this.dtFileList != null)
            {
                foreach (DataRow dtRow in this.dtFileList.Rows)
                {
                    ConnectionString objConstr = new ConnectionString();
                    ObjectResult<CustomerRefDocsInsert_Result> objRes =
                        objCon.objTenderCareSystemContainer.CustomerRefDocsInsert(this.id
                        , VC.ToString(dtRow["DisplayName"]), VC.ToString(dtRow["FilePath"]));
                }
            }
        }

        /// <summary>
        /// Function Inserts record in Customer pickup delivery table        
        /// </summary>
        private void CustomerPickupDeliveryInsert()
        {
            //int rowNumber = 1;
            //foreach (DataGridViewRow dgvRow in dgvPickupAndDeliveryList.Rows)
            //{
            //    string pickupNumber = string.Empty;
            //    string deliveryNumber = string.Empty;
            //    string pickupHrs = string.Empty;
            //    string pickupMins = string.Empty;
            //    string pickupAmPm = string.Empty;
            //    string deliveryHrs = string.Empty;
            //    string deliveryMins = string.Empty;
            //    string deliveryAmPm = string.Empty;
            //    string pickupTime = string.Empty;
            //    string deliveryTime = string.Empty;

            //    if (VC.ToString(dgvRow.Cells["PickupTime"].Value).Length > 2)
            //    {
            //        pickupHrs = Convert.ToString(dgvRow.Cells["PickupTime"].Value).Substring(0, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["PickupTime"].Value).Length > 5)
            //    {
            //        pickupMins = Convert.ToString(dgvRow.Cells["PickupTime"].Value).Substring(3, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["PickupTime"].Value).Length >= 8)
            //    {
            //        pickupAmPm = Convert.ToString(dgvRow.Cells["PickupTime"].Value).Substring(6, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["DeliveryTime"].Value).Length > 2)
            //    {
            //        deliveryHrs = Convert.ToString(dgvRow.Cells["DeliveryTime"].Value).Substring(0, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["DeliveryTime"].Value).Length > 5)
            //    {
            //        deliveryMins = Convert.ToString(dgvRow.Cells["DeliveryTime"].Value).Substring(3, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["DeliveryTime"].Value).Length >= 8)
            //    {
            //        deliveryAmPm = Convert.ToString(dgvRow.Cells["DeliveryTime"].Value).Substring(6, 2);
            //    }

            //    ConnectionString objCon = new ConnectionString();
            //    objCon.objTenderCareSystemContainer.CustomerPickupDeliveryInsert(customer.ID, rowNumber
            //        , Convert.ToString(dgvRow.Cells["PickupNumber"].Value)
            //        , pickupHrs, pickupMins, pickupAmPm
            //        , Convert.ToString(dgvRow.Cells["DeliveryNumber"].Value)
            //        , deliveryHrs, deliveryMins, deliveryAmPm);

            //    rowNumber++;
            //}
        }

        /// <summary>
        /// Function Inserts recored in Customer invoice information table
        /// </summary>
        private void CustomerInvoiceInfoInsert()
        {
            bool splitBillingFlag = false;

            if (chkSplitBilling.Checked)
            {
                splitBillingFlag = true;
            }
            else
            {
                splitBillingFlag = false;
            }

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CustomerInvoiceInformationInsert(customer.ID
                , Convert.ToByte(invFrequency), Convert.ToByte(startDay1)
                , splitBillingFlag, Convert.ToInt32(lblNumberofDaysValue.Text));
        }

        /// <summary>
        /// Function Inserts recored in Customer linen items expected table
        /// </summary>
        private void CustomerLinenItemsExpectedInsert()
        {
            foreach (DataGridViewRow dgvRow in this.dgvItemDetails.Rows)
            {
                byte billingMethod = 0;
                if ((dgvRow.Cells["BillMethod"].Value) != null)
                {
                    if (Convert.ToString(dgvRow.Cells["BillMethod"].Value) ==
                        VC.ToString(BillingMethodEnum.Weight))
                    {
                        billingMethod = 0;
                    }
                    else
                    {
                        billingMethod = 1;
                    }
                }
                else
                {
                    billingMethod = 0;
                }
                //Added by Ravi K on 05th Feb 2014 to identify the item to be either a tracked or non tracked item.
                byte isTrackedItem = 0;

                if (dgvRow.Cells["IsTrackedItem"].Value != null)
                {
                    if (Convert.ToInt32(dgvRow.Cells["IsTrackedItem"].Value) == 1)
                    {
                        isTrackedItem = 1;
                    }
                    else
                    {
                        isTrackedItem = 0;
                    }
                }
                else
                {
                    isTrackedItem = 0;
                }

                int rowNumber = 1;

                int itemID = 0, categoryID = 0, divisionID = 0, noOfItems = 0;
                decimal unitCost = 0, aveCleanPcWt = 0, costPerPound = 0, rushOrderCharges = 0;
                int weightAuditorID = 0, pricesAuditorID = 0;
                DateTime dtWeightAuditDate = DateTime.Now;
                DateTime dtPricesAuditDate = DateTime.Now;
                int sampleSize = 0;

                //Resolving code smell issue
                if (rushOrderCharges == 0)
                { }

                if ((dgvRow.Cells["ItemID"].Value != null)
                    && (VC.ToString(dgvRow.Cells["ItemID"].Value) != string.Empty))
                {
                    itemID = VC.ToInt32(dgvRow.Cells["ItemID"].Value);
                }

                if ((dgvRow.Cells["CategoryID"].Value != null)
                    && (VC.ToString(dgvRow.Cells["CategoryID"].Value) != string.Empty))
                {
                    categoryID = VC.ToInt32(dgvRow.Cells["CategoryID"].Value);
                }

                if ((dgvRow.Cells["DivisionID"].Value != null)
                    && (VC.ToString(dgvRow.Cells["DivisionID"].Value) != string.Empty))
                {
                    divisionID = VC.ToInt32(dgvRow.Cells["DivisionID"].Value);
                }

                if ((dgvRow.Cells["UnitCost"].Value != null)
                    && (VC.ToString(dgvRow.Cells["UnitCost"].Value) != string.Empty))
                {
                    unitCost = VC.ToDecimal(dgvRow.Cells["UnitCost"].Value);
                }

                if ((dgvRow.Cells["NoOfItems"].Value != null)
                    && (VC.ToString(dgvRow.Cells["NoOfItems"].Value) != string.Empty))
                {
                    noOfItems = VC.ToInt32(dgvRow.Cells["NoOfItems"].Value);
                }

                if ((dgvRow.Cells["AveCleanPcWt"].Value != null)
                    && (VC.ToString(dgvRow.Cells["AveCleanPcWt"].Value) != string.Empty))
                {
                    aveCleanPcWt = VC.ToDecimal(dgvRow.Cells["AveCleanPcWt"].Value);
                }

                if ((dgvRow.Cells["CostPerPound"].Value != null)
                    && (VC.ToString(dgvRow.Cells["CostPerPound"].Value) != string.Empty))
                {
                    costPerPound = VC.ToDecimal(dgvRow.Cells["CostPerPound"].Value);
                }

                if ((dgvRow.Cells["WeightAuditorID"].Value != null)
                    && (VC.ToString(dgvRow.Cells["WeightAuditorID"].Value) != string.Empty))
                {
                    weightAuditorID = VC.ToInt32(dgvRow.Cells["WeightAuditorID"].Value);
                }

                if ((dgvRow.Cells["PricesAuditorID"].Value != null)
                    && (VC.ToString(dgvRow.Cells["PricesAuditorID"].Value) != string.Empty))
                {
                    pricesAuditorID = VC.ToInt32(dgvRow.Cells["PricesAuditorID"].Value);
                }

                if ((dgvRow.Cells["WeightAuditDate"].Value != null)
                    && (VC.ToString(dgvRow.Cells["WeightAuditDate"].Value) != string.Empty))
                {
                    dtWeightAuditDate = Convert.ToDateTime(dgvRow.Cells["WeightAuditDate"].Value);
                }

                if ((dgvRow.Cells["PricesAuditDate"].Value != null)
                    && (VC.ToString(dgvRow.Cells["PricesAuditDate"].Value) != string.Empty))
                {
                    dtWeightAuditDate = Convert.ToDateTime(dgvRow.Cells["PricesAuditDate"].Value);
                }

                if ((dgvRow.Cells["SampleSize"].Value != null)
                    && (VC.ToString(dgvRow.Cells["SampleSize"].Value) != string.Empty))
                {
                    sampleSize = VC.ToInt32(dgvRow.Cells["SampleSize"].Value);
                }

                ConnectionString objCon = new ConnectionString();
                //Added new fiedl to ientify the item to ebe tracked or non tracked item by ravi k
                //on 05th Feb 2014
                objCon.objTenderCareSystemContainer.LinenItemsExpectedInsert(customer.ID
                    , itemID, categoryID, divisionID, billingMethod, unitCost, noOfItems
                    , aveCleanPcWt, costPerPound, DateTime.Now
                    , weightAuditorID, pricesAuditorID
                    , dtWeightAuditDate, dtPricesAuditDate, sampleSize,isTrackedItem);

                rowNumber++;
            }
        }

        /// <summary>
        /// Function inserts data into customerwise divison
        /// Created By  : Suvarna S.    Date :  17-Mar-2011
        /// Modified By : Ravi k        Date : 09th Jan 2013
        /// Remarks:  As per Richard's Request, Removed the Column for 
        /// "Print on Separate Page" Column from Customer\Division Tab
        /// </summary>
        private void CustomerDivisionInsert()
        {
            int division = 0;
            decimal bulkCost = 0;
            string email1 = string.Empty;
            string email2 = string.Empty;
            string email3 = string.Empty;
            bool isSelected = false;
            int printOnSeparatePage = 0;
            int rowIndex = 0;

            //Resolving codesmellIssue
            if (printOnSeparatePage == 0) { }
            foreach (DataGridViewRow dgvRow in dgvDivisions.Rows)
            {
                rowIndex = dgvRow.Index;

                if (dgvRow.Cells[0].Value != null)
                {
                    if (dgvRow.Cells[0].Value.ToString() == "True")
                    {
                        isSelected = true;
                    }
                    else
                    {
                        isSelected = false;
                    }

                    //if (isSelected)
                    //{
                    //    if (dgvRow.Cells[1].Value != null)
                    //    {
                    //        if (dgvRow.Cells[1].Value.ToString() == "True")
                    //        {
                    //            printOnSeparatePage = rowIndex + 1;
                    //        }
                    //        else
                    //        {
                    //            printOnSeparatePage = 0;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        printOnSeparatePage = 0;
                    //    }

                    //    if ((dgvRow.Cells["CustomerDivisionID"].Value != null)
                    //        && (VC.ToString(dgvRow.Cells["CustomerDivisionID"].Value) != string.Empty))
                    //    {
                    //        division = VC.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value);
                    //    }
                    //    else
                    //    {
                    //        division = 0;
                    //    }

                    //    if ((dgvRow.Cells["BulkCost"].Value != null)
                    //        && (VC.ToString(dgvRow.Cells["BulkCost"].Value) != string.Empty))
                    //    {
                    //        bulkCost = VC.ToDecimal(dgvRow.Cells["BulkCost"].Value);
                    //    }
                    //    else
                    //    {
                    //        bulkCost = 0;
                    //    }

                    //    if ((dgvRow.Cells["EmailID1"].Value != null)
                    //        && (VC.ToString(dgvRow.Cells["EmailID1"].Value) != string.Empty))
                    //    {
                    //        email1 = VC.ToString(dgvRow.Cells["EmailID1"].Value);
                    //    }
                    //    else
                    //    {
                    //        email1 = string.Empty;
                    //    }

                    //    if ((dgvRow.Cells["EmailID2"].Value != null)
                    //        && (VC.ToString(dgvRow.Cells["EmailID2"].Value) != string.Empty))
                    //    {
                    //        email2 = VC.ToString(dgvRow.Cells["EmailID2"].Value);
                    //    }
                    //    else
                    //    {
                    //        email2 = string.Empty;
                    //    }

                    //    if ((dgvRow.Cells["EmailID3"].Value != null)
                    //        && (VC.ToString(dgvRow.Cells["EmailID3"].Value) != string.Empty))
                    //    {
                    //        email3 = VC.ToString(dgvRow.Cells["EmailID3"].Value);
                    //    }
                    //    else
                    //    {
                    //        email3 = string.Empty;
                    //    }

                    //    ConnectionString objCon = new ConnectionString();
                    //    objCon.objTenderCareSystemContainer.CustomerwiseDivisionInsert(id
                    //        , division, bulkCost, email1
                    //        , email2, email3, isSelected, printOnSeparatePage);
                    //}
                }
                else
                {
                    isSelected = false;
                }

                //Commented by Ravi K on 
                ////if (dgvRow.Cells[1].Value != null)
                ////{
                ////    if (dgvRow.Cells[1].Value.ToString() == "True")
                ////    {
                ////        printOnSeparatePage = rowIndex + 1;
                ////    }
                ////    else
                ////    {
                ////        printOnSeparatePage = 0;
                ////    }
                ////}
                ////else
                ////{
                ////    printOnSeparatePage = 0;
                ////}

                if ((dgvRow.Cells["CustomerDivisionID"].Value != null)
                    && (VC.ToString(dgvRow.Cells["CustomerDivisionID"].Value) != string.Empty))
                {
                    division = VC.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value);
                }
                else
                {
                    division = 0;
                }

                if ((dgvRow.Cells["BulkCost"].Value != null)
                    && (VC.ToString(dgvRow.Cells["BulkCost"].Value) != string.Empty))
                {
                    bulkCost = VC.ToDecimal(dgvRow.Cells["BulkCost"].Value);
                }
                else
                {
                    bulkCost = 0;
                }

                if ((dgvRow.Cells["EmailID1"].Value != null)
                    && (VC.ToString(dgvRow.Cells["EmailID1"].Value) != string.Empty))
                {
                    email1 = VC.ToString(dgvRow.Cells["EmailID1"].Value);
                }
                else
                {
                    email1 = string.Empty;
                }

                if ((dgvRow.Cells["EmailID2"].Value != null)
                    && (VC.ToString(dgvRow.Cells["EmailID2"].Value) != string.Empty))
                {
                    email2 = VC.ToString(dgvRow.Cells["EmailID2"].Value);
                }
                else
                {
                    email2 = string.Empty;
                }

                if ((dgvRow.Cells["EmailID3"].Value != null)
                    && (VC.ToString(dgvRow.Cells["EmailID3"].Value) != string.Empty))
                {
                    email3 = VC.ToString(dgvRow.Cells["EmailID3"].Value);
                }
                else
                {
                    email3 = string.Empty;
                }

                ConnectionString objCon = new ConnectionString();
                objCon.objTenderCareSystemContainer.CustomerwiseDivisionInsert(id
                    , division, bulkCost, email1
                    , email2, email3, isSelected);
            }
        }

        #endregion Insert Functions

        #region Update Functions

        /// <summary>
        /// Function updates data to database through form EDM
        /// </summary>
        private bool CustomerUpdate()
        {
            SetValues();

            CustomerMasterUpdate(customer);
            CustomerPickupDeliveryUpdate();
            CustomerInvoiceInfoUpdate();
            CustomerLinenItemsExpectedUpdate();

            //// Track item changes
            //if (this.trakChangesFlag)
            //{
            //    int idDataTracking = BL.LinenItem.LinenItemDataTrackingInsert(objLinenItemUpdateHistoryInsert);
            //}

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CustomerwiseDivisionDelete(id);

            CustomerDivisionInsert();

            BL.Customer.CustomerRefDocDelete(id);

            if (this.dtFileList != null)
            {
                foreach (DataRow dtRow in this.dtFileList.Rows)
                {
                    ConnectionString objConstr = new ConnectionString();
                    ObjectResult<CustomerRefDocsInsert_Result> objRes =
                        objCon.objTenderCareSystemContainer.CustomerRefDocsInsert(this.id
                        , VC.ToString(dtRow["DisplayName"]), VC.ToString(dtRow["FilePath"]));
                }
            }

            CustomerReportEmailingListUpdate();

            OptionLastUsedTab();
            CustomerLinenArrivalCondition(id);
            CustomerRoomsQtyUpdate(id);
            return true;
        }

        /// <summary>
        /// Modified By: Ravi K         Date: 14th Mar 2013
        /// Remarks: Providing a flag to Send/Stop Incoming Soil Pickup Email to
        /// the respective customer/s
        /// Function set values for entity object before inserting or updating into database.
        /// </summary>
        private void SetValues()
        {
            customer = new Entities.Customer();
            customer.DeliverToName = txtDeliverToName.Text.Trim();
            customer.AddressLine1 = txtAddressLine1.Text.Trim();
            customer.AddressLine2 = txtAddressLine2.Text.Trim();
            customer.City = txtCity.Text.Trim();

            if (cboPreferredCartColor1.SelectedValue != null)
            {
                customer.PreferredCartColor1 = VC.ToString(cboPreferredCartColor1.Text);
            }
            else
            {
                customer.PreferredCartColor1 = string.Empty;
            }

            if (cboPreferredCartColor2.SelectedValue != null)
            {
                customer.PreferredCartColor2 = VC.ToString(cboPreferredCartColor2.Text);
            }
            else
            {
                customer.PreferredCartColor2 = string.Empty;
            }

            if (cboPreferredCartColor3.SelectedValue != null)
            {
                customer.PreferredCartColor3 = VC.ToString(cboPreferredCartColor3.Text);
            }
            else
            {
                customer.PreferredCartColor3 = string.Empty;
            }

            if (cboPreferredCartColor4.SelectedValue != null)
            {
                customer.PreferredCartColor4 = VC.ToString(cboPreferredCartColor4.Text);
            }
            else
            {
                customer.PreferredCartColor4 = string.Empty;
            }

            if (cboPreferredCartColor5.SelectedValue != null)
            {
                customer.PreferredCartColor5 = VC.ToString(cboPreferredCartColor5.Text);
            }
            else
            {
                customer.PreferredCartColor5 = string.Empty;
            }

            if (cboState.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
            {
                customer.State = string.Empty;
            }
            else
            {
                customer.State = cboState.Text.Trim();
            }


            customer.ZipCode = txtZipCode.Text.Trim();
            customer.BillToName = txtBillToName.Text.Trim();
            customer.AddLine1 = txtAddLine1.Text.Trim();
            customer.AddLine2 = txtAddLine2.Text.Trim();
            customer.City1 = txtCity1.Text.Trim();

            if (cboState1.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
            {
                customer.State1 = string.Empty;
            }
            else
            {
                customer.State1 = cboState1.Text.Trim();
            }

            customer.ZipCode1 = txtZipCode1.Text.Trim();
            customer.AttentionTo = txtAttentionTo.Text.Trim();
            customer.Email = txtEmail.Text.Trim();
            customer.Notes = txtNotes.Text.Trim();

            //Added by Umesh on 05/02/2022
            customer.Abbreviation = txtCustomerAbbreviation.Text.Trim();

            customer.Status = Convert.ToByte(cboStatus.SelectedIndex);
            //added 0 value in this because client wants to remove the tab of deliveries
            //customer.NoOfPickupDeliveries = VC.ToInt32(cboNumberOfPickupDeliveries.SelectedIndex);
            customer.NoOfPickupDeliveries = 0;
            customer.MaxWeightPerCartInPounds = VC.ToDecimal(txtMaxWeightPerCart.Text.Trim().Replace(",", ""));

            bool soilInFlag = false;
            if (rdoSoiledLinenToArriveSortedYes.Checked)
            {
                soilInFlag = true;
            }
            else
            {
                soilInFlag = false;
            }

            customer.SoliedLinenToArriveSorted = soilInFlag;

            bool reasonabilityTestFlag = false;
            if (rdoReasonabilityTestYes.Checked)
            {
                reasonabilityTestFlag = true;
            }
            else
            {
                reasonabilityTestFlag = false;
            }

            customer.ReasonabilityTest = reasonabilityTestFlag;
            customer.SortingChargesPerHourInDollar = VC.ToDecimal(txtSortingChargesPerHour.Text.Trim());
            customer.RefDocPath = string.Empty;

            if (chkSuppressAllWtInfoOnDMReprort.Checked)
            {
                customer.SuppressAllWtInfoOnDMReprort = true;
            }
            else
            {
                customer.SuppressAllWtInfoOnDMReprort = false;
            }

            customer.ContactNumber1 = this.txtContactOne.Text.Trim();
            customer.ContactNumber2 = this.txtContactTwo.Text.Trim();
            customer.ContactNumber3 = this.txtContactThree.Text.Trim();
            customer.ContactNumber4 = this.txtContactFour.Text.Trim();
            customer.ContactNumber5 = string.Empty;

            //Added by Ravi K on 14th Mar 2013 to insert the flag Send/Stop Incoming Soil Pickup Email to
            //the respective customer/s
            if (cboEmailISReports.SelectedIndex == 0)
            {
                customer.EmailISReport = true;
            }
            else
            {
                customer.EmailISReport = false;
            }
        }

        /// <summary>
        /// Function Updates record in Customer table
        /// </summary>
        private void CustomerMasterUpdate(Entities.Customer customer)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CustomerUpdate(id
                , customer.DeliverToName, customer.AddressLine1, customer.AddressLine2, customer.City
                , customer.State, customer.ZipCode, customer.BillToName, customer.AddLine1
                , customer.AddLine2, customer.City1, customer.State1, customer.ZipCode1
                , customer.AttentionTo, customer.Email, customer.Notes, customer.Abbreviation, customer.Status
                , customer.NoOfPickupDeliveries, customer.SoliedLinenToArriveSorted
                , customer.MaxWeightPerCartInPounds, customer.SortingChargesPerHourInDollar
                , customer.ReasonabilityTest, customer.PreferredCartColor1
                , customer.PreferredCartColor2, customer.PreferredCartColor3
                , customer.PreferredCartColor4, customer.PreferredCartColor5
                , customer.RefDocPath, customer.SuppressAllWtInfoOnDMReprort
                , customer.ContactNumber1, customer.ContactNumber2
                , customer.ContactNumber3, customer.ContactNumber4
                , customer.ContactNumber5, customer.EmailISReport);

            BL.EventLog.LogEntryForUpdate(TransactionTypeEnum.Customer, VC.ToString(id), "");
        }

        /// <summary>
        /// Function Updates record in Customer pickup delivery table        
        /// </summary>
        private void CustomerPickupDeliveryUpdate()
        {
            //ConnectionString objCon = new ConnectionString();
            //objCon.objTenderCareSystemContainer.CustomerPickupDeliveryDelete(id);
            //int rowNumber = 1;
            //foreach (DataGridViewRow dgvRow in dgvPickupAndDeliveryList.Rows)
            //{
            //    string pickupNumber = string.Empty;
            //    string deliveryNumber = string.Empty;
            //    string pickupHrs = string.Empty;
            //    string pickupMins = string.Empty;
            //    string pickupAmPm = string.Empty;
            //    string deliveryHrs = string.Empty;
            //    string deliveryMins = string.Empty;
            //    string deliveryAmPm = string.Empty;
            //    string pickupTime = string.Empty;
            //    string deliveryTime = string.Empty;

            //    if (VC.ToString(dgvRow.Cells["PickupTime"].Value).Length > 2)
            //    {
            //        pickupHrs = Convert.ToString(dgvRow.Cells["PickupTime"].Value).Substring(0, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["PickupTime"].Value).Length >= 5)
            //    {
            //        pickupMins = Convert.ToString(dgvRow.Cells["PickupTime"].Value).Substring(3, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["PickupTime"].Value).Length >= 8)
            //    {
            //        pickupAmPm = Convert.ToString(dgvRow.Cells["PickupTime"].Value).Substring(6, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["DeliveryTime"].Value).Length > 2)
            //    {
            //        deliveryHrs = Convert.ToString(dgvRow.Cells["DeliveryTime"].Value).Substring(0, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["DeliveryTime"].Value).Length >= 5)
            //    {
            //        deliveryMins = Convert.ToString(dgvRow.Cells["DeliveryTime"].Value).Substring(3, 2);
            //    }

            //    if (VC.ToString(dgvRow.Cells["DeliveryTime"].Value).Length >= 8)
            //    {
            //        deliveryAmPm = Convert.ToString(dgvRow.Cells["DeliveryTime"].Value).Substring(6, 2);
            //    }

            //    objCon.objTenderCareSystemContainer.CustomerPickupDeliveryInsert(id, rowNumber
            //       , Convert.ToString(dgvRow.Cells["PickupNumber"].Value)
            //       , pickupHrs, pickupMins, pickupAmPm
            //       , Convert.ToString(dgvRow.Cells["DeliveryNumber"].Value)
            //       , deliveryHrs, deliveryMins, deliveryAmPm);

            //    rowNumber++;
            //}
        }

        /// <summary>
        /// Function Updates recored in Customer invoice information table
        /// </summary>
        private void CustomerInvoiceInfoUpdate()
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CustomerInvoiceInformationDelete(id);

            bool splitBillingFlag = false;
            if (chkSplitBilling.Checked)
            {
                splitBillingFlag = true;
            }
            else
            {
                splitBillingFlag = false;
            }

            ConnectionString objConn = new ConnectionString();
            objConn.objTenderCareSystemContainer.CustomerInvoiceInformationInsert(id
                , Convert.ToByte(invFrequency), Convert.ToByte(startDay1)
                , splitBillingFlag, Convert.ToInt32(lblNumberofDaysValue.Text));
        }

        /// <summary>
        /// Function returns outgoing clean ids listed in the datagridview
        /// Created By  : Suvarna S.    Date : 12-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetLinenItemIDs(DataTable dtItems)
        {
            string ids = string.Empty;

            foreach (DataRow dtRow in dtItems.Rows)
            {
                if (string.IsNullOrEmpty(ids))
                {
                    ids = VC.ToString(dtRow["LinenItemID"]);
                }
                else
                {
                    ids = ids + "','" + VC.ToString(dtRow["LinenItemID"]);
                }
            }

            return ids;
        }

        /// <summary>
        /// 
        /// </summary>
        private void CustomerReportEmailingListUpdate()
        {
            ConnectionString objCon = new ConnectionString();

            int reportGridRowIndex = 1;
            foreach (DataGridViewRow dgvRow in dgvReports.Rows)
            {

                this.ReportId = Convert.ToInt32(dgvRow.Cells["ReportID"].Value);
                this.Id = Convert.ToInt32(dgvRow.Cells["CustomerID"].Value);
                
                if(Convert.ToBoolean(dgvRow.Cells[7].Value))
                {
                    this.FAndBFlag = true;
                }
                else
                {
                    this.FAndBFlag = false ;
                }

                if(Convert.ToBoolean(dgvRow.Cells[8].Value))
                {
                    this.RoomsFlag = true;
                }
                else
                {
                    this.RoomsFlag = false ;
                }
                
                if(Convert.ToBoolean(dgvRow.Cells[9].Value))
                {
                    this.SpaFlag = true;
                }
                else
                {
                    this.SpaFlag = false ;
                }

                objCon.objTenderCareSystemContainer.UpdateActivateCustomerReportEmailing(this.ReportId, this.Id, 
                    this.FAndBFlag, this.RoomsFlag, this.SpaFlag);
                reportGridRowIndex++; 
            }
 
        }

        #region Compare two DataTables and return a DataTable with DifferentRecords

        /// <summary>  
        /// Compare two DataTables and return a DataTable with DifferentRecords  
        /// </summary>  
        /// <param name="FirstDataTable">FirstDataTable</param>  
        /// <param name="SecondDataTable">SecondDataTable</param>  
        /// <returns>DifferentRecords</returns>  
        public DataTable GetDifferentRecords(DataTable FirstDataTable, DataTable SecondDataTable)
        {
            //Create Empty Table  
            DataTable ResultDataTable = new DataTable("ResultDataTable");

            //use a Dataset to make use of a DataRelation object  
            using (DataSet ds = new DataSet())
            {
                //Add tables  
                ds.Tables.AddRange(new DataTable[] { FirstDataTable.Copy(), SecondDataTable.Copy() });

                //Get Columns for DataRelation  
                DataColumn[] firstColumns = new DataColumn[ds.Tables[0].Columns.Count];
                for (int i = 0; i < firstColumns.Length; i++)
                {
                    firstColumns[i] = ds.Tables[0].Columns[i];
                }

                DataColumn[] secondColumns = new DataColumn[ds.Tables[1].Columns.Count];
                for (int i = 0; i < secondColumns.Length; i++)
                {
                    secondColumns[i] = ds.Tables[1].Columns[i];
                }

                //Create DataRelation  
                DataRelation r1 = new DataRelation(string.Empty, firstColumns, secondColumns, false);
                ds.Relations.Add(r1);

                DataRelation r2 = new DataRelation(string.Empty, secondColumns, firstColumns, false);
                ds.Relations.Add(r2);

                //Create columns for return table  
                for (int i = 0; i < FirstDataTable.Columns.Count; i++)
                {
                    ResultDataTable.Columns.Add(FirstDataTable.Columns[i].ColumnName
                        , FirstDataTable.Columns[i].DataType);
                }

                //If FirstDataTable Row not in SecondDataTable, Add to ResultDataTable.  
                ResultDataTable.BeginLoadData();
                foreach (DataRow parentrow in ds.Tables[0].Rows)
                {
                    DataRow[] childrows = parentrow.GetChildRows(r1);
                    if (childrows == null || childrows.Length == 0)
                        ResultDataTable.LoadDataRow(parentrow.ItemArray, true);
                }

                //If SecondDataTable Row not in FirstDataTable, Add to ResultDataTable.  
                foreach (DataRow parentrow in ds.Tables[1].Rows)
                {
                    DataRow[] childrows = parentrow.GetChildRows(r2);
                    if (childrows == null || childrows.Length == 0)
                        ResultDataTable.LoadDataRow(parentrow.ItemArray, true);
                }

                ResultDataTable.EndLoadData();
            }

            return ResultDataTable;
        }

        private DataTable CompareDataTables(DataTable dtFirst, DataTable dtSecond)
        {
            int result = 0;
            bool flag = false;
            DataTable dtNoRows = new DataTable();
            dtNoRows.Columns.Add("Result");

            DataTable dtDiff = new DataTable();
            dtDiff.Columns.Add("Field Name");
            dtDiff.Columns.Add("Old Value");
            dtDiff.Columns.Add("New Value");
            DataRow dr = null;
            if (dtFirst.Columns.Count == dtSecond.Columns.Count)
            {
                for (int i = 0; i <= dtFirst.Columns.Count - 1; i++)
                {
                    try
                    {
                        DateTime.Parse(dtFirst.Rows[0][dtFirst.Columns[i].ColumnName.ToString()].ToString().Trim());
                        flag = true;
                    }
                    catch (Exception ex)
                    {
                        flag = false;
                        throw ex;
                    }

                    if (!flag)
                    {
                        if (dtFirst.Rows[0][dtFirst.Columns[i].ColumnName.ToString()].ToString().Trim().ToUpper() != dtSecond.Rows[0][dtSecond.Columns[i].ColumnName.ToString()].ToString().Trim().ToUpper())
                        {
                            dr = dtDiff.NewRow();
                            dr["Field Name"] = dtFirst.Columns[i].ColumnName.ToString();
                            dr["Old Value"] = dtFirst.Rows[0][dtFirst.Columns[i].ColumnName.ToString()].ToString().Trim();
                            dr["New Value"] = dtSecond.Rows[0][dtSecond.Columns[i].ColumnName.ToString()].ToString().Trim();
                            dtDiff.Rows.Add(dr);
                        }
                    }
                    else
                    {
                        result = DateTime.Compare(DateTime.Parse(dtFirst.Rows[0][dtFirst.Columns[i].ColumnName.ToString()].ToString()), DateTime.Parse(dtSecond.Rows[0][dtSecond.Columns[i].ColumnName.ToString()].ToString()));
                        if (result != 0)
                        {
                            dr = dtDiff.NewRow();
                            dr["Field Name"] = dtFirst.Columns[i].ColumnName.ToString();
                            dr["Old Value"] = DateTime.Parse(dtFirst.Rows[0][dtFirst.Columns[i].ColumnName.ToString()].ToString().Trim()).ToString("MM/dd/yyyy") + " - " + DateTime.Parse(dtFirst.Rows[0][dtFirst.Columns[i].ColumnName.ToString()].ToString().Trim()).ToString("hh:mm:ss");
                            dr["New Value"] = DateTime.Parse(dtSecond.Rows[0][dtSecond.Columns[i].ColumnName.ToString()].ToString().Trim()).ToString("MM/dd/yyyy") + " - " + DateTime.Parse(dtSecond.Rows[0][dtSecond.Columns[i].ColumnName.ToString()].ToString().Trim()).ToString("hh:mm:ss");
                            dtDiff.Rows.Add(dr);

                        }
                        flag = false;
                    }
                }
            }
            return dtDiff;
        }

        private bool CompareDataRows(DataRow row1, DataRow row2)
        {
            bool compareFlag = true;

            if ((Convert.ToString(row1["BillingMethod"]) != Convert.ToString(row2["BillingMethod"])))
            {
                compareFlag = false;
            }

            if ((Convert.ToString(row1["BillMethod"]) != Convert.ToString(row2["BillMethod"])))
            {
                compareFlag = false;
            }

            if ((Convert.ToString(row1["UnitCostInDollar"]) != Convert.ToString(row2["UnitCostInDollar"])))
            {
                compareFlag = false;
            }

            if ((Convert.ToString(row1["AvgCleanPcWeight"]) != Convert.ToString(row2["AvgCleanPcWeight"])))
            {
                compareFlag = false;
            }

            if ((Convert.ToString(row1["CostPerPoundInDollar"]) != Convert.ToString(row2["CostPerPoundInDollar"])))
            {
                compareFlag = false;
            }

            if ((Convert.ToString(row1["AuditorWeight"]) != Convert.ToString(row2["AuditorWeight"])))
            {
                compareFlag = false;
            }

            if ((Convert.ToString(row1["WeightAuditorName"]) != Convert.ToString(row2["WeightAuditorName"])))
            {
                compareFlag = false;
            }

            if ((Convert.ToString(row1["AuditorPrices"]) != Convert.ToString(row2["AuditorPrices"])))
            {
                compareFlag = false;
            }

            if ((Convert.ToString(row1["PriceAuditorName"]) != Convert.ToString(row2["PriceAuditorName"])))
            {
                compareFlag = false;
            }

            if (!string.IsNullOrEmpty(Convert.ToString(row2["WeightAuditDate"])))
            {
                if ((Convert.ToDateTime(row1["WeightAuditDate"]) != Convert.ToDateTime(row2["WeightAuditDate"])))
                {
                    compareFlag = false;
                }
            }

            if (!string.IsNullOrEmpty(Convert.ToString(row2["PricesAuditDate"])))
            {
                if ((Convert.ToDateTime(row1["PricesAuditDate"]) != Convert.ToDateTime(row2["PricesAuditDate"])))
                {
                    compareFlag = false;
                }
            }

            if ((Convert.ToString(row1["SampleSize"]) != Convert.ToString(row2["SampleSize"])))
            {
                compareFlag = false;
            }

            //Added by Ravi K on 15th Nov 2013 to Deactive the Contracted Items when
            //a customer status is set to Inactive.
            if ((this.cboStatus.SelectedIndex != 0) 
                && (this.cboStatus.SelectedIndex != VC.ToInt32(this.customerPrevStatus)))
            {
                compareFlag = false;
            }

            return compareFlag;
        }

        #endregion

        /// <summary>
        /// Function Updates recored in Customer linen items expected table
        /// Modified By: Ravi K         Date:05th Feb 2014
        /// Remarks: Added the IsTrackedItem field to identify the item if it tracked item or non tracked item
        /// 
        /// </summary>
        private void CustomerLinenItemsExpectedUpdate()
        {
            // Updated tracking data
            List<vwLinenItemsExpected> objLinenItemsExpectedExisting = new List<vwLinenItemsExpected>();
            objLinenItemsExpectedExisting = BL.LinenItemsExpected.LinenItemsExpectedSelectForSingleCustomer(this.id);

            DataTable dtExistingLinenItem = new DataTable();

            if (objLinenItemsExpectedExisting != null)
            {
                dtExistingLinenItem = new DataTable();
                dtExistingLinenItem = Classes.Common.ListToDataTable(objLinenItemsExpectedExisting);
            }

            string itemIDsExisting = string.Empty;

            foreach (DataRow dRow in dtExistingLinenItem.Rows)
            {
                int itemID = Convert.ToInt32(dRow["LinenItemID"]);

                if (string.IsNullOrEmpty(itemIDsExisting))
                {
                    itemIDsExisting = Convert.ToString(itemID);
                }
                else
                {
                    itemIDsExisting = itemIDsExisting + "','" + Convert.ToString(itemID);
                }

                DataRow[] dtRow = this.dtNewLinenItems.Select("LinenItemID = " + itemID);

                if ((dtRow != null) && (dtRow.Length > 0))
                {
                    bool flag = this.CompareDataRows(dRow, dtRow[0]);

                    if (!flag)
                    {
                        // Edit rows
                        string abbreviation = BL.LinenItem.GetAbbreviation(Convert.ToInt32(dRow["LinenItemID"]));
                        DateTime createdDate = BL.LinenItem.GetCreatedDate(Convert.ToInt32(dRow["LinenItemID"]));

                        decimal avgClPcWt = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow[0]["AvgCleanPcWeight"])))
                        {
                            avgClPcWt = 0;
                        }

                        int auditorWt = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow[0]["AuditorWeight"])))
                        {
                            auditorWt = Convert.ToInt32(dtRow[0]["AuditorWeight"]);
                        }

                        int sampleSize = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow[0]["SampleSize"])))
                        {
                            sampleSize = Convert.ToInt32(dtRow[0]["SampleSize"]);
                        }

                        int billingMethod = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow[0]["BillingMethod"])))
                        {
                            billingMethod = Convert.ToInt32(dtRow[0]["BillingMethod"]);
                        }

                        int auditorPr = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow[0]["AuditorPrices"])))
                        {
                            auditorPr = Convert.ToInt32(dtRow[0]["AuditorPrices"]);
                        }

                        decimal cost = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow[0]["CostPerPoundInDollar"])))
                        {
                            cost = Convert.ToDecimal(dtRow[0]["CostPerPoundInDollar"]);
                        }

                        decimal unitCost = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow[0]["UnitCostInDollar"])))
                        {
                            unitCost = Convert.ToDecimal(dtRow[0]["UnitCostInDollar"]);
                        }

                        //Added by Ravi K on 06th Feb 2014 to pickup and insert Tracked Item status parameter value
                        //for each Item in customer Editor screen
                        int trackedItem = 0;
                        
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow[0]["IsTrackedItem"])))
                        {
                            trackedItem = Convert.ToInt32(dtRow[0]["IsTrackedItem"]);
                        }

                        //if (Convert.ToString(createdDate) == Convert.ToString("1/01/0001 12:00:00"))
                        if (Convert.ToString(createdDate) == Convert.ToString("1/1/0001 12:00:00 AM"))
                        {
                            ConnectionString objCon = new ConnectionString();
                            ObjectResult<LinenItemUpdateHistoryInsert_Result> objResult =
                                objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(Convert.ToInt32(dRow["LinenItemID"])
                                , Convert.ToString(dRow["LinenItemName"]), abbreviation, Convert.ToInt32(dRow["LinenItemCategoryID"])
                                , Convert.ToInt32(dRow["CustomerDivisionID"]), Convert.ToInt32(dRow["CustomerID"]), 
                                "User updated into contracted items"
                                , avgClPcWt, auditorWt
                                , sampleSize, billingMethod, auditorPr
                                , cost, unitCost
                                , null
                                , DateTime.Now
                                , TenderCareInformationSystemForm.UserID
                                , 1, false,trackedItem);
                        }
                        else
                        {
                            //Added by Ravi K on 15th Nov 2013 to update the status of the Contracted Linen
                            //Items for the Selected customer when customer status is set to inactive.
                            byte status = 0;

                            if (VC.ToString(this.cboStatus.SelectedItem) != "Active")
                            {
                                status = 2;
                            }
                            else
                            {
                                status = 1;
                            }
                            //Added parameter for TrackeItem by Ravi K on 06th Feb 2014
                            ConnectionString objCon = new ConnectionString();
                            ObjectResult<LinenItemUpdateHistoryInsert_Result> objResult =
                                objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(Convert.ToInt32(dRow["LinenItemID"])
                                , Convert.ToString(dRow["LinenItemName"]), abbreviation, Convert.ToInt32(dRow["LinenItemCategoryID"])
                                , Convert.ToInt32(dRow["CustomerDivisionID"]), Convert.ToInt32(dRow["CustomerID"]), 
                                "User updated into contracted items"
                                , avgClPcWt, auditorWt
                                , sampleSize, billingMethod, auditorPr
                                , cost, unitCost, Convert.ToDateTime(createdDate)
                                , DateTime.Now
                                , TenderCareInformationSystemForm.UserID
                                ,status
                                , false,trackedItem);
                            //Added by Ravi K on 15th Nov 2013 to update the Line Item Status 
                            //as per the changed customer status.
                            objCon.objTenderCareSystemContainer.LinenItemUpdate(Convert.ToInt32(dRow["LinenItemID"]),
                            Convert.ToInt32(dRow["LinenItemCategoryID"]), Convert.ToString(dRow["LinenItemName"]), abbreviation
                            , Convert.ToInt32(dRow["CustomerDivisionID"]), 0
                            , Convert.ToInt32(dRow["CustomerID"]), unitCost
                            , Convert.ToDateTime(createdDate), DateTime.Now
                            , DateTime.Now,String.Empty,1, status, false);
                        }
                    }
                }
                else
                {
                    // Row in existing database but not in new datatable that means row is deleted
                    string abbreviation = BL.LinenItem.GetAbbreviation(Convert.ToInt32(dRow["LinenItemID"]));
                    DateTime createdDate = BL.LinenItem.GetCreatedDate(Convert.ToInt32(dRow["LinenItemID"]));
                    
                    //Added parameter for Tracked Item by Ravi K on 06th Jan 2014
                    if (Convert.ToString(createdDate) == Convert.ToString("1/01/0001 12:00:00"))
                    {
                        ConnectionString objCon = new ConnectionString();
                        ObjectResult<LinenItemUpdateHistoryInsert_Result> objResult =
                            objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(Convert.ToInt32(dRow["LinenItemID"])
                            , Convert.ToString(dRow["LinenItemName"]), abbreviation, Convert.ToInt32(dRow["LinenItemCategoryID"])
                            , Convert.ToInt32(dRow["CustomerDivisionID"]), Convert.ToInt32(dRow["CustomerID"]), 
                            "User deleted from contracted items"
                            , Convert.ToDecimal(dRow["AvgCleanPcWeight"]), Convert.ToInt32(dRow["AuditorWeight"])
                            , Convert.ToInt32(dRow["SampleSize"]), Convert.ToInt32(dRow["BillingMethod"]), 
                            Convert.ToInt32(dRow["AuditorPrices"])
                            , Convert.ToDecimal(dRow["CostPerPoundInDollar"]), Convert.ToDecimal(dRow["UnitCostInDollar"]),null
                            , DateTime.Now
                            , TenderCareInformationSystemForm.UserID,1
                            , false, Convert.ToInt32(dRow["IsTrackedItem"]));
                    }
                    else
                    {
                        //Added parameter for Tracked Item by Ravi K on 06th Jan 2014
                        ConnectionString objCon = new ConnectionString();
                        ObjectResult<LinenItemUpdateHistoryInsert_Result> objResult =
                            objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(Convert.ToInt32(dRow["LinenItemID"])
                            , Convert.ToString(dRow["LinenItemName"]), abbreviation, Convert.ToInt32(dRow["LinenItemCategoryID"])
                            , Convert.ToInt32(dRow["CustomerDivisionID"]), Convert.ToInt32(dRow["CustomerID"]), 
                            "User deleted from contracted items"
                            , Convert.ToDecimal(dRow["AvgCleanPcWeight"]), Convert.ToInt32(dRow["AuditorWeight"])
                            , Convert.ToInt32(dRow["SampleSize"]), Convert.ToInt32(dRow["BillingMethod"]),
                            Convert.ToInt32(dRow["AuditorPrices"])
                            , Convert.ToDecimal(dRow["CostPerPoundInDollar"]), Convert.ToDecimal(dRow["UnitCostInDollar"])
                            , createdDate
                            , DateTime.Now
                            , TenderCareInformationSystemForm.UserID, 1
                            , false, Convert.ToInt32(dRow["IsTrackedItem"]));
                    }
                }
            }

            // Find newly added rows
            if (!string.IsNullOrEmpty(itemIDsExisting))
            {
                DataRow[] drAdded = dtNewLinenItems.Select("LinenItemID NOT IN ('" + itemIDsExisting + "')");

                if ((drAdded != null) && (drAdded.Length > 0))
                {
                    foreach (DataRow dRow in drAdded)
                    {
                        string abbreviation = BL.LinenItem.GetAbbreviation(Convert.ToInt32(dRow["LinenItemID"]));
                        DateTime createdDate = BL.LinenItem.GetCreatedDate(Convert.ToInt32(dRow["LinenItemID"]));

                        decimal avgClPcWt = 0;
                        int auditorWt = 0;
                        int sampleSize = 0;
                        int billingMethod = 0;
                        int auditorPc = 0;
                        decimal costPerPound = 0;
                        decimal unitCost = 0;
                        //Added parameter for Tracked Item by Ravi K on 06th Jan 2014
                        int trackedItem = 0;

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["AvgCleanPcWeight"])))
                        {
                            avgClPcWt = Convert.ToDecimal(dRow["AvgCleanPcWeight"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["AuditorWeight"])))
                        {
                            auditorWt = Convert.ToInt32(dRow["AuditorWeight"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["SampleSize"])))
                        {
                            sampleSize = Convert.ToInt32(dRow["SampleSize"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["BillingMethod"])))
                        {
                            billingMethod = Convert.ToInt32(dRow["BillingMethod"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["AuditorPrices"])))
                        {
                            auditorPc = Convert.ToInt32(dRow["AuditorPrices"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["CostPerPoundInDollar"])))
                        {
                            costPerPound = Convert.ToDecimal(dRow["CostPerPoundInDollar"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["UnitCostInDollar"])))
                        {
                            unitCost = Convert.ToDecimal(dRow["UnitCostInDollar"]);
                        }

                        //Added parameter for identifying an item to be Tracked Item or not by Ravi K on 06th Feb 2014.
                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["IsTrackedItem"])))
                        {
                            trackedItem = Convert.ToInt32(dRow["IsTrackedItem"]);
                        }

                        if (Convert.ToString(createdDate) == Convert.ToString("1/01/0001 12:00:00"))
                        {
                            ConnectionString objCon = new ConnectionString();
                            ObjectResult<LinenItemUpdateHistoryInsert_Result> objResult =
                                objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(Convert.ToInt32(dRow["LinenItemID"])
                                , Convert.ToString(dRow["LinenItemName"]), abbreviation, Convert.ToInt32(dRow["LinenItemCategoryID"])
                                , Convert.ToInt32(dRow["CustomerDivisionID"]), Convert.ToInt32(dRow["CustomerID"]), 
                                "User added into contracted items"
                                , avgClPcWt, auditorWt, sampleSize, billingMethod, auditorPc
                                , costPerPound, unitCost, null
                                , DateTime.Now
                                , TenderCareInformationSystemForm.UserID, 1
                                , false,trackedItem);
                        }
                        else
                        {
                            ConnectionString objCon = new ConnectionString();
                            ObjectResult<LinenItemUpdateHistoryInsert_Result> objResult =
                                objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(Convert.ToInt32(dRow["LinenItemID"])
                                , Convert.ToString(dRow["LinenItemName"]), abbreviation, Convert.ToInt32(dRow["LinenItemCategoryID"])
                                , Convert.ToInt32(dRow["CustomerDivisionID"]), Convert.ToInt32(dRow["CustomerID"]), 
                                "User added into contracted items"
                                , avgClPcWt, auditorWt, sampleSize, billingMethod, auditorPc
                                , costPerPound, unitCost, createdDate
                                , DateTime.Now
                                , TenderCareInformationSystemForm.UserID, 1
                                , false,trackedItem);
                        }
                    }
                }
            }

            // Update contracted items data
            if (this.dtNewLinenItems.Rows.Count > 0)
            {
                string itemIDs = string.Empty;

                foreach (DataRow dtRow in this.dtNewLinenItems.Rows)
                {
                    byte billingMethod = 0;
                    if (Convert.ToString(dtRow["BillMethod"]) ==
                        VC.ToString(TenderCareSystem.Enums.BillingMethodEnum.Weight))
                    {
                        billingMethod = 0;
                    }
                    else
                    {
                        billingMethod = 1;
                    }

                    //Added by Ravi K on 05th Feb 2014 to identify whether an item is tracked item or
                    //non tracked item.
                    //Modified by Raci K on 06th Feb 2014 as per the exception identified during testing the 
                    //new field value insertion to the database.
                    byte isTrackedItem = 0;
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["IsTrackedItem"])))
                    {
                        if (Convert.ToInt32(dtRow["IsTrackedItem"]) == 1)
                        {
                            isTrackedItem = 1;
                        }
                        else
                        {
                            isTrackedItem = 0;
                        }
                    }
                    else
                    {
                        isTrackedItem = 0;
                    }

                    int itemID = 0;
                    int categoryID = 0;
                    int divisionID = 0;
                    int noOfItems = 0;
                    decimal unitCost = 0;
                    decimal aveCleanPcWt = 0;
                    decimal costPerPound = 0;
                    int weightAuditorID = 0, pricesAuditorID = 0;
                    DateTime dtWeightAuditDate = DateTime.Now;
                    DateTime dtPricesAuditDate = DateTime.Now;
                    int sampleSize = 0;

                    if ((dtRow["LinenItemID"] != null) && (VC.ToString(dtRow["LinenItemID"]) != string.Empty))
                    {
                        itemID = VC.ToInt32(dtRow["LinenItemID"]);
                    }

                    if ((dtRow["LinenItemCategoryID"] != null) && (VC.ToString(dtRow["LinenItemCategoryID"]) != string.Empty))
                    {
                        categoryID = VC.ToInt32(dtRow["LinenItemCategoryID"]);
                    }

                    if ((dtRow["CustomerDivisionID"] != null) && (VC.ToString(dtRow["CustomerDivisionID"]) != string.Empty))
                    {
                        divisionID = VC.ToInt32(dtRow["CustomerDivisionID"]);
                    }

                    if ((dtRow["UnitCostInDollar"] != null) && (VC.ToString(dtRow["UnitCostInDollar"]) != string.Empty))
                    {
                        unitCost = VC.ToDecimal(dtRow["UnitCostInDollar"]);
                    }

                    if ((dtRow["NoOfItems"] != null) && (VC.ToString(dtRow["NoOfItems"]) != string.Empty))
                    {
                        noOfItems = VC.ToInt32(dtRow["NoOfItems"]);
                    }

                    if ((dtRow["AvgCleanPcWeight"] != null) && (VC.ToString(dtRow["AvgCleanPcWeight"]) != string.Empty))
                    {
                        aveCleanPcWt = VC.ToDecimal(dtRow["AvgCleanPcWeight"]);
                    }

                    if ((dtRow["CostPerPoundInDollar"] != null) && (VC.ToString(dtRow["CostPerPoundInDollar"]) != string.Empty))
                    {
                        costPerPound = VC.ToDecimal(dtRow["CostPerPoundInDollar"]);
                    }

                    if ((dtRow["AuditorWeight"] != null) && (VC.ToString(dtRow["AuditorWeight"]) != string.Empty))
                    {
                        int number1;
                        bool isNumber;
                        isNumber = int.TryParse(VC.ToString(dtRow["AuditorWeight"]), out number1);

                        if (isNumber)
                        {
                            weightAuditorID = VC.ToInt32(dtRow["AuditorWeight"]);
                        }
                        else
                        {
                            weightAuditorID = Convert.ToInt32(BL.User.GetUserIDByName(
                                Convert.ToString(dtRow["AuditorWeight"])));
                        }
                    }

                    if ((dtRow["AuditorPrices"] != null) && (VC.ToString(dtRow["AuditorPrices"]) != string.Empty))
                    {
                        int number1;
                        bool isNumber;
                        isNumber = int.TryParse(VC.ToString(dtRow["AuditorPrices"]), out number1);

                        if (isNumber)
                        {
                            pricesAuditorID = VC.ToInt32(dtRow["AuditorPrices"]);
                        }
                        else
                        {
                            pricesAuditorID = Convert.ToInt32(BL.User.GetUserIDByName(
                                Convert.ToString(dtRow["AuditorPrices"])));
                        }
                    }

                    if ((dtRow["WeightAuditDate"] != null) && (VC.ToString(dtRow["WeightAuditDate"]) != string.Empty))
                    {
                        dtWeightAuditDate = Convert.ToDateTime(dtRow["WeightAuditDate"]);
                    }

                    if ((dtRow["PricesAuditDate"] != null) && (VC.ToString(dtRow["PricesAuditDate"]) != string.Empty))
                    {
                        dtPricesAuditDate = Convert.ToDateTime(dtRow["PricesAuditDate"]);
                    }

                    if ((dtRow["SampleSize"] != null) && (VC.ToString(dtRow["SampleSize"]) != string.Empty))
                    {
                        sampleSize = VC.ToInt32(dtRow["SampleSize"]);
                    }

                    // Check if linen item exists in contracted items list
                    ConnectionString objConNew = new ConnectionString();
                    ObjectResult<Entities.LinenItemsExpected> objResult =
                        objConNew.objTenderCareSystemContainer.LinenItemsExpectedSelectSingle(id, itemID);

                    List<Entities.LinenItemsExpected> objItemExists = objResult.ToList<Entities.LinenItemsExpected>();

                    // If exists then update else insert
                    if ((objItemExists != null) && (objItemExists.Count > 0))
                    {
                        ConnectionString objCon = new ConnectionString();
                        //Added isTrackedItem field by Ravi K on 05th Feb 2014 to store the item
                        //whether it is tracked or non tracked item.
                        objCon.objTenderCareSystemContainer.LinenItemsExpectedUpdate(id, itemID
                                        , categoryID, divisionID, billingMethod, unitCost
                                        , noOfItems, aveCleanPcWt, costPerPound
                                        , DateTime.Now, weightAuditorID, pricesAuditorID
                                        , dtWeightAuditDate, dtPricesAuditDate, sampleSize,isTrackedItem);

                        if (string.IsNullOrEmpty(Convert.ToString(itemIDs)))
                        {
                            itemIDs = Convert.ToString(itemID);
                        }
                        else
                        {
                            itemIDs = itemIDs + "," + Convert.ToString(itemID);
                        }
                    }
                    else
                    {
                        ConnectionString objCon = new ConnectionString();
                        //Added IsTrackedItem field by Ravi K to identify the Tracked item on 05th Feb 2014
                        objCon.objTenderCareSystemContainer.LinenItemsExpectedInsert(this.id, itemID
                                        , categoryID, divisionID, billingMethod, unitCost
                                        , noOfItems, aveCleanPcWt, costPerPound
                                        , DateTime.Now, weightAuditorID, pricesAuditorID
                                        , dtWeightAuditDate, dtWeightAuditDate, sampleSize,isTrackedItem);

                        if (string.IsNullOrEmpty(Convert.ToString(itemID)))
                        {
                            itemIDs = Convert.ToString(itemID);
                        }
                        else
                        {
                            itemIDs = itemIDs + "," + Convert.ToString(itemID);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(itemIDs))
                {
                    ConnectionString objConDelNew = new ConnectionString();
                    objConDelNew.objTenderCareSystemContainer.LinenItemsExpectedDeleteMany(this.id, itemIDs);
                }
            }
            else
            {
                ConnectionString objConDelNew = new ConnectionString();
                objConDelNew.objTenderCareSystemContainer.LinenItemsExpectedDelete(this.id);
            }
        }

        #endregion Update Functions

        #region Delete Functions

        /// <summary>
        /// Function sets Isdelete flag to true into database through form EDM
        /// </summary>
        public void CustomerDelete()
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CustomerDelete(id);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.Customer, VC.ToString(id), "");
        }

        #endregion Delete Functions

        #region Fill Controls

        /// <summary>
        /// Function gets email ids from database and displays its count.
        /// Created By : Suvarna S.     Date : 05-January-2012
        /// Modified By:                Date :
        /// </summary>
        private void UpdateEmailCount()
        {
            int count = 0;

            foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
            {
                List<Entities.CustomerEmail> objCustomerEmail = new List<CustomerEmail>();
                objCustomerEmail = BL.Customer.CustomerEmailSelect(this.id
                    , Convert.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value));

                if ((objCustomerEmail != null) && (objCustomerEmail.Count > 0))
                {
                    DataTable dtEmail = Classes.Common.ListToDataTable(objCustomerEmail);
                    dgvRow.Cells["EmailCount"].Value = dtEmail.Rows.Count;
                    count = count + dtEmail.Rows.Count;
                    DataGridViewButtonCell btnEmailIDs = (dgvRow.Cells["EmailIDs"] as DataGridViewButtonCell);
                    btnEmailIDs.Value = dtEmail.Rows.Count + " - " + "Contacts";
                }
                else
                {
                    dgvRow.Cells["EmailCount"].Value = 0;
                    DataGridViewButtonCell btnEmailIDs = (dgvRow.Cells["EmailIDs"] as DataGridViewButtonCell);
                    btnEmailIDs.Value = "0 - Contacts";
                }
            }

            this.lblEmailRecipientsCount.Text = Convert.ToString(count);
        }

        /// <summary>
        /// Function gets Diff bill to info for customer and divion selected
        /// and updates button text accordingly
        /// Created By : Suvarna S.     Date : 30-Jan-2012
        /// Modified By:                Date :
        /// </summary>
        private void UpdateDiffBillToColumn()
        {
            int count = 0;

            foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
            {
                DataTable dtCustomerBill = new DataTable();
                dtCustomerBill = BL.CustomerDifferentBillToInfo.CustomerDifferentBillToInfoSelect(
                    this.id, Convert.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value));

                if ((dtCustomerBill != null) && (dtCustomerBill.Rows.Count > 0))
                {
                    DataGridViewButtonCell btnDiffAddress = (dgvRow.Cells["DifferentBillTo"] as DataGridViewButtonCell);
                    btnDiffAddress.Value = "Set";
                }
                else
                {
                    DataGridViewButtonCell btnDiffAddress = (dgvRow.Cells["DifferentBillTo"] as DataGridViewButtonCell);
                    btnDiffAddress.Value = "n/a";
                }
            }

            this.lblEmailRecipientsCount.Text = Convert.ToString(count);
        }

        /// <summary>
        /// Function fills grid with customer divisions.
        /// Created By : Suvarna S.     Date : 17-Mar-2011
        /// Modified By:                Date :
        /// </summary>
        private void FillDivisionGrid()
        {
            switch (operation)
            {
                case OperationEnum.Create:
                    FillDivisionGridInCreate();
                    break;

                default:
                    FillDivisionGridInEdit();

                    if (dgvDivisions.Rows.Count == 0)
                    {
                        FillDivisionGridInCreate();
                    }
                    break;
            }

            this.UpdateEmailCount();

            this.UpdateDiffBillToColumn();
        }

        /// <summary>
        /// Function fills customer divion grid in create mode
        /// Created By  : Suvarna S.    Date :  17-Mar-2011
        /// Modified By : Ravi K        Date :  07th Jan 2013
        /// Remarks: Added code to make the Division Checkboxes checked as
        ///         per the Skype Discussion with Richard on 07th Jan 2013
        /// </summary>
        private void FillDivisionGridInCreate()
        {
            List<CustomerDivision> objCustDiv = new List<CustomerDivision>();
            objCustDiv = BL.CustomerDivision.CustomerDivisionSelect();

            DataTable dtCustDiv = Classes.Common.ListToDataTable(objCustDiv);

            foreach (DataRow dtRow in dtCustDiv.Rows)
            {
                dgvDivisions.Rows.Add();
                int RowIndex = dgvDivisions.RowCount - 1;
                DataGridViewRow dgvRow = dgvDivisions.Rows[RowIndex];
                dgvRow.Cells["CustomerDivisionID"].Value = dtRow["ID"];
                dgvRow.Cells["DivisionName"].Value = dtRow["Division"];
                dgvRow.Cells["BulkCost"].Value = "0.0000";
                dgvRow.Cells["EmailID1"].Value = string.Empty;
                dgvRow.Cells["EmailID2"].Value = string.Empty;
                dgvRow.Cells["EmailID3"].Value = string.Empty;

                if (VC.ToString(dtRow["Division"]) == "Rooms")
                {
                    (dgvRow.Cells[0] as DataGridViewCheckBoxCell).Value = true;
                }

                //Added by Ravi K on 07th Dec 2013 to make the default value of the 
                //checkbox checked for all customers in the Divisions Grid
                (dgvRow.Cells[1] as DataGridViewCheckBoxCell).Value = true;
            }

            //Add Management cost center

            if (dgvDivisions.Rows.Count > 0)
            {
                dgvDivisions.Rows.Add();
                int RowIndex = dgvDivisions.RowCount - 1;
                DataGridViewRow dgvRow = dgvDivisions.Rows[RowIndex];
                dgvRow.Cells["CustomerDivisionID"].Value = 4;
                dgvRow.Cells["DivisionName"].Value = "Hotel Management";
                dgvRow.Cells["BulkCost"].Value = "0.0000";
                dgvRow.Cells["EmailID1"].Value = string.Empty;
                dgvRow.Cells["EmailID2"].Value = string.Empty;
                dgvRow.Cells["EmailID3"].Value = string.Empty;

                //Added by Ravi K on 07th Dec 2013 to make the default value of the 
                //checkbox checked for all customers in the Divisions Grid
                (dgvRow.Cells[1] as DataGridViewCheckBoxCell).Value = true;
            }

        }

        /// <summary>
        /// Function fills customer divion grid in edit mode
        /// Created By  : Suvarna S.    Date :  18-Mar-2011
        /// Modified By : Ravi K        Date : 27th Dec 2012
        /// Remarks :   unCommented the "Print Separate DM" Column as per the discussion over Skype.
        /// Modified By : Ravi K        Date : 7th Jan 2013
        /// Remarks :   unCommented the "Print Separate DM" Column as per the discussion over Skype.
        /// </summary>
        private void FillDivisionGridInEdit()
        {
            List<CustomerwiseDivision> objCustwiseDiv = new List<CustomerwiseDivision>();
            objCustwiseDiv = BL.Customer.CustomerwiseDivisionSelect(id);

            DataTable dtCustwiseDiv = Classes.Common.ListToDataTable(objCustwiseDiv);

            List<CustomerDivision> objCustomerDivision = new List<CustomerDivision>();
            objCustomerDivision = BL.CustomerDivision.CustomerDivisionSelect();

            CustomerDivision newCustomerDivision = new CustomerDivision();
            newCustomerDivision.Division = "Hotel Management";
            newCustomerDivision.ID = 4;
            newCustomerDivision.EntityKey = null;
            newCustomerDivision.IsDeleted = false;
            newCustomerDivision.IsLocked = false;            

            objCustomerDivision.Add(newCustomerDivision);

            if (objCustwiseDiv.Count < objCustomerDivision.Count)
            {
                foreach (Entities.CustomerDivision div in objCustomerDivision)
                {
                    DataRow[] dtRow = dtCustwiseDiv.Select("CustomerDivisionID = " + div.ID);
                    if (dtRow.Length == 0)
                    {
                        DataRow row = dtCustwiseDiv.NewRow();
                        row["ID"] = 0;
                        row["CustomerID"] = id;
                        row["CustomerDivisionID"] = div.ID;
                        row["BulkCost"] = "0.0000";
                        row["EmailID1"] = string.Empty;
                        row["EmailID2"] = string.Empty;
                        row["EmailID3"] = string.Empty;
                        row["IsDeleted"] = false;
                        row["IsSelected"] = false;
                        dtCustwiseDiv.Rows.Add(row);
                    }
                }

                DataRow[] dtRowNew = dtCustwiseDiv.Select("CustomerDivisionID = " + 4);
                if (dtRowNew.Length == 0)
                {
                    DataRow row = dtCustwiseDiv.NewRow();
                    row["ID"] = 0;
                    row["CustomerID"] = id;
                    row["CustomerDivisionID"] = 4;
                    row["BulkCost"] = "0.0000";
                    row["EmailID1"] = string.Empty;
                    row["EmailID2"] = string.Empty;
                    row["EmailID3"] = string.Empty;
                    row["IsDeleted"] = false;
                    row["IsSelected"] = true;
                    dtCustwiseDiv.Rows.Add(row);
                }



            }

            foreach (DataRow dtRow in dtCustwiseDiv.Rows)
            {
                dgvDivisions.Rows.Add();
                int RowIndex = dgvDivisions.RowCount - 1;
                DataGridViewRow dgvRow = dgvDivisions.Rows[RowIndex];

                if (VC.ToInt32(dtRow["CustomerDivisionID"]) == 4)
                {
                    dtRow["IsSelected"] = true;
                }

                if (Convert.ToBoolean(dtRow["IsSelected"]))
                {
                    (dgvRow.Cells[0] as DataGridViewCheckBoxCell).Value = true;
                }
                else
                {
                    (dgvRow.Cells[0] as DataGridViewCheckBoxCell).Value = false;
                }

                //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["PrintOnSeparatePage"])))
                //{
                //    if (Convert.ToBoolean(dtRow["PrintOnSeparatePage"]))
                //    {
                //        (dgvRow.Cells[1] as DataGridViewCheckBoxCell).Value = true;
                //    }
                //    else
                //    {
                //        (dgvRow.Cells[1] as DataGridViewCheckBoxCell).Value = false;
                //    }
                //}

                dgvRow.Cells["CustomerDivisionID"].Value = dtRow["CustomerDivisionID"];
                dgvRow.Cells["DivisionName"].Value =
                    BL.CustomerDivision.GetCustomerDivision(VC.ToInt32(dtRow["CustomerDivisionID"]));
                dgvRow.Cells["BulkCost"].Value = dtRow["BulkCost"];
                dgvRow.Cells["EmailID1"].Value = dtRow["EmailID1"];
                dgvRow.Cells["EmailID2"].Value = dtRow["EmailID2"];
                dgvRow.Cells["EmailID3"].Value = dtRow["EmailID3"];

                //set division name for Hotel Magement
                if (VC.ToInt32(dtRow["CustomerDivisionID"]) == 4)
                {
                    dgvRow.Cells["DivisionName"].Value = "Hotel Management";
                }

            }
        }

        /// <summary>
        /// Function fill details from customer table to form controls
        /// Created By : Suvarna S. Date : 19-Mar-2011
        /// Modified By: Ravi K     Date : 14th Mar 2013
        /// Remarks:   to display the status of Emailing the Incoming Soil Report
        /// </summary>
        /// <param name="cust"></param>
        private void FillCustomerDetails(Entities.Customer cust)
        {
            id = cust.ID; 
            txtDeliverToName.Text = cust.DeliverToName;
            lblCustomerName.Text = cust.DeliverToName;
            txtBillToName.Text = cust.BillToName;
            txtAddressLine1.Text = cust.AddressLine1;
            txtAddressLine2.Text = cust.AddressLine2;
            txtCity.Text = cust.City;
            cboPreferredCartColor1.Text = cust.PreferredCartColor1;
            this.txtPreferredCartColor1.Text = cust.PreferredCartColor1;
            cboPreferredCartColor2.Text = cust.PreferredCartColor2;
            this.txtPreferredCartColor2.Text = cust.PreferredCartColor2;
            cboPreferredCartColor3.Text = cust.PreferredCartColor3;
            this.txtPreferredCartColor3.Text = cust.PreferredCartColor3;
            cboPreferredCartColor4.Text = cust.PreferredCartColor4;
            this.txtPreferredCartColor4.Text = cust.PreferredCartColor4;
            cboPreferredCartColor5.Text = cust.PreferredCartColor5;
            this.txtPreferredCartColor5.Text = cust.PreferredCartColor5;

            if (cust.State == string.Empty)
            {
                cboState.Text = VC.ToString("<" + SelectAllEnum.Select + ">").Trim();
            }
            else
            {
                cboState.Text = VC.ToString(cust.State);
            }

            txtZipCode.Text = cust.ZipCode;
            txtBillToName.Text = cust.BillToName;
            txtAddLine1.Text = cust.AddLine1;
            txtAddLine2.Text = cust.AddLine2;
            txtCity1.Text = cust.City1;

            if (cust.State1 == string.Empty)
            {
                cboState1.Text = VC.ToString("<" + SelectAllEnum.Select + ">").Trim();
            }
            else
            {
                cboState1.Text = VC.ToString(cust.State1);
            }

            txtZipCode1.Text = cust.ZipCode1;
            txtAttentionTo.Text = cust.AttentionTo;
            txtEmail.Text = cust.Email;
            txtNotes.Text = cust.Notes;
            //added by Umesh on 05/03/2022
            txtCustomerAbbreviation.Text = cust.Abbreviation;

            cboStatus.SelectedIndex = Convert.ToInt32(cust.Status);
            //Added by Ravi K on 15th Nov 2013 to Store the Prev. Status to refer
            //at the time of updating the Customer Linen Items when customer status 
            //is updated.
            this.customerPrevStatus = Convert.ToByte(cust.Status);
            //cboNumberOfPickupDeliveries.SelectedIndex = Convert.ToInt32(cust.NoOfPickupDeliveries);
            txtMaxWeightPerCart.Text = String.Format("{0:#,0}", Convert.ToDouble(cust.MaxWeightPerCartInPounds));//VC.ToString(cust.MaxWeightPerCartInPounds);

            if (cust.SoliedLinenToArriveSorted)
            {
                rdoSoiledLinenToArriveSortedYes.Checked = true;
                rdoSoiledLinenToArriveSortedNo.Checked = false;
            }
            else
            {
                rdoSoiledLinenToArriveSortedYes.Checked = false;
                rdoSoiledLinenToArriveSortedNo.Checked = true;
            }

            int LinenArrivalCondition = BL.Customer.GetLinenArrivalConditionByCustomerId(cust.ID);

            int RoomsQty = BL.Customer.GetRoomsQtyByCustomerId(cust.ID);

            this.txtRoomsQty.Text = Convert.ToString(RoomsQty);

            rdo_General_LinenConditionFullySorted.Checked = ((SoilLinenArrivalConditionEnum)LinenArrivalCondition == SoilLinenArrivalConditionEnum.FullySorted);
            rdo_General_LinenConditionHalfSorted.Checked = ((SoilLinenArrivalConditionEnum)LinenArrivalCondition == SoilLinenArrivalConditionEnum.HalfSorted);
            rdo_General_LinenConditionUnsorted.Checked = ((SoilLinenArrivalConditionEnum)LinenArrivalCondition == SoilLinenArrivalConditionEnum.UnSorted);

            if (cust.ReasonabilityTest)
            {
                rdoReasonabilityTestYes.Checked = true;
                rdoReasonabilityTestNo.Checked = false;
            }
            else
            {
                rdoReasonabilityTestYes.Checked = false;
                rdoReasonabilityTestNo.Checked = true;
            }

            if (Convert.ToBoolean(cust.SuppressAllWtInfoOnDMReprort))
            {
                chkSuppressAllWtInfoOnDMReprort.Checked = true;
            }
            else
            {
                chkSuppressAllWtInfoOnDMReprort.Checked = false;
            }

            //Added by Ravi on 14th Mar 2013 to display the status of Emailing the Incoming Soil Report
            if (Convert.ToBoolean(cust.EmailISReport))
            {
                this.cboEmailISReports.SelectedIndex = 0;
            }
            else
            {
                this.cboEmailISReports.SelectedIndex = 1;
            }


            txtSortingChargesPerHour.Text = string.Format("{0:F2}", cust.SortingChargesPerHourInDollar);

            this.txtContactOne.Text = cust.ContactNumber1;
            this.txtContactTwo.Text = cust.ContactNumber2;
            this.txtContactThree.Text = cust.ContactNumber3;
            this.txtContactFour.Text = cust.ContactNumber4;
        }


        /// <summary>
        /// Function fill details from customer pickup and delivery table to pickup and delivery grid
        /// Created By : Suvarna S. Date : 19-Mar-2011
        /// Modified By:            Date :
        /// </summary>
        private void FillPickupDeliveryGrid()
        {
            //List<CustomerPickupDelivery> objCustomerPickupDelivery = new List<CustomerPickupDelivery>();
            //objCustomerPickupDelivery = BL.CustomerPickupDelivery.CustomerPickupDeliverySelect();

            //if (objCustomerPickupDelivery != null)
            //{
            //    dtDeliveryDetails = new DataTable();
            //    dtDeliveryDetails = Classes.Common.ListToDataTable(objCustomerPickupDelivery);

            //    DataView dtFilter = new DataView(dtDeliveryDetails);
            //    dtFilter.RowFilter = "CustomerID = " + id;
            //    dtFilter.ToTable();

            //    SetPickupAndDeliveryGrid();

            //    foreach (DataRowView row in dtFilter)
            //    {
            //        dgvPickupAndDeliveryList.Rows.Add();

            //        int RowIndex = dgvPickupAndDeliveryList.RowCount - 1;
            //        DataGridViewRow dgvRow = dgvPickupAndDeliveryList.Rows[RowIndex];
            //        dgvRow.Cells["No"].Value = RowIndex + 1;
            //        dgvRow.Cells["PickupNumber"].Value = row["PickupNumber"];
            //        dgvRow.Cells["PickupTime"].Value = row["PickupTimeHrs"] + ":" + row["PickupTimeMins"] + " " 
            //            + row["PickupTimeAmPm"];
            //        dgvRow.Cells["DeliveryNumber"].Value = row["DeliveryNumber"];
            //        dgvRow.Cells["DeliveryTime"].Value = row["DeliveryTimeHrs"] + ":" + row["DeliveryTimeMins"] + " " 
            //            + row["DeliveryTimeAmPm"];
            //    }
            //}
        }

        /// <summary>
        /// Created By: Ravi K      Date: 08th Apr 2013
        /// Remarks: FillReports function fetches and fills the 
        ///          details of the Reports to be enabled/disabled 
        ///          for the selected customer.
        /// </summary>
        /// <param name="customer"></param>
        private void FillReports(int customerID)
        {
            List<SelectSingleCustomersReports_Result> objReports = new List<SelectSingleCustomersReports_Result>();
            objReports = BL.Customer.SelectSingleCustomersReports(customerID);

            if (objReports != null)
            {
                dtReportList = new DataTable();
                dtReportList = Classes.Common.ListToDataTable(objReports);

                //Commented code  by Ravi as on 9th April 
                #region "Commented"
                //dgvReports.DataSource = dtReportList;
                
                //DataView dtFilter = new DataView(dtReportList);
                //dtFilter.RowFilter = "CustomerID = " + id;
                //dtFilter.ToTable();
                
                //Written By Ravi K on 08th Apr 2013 to create 
                //the columns in the Reports Grid
                //AddReportGridColumns();

               // SetReportsGrid();
                ////try
                ////{
                ////    int i = 0;
                ////    dgvReports.Rows.Clear();
                ////    dgvReports.Rows.Add(dtReportList.Rows.Count);
                ////    foreach (DataRow dtRow in dtReportList.Rows)
                ////    {
                ////        dgvReports.Rows[i].Cells["ID"].Value = dtRow["ID"];
                ////        dgvReports.Rows[i].Cells["CustomerID"].Value = dtRow["CustomerID"];
                ////        dgvReports.Rows[i].Cells["CustomerName"].Value = dtRow["CustomerName"];
                ////        dgvReports.Rows[i].Cells["ReportID"].Value = dtRow["ReportID"];
                ////        dgvReports.Rows[i].Cells["ReportName"].Value = dtRow["ReportName"];
                ////        dgvReports.Rows[i].Cells["ReportDisplayName"].Value = dtRow["ReportDisplayName"];
                ////        dgvReports.Rows[i].Cells["DivisionID"].Value = dtRow["DivisionID"];

                ////        if (Convert.ToBoolean(dtRow["FAndB"]))
                ////        {
                ////            dgvReports.Rows[i].Cells[7].Value = true;
                ////        }
                ////        else
                ////        {
                ////            dgvReports.Rows[i].Cells[7].Value = false;
                ////        }

                ////        if (Convert.ToBoolean(dtRow["Rooms"]))
                ////        {
                ////            dgvReports.Rows[i].Cells[8].Value = true;
                ////        }
                ////        else
                ////        {
                ////            dgvReports.Rows[i].Cells[8].Value = false;
                ////        }

                ////        if (Convert.ToBoolean(dtRow["Spa"]))
                ////        {
                ////            dgvReports.Rows[i].Cells[9].Value = true;
                ////        }
                ////        else
                ////        {
                ////            dgvReports.Rows[i].Cells[9].Value = false;
                ////        }
                ////        i++;
                      
                ////    }
                ////}
                ////catch (Exception ex)
                ////{
                ////    throw new ArgumentException(ex.Message);
                ////}
                #endregion

                foreach (DataRow dtRow in dtReportList.Rows)
                {
                    dgvReports.Rows.Add();
                    int RowIndex = dgvReports.RowCount - 1;
                    DataGridViewRow dgvRow = dgvReports.Rows[RowIndex];
                    dgvRow.Cells["ID"].Value = dtRow["ID"];
                    dgvRow.Cells["CustomerID"].Value = dtRow["CustomerID"];
                    dgvRow.Cells["CustomerName"].Value = dtRow["CustomerName"];
                    dgvRow.Cells["ReportID"].Value = dtRow["ReportID"];
                    dgvRow.Cells["ReportName"].Value = dtRow["ReportName"];
                    dgvRow.Cells["ReportDisplayName"].Value = dtRow["ReportDisplayName"];
                    dgvRow.Cells["DivisionID"].Value = dtRow["DivisionID"];

                    if (Convert.ToBoolean(dtRow["FAndB"]))
                    {
                        dgvRow.Cells[7].Value = true;
                    }
                    else
                    {
                        dgvRow.Cells[7].Value = false;
                    }

                    if (Convert.ToBoolean(dtRow["Rooms"]))
                    {
                        dgvRow.Cells[8].Value = true;
                    }
                    else
                    {
                        dgvRow.Cells[8].Value = false;
                    }

                    if (Convert.ToBoolean(dtRow["Spa"]))
                    {
                        dgvRow.Cells[9].Value = true;
                    }
                    else
                    {
                        dgvRow.Cells[9].Value = false;
                    }

                }
                SetReportsGrid();
            }

        }

        /// <summary>
        /// Function fill details from customer invoice info table to form controls
        /// Created By : Suvarna S. Date : 19-Mar-2011
        /// Modified By:            Date :
        /// </summary>
        private void FillCustomerInvoiceInfoGrid()
        {
            List<CustomerInvoiceInformation> objCustomerInvoiceInformation = new List<CustomerInvoiceInformation>();
            objCustomerInvoiceInformation = BL.CustomerInvoiceInformation.CustomerInvoiceInformationSelect();

            if (objCustomerInvoiceInformation != null)
            {
                Entities.CustomerInvoiceInformation CustomerInvoiceInformation =
                    objCustomerInvoiceInformation.Find(
                delegate(Entities.CustomerInvoiceInformation c)
                {
                    return c.CustomerID == id;
                }
                );

                if (CustomerInvoiceInformation != null)
                {
                    switch (CustomerInvoiceInformation.InvoiceFrequency)
                    {
                        case 0:
                            lblInvoiceFrequencyValue.Text = VC.ToString(SelectAllEnum.Select);
                            invFrequency = 0;
                            break;

                        case 1:
                            lblInvoiceFrequencyValue.Text = VC.ToString(InvoiceFrequenceEnum.Monthly);
                            invFrequency = 1;
                            break;

                        case 2:
                            lblInvoiceFrequencyValue.Text = Classes.Common.SplitString(VC.ToString(InvoiceFrequenceEnum.BiWeekly));
                            invFrequency = 2;
                            break;

                        case 3:
                            lblInvoiceFrequencyValue.Text = VC.ToString(InvoiceFrequenceEnum.Weekly);
                            invFrequency = 3;
                            break;

                        case 4:
                            lblInvoiceFrequencyValue.Text = Classes.Common.SplitString(VC.ToString(InvoiceFrequenceEnum.NetDays));
                            invFrequency = 4;
                            break;

                        case 5:
                            lblInvoiceFrequencyValue.Text = VC.ToString(InvoiceFrequenceEnum.Daily);
                            invFrequency = 5;
                            break;

                        default:
                            break;
                    }

                    switch (CustomerInvoiceInformation.StartDay)
                    {
                        case 0:
                            lblStartDayValue.Text = VC.ToString(SelectAllEnum.Select);
                            startDay1 = 0;
                            break;

                        case 1:
                            lblStartDayValue.Text = VC.ToString(DaysEnum.Sunday);
                            startDay1 = 1;
                            break;

                        case 2:
                            lblStartDayValue.Text = VC.ToString(DaysEnum.Monday);
                            startDay1 = 2;
                            break;

                        case 3:
                            lblStartDayValue.Text = VC.ToString(DaysEnum.Tuesday);
                            startDay1 = 3;
                            break;

                        case 4:
                            lblStartDayValue.Text = VC.ToString(DaysEnum.Wednesday);
                            startDay1 = 4;
                            break;

                        case 5:
                            lblStartDayValue.Text = VC.ToString(DaysEnum.Thursday);
                            startDay1 = 5;
                            break;

                        case 6:
                            lblStartDayValue.Text = VC.ToString(DaysEnum.Friday);
                            startDay1 = 6;
                            break;

                        case 7:
                            lblStartDayValue.Text = VC.ToString(DaysEnum.Saturday);
                            startDay1 = 7;
                            break;

                        default:
                            break;
                    }

                    if (Convert.ToBoolean(CustomerInvoiceInformation.SplitBilling))
                    {
                        chkSplitBilling.Checked = true;
                    }
                    else
                    {
                        chkSplitBilling.Checked = false;
                    }

                    lblNumberofDaysValue.Text = Convert.ToString(CustomerInvoiceInformation.NumberOfDays);
                }
            }
        }

        DataTable dtAddedRows = new DataTable();

        /// <summary>
        /// Function fill details from customer linen ltems expected table to linen items expected grid
        /// Created By : Suvarna S. Date : 19-Mar-2011
        /// Modified By:            Date :
        /// </summary>
        private void FillLinenItemsExpectedGrid(bool flag)
        {
            List<vwLinenItemsExpected> objLinenItemsExpected = new List<vwLinenItemsExpected>();
            objLinenItemsExpected = BL.LinenItemsExpected.LinenItemsExpectedSelectForSingleCustomer(this.id);

            if (objLinenItemsExpected != null)
            {
                if (flag)
                {
                    dtLinenItemsExpected = new DataTable();
                    dtLinenItemsExpected = Classes.Common.ListToDataTable(objLinenItemsExpected);

                    this.dtNewLinenItems = dtLinenItemsExpected.Copy();
                }
                else
                {
                    this.dtLinenItemsExpected = this.dtNewLinenItems.Copy();
                }

                // Before filter get TotalRowCount to display on the label
                int totalRowCount = dtLinenItemsExpected.Rows.Count;

                string filterCriteria = string.Empty;

                filterCriteria = "CustomerID = " + id ;
                //Added by Ravi K on 22nd Oct 2013 to Filter the Data based on either Custom Text box specified
                //division filter or combobox selected Division.
                if (!string.IsNullOrEmpty(this.txtCustomerDivisionLookup.Text))
                {
                    filterCriteria = filterCriteria + " AND CustomerDivisionName LIKE '%" +
                        this.txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'";
                }
                else if(this.cboCustomerItemsDivision.Text.Trim() != "<All>")
                {
                    filterCriteria = filterCriteria + " AND CustomerDivisionName LIKE '%" + 
                        this.cboCustomerItemsDivision.Text.Trim().Replace("'", "''") + "%'";
                }

                if (cboBillingMethod.SelectedIndex == 1)
                {
                    filterCriteria = filterCriteria + " AND BillingMethod = 1";
                }
                else if (cboBillingMethod.SelectedIndex == 2)
                {
                    filterCriteria = filterCriteria + " AND BillingMethod = 0";
                }
                if (!string.IsNullOrEmpty(this.txtlinenItemCategoryNameLookup.Text))
                {
                    filterCriteria = filterCriteria + " AND LinenItemCategoryName LIKE '%" +
                        this.txtlinenItemCategoryNameLookup.Text.Trim().Replace("'", "''") + "%'";
                }
                DataView dtFilterDiv = new DataView(dtLinenItemsExpected);
                dtFilterDiv.RowFilter = filterCriteria;
                dtLinenItemsExpected = dtFilterDiv.ToTable();

                // Display label for DataGridView showing number of records in DataGridView            
                int filteredRowCount = dtLinenItemsExpected.Rows.Count;

                if (filteredRowCount > 1)
                {
                    lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
                }
                else if (filteredRowCount == 1)
                {
                    lblRowsOutOf.Text = "Displaying " + filteredRowCount + " row out of " + totalRowCount;
                }
                else
                {
                    lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
                }

                this.dgvItemDetails.Rows.Clear();

                foreach (DataRow row in dtLinenItemsExpected.Rows)
                {
                    this.dgvItemDetails.Rows.Add();

                    DataGridViewRow dgvRow = this.dgvItemDetails.Rows[this.dgvItemDetails.Rows.Count - 1];

                    dgvRow.Cells["ID"].Value = row["ID"];
                    dgvRow.Cells["CustomerID"].Value = row["CustomerID"];
                    dgvRow.Cells["CustomerName"].Value = row["CustomerName"];
                    dgvRow.Cells["LinenItemID"].Value = row["LinenItemID"];
                    dgvRow.Cells["LinenItemName"].Value = row["LinenItemName"];
                    dgvRow.Cells["CustomerDivisionID"].Value = row["CustomerDivisionID"];
                    dgvRow.Cells["CustomerDivisionName"].Value = row["CustomerDivisionName"];
                    dgvRow.Cells["LinenItemCategoryID"].Value = row["LinenItemCategoryID"];
                    dgvRow.Cells["LinenItemCategoryName"].Value = row["LinenItemCategoryName"];
                    dgvRow.Cells["BillingMethod"].Value = row["BillingMethod"];
                    dgvRow.Cells["BillMethod"].Value = row["BillMethod"];
                    dgvRow.Cells["UnitCostInDollar"].Value = row["UnitCostInDollar"];
                    dgvRow.Cells["NoOfItems"].Value = row["NoOfItems"];
                    dgvRow.Cells["AvgCleanPcWeight"].Value = row["AvgCleanPcWeight"];
                    dgvRow.Cells["CostPerPoundInDollar"].Value = row["CostPerPoundInDollar"];
                    dgvRow.Cells["IsDeleted"].Value = row["IsDeleted"];
                    //Added by Ravi k on 05th Feb 2014 to fill the details for the item to be Tracked or Non Tracked Item.
                    dgvRow.Cells["IsTrackedItem"].Value = row["IsTrackedItem"];

                    if (!string.IsNullOrEmpty(VC.ToString(row["Created"])))
                    {
                        dgvRow.Cells["Created"].Value = Convert.ToDateTime(VC.ToString(row["Created"])).ToString("yyyy/MM/dd");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["Modified"])))
                    {
                        dgvRow.Cells["Modified"].Value = Convert.ToDateTime(VC.ToString(row["Modified"])).ToString("yyyy/MM/dd");
                    }

                    dgvRow.Cells["AuditorWeight"].Value = row["AuditorWeight"];

                    if (!string.IsNullOrEmpty(Convert.ToString(row["WeightAuditorName"])))
                    {
                        dgvRow.Cells["WeightAuditorName"].Value = row["WeightAuditorName"];
                    }
                    else
                    {
                        dgvRow.Cells["WeightAuditorName"].Value = string.Empty;
                    }

                    dgvRow.Cells["AuditorPrices"].Value = row["AuditorPrices"];

                    if (!string.IsNullOrEmpty(Convert.ToString(row["PriceAuditorName"])))
                    {
                        dgvRow.Cells["PriceAuditorName"].Value = row["PriceAuditorName"];
                    }
                    else
                    {
                        dgvRow.Cells["PriceAuditorName"].Value = string.Empty;
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["WeightAuditDate"])))
                    {
                        dgvRow.Cells["WeightAuditDate"].Value = Convert.ToDateTime(VC.ToString(row["WeightAuditDate"]))
                            .ToString("yyyy/MM/dd");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["PricesAuditDate"])))
                    {
                        dgvRow.Cells["PricesAuditDate"].Value = Convert.ToDateTime(VC.ToString(row["PricesAuditDate"]))
                            .ToString("yyyy/MM/dd");
                    }

                    dgvRow.Cells["SampleSize"].Value = row["SampleSize"];

                    if (Convert.ToInt32(row["Department"]) == 0)
                    {
                        dgvRow.Cells["Department"].Value = "Flatwork";
                    }
                    else if (Convert.ToInt32(row["Department"]) == 1)
                    {
                        dgvRow.Cells["Department"].Value = "Full-dry";
                    }
                    else
                    {
                        dgvRow.Cells["Department"].Value = "Dry Clean";
                    }
                }

                this.SetItemDetailsGrid();
            }
        }

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// Modified By : Suvarna S.    Date : 05-May-2011
        /// Mod Reason  : Added code to fill group ref doc tab controls
        /// Modified By: Ravi K         Date: 13th Feb 2013
        /// Remarks: Added a parameter to fetch the data on the basis of Customer
        ///          Status.
        /// Modified By: Ravi K         Date: 25th Oct 2013
        /// Remarks: Added a Status parameter to fetch the data on the basis of Customer
        ///          Status.
        /// </summary>
        private void FillControls()
        {
            List<Customer> objCustomer = new List<Customer>();
            objCustomer = BL.Customer.CustomerListSelect(CustomerStatus);

            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboCustomerItemsDivision, true, SelectAllEnum.All, id );

            FillComboboxes();
            FillDivisionGrid();

            if (id > 0)
            {
                Entities.Customer Customer = objCustomer.Find(
                        delegate(Entities.Customer c)
                        {
                            return c.ID == id;
                        }
                        );

                if (Customer != null)
                {
                    FillCustomerDetails(Customer);
                    FillPickupDeliveryGrid();
                    FillCustomerInvoiceInfoGrid();
                    FillLinenItemsExpectedGrid(true);
                    //Written By Ravi on 09th Apr 2013
                    FillReports(Id);

                    this.dtFileList = BL.Customer.GetRefDocs(VC.ToInt32(id));
                    this.SetRefDocList(dtFileList);
                }
            }
            else
            {
                lblCustomerName.Text = string.Empty;
                this.txtAttentionTo.Text = "Accts. Payable Dept.";
                this.cboState.Text = "IL";
                this.cboState1.Text = "IL";
            }


        }

        #endregion Fill Controls

        #region Button Click Functions

        /// <summary>
        /// Modified By: Ravi k     Date: 14th Jan 2013
        /// Remarks: Changed the Name of Column Bill to "Different Bill To"
        ///          to "Different \nCustomer Name" as per the Discussion with Richard
        /// Modified By: Ravi k     Date: 14th Mar 2013
        /// Remarks: provide a Default Value as Disable for Disabling the Customer Email ID's for 
        ///          Incoming Soil Report.
        /// Function performs actions on Form Load Event
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(Text) + " [" + operation + "]";

            if (this.operation != OperationEnum.Create)
            {
                this.lblDivNotice.Visible = false;
            }
            else
            {
                this.lblDivNotice.Visible = true;
            }

            lblInvoiceFrequencyValue.Text = VC.ToString(SelectAllEnum.Select);
            lblStartDayValue.Text = VC.ToString(SelectAllEnum.Select);

            if (cboStatus.Items.Count > 0)
            {
                cboStatus.SelectedIndex = 1;
            }

            //if (cboNumberOfPickupDeliveries.Items.Count > 0)
            //{
            //    cboNumberOfPickupDeliveries.SelectedIndex = 0;
            //}

            //Added By Ravi to provide a Default Value as Disable for Disabling the Customer Email ID's for 
            //Incoming Soil Report
            if (cboEmailISReports.Items.Count > 0)
            {
                cboEmailISReports.SelectedIndex = 1;
            }

            //dgvPickupAndDeliveryList.Columns.Add("No", "No.");
            //dgvPickupAndDeliveryList.Columns.Add("PickupNumber", "Pickup Number");
            //dgvPickupAndDeliveryList.Columns.Add("PickupTime", "Pickup Time");
            //dgvPickupAndDeliveryList.Columns.Add("DeliveryNumber", "Delivery Number");
            //dgvPickupAndDeliveryList.Columns.Add("DeliveryTime", "Delivery Time");
            //SetPickupAndDeliveryGrid();

            DataGridViewCheckBoxColumn dataGridViewCheckBoxColumnObject = new DataGridViewCheckBoxColumn();
            dgvDivisions.Columns.Add(dataGridViewCheckBoxColumnObject);

            DataGridViewCheckBoxColumn dataGridViewCheckBoxColumnObjectDivNoNewPage = new DataGridViewCheckBoxColumn();
            dgvDivisions.Columns.Add(dataGridViewCheckBoxColumnObjectDivNoNewPage);

            dgvDivisions.Columns.Add("CustomerDivisionID", "Customer Division ID");
            dgvDivisions.Columns.Add("DivisionName", "Cost Center");
            dgvDivisions.Columns.Add("BulkCost", "Bulk Per Lb. Process Charge");
            dgvDivisions.Columns.Add("EmailID1", "E-mail Address1");
            dgvDivisions.Columns.Add("EmailID2", "E-mail Address2");
            dgvDivisions.Columns.Add("EmailID3", "E-mail Address3");

            DataGridViewButtonColumn btnEmailIDs = new DataGridViewButtonColumn();
            {
                btnEmailIDs.Name = "EmailIDs";
                btnEmailIDs.Text = "Email ID's";
                btnEmailIDs.CellTemplate.Style.BackColor = Color.Honeydew;
            }
            this.dgvDivisions.Columns.Add(btnEmailIDs);

            this.dgvDivisions.Columns.Add("EmailCount", "Email ID Count");

            DataGridViewButtonColumn btnDiffBillToName = new DataGridViewButtonColumn();
            {
                btnDiffBillToName.Name = "DifferentBillTo";
                btnDiffBillToName.HeaderText = "Different \nCustomer Name";
                btnDiffBillToName.Text = "n/a";
                btnDiffBillToName.CellTemplate.Style.BackColor = Color.Honeydew;
            }
            this.dgvDivisions.Columns.Add(btnDiffBillToName);

            SetDivisionsGrid();

            cboDivision.Enabled = false;

            this.dgvItemDetails.Columns.Add("ID", "ID");
            this.dgvItemDetails.Columns.Add("CustomerID", "CustomerID");
            this.dgvItemDetails.Columns.Add("CustomerName", "CustomerName");
            this.dgvItemDetails.Columns.Add("LinenItemID", "LinenItemID");
            this.dgvItemDetails.Columns.Add("LinenItemName", "LinenItemName");
            this.dgvItemDetails.Columns.Add("CustomerDivisionID", "CustomerDivisionID");
            this.dgvItemDetails.Columns.Add("CustomerDivisionName", "CustomerDivisionName");
            this.dgvItemDetails.Columns.Add("LinenItemCategoryID", "LinenItemCategoryID");
            this.dgvItemDetails.Columns.Add("LinenItemCategoryName", "LinenItemCategoryName");
            this.dgvItemDetails.Columns.Add("BillingMethod", "BillingMethod");
            this.dgvItemDetails.Columns.Add("BillMethod", "BillMethod");
            this.dgvItemDetails.Columns.Add("UnitCostInDollar", "UnitCostInDollar");
            this.dgvItemDetails.Columns.Add("NoOfItems", "NoOfItems");
            this.dgvItemDetails.Columns.Add("Department", "Dept.");
            this.dgvItemDetails.Columns.Add("AvgCleanPcWeight", "AvgCleanPcWeight");
            this.dgvItemDetails.Columns.Add("CostPerPoundInDollar", "CostPerPoundInDollar");
            this.dgvItemDetails.Columns.Add("IsDeleted", "IsDeleted");
            this.dgvItemDetails.Columns.Add("Created", "Created");
            this.dgvItemDetails.Columns.Add("Modified", "Modified");
            this.dgvItemDetails.Columns.Add("AuditorWeight", "AuditorWeight");
            this.dgvItemDetails.Columns.Add("WeightAuditorName", "WeightAuditorName");
            this.dgvItemDetails.Columns.Add("AuditorPrices", "AuditorPrices");
            this.dgvItemDetails.Columns.Add("PriceAuditorName", "PriceAuditorName");
            this.dgvItemDetails.Columns.Add("WeightAuditDate", "WeightAuditDate");
            this.dgvItemDetails.Columns.Add("PricesAuditDate", "PricesAuditDate");
            this.dgvItemDetails.Columns.Add("SampleSize", "SampleSize");
            //added by ravi k to display the item status of tracked or non tracked item. on 05th feb 2014
            this.dgvItemDetails.Columns.Add("IsTrackedItem", "IsTrackedItem");
            this.SetItemDetailsGrid();

            //Add Reports Grid Columns
            this.dgvReports.Columns.Add("ID", "ID");
            this.dgvReports.Columns.Add("CustomerID", "CustomerID");
            this.dgvReports.Columns.Add("CustomerName", "CustomerName");
            this.dgvReports.Columns.Add("ReportID", "ReportID");
            this.dgvReports.Columns.Add("ReportName", "Report Name");
            this.dgvReports.Columns.Add("ReportDisplayName", "Display Name");
            this.dgvReports.Columns.Add("DivisionID", "DivisionID");
            
            DataGridViewCheckBoxColumn dataGridViewFAndBCheckBoxColumnObject = new DataGridViewCheckBoxColumn();
            dgvReports.Columns.Add(dataGridViewFAndBCheckBoxColumnObject);
            
            DataGridViewCheckBoxColumn dataGridViewRoomsCheckBoxColumnObject = new DataGridViewCheckBoxColumn();
            dgvReports.Columns.Add(dataGridViewRoomsCheckBoxColumnObject);
            
            DataGridViewCheckBoxColumn dataGridViewSpaCheckBoxColumnObject = new DataGridViewCheckBoxColumn();
            dgvReports.Columns.Add(dataGridViewSpaCheckBoxColumnObject);
            
            SetReportsGrid();
            
            this.FillControls();

            this.FillItemsDetailsGrid();
        }

        /// <summary>
        /// Function performs actions on Add Button Click Event
        /// </summary>
        private void OnAddClick()
        {
            //if (Convert.ToInt32(cboNumberOfPickupDeliveries.Text) > dgvPickupAndDeliveryList.Rows.Count)
            //{
            //    CustomerPickupDeliveryForm objManageCustomersPickupDeliveryForm
            //        = new CustomerPickupDeliveryForm(OperationEnum.Create, dtDeliveryDetails);
            //    objManageCustomersPickupDeliveryForm.ShowDialog();

            //    drResult = objManageCustomersPickupDeliveryForm.DrResult;
            //    if (drResult != DialogResult.No)
            //    {
            //        if (objManageCustomersPickupDeliveryForm.CustomerPickupDelivery != null)
            //        {
            //            string pickupNumber = string.Empty;
            //            string deliveryNumber = string.Empty;
            //            string pickupHrs = string.Empty;
            //            string pickupMins = string.Empty;
            //            string pickupAmPm = string.Empty;
            //            string deliveryHrs = string.Empty;
            //            string deliveryMins = string.Empty;
            //            string deliveryAmPm = string.Empty;
            //            string pickupTime = string.Empty;
            //            string deliveryTime = string.Empty;
            //            bool duplicateFlag = false;

            //            if (dgvPickupAndDeliveryList.Rows.Count > 0)
            //            {
            //                foreach (DataGridViewRow dtRow in dgvPickupAndDeliveryList.Rows)
            //                {
            //                    pickupNumber = Convert.ToString(dtRow.Cells["PickupNumber"].Value);

            //                    if (VC.ToString(dtRow.Cells["PickupTime"].Value).Length > 2)
            //                    {
            //                        pickupHrs = Convert.ToString(dtRow.Cells["PickupTime"].Value).Substring(0, 2);
            //                        pickupTime = pickupHrs;
            //                    }

            //                    if (VC.ToString(dtRow.Cells["PickupTime"].Value).Length > 5)
            //                    {
            //                        pickupMins = Convert.ToString(dtRow.Cells["PickupTime"].Value).Substring(3, 2);
            //                        pickupTime = pickupTime + ":" + pickupMins;
            //                    }

            //                    //if (VC.ToString(dtRow.Cells["PickupTime"].Value).Length >= 8)
            //                    //{
            //                    //    pickupAmPm = Convert.ToString(dtRow.Cells["PickupTime"].Value).Substring(6, 2);
            //                    //    pickupTime = pickupTime + " " + pickupAmPm;
            //                    //}

            //                    deliveryNumber = Convert.ToString(dtRow.Cells["DeliveryNumber"].Value);

            //                    if (VC.ToString(dtRow.Cells["DeliveryTime"].Value).Length > 2)
            //                    {
            //                        deliveryHrs = Convert.ToString(dtRow.Cells["DeliveryTime"].Value).Substring(0, 2);
            //                        deliveryTime = deliveryHrs;
            //                    }

            //                    if (VC.ToString(dtRow.Cells["DeliveryTime"].Value).Length > 5)
            //                    {
            //                        deliveryMins = Convert.ToString(dtRow.Cells["DeliveryTime"].Value).Substring(3, 2);
            //                        deliveryTime = deliveryTime + ":" + deliveryMins;
            //                    }

            //                    //if (VC.ToString(dtRow.Cells["DeliveryTime"].Value).Length >= 8)
            //                    //{
            //                    //    deliveryAmPm = Convert.ToString(dtRow.Cells["DeliveryTime"].Value).Substring(6, 2);
            //                    //    deliveryTime = deliveryTime + " " + deliveryAmPm;
            //                    //}

            //                    string pickup = objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeHrs + ":" +
            //                        objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeMins;// +" " +
            //                    //objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeAmPm;

            //                    string delivery = objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeHrs + ":" +
            //                        objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeMins;// +" " +
            //                    //objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeAmPm;

            //                    if (objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupNumber
            //                        == pickupNumber &&
            //                        pickup
            //                        == pickupTime &&
            //                        objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryNumber
            //                        == deliveryNumber &&
            //                        delivery
            //                        == deliveryTime)
            //                    {
            //                        duplicateFlag = true;
            //                        Classes.Common.ShowMessage("Duplicate Contains");
            //                        break;
            //                    }
            //                    else
            //                    {
            //                        duplicateFlag = false;
            //                    }
            //                }

            //                if (!duplicateFlag)
            //                {
            //                    dgvPickupAndDeliveryList.Rows.Add();

            //                    int RowIndex = dgvPickupAndDeliveryList.RowCount - 1;
            //                    DataGridViewRow dgvRow = dgvPickupAndDeliveryList.Rows[RowIndex];
            //                    dgvRow.Cells["No"].Value = RowIndex + 1;
            //                    dgvRow.Cells["PickupNumber"].Value
            //                        = objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupNumber;
            //                    dgvRow.Cells["PickupTime"].Value =
            //                       objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeHrs + ":" +
            //                       objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeMins;//  +" " +
            //                    //objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeAmPm;
            //                    dgvRow.Cells["DeliveryNumber"].Value =
            //                        objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryNumber;
            //                    dgvRow.Cells["DeliveryTime"].Value =
            //                        objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeHrs + ":" +
            //                        objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeMins;// + " " +
            //                    //objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeAmPm;                               
            //                }
            //            }
            //            else
            //            {
            //                dgvPickupAndDeliveryList.Rows.Add();

            //                int RowIndex = dgvPickupAndDeliveryList.RowCount - 1;
            //                DataGridViewRow dgvRow = dgvPickupAndDeliveryList.Rows[RowIndex];
            //                dgvRow.Cells["No"].Value = RowIndex + 1;
            //                dgvRow.Cells["PickupNumber"].Value =
            //                    objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupNumber;
            //                dgvRow.Cells["PickupTime"].Value =
            //                   objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeHrs + ":" +
            //                   objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeMins;// + " " +
            //                //objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeAmPm;

            //                dgvRow.Cells["DeliveryNumber"].Value =
            //                    objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryNumber;

            //                dgvRow.Cells["DeliveryTime"].Value =
            //                    objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeHrs + ":" +
            //                    objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeMins;// + " " +
            //                //objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeAmPm;
            //            }
            //        }
            //    }
            //}
        }

        /// <summary>
        /// Function performs actions on Edit Button Click Event
        /// </summary>
        private void OnEditClick()
        {
            //if (dgvPickupAndDeliveryList.Rows.Count > 0)
            //{
            //    string pickupHrs = string.Empty;
            //    string pickupMins = string.Empty;
            //    string pickupAmPm = string.Empty;
            //    string deliveryHrs = string.Empty;
            //    string deliveryMins = string.Empty;
            //    string deliveryAmPm = string.Empty;

            //    CustomerPickupDeliveryForm objManageCustomersPickupDeliveryForm =
            //       new CustomerPickupDeliveryForm(OperationEnum.Edit);
            //    int rowIndex = dgvPickupAndDeliveryList.SelectedRows[0].Index;

            //    if (VC.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["PickupTime"].Value).Length > 2)
            //    {
            //        pickupHrs = Convert.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["PickupTime"].Value).Substring(0, 2);
            //    }

            //    if (VC.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["PickupTime"].Value).Length > 5)
            //    {
            //        pickupMins = Convert.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["PickupTime"].Value).Substring(3, 2);
            //    }

            //    //if (VC.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["PickupTime"].Value).Length >= 8)
            //    //{
            //    //    pickupAmPm = Convert.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["PickupTime"].Value).Substring(6, 2);
            //    //}

            //    if (VC.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["DeliveryTime"].Value).Length > 2)
            //    {
            //        deliveryHrs = Convert.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["DeliveryTime"].Value).Substring(0, 2);
            //    }

            //    if (VC.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["DeliveryTime"].Value).Length > 5)
            //    {
            //        deliveryMins = Convert.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["DeliveryTime"].Value).Substring(3, 2);
            //    }

            //    //if (VC.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["DeliveryTime"].Value).Length >= 8)
            //    //{
            //    //    deliveryAmPm = Convert.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["DeliveryTime"].Value).Substring(6, 2);
            //    //}

            //    objManageCustomersPickupDeliveryForm.FillControls(rowIndex + 1
            //        , Convert.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["PickupNumber"].Value)
            //        , pickupHrs, pickupMins, pickupAmPm
            //        , Convert.ToString(dgvPickupAndDeliveryList.Rows[rowIndex].Cells["DeliveryNumber"].Value)
            //        , deliveryHrs, deliveryMins, deliveryAmPm);
            //    objManageCustomersPickupDeliveryForm.ShowDialog();

            //    drResult = objManageCustomersPickupDeliveryForm.DrResult;
            //    if (drResult != DialogResult.No)
            //    {
            //        if (objManageCustomersPickupDeliveryForm.CustomerPickupDelivery != null)
            //        {
            //            DataGridViewRow dgvRow = dgvPickupAndDeliveryList.Rows[rowIndex];
            //            dgvRow.Cells["PickupNumber"].Value =
            //                objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupNumber;
            //            dgvRow.Cells["PickupTime"].Value =
            //                objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeHrs + ":" +
            //                objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeMins + " " +
            //                objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.PickupTimeAmPm;
            //            dgvRow.Cells["DeliveryNumber"].Value =
            //                objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryNumber;
            //            dgvRow.Cells["DeliveryTime"].Value =
            //                objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeHrs + ":" +
            //                objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeMins + " " +
            //                objManageCustomersPickupDeliveryForm.CustomerPickupDelivery.DeliveryTimeAmPm;
            //        }
            //    }
            //}
        }

        /// <summary>
        /// Function performs actions on Update Invoice Information Button Click Event
        /// </summary>
        private void OnUpdateInvoiceInformationClick()
        {
            bool flagSplitBilling = false;

            if (chkSplitBilling.Checked) flagSplitBilling = true;
            CustomerInvoiceInfoForm objUpdateInvoiceInfoForm = new CustomerInvoiceInfoForm(operation);
            string frequency = lblInvoiceFrequencyValue.Text;

            switch (frequency)
            {
                case "Select":
                    invFrequency = 0;
                    break;

                case "Monthly":
                    invFrequency = 1;
                    break;

                case "Bi-Weekly":
                    invFrequency = 2;
                    break;

                case "Weekly":
                    invFrequency = 3;
                    break;

                case "Net Days":
                    invFrequency = 4;
                    break;

                case "Daily":
                    invFrequency = 5;
                    break;

                default:
                    break;
            }

            string Day = lblStartDayValue.Text;

            switch (Day)
            {
                case "Select":
                    startDay = 0;
                    break;

                case "Sunday":
                    startDay = 1;
                    break;

                case "Monday":
                    startDay = 2;
                    break;

                case "Tuesday":
                    startDay = 3;
                    break;

                case "Wednesday":
                    startDay = 4;
                    break;

                case "Thursday":
                    startDay = 5;
                    break;

                case "Friday":
                    startDay = 6;
                    break;

                case "Saturday":
                    startDay = 7;
                    break;

                default:
                    break;
            }

            objUpdateInvoiceInfoForm.FillControls(invFrequency, startDay, flagSplitBilling, lblNumberofDaysValue.Text);
            objUpdateInvoiceInfoForm.ShowDialog();

            drResult = objUpdateInvoiceInfoForm.DrResult;

            if (drResult != DialogResult.No)
            {
                if (objUpdateInvoiceInfoForm.CustomerInvoiceInformation != null)
                {
                    invFrequency = Convert.ToInt32
                        (objUpdateInvoiceInfoForm.CustomerInvoiceInformation.InvoiceFrequency);
                    switch (invFrequency)
                    {
                        case 0:
                            lblInvoiceFrequencyValue.Text = VC.ToString(SelectAllEnum.Select);
                            break;

                        case 1:
                            lblInvoiceFrequencyValue.Text = VC.ToString(InvoiceFrequenceEnum.Monthly);
                            break;

                        case 2:
                            lblInvoiceFrequencyValue.Text = Classes.Common.SplitString(VC.ToString(InvoiceFrequenceEnum.BiWeekly));
                            break;

                        case 3:
                            lblInvoiceFrequencyValue.Text = VC.ToString(InvoiceFrequenceEnum.Weekly);
                            break;

                        case 4:
                            lblInvoiceFrequencyValue.Text = Classes.Common.SplitString(VC.ToString(InvoiceFrequenceEnum.NetDays));
                            break;

                        case 5:
                            lblInvoiceFrequencyValue.Text = VC.ToString(InvoiceFrequenceEnum.Daily);
                            break;

                        default:
                            break;
                    }

                    startDay1 = Convert.ToInt32(objUpdateInvoiceInfoForm.CustomerInvoiceInformation.StartDay);
                    switch (startDay1)
                    {
                        case 0:
                            lblStartDayValue.Text = VC.ToString(SelectAllEnum.Select);
                            break;

                        case 1:
                            lblStartDayValue.Text = VC.ToString(DayOfWeek.Sunday);
                            break;

                        case 2:
                            lblStartDayValue.Text = VC.ToString(DayOfWeek.Monday);
                            break;

                        case 3:
                            lblStartDayValue.Text = VC.ToString(DayOfWeek.Tuesday);
                            break;

                        case 4:
                            lblStartDayValue.Text = VC.ToString(DayOfWeek.Wednesday);
                            break;

                        case 5:
                            lblStartDayValue.Text = VC.ToString(DayOfWeek.Thursday);
                            break;

                        case 6:
                            lblStartDayValue.Text = VC.ToString(DayOfWeek.Friday);
                            break;

                        case 7:
                            lblStartDayValue.Text = VC.ToString(DayOfWeek.Saturday);
                            break;

                        default:
                            break;
                    }

                    if (objUpdateInvoiceInfoForm.CustomerInvoiceInformation.SplitBilling == true)
                    {
                        chkSplitBilling.Checked = true;
                    }
                    else
                    {
                        chkSplitBilling.Checked = false;
                    }

                    lblNumberofDaysValue.Text =
                        Convert.ToString(
                        objUpdateInvoiceInfoForm.CustomerInvoiceInformation.NumberOfDays);
                }
            }
        }

        /// <summary>
        /// Function performs actions on Add Linen Items Expected Button Click Event
        /// </summary>
        private void OnAddLinenItemsExpectedClick()
        {
            itemIDs = string.Empty;

            foreach (DataGridViewRow row in this.dgvItemDetails.Rows)
            {
                if (string.IsNullOrEmpty(itemIDs))
                {
                    itemIDs = Convert.ToString(row.Cells["LinenItemID"].Value);
                }
                else
                {
                    itemIDs = itemIDs + "," + Convert.ToString(row.Cells["LinenItemID"].Value);
                }
            }

            string divisionIDs = string.Empty;

            foreach (DataGridViewRow row in dgvDivisions.Rows)
            {
                if (Convert.ToBoolean(row.Cells[0].Value))
                {
                    if (string.IsNullOrEmpty(divisionIDs))
                    {
                        divisionIDs = Convert.ToString(row.Cells["CustomerDivisionID"].Value);
                    }
                    else
                    {
                        divisionIDs = divisionIDs + "','" + Convert.ToString(row.Cells["CustomerDivisionID"].Value);
                    }
                }
            }

            if (this.dgvItemDetails.Rows.Count == 0)
            {
                itemIDs = string.Empty;
            }

            CustomerLaundryItemsExpectedAddForm objUpdateLaundryItemsExpectedForm =
                new CustomerLaundryItemsExpectedAddForm(this.Text, OperationEnum.Create, itemIDs, id, divisionIDs, divisionID);
            objUpdateLaundryItemsExpectedForm.ShowDialog();
            drResult = objUpdateLaundryItemsExpectedForm.DrResult;

            if (drResult == DialogResult.OK)
            {
                itemIDs = objUpdateLaundryItemsExpectedForm.ItemIDs;

                List<LinenItem> objLinenItem = new List<LinenItem>();
                objLinenItem = BL.LinenItem.LinenItemSelect();

                dtItems = Classes.Common.ListToDataTable(objLinenItem);
                DataView dtFilter = new DataView(dtItems);
                dtFilter.RowFilter = "ID in (" + itemIDs + ")";
                dtItems = dtFilter.ToTable();

                List<LinenItemCategory> objLinenItemCategory = new List<LinenItemCategory>();
                objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelect();

                List<CustomerDivision> objCustomerDivision = new List<CustomerDivision>();
                objCustomerDivision = BL.CustomerDivision.CustomerDivisionSelect();

                if (this.dgvItemDetails.Rows.Count > 0)
                {
                    foreach (DataRow row in dtItems.Rows)
                    {
                        int itemID = Convert.ToInt32(row["ID"]);

                        bool flagExists = ItemExists(itemID);

                        if (!flagExists)
                        {
                            Entities.LinenItemCategory LinenItemCategory = objLinenItemCategory.Find(
                            delegate(Entities.LinenItemCategory c)
                            {
                                return c.ID == Convert.ToInt32(row["LinenItemCategoryID"]);
                            }
                            );

                            Entities.CustomerDivision CustomerDivision = objCustomerDivision.Find(
                            delegate(Entities.CustomerDivision c)
                            {
                                return c.ID == Convert.ToInt32(row["CustomerDivisionID"]);
                            }
                            );

                            this.dgvItemDetails.Rows.Add();

                            DataGridViewRow dgvRow = this.dgvItemDetails.Rows[this.dgvItemDetails.Rows.Count - 1];

                            dgvRow.Cells["ID"].Value = 0;
                            dgvRow.Cells["CustomerID"].Value = this.id;
                            dgvRow.Cells["CustomerName"].Value = this.lblCustomerName.Text.Trim();
                            dgvRow.Cells["LinenItemID"].Value = VC.ToString(row["ID"]);
                            dgvRow.Cells["LinenItemName"].Value = VC.ToString(row["Name"]);
                            dgvRow.Cells["CustomerDivisionID"].Value = VC.ToString(row["CustomerDivisionID"]);
                            dgvRow.Cells["CustomerDivisionName"].Value = CustomerDivision.Division;
                            dgvRow.Cells["LinenItemCategoryID"].Value = VC.ToString(row["LinenItemCategoryID"]);
                            dgvRow.Cells["LinenItemCategoryName"].Value = LinenItemCategory.Name;

                            switch (VC.ToString(row["Department"]))
                            {
                                case "0":
                                    dgvRow.Cells["Department"].Value = "Flatwork";
                                    break;

                                case "1":
                                    dgvRow.Cells["Department"].Value = "Full-dry";
                                    break;

                                case "2":
                                    dgvRow.Cells["Department"].Value = "Dry Clean";
                                    break;

                                default:
                                    break;
                            }

                            dgvRow.Cells["BillingMethod"].Value = 0;
                            dgvRow.Cells["BillMethod"].Value = VC.ToString(BillingMethodEnum.Weight);
                            dgvRow.Cells["UnitCostInDollar"].Value = "0.0000";
                            dgvRow.Cells["NoOfItems"].Value = 0;
                            dgvRow.Cells["AvgCleanPcWeight"].Value = Convert.ToDecimal(0);
                            decimal bulkCost = BL.Customer.GetBulkCost(id, Convert.ToInt32(row["CustomerDivisionID"]));
                            dgvRow.Cells["CostPerPoundInDollar"].Value = string.Format("{0:F4}", bulkCost);
                            dgvRow.Cells["IsDeleted"].Value = 0;
                            dgvRow.Cells["Created"].Value = "";
                            dgvRow.Cells["Modified"].Value = "";
                            dgvRow.Cells["AuditorWeight"].Value = "";
                            dgvRow.Cells["WeightAuditorName"].Value = "";
                            dgvRow.Cells["AuditorPrices"].Value = "";
                            dgvRow.Cells["PriceAuditorName"].Value = "";
                            dgvRow.Cells["WeightAuditDate"].Value = "";
                            dgvRow.Cells["PricesAuditDate"].Value = "";
                            dgvRow.Cells["SampleSize"].Value = 0;

                            //DataRow drow = dtLinenItems.Rows.Add();
                            DataRow drow = this.dtNewLinenItems.NewRow();

                            drow["CustomerID"] = this.id;
                            drow["CustomerName"] = this.lblCustomerName.Text.Trim();
                            drow["LinenItemID"] = VC.ToString(row["ID"]);
                            drow["LinenItemName"] = VC.ToString(row["Name"]);
                            drow["CustomerDivisionID"] = VC.ToString(row["CustomerDivisionID"]);
                            drow["CustomerDivisionName"] = CustomerDivision.Division;
                            drow["LinenItemCategoryID"] = VC.ToString(row["LinenItemCategoryID"]);
                            drow["LinenItemCategoryName"] = LinenItemCategory.Name;
                            drow["Department"] = VC.ToString(row["Department"]);
                            drow["BillingMethod"] = 0;
                            drow["BillMethod"] = VC.ToString(BillingMethodEnum.Weight);
                            drow["UnitCostInDollar"] = "0.0000";
                            drow["NoOfItems"] = 0;
                            drow["AvgCleanPcWeight"] = Convert.ToDecimal(0);
                            // decimal bulkCost = BL.Customer.GetBulkCost(id, Convert.ToInt32(row["CustomerDivisionID"]));
                            drow["CostPerPoundInDollar"] = string.Format("{0:F4}", bulkCost);
                            drow["IsDeleted"] = 0;
                            drow["SampleSize"] = 0;

                            this.dtNewLinenItems.Rows.Add(drow);
                        }
                    }
                }
                else
                {
                    foreach (DataRow dtRow in dtItems.Rows)
                    {
                        Entities.LinenItemCategory LinenItemCategory = objLinenItemCategory.Find(
                            delegate(Entities.LinenItemCategory c)
                            {
                                return c.ID == VC.ToInt32(dtRow["LinenItemCategoryID"]);
                            }
                            );

                        Entities.CustomerDivision CustomerDivision = objCustomerDivision.Find(
                            delegate(Entities.CustomerDivision c)
                            {
                                return c.ID == Convert.ToInt32(dtRow["CustomerDivisionID"]);
                            }
                            );

                        this.dgvItemDetails.Rows.Add();

                        DataGridViewRow dgvRow = this.dgvItemDetails.Rows[this.dgvItemDetails.Rows.Count - 1];

                        dgvRow.Cells["ID"].Value = 0;
                        dgvRow.Cells["CustomerID"].Value = this.id;
                        dgvRow.Cells["CustomerName"].Value = this.lblCustomerName.Text.Trim();
                        dgvRow.Cells["LinenItemID"].Value = dtRow["ID"];
                        dgvRow.Cells["LinenItemName"].Value = dtRow["Name"];
                        dgvRow.Cells["CustomerDivisionID"].Value = dtRow["CustomerDivisionID"];
                        dgvRow.Cells["CustomerDivisionName"].Value = CustomerDivision.Division;
                        dgvRow.Cells["LinenItemCategoryID"].Value = dtRow["LinenItemCategoryID"];
                        dgvRow.Cells["LinenItemCategoryName"].Value = LinenItemCategory.Name;
                        dgvRow.Cells["BillingMethod"].Value = 0;
                        dgvRow.Cells["BillMethod"].Value = VC.ToString(BillingMethodEnum.Weight);
                        dgvRow.Cells["UnitCostInDollar"].Value = "0.0000";
                        dgvRow.Cells["NoOfItems"].Value = 0;
                        dgvRow.Cells["AvgCleanPcWeight"].Value = Convert.ToDecimal(0);
                        decimal bulkCost = BL.Customer.GetBulkCost(id, Convert.ToInt32(dtRow["CustomerDivisionID"]));
                        dgvRow.Cells["CostPerPoundInDollar"].Value = string.Format("{0:F4}", bulkCost);
                        dgvRow.Cells["IsDeleted"].Value = 0;
                        dgvRow.Cells["Created"].Value = "";
                        dgvRow.Cells["Modified"].Value = "";
                        dgvRow.Cells["AuditorWeight"].Value = "";
                        dgvRow.Cells["WeightAuditorName"].Value = "";
                        dgvRow.Cells["AuditorPrices"].Value = "";
                        dgvRow.Cells["PriceAuditorName"].Value = "";
                        dgvRow.Cells["WeightAuditDate"].Value = "";
                        dgvRow.Cells["PricesAuditDate"].Value = "";
                        dgvRow.Cells["SampleSize"].Value = 0;

                        DataRow drow = this.dtNewLinenItems.NewRow();

                        drow["CustomerID"] = this.id;
                        drow["CustomerName"] = this.lblCustomerName.Text.Trim();
                        drow["LinenItemID"] = VC.ToString(dtRow["ID"]);
                        drow["LinenItemName"] = VC.ToString(dtRow["Name"]);
                        drow["CustomerDivisionID"] = VC.ToString(dtRow["CustomerDivisionID"]);
                        drow["CustomerDivisionName"] = CustomerDivision.Division;
                        drow["LinenItemCategoryID"] = VC.ToString(dtRow["LinenItemCategoryID"]);
                        drow["LinenItemCategoryName"] = LinenItemCategory.Name;
                        drow["BillingMethod"] = 0;
                        drow["BillMethod"] = VC.ToString(BillingMethodEnum.Weight);
                        drow["UnitCostInDollar"] = "0.0000";
                        drow["NoOfItems"] = 0;
                        drow["AvgCleanPcWeight"] = Convert.ToDecimal(0);
                        drow["CostPerPoundInDollar"] = string.Format("{0:F4}", bulkCost);
                        drow["IsDeleted"] = 0;
                        drow["SampleSize"] = 0;

                        this.dtNewLinenItems.Rows.Add(drow);
                    }
                }

                this.dgvItemDetails.Rows[this.dgvItemDetails.Rows.Count - 1].Cells["LinenItemName"].Selected = true;

                this.SetItemDetailsGrid();
            }
        }

        /// <summary>
        /// Function performs actions on Edit Linen Items Expected Button Click Event
        /// Modified By: Ravi K     Date: 26th Jun 2013
        /// Remarks: Changed the Weight AuditorID and Weight Audit Date as per the 
        ///          discussion with Richard to reflect the current logged in user and
        ///          the Current Date.
        /// </summary>
        private void OnEditLinenItemsExpectedClick()
        {
            if (this.dgvItemDetails.SelectedRows.Count > 0)
            {
                int selectedIndex = this.dgvItemDetails.SelectedRows[0].Index;

                int divisionID = 0;
                int categoryID = 0;
                int itemId = 0;
                string divisionName = string.Empty;
                string categoryName = string.Empty;
                string itemName = string.Empty;
                int AuditorIDWeight = 0, AuditorIDPrices = 0;
                DateTime dtWeightAuditDate = DateTime.Now;
                DateTime dtPricesAuditDate = DateTime.Now;
                int sampleSize = 0;

                if (this.dgvItemDetails.SelectedRows[0].Cells["CustomerDivisionID"].Value != null)
                {
                    divisionID = Convert.ToInt32(this.dgvItemDetails.SelectedRows[0].Cells["CustomerDivisionID"].Value);
                    divisionName = Convert.ToString(this.dgvItemDetails.SelectedRows[0].Cells["CustomerDivisionName"].Value);
                }

                if (this.dgvItemDetails.SelectedRows[0].Cells["LinenItemCategoryID"].Value != null)
                {
                    categoryID = Convert.ToInt32(this.dgvItemDetails.SelectedRows[0].Cells["LinenItemCategoryID"].Value);
                    categoryName = Convert.ToString(this.dgvItemDetails.SelectedRows[0].Cells["LinenItemCategoryName"].Value);
                }

                if (this.dgvItemDetails.SelectedRows[0].Cells["LinenItemID"].Value != null)
                {
                    itemId = Convert.ToInt32(this.dgvItemDetails.SelectedRows[0].Cells["LinenItemID"].Value);
                    itemName = Convert.ToString(this.dgvItemDetails.SelectedRows[0].Cells["LinenItemName"].Value);
                }

                bool billingMethod = false;

                if (this.dgvItemDetails.SelectedRows[0].Cells["BillMethod"].Value != null)
                {
                    if (VC.ToString(this.dgvItemDetails.SelectedRows[0].Cells["BillMethod"].Value) ==
                        VC.ToString(BillingMethodEnum.Weight))
                    {
                        billingMethod = true;
                    }
                    else
                    {
                        billingMethod = false;
                    }
                }
                else
                {
                    billingMethod = true;
                }

                double unitCost = 0.00;
                if ((this.dgvItemDetails.SelectedRows[0].Cells["UnitCostInDollar"].Value !=
                    DBNull.Value) && (this.dgvItemDetails.SelectedRows[0].Cells["UnitCostInDollar"].Value != null))
                {
                    unitCost = Convert.ToDouble(this.dgvItemDetails.SelectedRows[0].Cells["UnitCostInDollar"].Value);
                }

                int noOfItems = 0;
                if ((this.dgvItemDetails.SelectedRows[0].Cells["NoOfItems"].Value !=
                    DBNull.Value) && (this.dgvItemDetails.SelectedRows[0].Cells["NoOfItems"].Value != null))
                {
                    noOfItems = Convert.ToInt32(this.dgvItemDetails.SelectedRows[0].Cells["NoOfItems"].Value);
                }

                decimal costPerPound = 0;
                if ((this.dgvItemDetails.SelectedRows[0].Cells["CostPerPoundInDollar"].Value != DBNull.Value) &&
                    (this.dgvItemDetails.SelectedRows[0].Cells["CostPerPoundInDollar"].Value != null))
                {
                    costPerPound = Convert.ToDecimal(this.dgvItemDetails.SelectedRows[0].Cells["CostPerPoundInDollar"].Value);
                }

                decimal aveCleanPcWt = 0;
                if ((this.dgvItemDetails.SelectedRows[0].Cells["AvgCleanPcWeight"].Value !=
                    DBNull.Value) && (this.dgvItemDetails.SelectedRows[0].Cells["AvgCleanPcWeight"].Value != null))
                {
                    aveCleanPcWt = Convert.ToDecimal(this.dgvItemDetails.SelectedRows[0].Cells["AvgCleanPcWeight"].Value);
                }

                if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemDetails.SelectedRows[0].Cells["AuditorWeight"].Value)))
                {
                    AuditorIDWeight = Convert.ToInt32(this.dgvItemDetails.SelectedRows[0].Cells["AuditorWeight"].Value);
                }
                else
                {
                    AuditorIDWeight = TenderCareInformationSystemForm.UserID;
                }

                if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemDetails.SelectedRows[0].Cells["AuditorPrices"].Value)))
                {
                    AuditorIDPrices = Convert.ToInt32(this.dgvItemDetails.SelectedRows[0].Cells["AuditorPrices"].Value);
                }

                if (!string.IsNullOrEmpty(VC.ToString(this.dgvItemDetails.SelectedRows[0].Cells["WeightAuditDate"].Value)))
                {
                    dtWeightAuditDate = Convert.ToDateTime(this.dgvItemDetails.SelectedRows[0].Cells["WeightAuditDate"].Value);
                }
                else
                {
                    dtWeightAuditDate = VC.ToDateTime(Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy")));
                }

                if (!string.IsNullOrEmpty(VC.ToString(this.dgvItemDetails.SelectedRows[0].Cells["PricesAuditDate"].Value)))
                {
                    dtPricesAuditDate = Convert.ToDateTime(this.dgvItemDetails.SelectedRows[0].Cells["PricesAuditDate"].Value);
                }
                else
                {
                    dtPricesAuditDate = VC.ToDateTime(Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy")));
                        //VC.ToDateTime(Convert.ToDateTime("1/1/2011"));
                }

                if (this.dgvItemDetails.SelectedRows[0].Cells["SampleSize"].Value != null)
                {
                    sampleSize = Convert.ToInt32(this.dgvItemDetails.SelectedRows[0].Cells["SampleSize"].Value);
                }

                //Added by Ravi K on 05th Feb 2014 to identify the to be tracked or non tracked Number.
                bool isTrackedItem = false;

                if (!((string.IsNullOrEmpty(VC.ToString(this.dgvItemDetails.SelectedRows[0].Cells["IsTrackedItem"].Value)) ||
                    (this.dgvItemDetails.SelectedRows[0].Cells["IsTrackedItem"].Value == null))))
                {
                    if (VC.ToInt32(this.dgvItemDetails.SelectedRows[0].Cells["IsTrackedItem"].Value) == 1)
                    {
                        isTrackedItem = true;
                    }
                    else
                    {
                        isTrackedItem = false;
                    }
                }
                else
                {
                    isTrackedItem = false;
                }
                CustomerLaundryItemsExpectedEditForm objUpdateLaundryItemsExpectedDetailsForm =
                        new CustomerLaundryItemsExpectedEditForm(OperationEnum.Edit, categoryID
                            , categoryName, itemId, itemName, divisionID, divisionName);
                objUpdateLaundryItemsExpectedDetailsForm.FillControls(billingMethod, unitCost, noOfItems, costPerPound
                    , aveCleanPcWt, id, AuditorIDWeight, AuditorIDPrices, dtWeightAuditDate, dtPricesAuditDate
                    , sampleSize, isTrackedItem);
                objUpdateLaundryItemsExpectedDetailsForm.ShowDialog();

                drResult = objUpdateLaundryItemsExpectedDetailsForm.DrResult;

                if (drResult == DialogResult.OK)
                {
                    if (objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected != null)
                    {
                        if (objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.BillingMethod == 0)
                        {
                            this.dgvItemDetails.Rows[selectedIndex].Cells["BillMethod"].Value = VC.ToString(BillingMethodEnum.Weight);
                        }
                        else
                        {
                            this.dgvItemDetails.Rows[selectedIndex].Cells["BillMethod"].Value = VC.ToString(BillingMethodEnum.Count);
                        }

                        this.dgvItemDetails.Rows[selectedIndex].Cells["UnitCostInDollar"].Value =
                            objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.UnitCostInDollar;
                        this.dgvItemDetails.Rows[selectedIndex].Cells["NoOfItems"].Value =
                            objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.NoOfItems;
                        this.dgvItemDetails.Rows[selectedIndex].Cells["CostPerPoundInDollar"].Value =
                            objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.CostPerPoundInDollar;
                        this.dgvItemDetails.Rows[selectedIndex].Cells["AvgCleanPcWeight"].Value =
                            Convert.ToDecimal(
                            string.Format("{0:N4}", objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.AvgCleanPcWeight));
                        this.dgvItemDetails.Rows[selectedIndex].Cells["AuditorWeight"].Value =
                            objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.AuditorWeight;
                        this.dgvItemDetails.Rows[selectedIndex].Cells["AuditorPrices"].Value =
                            objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.AuditorPrices;
                        this.dgvItemDetails.Rows[selectedIndex].Cells["WeightAuditorName"].Value =
                            BL.User.GetName(objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.AuditorWeight);
                        this.dgvItemDetails.Rows[selectedIndex].Cells["PriceAuditorName"].Value =
                            BL.User.GetName(objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.AuditorPrices);

                        DateTime wtAuditedDate = Convert.ToDateTime(objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.WeightAuditDate);
                        DateTime pcAuditedDate = Convert.ToDateTime(objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.PricesAuditDate);

                        string wAuditedDate = wtAuditedDate.ToString("yyyy/MM/dd");
                        string pAuditedDate = pcAuditedDate.ToString("yyyy/MM/dd");

                        this.dgvItemDetails.Rows[selectedIndex].Cells["WeightAuditDate"].Value = wAuditedDate;
                        this.dgvItemDetails.Rows[selectedIndex].Cells["PricesAuditDate"].Value = pAuditedDate;
                        this.dgvItemDetails.Rows[selectedIndex].Cells["SampleSize"].Value =
                            objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.SampleSize;
                        //Added parameter for Tracked Item by Ravi K on 06th Feb 2014
                        if (objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.IsTrackedItem == 0)
                        {
                            this.dgvItemDetails.Rows[selectedIndex].Cells["IsTrackedItem"].Value = false;
                        }
                        else
                        {
                            this.dgvItemDetails.Rows[selectedIndex].Cells["IsTrackedItem"].Value = true;
                        }

                        DataRow[] drow = this.dtNewLinenItems.Select("LinenItemID = '" + itemId + "'");

                        if (drow.Length > 0)
                        {
                            drow[0]["BillingMethod"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.BillingMethod;

                            if (objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.BillingMethod == 0)
                            {
                                drow[0]["BillMethod"] = VC.ToString(BillingMethodEnum.Weight);
                            }
                            else
                            {
                                drow[0]["BillMethod"] = VC.ToString(BillingMethodEnum.Count);
                            }

                            drow[0]["UnitCostInDollar"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.UnitCostInDollar;
                            drow[0]["NoOfItems"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.NoOfItems;
                            drow[0]["CostPerPoundInDollar"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.CostPerPoundInDollar;
                            drow[0]["AvgCleanPcWeight"] = 
                                string.Format("{0:N4}", objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.AvgCleanPcWeight);
                            drow[0]["AuditorWeight"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.AuditorWeight;
                            drow[0]["AuditorPrices"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.AuditorPrices;
                            drow[0]["WeightAuditDate"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.WeightAuditDate;
                            drow[0]["PricesAuditDate"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.PricesAuditDate;
                            drow[0]["SampleSize"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.SampleSize;
                            //Added Parameter to Identify the item whether it is a Tracked Item or non tracked item by ravi k on 06th Feb 2014.
                            drow[0]["IsTrackedItem"] = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpected.IsTrackedItem;

                            drow[0].AcceptChanges();
                        }

                        this.trakChangesFlag = objUpdateLaundryItemsExpectedDetailsForm.TrakChangesFlag;
                        // Track changes in item data
                        if (this.trakChangesFlag)
                        {
                            objLinenItemUpdateHistoryInsert = new Entities.LinenItemUpdateHistory();

                            objLinenItemUpdateHistoryInsert = objUpdateLaundryItemsExpectedDetailsForm.LinenItemsExpectedHistory;
                        }
                    }
                }

                SetItemDetailsGrid();
            }
        }

        /// <summary>
        /// Funtion to clear filters.
        /// </summary>
        private void ClearFilters()
        {
            txtCustomerDivisionLookup.Text = string.Empty;
            cboBillingMethod.SelectedIndex = 0;
            FillLinenItemsExpectedGrid(false);
        }

        /// <summary>
        /// Function sets data from grid view row into the controls below
        /// Created By  : Suvarna S.    Date :  17-Mar-2011
        /// Modified By :               Date :
        /// </summary>
        private void OnDgvDivisionsSelectionChanged(int index)
        {
            cboDivision.Text = VC.ToString(dgvDivisions.Rows[index].Cells["DivisionName"].Value);
            txtBulkCost.Text = VC.ToString(dgvDivisions.Rows[index].Cells["BulkCost"].Value);
            txtDivisionEmail1.Text = VC.ToString(dgvDivisions.Rows[index].Cells["EmailID1"].Value);
            txtDivisionEmail2.Text = VC.ToString(dgvDivisions.Rows[index].Cells["EmailID2"].Value);
            txtDivisionEmail3.Text = VC.ToString(dgvDivisions.Rows[index].Cells["EmailID3"].Value);
        }

        /// <summary>
        /// Function filters Linen Items expected grid on criteria change
        /// Created By  : Suvarna S.    Date :  19-Mar-2011
        /// Modified By :               Date :
        /// </summary>
        private void OnCustomerDivisionLookupKeypress()
        {
            this.FillLinenItemsExpectedGrid(false);
        }

        /// <summary>
        /// Function opens new form to add email ids for cust div
        /// Created By  : Suvarna S.    Date : 05-January-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OpenAddEmail()
        {
            int divisionID = Convert.ToInt32(this.dgvDivisions.SelectedRows[0].Cells["CustomerDivisionID"].Value);
            
            CustomerEmailIDForm objCustomerEmailIDsForm = new CustomerEmailIDForm();
            objCustomerEmailIDsForm.CustomerID = this.id;
            objCustomerEmailIDsForm.CustomerDivisionID = divisionID;
            objCustomerEmailIDsForm.CustomerName = lblCustomerName.Text;
            objCustomerEmailIDsForm.CustomerDivisionName = Convert.ToString(this.dgvDivisions.SelectedRows[0].Cells["DivisionName"].Value);
            objCustomerEmailIDsForm.ShowDialog();
            objCustomerEmailIDsForm.Dispose();
        }

        /// <summary>
        /// Function opens new form to add different bill to customer information
        /// Created By  : Suvarna S.    Date : 27-January-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OpenCustomerBillToDifferentForm()
        {
            int divisionID = Convert.ToInt32(this.dgvDivisions.SelectedRows[0].Cells["CustomerDivisionID"].Value);
            CustomerBillToDifferentForm objCustomerBillToDifferentForm = new CustomerBillToDifferentForm();
            objCustomerBillToDifferentForm.CustomerID = this.id;
            objCustomerBillToDifferentForm.CustomerDivisionID = divisionID;
            objCustomerBillToDifferentForm.ShowDialog();
            objCustomerBillToDifferentForm.Dispose();

            this.UpdateDiffBillToColumn();
        }

        /// <summary>
        /// Created by: Ravi K      Date:22nd Oct 2013
        /// Remarks: to fill the grid on the basis of the filter selected while
        ///          filling the items to the grid.
        /// </summary>
        private void FillItemsDetailsGrid()
        {
            string str = BL.Options.GetOptionValue(VC.ToString(OptionsEnum.UserwiseTabOnCustomer),
                TenderCareInformationSystemForm.UserID);

            if (this.operation != OperationEnum.Create)
            {
                if (this.callFrom == 1)
                {
                    tabCustomerInfo.SelectTab(0);

                    this.dgvItemDetails.Rows.Add();

                    DataGridViewRow dgvRow = this.dgvItemDetails.Rows[this.dgvItemDetails.Rows.Count - 1];

                    dgvRow.Cells["ID"].Value = 0;
                    dgvRow.Cells["CustomerID"].Value = this.id;
                    dgvRow.Cells["CustomerName"].Value = this.lblCustomerName.Text.Trim();
                    dgvRow.Cells["LinenItemID"].Value = this.itemID;
                    dgvRow.Cells["LinenItemName"].Value = this.itemName;
                    dgvRow.Cells["CustomerDivisionID"].Value = this.divisionID;
                    dgvRow.Cells["CustomerDivisionName"].Value = this.divisionName;
                    dgvRow.Cells["LinenItemCategoryID"].Value = this.categoryID;
                    dgvRow.Cells["LinenItemCategoryName"].Value = this.categoryName;
                    dgvRow.Cells["BillingMethod"].Value = 0;
                    dgvRow.Cells["BillMethod"].Value = VC.ToString(BillingMethodEnum.Weight);
                    dgvRow.Cells["UnitCostInDollar"].Value = "0.0000";
                    dgvRow.Cells["NoOfItems"].Value = 0;
                    dgvRow.Cells["AvgCleanPcWeight"].Value = Convert.ToDecimal(0);
                    decimal bulkCost = BL.Customer.GetBulkCost(id, Convert.ToInt32(this.divisionID));
                    dgvRow.Cells["CostPerPoundInDollar"].Value = string.Format("{0:F4}", bulkCost);
                    dgvRow.Cells["IsDeleted"].Value = 0;
                    dgvRow.Cells["Created"].Value = "";
                    dgvRow.Cells["Modified"].Value = "";
                    dgvRow.Cells["AuditorWeight"].Value = "";
                    dgvRow.Cells["WeightAuditorName"].Value = "";
                    dgvRow.Cells["AuditorPrices"].Value = "";
                    dgvRow.Cells["PriceAuditorName"].Value = "";
                    dgvRow.Cells["WeightAuditDate"].Value = "";
                    dgvRow.Cells["PricesAuditDate"].Value = "";
                    dgvRow.Cells["SampleSize"].Value = 0;

                    this.dgvItemDetails.Rows[this.dgvItemDetails.Rows.Count - 1].Cells["LinenItemName"].Selected = true;

                    DataRow drow = this.dtNewLinenItems.NewRow();

                    drow["CustomerID"] = this.id;
                    drow["CustomerName"] = this.lblCustomerName.Text.Trim();
                    drow["LinenItemID"] = this.itemID;
                    drow["LinenItemName"] = this.itemName;
                    drow["CustomerDivisionID"] = this.divisionID;
                    drow["CustomerDivisionName"] = this.divisionName;
                    drow["LinenItemCategoryID"] = this.categoryID;
                    drow["LinenItemCategoryName"] = this.categoryName;
                    drow["BillingMethod"] = 0;
                    drow["BillMethod"] = VC.ToString(BillingMethodEnum.Weight);
                    drow["UnitCostInDollar"] = "0.0000";
                    drow["NoOfItems"] = 0;
                    drow["AvgCleanPcWeight"] = Convert.ToDecimal(0);
                    drow["CostPerPoundInDollar"] = string.Format("{0:F4}", bulkCost);
                    drow["IsDeleted"] = 0;
                    drow["SampleSize"] = 0;

                    this.dtNewLinenItems.Rows.Add(drow);
                }
                else
                {
                    foreach (TabPage page in tabCustomerInfo.TabPages)
                    {
                        if (page.Name.ToString().Trim() == str.Trim())
                        {
                            tabCustomerInfo.SelectTab(str);

                            switch (str)
                            {
                                case "tabContractedItems":
                                    this.txtCustomerDivisionLookup.Select();
                                    break;

                                case "tabDeliverTo":
                                    this.txtDeliverToName.Select();
                                    break;

                                case "tabDivisions":
                                    this.dgvDivisions.Select();
                                    break;

                                case "tabInvoicing":
                                    this.btnUpdateInvoiceInformation.Select();
                                    break;

                                case "tabNotesAndStatus":
                                    this.rdoSoiledLinenToArriveSortedYes.Select();
                                    break;

                                //case "tabPickupDeliveryDetails":
                                //    this.btnAdd.Select();
                                //    break;

                                case "tabReferenceDocuments":
                                    this.btnSelectFile.Select();
                                    break;

                                case "tabReports":

                                    break;

                                default:
                                    break;
                            }
                        }
                    }
                }
            }
            else
            {
                tabCustomerInfo.SelectTab(1);
                this.txtCustomerDivisionLookup.Select();
            }
        }
        #endregion Button Click Functions

        #region Ref Doc Functions

        /// <summary>
        /// Function opens file open dialog box and gets the file name
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectFileClick()
        {
            dialog.Filter = "All files (*.*)|*.*";

            if (string.IsNullOrEmpty(this.preservedInitialDirectory))
            {
                dialog.InitialDirectory = "c:\\";
            }
            else
            {
                dialog.InitialDirectory = this.preservedInitialDirectory;
            }
            dialog.Title = "Select a pdf file";
            dialog.FilterIndex = 2;
            dialog.RestoreDirectory = true;

            Stream myStream = null;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if ((myStream = dialog.OpenFile()) != null)
                    {
                        using (myStream)
                        {
                            this.txtSelectFile.Text = dialog.FileName;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk. Original error: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Function opens selected file in appropriate option
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOpenFileClick()
        {
            DataRow dtRow = dtFileList.Rows[lstFileList.SelectedIndex];
            string fileName = VC.ToString(dtRow["FilePath"]);
            System.Diagnostics.Process.Start(fileName);
            System.IO.FileInfo file = new FileInfo(fileName);
            this.preservedInitialDirectory = VC.ToString(file.Directory);
        }

        /// <summary>
        /// Function adds selected file into datatable and binds datatable to list box
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnAddFileToListClick()
        {
            if (dtFileList == null)
            {
                dtFileList = new DataTable();
                dtFileList.Columns.Add("ID");
                dtFileList.Columns.Add("CustomerID");
                dtFileList.Columns.Add("DisplayName");
                dtFileList.Columns.Add("FilePath");

                DataRow dtRow = dtFileList.NewRow();
                dtRow["CustomerID"] = id;
                dtRow["DisplayName"] = txtDisplayName.Text.Trim();
                dtRow["FilePath"] = txtSelectFile.Text.Trim();

                dtFileList.Rows.Add(dtRow);

                SetRefDocList(dtFileList);
            }
            else
            {
                DataRow dtRow = dtFileList.NewRow();
                dtRow["CustomerID"] = Id;
                dtRow["DisplayName"] = txtDisplayName.Text.Trim();
                dtRow["FilePath"] = txtSelectFile.Text.Trim();

                dtFileList.Rows.Add(dtRow);

                SetRefDocList(dtFileList);
            }

            this.lstFileList.SelectedIndex = this.lstFileList.Items.Count - 1;
        }

        /// <summary>
        /// Function does list settings for ref doc list
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :  
        /// Mod Reason  :   
        /// </summary>
        private void SetRefDocList(DataTable dtFiles)
        {
            this.lstFileList.DataSource = dtFiles;
            this.lstFileList.DisplayMember = "DisplayName";
            this.lstFileList.ValueMember = "ID";

            if (this.lstFileList.Items.Count > 0)
            {
                this.lstFileList.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Function sets values into textboxes on file name list selected index changes
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFileListSelectedIndexChanged()
        {
            if (this.lstFileList.SelectedIndex >= 0)
            {
                DataRow dtRow = this.dtFileList.Rows[this.lstFileList.SelectedIndex];
                this.txtSelectFile.Text = VC.ToString(dtRow["FilePath"]);
                this.txtDisplayName.Text = VC.ToString(dtRow["DisplayName"]);
            }
        }

        /// <summary>
        /// Function removes row from datatable and also from listbox
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnRemoveFileClick()
        {
            DataRow dtRow = this.dtFileList.Rows[this.lstFileList.SelectedIndex];
            dtFileList.Rows.Remove(dtRow);
        }

        #endregion Ref Doc Functions

        #region Form Events

        private void ManageCustomersAMDForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();

                if ((this.operation == OperationEnum.Edit) || (this.operation == OperationEnum.View))
                {
                    cboPreferredCartColor1_SelectionChangeCommitted(sender, e);
                    cboPreferredCartColor2_SelectionChangeCommitted(sender, e);
                    cboPreferredCartColor3_SelectionChangeCommitted(sender, e);
                    cboPreferredCartColor4_SelectionChangeCommitted(sender, e);
                    cboPreferredCartColor5_SelectionChangeCommitted(sender, e);
                    cboEmailISReports_SelectionChangeCommitted(sender, e);
                }

                this.InsertEventlog("ManageCustomersAMDForm_Load");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                OnAddClick();

                this.InsertEventlog("btnAdd_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                OnEditClick();

                this.InsertEventlog("btnEdit_Click");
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
                    //Added by Ravi K on 07th Feb 2014 to open the 
                    //Tracked Items Editor to add the tracked item barcode value
                    //for the item which is enabled to be the tracked item.
                    this.OpenTrackedItemsEditor();
                    Close();
                }
                else
                {
                    drResult = DialogResult.Cancel;
                }
                string customerName = this.txtDeliverToName.Text;
                string customerCode = this.txtCustomerAbbreviation.Text;
                //this.CreateCustomerWiseFolders(customerName, customerCode);
                this.InsertEventlog("btnOK_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CreateCustomerWiseFolders(string customerName, string customerCode)
        {
            try
            {
                string filePath = string.Empty;
                //filePath ="D:\\TCIS Major\\Customers\\"+ customerName;
                string basePath = "D:\\TCIS Major\\" + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString();
                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                this.CreateIfMissing(basePath + "\\" + MonthYear);
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName);
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Customer Service Issues");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Deliveries");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Pick-ups");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Reports \\"+"Cart Tracking");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports" + "\\" + "Cart Tracking");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - All Cost Centers");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - Rooms");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - F&B");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - Spa");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Cart Tracking (CTR)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Clean Shipping (DM)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Customer Service Issues");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Misc");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Soil Receiving (PU)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Soil Clean Correlation (SCC)");
            }
            catch (Exception ex)
            {                
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnUpdateInvoiceInformation_Click(object sender, EventArgs e)
        {
            try
            {
                OnUpdateInvoiceInformationClick();

                this.InsertEventlog("btnUpdateInvoiceInformation_Click");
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
                Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                //if (dgvPickupAndDeliveryList.Rows.Count > 0)
                //{
                //    int rowIndex = dgvPickupAndDeliveryList.SelectedRows[0].Index;
                //    dgvPickupAndDeliveryList.Rows.RemoveAt(rowIndex);
                //}

                //this.InsertEventlog("btnDelete_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnAddLinenItemsExpected_Click(object sender, EventArgs e)
        {
            try
            {
                OnAddLinenItemsExpectedClick();
                this.InsertEventlog("btnAddLinenItemsExpected_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEditLinenItemsExpected_Click(object sender, EventArgs e)
        {
            try
            {
                OnEditLinenItemsExpectedClick();
                this.InsertEventlog("btnEditLinenItemsExpected_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDeleteLinenItemsExpected_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvItemDetails.SelectedRows.Count > 0)
                {
                    int selectedIndex = this.dgvItemDetails.SelectedRows[0].Index;
                    int linenItemID = Convert.ToInt32(this.dgvItemDetails.Rows[selectedIndex].Cells["LinenItemID"].Value);

                    DataRow[] drow = this.dtNewLinenItems.Select("LinenItemID = '" + linenItemID + "'");

                    if (drow != null)
                    {
                        this.dgvItemDetails.Rows.RemoveAt(selectedIndex);
                        this.dtNewLinenItems.Rows.Remove(drow[0]);

                        if (selectedIndex != 0)
                        {
                            this.dgvItemDetails.Rows[selectedIndex - 1].Selected = true;
                        }
                    }
                }

                this.InsertEventlog("btnDeleteLinenItemsExpected_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDeliverToName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtDeliverToName, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtAddressLine1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtAddressLine1, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCity_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtCity, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtZipCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtZipCode, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtBillToName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtBillToName, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtAddLine1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtAddLine1, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCity1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtCity1, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtZipCode1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtZipCode1, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtAttentionTo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtAttentionTo, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CustomerCreateEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        ClearFilters();
                        break;

                    case Keys.Escape:
                        if (
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup)).IsDropDownPopulated == false)
                            )
                        {
                            this.Close();
                        }
                        break;

                    case Keys.Down:
                        downFlag = true;
                        break;

                    case Keys.Enter:
                        enterFlag = true;
                        if (handleFlag)
                        {
                            FillLinenItemsExpectedGrid(false);
                        }
                        break;

                    case Keys.Tab:
                        this.IsTabPressed = true;
                        break;

                    default:
                        break;
                }

                this.InsertEventlog("CustomerCreateEditForm_KeyDown");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboStatus, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rdoSoiledLinenToArriveSortedYes_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtSortingChargesPerHour, string.Empty);

                if (rdoSoiledLinenToArriveSortedYes.Checked)
                {
                    txtSortingChargesPerHour.Enabled = true;
                    starSortingCharges.Visible = true;
                }
                else
                {
                    txtSortingChargesPerHour.Enabled = false;
                    txtSortingChargesPerHour.Text = "0.00";
                    starSortingCharges.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtSortingChargesPerHour_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtSortingChargesPerHour, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtMaxWeightPerCart_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtMaxWeightPerCart, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvDivisions_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvDivisions.SelectedRows.Count > 0)
                {
                    selectedIndexDivisions = dgvDivisions.SelectedRows[0].Index;
                    OnDgvDivisionsSelectionChanged(selectedIndexDivisions);

                    if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0] != null)
                    {
                        if (Convert.ToBoolean(dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value) != false)
                        {
                            txtDivisionEmail1.Enabled = true;
                            txtDivisionEmail2.Enabled = true;
                            txtDivisionEmail3.Enabled = true;
                            txtBulkCost.Enabled = true;
                        }
                        else
                        {
                            txtDivisionEmail1.Enabled = false;
                            txtDivisionEmail2.Enabled = false;
                            txtDivisionEmail3.Enabled = false;
                            txtBulkCost.Enabled = false;
                        }
                    }

                    this.InsertEventlog("dgvDivisions_SelectionChanged");
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtBulkCost_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value != null)
                {
                    if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value.ToString() == "True")
                    {
                        errorProvider.SetError(txtBulkCost, string.Empty);
                        dgvDivisions.Rows[selectedIndexDivisions].Cells["BulkCost"].Value = txtBulkCost.Text;
                    }
                }

                this.InsertEventlog("txtBulkCost_TextChanged");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtDivisionEmail_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value != null)
                {
                    if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value.ToString() == "True")
                    {
                        errorProvider.SetError(txtDivisionEmail1, string.Empty);
                        dgvDivisions.Rows[selectedIndexDivisions].Cells["EmailID1"].Value = txtDivisionEmail1.Text;
                    }
                }

                this.InsertEventlog("txtDivisionEmail_TextChanged");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    this.dgvItemDetails.Focus();
                    txtCustomerDivisionLookup.Text = VC.ToString(e.Row[1]);
                    this.divisionID = VC.ToInt32(e.ID);
                    enterFlag = false;
                    downFlag = false;
                    txtCustomerDivisionLookup.Focus();
                }

                this.enterFlag = true;
                OnCustomerDivisionLookupKeypress();
                this.enterFlag = false;
                this.divisionID = VC.ToInt32(e.ID);

                this.InsertEventlog("txtCustomerDivisionLookup_LookupRecordSelected");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboBillingMethod_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                enterFlag = true;
                OnCustomerDivisionLookupKeypress();

                InsertEventlog("cboBillingMethod_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                this.enterFlag = true;
                OnCustomerDivisionLookupKeypress();
                this.enterFlag = false;

                this.InsertEventlog("txtCustomerDivisionLookup_KeyPress");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvItemDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (handleFlag)
                {
                    handleFlag = false;
                    btnEditLinenItemsExpected.Focus();
                }

                this.InsertEventlog("this.dgvItemDetails_KeyPress");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvItemDetails_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    handleFlag = true;
                }

                this.InsertEventlog("this.dgvItemDetails_KeyDown");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboStatus_Leave(object sender, EventArgs e)
        {
            try
            {
                //this.tabCustomerInfo.SelectedTab = tabPickupDeliveryDetails;
                //cboNumberOfPickupDeliveries.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            try
            {
                //this.tabCustomerInfo.SelectedTab = tabDivisions;                
                //this.dgvDivisions.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnUpdateInvoiceInformation_Leave(object sender, EventArgs e)
        {
            try
            {
                //this.tabCustomerInfo.SelectedTab = tabNotesAndStatus;               
                //rdoSoiledLinenToArriveSortedYes.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dgvPickupAndDeliveryList_Leave(object sender, EventArgs e)
        {
            try
            {
                //if (this.IsTabPressed)
                //{
                //    this.tabCustomerInfo.SelectedTab = tabDivisions;
                //    dgvDivisions.Focus();
                //}
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtDivisionEmail_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtDivisionEmail1.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtDivisionEmail1.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtDivisionEmail1.Focus();
                    }
                }

                this.InsertEventlog("txtDivisionEmail_Leave");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dgvDivisions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 8)
                    {
                        if (this.operation != OperationEnum.Create)
                        {
                            if (!Convert.ToBoolean(dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value))
                            {
                                MessageBox.Show("Please enable division");
                            }
                            else
                            {
                                this.OpenAddEmail();

                                this.UpdateEmailCount();
                            }
                        }
                    }

                    if (e.ColumnIndex == 10)
                    {
                        if (this.operation != OperationEnum.Create)
                        {
                            if (!Convert.ToBoolean(dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value))
                            {
                                MessageBox.Show("Please enable division");
                            }
                            else
                            {
                                this.OpenCustomerBillToDifferentForm();
                            }
                        }
                    }
                }

                if (dgvDivisions.CurrentCell is System.Windows.Forms.DataGridViewCheckBoxCell)
                {
                    DataGridViewCheckBoxCell chkBox = (DataGridViewCheckBoxCell)dgvDivisions.CurrentCell;
                    DataGridViewDataErrorContexts context = DataGridViewDataErrorContexts.Commit;
                    dgvDivisions.CommitEdit(context);
                    if (Convert.ToBoolean(dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value))
                    {
                        var val = chkBox.Selected;
                        if (dgvDivisions.CurrentCell.Value != null)
                        {
                            if (dgvDivisions.CurrentCell.Value.ToString() != "true")
                            {
                                txtDivisionEmail1.Enabled = false;
                                txtDivisionEmail2.Enabled = false;
                                txtDivisionEmail3.Enabled = false;
                                txtBulkCost.Enabled = false;
                            }
                        }
                    }
                    else
                    {
                        txtDivisionEmail1.Enabled = true;
                        txtDivisionEmail2.Enabled = true;
                        txtDivisionEmail3.Enabled = true;
                        txtBulkCost.Enabled = true;
                    }
                }

                this.InsertEventlog("dgvDivisions_CellClick");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dgvItemDetails_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    btnEditLinenItemsExpected.PerformClick();
                }

                this.InsertEventlog("this.dgvItemDetails_CellMouseDoubleClick");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectFileClick();

                this.InsertEventlog("btnSelectFile_Click");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOpenFileClick();

                this.InsertEventlog("btnOpenFile_Click");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnAddFileToList_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnAddFileToListClick();

                this.InsertEventlog("btnAddFileToList_Click");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void lstFileList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.OnFileListSelectedIndexChanged();

                this.InsertEventlog("lstFileList_SelectedIndexChanged");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnRemoveFile_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnRemoveFileClick();

                this.InsertEventlog("btnRemoveFile_Click");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboState, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboState1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboState1, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDivisionEmail2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value != null)
                {
                    if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value.ToString() == "True")
                    {
                        errorProvider.SetError(txtDivisionEmail2, string.Empty);
                        dgvDivisions.Rows[selectedIndexDivisions].Cells["EmailID2"].Value = txtDivisionEmail2.Text;
                    }
                }

                this.InsertEventlog("txtDivisionEmail2_TextChanged");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtDivisionEmail3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value != null)
                {
                    if (dgvDivisions.Rows[selectedIndexDivisions].Cells[0].Value.ToString() == "True")
                    {
                        errorProvider.SetError(txtDivisionEmail3, string.Empty);
                        dgvDivisions.Rows[selectedIndexDivisions].Cells["EmailID3"].Value = txtDivisionEmail3.Text;
                    }
                }

                this.InsertEventlog("txtDivisionEmail3_TextChanged");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtDivisionEmail3_Leave(object sender, EventArgs e)
        {
            try
            {
                //this.tabCustomerInfo.SelectedTab = tabInvoicing;
                //btnUpdateInvoiceInformation.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void tabPickupDeliveryDetails_Leave(object sender, EventArgs e)
        {
            try
            {
                btnSelectFile.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void SetBackColorEmpty(CustomControls.CustomComboBox cboColor, CustomControls.CustomTextbox txtColor)
        {
            cboColor.BackColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
            txtColor.BackColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
            cboColor.ForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                  Classes.Common.ToHexColor("255,255,255")));
            txtColor.ForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                  Classes.Common.ToHexColor("255,255,255")));
        }

        /// <summary>
        /// Modified By: Ravi       Date:14th Mar 2013
        /// Remarks: Added Switch statement to specify Back color for EmailISReport Status
        /// </summary>
        /// <param name="cboColor"></param>
        /// <param name="txtColor"></param>
        /// <param name="colorName"></param>
        private void SetBackAndForeColorForColorDropdowns(CustomControls.CustomComboBox cboColor
            , CustomControls.CustomTextbox txtColor, string colorName)
        {
            txtColor.Text = colorName;

            switch (colorName)
            {
                case "Disable":
                    txtColor.BackColor = Color.Red;
                    txtColor.ForeColor = Color.White;
                    break;

                case "Enable":
                    txtColor.BackColor = Color.Green;
                    txtColor.ForeColor = Color.White;
                    break;
                default:

                    DataTable dtColor = (DataTable)cboColor.DataSource;

                    int id = Convert.ToInt32(cboColor.SelectedValue);
                    DataRow[] dtRow = dtColor.Select("Id = '" + id + "'");

                    if ((dtRow != null) && (dtRow.Length > 0))
                    {
                        if (!string.IsNullOrEmpty(VC.ToString(dtRow[0]["ColorVisual"])))
                        {
                            txtColor.BackColor = System.Drawing.ColorTranslator.FromHtml(
                                   Classes.Common.ToHexColor(VC.ToString(dtRow[0]["ColorVisual"])));

                            System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                              Classes.Common.ToHexColor(VC.ToString(dtRow[0]["ColorVisual"]))));

                            Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);
                            txtColor.ForeColor = foreColor;
                        }
                        else
                        {
                            this.SetBackColorEmpty(cboColor, txtColor);
                        }
                    }
                    else
                    {
                        this.SetBackColorEmpty(cboColor, txtColor);
                    }
                    break;
            }
        }

        private void cboPreferredCartColor1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.SetBackAndForeColorForColorDropdowns(this.cboPreferredCartColor1
                    , this.txtPreferredCartColor1, this.cboPreferredCartColor1.Text);

                this.InsertEventlog("cboPreferredCartColor1_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor2_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.SetBackAndForeColorForColorDropdowns(this.cboPreferredCartColor2
                    , this.txtPreferredCartColor2, this.cboPreferredCartColor2.Text);

                this.InsertEventlog("cboPreferredCartColor2_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor3_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.SetBackAndForeColorForColorDropdowns(this.cboPreferredCartColor3
                    , this.txtPreferredCartColor3, this.cboPreferredCartColor3.Text);

                this.InsertEventlog("cboPreferredCartColor3_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor4_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.SetBackAndForeColorForColorDropdowns(this.cboPreferredCartColor4
                    , this.txtPreferredCartColor4, this.cboPreferredCartColor4.Text);

                this.InsertEventlog("cboPreferredCartColor4_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor5_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.SetBackAndForeColorForColorDropdowns(this.cboPreferredCartColor5
                    , this.txtPreferredCartColor5, this.cboPreferredCartColor5.Text);

                this.InsertEventlog("cboPreferredCartColor5_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor1_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor2_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor3_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor4_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboPreferredCartColor5_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtContactFour_Leave(object sender, EventArgs e)
        {
            try
            {
                //this.tabCustomerInfo.SelectedTab = tabDivisions;
                //this.dgvDivisions.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnAddEmailIDs_Click(object sender, EventArgs e)
        {
            try
            {
                CustomerEmailIDForm objCustomerEmailIDsForm = new CustomerEmailIDForm();
                objCustomerEmailIDsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnApplyAncillaryCharges_Click(object sender, EventArgs e)
        {
            try
            {
                AncillaryChargesCustomerwiseForm objAncillaryChargesCustomerwiseForm =
                    new AncillaryChargesCustomerwiseForm(this.id);
                objAncillaryChargesCustomerwiseForm.ShowDialog();
                objAncillaryChargesCustomerwiseForm.Dispose();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboEmailISReports_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.SetBackAndForeColorForColorDropdowns(this.cboEmailISReports
                    , this.txtEmailISReports, this.cboEmailISReports.Text);

                this.InsertEventlog("cboEmailISReports_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }        

        private void cboCustomerItemsDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCustomerItemsDivision.Text.Trim() !=
                    "<" + VC.ToString(Enums.SelectAllEnum.All) + ">")
                {
                    this.divisionID = VC.ToInt32(this.cboDivision.SelectedValue);
                    this.divisionName = this.cboCustomerItemsDivision.Text.Trim();
                    this.OnCustomerDivisionLookupKeypress();
                }
                else
                {
                    this.divisionID = 0;
                    this.divisionName = string.Empty;
                    this.OnCustomerDivisionLookupKeypress();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        #endregion Form Events

        private void txtlinenItemCategoryNameLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    this.dgvItemDetails.Focus();
                    txtlinenItemCategoryNameLookup.Text = VC.ToString(e.Row[1]);
                    this.divisionID = VC.ToInt32(e.ID);
                    enterFlag = false;
                    downFlag = false;
                    txtlinenItemCategoryNameLookup.Focus();
                }

                this.enterFlag = true;
                OnCustomerDivisionLookupKeypress();
                this.enterFlag = false;
                this.divisionID = VC.ToInt32(e.ID);

                this.InsertEventlog("txtlinenItemCategoryNameLookup_LookupRecordSelected");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtMaxWeightPerCart_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (Convert.ToInt32(txtMaxWeightPerCart.Text) > 1300)
            //{
            //    txtMaxWeightPerCart.Text = "1300";
            //    Classes.Common.ConfirmMessageOK("You cannot entered weight > 1300");
            //}
        }

        private void txtMaxWeightPerCart_KeyUp(object sender, KeyEventArgs e)
        {
            txtMaxWeightPerCart.Text = txtMaxWeightPerCart.Text.Replace(",", "");

            if (txtMaxWeightPerCart.Text != string.Empty)
            {
                if (Convert.ToInt32(txtMaxWeightPerCart.Text) > 1300)
                {
                    Classes.Common.ConfirmMessageOK("You cannot entered weight > 1300");
                    txtMaxWeightPerCart.Text = VC.ToString("1,300");
                }
                else
                {
                    txtMaxWeightPerCart.Text = String.Format("{0:#,0}", Convert.ToDouble(txtMaxWeightPerCart.Text));
                }
            }
        }

        /// <summary>
        /// Function checks for duplicate Abbreviation
        /// </summary>
        /// <returns></returns>
        private bool CheckDuplicateAbbreviation(int cusId)
        {
            List<Customer> objCustomer = new List<Customer>();
            objCustomer = BL.Customer.CustomerSelect();

            Entities.Customer Customer = objCustomer.Find(
                         delegate(Entities.Customer c)
                         {
                             return c.Abbreviation == txtCustomerAbbreviation.Text.Trim() && c.ID != cusId;

                         }
                         );

            if (Customer != null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private void CreateIfMissing(string path)
        {
            System.IO.Directory.CreateDirectory(path);
        }

        private void customButton1_Click(object sender, EventArgs e)
        {
            //this.DeleteStaleReports();

            List<Customer> objCustomer = new List<Customer>();

            objCustomer = BL.Customer.CustomerListSelect(1);

            // Get Datatable
            DataTable dtCustomer = Classes.Common.ListToDataTable(objCustomer);
            foreach (DataRow dtRow in dtCustomer.Rows)
            {
                string customerName = dtRow["DeliverToName"].ToString();
                string customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dtRow["ID"].ToString()));
                this.CreateCustomerWiseFolders(customerName, customerCode);
            }
        }

        private void CustomerCreateEditForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void CustomerCreateEditForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void dgvDivisions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtRoomsQty_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void txtRoomsQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                // Check if the entered key is a digit or a control key (like Backspace)
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true; // Suppress the key press if it's not a digit or control key
                }

                // Optional: Log the event for debugging
                this.InsertEventlog("txtRoomsQty_KeyPress");
            }
            catch (Exception ex)
            {
                // Handle and log exceptions
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvItemDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        

        //internal static string GetTheLastDayOfStaleReports()
        //{

        //    string InitialCatalog = "Initial Catalog=" + ConfigurationManager.AppSettings["InitialCatalog"];
        //    string DataSource = "Data Source=" + ConfigurationManager.AppSettings["DataSource"];
        //    string UserID = "User ID=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["UserID"]));
        //    string Password = "Password=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["Password"]));

        //    string ClientConnectionString = DataSource + ";" + InitialCatalog + ";" + UserID + ";" + Password;

        //    SqlConnection con = new SqlConnection(ClientConnectionString);
        //    using (SqlCommand cmd = new SqlCommand("vwRptIncomingSoilSelect", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
        //        cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

        //        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
        //        {
        //            sda.Fill(dt);
        //        }

        //        return dt;
        //    }
        //}
    }
}