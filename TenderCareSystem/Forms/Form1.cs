using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    public partial class Form1 : Form
    {
        private string fromDate = string.Empty;
        private string toDate = string.Empty;
        private string startTime = string.Empty;
        private string endTime = string.Empty;
        private DataTable dtMultipleDM = new DataTable();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.dtpFromDate.Value = DateTime.Now.AddDays(-1);

            this.cboFromTimeHrs.SelectedIndex = 0;
            this.cboFromTimeMins.SelectedIndex = 0;
            this.cboToTimeHrs.SelectedIndex = 0;
            this.cboToTimeMins.SelectedIndex = 0;




            int fromHourIndex = cboFromTimeHrs.Items.IndexOf("05");
            int toHourIndex = cboToTimeHrs.Items.IndexOf("05");

            cboFromTimeHrs.SelectedIndex = fromHourIndex;
            cboToTimeHrs.SelectedIndex = toHourIndex;
        }

        private void getListOfWrongdata()
        {

            DataTable dtCleanshipping = new DataTable();

            dtCleanshipping = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
                    Convert.ToDateTime(this.toDate), 0, 0);

            DataTable dtPivotCleanShipping = this.CreatePivotTableWithCleanShipping(dtCleanshipping);

            //LIC 
            DataTable dtManifested_new = this.GetManifestedData_new();

            DataTable dtPivotLIC = this.CreatePivotTableWithLIC(dtManifested_new);

            DataTable dtDifferenceRecords = new DataTable();

            foreach (DataRow dr in dtPivotCleanShipping.Rows)
            {
                string csOCN = dr["OutgoingCleanNumber"].ToString();
                decimal csNetWt = VC.ToDecimal(dr["SumNetWeight"].ToString());

                foreach (DataRow drLIC in dtPivotLIC.Rows)
                {
                    if (drLIC["OutgoingCleanNumber"].ToString() == csOCN)
                    {
                        if (csNetWt == VC.ToDecimal(drLIC["SumNetWeight"].ToString()))
                        {
                            // Handle matching records
                        }
                        else
                        {
                            // Handle non-matching records
                            dtDifferenceRecords.Rows.Add(dr.ItemArray); // This line adds the entire row to dtDifferenceRecords
                        }
                    }
                    else
                    {
                        // Handle cases where OutgoingCleanNumbers don't match
                    }
                }



            }
        }

        private DataTable FilterOtherPropertyItems(DataTable dt)
        {
            DataTable dtResult = dt.Clone(); // Clone the structure of the original DataTable

            foreach (DataRow dr in dt.Rows)
            {
                bool isOtherProperty = BL.Manifest.IsOtherPropertyCheckForPhysicalCountEntryMode(dr["OutgoingCleanNumber"].ToString());

                // If the condition is not satisfied (isOtherProperty is false), add the row to the result DataTable
                if (!isOtherProperty)
                {
                    dtResult.ImportRow(dr);
                }
            }

            return dtResult;
        }

        private DataTable FilterMultipleDMForSingleOutgoingClean(DataTable dt)
        {
            DataTable dtResult = dt.Clone(); // Clone the structure of the original DataTable
            DataTable dtResultMultipleDm = new DataTable();

            

            foreach (DataRow dr in dt.Rows)
            {
                bool isOtherProperty = BL.Manifest.CheckMultipleDMNumberForSingleOutgoingCleanNumber(dr["OutgoingCleanNumber"].ToString());

                // If the condition is not satisfied (isOtherProperty is false), add the row to the result DataTable
                if (!isOtherProperty)
                {
                    dtResult.ImportRow(dr);
                }
                else
                {
                    DataTable dtMulDM = new DataTable();
                    dtMulDM = BL.Manifest.GetMultipleDMNumberForSingleOutgoingCleanNumber(dr["OutgoingCleanNumber"].ToString());
                    if (dtMulDM.Rows.Count > 1)
                    {
                        dtResultMultipleDm.Merge(dtMulDM);
                    }
                }
            }

            dgvMultiDM.DataSource = dtResultMultipleDm;

            return dtResult;
        }


        private void getTheFinalDataTable()
        {
            //1. create pivot of both reports
            //2. add same condition 

            #region initialize
            //Initialization
            DataTable dtDifferenceRecords = new DataTable();
            dtDifferenceRecords.Columns.Add("OutgoingCleanNumber", typeof(string));
            dtDifferenceRecords.Columns.Add("SumNetWeight_CS", typeof(decimal));
            dtDifferenceRecords.Columns.Add("SumNetWeight_LIC", typeof(decimal));

            DataTable dtMissingOCN = new DataTable();
            dtMissingOCN.Columns.Add("OutGoingCleanNumber");
            dtMissingOCN.Columns.Add("LIC");
            dtMissingOCN.Columns.Add("CS");
            dtMissingOCN.Columns.Add("NetWt");

            #endregion


            #region Clean shipping data
            //CLEAN SHIPPING
            //region pivot table for Clean shipping
            DataTable dtCleanshipping = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
            Convert.ToDateTime(this.toDate), 0, 0);

            dtCleanshipping = FilterOtherPropertyItems(dtCleanshipping);

            DataTable dtPivotCleanShipping = this.CreatePivotTableWithCleanShipping(dtCleanshipping);

            // Update label of clean shipping
            decimal sumNetWeightCS = dtCleanshipping.AsEnumerable()
           .Sum(row => VC.ToDecimal(row["NetWeight"].ToString()));
            //string formattedValueCS = (sumNetWeightCS / 1000).ToString("N0");
            lblCS.Text = "Clean Shipping Total Net Weight - " + sumNetWeightCS;


            #endregion


            #region Linen Item Category data
            DataTable dtManifested_new = this.GetManifestedData_new();

            #region remove void DM's from LIC report

            dtManifested_new = FilterVoidDMs(dtManifested_new);

            #endregion

            DataTable dtPivotLIC = this.CreatePivotTableWithLIC(dtManifested_new);

            decimal sumNetWeightLIC = dtManifested_new.AsEnumerable()
           .Sum(row => VC.ToDecimal(row["NetWeight"].ToString()));
            string formattedValueLIC = (sumNetWeightLIC / 1000).ToString("N0");
            lblLIC.Text = "LIC Total Net Weight - " + sumNetWeightLIC;

            #endregion


          

            #region Identify the difference and log into table

            foreach (DataRow dr in dtPivotCleanShipping.Rows)
            {
                string csOCN = dr["OutgoingCleanNumber"].ToString();
                decimal csNetWt = VC.ToDecimal(dr["SumNetWeight"].ToString());

                DataRow[] matchingRows = dtPivotLIC.Select("OutgoingCleanNumber = '" + csOCN + "'");

                if (matchingRows.Length == 0)
                {

                    DataRow dtRowMissingOCN = dtMissingOCN.NewRow();
                    dtRowMissingOCN["OutGoingCleanNumber"] = csOCN;
                    dtRowMissingOCN["LIC"] = 0;
                    dtRowMissingOCN["CS"] = 1;
                    dtRowMissingOCN["NetWt"] = csNetWt;
                    dtMissingOCN.Rows.Add(dtRowMissingOCN);

                    if (csNetWt == 0)
                    {

                    }
                    else
                    {
                        // No match found in LIC, add to Difference Records
                        DataRow diffRow = dtDifferenceRecords.NewRow();
                        diffRow["OutgoingCleanNumber"] = csOCN;
                        diffRow["SumNetWeight_CS"] = csNetWt;
                        diffRow["SumNetWeight_LIC"] = 0;
                        // Add values for more columns as needed
                        dtDifferenceRecords.Rows.Add(diffRow);

                        //DataRow newRow = dtDifferenceRecords.NewRow();
                        //newRow.ItemArray = dr.ItemArray; // Copy data from the original row
                        //dtDifferenceRecords.Rows.Add(newRow);

                    }
                }
                else
                {

                  

                    decimal licNetWt = VC.ToDecimal(matchingRows[0]["SumNetWeight"].ToString());

                    decimal csNetWtValue;
                    decimal licNetWtValue;

                    if (decimal.TryParse(csNetWt.ToString().Trim(), out csNetWtValue) &&
                        decimal.TryParse(licNetWt.ToString().Trim(), out licNetWtValue))
                    {
                        if (csNetWtValue != licNetWtValue)
                        {

                            //if (csNetWt.ToString() != licNetWt.ToString())
                            //{
                            //// NetWeights are different, add to Difference Records
                            //DataRow newRow = dtDifferenceRecords.NewRow();
                            //newRow.ItemArray = dr.ItemArray; // Copy data from the original row
                            //dtDifferenceRecords.Rows.Add(newRow);

                            DataRow diffRow = dtDifferenceRecords.NewRow();
                            diffRow["OutgoingCleanNumber"] = csOCN;
                            diffRow["SumNetWeight_CS"] = csNetWt;
                            diffRow["SumNetWeight_LIC"] = licNetWt;
                            // Add values for more columns as needed
                            dtDifferenceRecords.Rows.Add(diffRow);
                        }
                    }
                    else
                    {

                    }
                }
            }


            foreach (DataRow dr in dtPivotLIC.Rows)
            {
                string csOCN = dr["OutgoingCleanNumber"].ToString();
                decimal csNetWt = VC.ToDecimal(dr["SumNetWeight"].ToString());

                DataRow[] matchingRows = dtPivotCleanShipping.Select("OutgoingCleanNumber = '" + csOCN + "'");

                if (matchingRows.Length == 0)
                {

                    DataRow dtRowMissingOCN = dtMissingOCN.NewRow();
                    dtRowMissingOCN["OutGoingCleanNumber"] = csOCN;
                    dtRowMissingOCN["LIC"] = 1;
                    dtRowMissingOCN["CS"] = 0;
                    dtRowMissingOCN["NetWt"] = csNetWt;
                    dtMissingOCN.Rows.Add(dtRowMissingOCN);

                }
               
            }

            this.dgvData.DataSource = dtDifferenceRecords;
            //this.dgvHeaderDetail.DataSource = dtMissingOCN;
            #endregion


            #region List down the data which has isTinyWt enabled and needs to be 0

            DataTable dtDiffWithTinyWt = AddTinyWtInDataTable(dtDifferenceRecords);
            this.dgvHeaderDetail.DataSource = dtDiffWithTinyWt; 
            DataGridViewButtonColumn buttonColumn = new DataGridViewButtonColumn();
            buttonColumn.Name = "ActionColumn";
            buttonColumn.HeaderText = "Action";
            buttonColumn.Text = "Update";
            buttonColumn.UseColumnTextForButtonValue = true;
            dgvHeaderDetail.Columns.Add(buttonColumn);
            


            #endregion






            //commented code

        //    dtDifferenceRecords = FilterMultipleDMForSingleOutgoingClean(dtDifferenceRecords);

        //    decimal sumNetWeightDiffCS = dtDifferenceRecords.AsEnumerable()
        // .Sum(row => VC.ToDecimal(row["SumNetWeight_CS"].ToString()));

        //    decimal sumNetWeightDiffLIC = dtDifferenceRecords.AsEnumerable()
        //.Sum(row => VC.ToDecimal(row["SumNetWeight_LIC"].ToString()));

        //    decimal diffValue = sumNetWeightDiffCS - sumNetWeightDiffLIC;

        //    string formattedValueDiff = (diffValue / 1000).ToString("N0");
        //    lblDiff.Text = "CS - LIC difference for Calculation Missmatch- " + diffValue;

        //    dgvData.DataSource = dtDifferenceRecords;

        //    DataTable dtFinalDataForWrongCalculation = new DataTable();

        //    foreach (DataRow drFinal in dtDifferenceRecords.Rows)
        //    {
        //        DataTable dtTest = BL.Manifest.GetWrongCalculationData(drFinal["OutgoingCleanNumber"].ToString());
        //        dtFinalDataForWrongCalculation.Merge(dtTest);
        //    }
        //    dgvData.DataSource = dtFinalDataForWrongCalculation;

        //    dtDifferenceRecords = FilterMultipleDMForSingleOutgoingClean(dtFinalDataForWrongCalculation);

            //


            // dtDifferenceRecords now contains records where OutgoingCleanNumber or SumNetWeight differs between Clean Shipping and LIC
        }



        private void getListOfWrongdata1()
        {
            DataTable dtCleanshipping = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
                Convert.ToDateTime(this.toDate), 0, 0);

            DataTable dtPivotCleanShipping = this.CreatePivotTableWithCleanShipping(dtCleanshipping);

            // LIC 
            DataTable dtManifested_new = this.GetManifestedData_new();

            DataTable dtPivotLIC = this.CreatePivotTableWithLIC(dtManifested_new);

            DataTable dtDifferenceRecords = dtPivotCleanShipping.Clone(); // Create a clone of dtPivotCleanShipping with the same structure

            foreach (DataRow dr in dtPivotCleanShipping.Rows)
            {
                string csOCN = dr["OutgoingCleanNumber"].ToString();
                decimal csNetWt = VC.ToDecimal(dr["SumNetWeight"].ToString());

                DataRow[] matchingRows = dtPivotLIC.Select("OutgoingCleanNumber = '" + csOCN + "'");


                if (matchingRows.Length == 0)
                {
                    // No match found in LIC, add to Difference Records
                    DataRow newRow = dtDifferenceRecords.NewRow();
                    newRow.ItemArray = dr.ItemArray; // Copy data from the original row
                    dtDifferenceRecords.Rows.Add(newRow);
                }
                else
                {
                    decimal licNetWt = VC.ToDecimal(matchingRows[0]["SumNetWeight"].ToString());

                    if (csNetWt != licNetWt)
                    {
                        // NetWeights are different, add to Difference Records
                        DataRow newRow = dtDifferenceRecords.NewRow();
                        newRow.ItemArray = dr.ItemArray; // Copy data from the original row
                        dtDifferenceRecords.Rows.Add(newRow);
                    }
                }
            }

            // dtDifferenceRecords now contains records where OutgoingCleanNumber or SumNetWeight differs between Clean Shipping and LIC
        }

        //    private void CheckAndProcessDifferenceRecords(DataTable pivotCleanShipping, DataTable pivotLIC, ref DataTable dtDifferenceRecords)
        //    {
        //    foreach (DataRow drCleanShipping in pivotCleanShipping.Rows)
        //    {
        //        string csOCN = drCleanShipping["OutgoingCleanNumber"].ToString();
        //        decimal csNetWt = VC.ToDecimal(drCleanShipping["SumNetWeight"].ToString());

        //        DataRow[] matchingRows = pivotLIC.Select($"OutgoingCleanNumber = '{csOCN}'");

        //        if (matchingRows.Length > 0)
        //        {
        //            decimal licNetWt = VC.ToDecimal(matchingRows[0]["SumNetWeight"].ToString());

        //            if (csNetWt != licNetWt)
        //            {
        //                // Process the difference or add to dtDifferenceRecords
        //                DataRow drDifference = dtDifferenceRecords.NewRow();
        //                drDifference["OutgoingCleanNumber"] = csOCN;
        //                drDifference["SumNetWeight"] = csNetWt;

        //                // Add more values to drDifference if needed
        //                dtDifferenceRecords.Rows.Add(drDifference);
        //            }
        //        }
        //        else
        //        {
        //            // No matching record in LIC, handle accordingly
        //            // Add to dtDifferenceRecords
        //            DataRow drDifference = dtDifferenceRecords.NewRow();
        //            drDifference["OutgoingCleanNumber"] = csOCN;
        //            drDifference["SumNetWeight"] = csNetWt;

        //            // Add more values to drDifference if needed
        //            dtDifferenceRecords.Rows.Add(drDifference);
        //        }
        //    }
        //}

        private DataTable CreatePivotTableWithLIC(DataTable dt)
        {

            DataTable pivotTable = new DataTable();
            pivotTable.Columns.Add("OutgoingCleanNumber", typeof(string));
            pivotTable.Columns.Add("SumNetWeight", typeof(decimal));

            // Perform the pivot operation
            var groupedData = dt.AsEnumerable()
                .GroupBy(row => row.Field<string>("OutgoingCleanNumber"))
                .Select(group => new
                {
                    OutgoingCleanNumber = group.Key,
                    SumNetWeight = group.Sum(row => row.Field<decimal>("NetWeight"))
                });

            // Fill the pivot table with the results
            foreach (var item in groupedData)
            {
                pivotTable.Rows.Add(item.OutgoingCleanNumber, item.SumNetWeight);
            }

            return pivotTable;
        }

        private DataTable CreatePivotTableWithCleanShipping(DataTable dt)
        {

            DataTable pivotTable = new DataTable();
            pivotTable.Columns.Add("OutgoingCleanNumber", typeof(string));
            pivotTable.Columns.Add("SumNetWeight", typeof(decimal));

            // Perform the pivot operation
            //var groupedData = dt.AsEnumerable()
            //    .GroupBy(row => row.Field<string>("OutgoingCleanNumber"))
            //    .Select(group => new
            //    {
            //        OutgoingCleanNumber = group.Key,
            //        SumNetWeight = group.Sum(row => row.Field<decimal>("NetWeight"))
            //    });

                   var groupedData = dt.AsEnumerable()
           .GroupBy(row => row.Field<string>("OutgoingCleanNumber"))
           .Select(group => new
           {
               OutgoingCleanNumber = group.Key,
               SumNetWeight = group.Sum(row =>
               {
                    if (row["NetWeight"] != DBNull.Value)
                    {
                        decimal netWeight;
                        if (decimal.TryParse(row["NetWeight"].ToString(), out netWeight))
                            return netWeight;
                        else
                        {
                            // Log or print the problematic data
                            MessageBox.Show("Invalid NetWeight value: " + row["NetWeight"].ToString());
                            return 0m; // Provide a default value
                        }
                    }
                    else
                    {
                        // Handle DBNull, e.g., return a default value or log the occurrence
                        MessageBox.Show("NetWeight is DBNull");
                        return 0m; // Provide a default value
                    }
                })
            });

            // Fill the pivot table with the results
            foreach (var item in groupedData)
            {
                pivotTable.Rows.Add(item.OutgoingCleanNumber, item.SumNetWeight);
            }

            return pivotTable;
        }



        private DataTable GetManifestedData_new()
        {
            DataTable dtManifested = new DataTable();



            DateTime fromDate1 = this.dtpFromDate.Value;
            DateTime toDate1 = this.dtpToDate.Value;

            dtManifested = BL.OutgoingClean.GetProductionReportForLinenItemCategory(
                fromDate1, toDate1, 0, 0, 0, 0, 0);


            string filterExpression = string.Empty;

            // Create a new DataTable with selected columns
            DataRow[] rowsAllData = dtManifested.Select(filterExpression);


            DataTable dtPPOHByLICAllData = dtManifested.Clone();

            foreach (DataRow row in rowsAllData)
            {
                dtPPOHByLICAllData.ImportRow(row);
            }

            dtManifested = dtPPOHByLICAllData;



            //dtManifested = FilterVoidDMs(dtManifested);

            return dtManifested;
        }

        private DataTable FilterVoidDMs(DataTable dt){

            foreach (DataRow dr in dt.Rows)
            {
                string DMNumber = dr["ManifestNumber"].ToString();
                bool isVoid = BL.Manifest.CheckIsVoidSelectedDM(DMNumber);

              
             
                if (isVoid)
                {
                    dr.Delete();
                    //remove row from datatable
                    
                }
            }

            dt.AcceptChanges();

            return dt;
        }


        private DataTable AddTinyWtInDataTable(DataTable dt)
        {
            try
            {
                dt.Columns.Add("TinyWt");
                dt.Columns.Add("Diff");
                //dt.Columns.Add(new DataGridViewButtonColumn
                //{
                //    Name = "ActionButtonColumn",
                //    HeaderText = "Action",
                //    Text = "Action",
                //    UseColumnTextForButtonValue = true
                //});

                foreach (DataRow dr in dt.Rows)
                {
                    string OCN = dr["OutgoingCleanNumber"].ToString();
                    decimal tinyWt = Convert.ToDecimal(BL.OutgoingClean.GetTinyWeightOfSelectedOCN(OCN));

                    decimal csNetWt = Convert.ToDecimal(dr["SumNetWeight_CS"].ToString());
                    decimal LICNetWt = Convert.ToDecimal(dr["SumNetWeight_LIC"].ToString());

                    decimal diff = LICNetWt - csNetWt;

                    dr["TinyWt"] = tinyWt;
                    dr["Diff"] = diff;


                }

                return dt;
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SetValues();
            getTheFinalDataTable();
        }

        private void SetValues()
        {
            //if (this.caption != "SoilInComplete")
            //{
            this.startTime = this.cboFromTimeHrs.Text.Trim() + ":" +
                this.cboFromTimeMins.Text.Trim();
            this.endTime = this.cboToTimeHrs.Text.Trim() + ":" +
                this.cboToTimeMins.Text.Trim();

            string tempStartTime = string.Empty;
            string tempEndTime = string.Empty;

            string newStartTime = string.Empty;
            string newEndTime = string.Empty;

            // If starttime is greater than 12 hrs then add 12 into it to make 24 hrs clock
            string startHrs = this.cboFromTimeHrs.Text.Trim();

            // Generate new starttime
            newStartTime = startHrs + ":" + this.cboFromTimeMins.Text.Trim();


            // If endtime is greater than 12 hrs then add 12 into it to make 24 hrs clock
            string endHrs = this.cboToTimeHrs.Text.Trim();

            newEndTime = endHrs + ":" + this.cboToTimeMins.Text.Trim();

            // Assign value to from date variable
            if (!string.IsNullOrEmpty(newStartTime))
            {
                this.fromDate = this.dtpFromDate.Value.ToShortDateString() + " " + newStartTime;
                string[] fDate = this.fromDate.Split('/');
                if (fDate[0].Length == 1)
                {
                    this.fromDate = "0" + this.fromDate;
                }
            }
            else
            {
                this.fromDate = this.dtpFromDate.Value.ToShortDateString() + " " + this.startTime;
                string[] fDate = this.fromDate.Split('/');
                if (fDate[0].Length == 1)
                {
                    this.fromDate = "0" + this.fromDate;
                }
            }

            // Assign value to to date variable
            if (!string.IsNullOrEmpty(newEndTime))
            {
                this.toDate = this.dtpToDate.Value.ToShortDateString() + " " + newEndTime;
                string[] tDate = this.toDate.Split('/');

                if (tDate[0].Length == 1)
                {
                    this.toDate = "0" + this.toDate;
                }
            }
            else
            {
                this.toDate = this.dtpToDate.Value.ToShortDateString() + " " + this.endTime;
                string[] tDate = this.toDate.Split('/');

                if (tDate[0].Length == 1)
                {
                    this.toDate = "0" + this.toDate;
                }
            }
        }

        private void cmdNegativeValue_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = BL.Manifest.GetNegativeWeightValuesEntry();

            foreach (DataRow dr in dt.Rows)
            {
                BL.Manifest.UpdateNegativeWeightValuesEntry(VC.ToDecimal(dr["NetWeight"].ToString()), dr["OutgoingCleanNumber"].ToString(), VC.ToInt32(dr["ID"].ToString()));
            }

        }

        private void cmdUpdateWrongValue_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvData.Rows)
            {
                BL.Manifest.UpdateWrongWeightCalculationValuesEntry(VC.ToDecimal(row.Cells["LIC value"].Value.ToString()), row.Cells["OutgoingCleanNumber"].Value.ToString(), row.Cells["ManifestNumber"].Value.ToString());
            }
        }

        private void btnDeleteDuplicate_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvMultiDM.Rows)
            {
                BL.Manifest.DeleteVoidManifestForDuplicateEntries(row.Cells["OutgoingCleanNumber"].Value.ToString(), row.Cells["ManifestNumber"].Value.ToString());

            }
        }

        private void btnOCNHeaderDetail_Click(object sender, EventArgs e)
        {
            DataTable dtFinal = new DataTable();
            dtFinal.Columns.Add("OCN");
            dtFinal.Columns.Add("Client");
            dtFinal.Columns.Add("HeaderNetWt");
            dtFinal.Columns.Add("DetailNetWt");

            DataTable dt = new DataTable();
            dt = BL.OutgoingClean.OutgoingCleanSelectAllForCustomerWithoutEntity(0);

            string columnName = "DateTimeProcessed";

            // Set the filter date
            DateTime filterDate = new DateTime(2024, 1, 1);

            // Use LINQ to filter the DataTable
            var filteredRows = dt.AsEnumerable()
                .Where(row => row.Field<DateTime>(columnName) > filterDate);

            // Create a new DataTable with the filtered rows
            DataTable filteredDataTable = filteredRows.CopyToDataTable();

            filteredDataTable.Columns.Add("DetailSumNetWt");

            foreach (DataRow dr in filteredDataTable.Rows)
            {
                string OCNNumber = dr["OutgoingCleanNumber"].ToString();
                string Client = dr["DeliverToName"].ToString();
                decimal NetWtHeader = Convert.ToDecimal(dr["NetWeight"].ToString());

                DataTable dtDetail = BL.OutgoingClean.getOutgoingCleanLinenItemsForSelectedOCN(OCNNumber);

                decimal NetWtDetail = 0;
                foreach (DataRow drt in dtDetail.Rows)
                {
                    NetWtDetail = NetWtDetail + Convert.ToDecimal(drt["NetWeight"].ToString());
                }

                //if (NetWtHeader != NetWtDetail)
                //{
                    DataRow drFinal = dtFinal.NewRow();
                    drFinal["OCN"] = OCNNumber;
                    drFinal["Client"] = Client;
                    drFinal["HeaderNetWt"] = NetWtHeader;
                    drFinal["DetailNetWt"] = NetWtDetail;

                    dtFinal.Rows.Add(drFinal);
                //}

            }

            this.dgvHeaderDetail.DataSource = dtFinal;

        }

        private void dgvHeaderDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvHeaderDetail.Columns["ActionColumn"].Index)
            {
                string  OCN = (string)dgvHeaderDetail.Rows[e.RowIndex].Cells["OutGoingCleanNumber"].Value;

                BL.OutgoingClean.UpdateTinyWtNetWt(OCN);

                dgvHeaderDetail.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Green;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnHBInsertforCS_Click(object sender, EventArgs e)
        {
            DataTable dt = BL.Cart.GetAllMissingHangerBarInsert();

            foreach (DataRow dr in dt.Rows)
            {

                string outgoingCleanNumber = dr["OutgoingCleanNumber"].ToString();
                string customerId = dr["CustomerID"].ToString();
                string HumanReadableCartID = dr["HumanReadableCartID"].ToString();
                string HangerBarcode = dr["HangerBarcode"].ToString();


                DataTable dtMd = BL.Cart.GetManifestDetailsFromOutGoingCleanNumber(outgoingCleanNumber.Trim());

                if (dtMd.Rows.Count > 0)
                {
                    string transferID = dtMd.Rows[0]["ManifestNumber"].ToString();
                    string DateTime = dtMd.Rows[0]["DateTime"].ToString();
                    string DriverID = dtMd.Rows[0]["DriverID"].ToString();
                    string WeighMasterID = dtMd.Rows[0]["WeighMasterID"].ToString();


                    int location = 2;
                    DateTime date = Convert.ToDateTime(DateTime);
                    string timeHrs = "00";
                    string timeMins = "00";
                    string transferId = transferID;
                    int userId = TenderCareInformationSystemForm.UserID;
                    int weighmasterId = VC.ToInt32(WeighMasterID);
                    int driverId = VC.ToInt32(DriverID);

                    BL.Cart.HangerLocationInsert(HangerBarcode, "", Convert.ToInt32(HumanReadableCartID), location, Convert.ToInt32(customerId), date, timeHrs, timeMins, "",
                        transferId, userId, weighmasterId, driverId, "Outgoing Clean");


                }


            }
        }

        private void btnHBDuplicate_Click(object sender, EventArgs e)
        {
            try { 
            
            
            DataTable dt = BL.Cart.GetAllDuplicateEntriesOfHBLocation();

            foreach (DataRow dr in dt.Rows)
            {
                string transferId = dr["TransferID"].ToString();
                DataTable dtNoHB = BL.Cart.GetAllCleanSHippingEntriesForGivenManifestNumber(transferId);

                foreach (DataRow drChild in dtNoHB.Rows)
                {
                    string HBarcode=drChild["HangerBarcode"].ToString();
                    int CartId = Convert.ToInt32(drChild["HumanReadableCartID"].ToString());

                    BL.Cart.DeleteDuplicateHBLocationEntry(HBarcode, CartId, transferId);
                }

            }
            MessageBox.Show("Duplicate Hanger Barcodes have been successfully deleted.");
         }
            catch (Exception ex)
            {
                // Log the error and show an error message
                Console.WriteLine("An error occurred: "+ex.Message);
                MessageBox.Show("An error occurred while processing duplicate hanger barcodes. Please check the logs for details.");
            }
        }

        




    }
}
