using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using System.Text.RegularExpressions;
using TenderCareSystem.Classes;
using TenderCareSystem.Forms;
using System.Data.Objects;
using Entities;

namespace TenderCareSystem
{
    public partial class ScannedTrackeItemDetailsForm : Form
    {
        /// <summary>
        /// 
        /// </summary>
        /// 
        #region Private Variables
        private string menuName;
        private string customerName = string.Empty;
        private string customerDivisionName = string.Empty;
        private string trackedLinenItemName = string.Empty;
        private string linenCategory = string.Empty;
        private string trackedItemBarcodeValue = string.Empty;
        private string driverName = string.Empty;
        private DateTime trackedDateTime;
        private TrackedItemLocationEnum enumtrackedItemLocation;
        private string trackedItemLocation;
        private string scannedTrackItemID;
        private int trackedCustomerID = 0;
        private OperationEnum operation;
        DataTable dtScannedLinenItemDetail;

        private TrackedItemsTemp trackedLinenItemTemp;
        private TrackedItemDetails trackedItemDetail;
        private int divisionID;
        private int linenCategoryID;
        private int linenItemID;
        private int driverID;
        private string driverShortName = string.Empty;
        private int humanReadableCartID;
        private string machineReadableCartID=string.Empty;

        #endregion Private Variables

        #region Public Properties
        public string CustomerName
        {
            set
            {
                this.customerName = value;
            }
            get
            {
                return this.customerName;
            }
        }

        public string CustomerDivisionName
        {
            set
            {
                this.customerDivisionName = value;
            }
            get
            {
                return this.customerDivisionName;
            }
        }

        public string TrackedLinenItemName
        {
            set
            {
                this.trackedLinenItemName = value;
            }
            get
            {
                return this.trackedLinenItemName;
            }
        }

        public string LinenCategory
        {
            set
            {
                this.linenCategory = value;
            }
            get
            {
                return this.linenCategory;
            }
        }

        public string DriverName
        {
            set
            {
                this.driverName = value;
            }
            get
            {
                return this.driverName;
            }
        }

        public DateTime TrackedDateTime
        {
            set
            {
                this.trackedDateTime = value;
            }
            get
            {
                return this.trackedDateTime;
            }
        }

        public string TrackedItemBarcodeValue
        {
            set
            {
                this.trackedItemBarcodeValue = value;
            }
            get
            {
                return this.trackedItemBarcodeValue;
            }
        }

        public string TrackedItemLocation
        {
            set
            {
                this.trackedItemLocation = value;
            }
            get
            {
                return this.trackedItemLocation;
            }
        }

        public int TrackedCustomerID
        {
            set 
            {
                this.trackedCustomerID = value;
            }
            get 
            {
                return this.trackedCustomerID;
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

        public int LinenCategoryID
        {
            set
            {
                this.linenCategoryID = value;
            }
            get
            {
                return this.linenCategoryID;
            }
        }

        public int LinenItemID
        {
            set
            {
                this.linenItemID = value;
            }
            get
            {
                return this.linenItemID;
            }
        }

        public int DriverID
        {
            set
            {
                this.driverID = value;
            }
            get
            {
                return this.driverID;
            }
        }

        public int HumanReadableCartID
        {
            set
            {
                this.humanReadableCartID = value;
            }
            get
            {
                return this.humanReadableCartID;
            }
        }

        public string MachineReadableCartID
        {
            set
            {
                this.machineReadableCartID = value;
            }
            get
            {
                return this.machineReadableCartID;
            }
        }

        #endregion Public Properties

        #region Constructors
        public ScannedTrackeItemDetailsForm()
        {
            InitializeComponent();
        }

        public ScannedTrackeItemDetailsForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        #endregion Constructors

        #region Button Events

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Button Events

        #region FormEvents
        private void ScannedTrackeItemDetailsForm_Load(object sender, EventArgs e)
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
            this.VisibleControls();
        }

        #endregion FormEvents

        #region Methods
        /// <summary>
        /// Created By: Ravi K      Date: 02nd aug 2013
        /// Remarks:
        /// </summary>
        private void FillDetails()
        {
            //this.TrackedItemCustomerID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"].ToString());
            this.CustomerName = dtScannedLinenItemDetail.Rows[0]["DeliverToName"].ToString();
            this.CustomerDivisionName = dtScannedLinenItemDetail.Rows[0]["Division"].ToString();
            this.DivisionID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerDivisionID"].ToString());
            this.DriverName = this.GetUserName();
            this.LinenCategoryID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["LinenItemCategoryID"].ToString());
            this.LinenCategory = dtScannedLinenItemDetail.Rows[0]["CategoryName"].ToString();
            this.LinenItemID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["LinenItemID"].ToString());
            this.TrackedLinenItemName = dtScannedLinenItemDetail.Rows[0]["Name"].ToString();
            this.scannedTrackItemID = dtScannedLinenItemDetail.Rows[0]["TrackingITemID"].ToString();
            
