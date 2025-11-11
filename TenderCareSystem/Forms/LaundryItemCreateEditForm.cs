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
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// LaundryItemsCreateEditDeleteForm.cs - File name : This class file is the code behind file 
    /// for LaundryItemsCreatedEditDeleteForm, 
    /// which is used to view, create, edit and delete linen item
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/04/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class LaundryItemCreateEditForm : BaseForm
    {
        #region Private variables
                
        private int id;
        private string itemName;        
        private OperationEnum operation;
        private DialogResult drResult;
        private LinenItem linenItem;
        private List<LinenItem> objLinenItem;
        private int customerID;
        private int divisionID;
        private int categoryID;
        private string menuName;
        private Byte LinenItemStatus;

        private int initialOwner = 0;
        private int initialPercentVarianceTest = 0;
        private int initialCustomerID = 0;
        private int initialDivisionID = 0;
        private int initialCategoryID = 0;
        private string initialItemName = string.Empty;
        private string initialAbbreviation = string.Empty;
        private decimal initialUnitCost = 0;
        private DateTime initialCreateDate;
        private string initialNotes = string.Empty;
        private int initialDepartment = 0;
        private int initialStatus = 0;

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

        public LinenItem LinenItem
        {
            set
            {
                linenItem = value;
            }
            get
            {
                return linenItem;
            }
        }

        #endregion Public properties

        #region Constructors

        public LaundryItemCreateEditForm()
        {
            InitializeComponent();
        }

        public LaundryItemCreateEditForm(string mnName, OperationEnum Mode, int custID, int divID, int catID)
        {
            InitializeComponent();            
            operation = Mode;
            customerID = custID;
            divisionID = divID;
            categoryID = catID;
            menuName = mnName;
        }

        /// <summary>
        /// Added By: Ravi K        Date: 13/02/2013
        /// Comments: Created a new constructor for passing the Value of 
        ///           LinenItemStatus as this will be require in Edit and 
        ///           Delete of Inactive Items only.
        /// </summary>
        /// <param name="mnName"></param>
        /// <param name="Mode"></param>
        /// <param name="custID"></param>
        /// <param name="divID"></param>
        /// <param name="catID"></param>
        /// <param name="linenItemStatus"></param>
        public LaundryItemCreateEditForm(string mnName, OperationEnum Mode, int custID, int divID, int catID, Byte linenItemStatus)
        {
            InitializeComponent();
            operation = Mode;
            customerID = custID;
            divisionID = divID;
            categoryID = catID;
            LinenItemStatus = linenItemStatus;
            menuName = mnName;
        }
        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function disables group boxes in view mode
        /// </summary>
        public void DisableInViewMode()
        {
            grpItemDetails.Enabled = false;
            btnOK.Enabled = false;
            btnCancel.Text = "Close";
        }

        /// <summary>
        /// Function validates form for input.
        /// Modified By : Suvarna S.    Date : 16-Feb-2012
        /// Modified Res: Added validation for status
        /// Modified By : Ravi K.       Date : 02nd-Jul-2012
        /// Modified Res: Added validation for Abbrevation
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (this.cboStatus.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboStatus, "Please select Status");
                this.cboStatus.Select();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtItem.Text.Trim()))
            {
                errorProvider.SetError(txtItem, "Please enter Item");
                txtItem.Focus();
                validateFlag = false;
            }

            if (cboItemCategory.SelectedIndex == -1 || cboItemCategory.SelectedIndex == 0)
            {
                errorProvider.SetError(cboItemCategory, "Please select Linen Item Category");
                cboItemCategory.Focus();
                validateFlag = false;
            }

            if (cboCustomerDivision.SelectedIndex == 0)
            {
                errorProvider.SetError(cboCustomerDivision, "Please select customer division");
                cboCustomerDivision.Focus();
                validateFlag = false;
            }    

            if ((rdoCustomer.Checked) && (cboCustomer.SelectedIndex == 0))
            {
                errorProvider.SetError(cboCustomer, "Please select Customer");
                cboCustomer.Select();
                validateFlag = false;
            }                    

            if (validateFlag)
            {
                if ((!string.IsNullOrEmpty(txtItem.Text.Trim())) && (objLinenItem != null))
                {
                    Entities.LinenItem LinenItem;

                    if (rdoCustomer.Checked)
                    {
                        LinenItem = objLinenItem.Find(
                                delegate(Entities.LinenItem c)
                                {
                                    return ((c.Name == txtItem.Text.Trim())
                                        && (c.CustomerDivisionID == VC.ToInt32(cboCustomerDivision.SelectedValue))
                                        && (c.CustomerID == VC.ToInt32(cboCustomer.SelectedValue))
                                        && (c.LinenItemCategoryID == VC.ToInt32(cboItemCategory.SelectedValue)));
                                }
                                );
                    }
                    else
                    {
                        LinenItem = objLinenItem.Find(
                                delegate(Entities.LinenItem c)
                                {
                                    return ((c.Name == txtItem.Text.Trim())
                                        && (c.CustomerDivisionID == VC.ToInt32(cboCustomerDivision.SelectedValue))                                        
                                        && (c.LinenItemCategoryID == VC.ToInt32(cboItemCategory.SelectedValue)));
                                }
                                );
                    }

                    if (LinenItem != null)
                    {
                        if (LinenItem.Name == txtItem.Text.Trim())
                        {
                            if (itemName == txtItem.Text.Trim())
                            {
                                if (operation != OperationEnum.Edit)
                                {
                                    Classes.Common.ShowMessage("Linen Item already exists");
                                    txtItem.Focus();
                                    validateFlag = false;
                                }
                            }
                            else
                            {
                                Classes.Common.ShowMessage("Linen Item already exists");
                                txtItem.Focus();
                                validateFlag = false;
                            }
                        }
                    }
                }
            }

            //Added by Ravi K on 2nd Jul 2013 to validate the abbrevation field as it is mandatory
            if (string.IsNullOrEmpty(txtAbbreviation.Text.Trim()))
            {
                errorProvider.SetError(txtAbbreviation, "Please Enter Item Code");
                txtAbbreviation.Focus();
                validateFlag = false;
            }

            return validateFlag;
        }

        /// <summary>
        /// Function to set values to linenItem entity object.
        /// Modified By : Suvarna S.    Date : 16-Feb-2012
        /// Modified Res: Added value for status before saving into database
        /// Modified By: Ravi k         Date: 05th Mar 2013
        /// Remarks: Added a Radio Button and included it in the Radiobutton list for accepting the input.
        /// </summary>
        private void SetValues()
        {
            linenItem = new Entities.LinenItem();
            linenItem.CustomerDivisionID = VC.ToInt32(cboCustomerDivision.SelectedValue);
            linenItem.LinenItemCategoryID = Convert.ToInt32(cboItemCategory.SelectedValue);
            linenItem.Name = txtItem.Text.Trim();
            linenItem.Abbreviation = txtAbbreviation.Text.Trim();

            if (rdoCustomer.Checked)
            {
                linenItem.Owner = 0;
            }
            else
            {
                linenItem.Owner = 1;
            }

            linenItem.CustomerID = VC.ToInt32(cboCustomer.SelectedValue);
            linenItem.UnitCostInDollar = VC.ToDecimal(txtUnitCost.Text);
            linenItem.CreatedDate = this.dtpCreated.Value;
            linenItem.ModifiedDate = this.dtpModified.Value;
            linenItem.UpdatedDate = this.dtpAudited.Value;
            linenItem.Notes = this.txtNotes.Text.Trim();

            if (rdoFlatwork.Checked)
            {
                linenItem.Department = 0;
            }
            else if (rdoFullDry.Checked)
            {
                linenItem.Department = 1;
            }
            else if (rdoDryClean.Checked)
            {
                linenItem.Department = 2;
            }
            else
            {
                linenItem.Department = 3;
            }

            linenItem.Status = Convert.ToByte(cboStatus.SelectedValue);

            // Added by Vijay Parmar: To convert radio button to checkbox for consider item as key item
            if (this.chkKeyItem.Checked)
            {
                linenItem.PercentVarianceTest = true;
            }
            else
            {
                linenItem.PercentVarianceTest = false;
            }

            // Commnted by Vijay Parmar: To convert radio button to checkbox for consider item as key item
            //if (this.rdoEnable.Checked)
            //{
            //    linenItem.PercentVarianceTest = true;
            //}
            //else
            //{
            //    linenItem.PercentVarianceTest = false;
            //}
        }

        /// <summary>
        /// Function inserts record into linen item history table.
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void LinenItemHistoryTableInsert()
        {
            if (this.operation == OperationEnum.Create)
            {
                string notes = linenItem.Notes;

                if (string.IsNullOrEmpty(notes))
                {
                    notes = "User Created";
                }
                //Added parameter for identifying an item to be Tracked Item or not by Ravi K on 06th Feb 2014.
                
                ConnectionString objCon = new ConnectionString();
                ObjectResult<LinenItemUpdateHistoryInsert_Result> objResult =
                    objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(this.id
                    , linenItem.Name, linenItem.Abbreviation, linenItem.LinenItemCategoryID
                    , linenItem.CustomerDivisionID, linenItem.CustomerID, notes
                    , 0, 0, 0, 0, 0, 0, 0, DateTime.Now, null
                    , TenderCareInformationSystemForm.UserID, linenItem.Status
                    , linenItem.PercentVarianceTest,0);
            }
            else
            {
                string notes = linenItem.Notes;

                if (string.IsNullOrEmpty(notes))
                {
                    notes = "User Updated";
                }

                List<Entities.LinenItemsExpected> objLinenItemsExpected =
                    new List<Entities.LinenItemsExpected>();
                objLinenItemsExpected = BL.LinenItemsExpected.LinenItemsExpectedSelectSingle(
                    this.customerID, this.id);

                decimal avgCleanPCW = 0;
                int auditorWt = 0;
                int sampleSize = 0;
                int billingMethod = 0;
                int auditorPrice = 0;
                decimal costPerPound = 0;
                int trackedItem = 0;

                if ((objLinenItemsExpected != null) && (objLinenItemsExpected.Count > 0))
                {
                    avgCleanPCW = objLinenItemsExpected[0].AvgCleanPcWeight;
                    auditorWt = objLinenItemsExpected[0].AuditorWeight;
                    sampleSize = objLinenItemsExpected[0].SampleSize; 
                    billingMethod = objLinenItemsExpected[0].BillingMethod;
                    auditorPrice = objLinenItemsExpected[0].AuditorPrices;
                    costPerPound = objLinenItemsExpected[0].CostPerPoundInDollar;
                    //Added parameter for identifying an item to be Tracked Item or not by Ravi K on 06th Feb 2014.
                    trackedItem = Convert.ToInt32(objLinenItemsExpected[0].IsTrackedItem);
                }

                //Added parameter for identifying an item to be Tracked Item or not by Ravi K on 06th Feb 2014.
                ConnectionString objCon = new ConnectionString();
                ObjectResult<LinenItemUpdateHistoryInsert_Result> objResult =
                    objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(this.id
                    , linenItem.Name, linenItem.Abbreviation, linenItem.LinenItemCategoryID
                    , linenItem.CustomerDivisionID, linenItem.CustomerID, notes
                    , avgCleanPCW, auditorWt, sampleSize, billingMethod, auditorPrice
                    , costPerPound, linenItem.UnitCostInDollar, null
                    , DateTime.Now
                    , TenderCareInformationSystemForm.UserID
                    , linenItem.Status, linenItem.PercentVarianceTest,trackedItem);
            }
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// Modified By : Suvarna S.    Date : 16-Feb-2012
        /// Modified Res: Added value for status
        /// </summary>
        private bool LinenItemInsert()
        {
            SetValues();

            // Insert into linen item table.
            ConnectionString objCon = new ConnectionString();
            ObjectResult<LinenItemInsert_Result> objResult = objCon.objTenderCareSystemContainer.LinenItemInsert(
                linenItem.LinenItemCategoryID, linenItem.Name, linenItem.Abbreviation, linenItem.CustomerDivisionID, linenItem.Owner
                , linenItem.CustomerID, linenItem.UnitCostInDollar
                , linenItem.CreatedDate, linenItem.UpdatedDate
                , linenItem.ModifiedDate, linenItem.Notes
                , linenItem.Department, linenItem.Status, linenItem.PercentVarianceTest);
            linenItem.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
            Id = linenItem.ID;

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.LaundryItem, VC.ToString(linenItem.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            // Check whether initial scan is performed.
            // If yest then Insert into linen item history table.
            // Else do not
            string isScannedValue = BL.SystemSettings.SystemSettingsSelectValue(
                VC.ToString(Enums.SystemSettingsEnum.InitialScanPerformed), false);

            if ((!string.IsNullOrEmpty(isScannedValue)) && (Convert.ToInt32(isScannedValue) == 1))
            {
                this.LinenItemHistoryTableInsert();
            }

            return true;
        }

        /// <summary>
        /// Function checks if the values are changed.
        /// If changed then returns true
        /// else returns false
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By : Ravi K        Date : 05th Mar 2013
        /// Mod Reason  : Added the additional dept for the radio button list to accomodate 
        ///               the Dept. "Non Contracted Items"
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckValueDifference()
        {
            bool isDiffrent = false;

            if (!isDiffrent)
            {
                int currentOwner = 0;

                if (this.rdoCustomer.Checked)
                {
                    currentOwner = 0;
                }
                else
                {
                    currentOwner = 1;
                }

                if (this.initialOwner != currentOwner)
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                int currentPercentVarianceTest = 0;

                // Added by Vijay Parmar: To convert radio button to checkbox for consider item as key item

                if (this.chkKeyItem.Checked)
                {
                    currentPercentVarianceTest = 1;
                }
                else
                {
                    currentPercentVarianceTest = 0;
                }

                // Commented by Vijay Parmar: To convert radio button to checkbox for consider item as key item

                //if (this.rdoEnable.Checked)
                //{
                //    currentPercentVarianceTest = 1;
                //}
                //else
                //{
                //    currentPercentVarianceTest = 0;
                //}

                if (this.initialPercentVarianceTest != currentPercentVarianceTest)
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialCustomerID != Convert.ToInt32(this.cboCustomer.SelectedValue))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialDivisionID != Convert.ToInt32(this.cboCustomerDivision.SelectedValue))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialCategoryID != Convert.ToInt32(this.cboItemCategory.SelectedValue))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialItemName != this.txtItem.Text.Trim())
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialAbbreviation != this.txtAbbreviation.Text.Trim())
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialUnitCost != Convert.ToDecimal(this.txtUnitCost.Text.Trim()))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialCreateDate != Convert.ToDateTime(this.dtpCreated.Value))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialNotes != Convert.ToString(this.txtNotes.Text.Trim()))
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                int currentDepartment = 0;

                if (this.rdoFlatwork.Checked)
                {
                    currentDepartment = 0;
                }
                else if (this.rdoFullDry.Checked)
                {
                    currentDepartment = 1;
                }
                else if (rdoDryClean.Checked)
                {
                    currentDepartment = 2;
                }
                else
                {
                    currentDepartment = 3;
                }

                if (this.initialDepartment != currentDepartment)
                {
                    isDiffrent = true;
                }
            }

            if (!isDiffrent)
            {
                if (this.initialStatus != Convert.ToInt32(this.cboStatus.SelectedValue))
                {
                    isDiffrent = true;
                }
            }

            return isDiffrent;
        }

        /// <summary>
        /// Function updates data to database through form EDM
        /// Modified By : Suvarna S.    Date : 16-Feb-2012
        /// Modified Res: Added value for status
        /// </summary>
        private bool LinenItemUpdate()
        {
            SetValues();

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.LinenItemUpdate(id,
                linenItem.LinenItemCategoryID, linenItem.Name, linenItem.Abbreviation
                , linenItem.CustomerDivisionID, linenItem.Owner
                , linenItem.CustomerID, linenItem.UnitCostInDollar
                , linenItem.CreatedDate, linenItem.UpdatedDate
                , linenItem.ModifiedDate, linenItem.Notes
                , linenItem.Department, linenItem.Status, linenItem.PercentVarianceTest);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.LaundryItem, VC.ToString(id), "");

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
                    this.LinenItemHistoryTableInsert();
                }
            }

            return true;
        }

        /// <summary>
        /// Function sets Isdelete flag to true into database through form EDM
        /// </summary>
        public bool LinenItemDelete()
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.LinenItemDelete(id);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.LaundryItem, VC.ToString(id), "");

            return true;
        }
        
        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// Modified By : Suvarna S.    Date : 16-Feb-2012
        /// Modified Res: Filled status combo box when form loads and set its value.
        /// Modified By : Ravi K.    Date : 05th Mar 2013
        /// Remarks: Added the additional dept. for displaying and accepting user input
        /// </summary>
        private void FillControls(Byte LinenItemStatus)
        {
            objLinenItem = new List<LinenItem>();
            objLinenItem = BL.LinenItem.LinenItemSelect();

            BL.Customer.FillCustomerCombobox(cboCustomer, true, SelectAllEnum.Select);
            BL.CustomerDivision.FillDivisionCombobox(cboCustomerDivision, true, SelectAllEnum.Select);
            BL.LinenItemCategory.FillCategoryCombobox(cboItemCategory, true, SelectAllEnum.Select, divisionID);
            BL.Common.FillStatusComobBox(cboStatus, true, SelectAllEnum.Select, 1);

            if (id > 0)
            {
                Entities.LinenItem LinenItem = objLinenItem.Find(
                    delegate(Entities.LinenItem c)
                    {
                        return c.ID == id;
                    }
                    );

                if (LinenItem != null)
                {
                    cboCustomerDivision.SelectedValue = LinenItem.CustomerDivisionID;
                    BL.LinenItemCategory.FillCategoryCombobox(cboItemCategory, true, SelectAllEnum.Select, LinenItem.CustomerDivisionID);
                    cboItemCategory.SelectedValue = LinenItem.LinenItemCategoryID;

                    if (LinenItem.Owner == 0)
                    {
                        rdoCustomer.Checked = true;
                    }
                    else
                    {
                        rdoTenderCare.Checked = true;
                    }

                    // Added by Vijay Parmar: To convert radio button to checkbox for consider item as key item

                    if (LinenItem.PercentVarianceTest)
                    {
                        chkKeyItem.Checked = true;
                    }
                    else
                    {
                        chkKeyItem.Checked = false;
                    }
                    // Commented by Vijay Parmar: To convert radio button to checkbox for consider item as key item
                    //if (LinenItem.PercentVarianceTest)
                    //{
                    //    rdoEnable.Checked = true;
                    //}
                    //else
                    //{
                    //    rdoDisabled.Checked = true;
                    //}

                    //if (LinenItem.CustomerID != null)
                    {
                        cboCustomer.SelectedValue = LinenItem.CustomerID;
                    }

                    txtItem.Text = LinenItem.Name;
                    txtAbbreviation.Text = LinenItem.Abbreviation;
                    itemName = LinenItem.Name;
                    txtUnitCost.Text = VC.ToString(LinenItem.UnitCostInDollar);
                    txtAbbreviation.Text = LinenItem.Abbreviation;

                    if ((LinenItem.CreatedDate != null) && (LinenItem.CreatedDate != DateTime.MinValue))
                    {
                        this.dtpCreated.Value = Convert.ToDateTime(LinenItem.CreatedDate);
                    }

                    if ((LinenItem.ModifiedDate != null) && (LinenItem.ModifiedDate != DateTime.MinValue))
                    {
                        this.dtpModified.Value = Convert.ToDateTime(LinenItem.ModifiedDate);
                    }
                    else
                    {
                        this.dtpModified.Value = DateTime.Today;
                    }

                    if ((LinenItem.UpdatedDate != null) && (LinenItem.UpdatedDate != DateTime.MinValue))
                    {
                        this.dtpAudited.Value = Convert.ToDateTime(LinenItem.UpdatedDate);
                    }
                    else
                    {
                        this.dtpAudited.Value = DateTime.Today;
                    }

                    //this.dtpCreated.Value = Convert.ToDateTime(LinenItem.CreatedDate);
                    //this.dtpModified.Value = Convert.ToDateTime(LinenItem.ModifiedDate);
                    //this.dtpAudited.Value = Convert.ToDateTime(LinenItem.UpdatedDate);
                    this.txtNotes.Text = LinenItem.Notes;

                    if (LinenItem.Department == 0)
                    {
                        rdoFlatwork.Checked = true;
                    }
                    else if (LinenItem.Department == 1)
                    {
                        rdoFullDry.Checked = true;
                    }
                    else if (LinenItem.Department == 2)
                    {
                        rdoDryClean.Checked = true;
                    }
                    else
                    {
                        rdbNonContractedItems.Checked = true;
                    }

                    cboStatus.SelectedValue = Convert.ToInt32(LinenItem.Status);

                    this.lblLinenItemName.Text = LinenItem.Name;
                }
            }
            else
            {
                if(this.customerID != 0)
                {
                    this.cboCustomer.SelectedValue = this.customerID;
                    this.cboCustomer.Enabled = false;
                }

                if (this.divisionID != 0)
                {
                    this.cboCustomerDivision.SelectedValue = this.divisionID;
                    this.cboCustomerDivision.Enabled = false;
                }

                if (this.categoryID != 0)
                {
                    this.cboItemCategory.SelectedValue = this.categoryID;
                    this.cboItemCategory.Enabled = false;
                }
            }
        }

        /// <summary>
        /// Function fills category combobox and sets it's selected index as 0
        /// </summary>
        private void FillCategoryCombobox()
        {
            BL.LinenItemCategory.FillCategoryCombobox(cboItemCategory, true, SelectAllEnum.Select, VC.ToInt32(cboCustomerDivision.SelectedValue));            
        }        

        #endregion Functions

        #region Form Load and Button Click Functions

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
            bool flagInsert = false; 

            switch (operation)
            {
                case OperationEnum.Create:
                    if (ValidateForm())
                    {
                        flagInsert = LinenItemInsert();                        
                    }
                    else
                    {
                        flagInsert = false;
                    }
                    break;

                case OperationEnum.Edit:
                    if (ValidateForm())
                    {
                        flagInsert = LinenItemUpdate();
                    }
                    else
                    {
                        flagInsert = false;
                    }
                    break;

                case OperationEnum.Delete:
                    drResult = Classes.Common.ConfirmMessageYesNo(Properties.Resources.DeleteMessage);
                    if (drResult == DialogResult.Yes)
                    {
                        flagInsert = LinenItemDelete();
                    }
                    else
                    {
                        flagInsert = false;
                    }
                    break;

                default:                    
                    break;
            }
            return flagInsert;
        }

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill controls in view and edit mode
        ///Modified By: Ravi k.         Date: 05th Mar 2013
        ///Remarks: Added the dept. input value for the Non Contracted Items under Dept
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>   
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(menuName + "\\" + this.Text + " [" + operation + "]");

            if (this.operation != OperationEnum.Create)
            {
                this.dtpCreated.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
                this.dtpModified.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
                this.dtpAudited.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
            }

            FillControls(LinenItemStatus);

            if (this.operation == OperationEnum.Edit)
            {
                if(this.rdoCustomer.Checked)
                {
                    this.initialOwner = 0;
                }
                else
                {
                    this.initialOwner = 1;
                }

                // Added by Vijay Parmar: To convert radio button to checkbox for consider item as key item

                if (this.chkKeyItem.Checked)
                {
                    this.initialPercentVarianceTest = 1;
                }
                else
                {
                    this.initialPercentVarianceTest = 0;
                }
                // Commented by Vijay Parmar: To convert radio button to checkbox for consider item as key item
                //if (this.rdoEnable.Checked)
                //{
                //    this.initialPercentVarianceTest = 1;
                //}
                //else
                //{
                //    this.initialPercentVarianceTest = 0;
                //}

                this.initialCustomerID = Convert.ToInt32(this.cboCustomer.SelectedValue);
                this.initialDivisionID = Convert.ToInt32(this.cboCustomerDivision.SelectedValue);
                this.initialCategoryID = Convert.ToInt32(this.cboItemCategory.SelectedValue);
                this.initialItemName = this.txtItem.Text.Trim();
                this.initialAbbreviation = this.txtAbbreviation.Text.Trim();
                this.initialUnitCost = Convert.ToDecimal(this.txtUnitCost.Text.Trim());
                this.initialCreateDate = this.dtpCreated.Value;
                this.initialNotes = this.txtNotes.Text.Trim();
                this.initialStatus = Convert.ToInt32(this.cboStatus.SelectedValue);

                if(this.rdoFlatwork.Checked)
                {
                    this.initialDepartment = 0;
                }
                else if (this.rdoFullDry.Checked)
                {
                    this.initialDepartment = 1;
                }
                else if (this.rdoDryClean.Checked)
                {
                    this.initialDepartment = 2;
                }
                else
                {
                    this.initialDepartment = 3;
                }
                //Added by Ravi K on 13th Sep 2013 to disable the ability 
                //of changing the customer and Division during Item editing.
                this.cboCustomer.Enabled = false;
                this.cboCustomerDivision.Enabled = false;

            }
        }        

        #endregion Form Load and Button Click Functions

        #region Form Events

        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtItem, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void LaundryItemCreateEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception)
            {
                // Exception is not displayed
                // Becouse its will display message for every key press.
            }
        }       

        private void cboItemCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboItemCategory, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCustomerDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboCustomerDivision, string.Empty);
                FillCategoryCombobox();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void rdoCustomer_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (!rdoCustomer.Checked)
                {
                    errorProvider.SetError(cboCustomer, string.Empty);
                    lblStar.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rdoTenderCare_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cboCustomer.SelectedIndex = 0;
                if (rdoTenderCare.Checked)
                {
                    cboCustomer.Enabled = false;
                }
                else
                {
                    cboCustomer.Enabled = true;
                    lblStar.Visible = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboCustomer, string.Empty);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }            
        }
       
        private void LaundryItemCreateEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();
                
                Cursor.Position = new Point(650, 520);

                //this.txtItem.Select();
                this.cboCustomer.Select();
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
                Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void txtAbbreviation_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Enter:
                        this.btnOK.Focus();
                        this.btnOK.PerformClick();
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboStatus, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events

        private void LaundryItemCreateEditForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void LaundryItemCreateEditForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }
    }
}