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
    /// ProcessAvgRepresentationOldForm.cs - File name : This class file is the code behind file 
    /// for ProcessAvgRepresentationOldForm, 
    /// which is used to select options for processing % avg variance.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 02-March-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ProcessAvgRepresentationOldForm : Form
    {
        #region Variables

        private DateTime fromDate;
        private DateTime toDate;
        private int customerID = 0;
        private int customerDivisionID = 0;
        private int linenItemCategoryID = 0;
        private int linenItemID = 0;

        #endregion Variables

        #region Constructors

        public ProcessAvgRepresentationOldForm()
        {
            InitializeComponent();
        }

        public ProcessAvgRepresentationOldForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }

        #endregion Constructors

        #region Functions

        public void ResolveCodeSmellIssue()
        {

            if (this.linenItemID == 0) { }
        }

        /// <summary>
        /// Function fills customer combo box when form loads
        /// Created By  : Suvarna S.    Date : 02-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            // Set default dates
            string fromDate = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.PercentVarianceProcessedFromDate), false);

            if (!string.IsNullOrEmpty(fromDate))
            {
                this.dtpFromDate.Value = Convert.ToDateTime(fromDate);
            }

            string toDate = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.PercentVarianceProcessedToDate), false);

            if (!string.IsNullOrEmpty(toDate))
            {
                this.dtpToDate.Value = Convert.ToDateTime(toDate);
            }

            BL.Customer.FillCustomerCombobox(
                this.cboCustomer, true, Enums.SelectAllEnum.All);

            BL.CustomerDivision.FillDivisionCombobox(
                    this.cboDivision, true, Enums.SelectAllEnum.All);

            string div = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.PercentVarianceProcessedDivision), false);

            if (!string.IsNullOrEmpty(div))
            {
                this.cboDivision.SelectedValue = Convert.ToInt32(div);
                this.customerDivisionID = Convert.ToInt32(div);
            }

            //BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
            //    , true, Enums.SelectAllEnum.All
            //    , Convert.ToInt32(this.cboDivision.SelectedValue));
            //BL.LinenItem.FillLinenItemComboboxForSelected(
            //    this.cboLinenItem, true, Enums.SelectAllEnum.All
            //    , this.customerID, this.customerDivisionID, this.linenItemCategoryID);

            this.cboDivision.Enabled = false;
            //this.cboLinenItemCategory.Enabled = false;
            //this.cboLinenItem.Enabled = false;
        }

        /// <summary>
        /// Function generates dataset for values processed and saves into database
        /// Created By  : Suvarna S.    Date : 02-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {
            try
            {
                // Get values
                this.fromDate = this.dtpFromDate.Value;
                this.toDate = this.dtpToDate.Value;

                // Get manifests within daterange
                List<Entities.vwManifestedForPercentileReport> objManifested =
                    new List<Entities.vwManifestedForPercentileReport>();

                if (this.cboCustomer.SelectedIndex == 0)
                {
                    objManifested = BL.OutgoingClean.vwManifestedForPercentileReportSelect(
                        this.fromDate, this.toDate);
                }
                else
                {
                    if (this.cboDivision.SelectedIndex == 0)
                    {
                        objManifested = BL.OutgoingClean.vwManifestedForPercentileReportCustomerwiseSelect(
                        this.fromDate, this.toDate, this.customerID);
                    }
                    else
                    {
                        objManifested = BL.SingleReports.vwManifestedForVarianceReportSelect(
                            this.fromDate, this.toDate, this.customerID, this.customerDivisionID);
                    }
                }

                DataTable dtManifested = Classes.Common.ListToDataTable(objManifested);

                // Generate datatable to send it to report
                DataTable dtManifestedReportData = this.GetDataTableStructure();

                decimal totalNetWtOfItem = 0;
                decimal totalNetWtOfDM = 0;
                double totalQty = 0;
                string preservedDMNumber = string.Empty;

                if ((dtManifested != null) &&
                   (dtManifested.Rows.Count > 0))
                {
                    foreach (DataRow dtRow in dtManifested.Rows)
                    {
                        string dmNumber = Convert.ToString(dtRow["ManifestNumber"]);

                        if (preservedDMNumber != dmNumber)
                        {
                            DataRow[] dtDMs = dtManifested.Select("ManifestNumber = '" + dmNumber + "'");

                            foreach (DataRow dR in dtDMs)
                            {
                                // Get Outoing Clean number for manifest
                                string outgoingCleanNumber = Convert.ToString(dR["OutgoingCleanNumber"]);

                                List<Entities.vwOutgoingCleanLinenItemsProductionLevel> objOutgoingCleanLinenItems =
                                    new List<Entities.vwOutgoingCleanLinenItemsProductionLevel>();

                                // Get  Outoing Clean items
                                //if ((this.cboLinenItem.SelectedIndex == 0)
                                //    || (this.cboLinenItem.SelectedIndex == -1))
                                {
                                    objOutgoingCleanLinenItems =
                                       BL.OutgoingClean.vwOutgoingCleanLinenItemsSelect(
                                       outgoingCleanNumber);
                                }
                                //else
                                //{
                                //    objOutgoingCleanLinenItems =
                                //        BL.OutgoingClean.vwOutgoingCleanLinenItemsSelectSingle(
                                //        outgoingCleanNumber, this.linenItemID);
                                //}

                                DataTable dtLinenItems = Classes.Common.ListToDataTable(objOutgoingCleanLinenItems);

                                // If item exists in DM
                                if (dtLinenItems.Rows.Count > 0)
                                {
                                    foreach (DataRow row in dtLinenItems.Rows)
                                    {
                                        if ((!string.IsNullOrEmpty(Convert.ToString(row["LinenItemID"])))
                                            && (Convert.ToInt32(row["LinenItemID"]) != 0))
                                        {
                                            DataRow[] drFindDM = dtManifestedReportData.Select("LinenItemID = '" +
                                                Convert.ToString(row["LinenItemID"]) + "'");

                                            // If linen item not found add item to dataset, 
                                            // else update existing item values for net wt, qty etc.
                                            if (drFindDM.Length == 0)
                                            {
                                                DataRow dRow = dtManifestedReportData.NewRow();

                                                dRow["ManifestNumber"] = dtRow["ManifestNumber"];
                                                dRow["DeliveryDateTime"] = dtRow["DateTime"];
                                                dRow["DelDate"] = Convert.ToDateTime(dtRow["DateTime"]).ToString("yyyy/MM/dd");
                                                dRow["LinenItemID"] = row["LinenItemID"];
                                                dRow["CartID"] = dtRow["CartID"];

                                                decimal netWet = Convert.ToDecimal(row["NetWeight"]);
                                                dRow["NetWeight"] = Convert.ToDecimal(row["NetWeight"]);
                                                dRow["NetWeightForSum"] = Convert.ToDecimal(row["NetWeight"]);
                                                totalNetWtOfItem = totalNetWtOfItem + Convert.ToDecimal(row["NetWeight"]);

                                                decimal netWt = 0;

                                                if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                                {
                                                    netWt = Convert.ToDecimal(row["NetWeight"]);
                                                }

                                                decimal avgCleanPcWt = 0;

                                                if (!string.IsNullOrEmpty(Convert.ToString(row["AvgCleanPcWeight"])))
                                                {
                                                    avgCleanPcWt = Convert.ToDecimal(row["AvgCleanPcWeight"]);
                                                }

                                                int qty = 0;

                                                if (avgCleanPcWt != 0)
                                                {
                                                    qty = Convert.ToInt32(netWt / avgCleanPcWt);
                                                }

                                                dRow["Quantity"] = qty;

                                                totalQty = totalQty + Convert.ToDouble(row["Quanity"]);

                                                DataRow[] drSelectedDMRecords =
                                                    dtManifested.Select("ManifestNumber = '" + dmNumber + "'");

                                                decimal totNetWt = 0;
                                                decimal itemNetWt = Convert.ToDecimal(row["NetWeight"]);

                                                foreach (DataRow dr in drSelectedDMRecords)
                                                {
                                                    decimal wt = Convert.ToDecimal(dr["NetWeight"]);
                                                    totalNetWtOfDM = totalNetWtOfDM + wt;
                                                    totNetWt = totNetWt + wt;
                                                }

                                                if (totNetWt != 0)
                                                {
                                                    dRow["PercentWtThisDM"] = Math.Round((100 * itemNetWt) / totNetWt, 1);
                                                }
                                                else
                                                {
                                                    dRow["PercentWtThisDM"] = 0;
                                                }
                                                dRow["DMTotalNetWt"] = Math.Round(totNetWt, 0);

                                                dRow["FromDate"] = this.dtpFromDate.Value;
                                                dRow["ToDate"] = this.dtpToDate.Value;

                                                //Added by Ravi K on 06th Dec 2013 to Store the CustomerID 
                                                //when the selected value for the customer combo is set to <All>
                                                if (Convert.ToInt32(this.cboCustomer.SelectedValue) == 0)
                                                {
                                                    //dRow["DivisionID"] = 0;
                                                    dRow["CustomerID"] = dtRow["CustomerID"];
                                                }
                                                else
                                                {
                                                    dRow["CustomerID"] = Convert.ToInt32(this.cboCustomer.SelectedValue);
                                                }

                                                //Added by Ravi K on 06th Dec 2013 to Store the CustomerDivisionID 
                                                //when the selected value for the customer Division combo is set to <All>
                                                if (Convert.ToInt32(this.cboDivision.SelectedValue) == 0)
                                                {
                                                    //dRow["DivisionID"] = 0;
                                                    dRow["DivisionID"] = dtRow["CustomerDivisionID"];
                                                }
                                                else
                                                {
                                                    dRow["DivisionID"] = Convert.ToInt32(this.cboDivision.SelectedValue);
                                                }

                                                dtManifestedReportData.Rows.Add(dRow);

                                                this.InsertEventlog("Manifest Numbers and OCNumbers Pickedup for Baseline Percent Details " +
                                                "are: ManifestNumber: " + dtRow["ManifestNumber"] + "DivisionID: " + dRow["DivisionID"]
                                                + "LinenItem ID: " + Convert.ToString(row["LinenItemID"]) + " Net Weight: "
                                                + Convert.ToDecimal(row["NetWeight"]) + "TotalNet Weight:" + totNetWt +
                                                " Quantity: " + Convert.ToDouble(row["Quanity"]) + " PercentInThisDM: " +
                                                dRow["PercentWtThisDM"] + " avgCleanPcWt : "
                                                + avgCleanPcWt + " PercentVariance: "
                                                + "Not Yet Avbl. at this Point: DMTotalNetWt: " +
                                                dRow["DMTotalNetWt"] + " FromDate: " +
                                                dRow["FromDate"] + " ToDate: " +
                                                dRow["ToDate"] + "Before Else");
                                            }
                                            else
                                            {
                                                drFindDM[0]["NetWeight"] =
                                                    Convert.ToDecimal(drFindDM[0]["NetWeight"]) +
                                                    Convert.ToDecimal(row["NetWeight"]);
                                                drFindDM[0]["NetWeightForSum"] =
                                                    Convert.ToDecimal(drFindDM[0]["NetWeightForSum"]) +
                                                    Convert.ToDecimal(row["NetWeight"]);
                                                totalNetWtOfItem = totalNetWtOfItem +
                                                    Convert.ToDecimal(row["NetWeight"]);

                                                decimal netWt = 0;

                                                if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                                {
                                                    netWt = Convert.ToDecimal(row["NetWeight"]);
                                                }

                                                decimal avgCleanPcWt = 0;

                                                if (!string.IsNullOrEmpty(Convert.ToString(row["AvgCleanPcWeight"])))
                                                {
                                                    avgCleanPcWt = Convert.ToDecimal(row["AvgCleanPcWeight"]);
                                                }

                                                int qty = 0;

                                                if (avgCleanPcWt != 0)
                                                {
                                                    qty = Convert.ToInt32(netWt / avgCleanPcWt);
                                                }

                                                if (!string.IsNullOrEmpty(Convert.ToString(drFindDM[0]["Quantity"])))
                                                {
                                                    drFindDM[0]["Quantity"] = Convert.ToInt32(drFindDM[0]["Quantity"]) + qty;
                                                }
                                                else
                                                {
                                                    drFindDM[0]["Quantity"] = qty;
                                                }

                                                totalQty = totalQty + Convert.ToDouble(row["Quanity"]);

                                                DataRow[] drSelectedDMRecords =
                                                    dtManifested.Select("ManifestNumber = '" + dmNumber + "'");

                                                decimal totNetWt = 0;
                                                decimal itemNetWt = Convert.ToDecimal(row["NetWeight"]);

                                                foreach (DataRow dr in drSelectedDMRecords)
                                                {
                                                    decimal wt = Convert.ToDecimal(dr["NetWeight"]);
                                                    totalNetWtOfDM = totalNetWtOfDM + wt;
                                                    totNetWt = totNetWt + wt;
                                                }

                                                if (totNetWt != 0)
                                                {
                                                    if (!string.IsNullOrEmpty(Convert.ToString(drFindDM[0]["PercentWtThisDM"])))
                                                    {
                                                        drFindDM[0]["PercentWtThisDM"] =
                                                            Convert.ToDecimal(drFindDM[0]["PercentWtThisDM"]) +
                                                            Math.Round((100 * itemNetWt) / totNetWt, 1);
                                                    }
                                                    else
                                                    {
                                                        drFindDM[0]["PercentWtThisDM"] =
                                                            Math.Round((100 * itemNetWt) / totNetWt, 1);
                                                    }
                                                }
                                                else
                                                {
                                                    drFindDM[0]["PercentWtThisDM"] = 0;
                                                }

                                                if (!string.IsNullOrEmpty(Convert.ToString(drFindDM[0]["DMTotalNetWt"])))
                                                {
                                                    drFindDM[0]["DMTotalNetWt"] =
                                                        Convert.ToDecimal(drFindDM[0]["DMTotalNetWt"]) +
                                                        Math.Round(totNetWt, 0);
                                                }
                                                else
                                                {
                                                    drFindDM[0]["DMTotalNetWt"] = Math.Round(totNetWt, 0);
                                                }

                                                this.InsertEventlog("Manifest Numbers and OCNumbers Pickedup for Baseline Percent Details " +
                                                "are: ManifestNumber: " + dmNumber + "LinenItem ID: "
                                                + Convert.ToString(row["LinenItemID"]) + " Net Weight: "
                                                + Convert.ToDecimal(drFindDM[0]["NetWeight"]) + "TotalNet Weight of Item:"
                                                + totalNetWtOfItem + " Quantity: " + Convert.ToDouble(row["Quanity"]) +
                                                " PercentInThisDM: " + drFindDM[0]["PercentWtThisDM"] + " avgCleanPcWt : "
                                                + avgCleanPcWt + " PercentVariance: "
                                                + "Not Yet Avbl. at this Point: DMTotalNetWt: " +
                                                drFindDM[0]["DMTotalNetWt"] + " FromDate: " +
                                                this.dtpFromDate.Value + " ToDate: " +
                                                this.dtpToDate.Value + "In Else");
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        preservedDMNumber = dmNumber;
                    }

                    // Get total net wt for all items.
                    decimal totalNetWtForAllItems = Convert.ToDecimal(dtManifested.Compute("SUM(NetWeight)", ""));

                    // Process dataset for variance values.
                    dtManifestedReportData = this.ProcessDataSet(dtManifestedReportData, totalNetWtForAllItems);

                    // Save generated data into database.
                    this.SaveData(dtManifestedReportData);

                    // Preserve last selected dates
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                        Convert.ToString(Enums.SystemSettingsEnum.PercentVarianceProcessedFromDate)
                        , Convert.ToString(this.dtpFromDate.Value), false);
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                        Convert.ToString(Enums.SystemSettingsEnum.PercentVarianceProcessedToDate)
                        , Convert.ToString(this.dtpToDate.Value), false);
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                    Convert.ToString(Enums.SystemSettingsEnum.PercentVarianceProcessedDivision)
                    , Convert.ToString(this.cboDivision.SelectedValue), false);
                }
                else
                {
                    MessageBox.Show("No records to display");
                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            
        }

        /// <summary>
        /// Function will generate table structure for processed data
        /// Created By  : Suvarna S.    Date : 02-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable structure</returns>
        private DataTable GetDataTableStructure()
        {
            DataTable dtManifestedReportData = new DataTable();

            dtManifestedReportData.Columns.Add("ID");
            dtManifestedReportData.Columns.Add("ManifestNumber");
            dtManifestedReportData.Columns.Add("DeliveryDateTime");
            dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedReportData.Columns.Add("CartID");
            dtManifestedReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedReportData.Columns.Add("NetWeightForSum", typeof(System.Decimal));
            dtManifestedReportData.Columns.Add("Quantity");
            dtManifestedReportData.Columns.Add("PercentWtThisDM");
            dtManifestedReportData.Columns.Add("AvgPercentWt");
            dtManifestedReportData.Columns.Add("PercentVariance");
            dtManifestedReportData.Columns.Add("DMTotalNetWt");
            dtManifestedReportData.Columns.Add("DelDate");
            dtManifestedReportData.Columns.Add("FromDate");
            dtManifestedReportData.Columns.Add("ToDate");
            dtManifestedReportData.Columns.Add("CustomerID");
            dtManifestedReportData.Columns.Add("DivisionID");

            return dtManifestedReportData;
        }

        /// <summary>
        /// Function will process values to save into database
        /// Created By  : Suvarna S.    Date : 02-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtDataToProcess">Datatable to process the values</param>
        /// <param name="allItemTotalNetWt">Total net wt of all 
        /// items to process avg percent wt</param>
        /// <returns>Processed DataTable</returns>
        private DataTable ProcessDataSet(DataTable dtDataToProcess, decimal allItemTotalNetWt)
        {
            foreach (DataRow dtRow in dtDataToProcess.Rows)
            {
                decimal netWt = Convert.ToDecimal(dtRow["NetWeight"]);
                dtRow["AvgPercentWt"] = Math.Round((100 * netWt) / allItemTotalNetWt, 1);
                dtRow["PercentWtThisDM"] = dtRow["PercentWtThisDM"];

                decimal agvPer = Convert.ToDecimal(dtRow["AvgPercentWt"]);

                decimal wtInThisDM = Convert.ToDecimal(dtRow["PercentWtThisDM"]);

                decimal calcualtedValue = 0;

                if (agvPer != 0)
                {
                    calcualtedValue = ((wtInThisDM /agvPer) - 1) * 100;
                }

                if ((!string.IsNullOrEmpty(Convert.ToString(dtRow["NetWeight"])))
                    && (Convert.ToDecimal(dtRow["NetWeight"]) != 0))
                {
                    if (calcualtedValue >= 0)
                    {
                        dtRow["PercentVariance"] = "+" +
                            String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                    }
                    else
                    {
                        dtRow["PercentVariance"] =
                            String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                    }
                }
                else
                {
                    dtRow["PercentVariance"] = "-100";
                }
            }

            return dtDataToProcess;
        }

        /// <summary>
        /// Function will save generated result set into database
        /// Created By  : Suvarna S.    Date : 02-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtDataToProcess">Datatable to save the data to database</param>
        private void SaveData(DataTable dtDataToSave)
        {
            if (dtDataToSave.Rows.Count > 0)
            {
                // Save into database
                foreach (DataRow dtRow in dtDataToSave.Rows)
                {
                    List<Entities.ProcessedAvgRepresentationData> objProcessedAvgRepresentation =
                        new List<Entities.ProcessedAvgRepresentationData>();

                    objProcessedAvgRepresentation =
                        BL.ProcessedAvgRepresentationData.ProcessedAvgRepresentationDataSelect(
                        Convert.ToInt32(dtRow["LinenItemID"]));

                    Entities.ProcessedAvgRepresentationData objProcessedAvgRepresentationData =
                            new Entities.ProcessedAvgRepresentationData();
                    objProcessedAvgRepresentationData.ManifestNumber =
                        Convert.ToString("");
                    objProcessedAvgRepresentationData.DeliveryDateTime =
                        DateTime.Now;

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LinenItemID"])))
                    {
                        objProcessedAvgRepresentationData.CartID =
                            Convert.ToInt32(dtRow["LinenItemID"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.CartID = 0;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["NetWeight"])))
                    {
                        objProcessedAvgRepresentationData.NetWeight =
                            Convert.ToDecimal(dtRow["NetWeight"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.NetWeight = 0;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Quantity"])))
                    {
                        objProcessedAvgRepresentationData.Quantity =
                            Convert.ToInt32(dtRow["Quantity"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.Quantity = 0;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["PercentWtThisDM"])))
                    {
                        objProcessedAvgRepresentationData.PercentWtThisDM =
                            Convert.ToDecimal(dtRow["PercentWtThisDM"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.PercentWtThisDM = 0;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AvgPercentWt"])))
                    {
                        objProcessedAvgRepresentationData.AvgPercentWt =
                            Convert.ToDecimal(dtRow["AvgPercentWt"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.AvgPercentWt = 0;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["PercentVariance"])))
                    {
                        objProcessedAvgRepresentationData.PercentVariance =
                            Convert.ToDecimal(dtRow["PercentVariance"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.PercentVariance = 0;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DMTotalNetWt"])))
                    {
                        objProcessedAvgRepresentationData.DNTotalNetWt =
                            Convert.ToDecimal(dtRow["DMTotalNetWt"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.DNTotalNetWt = 0;
                    }

                    objProcessedAvgRepresentationData.DelDate =
                        DateTime.Now;

                    objProcessedAvgRepresentationData.FromDate = this.dtpFromDate.Value;
                    objProcessedAvgRepresentationData.ToDate = this.dtpToDate.Value;

                    if (Convert.ToInt32(this.cboCustomer.SelectedValue) == 0)
                    {
                        //dRow["DivisionID"] = 0;
                        objProcessedAvgRepresentationData.CustomerID = Convert.ToInt32(dtRow["CustomerID"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.CustomerID = Convert.ToInt32(this.cboCustomer.SelectedValue);
                    }

                    //Added by Ravi K on 06th Dec 2013 to Store the CustomerDivisionID 
                    //when the selected value for the customer Division combo is set to <All>
                    if (Convert.ToInt32(this.cboDivision.SelectedValue) != 1)
                    {
                        objProcessedAvgRepresentationData.CustomerDivisionID = Convert.ToInt32(dtRow["DivisionID"]);
                    }
                    else
                    {
                        objProcessedAvgRepresentationData.CustomerDivisionID = Convert.ToInt32(this.cboDivision.SelectedValue);
                    }
                    //objProcessedAvgRepresentationData.CustomerID = Convert.ToInt32(this.cboCustomer.SelectedValue);
                    
                    //Added by Ravi K to insert the userID on 29th Nov 2013
                    objProcessedAvgRepresentationData.UserID = TenderCareInformationSystemForm.UserID;
                    //objProcessedAvgRepresentationData.LinenItemCategoryID = Convert.ToInt32(this.cboLinenItemCategory.SelectedValue);

                    // If record not exists, insert it else update it.
                    if (objProcessedAvgRepresentation.Count == 0)
                    {
                        BL.ProcessedAvgRepresentationData.ProcessedAvgRepresentationDataInsert(
                            objProcessedAvgRepresentationData);
                    }
                    else
                    {
                        BL.ProcessedAvgRepresentationData.ProcessedAvgRepresentationDataUpdate(
                            objProcessedAvgRepresentationData);
                    }

                    this.InsertEventlog("Baseline Percent Details are: LinenItem ID" + Convert.ToString(dtRow["LinenItemID"]) +
                        "Net Weight: " + objProcessedAvgRepresentationData.NetWeight + "Quantity: "
                        + objProcessedAvgRepresentationData.Quantity + "PercentInThisDM: " +
                        objProcessedAvgRepresentationData.PercentWtThisDM + "AvgPercentWt: "
                        + objProcessedAvgRepresentationData.AvgPercentWt + "PercentVariance: "
                        + objProcessedAvgRepresentationData.PercentVariance + "DMTotalNetWt: " +
                        objProcessedAvgRepresentationData.DNTotalNetWt + "FromDate: " +
                        objProcessedAvgRepresentationData.FromDate + "ToDate: " +
                        objProcessedAvgRepresentationData.ToDate + "Updated/Inserted");
                }
            }
            else
            {
                MessageBox.Show("No records to display");
            }
        }

        /// <summary>
        /// Function makes entry in event log
        /// when the gross wt is greater that tare wt.
        /// Created By  : Ravi K.    Date : 11-Dec-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Outgoing Clean New";
            objEventLog.OperationType = "Create";
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = id;

            BL.EventLog.EventLogInsert(objEventLog);
        }
        #endregion Functions

        #region Events

        private void ProcessAvgRepresentationForm_Load(object sender, EventArgs e)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                this.OnOkClick();

                MessageBox.Show("Done", "", MessageBoxButtons.OK);

                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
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

        private void ProcessAvgRepresentationForm_KeyDown(object sender, KeyEventArgs e)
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

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerID = Convert.ToInt32(this.cboCustomer.SelectedValue);

                if (this.customerID != 0)
                {
                    this.cboDivision.Enabled = true;
                    //BL.CustomerDivision.FillDivisionCombobox(
                    //    this.cboDivision, true, Enums.SelectAllEnum.All);
                    if (this.customerDivisionID != 0)
                    {
                        //this.cboLinenItemCategory.Enabled = true;
                        //BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                        //    , true, Enums.SelectAllEnum.All
                        //    , Convert.ToInt32(this.cboDivision.SelectedValue));
                    }
                    else
                    {
                        //this.cboLinenItemCategory.Enabled = false;
                        //this.cboLinenItemCategory.SelectedIndex = -1;
                        //this.cboLinenItem.Enabled = false;
                        //this.cboLinenItem.SelectedIndex = -1;
                    }
                }
                else
                {
                    BL.CustomerDivision.FillDivisionCombobox(
                        this.cboDivision, true, Enums.SelectAllEnum.All);
                    this.cboDivision.Enabled = false;
                    this.cboDivision.SelectedIndex = 2;
                    //this.cboLinenItemCategory.Enabled = false;
                    //this.cboLinenItemCategory.SelectedIndex = -1;
                    //this.cboLinenItem.Enabled = false;
                    //this.cboLinenItem.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerDivisionID = Convert.ToInt32(this.cboDivision.SelectedValue);

                if (this.customerDivisionID != 0)
                {
                    //this.cboLinenItemCategory.Enabled = true;
                    //BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                    //    , true, Enums.SelectAllEnum.All
                    //    , Convert.ToInt32(this.cboDivision.SelectedValue));
                }
                else
                {
                    //this.cboLinenItemCategory.Enabled = false;
                    //this.cboLinenItemCategory.SelectedIndex = -1;
                    //this.cboLinenItem.Enabled = false;
                    //this.cboLinenItem.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboLinenItemCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                //this.linenItemCategoryID = Convert.ToInt32(this.cboLinenItemCategory.SelectedValue);

                if (this.linenItemCategoryID != 0)
                {
                    //this.cboLinenItem.Enabled = true;
                    //BL.LinenItem.FillLinenItemComboboxForSelected(
                    //    this.cboLinenItem, true, Enums.SelectAllEnum.All
                    //    , this.customerID, this.customerDivisionID, this.linenItemCategoryID);
                }
                else
                {
                    //this.cboLinenItem.Enabled = false;
                    //this.cboLinenItem.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboLinenItem_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                //this.linenItemID = Convert.ToInt32(this.cboLinenItem.SelectedValue);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}