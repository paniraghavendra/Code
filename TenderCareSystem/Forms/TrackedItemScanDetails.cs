using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.BO;
using TenderCareSystem.Dal;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    public partial class TrackedItemScanDetails : Form
    {
        ScannedTrackedItemBO boScannedTrackedItem;// = new ScannedTrackedItemBO();
        ScannedTrackItemDal dalScannedTrackItem;//= new ScannedTrackItemDal();

        CommonBO boCommon = new CommonBO();

        #region Constructor

        public TrackedItemScanDetails()
        {
            InitializeComponent();
        }

        /// <summary>
        /// created by: Ravi K      Date: 29th Jan 2014
        /// remarks: the below constructor fetches the data for the
        ///          items that are to be searched for to display in the 
        ///          scanned track items grid.
        /// </summary>
        internal TrackedItemScanDetails(ScannedTrackedItemBO boScannedTrackedItem)
        {
            InitializeComponent();
            // TODO: Complete member initialization
            this.boScannedTrackedItem = boScannedTrackedItem;
        }

        #endregion Constructor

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

        #region FormLoadEvents
        private void TrackedItemScanDetails_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        #endregion FormLoadEvents

        #region Methods
        /// <summary>
        /// Created By: Ravi K      Date: 24th Jan 2014
        /// Remarks: 
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = boCommon.titleText;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Focus();
            this.FetchScanItemDetails(boScannedTrackedItem);
        }

        /// <summary>
        /// Created By: Ravi K      Date: 24th Jan 2014
        /// Remarks: 
        /// </summary>
        private void FetchScanItemDetails(ScannedTrackedItemBO boScannedTrackedItem)
        {
            dalScannedTrackItem = new ScannedTrackItemDal();
            DataTable dtScannedTrackItemDetail = new DataTable();

            if (boScannedTrackedItem.transactionEnum != Enums.TransactionTypeEnum.CartPacker)
            {
                dtScannedTrackItemDetail = this.dalScannedTrackItem.
                SelectScannedItemDetailsforTrackingNumbersTemp(boScannedTrackedItem.customerID, boScannedTrackedItem.divisionID,
                boScannedTrackedItem.linenItemID, boScannedTrackedItem.locationID, boScannedTrackedItem.functionalLocationID);
            }
            else
            {
                dtScannedTrackItemDetail = this.dalScannedTrackItem.SelectScannedItemDetailsforCPDisplay(boScannedTrackedItem);
            }
            //this.dgvTrackedItemsScanned.DataSource =
            //    this.dalScannedTrackItem.AddScannedItemTempCollection(boScannedTrackedItem);

            if (dtScannedTrackItemDetail.Rows.Count > 0)
            {
                this.lblcustomerName.Text = VC.ToString(dtScannedTrackItemDetail.Rows[0]["DeliverToName"]);
                this.lblLinenItemName.Text = VC.ToString(dtScannedTrackItemDetail.Rows[0]["LinenItemName"]);
                this.dgvTrackedItemsScanned.DataSource = dtScannedTrackItemDetail;
                this.SetColumnSettings();
                
            }
            else
            {
                Classes.Common.ConfirmMessageOK("No Items Found");
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 24th Jan 2014
        /// Modified by: Ravi K     Date:13th Mar 2014
        /// Remarks: Modified the below function to switcht eh settings between CP view and temporary
        ///          scanned Tracking Items View.
        /// </summary>
        private void SetColumnSettings()
        {
            try
            {
                if (boScannedTrackedItem.transactionEnum != Enums.TransactionTypeEnum.CartPacker)
                {
                    this.dgvTrackedItemsScanned.Columns["CustomerID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["CustomerDivisionID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["LinenItemID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["DeliverToName"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["division"].HeaderText = "Division";
                    this.dgvTrackedItemsScanned.Columns["LinenItemName"].HeaderText = "Linen Item";
                    this.dgvTrackedItemsScanned.Columns["TrackingItemID"].HeaderText = "Tracking Number";
                    this.dgvTrackedItemsScanned.Columns["TrackIDSeq"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["locationID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["machineReadableCartID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["humanReadableCartID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["trackingItemBarcodeID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["LinenItemCategoryID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["ItemReceivedDate"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["UserID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["Name"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["DriverID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["DriverName"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["FunctionalLocationID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["Quantity"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["Delete"].Visible = false;
                    //Set Column Width
                    this.dgvTrackedItemsScanned.Columns["CustomerID"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["CustomerDivisionID"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["LinenItemID"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["DeliverToName"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["division"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["LinenItemName"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 20) / 100);
                    this.dgvTrackedItemsScanned.Columns["TrackingItemID"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 20) / 100);

                    //Set Display Index
                    //this.dgvTrackedItemsScanned.Columns["TrackIDSeq"].DisplayIndex = 0;
                    this.dgvTrackedItemsScanned.Columns["CustomerID"].DisplayIndex = 0;
                    this.dgvTrackedItemsScanned.Columns["DeliverToName"].DisplayIndex = 1;
                    this.dgvTrackedItemsScanned.Columns["CustomerDivisionID"].DisplayIndex = 2;
                    this.dgvTrackedItemsScanned.Columns["division"].DisplayIndex = 3;
                    this.dgvTrackedItemsScanned.Columns["LinenItemID"].DisplayIndex = 4;
                    this.dgvTrackedItemsScanned.Columns["LinenItemName"].DisplayIndex = 5;
                    this.dgvTrackedItemsScanned.Columns["TrackingItemID"].DisplayIndex = 6;
                    //this.dgvTrackedItemsScanned.Columns["Quantity"].DisplayIndex = 7;
                }
                else
                {
                    this.dgvTrackedItemsScanned.Columns["TrackedDetailID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["TrackingItemID"].HeaderText = "Tracking Number";
                    this.dgvTrackedItemsScanned.Columns["CustomerID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["DeliverToName"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["CustomerDivisionID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["division"].HeaderText = "Division";
                    this.dgvTrackedItemsScanned.Columns["locationID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["PCName"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["LinenItemCategoryID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["ItemReceivedDate"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["UserID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["Name"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["DriverID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["DriverName"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["machineReadableCartID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["humanReadableCartID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["LinenItemID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["LinenItemName"].HeaderText = "Linen Item";
                    this.dgvTrackedItemsScanned.Columns["trackingItemBarcodeID"].Visible = false;
                    this.dgvTrackedItemsScanned.Columns["FunctionalLocationID"].Visible = false;

                    this.dgvTrackedItemsScanned.Columns["CustomerID"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["CustomerDivisionID"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["LinenItemID"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["DeliverToName"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["division"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["LinenItemName"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 20) / 100);
                    this.dgvTrackedItemsScanned.Columns["TrackingItemID"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 20) / 100);

                    //Set Display Index
                    this.dgvTrackedItemsScanned.Columns["TrackedDetailID"].DisplayIndex = 0;
                    this.dgvTrackedItemsScanned.Columns["CustomerID"].DisplayIndex = 1;
                    this.dgvTrackedItemsScanned.Columns["DeliverToName"].DisplayIndex = 2;
                    this.dgvTrackedItemsScanned.Columns["CustomerDivisionID"].DisplayIndex = 3;
                    this.dgvTrackedItemsScanned.Columns["division"].DisplayIndex = 4;
                    this.dgvTrackedItemsScanned.Columns["LinenItemID"].DisplayIndex = 5;
                    this.dgvTrackedItemsScanned.Columns["LinenItemName"].DisplayIndex = 6;
                    this.dgvTrackedItemsScanned.Columns["TrackingItemID"].DisplayIndex = 7;
                    this.dgvTrackedItemsScanned.Columns["Quantity"].DisplayIndex = 8;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion Methods

        #region GridEvents
        private void dgvTrackedItemsScanned_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        int index = this.dgvTrackedItemsScanned.SelectedRows[0].Index;

                        //Added by Ravi to Validate the selected row Deletion on the basis 
                        //of the Delete column clicked in the grid by the user.
                        if ((this.dgvTrackedItemsScanned.Rows.Count > 0) && (this.dgvTrackedItemsScanned.Rows[index].Cells["TrackIDSeq"].Value != null))
                        {
                            if (MessageBox.Show("Delete this Tracked Item?", "Delete Item",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                dalScannedTrackItem.DeleteTrackItemTempDetail
                                    (VC.ToInt32(this.dgvTrackedItemsScanned.Rows[index].Cells["TrackIDSeq"].Value));

                                this.FetchScanItemDetails(boScannedTrackedItem);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion GridEvents
    }
}
