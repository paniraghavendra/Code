using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using Entities;
using TenderCareSystem.Classes;
using TenderCareSystem.Forms;
using System.Data.Objects;
using System.Text.RegularExpressions;

namespace TenderCareSystem
{
    public partial class TrackedLinenItems : Form
    {
        /// <summary>
        /// 
        /// </summary>
        #region PrivateVariables

        private string menuName = string.Empty;
        private DataTable dtScannedLinenItemDetail;
        StringBuilder dataFilter;
        private string scannedTrackItemID;
        private OperationEnum operation;
        private TrackedItems trackedLinenItem;
        private TrackedItemDetails trackedItemDetail;
        private TrackedItemLocationEnum trackedItemLocation = TrackedItemLocationEnum.FlatWorkFinish;
        private string driverShortName = string.Empty;
        private int trackingItemCustomerID ;
        #endregion PrivateVariables

        #region Public Properties
        public int TrackingItemCustomerID
        {
            set
            {
                this.trackingItemCustomerID = value;
            }
            get
            {
                return this.trackingItemCustomerID;
            }
        }

        #endregion Public Properties

        #region Constructors
        public TrackedLinenItems()
        {
            InitializeComponent();
        }

        public TrackedLinenItems(string menuText)
        {
            // TODO: Complete member initialization
            InitializeComponent();
            this.menuName = menuText;
        }

        #endregion Constructors

        #region ButtonEvents

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion ButtonEvents

        #region TextBoxEvents

        private void txtItemBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if ((txtItemBarcode.Text != " ") || string.IsNullOrEmpty(this.txtItemBarcode.Text))
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.txtBarcodeValue.Text = txtItemBarcode.Text;
                }
            }
        }

        /// <summary>
        /// Modified By: Ravi K      Date: 1st Aug 2013
        /// Remarks: Added the code to Display the barcode Value in the 
        ///          Barcode Value text box as soon as a valid Item is scanned.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtItemBarcode_TextChanged(object sender, EventArgs e)
        {
            if (((this.txtItemBarcode.Text != " ") || string.IsNullOrEmpty(this.txtItemBarcode.Text))
                && (!(this.txtItemBarcode.Text.Length < 5)))
            {
                Regex scanCode = new Regex(@"^([A-Z]{1}\s?(\d{4})\s?)$");
                if (scanCode.IsMatch(this.txtItemBarcode.Text))
                {
                    this.scannedTrackItemID = this.txtItemBarcode.Text;
                    this.txtBarcodeValue.Text = txtItemBarcode.Text;
                    this.FetchScanDetails();
                }
                else
                {
                    MessageBox.Show("Invalid Scan Value", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion TextBoxEvents

        #region Methods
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

                dataFilter = new StringBuilder();

                dataFilter.Append(" TrackingItemID in (" + "'" + this.scannedTrackItemID + "'" + ")");

                //Added by Ravi K on 1st Aug 2013 to Validate the Customer Selected in the Cart Packer Screen
                if (this.TrackingItemCustomerID != 0)
                {
                    dataFilter.Append(" AND CustomerID in (" + "'" + this.TrackingItemCustomerID + "'" + ")");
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
                    this.OpenDetailView();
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
        /// Remarks: Function calls the Save functionality and display the
        ///          details of the scanned item in a new screen
        /// </summary>
        private void OpenDetailView()
        {
            //Save the scanned Item rt. away after identifying the Scan Item's 
            //existence in the Database.
            this.OnSaveTrackedItem();

            ScannedTrackeItemDetailsForm objScannedTrackeItemDetailsForm = new ScannedTrackeItemDetailsForm(this.Text);
            objScannedTrackeItemDetailsForm.CustomerName = dtScannedLinenItemDetail.Rows[0]["DeliverToName"].ToString();
            objScannedTrackeItemDetailsForm.CustomerDivisionName = dtScannedLinenItemDetail.Rows[0]["Division"]
                                                                    .ToString().Replace("&", "&&");
            objScannedTrackeItemDetailsForm.TrackedLinenItemName = dtScannedLinenItemDetail.Rows[0]["Name"].ToString();
            objScannedTrackeItemDetailsForm.LinenCategory = dtScannedLinenItemDetail.Rows[0]["CategoryName"].ToString();
            objScannedTrackeItemDetailsForm.TrackedItemBarcodeValue = dtScannedLinenItemDetail.Rows[0]["TrackingItemId"].ToString();
            objScannedTrackeItemDetailsForm.TrackedDateTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy/dd/MM H:mm"));
            
            switch (trackedItemLocation)
            {
                case TrackedItemLocationEnum.FlatWorkFinish:
                    objScannedTrackeItemDetailsForm.TrackedItemLocation = TrackedItemLocationEnum.FlatWorkFinish.ToString();
                    break;
                case TrackedItemLocationEnum.SoilScan:
                    objScannedTrackeItemDetailsForm.TrackedItemLocation = TrackedItemLocationEnum.SoilScan.ToString();
                    break;
                default:
                    break;

            }
            objScannedTrackeItemDetailsForm.DriverName = this.GetUserName();

            objScannedTrackeItemDetailsForm.ShowDialog();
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
            ObjectResult<InsertTrackedLinenItems_Result> objResult =
                objCon.objTenderCareSystemContainer.InsertTrackedLinenItems(
                Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["TrackedItemID"].ToString()),
                Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"].ToString()), 
                Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerDivisionID"].ToString())
                , 1, Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy H:mm")), TenderCareInformationSystemForm.UserID
                , TenderCareInformationSystemForm.UserID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.TrackedItem,VC.ToString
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
            trackedLinenItem = new Entities.TrackedItems();
            trackedLinenItem.TrackedItemID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["TrackedItemID"].ToString());
            trackedLinenItem.CustomerID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"].ToString());
            trackedLinenItem.CustomerDivisionID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerDivisionID"].ToString());
            trackedLinenItem.LocationID = 1;
            trackedLinenItem.ItemReceivedDate = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy H:mm"));
            trackedLinenItem.UserID = TenderCareInformationSystemForm.UserID;
            trackedLinenItem.DriverID = TenderCareInformationSystemForm.UserID; 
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
        /// Created By: Ravi K      Date: 1st Aug 2013 
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(menuName.Replace("&", ""));
            this.txtItemBarcode.Focus();
        }
        #endregion Methods

        #region Form Events

        private void TrackedItems_Load(object sender, EventArgs e)
        {
            this.OnFormLoad();
        }

        #endregion Form Events
    }
}
