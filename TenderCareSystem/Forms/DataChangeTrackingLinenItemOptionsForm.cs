using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// DataChangeTrackingLinenItemOptionsForm.cs - File name : This class file is the code behind 
    /// file for DataChangeTrackingLinenItemOptionsForm, 
    /// which is used to perform initial scan of Linen items.
    /// This form will also allow user Create, Edit Customer User
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 26-Dec-2011
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class DataChangeTrackingLinenItemOptionsForm : Form
    {
        #region Private variables

        private string caption = string.Empty;
        private bool initialScan = false;
        
        #endregion Private variables

        #region Constructors

        public DataChangeTrackingLinenItemOptionsForm()
        {
            InitializeComponent();
        }

        public DataChangeTrackingLinenItemOptionsForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function gets required item details from Linen Items Expected
        /// and assigns values to LinenItemUpdateHistory object.
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objLinenItemUpdateHistory">
        /// object of LinenItemUpdateHistory to assign values</param>
        /// <param name="objItem">object of LinenItem to assign values 
        /// to objLinenItemUpdateHistory</param>
        /// <returns>object of LinenItemUpdateHistory</returns>
        private Entities.LinenItemUpdateHistory SetValues(
            Entities.LinenItemUpdateHistory objLinenItemUpdateHistory, Entities.LinenItem objItem)
        {
            // Get item detials from database from original table
            // Assigned values to object of tracking table and return the same
            List<Entities.LinenItemsExpected> objLinenItemsExpected =
                       new List<Entities.LinenItemsExpected>();
            objLinenItemsExpected = BL.LinenItemsExpected.LinenItemsExpectedSelectSingleID(
                objItem.ID);

            decimal avgCleanPCW = 0;
            int auditorWt = 0;
            int sampleSize = 0;
            int billingMethod = 0;
            int auditorPrice = 0;
            decimal costPerPound = 0;

            if ((objLinenItemsExpected != null) && (objLinenItemsExpected.Count > 0))
            {
                avgCleanPCW = objLinenItemsExpected[0].AvgCleanPcWeight;
                auditorWt = objLinenItemsExpected[0].AuditorWeight;
                sampleSize = objLinenItemsExpected[0].SampleSize;
                billingMethod = objLinenItemsExpected[0].BillingMethod;
                auditorPrice = objLinenItemsExpected[0].AuditorPrices;
                costPerPound = objLinenItemsExpected[0].CostPerPoundInDollar;
            }

            objLinenItemUpdateHistory.LinenItemID = objItem.ID;
            objLinenItemUpdateHistory.Name = objItem.Name;
            objLinenItemUpdateHistory.Abbreviation = objItem.Abbreviation;
            objLinenItemUpdateHistory.LinenItemCategoryID = objItem.LinenItemCategoryID;
            objLinenItemUpdateHistory.CustomerDivisionID = objItem.CustomerDivisionID;
            objLinenItemUpdateHistory.CustomerID = objItem.CustomerID;

            if (this.initialScan)
            {
                if (string.IsNullOrEmpty(this.txtNotes.Text))
                {
                    objLinenItemUpdateHistory.Notes = "Initial Scan";
                }
                else
                {
                    objLinenItemUpdateHistory.Notes = this.txtNotes.Text.Trim();
                }
            }
            else
            {
                objLinenItemUpdateHistory.Notes = this.txtNotes.Text.Trim();
            }

            objLinenItemUpdateHistory.UnitCostInDollar = objItem.UnitCostInDollar;
            objLinenItemUpdateHistory.AvgCleanPcWeight = avgCleanPCW;
            objLinenItemUpdateHistory.AuditorWeight = auditorWt;
            objLinenItemUpdateHistory.SampleSize = sampleSize;
            objLinenItemUpdateHistory.BillingMethod = billingMethod;
            objLinenItemUpdateHistory.AuditorPrices = auditorPrice;
            objLinenItemUpdateHistory.CostPerPoundInDollar = costPerPound;
            objLinenItemUpdateHistory.CreatedDate = objItem.CreatedDate;
            objLinenItemUpdateHistory.ModifiedDate = objItem.ModifiedDate;
            objLinenItemUpdateHistory.UserID = TenderCareInformationSystemForm.UserID;

            return objLinenItemUpdateHistory;
        }

        /// <summary>
        /// Function to disable controls in view mode.
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void PerformInitialScan()
        {
            List<Entities.LinenItemUpdateHistory> objLinenItemUpdateHistory =
                new List<Entities.LinenItemUpdateHistory>();
            objLinenItemUpdateHistory = BL.LinenItem.LinenItemDataTrackingSelect();

            // Check whether initial scan is already performed
            if ((objLinenItemUpdateHistory != null) && (objLinenItemUpdateHistory.Count > 0))
            {
                MessageBox.Show("This scan has already been run.", "", MessageBoxButtons.OK);

                this.Close();
            }
            else
            {
                // Else add enteries to tracking table for starting the tracking data
                this.initialScan = true;

                List<Entities.LinenItem> objLinenItem =
                    new List<Entities.LinenItem>();
                objLinenItem = BL.LinenItem.LinenItemSelect();

                foreach (Entities.LinenItem item in objLinenItem)
                {
                    Entities.LinenItemUpdateHistory objLinenItemUpdateHistoryInsert =
                        new Entities.LinenItemUpdateHistory();

                    objLinenItemUpdateHistoryInsert = 
                        this.SetValues(objLinenItemUpdateHistoryInsert, item);

                    int id = BL.LinenItem.LinenItemDataTrackingInsert(objLinenItemUpdateHistoryInsert);
                }

                MessageBox.Show("Initial scan completed.");

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    Convert.ToString(Enums.SystemSettingsEnum.InitialScanPerformed)
                    , "1", false);

                this.Close();
            }
        }

        /// <summary>
        /// Function will perform form load settings.
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        private void OnFormLoad()
        {
            // Set caption
            this.Text = Classes.Common.FormCaption(this.caption + "\\" + this.Text);
        }

        #endregion Functions

        #region Form Events

        private void btnInitialScan_Click(object sender, EventArgs e)
        {
            try
            {
                this.PerformInitialScan();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void DataChangeTrackingLinenItemOptionsForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void DataChangeTrackingLinenItemOptionsForm_Load(object sender, EventArgs e)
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

        #endregion Form Events
    }
}