            if (!(string.IsNullOrEmpty(this.CustomerName)))
            {
                this.lblCustomerName.Text = this.customerName.Trim();
            }

            if (!(string.IsNullOrEmpty(this.CustomerDivisionName)))
            {
                this.lblCustomerDivision.Text = this.CustomerDivisionName.Trim();
            }

            if (!(string.IsNullOrEmpty(this.trackedLinenItemName)))
            {
                this.lblTrackedItem.Text = this.trackedLinenItemName.Trim();
            }

            if (!(string.IsNullOrEmpty(this.LinenCategory)))
            {
                this.lblLinenTrackedItemCategory.Text = this.LinenCategory.Trim();
            }

            if (!(string.IsNullOrEmpty(this.scannedTrackItemID)))
            {
                this.lblBarcodeValue.Text = this.scannedTrackItemID.Trim();
            }

            if (!(string.IsNullOrEmpty(this.DriverName)))
            {
                this.lblDriverName.Text = this.DriverName.Trim();
            }
            else
            {
                this.lblDriverName.Text = string.Empty;
            }

            if (this.TrackedDateTime != null)
            {
                this.lblTrackedDated.Text = DateTime.Now.ToString("yyyy/dd/MM H:mm");
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:31st July 2013
        /// Remarks: Fetches the Scanned Item Details 
        ///          when the scanned item is identified
        ///          from the Database.
        /// </summary>
        private void FetchScanDetails()
        {
            List<Entities.TrackingLinenItemsSelectAllView> objTrackingLinenItemsSelectAll =
                new List<Entities.TrackingLinenItemsSelectAllView>();
            objTrackingLinenItemsSelectAll = BL.TrackedLinenItem.TrackingItemsSelectAll();
           dtScannedLinenItemDetail = new DataTable();

            if ((objTrackingLinenItemsSelectAll != null) && (objTrackingLinenItemsSelectAll.Count > 0))
            {
                dtScannedLinenItemDetail = Classes.Common.ListToDataTable(objTrackingLinenItemsSelectAll);

                StringBuilder dataFilter = new StringBuilder();

                dataFilter.Append(" TrackingItemID in (" + "'" + this.scannedTrackItemID + "'" + ")");

                //Added by Ravi K on 1st Aug 2013 to Validate the Customer Selected in the Cart Packer Screen
                if (this.trackedCustomerID != 0)
                {
                    dataFilter.Append(" AND CustomerID in (" + "'" + this.trackedCustomerID + "'" + ")");
                }

                //Added by Ravi K on 26th July 2013 for converting the Datetime to Military Format
                int trackingLinenItemRowCount = 0;

                foreach (DataRow dtTrackLinenItemRow in dtScannedLinenItemDetail.Rows)
                {
                    string itemCreatedDate = dtTrackLinenItemRow["CreatedDate"].ToString();
                    dtScannedLinenItemDetail.Rows[trackingLinenItemRowCount]["CreatedDate"] =
                        Common.ConvertToMilitary(itemCreatedDate);
                    dtScannedLinenItemDetail.AcceptChanges();

                    trackingLinenItemRowCount++;
                }

                DataView dvFilterView = dtScannedLinenItemDetail.DefaultView;
                dvFilterView.RowFilter = Convert.ToString(dataFilter);
                dtScannedLinenItemDetail = dvFilterView.ToTable();

                if ((dtScannedLinenItemDetail.Rows.Count > 0) && (dtScannedLinenItemDetail != null))
                {
                    //Save the scanned Item rt. away after identifying the Scan Item's 
                    //existence in the Database.
                    this.FillDetails();
                    this.OnSaveTrackedItem();
                }
                else
                {
                    TrackedItemsEditor objTrackedItemsEditor = new TrackedItemsEditor(this.menuName, OperationEnum.Create);
                    objTrackedItemsEditor.TrackingItemID = this.txtItemBarcode.Text.Trim();
                    this.Close();
                    objTrackedItemsEditor.ShowDialog();
                }
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 31st July 2013
        /// Remarks:
        /// </summary>
        private bool OnSaveTrackedItem()
        {
            bool isSave = false;
            switch (operation)
            {
                case OperationEnum.Create:
                    //Insert the Item Details of Scanned Item.
                    //isSave = this.ScannedItemDetailInsert();
                    break;
                case OperationEnum.Update:
                    //isSave = ScannedItemUpdate();
                    break;
                default:
                    break;
            }
            return isSave;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 31st July 2013
        /// Remarks: Insert the scanned Data against the respective customer
        /// </summary>
        /// <returns></returns>
        private bool ScannedItemCustomerInsert()
        {
            this.SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<InsertTrackedItemsTemp_Result> objResult =
                objCon.objTenderCareSystemContainer.InsertTrackedItemsTemp(
                trackedLinenItemTemp.TrackingNumber, trackedLinenItemTemp.CustomerID,
                trackedLinenItemTemp.CustomerDivisionID, 1,
                trackedLinenItemTemp.ItemReceivedDate, trackedLinenItemTemp.UserID
                , trackedLinenItemTemp.DriverID, trackedLinenItemTemp.MachineReadableCartID, 
                trackedLinenItemTemp.HumanReadableCartID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.TrackedItem, VC.ToString
                (dtScannedLinenItemDetail.Rows[0]["TrackedItemID"].ToString()),
                "", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return true;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 31st July 2013
        /// </summary>
        private void SetValues()
        {
            trackedLinenItemTemp = new Entities.TrackedItemsTemp();
            trackedLinenItemTemp.TrackingNumber = dtScannedLinenItemDetail.Rows[0]["TrackedItemID"].ToString();
            trackedLinenItemTemp.CustomerID = this.TrackedCustomerID;
            trackedLinenItemTemp.CustomerDivisionID = this.DivisionID;
            trackedLinenItemTemp.LocationID = 1;
            trackedLinenItemTemp.ItemReceivedDate = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy H:mm"));
            trackedLinenItemTemp.UserID = TenderCareInformationSystemForm.UserID;
            trackedLinenItemTemp.DriverID = TenderCareInformationSystemForm.UserID;
            trackedLinenItemTemp.HumanReadableCartID = this.HumanReadableCartID;
            trackedLinenItemTemp.MachineReadableCartID = this.MachineReadableCartID;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 31st July 2013
        /// </summary>
        /// <returns></returns>
        private bool ScannedItemDetailInsert()
        {
            bool insertFlag = false;

            if (this.ScannedItemCustomerInsert())
            {
                trackedItemDetail = new Entities.TrackedItemDetails();
                //trackedItemDetail.TrackID = BL.TrackedLinenItem.GetRecentTrackedItemID()

            }

            return insertFlag;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 1st Aug 2013
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool isValid = true;


            return isValid;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 2nd Aug 2013
        /// Remarks:
        /// </summary>
        private void VisibleControls()
        {
            this.lblCustomerName.Text = string.Empty;
            this.lblCustomerDivision.Text = string.Empty;
            this.lblTrackedItem.Text = string.Empty;
            this.lblLinenTrackedItemCategory.Text = string.Empty;
            this.lblTrackedItem.Text = string.Empty;
            this.lblBarcodeValue.Text = string.Empty;
            this.lblDriverName.Text = string.Empty;
            this.lblTrackedDated.Text = string.Empty;
            this.txtItemBarcode.Focus();
        }

        /// <summary>
        /// Created By: Ravi K      Date: 1st Aug 2013
        /// </summary>
        /// <returns></returns>
        private string GetUserName()
        {
            try
            {
                List<User> objUser = new List<User>();
                objUser = BL.User.UserSelect(1);

                DataTable dtUser = Common.ListToDataTable(objUser);

                DataView dvUserFilter = dtUser.DefaultView;
                dvUserFilter.RowFilter = "ID in (" + Convert.ToInt32(TenderCareInformationSystemForm.UserID.ToString()) + ")";
                dtUser = dvUserFilter.ToTable();

                if ((dtUser.Rows.Count > 0) && (dtUser != null))
                {
                    this.driverShortName = dtUser.Rows[0]["Name"].ToString();

                    if (!string.IsNullOrEmpty(this.driverShortName))
                    {
                        string[] splitDriverName = this.driverShortName.Split(' ');

                        if (splitDriverName.Length == 1)
                        {
                            this.driverShortName = splitDriverName[0];
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(splitDriverName[1]))
                            {
                                this.driverShortName = splitDriverName[0] + " " + splitDriverName[1].Substring(0, 1) + ".";
                            }
                            else
                            {
                                this.driverShortName = splitDriverName[0] + " " + splitDriverName[2].Substring(0, 1) + ".";
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            return this.driverShortName;
        }
        #endregion Methods

        #region TextBox Events
        private void txtItemBarcode_TextChanged(object sender, EventArgs e)
        {
            if (((this.txtItemBarcode.Text != " ") || string.IsNullOrEmpty(this.txtItemBarcode.Text))
               && (!(this.txtItemBarcode.Text.Length < 5)))
            {
                Regex scanCode = new Regex(@"^([A-Z]{1}\s?(\d{4})\s?)$");
                if (scanCode.IsMatch(this.txtItemBarcode.Text))
                {
                    this.scannedTrackItemID = this.txtItemBarcode.Text;
                    this.txtItemBarcodeValue.Text = txtItemBarcode.Text;
                    this.FetchScanDetails();
                }
                else
                {
                    MessageBox.Show("Invalid Scan Value", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion TextBox Events

    }
}
