using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Entities;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using System.Text.RegularExpressions;

namespace TenderCareSystem.Forms
{
    public partial class TrackedItemsEditor : Form
    {
        /// <summary>
        /// This Class provides the functionality for Adding 
        /// New Tracked Items for each customer available in the
        /// Database and display and perform major operations 
        /// to allow the users to assign items to the selected
        /// customers for future processing and maintaining track of each items
        /// picked up from the customers.
        /// </summary>
        #region PrivateVariables

        private string menuName = string.Empty;
        private int custID;
        private int _divisionID = 0;
        private string divisionName = string.Empty;
        byte linenItemStatus = 0;
        private TrackingLinenItem trackingLinenItem;
        private OperationEnum operation;
        private bool isOutofService;
        StringBuilder filter;
        private DataTable dtTrackingLinenItemList;
        private string trackingItemID = string.Empty;
        private string _customerName;
        private int prevLinenType;
        private int prevLinenItem;
        //private DateTime prevServiceInDate;
        //private int prevStatus;

        #endregion PrivateVariables

        #region Properties
        public int CustID
        {
            set
            {
                this.custID = value;
            }
            get
            {
                return this.custID;
            }
        }

        public string TrackingItemID
        {
            set
            {
                this.trackingItemID = value;
            }
            get
            {
                return this.trackingItemID;
            }
        }

        public int divisionID
        {
            set
            {
                this._divisionID = value;
            }
            get
            {
                return this._divisionID;
            }
        }

        public string customerName
        {
            set
            {
                this._customerName = value;
            }
            get
            {
                return this._customerName;
            }
        }
        #endregion Properties

        #region Constructors
        public TrackedItemsEditor()
        {
            InitializeComponent();
        }

        public TrackedItemsEditor(string menuText, OperationEnum mode)
        {
            InitializeComponent();
            this.menuName = menuText;
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + Text);
            this.operation = mode;
        }

        #endregion Constructors

