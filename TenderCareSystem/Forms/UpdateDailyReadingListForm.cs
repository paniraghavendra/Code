using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UpdateDailyReadingListForm.cs - File name : This class file is the code behind file 
    /// for UpdateDailyReadingListForm, 
    /// which is used to display the list of daily readings.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 09-Jan-2012
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class UpdateDailyReadingListForm : Form
    {
        #region Private variables

        private string caption = string.Empty;
        private int callOption = 0;
        private int id = 0;
        private int selectedIndex = 0;
        private int utilityID = 0;
        private string utilityName = string.Empty;
        private string unitOfMeasure = string.Empty;
        private int multiplier = 0;
        private bool ascendingFlag = false;
        private int rateFormat = 0;
        private ListSortDirection direction = ListSortDirection.Ascending;
        private Enums.OperationEnum operation;
        private DialogResult drResult;

        #endregion Private variables

        #region Constructors

        public UpdateDailyReadingListForm()
        {
            InitializeComponent();
        }

        public UpdateDailyReadingListForm(string menuName, int callingOption)
        {
            InitializeComponent();
            this.caption = menuName;
            this.callOption = callingOption;
        }

        #endregion Constructors

        #region Public Properties

        public int UtilityID
        {
            set
            {
                this.utilityID = value;
            }
            get
            {
                return this.utilityID;
            }
        }

        public string UtilityName
        {
            set
            {
                this.utilityName = value;
            }
            get
            {
                return this.utilityName;
            }
        }

        #endregion Public Properties

        #region Functions

        /// <summary>
        /// Function sets datagridview column visiblity to false for extra columns.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnVisibility()
        {
            this.dgvDailyReadingList.Columns["ID"].Visible = false;
            this.dgvDailyReadingList.Columns["Name"].Visible = false;
            this.dgvDailyReadingList.Columns["UtilityItemID"].Visible = false;
            this.dgvDailyReadingList.Columns["MeterReading"].Visible = false;
            this.dgvDailyReadingList.Columns["SuppliesOrUtilityFlag"].Visible = false;
            this.dgvDailyReadingList.Columns["UnitOfMeasurement"].Visible = false;
            this.dgvDailyReadingList.Columns["CreatedBy"].Visible = false;
            this.dgvDailyReadingList.Columns["CreatedDate"].Visible = false;
            this.dgvDailyReadingList.Columns["ModifiedBy"].Visible = false;
            this.dgvDailyReadingList.Columns["ModifiedDate"].Visible = false;

            if (this.callOption == 0)
            {
                this.dgvDailyReadingList.Columns["TimeDifference"].Visible = false;
                this.dgvDailyReadingList.Columns["Unit"].Visible = false;
            }

            switch (this.rateFormat)
            {
                case 1:
                    this.dgvDailyReadingList.Columns["RateFormat2"].Visible = false;
                    this.dgvDailyReadingList.Columns["RateFormat3"].Visible = false;
                    break;

                case 2:
                     this.dgvDailyReadingList.Columns["RateFormat1"].Visible = false;
                     this.dgvDailyReadingList.Columns["RateFormat3"].Visible = false;
                    break;

                case 3:
                    this.dgvDailyReadingList.Columns["RateFormat1"].Visible = false;
                    this.dgvDailyReadingList.Columns["RateFormat2"].Visible = false;
                    break;

                default:
                    this.dgvDailyReadingList.Columns["RateFormat2"].Visible = false;
                    this.dgvDailyReadingList.Columns["RateFormat3"].Visible = false;
                    break;
            }
        }

        /// <summary>
        /// Function sets datagridview column data value types.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnValueTypes()
        {
            this.dgvDailyReadingList.Columns["Reading"].DefaultCellStyle.Format = "###,###";
            this.dgvDailyReadingList.Columns["ActualReading"].DefaultCellStyle.Format = "###,###";
            this.dgvDailyReadingList.Columns["TimeDifference"].DefaultCellStyle.Format = "#.##";
            this.dgvDailyReadingList.Columns["RateFormat1"].DefaultCellStyle.Format = "#,##";
            this.dgvDailyReadingList.Columns["RateFormat2"].DefaultCellStyle.Format = "N1";
            this.dgvDailyReadingList.Columns["RateFormat3"].DefaultCellStyle.Format = "N2";
            this.dgvDailyReadingList.Columns["Unit"].DefaultCellStyle.Format = "#,##";
        }

        /// <summary>
        /// Function sets datagridview column data text alignment
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnTextAlignment()
        {
            this.dgvDailyReadingList.Columns["Reading"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDailyReadingList.Columns["Reading"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDailyReadingList.Columns["RateFormat1"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDailyReadingList.Columns["RateFormat1"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDailyReadingList.Columns["RateFormat2"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDailyReadingList.Columns["RateFormat2"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDailyReadingList.Columns["RateFormat3"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDailyReadingList.Columns["RateFormat3"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDailyReadingList.Columns["ActualReading"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDailyReadingList.Columns["ActualReading"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDailyReadingList.Columns["TimeDifference"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDailyReadingList.Columns["TimeDifference"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDailyReadingList.Columns["Unit"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDailyReadingList.Columns["Unit"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function sets datagridview column width.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnWidth()
        {
            if (this.callOption != 0)
            {
                this.dgvDailyReadingList.Columns["Name"].Width =
                    ((this.dgvDailyReadingList.Width * 20) / 100);
                this.dgvDailyReadingList.Columns["Datetime"].Width =
                    ((this.dgvDailyReadingList.Width * 12) / 100);
                this.dgvDailyReadingList.Columns["Reading"].Width =
                    ((this.dgvDailyReadingList.Width * 15) / 100);
                this.dgvDailyReadingList.Columns["CreatedUser"].Width =
                    ((this.dgvDailyReadingList.Width * 20) / 100);
                this.dgvDailyReadingList.Columns["ActualReading"].Width =
                    ((this.dgvDailyReadingList.Width * 14) / 100);
                this.dgvDailyReadingList.Columns["TimeDifference"].Width =
                    ((this.dgvDailyReadingList.Width * 15) / 100);
                this.dgvDailyReadingList.Columns["RateFormat1"].Width =
                    ((this.dgvDailyReadingList.Width * 10) / 100);
                this.dgvDailyReadingList.Columns["RateFormat2"].Width =
                   ((this.dgvDailyReadingList.Width * 10) / 100);
                this.dgvDailyReadingList.Columns["RateFormat3"].Width =
                   ((this.dgvDailyReadingList.Width * 10) / 100);
                this.dgvDailyReadingList.Columns["Unit"].Width =
                   ((this.dgvDailyReadingList.Width * 12) / 100);
            }
            else
            {
                this.dgvDailyReadingList.Columns["Name"].Width =
                    ((this.dgvDailyReadingList.Width * 30) / 100);
                this.dgvDailyReadingList.Columns["Datetime"].Width =
                    ((this.dgvDailyReadingList.Width * 14) / 100);
                this.dgvDailyReadingList.Columns["Reading"].Width =
                    ((this.dgvDailyReadingList.Width * 17) / 100);
                this.dgvDailyReadingList.Columns["CreatedUser"].Width =
                    ((this.dgvDailyReadingList.Width * 20) / 100);
                this.dgvDailyReadingList.Columns["ActualReading"].Width =
                    ((this.dgvDailyReadingList.Width * 16) / 100);                
                this.dgvDailyReadingList.Columns["RateFormat1"].Width =
                    ((this.dgvDailyReadingList.Width * 16) / 100);
                this.dgvDailyReadingList.Columns["RateFormat2"].Width =
                   ((this.dgvDailyReadingList.Width * 16) / 100);
                this.dgvDailyReadingList.Columns["RateFormat3"].Width =
                   ((this.dgvDailyReadingList.Width * 16) / 100);
                this.dgvDailyReadingList.Columns["AdjustmentOrUsage"].Width =
                   ((this.dgvDailyReadingList.Width * 12) / 100);                
            }
        }

        /// <summary>
        /// Function will perform grid settings.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.SetColumnVisibility();
            this.SetColumnValueTypes();
            this.SetColumnTextAlignment();
            this.SetColumnWidth();

            if (this.dgvDailyReadingList.Rows.Count > 0)
            {
                if (this.operation == Enums.OperationEnum.Edit)
                {
                    this.dgvDailyReadingList.Rows[this.selectedIndex].Selected = true;
                    this.dgvDailyReadingList.Rows[this.selectedIndex].Cells["Datetime"].Selected = true;
                }
                else
                {
                    //if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    //{
                    //    this.dgvDailyReadingList.Rows[0].Selected = true;
                    //    this.dgvDailyReadingList.Rows[0].Cells["Datetime"].Selected = true;
                    //}
                    //else
                    {
                        this.dgvDailyReadingList.Rows[this.selectedIndex].Selected = true;
                        this.dgvDailyReadingList.Rows[this.selectedIndex].Cells["Datetime"].Selected = true;
                    }
                }
            }
        }
       
        /// <summary>
        /// Funtion does datagridview cell mouse click action.
        /// Created By  : Suvarna S.    Date : 16-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void PerformManifestsListCellMouseClick(int columnIndex)
        {
            this.dgvDailyReadingList.Columns[columnIndex].SortMode =
                        DataGridViewColumnSortMode.Programmatic;

            if (!this.ascendingFlag)
            {
                this.FillGrid(false);
                this.ascendingFlag = true;
            }
            else
            {
                this.FillGrid(true);
                this.ascendingFlag = false;
            }
        }

        /// <summary>
        /// Funtion adds values to datagridview column based on rate format selecected.
        /// Created By  : Suvarna S.    Date : 20-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void PerformForRateFormatOne(DataGridViewRow dgvRow, double actualReading)
        {
            dgvRow.Cells["RateFormat1"].Value =
                                Convert.ToString((actualReading * this.multiplier)
                                / (Convert.ToDouble(dgvRow.Cells["TimeDifference"].Value)));

            bool isNumber = Classes.Common.IsNumber(Convert.ToString(dgvRow.Cells["RateFormat1"].Value));

            if (isNumber)
            {
                int reading = Classes.VC.ToInt32(Math.Round(
                        Convert.ToDecimal(dgvRow.Cells["RateFormat1"].Value)));

                dgvRow.Cells["RateFormat1"].Value = reading;
            }
        }

        /// <summary>
        /// Funtion adds values to datagridview column based on rate format selecected.
        /// Created By  : Suvarna S.    Date : 20-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void PerformForRateFormatTwo(DataGridViewRow dgvRow, double actualReading)
        {
            dgvRow.Cells["RateFormat2"].Value =
                                Convert.ToString((actualReading * this.multiplier)
                                / (Convert.ToDouble(dgvRow.Cells["TimeDifference"].Value)));

            bool isNumber = Classes.Common.IsNumber(
                Convert.ToString(dgvRow.Cells["RateFormat2"].Value));

            if (isNumber)
            {
                if (Convert.ToString(dgvRow.Cells["RateFormat2"].Value).Contains('.'))
                {
                    string[] rate = Convert.ToString(dgvRow.Cells["RateFormat2"].Value).Split('.');

                    decimal newRate = 0;
                    string finalRate = string.Empty;

                    if (rate[1].Length > 1)
                    {
                        newRate = Convert.ToDecimal(rate[0] + "." + rate[1].Substring(0, 1));
                    }
                    else
                    {
                        newRate = Convert.ToDecimal(rate[0] + ".0");
                    }

                    dgvRow.Cells["RateFormat2"].Value = newRate;
                }
                else
                {
                    decimal newRate = 0;

                    if (Convert.ToDecimal(dgvRow.Cells["RateFormat2"].Value) > 0)
                    {
                        newRate = Convert.ToDecimal( dgvRow.Cells["RateFormat2"].Value + ".0");
                    }
                    else
                    {
                        newRate = Convert.ToDecimal("0.0");
                    }

                    dgvRow.Cells["RateFormat2"].Value = newRate;
                }
            }
        }

        /// <summary>
        /// Funtion adds values to datagridview column based on rate format selecected.
        /// Created By  : Suvarna S.    Date : 20-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void PerformForRateFormatThree(DataGridViewRow dgvRow, double actualReading)
        {
            dgvRow.Cells["RateFormat3"].Value =
                                Convert.ToString((actualReading * this.multiplier)
                                / (Convert.ToDouble(dgvRow.Cells["TimeDifference"].Value)));

            bool isNumber = Classes.Common.IsNumber(Convert.ToString(dgvRow.Cells["RateFormat3"].Value));

            if (isNumber)
            {
                if (Convert.ToString(dgvRow.Cells["RateFormat3"].Value).Contains('.'))
                {
                    string[] rate = Convert.ToString(dgvRow.Cells["RateFormat3"].Value).Split('.');

                    decimal newRate = 0;
                    string finalRate = string.Empty;

                    if (rate[1].Length > 2)
                    {
                        newRate = Convert.ToDecimal(rate[0] + "." + rate[1].Substring(0, 2));
                    }
                    else if (rate[1].Length == 1)
                    {
                        newRate = Convert.ToDecimal(rate[0] + "." + rate[1].Substring(0, 1) + "0");
                    }
                    else
                    {
                        newRate = Convert.ToDecimal(rate[0] + ".00");
                    }

                    finalRate = newRate.ToString("N2");

                    dgvRow.Cells["RateFormat3"].Value = finalRate;
                }
                else
                {
                    decimal newRate = 0;

                    if (Convert.ToDecimal(dgvRow.Cells["RateFormat3"].Value) > 0)
                    {
                        newRate = Convert.ToDecimal(dgvRow.Cells["RateFormat3"].Value + ".00");
                    }
                    else
                    {
                        newRate = Convert.ToDecimal("0.00");
                    }

                    dgvRow.Cells["RateFormat3"].Value = newRate;
                }
            }
        }

        /// <summary>
        /// Funtion will get actual reading, timer difference from datagridview column and 
        /// mulitplier form database and calculate rate per unit
        /// Created By  : Suvarna S.    Date : 16-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void CalculateRatePerUnit()
        {
            foreach (DataGridViewRow dgvRow in this.dgvDailyReadingList.Rows)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["ActualReading"].Value)))
                {
                    double actualReading = 0;

                    if (Convert.ToString(dgvRow.Cells["ActualReading"].Value) != "-")
                    {
                        actualReading = Convert.ToDouble(dgvRow.Cells["ActualReading"].Value);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["TimeDifference"].Value)))
                    {
                        switch (this.rateFormat)
                        {
                            case 1:
                                this.PerformForRateFormatOne(dgvRow, actualReading);
                                break;

                            case 2:
                                this.PerformForRateFormatTwo(dgvRow, actualReading);
                                break;

                            case 3:
                                this.PerformForRateFormatThree(dgvRow, actualReading);
                                break;

                            default:
                                this.PerformForRateFormatTwo(dgvRow, actualReading);
                                break;
                        }
                    }

                    dgvRow.Cells["Unit"].Value = actualReading * this.multiplier;
                }

                if (this.operation == Enums.OperationEnum.Create)
                {
                    if (Convert.ToInt32(dgvRow.Cells["ID"].Value) == this.id)
                    {
                        this.selectedIndex = Convert.ToInt32(dgvRow.Index);
                    }
                }
            }
        }

        /// <summary>
        /// Function will remove rows from grid having 0 reading
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void RemoveZeroReading()
        {
            for (int rowCount = 0; rowCount <= this.dgvDailyReadingList.Rows.Count - 1;
               rowCount++)
            {
                if (this.callOption != 0)
                {
                    if (this.dgvDailyReadingList.Rows.Count > 1)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(
                            this.dgvDailyReadingList.Rows[rowCount].Cells["ActualReading"].Value)))
                        {
                            if (Convert.ToString(this.dgvDailyReadingList.Rows[rowCount].
                                Cells["ActualReading"].Value) != "-")
                            {
                                if (Convert.ToInt32(this.dgvDailyReadingList.Rows[rowCount].
                                    Cells["ActualReading"].Value) == 0)
                                {
                                    if (rowCount != this.dgvDailyReadingList.Rows.Count - 1)
                                    {
                                        this.dgvDailyReadingList.Rows.RemoveAt(rowCount);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Function will calculate actual reading from existing row and current row.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetActualReading()
        {
            for (int rowCount = 0; rowCount <= this.dgvDailyReadingList.Rows.Count - 1; rowCount++)
            {
                if (rowCount < this.dgvDailyReadingList.Rows.Count - 1)
                {
                    DataGridViewRow currentRow = this.dgvDailyReadingList.Rows[rowCount];
                    DataGridViewRow nextRow = this.dgvDailyReadingList.Rows[rowCount + 1];

                    int reading = Classes.VC.ToInt32(
                        Math.Round(Convert.ToDecimal(currentRow.Cells["Reading"].Value)));
                    int existingReading = Classes.VC.ToInt32(
                        Math.Round(Convert.ToDecimal(nextRow.Cells["Reading"].Value)));

                    if (this.dgvDailyReadingList.Rows.Count >= 2)
                    {
                        int netReading = 0;

                        if (this.callOption == 0)
                        {
                            netReading = existingReading - reading;
                        }
                        else
                        {
                            netReading = reading - existingReading;
                        }

                        if (netReading != 0)
                        {
                            currentRow.Cells["ActualReading"].Value =
                            netReading;
                        }
                        else
                        {
                            currentRow.Cells["ActualReading"].Value =
                            "-";
                        }
                    }
                    else
                    {
                        currentRow.Cells["ActualReading"].Value =
                            "-";
                    }
                }
            }
        }

        /// <summary>
        /// Function will calculate time difference from existing row and current row.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetTimeDifference()
        {
            for (int rowCount = 0; rowCount <= this.dgvDailyReadingList.Rows.Count - 1;
                rowCount++)
            {
                if (rowCount < this.dgvDailyReadingList.Rows.Count - 1)
                {
                    DataGridViewRow currentRow = this.dgvDailyReadingList.Rows[rowCount];
                    DataGridViewRow nextRow = this.dgvDailyReadingList.Rows[rowCount + 1];

                    string currentTime = Convert.ToString(currentRow.Cells["DateTime"].Value);
                    string nextTime = Convert.ToString(nextRow.Cells["DateTime"].Value);

                    TimeSpan span = Convert.ToDateTime(currentTime).Subtract(
                        Convert.ToDateTime(nextTime));
                    decimal days = (((span.Days) * 24) * 60) * 1;
                    decimal hrs = ((span.Hours) * 60) * 1;
                    decimal mins = span.Minutes * 1;

                    decimal totalMins = days + hrs + mins;

                    decimal totalHrs = (totalMins / 60);

                    string totalHours = string.Format("{0:n2}", totalHrs);

                    this.dgvDailyReadingList.Rows
                        [rowCount].Cells["TimeDifference"].Value =
                        totalHours;
                }
            }
        }

        /// <summary>
        /// Function will sort grid on datetime
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SortGrid()
        {
            // After all manipulations sort grid in desc order
            DataGridViewColumn newColumn = this.dgvDailyReadingList.Columns["DateTime"];

            ListSortDirection direction = ListSortDirection.Descending;

            this.dgvDailyReadingList.Sort(newColumn, direction);

            newColumn.HeaderCell.SortGlyphDirection =
                direction == ListSortDirection.Descending ?
                SortOrder.Descending : SortOrder.Descending;

            if (this.dgvDailyReadingList.Rows.Count > 0)
            {
                this.dgvDailyReadingList.Rows[0].Cells["Reading"].Selected = true;
            }
        }

        /// <summary>
        /// Function will get data from data base and fill grid.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid(bool seq)
        {
            // Clear all rows from datagridview
            this.dgvDailyReadingList.Rows.Clear();

            // Get data from database selected utility
            DataTable dtDailyReading = new DataTable();
            dtDailyReading = BL.UtilityItemDailyReading.UtilityItemDailyReadingSelectSingle(
                this.callOption, this.utilityID);

            if ((dtDailyReading != null) && (dtDailyReading.Rows.Count > 0))
            {
                foreach (DataRow dtRow in dtDailyReading.Rows)
                {
                    this.dgvDailyReadingList.Rows.Add();

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                    {
                        this.dgvDailyReadingList.Rows
                            [this.dgvDailyReadingList.Rows.Count - 1].Cells["ID"].Value =
                            Convert.ToString(dtRow["ID"]);

                        //if (this.operation == Enums.OperationEnum.Create)
                        //{
                        //    if (Convert.ToInt32(dtRow["ID"]) == this.id)
                        //    {
                        //        this.selectedIndex = Convert.ToInt32(
                        //            this.dgvDailyReadingList.Rows
                        //            [this.dgvDailyReadingList.Rows.Count - 1].Index);
                        //    }
                        //}
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["UtilityItemID"])))
                    {
                        this.dgvDailyReadingList.Rows
                            [this.dgvDailyReadingList.Rows.Count - 1].Cells["UtilityItemID"].Value =
                            Convert.ToString(dtRow["UtilityItemID"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Name"])))
                    {
                        this.dgvDailyReadingList.Rows
                            [this.dgvDailyReadingList.Rows.Count - 1].Cells["Name"].Value =
                            Convert.ToString(dtRow["Name"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["UnitOfMeasurement"])))
                    {
                        this.dgvDailyReadingList.Rows
                            [this.dgvDailyReadingList.Rows.Count - 1].Cells["UnitOfMeasurement"].Value =
                            Convert.ToString(dtRow["UnitOfMeasurement"]);
                    }

                    if (this.callOption == 1)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Datetime"])))
                        {
                            string dtReadingDate = Convert.ToString(
                                Convert.ToDateTime(dtRow["Datetime"]).ToString("MM/dd/yyyy"));
                            int hrsTemp = Convert.ToInt32(dtRow["Hrs"]);
                            int minsTemp = Convert.ToInt32(dtRow["Mins"]);
                            string amPmTemp = Convert.ToString(dtRow["AmPm"]);

                            string dtNewReadingDate = string.Empty;

                            dtNewReadingDate = Convert.ToString(dtReadingDate);

                            if (hrsTemp < 10)
                            {
                                dtNewReadingDate = dtNewReadingDate + " 0" + hrsTemp;
                            }
                            else
                            {
                                dtNewReadingDate = dtNewReadingDate + " " + hrsTemp;
                            }

                            if (minsTemp < 10)
                            {
                                dtNewReadingDate = dtNewReadingDate + ":0" + minsTemp;
                            }
                            else
                            {
                                dtNewReadingDate = dtNewReadingDate + ":" + minsTemp;
                            }

                            this.dgvDailyReadingList.Rows
                                           [this.dgvDailyReadingList.Rows.Count - 1].Cells["Datetime"].Value =
                                           Convert.ToDateTime(dtNewReadingDate).ToString("yyyy/MM/dd " +
                                           "HH:mm");
                        }
                    }
                    else
                    {
                        this.dgvDailyReadingList.Rows
                            [this.dgvDailyReadingList.Rows.Count - 1].Cells["Datetime"].Value =
                            Convert.ToString(
                                Convert.ToDateTime(dtRow["Datetime"]).ToString("yyyy/MM/dd"));
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Reading"])))
                    {
                        int reading = Classes.VC.ToInt32(Math.Round(Convert.ToDecimal(dtRow["Reading"])));

                        this.dgvDailyReadingList.Rows
                            [this.dgvDailyReadingList.Rows.Count - 1].Cells["Reading"].Value = reading;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedUser"])))
                    {
                        this.dgvDailyReadingList.Rows
                            [this.dgvDailyReadingList.Rows.Count - 1].Cells["CreatedUser"].Value =
                            Convert.ToString(dtRow["CreatedUser"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Reading"])))
                    {
                        int reading = Classes.VC.ToInt32(Math.Round(Convert.ToDecimal(dtRow["Reading"])));
                        int existingReading = 0;

                        if (this.dgvDailyReadingList.Rows.Count >= 2)
                        {
                            existingReading = Convert.ToInt32(this.dgvDailyReadingList.Rows
                                [this.dgvDailyReadingList.Rows.Count - 2].Cells["Reading"].Value);

                            int netReading = reading - existingReading;

                            if (netReading != 0)
                            {
                                this.dgvDailyReadingList.Rows
                                [this.dgvDailyReadingList.Rows.Count - 1].Cells["ActualReading"].Value =
                                reading - existingReading;
                            }
                            else
                            {
                                this.dgvDailyReadingList.Rows
                                [this.dgvDailyReadingList.Rows.Count - 1].Cells["ActualReading"].Value =
                                0;
                            }
                        }
                        else
                        {
                            this.dgvDailyReadingList.Rows
                                [this.dgvDailyReadingList.Rows.Count - 1].Cells["ActualReading"].Value =
                                0;
                        }
                    }

                    if (this.callOption == 0)
                    {
                        if (!Convert.ToBoolean(dtRow["UsageOrAdjustment"]))
                        {
                            this.dgvDailyReadingList.Rows
                                [this.dgvDailyReadingList.Rows.Count - 1].Cells["AdjustmentOrUsage"].Value =
                                "Usage";
                        }
                        else
                        {
                            this.dgvDailyReadingList.Rows
                                [this.dgvDailyReadingList.Rows.Count - 1].Cells["AdjustmentOrUsage"].Value =
                                "Adjustment";
                        }
                    }
                }
            }

            // Sort grid in desc order based on date time
            this.SortGrid();            
           
            // Set Actual reading
            this.SetActualReading();           

            // Remove rows having 0 reading
            this.RemoveZeroReading();           

            // Set Time differene
            this.SetTimeDifference();

            // Calculate rate per unit
            this.CalculateRatePerUnit();

            this.SetGrid();
        }

        /// <summary>
        /// Function will add columns to datagridview when form loads.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void AddColumnsToDataGridView()
        {
            if (this.callOption == 0)
            {
                this.dgvDailyReadingList.Columns.Add("CreatedUser", "User");
                this.dgvDailyReadingList.Columns.Add("Datetime", "Date");
                this.dgvDailyReadingList.Columns.Add("TimeDifference", "Elapsed Time");
                this.dgvDailyReadingList.Columns.Add("Reading", "Inventory Level");
                this.dgvDailyReadingList.Columns.Add("ActualReading", "Usage");
                this.dgvDailyReadingList.Columns.Add("RateFormat1", "Rate");
                this.dgvDailyReadingList.Columns.Add("RateFormat2", "Rate");
                this.dgvDailyReadingList.Columns.Add("RateFormat3", "Rate");
                this.dgvDailyReadingList.Columns.Add("AdjustmentOrUsage", "");
                this.dgvDailyReadingList.Columns.Add("UnitOfMeasurement", "UoM");
                this.dgvDailyReadingList.Columns.Add("Name", "Name");
                this.dgvDailyReadingList.Columns.Add("ID", "ID");
                this.dgvDailyReadingList.Columns.Add("UtilityItemID", "Supply Item ID");
                this.dgvDailyReadingList.Columns.Add("MeterReading", "Reading");
                this.dgvDailyReadingList.Columns.Add("SuppliesOrUtilityFlag", "SuppliesOrUtilityFlag");
                this.dgvDailyReadingList.Columns.Add("CreatedBy", "Created By");
                this.dgvDailyReadingList.Columns.Add("CreatedDate", "Created Date");
                this.dgvDailyReadingList.Columns.Add("ModifiedBy", "Modified By");
                this.dgvDailyReadingList.Columns.Add("ModifiedDate", "Modified Date");
                this.dgvDailyReadingList.Columns.Add("Unit", "Unit");
            }
            else
            {
                this.dgvDailyReadingList.Columns.Add("CreatedUser", "User");
                this.dgvDailyReadingList.Columns.Add("Datetime", "Datetime");
                this.dgvDailyReadingList.Columns.Add("TimeDifference", "Elapsed Time");
                this.dgvDailyReadingList.Columns.Add("Reading", "Meter Reading");
                this.dgvDailyReadingList.Columns.Add("ActualReading", "Net Change");
                this.dgvDailyReadingList.Columns.Add("Unit", "Unit");
                this.dgvDailyReadingList.Columns.Add("RateFormat1", "Rate");
                this.dgvDailyReadingList.Columns.Add("RateFormat2", "Rate");
                this.dgvDailyReadingList.Columns.Add("RateFormat3", "Rate");
                this.dgvDailyReadingList.Columns.Add("UnitOfMeasurement", "UoM");
                this.dgvDailyReadingList.Columns.Add("Name", "Name");
                this.dgvDailyReadingList.Columns.Add("ID", "ID");
                this.dgvDailyReadingList.Columns.Add("UtilityItemID", "Supply Item ID");
                this.dgvDailyReadingList.Columns.Add("MeterReading", "Reading");
                this.dgvDailyReadingList.Columns.Add("SuppliesOrUtilityFlag", "SuppliesOrUtilityFlag");
                this.dgvDailyReadingList.Columns.Add("CreatedBy", "Created By");
                this.dgvDailyReadingList.Columns.Add("CreatedDate", "Created Date");
                this.dgvDailyReadingList.Columns.Add("ModifiedBy", "Modified By");
                this.dgvDailyReadingList.Columns.Add("ModifiedDate", "Modified Date");
            }
        }

        /// <summary>
        /// Function will perform form load settings.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            // Add columns to datagridview
            this.AddColumnsToDataGridView();

            // Get unit of measurement and multiplier
            List<Entities.UtilityItem> objDailyReading = 
                BL.UtilityItem.UtilityItemSelectSingleID(this.utilityID);

            if (objDailyReading != null)
            {
                DataTable dtDailyReading = new DataTable();
                dtDailyReading = Classes.Common.ListToDataTable(objDailyReading);

                if ((dtDailyReading != null) && (dtDailyReading.Rows.Count > 0))
                {
                    if (!string.IsNullOrEmpty(
                        Convert.ToString(dtDailyReading.Rows[0]["UnitOfMeasurement"])))
                    {
                        lblUtilityName.Text = this.utilityName + " - " + 
                            dtDailyReading.Rows[0]["UnitOfMeasurement"];
                        this.unitOfMeasure = Convert.ToString(
                            dtDailyReading.Rows[0]["UnitOfMeasurement"]);
                    }
                    else
                    {
                        lblUtilityName.Text = string.Empty;
                    }

                    if (!string.IsNullOrEmpty(
                        Convert.ToString(dtDailyReading.Rows[0]["RateColumnHeading"])))
                    {
                        this.dgvDailyReadingList.Columns["RateFormat1"].HeaderText =
                            Convert.ToString(dtDailyReading.Rows[0]["RateColumnHeading"]);
                        this.dgvDailyReadingList.Columns["RateFormat2"].HeaderText =
                            Convert.ToString(dtDailyReading.Rows[0]["RateColumnHeading"]);
                        this.dgvDailyReadingList.Columns["RateFormat3"].HeaderText =
                            Convert.ToString(dtDailyReading.Rows[0]["RateColumnHeading"]);
                        this.dgvDailyReadingList.Columns["Unit"].HeaderText =
                            Convert.ToString(dtDailyReading.Rows[0]["Unit"]);
                    }

                    if (!string.IsNullOrEmpty(
                        Convert.ToString(dtDailyReading.Rows[0]["Multiplier"])))
                    {
                        this.multiplier =
                             Convert.ToInt32(dtDailyReading.Rows[0]["Multiplier"]);

                        if (!string.IsNullOrEmpty(Convert.ToString(dtDailyReading.Rows[0]["RateFormat"])))
                        {
                            string rateF = Convert.ToString(dtDailyReading.Rows[0]["RateFormat"]);

                            switch (rateF)
                            {
                                case "1":
                                    this.rateFormat = 1;
                                    break;

                                case ".1":
                                    this.rateFormat = 2;
                                    break;

                                case ".01":
                                    this.rateFormat = 3;
                                    break;

                                default:
                                    break;
                            }
                        }
                    }
                }
                else
                {
                    this.lblUtilityName.Text = string.Empty;
                    this.dgvDailyReadingList.Columns["RateFormat1"].HeaderText = string.Empty;
                    this.dgvDailyReadingList.Columns["RateFormat2"].HeaderText = string.Empty;
                    this.dgvDailyReadingList.Columns["RateFormat3"].HeaderText = string.Empty;
                }
            }

            // Set caption based on calling option.
            if (this.callOption == 0)
            {
                this.Text = Classes.Common.FormCaption("Plant Efficiency\\Supplies\\" +
                    this.utilityName);
            }
            else
            {
                this.Text = Classes.Common.FormCaption("Plant Efficiency\\Utilities\\Meter Reading - " + 
                    this.utilityName);
            }

            // Fill grid when form loads with selected utility readings
            this.FillGrid(true);
        }

        /// <summary>
        /// Function will open daily readings from for creating new 
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnDailyReadingForm(Enums.OperationEnum operation)
        {
            if (this.dgvDailyReadingList.SelectedRows.Count > 0)
            {
                this.selectedIndex = this.dgvDailyReadingList.SelectedRows[0].Index;
            }
            else
            {
                this.selectedIndex = 0;
            }

            UpdateDailyReadingForm objUpdateDailyReadingUtilityItemForm =
                new UpdateDailyReadingForm(this.Text, this.callOption, operation);
            objUpdateDailyReadingUtilityItemForm.UtilityID = this.utilityID;
            objUpdateDailyReadingUtilityItemForm.UtilityName = this.utilityName;
            objUpdateDailyReadingUtilityItemForm.UOM = this.unitOfMeasure;

            if (operation == Enums.OperationEnum.Edit)
            {
                objUpdateDailyReadingUtilityItemForm.ID = Convert.ToInt32(
                    this.dgvDailyReadingList.SelectedRows[0].Cells["ID"].Value);
            }

            objUpdateDailyReadingUtilityItemForm.ShowDialog();

            this.id = objUpdateDailyReadingUtilityItemForm.ID;

            this.drResult = objUpdateDailyReadingUtilityItemForm.DrResult;

            this.FillGrid(true);
        }

        #endregion Functions

        #region Form Events

        private void UpdateDailyReadingListForm_Load(object sender, EventArgs e)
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

        private void UpdateDailyReadingListForm_KeyDown(object sender, KeyEventArgs e)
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

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = Enums.OperationEnum.Create;
                this.OnDailyReadingForm(this.operation);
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
                this.Close();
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
                if ((this.dgvDailyReadingList.Rows.Count > 0)
                    && (this.dgvDailyReadingList.SelectedRows.Count > 0))
                {
                    this.operation = Enums.OperationEnum.Edit;
                    this.OnDailyReadingForm(this.operation);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvDailyReadingList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    this.btnEdit.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvDailyReadingList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex == -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        // After all manipulations sort grid in desc order
                        DataGridViewColumn newColumn = this.dgvDailyReadingList.Columns["DateTime"];

                        if (this.direction == ListSortDirection.Ascending)
                        {
                            this.direction = ListSortDirection.Descending;

                            this.dgvDailyReadingList.Sort(newColumn, this.direction);

                            newColumn.HeaderCell.SortGlyphDirection = SortOrder.Descending;
                        }
                        else
                        {
                            this.direction = ListSortDirection.Ascending;

                            this.dgvDailyReadingList.Sort(newColumn, this.direction);

                            newColumn.HeaderCell.SortGlyphDirection = SortOrder.Ascending;
                        }

                        if (this.dgvDailyReadingList.Rows.Count > 0)
                        {
                            this.dgvDailyReadingList.Rows[0].Cells["Reading"].Selected = true;
                        }
                    }
                    else if (e.ColumnIndex == 3)
                    {
                        // After all manipulations sort grid in desc order
                        DataGridViewColumn newColumn = this.dgvDailyReadingList.Columns["ActualReading"];

                        if (this.direction == ListSortDirection.Ascending)
                        {
                            this.direction = ListSortDirection.Descending;

                            this.dgvDailyReadingList.Sort(newColumn, this.direction);

                            newColumn.HeaderCell.SortGlyphDirection = SortOrder.Descending;
                        }
                        else
                        {
                            this.direction = ListSortDirection.Ascending;

                            this.dgvDailyReadingList.Sort(newColumn, this.direction);

                            newColumn.HeaderCell.SortGlyphDirection = SortOrder.Ascending;
                        }

                        if (this.dgvDailyReadingList.Rows.Count > 0)
                        {
                            this.dgvDailyReadingList.Rows[0].Cells["Reading"].Selected = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}