        #region ButtonEvents
        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectCustomerClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCustomerDivision_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.CustID != 0)
                {
                    this.OnSelectCustomerDivisionClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Dispose();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSaveClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void chkOutofService_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkOutofService.Checked)
            {
                this.isOutofService = true;
                this.txtOutofServiceDateHide.Visible = false;
                this.dtpOutofServiceDate.Enabled = true;
                this.dtpOutofServiceDate.Value = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy"));
            }
            else
            {
                this.isOutofService = false;
                this.dtpOutofServiceDate.Enabled = false;
                this.txtOutofServiceDateHide.Visible = true;
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.ClearControls();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion ButtonEvents

        #region Methods
        /// <summary>
        /// Function opens select form to select division
        /// Created By : Ravi K        Date : 18th Jul 2013
        /// </summary>
        private void OnSelectCustomerClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                    , this.menuName, 1);
            //written below if condition by Ravi K on 11th Mar 2014 to display the 
            //selected custoemr and division in Cart packer as default customer and division
            //in tracked items editor while addign the new tracked item thru scan activity form.
            if (this.CustID == 0)
            {
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.CustID = objSelectForm.ValueMember;
                    this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                    this.customerName = this.btnSelectCustomer.Text.Trim();
                    this.btnSelectCustomerDivision.Enabled = true;

                    this.btnSelectCustomerDivision.Select();

                    this.GetCustomerDivision();
                    //Commented by Ravi K on 30th Apr 2014 to make the dbview filled faster.
                    //this.FillGrid();
                }
            }
            //Added by Ravi K on 07th May 2014 to allow the user to change the customer selection.
            else if ((this.CustID != 0) && (this.menuName == "Production\\&Tracked Items Editor"))
            {
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.CustID = objSelectForm.ValueMember;
                    this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                    this.customerName = this.btnSelectCustomer.Text.Trim();
                    this.btnSelectCustomerDivision.Enabled = true;

                    this.btnSelectCustomerDivision.Select();
                    this.GetCustomerDivision();
                }
            }
            else
            {
                objSelectForm.ValueMember = this.CustID;
                this.btnSelectCustomer.Text = this.customerName;
                this.GetCustomerDivision();
            }

        }

        /// <summary>
        /// Function opens select form to select customer
        /// Created By  : Ravi K.       Date : 18-July-2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectCustomerDivisionClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.CustomerDivision
                , this.menuName, 2);
            objSelectForm.CustomerID = this.CustID;
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.divisionID = objSelectForm.ValueMember;
                this.divisionName = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                this.btnSelectCustomerDivision.Text = this.divisionName;
                this.FillGrid();
            }
        }

        /// <summary>
        /// Written By: Ravi K      Date: 19th July 2013
        /// Remarks: FillLinenCategory function fills the Linen Items
        ///          Category on the basis of the Selected Customer and
        ///          Selected Division.
        /// </summary>
        private void FillLinenCategory()
        {
            //if condition Added by Ravi K on 30th Apr 2014 to make the TI Editor Opened
            //faster.
            //if (this.CustID != 0)
            //{
            filter = new StringBuilder();

            List<LinenItemCategory> objLinenItemCategory = new List<LinenItemCategory>();
            objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelect();

            if ((objLinenItemCategory != null) && (objLinenItemCategory.Count > 0))
            {
                // Get Datatable and add one new column to it ie CustomerDivisionName
                DataTable dtLinenItemCategory = Classes.Common.ListToDataTable(objLinenItemCategory);

                dtLinenItemCategory.Columns.Add("CustomerDivision");

                foreach (DataRow dtRow in dtLinenItemCategory.Rows)
                {
                    dtRow["CustomerDivision"] =
                    BL.CustomerDivision.GetCustomerDivision(Convert.ToInt32(VC.ToString(dtRow["CustomerDivisionID"])));
                }

                // Before filter get TotalRowCount to display on the label
                int totalRowCount = dtLinenItemCategory.Rows.Count;

                DataView dvFilter = dtLinenItemCategory.DefaultView;

                //// Create filter string

                //Written By Ravi K on 29th Apr 2014 to filter the data of LIC as per the Selected Customer               
                if (this.btnSelectCustomerDivision.Text != "Select &Customer Division")
                {
                    filter.Append("CustomerDivision LIKE '%" +
                        this.btnSelectCustomerDivision.Text.Trim().Replace("'", "''").Replace("&&", "&") + "%'");
                }

                dvFilter.RowFilter = Convert.ToString(filter);
                dtLinenItemCategory = dvFilter.ToTable();

                if ((dtLinenItemCategory != null) && (dtLinenItemCategory.Rows.Count > 0))
                {
                    //written the below if conditon by Ravi K on 28th Jan as per the exeptions 
                    //identified during testing.
                    if (this.cmbLinenType.DataSource != null)
                    {
                        this.cmbLinenType.DataSource = null;
                    }
                    this.cmbLinenType.DataSource = dtLinenItemCategory;
                    this.cmbLinenType.DisplayMember = "Name";
                    this.cmbLinenType.ValueMember = "ID";
                    DataRow categoryRow = dtLinenItemCategory.NewRow();
                    categoryRow[0] = -1;
                    categoryRow[1] = "<select Linen Item Category>";
                    dtLinenItemCategory.Rows.InsertAt(categoryRow, 0);
                    this.cmbLinenType.SelectedIndex = 0;
                    //written by Ravi K to enable the linen category combo
                    //during cancellation of edit mode.
                    if (this.operation == OperationEnum.Edit)
                    {
                        this.cmbLinenType.Enabled = true;
                    }
                    else
                    {
                        this.cmbLinenType.Enabled = false;
                    }
                }
            }
            //}
            //else
            //{
            //    if (this.cmbLinenType.DataSource != null)
            //    {
            //        this.cmbLinenType.DataSource = null;
            //    }

            //    if (this.cmbLinenType.Text.Contains("<Select Linen Item Category>"))
            //    {
            //        this.cmbLinenType.Items.Clear();
            //    }
            //    cmbLinenType.Items.Add("<Select Linen Item Category>");
            //    cmbLinenType.SelectedIndex = 0;
            //    cmbLinenType.Enabled = false;
            //}
        }

        /// <summary>
        /// Function will get customer division when user selects customer
        /// Created By  : Ravi K.       Date : 19-Jul-2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetCustomerDivision()
        {
            List<CustomerwiseDivision> objCustomerDivision = new List<CustomerwiseDivision>();
            objCustomerDivision = BL.Customer.CustomerwiseDivisionSelectForSelected(
                this.CustID);

            if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            {
                DataTable dtCustDiv = Classes.Common.ListToDataTable(objCustomerDivision);
                dtCustDiv.Columns.Add("Division");

                foreach (DataRow dtRow in dtCustDiv.Rows)
                {
                    dtRow["Division"] = BL.CustomerDivision.GetCustomerDivision(
                        VC.ToInt32(dtRow["CustomerDivisionID"]));
                }

                if (dtCustDiv.Rows.Count > 1)
                {
                    DataView dvFilter = dtCustDiv.DefaultView;
                    dvFilter.RowFilter = "Division = 'F&B'";
                    dtCustDiv = dvFilter.ToTable();
                }

                if (dtCustDiv.Rows.Count == 1)
                {
                    this.divisionID = VC.ToInt32(dtCustDiv.Rows[0]["CustomerDivisionID"]);
                    this.btnSelectCustomerDivision.Text = VC.ToString(dtCustDiv.Rows[0]["Division"]).
                        ToString().Replace("&", "&&");
                    this.FillLinenCategory();
                    this.cmbLinenType.Enabled = true;
                    this.FillLinenItems();
                    this.cmbLinenItems.Enabled = true;
                    //Added by Ravi K on 30th Apr 2014 to Filter the grid on the basis of customer and div filter selection.
                    this.FillGrid();
                }
                else
                {
                    this.btnSelectCustomerDivision.Text = "Select &Customer Division";
                }

            }
        }

        /// <summary>
        /// Created by: Ravi K      Date:19th July 2013
        /// Remarks: this function enables the Timer  
        ///          to provide a blinking effect for the Customer Button
        /// Modified By: Ravi K     Date: 25th July 2013
        /// Remarks : As per the Requirement to Provide a blinking functionality for the 
        ///           Select Customer Button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ChangeSelectCustomerBackColor(object sender, EventArgs e)
        {
            if (this.CustID == 0)
            {
                timer1.Interval = 5000;
                timer1.Enabled = true;
                timer1.Start();

                if (this.btnSelectCustomer.BackColor != Color.DarkBlue)
                {
                    this.timer1.Stop();
                    this.btnSelectCustomer.BackColor = Color.DarkBlue;
                    this.btnSelectCustomer.ForeColor = Color.White;
                }
                else
                {
                    this.btnSelectCustomer.BackColor = DefaultBackColor;
                    this.btnSelectCustomer.ForeColor = DefaultForeColor;
                }
            }
            else
            {
                this.timer1.Stop();
                this.timer1.Enabled = false;
                this.btnSelectCustomer.BackColor = DefaultBackColor;
                this.btnSelectCustomer.ForeColor = DefaultForeColor;
                this.btnSelectCustomer.FlatStyle = FlatStyle.Standard;
            }
        }

        /// <summary>
        /// Written By: Ravi K      Date: 22nd July 2013
        /// Remarks: Loads the Form related information like Linen Item Category 
        ///          while loading the Form.
        /// </summary>
        private void OnFormLoad()
        {
            //Added by Ravi K on 28th Apr 2014 to show the Date in Service as Current DateTime.
            this.dtpServiceInDate.Value = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy HH:mm"));

            //written By Ravi K on 26th July 2013 to avoid the Display of the 
            //Out of Service Date during Formload.            
            //this.FillLinenCategory();
            //this.FillLinenItems();
            this.FillGrid();

            if ((this.operation == OperationEnum.Create) && (this.TrackingItemID != null))
            {
                this.txtItemBarcode.Text = this.TrackingItemID;

                if (this.custID != 0)
                {
                    this.btnSelectCustomer.PerformClick();
                }
            }
            //Written by Ravi K on 29th Apr 2014 to make the LIC and LI combos disabled when customer is not selected.
            else if (this.operation == 0)
            {
                this.cmbLinenType.Enabled = false;
                this.cmbLinenItems.Enabled = false;
            }

            this.cmbStatus.SelectedIndex = 0;
            this.txtItemBarcode.Focus();
            //written by Ravi K to enable the Edit button to avoid allowing the user to 
            //edit the tracking item details.
            this.btnEdit.Enabled = false;

            //Added by Ravi K on 30th Apr 2014 to avoid Sorting of columns until customer is selected.
            if (this.CustID == 0)
            {
                if (this.dgvItemEditor.Rows.Count > 0)
                {
                    foreach (DataGridViewColumn dgvColumn in dgvItemEditor.Columns)
                    {
                        dgvColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
                    }
                }
            }
        }

        /// <summary>
        /// Written By: Ravi K      Date: 22nd July 2013
        /// Remarks: FillLinenItems Function fills the LinenItems 
        ///          Whose Status is not Deleted.
        /// </summary>
        private void FillLinenItems()
        {
            //if (this.custID != 0)
            //{
            this.cmbLinenItems.DataSource = null;

            filter = new StringBuilder();
            // Get LinenItem data
            List<vwLinenItem> objLinenItem = new List<vwLinenItem>();
            objLinenItem = BL.LinenItem.vwLinenItemSelect(linenItemStatus);

            // Get Datatable
            DataTable dtLinenItem = Classes.Common.ListToDataTable(objLinenItem);

            // Before filter get TotalRowCount to display on the label
            int totalRowCount = dtLinenItem.Rows.Count;

            DataView dvFilter = dtLinenItem.DefaultView;

            // Create filter string
            if ((this.cmbLinenType.Enabled) && (VC.ToInt32(this.cmbLinenType.SelectedValue) != 0))
            {

                //added by Ravi K on 16th Apr 2014 as oer the exception identified 
                //when the last item in the grid row was selected for editing.
                if ((this.CustID != 0) && (this.divisionID != 0))
                {
                    filter.Append("CustomerID = (" + this.CustID + ") AND CustomerDivisionID = (" + this.divisionID + ")");
                }
                //added Validation by Ravi K on 4th Apr 2014 as there is chance of first level exception
                //in filtering the data as there is no data avbl. in the linen items combo.
                if ((this.cmbLinenType.DataSource != null) && (this.cmbLinenType.SelectedIndex > 0))
                {
                    filter.Append(" AND LinenItemCategoryID = (" + this.cmbLinenType.SelectedValue.ToString() + ")");
                }
                //added Validation by Ravi K on 1st Aug 2013 as there is chance of first level exception
                //in filtering the data as there is no data avbl. in the linen items combo.
                if ((this.cmbLinenItems.DataSource != null) && (this.cmbLinenItems.SelectedIndex > 0))
                {
                    filter.Append(" AND LinenItem LIKE '%" +
                        cmbLinenItems.SelectedValue.ToString().Trim().Replace("'", "''") + "%'");
                }
                //filter.Append(" AND Division LIKE '%" + btnSelectCustomerDivision.Text.
                //Trim().Replace("'", "''").Replace("&&", "&") + "%'");
                //filter.Append(" AND Customer LIKE '%" + btnSelectCustomer.Text.Trim().Replace("'", "''") + "%'");

            }

            //Added by Ravi K on 16th Apr 2014 to avoid the dtlinenitem to return zero rows 
            //when filter is empty.
            if (!String.IsNullOrEmpty(Convert.ToString(filter)))
            {
                dvFilter.RowFilter = Convert.ToString(filter);
                dtLinenItem = dvFilter.ToTable();
            }

            // Display label for DataGridView showing number of records in DataGridView            
            if ((dtLinenItem.Rows.Count > 0) && (dtLinenItem != null))
            {
                if (this.cmbLinenItems.DataSource != null)
                {
                    this.cmbLinenItems.DataSource = null;
                }
                //this.cmbLinenItems.Enabled = true;
                this.cmbLinenItems.DataSource = dtLinenItem;
                this.cmbLinenItems.DisplayMember = "LinenItem";
                this.cmbLinenItems.ValueMember = "ID";

                DataRow LinenItemRow = dtLinenItem.NewRow();
                LinenItemRow[0] = -1;
                LinenItemRow[4] = "<select Linen Item>";
                dtLinenItem.Rows.InsertAt(LinenItemRow, 0);
                this.cmbLinenItems.SelectedIndex = 0;
                this.cmbLinenItems.Enabled = true;
            }
            else
            {
                this.cmbLinenItems.DataSource = null;
                this.cmbLinenItems.Enabled = false;
            }
            //}
            //else
            //{
            //    if (this.cmbLinenItems.DataSource != null)
            //    {
            //        this.cmbLinenItems.DataSource = null;
            //    }

            //    if (this.cmbLinenItems.Text.Contains("<Select Linen Item>"))
            //    {
            //        this.cmbLinenItems.Items.Clear();
            //    }
            //    this.cmbLinenItems.Items.Add("<Select Linen Item>");
            //    this.cmbLinenItems.SelectedIndex = 0;
            //    this.cmbLinenItems.Enabled = false;
            //}
        }

        /// <summary>
        /// Written By: Ravi K      Date: 22nd July 2013
        /// Remarks: Validates the Form before Saving the 
        ///          Linen Items to the Tracking Linen Items
        ///          Table to Ensure that all the required 
        ///          Values are provided.
        /// </summary>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            errorProvider.Clear();

            if (string.IsNullOrEmpty(this.txtItemBarcode.Text.Trim()))
            {
                errorProvider.SetError(this.txtItemBarcode, "Please Scan BarCode Value");
                this.txtItemBarcode.Focus();
                validateFlag = false;
            }

            if (this.txtItemBarcode.Text.Length < 7)
            {
                errorProvider.SetError(this.txtItemBarcode, "Invalid Barcode Length!!!");
                Classes.Common.ConfirmMessageOK("Invalid Length!!!\nPlease Enter a Valid Barcode in the Format Tnnnnnnn");
                this.txtItemBarcode.Focus();
                validateFlag = false;
            }

            if ((cmbLinenType.Enabled) && (cmbLinenType.SelectedIndex == 0))
            {
                errorProvider.SetError(this.cmbLinenType, "Please Select Linen Item Category");
                this.cmbLinenType.Focus();
                validateFlag = false;
            }

            if ((this.cmbLinenItems.Enabled) && (this.cmbLinenItems.SelectedIndex == 0))
            {
                errorProvider.SetError(this.cmbLinenItems, "Please Select Linen Item");
                this.cmbLinenItems.Focus();
                validateFlag = false;
            }

            //written by Ravi K on 24th Apr 2014 to avoid the validation for existing 
            //tracking number as the trackign number details need to be updated.
            if (this.operation != OperationEnum.Edit)
            {
                //written by Ravi K on 28th Jan 2014 to validate the entered barcode exists
                //or not.
                if (this.IsTrackingLinenItemBarcodeExists())
                {
                    errorProvider.SetError(this.txtItemBarcode, "Scanned Item already Exists!!!\n Please Scan a new item");
                    Classes.Common.DuplicateRecordMessage();
                    this.txtItemBarcode.Clear();
                    this.txtItemBarcode.Focus();
                    validateFlag = false;
                }
            }

            //written by Ravi K on 29th Jan 2014 to validate the Linen Item being scanned exists
            //or not.
            //if (this.IsTrackingLinenItemExists())
            //{
            //    errorProvider.SetError(this.txtItemBarcode, "Scanned Item already Exists!!!\n Please Scan a new item");
            //    this.txtItemBarcode.Focus();
            //    validateFlag = false;
            //}

            return validateFlag;
        }

        /// <summary>
        /// Writen By: Ravi K       Date:22nd July 2013
        /// Remarks: This functinon allows the program
        ///          to save the details to the Database
        ///          on the basis of the operation type being performed.
        /// </summary>
        /// <returns></returns>
        private bool OnSave()
        {
            bool isSave = false;
            switch (operation)
            {
                case OperationEnum.Create:
                    isSave = TrackingLinenItemInsert();
                    break;
                case OperationEnum.Update:
                    isSave = TrackingLinenItemInsert();
                    break;
                default:
                    break;
            }
            return isSave;
        }

        /// <summary>
        /// Writen By: Ravi K       Date:22nd July 2013
        /// Remarks: This functinon allows the program
        ///          to save the values entered in the controls to be set to
        ///          Database fields.
        /// </summary>
        private bool TrackingLinenItemInsert()
        {
            this.SetValues();

            // Insert into linen item table.
            ConnectionString objCon = new ConnectionString();
            ObjectResult<TrackingLinenItemsInsertUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.TrackingLinenItemsInsertUpdate(
                trackingLinenItem.TrackingItemId, trackingLinenItem.LinenItemID,
                trackingLinenItem.LinenItemCategoryID, trackingLinenItem.ServiceInDate,
                trackingLinenItem.BarcodeValue, trackingLinenItem.CustomerDivisionID,
                trackingLinenItem.CustomerID, trackingLinenItem.IsDeleted,
                trackingLinenItem.Status, trackingLinenItem.CreatedDate, trackingLinenItem.UpdatedDate
                 , trackingLinenItem.ModifiedDate, trackingLinenItem.Locked,
                 trackingLinenItem.OutofServiceDate);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.TrackedItem, VC.ToString(trackingLinenItem.TrackingItemId), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return true;
        }

        /// <summary>
        /// written By: Ravi K      Date: 22nd July 2013
        /// Remarks: this function sets the values to be stored 
        ///          to the Database.
        /// </summary>
        private void SetValues()
        {
            trackingLinenItem = new Entities.TrackingLinenItem();
            trackingLinenItem.TrackingItemId = this.txtItemBarcode.Text;
            trackingLinenItem.CustomerID = this.CustID;
            trackingLinenItem.CustomerDivisionID = VC.ToInt32(this.divisionID);
            trackingLinenItem.LinenItemCategoryID = VC.ToInt32(cmbLinenType.SelectedValue);
            trackingLinenItem.BarcodeValue = this.txtItemBarcode.Text;
            trackingLinenItem.LinenItemID = VC.ToInt32(cmbLinenItems.SelectedValue);

            switch (operation)
            {
                case OperationEnum.Create:
                    trackingLinenItem.CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy H:mm"));
                    trackingLinenItem.ServiceInDate = Convert.ToDateTime(this.dtpServiceInDate.Value.ToString("MM/dd/yyyy H:mm"));
                    break;

                case OperationEnum.Update:
                    trackingLinenItem.ModifiedDate = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy H:mm"));
                    trackingLinenItem.UpdatedDate = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy H:mm"));
                    break;

                default:
                    break;
            }

            if (this.cmbStatus.SelectedItem.ToString() == "Active")
            {
                trackingLinenItem.Status = Convert.ToBoolean(0);
            }
            else
            {
                trackingLinenItem.Status = Convert.ToBoolean(1);
            }
            trackingLinenItem.IsDeleted = false;
            trackingLinenItem.Locked = false;

            if (this.isOutofService)
            {
                trackingLinenItem.OutofServiceDate = Convert.ToDateTime(this.dtpOutofServiceDate.Text);
            }
        }

        /// <summary>
        /// Written By : Ravi K     Date 24th July 2013
        /// Remarks: FillGrid function fills the list of 
        ///          of all the tracked items existed in the 
        ///          Database until the customer is selected and
        ///          once the customer is selected, it will display the 
        ///          linen items added against the selected customer.
        /// </summary>
        private void FillGrid()
        {
            List<Entities.TrackingLinenItemsSelectAllView> objTrackingLinenItemsSelectAll =
                new List<Entities.TrackingLinenItemsSelectAllView>();
            objTrackingLinenItemsSelectAll = BL.TrackedLinenItem.TrackingItemsSelectAll();
            dtTrackingLinenItemList = new DataTable();

            if ((objTrackingLinenItemsSelectAll != null) && (objTrackingLinenItemsSelectAll.Count > 0))
            {
                dtTrackingLinenItemList = Classes.Common.ListToDataTable(objTrackingLinenItemsSelectAll);
                //Written by Ravi K on 29th Apr 2014 to capture the total Rows count of the Tracked Items.
                int totalRowCount = dtTrackingLinenItemList.Rows.Count;

                filter = new StringBuilder();

                //Added by Ravi K on 30th April 2014 to faster the TI Editor Form Loading.
                if (this.CustID != 0)
                {
                    if ((this.btnSelectCustomer.Text.Trim() != "Select Customer") && (this.CustID != 0))
                    {
                        filter.Append(" CustomerID = (" + this.CustID + ")");
                    }

                    //Added by Ravi to filter the data in the grid on the basis of the filters applied by user selection.
                    //on 10th Feb 2014.
                    if ((this.btnSelectCustomerDivision.Text.Trim() != " Select Customer Division") && (this.divisionID != 0))
                    {
                        filter.Append(" AND CustomerDivisionID = (" + this.divisionID + ")");
                    }

                    if ((this.cmbLinenType.Items.Count > 0) && (Convert.ToInt32(this.cmbLinenType.SelectedValue) > 0))
                    {
                        //Added by Ravi K on 10th Feb 2014 to avoid the exception raised due to non existence of Customer and division.
                        if ((this.custID > 0) && (this.divisionID > 0))
                        {
                            filter.Append(" AND LinenItemCategoryID = (" + this.cmbLinenType.SelectedValue + ")");

                            //Added by Ravi K on 11th Feb 2014 to avoid the exception raised for Selected Linen Item.
                            if ((this.cmbLinenItems.Items.Count > 0) &&
                                (Convert.ToInt32(Convert.ToString(this.cmbLinenItems.SelectedIndex)) > 0))
                            {
                                filter.Append(" AND LinenItemID = (" + this.cmbLinenItems.SelectedValue + ")");
                            }
                        }
                    }
                    DataView dvFilterView = dtTrackingLinenItemList.DefaultView;
                    dvFilterView.RowFilter = Convert.ToString(filter);
                    dtTrackingLinenItemList = dvFilterView.ToTable();
                }

                //Added by Ravi K on 26th July 2013 for converting the Datetime to Military Format
                int trackingLinenItemRowCount = 0;

                foreach (DataRow dtTrackLinenItemRow in dtTrackingLinenItemList.Rows)
                {
                    string itemCreatedDate = dtTrackLinenItemRow["CreatedDate"].ToString();
                    dtTrackingLinenItemList.Rows[trackingLinenItemRowCount]["CreatedDate"] = Common.ConvertToMilitary(itemCreatedDate);
                    dtTrackingLinenItemList.AcceptChanges();

                    trackingLinenItemRowCount++;
                }
                DataView dvSort = dtTrackingLinenItemList.DefaultView;
                dvSort.Sort = " TrackingID DESC";
                dtTrackingLinenItemList = dvSort.ToTable();
                //Written by Ravi K on 29th Apr 2014 to fetch the filtereed Rows Count.
                int filteredRowCount = dtTrackingLinenItemList.Rows.Count;

                if ((dtTrackingLinenItemList.Rows.Count > 0) && (dtTrackingLinenItemList != null))
                {
                    dgvItemEditor.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
                    this.dgvItemEditor.DataSource = dtTrackingLinenItemList;
                    dgvItemEditor.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
                    this.SetGrid();
                }
                else
                {
                    this.dgvItemEditor.DataSource = null;
                }
                //Written by Ravi K on 29th Apr 2014 to display the count of rows displayed out of total rows.
                this.lblRowsOutOf.Visible = true;
                this.lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
            }

        }

        #region Grid Settings
        /// <summary>
        /// Written By: Ravi K      Date: 24th Jun 2013
        /// Remarks: SetGrid function sets the grid Data Format Settings 
        ///          as per the fields required to be made visible.
        /// </summary>
        private void SetGrid()
        {
            this.SetGridColumnVisibility();
            this.SetGridColumnHeaderText();
            this.SetGridColumnAlignment();
            this.SetGridColumnHeaderTextAlignment();
            this.SetGridColumnDisplayIndex();
            this.SetGridColumnWidth();

            //Added by Ravi K on 29th Apr 2014 to disable column sorting when customer is not selected.
            if (this.CustID == 0)
            {
                foreach (DataGridViewColumn dgvColumn in dgvItemEditor.Columns)
                {
                    dgvColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            else
            {
                foreach (DataGridViewColumn dgvColumn in dgvItemEditor.Columns)
                {
                    dgvColumn.SortMode = DataGridViewColumnSortMode.Automatic;
                }
            }

        }

        /// <summary>
        /// Written By: Ravi K      Date: 24th Jun 2013
        /// Remarks: SetGrid function sets the grid Data Visibility Settings 
        ///          as per the fields required to be made visible.
        /// </summary>
        private void SetGridColumnVisibility()
        {
            this.dgvItemEditor.Columns["TrackingID"].Visible = false;
            this.dgvItemEditor.Columns["LinenItemCategoryID"].Visible = false;
            this.dgvItemEditor.Columns["CustomerID"].Visible = false;
            this.dgvItemEditor.Columns["LinenItemID"].Visible = false;
            //this.dgvItemEditor.Columns["Status"].Visible = false;
            this.dgvItemEditor.Columns["isDeleted"].Visible = false;
            this.dgvItemEditor.Columns["EntityState"].Visible = false;
            this.dgvItemEditor.Columns["EntityKey"].Visible = false;
            this.dgvItemEditor.Columns["Locked"].Visible = false;
            this.dgvItemEditor.Columns["ServiceInDate"].Visible = false;
            this.dgvItemEditor.Columns["OutofServiceDate"].Visible = false;
            this.dgvItemEditor.Columns["TrackingLinenItemStatus"].Visible = false;
            this.dgvItemEditor.Columns["BarcodeValue"].Visible = false;
            this.dgvItemEditor.Columns["ModifiedDate"].Visible = false;
            this.dgvItemEditor.Columns["CustomerDivisionID"].Visible = false;
            this.dgvItemEditor.Columns["UpdatedDate"].Visible = false;
        }

        /// <summary>
        /// Written By: Ravi K      Date: 24th Jun 2013
        /// Remarks: SetGrid function sets the grid Data Header Settings 
        ///          as per the fields required to be made visible.
        /// Modified by: Ravi K     Date:30th Apr 2014
        /// Remarks: Renamed the column names as per the changes mentioned in the email
        ///          dated 30th Apr 2014.
        /// </summary>
        private void SetGridColumnHeaderText()
        {
            this.dgvItemEditor.Columns["TrackingItemID"].HeaderText = "Tracking #";
            this.dgvItemEditor.Columns["Name"].HeaderText = "Linen Item";
            this.dgvItemEditor.Columns["CategoryName"].HeaderText = "Linen Item Cat.";
            this.dgvItemEditor.Columns["ServiceInDate"].HeaderText = "ServiceIn Date";
            this.dgvItemEditor.Columns["DeliverToName"].HeaderText = "Customer";
            this.dgvItemEditor.Columns["Division"].HeaderText = "Division";
            this.dgvItemEditor.Columns["CreatedDate"].HeaderText = "Created";
        }

        /// <summary>
        /// Written By: Ravi K      Date: 24th Jun 2013
        /// Remarks: SetGrid function sets the grid Data Alignment Settings 
        ///          as per the fields required to be made visible.
        /// </summary>
        private void SetGridColumnAlignment()
        {
            this.dgvItemEditor.Columns["TrackingItemID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["Name"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["CategoryName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["ServiceInDate"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["DeliverToName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["Division"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["CreatedDate"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        /// <summary>
        /// Written By: Ravi K      Date: 24th Jun 2013
        /// Remarks: SetGrid function sets the grid Data Header Text Alignment Settings 
        ///          as per the fields required to be made visible.
        /// </summary>
        private void SetGridColumnHeaderTextAlignment()
        {
            this.dgvItemEditor.Columns["TrackingItemID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["Name"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["CategoryName"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["ServiceInDate"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["Division"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["CreatedDate"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvItemEditor.Columns["DeliverToName"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        /// <summary>
        /// Written By: Ravi K      Date: 24th Jun 2013
        /// Remarks: SetGrid function sets the grid Data Display Index Settings 
        ///          as per the fields required to be made visible.
        /// </summary>
        private void SetGridColumnDisplayIndex()
        {
            this.dgvItemEditor.Columns["DeliverToName"].DisplayIndex = 0;
            this.dgvItemEditor.Columns["Division"].DisplayIndex = 1;
            this.dgvItemEditor.Columns["CategoryName"].DisplayIndex = 2;
            this.dgvItemEditor.Columns["Name"].DisplayIndex = 3;
            this.dgvItemEditor.Columns["TrackingItemId"].DisplayIndex = 4;

            this.dgvItemEditor.Columns["TrackingID"].DisplayIndex = 5;
            this.dgvItemEditor.Columns["LinenItemCategoryID"].DisplayIndex = 10;
            this.dgvItemEditor.Columns["CustomerID"].DisplayIndex = 7;
            this.dgvItemEditor.Columns["LinenItemID"].DisplayIndex = 6;
            this.dgvItemEditor.Columns["ServiceInDate"].DisplayIndex = 8;
            this.dgvItemEditor.Columns["CustomerDivisionID"].DisplayIndex = 9;
            this.dgvItemEditor.Columns["IsDeleted"].DisplayIndex = 11;
            this.dgvItemEditor.Columns["CreatedDate"].DisplayIndex = 12;
            this.dgvItemEditor.Columns["UpdatedDate"].DisplayIndex = 13;
            this.dgvItemEditor.Columns["ModifiedDate"].DisplayIndex = 14;
            this.dgvItemEditor.Columns["TrackingLinenItemStatus"].DisplayIndex = 15;
            this.dgvItemEditor.Columns["Locked"].DisplayIndex = 16;
            this.dgvItemEditor.Columns["OutofServiceDate"].DisplayIndex = 17;
            this.dgvItemEditor.Columns["EntityState"].DisplayIndex = 18;
            this.dgvItemEditor.Columns["EntityKey"].DisplayIndex = 19;

        }

        /// <summary>
        /// Written By: Ravi K      Date: 24th Jun 2013
        /// Remarks: SetGrid function sets the grid Data Column Width Settings 
        ///          as per the fields required to be made visible.
        /// </summary>
        private void SetGridColumnWidth()
        {
            this.dgvItemEditor.Columns["DeliverToName"].Width =
                ((this.dgvItemEditor.Width * 13) / 100);
            this.dgvItemEditor.Columns["TrackingItemId"].Width =
                ((this.dgvItemEditor.Width * 12) / 100);
            this.dgvItemEditor.Columns["Name"].Width =
                ((this.dgvItemEditor.Width * 13) / 100);
            this.dgvItemEditor.Columns["CategoryName"].Width =
                ((this.dgvItemEditor.Width * 8) / 100);
            this.dgvItemEditor.Columns["ServiceInDate"].Width =
                ((this.dgvItemEditor.Width * 8) / 100);
            this.dgvItemEditor.Columns["Division"].Width =
                ((this.dgvItemEditor.Width * 10) / 100);
            this.dgvItemEditor.Columns["CreatedDate"].Width =
                ((this.dgvItemEditor.Width * 10) / 100);
            this.dgvItemEditor.Columns["UpdatedDate"].Width =
                ((this.dgvItemEditor.Width * 10) / 100);
        }

        #endregion Grid Settings

        /// <summary>
        /// created by: Ravi K      Date: 28th Jan 2014
        /// remarks: validates the db values to check if the same barcode 
        ///          for the same customer, division, category and linen item exists.
        /// Modified by: Ravi K     Date: 29th Apr 2014
        /// Remarks: Added division ID to pickup the scanned tracking item when appropriate to the selected division.
        /// </summary>
        /// <returns></returns>
        private bool IsTrackingLinenItemBarcodeExists()
        {
            bool isTrackingLinenCodeExists = false;
            Dal.ScannedTrackItemDal dalScannedTrackeItem = new Dal.ScannedTrackItemDal();
            isTrackingLinenCodeExists =
                Dal.ScannedTrackItemDal.ValidateTrackingLinenItemBarcodeExists(this.txtItemBarcode.Text.Trim(), this.divisionID);

            if (isTrackingLinenCodeExists)
            {
                return true;
            }
            else
            {
                return false;
            }

            //return isTrackingLinenCodeExists;
        }

        /// <summary>
        /// Created by: Ravi K      Date: 29th Jan 2014
        /// remarks: Checks th Existence of the linen item in the 
        ///          Tracking item master table.
        /// </summary>
        /// <returns></returns>
        private bool IsTrackingLinenItemExists()
        {
            bool isTrackingLinenExists = false;
            Dal.ScannedTrackItemDal dalScannedTrackeItem = new Dal.ScannedTrackItemDal();
            isTrackingLinenExists = Dal.ScannedTrackItemDal.ValidateTrackingLinenItemExists(this.CustID, this.divisionID,
               VC.ToInt32(this.cmbLinenType.SelectedValue), VC.ToInt32(this.cmbLinenItems.SelectedValue));

            if (isTrackingLinenExists)
            {
                return true;
            }
            else
            {
                return false;
            }

            //return isTrackingLinenExists;
        }

        /// <summary>
        /// Created by: Ravi K       Date: 16th Apr 2014
        /// Remarks: Implemented changes in the function to display defaulted to the
        ///          formload event.
        /// </summary>
        private void ClearControls()
        {
            //Added by Ravi K on 24th Apr 2014 to restore the previous selection
            //in case of cancel click during edit mode.
            if (this.operation != OperationEnum.Edit)
            {
                Timer myTimer = new Timer();
                myTimer.Tick += new EventHandler(ChangeSelectCustomerBackColor);
                myTimer.Interval = 500;
                myTimer.Start();
                this.btnSelectCustomer.Text = "&Select Customer";
                this.btnSelectCustomerDivision.Text = "Select &Customer Division";
                this.txtItemBarcode.Text = string.Empty;
                this.custID = 0;
                this.divisionID = 0;
                this.OnFormLoad();
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
            }
            else
            {
                this.custID = 0;
                this.divisionID = 0;
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                this.btnSelectCustomer.Text = "&Select Customer";
                this.btnSelectCustomerDivision.Text = "Select &Customer Division";
                Timer myTimer = new Timer();
                myTimer.Tick += new EventHandler(ChangeSelectCustomerBackColor);
                myTimer.Interval = 500;
                myTimer.Start();
                this.cmbLinenType.Enabled = true;
                this.cmbLinenItems.Enabled = true;
                this.dtpServiceInDate.Enabled = true;
                this.cmbStatus.Enabled = true;
                this.operation = 0;
                this.OnFormLoad();
                this.cmbLinenType.SelectedValue = this.prevLinenType;
                if (this.prevLinenItem > 0)
                {
                    this.cmbLinenItems.SelectedValue = this.prevLinenItem;
                }
                else
                {
                    this.cmbLinenItems.SelectedValue = 0;
                }
                this.txtItemBarcode.Clear();
                this.txtItemBarcode.Enabled = true;
                this.txtItemBarcode.Focus();
                this.dtpServiceInDate.Value = DateTime.Now;
            }

        }

        /// <summary>
        /// Written by: Ravi K      Date:13th Mar 2014
        /// Remarks: function validates the entered data and saves the entry
        ///          to db, fills the grid by calling the fillgrid function
        ///          and displays the success message with the item number.
        /// </summary>
        private void OnSaveClick()
        {
            if (this.ValidateForm())
            {
                //written by Ravi K on 24th Apr 2014 to update the tracking item details 
                //when the tracking item is in edit mode.
                if (this.operation != OperationEnum.Edit)
                {
                    this.operation = OperationEnum.Create;

                    if (this.OnSave())
                    {
                        this.dgvItemEditor.DataSource = null;
                        this.FillGrid();
                        Classes.Common.ConfirmMessageOK(this.txtItemBarcode.Text.Trim() + " Created successfully!!!");
                        CleanShippingTrackedItemsScanForm objTrackedItemScanForm = new CleanShippingTrackedItemsScanForm();
                        this.trackingItemID = this.txtItemBarcode.Text;
                        this.DialogResult = DialogResult.OK;
                        //commented by Ravi K on 7th Apr 2014 to avoid closing of the form 
                        //after adding the new tracking item successfully.
                        this.Dispose();
                    }
                }
                else
                {
                    this.UpdateTrackignItemDetails();
                }
            }
        }

        /// <summary>
        /// Created by: Ravi K          Date: 04th Apr 2014
        /// Remarks: Fetches and fills the controls with the fetched 
        ///          details of the existing Tracking number.
        /// Modified by: Ravi K     Date: 29th Apr 2014
        /// Remarks: Added division ID to pickup the scanned tracking item when appropriate to the selected division.
        /// </summary>
        /// <returns></returns>
        private void FetchandFillTrackingNumberDetails()
        {
            if (this.operation != OperationEnum.Edit)
            {
                if (!String.IsNullOrEmpty(this.txtItemBarcode.Text))
                {
                    DataTable dtScannedTrackingItemDetails = new DataTable();
                    dtScannedTrackingItemDetails =
                        Dal.ScannedTrackItemDal.GetExistingTrackingNumberDetails(this.txtItemBarcode.Text.Trim(), this.divisionID);

                    if ((dtScannedTrackingItemDetails != null) && (dtScannedTrackingItemDetails.Rows.Count > 0))
                    {
                        this.customerName = Convert.ToString(dtScannedTrackingItemDetails.Rows[0]["DeliverToName"]);
                        this.custID = VC.ToInt32(dtScannedTrackingItemDetails.Rows[0]["CustomerID"]);
                        //Removed OnSelectCustomer function and implemented the below assignments for customer and division.
                        //by ravi K on 30th Apr 2014.
                        this.btnSelectCustomer.Text = this.customerName.Trim();
                        this.btnSelectCustomerDivision.Text =
                            Convert.ToString(this.dgvItemEditor.SelectedRows[0].Cells["Division"].Value).Replace("&", "&&");
                        this.divisionID = Convert.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["CustomerDivisionID"].Value);
                        this.cmbLinenType.SelectedValue = VC.ToInt32(dtScannedTrackingItemDetails.Rows[0]["LinenItemCategoryID"]);
                        this.cmbLinenItems.SelectedValue = VC.ToString(dtScannedTrackingItemDetails.Rows[0]["LinenItemID"]);
                        this.dtpServiceInDate.Value = Convert.ToDateTime(dtScannedTrackingItemDetails
                            .Rows[0]["CreatedDate"]);
                        this.cmbStatus.SelectedValue = VC.ToInt32(dtScannedTrackingItemDetails.Rows[0]["TrackingLinenItemStatus"]);
                    }
                }
            }
            else
            {
                if ((this.dgvItemEditor != null) && (this.dgvItemEditor.Rows.Count > 0))
                {
                    if (!string.IsNullOrEmpty(VC.ToString(this.dgvItemEditor.SelectedRows[0].Cells["TrackingItemID"].Value)))
                    {
                        this.customerName = Convert.ToString(this.dgvItemEditor.SelectedRows[0].Cells["DeliverToName"].Value);
                        this.custID = VC.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["CustomerID"].Value);
                        //Removed OnSelectCustomer function and implemented the below assignments for customer and division.
                        //by ravi K on 30th Apr 2014.
                        this.btnSelectCustomer.Text = this.customerName.Trim();
                        this.btnSelectCustomerDivision.Text =
                            Convert.ToString(this.dgvItemEditor.SelectedRows[0].Cells["Division"].Value).Replace("&", "&&"); ;
                        this.divisionID = Convert.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["CustomerDivisionID"].Value);
                        this.cmbLinenType.SelectedValue =
                            VC.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["LinenItemCategoryID"].Value);
                        ////written by Ravi K on 30th Apr 2014 to display the Linen type Text and Linen Item Text when the cmb datasource is
                        ////null.
                        //if (this.cmbLinenType.SelectedValue == null)
                        //{
                        //    this.cmbLinenType.Text = VC.ToString(this.dgvItemEditor.SelectedRows[0].Cells["CategoryName"].Value);
                        //}

                        this.cmbLinenItems.SelectedValue =
                            Convert.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["LinenItemID"].Value);

                        //if (this.cmbLinenItems.SelectedValue == null)
                        //{
                        //    this.cmbLinenItems.Text =
                        //        VC.ToString(this.dgvItemEditor.SelectedRows[0].Cells["Name"].Value);
                        //}
                        this.dtpServiceInDate.Value =
                            Convert.ToDateTime(this.dgvItemEditor.SelectedRows[0].Cells["CreatedDate"].Value);
                        this.cmbStatus.SelectedValue =
                            VC.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["TrackingLinenItemStatus"].Value);
                        this.txtItemBarcode.Text = VC.ToString(this.dgvItemEditor.SelectedRows[0].Cells["TrackingItemID"].Value);
                        this.trackingItemID = VC.ToString(this.dgvItemEditor.SelectedRows[0].Cells["TrackingItemID"].Value);
                        this.btnEdit.Enabled = true;
                        //Added by Ravi K on 24th Apr 2014 to implement the functionality as mentioned by 
                        //Richard in the task.
                        this.btnSelectCustomer.Enabled = false;
                        this.btnSelectCustomerDivision.Enabled = false;
                        this.txtItemBarcode.Enabled = false;
                        this.cmbLinenType.Enabled = false;
                        this.cmbLinenItems.Enabled = false;
                        this.dtpServiceInDate.Enabled = false;
                        this.cmbStatus.Enabled = false;
                    }
                }
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnPerformItemEdit();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Created by: Ravi K          Date:04th Apr 2014
        /// Remarks: Allows the user to Edit the Trackign Items previous Details.
        /// </summary>
        private void OnPerformItemEdit()
        {
            //Added by Ravi K on 24th Apr 2014 to implement the functionality as mentioned by 
            //Richard in the task.
            this.cmbLinenType.Enabled = true;
            this.cmbLinenItems.Enabled = true;
            this.dtpServiceInDate.Enabled = true;
            this.cmbStatus.Enabled = true;
        }

        /// <summary>
        /// Created by: Ravi K          Date: 24th Apr 2014
        /// Remarks: function updates the tracking details like LIC, LI and ServiceInDate and Status
        ///          values to the db.
        /// Modified by: Ravi K         Date:28th Apr 2014
        /// Remarks: Added Else condition to avoid zero for Category and Linen Item, when there 
        ///          is no change in selection.
        /// </summary>
        private void UpdateTrackignItemDetails()
        {
            if (!(string.IsNullOrEmpty(this.TrackingItemID))
                && (this.operation == OperationEnum.Edit))
            {
                BO.LinenItemBO boLinenItem = new BO.LinenItemBO();

                boLinenItem.boCustomer.customerID = this.CustID;
                boLinenItem.boCustomer.boDivision.divisionID = this.divisionID;

                if (VC.ToInt32(this.cmbLinenType.SelectedValue) !=
                    VC.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["LinenItemCategoryID"].Value))
                {
                    boLinenItem.linenCategoryID = VC.ToInt32(this.cmbLinenType.SelectedValue);
                }
                else
                {
                    boLinenItem.linenCategoryID = VC.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["LinenItemCategoryID"].Value);
                }

                if (VC.ToInt32(this.cmbLinenItems.SelectedValue) !=
                    VC.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["LinenItemID"].Value))
                {
                    boLinenItem.linenItemID = VC.ToInt32(this.cmbLinenItems.SelectedValue);
                }
                else
                {
                    boLinenItem.linenItemID = VC.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["LinenItemID"].Value);
                }

                if (VC.ToInt32(this.cmbStatus.SelectedValue) !=
                    VC.ToInt32(this.dgvItemEditor.SelectedRows[0].Cells["TrackingLinenItemStatus"].Value))
                {
                    boLinenItem.boCommon.status = VC.ToInt32(this.cmbStatus.SelectedValue);
                }
                else
                {
                    boLinenItem.boCommon.status = 1;
                }
                //Written by Ravi K on 24th Apr 2014 to avodi the exception raised due to null value being assigned 
                //for ServiceInDate                 during update
                boLinenItem.trackedDateTime = Convert.ToDateTime(this.dgvItemEditor.SelectedRows[0].Cells["CreatedDate"].Value);
                boLinenItem.serviceInDate = Convert.ToDateTime(this.dgvItemEditor.SelectedRows[0].Cells["ServiceInDate"].Value);

                if (this.txtItemBarcode.Text != VC.ToString(this.dgvItemEditor.SelectedRows[0].Cells["TrackingItemID"].Value))
                {
                    Classes.Common.ShowMessage("Selected Tracking Item is different from the Item being Updated !!!" +
                        "\n Please Recheck the Tracking Item");
                    return;
                }
                else
                {
                    //Added by RAvi K on 24th Apr 2014 to update the LIC and LI of the selected item.
                    boLinenItem.scannedTrackItemID = this.txtItemBarcode.Text.Trim();

                    if (boLinenItem != null)
                    {
                        Dal.ScannedTrackItemDal.UpdateTrackingItemDetail(boLinenItem);
                        Classes.Common.ConfirmMessageOK("Item Details Updated successfully!!!");
                        this.operation = OperationEnum.Create;
                        this.ClearControls();
                        this.FillGrid();
                    }
                }
            }
        }
        /// <summary>
        /// Created by: Ravi K          Date:07th Apr 2014
        /// Remarks: checks the cell clicked by the user is Item Name and if the relevant item is 
        /// valid, it will allow the user to edit tracking Item category.
        /// </summary>
        /// <param name="colIndex"></param>
        private void OnTrackingItemsCellContentClick(int colIndex)
        {
            if (this.dgvItemEditor.SelectedRows.Count > 0)
            {
                int selectedIndex = this.dgvItemEditor.SelectedRows[0].Index;

                if (this.dgvItemEditor.Rows[selectedIndex].Selected)
                {
                    string itemID = VC.ToString(this.dgvItemEditor.Rows[selectedIndex].
                        Cells["TrackingItemID"].Value);

                    //changed the colIndex value in the case statement ot 16 as per the new columns added int 
                    switch (colIndex)
                    {
                        case 16:
                            if (!string.IsNullOrEmpty(itemID))
                            {
                                this.txtItemBarcode.Clear();
                                this.operation = OperationEnum.Edit;
                                //Written by Ravi K to capture the previous linen category and linen items on 24th Apr 2014
                                this.prevLinenType = VC.ToInt32(this.cmbLinenType.SelectedValue);

                                if ((this.cmbLinenItems.DataSource != null)
                                    && ((this.cmbLinenItems.SelectedIndex == -1) || (this.cmbLinenItems.SelectedIndex > 0)))
                                {
                                    this.prevLinenItem = VC.ToInt32(this.cmbLinenItems.SelectedValue);
                                }
                                this.FetchandFillTrackingNumberDetails();
                            }
                            break;

                        default:
                            break;
                    }
                }
                return;
            }
        }
        #endregion Methods

        #region TextBoxEvents

        private void txtItemBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if ((!((txtItemBarcode.Text != " ") && (string.IsNullOrEmpty(this.txtItemBarcode.Text))))
                    && (txtItemBarcode.Text.Length == 7))
                {
                    //Written By Ravi K on 21st Jan 2014 to Validate the Barcode value of Scanned Item.
                    if (e.KeyCode == Keys.Enter)
                    {
                        if (!Classes.Common.IsBarCodeValid(this.txtItemBarcode.Text.Trim(), Enums.BarcodeEnum.TrackedItemBarcode))
                        {
                            Classes.Common.ConfirmMessageOK("Invalid Linen Item Scan Code");
                            this.txtItemBarcode.Text = string.Empty;
                            this.txtItemBarcode.Focus();
                        }
                        else
                        {
                            this.cmbLinenType.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }


        private void txtItemBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                //if (((txtItemBarcode.Text != " ") || (string.IsNullOrEmpty(this.txtItemBarcode.Text)))
                //    && (!(txtItemBarcode.Text.Length < 8)))
                //{
                //    if (e.KeyChar == 13)
                //    {
                //        this.txtBarcodeValue.Text = txtItemBarcode.Text;
                //    }
                //}
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtItemBarcode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (((txtItemBarcode.Text != " ") || (string.IsNullOrEmpty(this.txtItemBarcode.Text)))
                     && (txtItemBarcode.Text.Length == 7))
                {
                    //if (Keys.KeyCode == Keys.Enter)
                    //{

                    //}
                    if (Classes.Common.IsBarCodeValid(this.txtItemBarcode.Text.Trim(), Enums.BarcodeEnum.TrackedItemBarcode))
                    {
                        if (this.IsTrackingLinenItemBarcodeExists())
                        {
                            this.FetchandFillTrackingNumberDetails();
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        #endregion TextBoxevents

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                ChangeSelectCustomerBackColor(sender, e);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #region FormLoad Events

        private void TrackedItemsEditor_Load(object sender, EventArgs e)
        {
            try
            {
                Timer myTimer = new Timer();
                myTimer.Tick += new EventHandler(ChangeSelectCustomerBackColor);
                myTimer.Interval = 500;
                myTimer.Start();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            
        }

        private void TrackedItemsEditor_Shown(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }           
        }
        #endregion FormLoad Events

        #region ComboBox Events

        private void cmbLinenType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cmbLinenType.SelectedIndex != 0)
                {
                    this.FillLinenItems();

                    //Written by Ravi K  on 24th Apr 2014 to Avoid filling 
                    //the grid when the operation mode is Edit.
                    if (this.operation != OperationEnum.Edit)
                    {
                        this.FillGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cmbLinenItems_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cmbLinenItems.SelectedIndex != 0)
                {
                    //Written by Ravi K  on 24th Apr 2014 to Avoid filling 
                    //the grid when the operation mode is Edit.
                    if (this.operation != OperationEnum.Edit)
                    {
                        this.FillGrid();
                    }
                    this.cmbStatus.SelectedValue = 0;
                }
                else
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cmbLinenType_Enter(object sender, EventArgs e)
        {
            try
            {
                this.prevLinenType = VC.ToInt32(this.cmbLinenType.SelectedValue);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cmbLinenItems_Enter(object sender, EventArgs e)
        {
            try
            {
                //Written by Ravi K on 24th Apr 2014 to capture the prev. Linen category Selection.
                if ((this.cmbLinenItems.Items.Count > 0)
                    && ((this.cmbLinenItems.SelectedIndex > 0) || (this.cmbLinenItems.SelectedIndex == -1)))
                {
                    this.prevLinenItem = VC.ToInt32(this.cmbLinenItems.SelectedValue);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion ComboBox Events

        #region Grid Events
        private void dgvItemEditor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.OnTrackingItemsCellContentClick(e.ColumnIndex);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }

        #endregion Grid Events

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
