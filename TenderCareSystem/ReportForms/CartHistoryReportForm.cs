using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using TenderCareSystem.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// CartHistoryReportForm.cs - File name : This class file is the code behind file 
    /// for CartHistoryReportForm, which is used to select report options for cart history
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 08-August-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class CartHistoryReportForm : Form
    {
        #region Private variables

        private DataSet dsCartHistoryInformation;
        private DataTable dtCartHistoryInformation;
        private DateTime fromDate;
        private DateTime toDate;
        private int cartID = 0;
        private int tareWeight = 0;
        private string cartColor = string.Empty;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        #endregion Private variables

        #region Constructors

        public CartHistoryReportForm()
        {
            InitializeComponent();
        }

        public CartHistoryReportForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);

        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets values to variables.
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;

            if (this.cboCart.SelectedIndex != 0)
            {
                this.cartID = VC.ToInt32(this.cboCart.Text.Trim());
                this.cartColor = BL.Cart.GetCartColor(VC.ToInt32(this.cboCart.Text.Trim()));
                this.tareWeight = BL.Cart.GetCartTareWt(VC.ToInt32(this.cboCart.Text.Trim()));
            }
            else
            {
                this.cartID = 0;
                this.cartColor = string.Empty;
                this.tareWeight = 0;
            }
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Mod Reason  : Change in datatable field name CustomerNameTo 
        /// while passing its value to report parameter.
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset, int numberOfDaysOut)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.toDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CartID", VC.ToString(this.cartID)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TareWeight", VC.ToString(this.tareWeight)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "numberOfDaysOut", VC.ToString(numberOfDaysOut)));

            if (!string.IsNullOrEmpty(this.cartColor))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Color", VC.ToString(this.cartColor)));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                      "Color", ""));
            }

            if (Convert.ToInt32(dsReportDataset.Tables[0].Rows[0]["Location"]) == 1)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "CurrentLocation", "Plant"));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "CurrentLocation",
                    VC.ToString(dsReportDataset.Tables[0].Rows[0]["CustomerNameTo"])));
            }

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        /// <param name="numberOfDaysOut">Parameter to send to report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset
            , int numberOfDaysOut)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            //Added by Umesh on 25/01/2023
            objReportViewerForm.CustomerID = 0;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset
                , numberOfDaysOut);
            //objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function displays message if there is no data to print
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DisplayMessage(string message)
        {
            Classes.Common.ShowMessage(message);
        }

        /// <summary>
        /// Function opens Cart History Report
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            if (this.cboCart.Text != "<" + VC.ToString(Enums.SelectAllEnum.Select) + ">")
            {
                this.SetValues();

                if (this.fromDate > this.toDate)
                {
                    MessageBox.Show("From date can not be greater than to date.");
                    return;
                }

                //Written by Ravi K on 18th Sep 2013 to validate if the cart exists or not and 
                //if not exists, it is required to warn the user that the cart does not exist.
                if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.cboCart.Text.Trim())))
                {
                    //this.dtCartHistoryInformation = BL.CartTracking.GetCartHistoryInformation(
                    //    this.fromDate, this.toDate, this.cartID);

                    this.dtCartHistoryInformation = GetCartHistoryInformationWithoutEntity(this.fromDate, this.toDate, this.cartID);

                    if ((this.dtCartHistoryInformation != null) &&
                        (this.dtCartHistoryInformation.Rows.Count > 0))
                    {
                        for (int index = 0; index < dtCartHistoryInformation.Rows.Count; index++)
                        {
                            if ((index + 1) < dtCartHistoryInformation.Rows.Count)
                            {
                                dtCartHistoryInformation.Rows[index]["NextOCDate"]
                                    = dtCartHistoryInformation.Rows[index + 1]["Date"];
                                dtCartHistoryInformation.Rows[index]["NextISDate"]
                                    = dtCartHistoryInformation.Rows[index + 1]["Date"];

                                DateTime dt1 =
                                    Convert.ToDateTime(dtCartHistoryInformation.Rows[index]["Date"]);
                                DateTime dt2 =
                                    Convert.ToDateTime(dtCartHistoryInformation.Rows[index + 1]["Date"]);
                                TimeSpan ts = dt1 - dt2;
                                int days = ts.Days;

                                dtCartHistoryInformation.Rows[index]["OCDayDiff"] = days;
                                dtCartHistoryInformation.Rows[index]["ISDayDiff"] = days;
                            }
                            else
                            {
                                dtCartHistoryInformation.Rows[index]["OCDayDiff"] = 0;
                                dtCartHistoryInformation.Rows[index]["ISDayDiff"] = 0;
                            }

                            if (dtCartHistoryInformation.Rows[index]["Event"].ToString() == "Incoming Soil")
                            {
                                dtCartHistoryInformation.Rows[index]["Event"] = "Soil Receiving";
                            }
                            else
                            {
                                dtCartHistoryInformation.Rows[index]["Event"] = "Clean Shipping";
                            }
                        }


                        int numberOfDaysOut = 0;

                        if (Convert.ToString(dtCartHistoryInformation.Rows[0]["Event"]) == "Clean Shipping")

                        //if (Convert.ToString(dtCartHistoryInformation.Rows[0]["Event"]) ==
                        //    Classes.Common.SplitString(
                        //    Convert.ToString(FixedValuesEnum.OutgoingClean)))
                        {
                            DateTime dateTimeStored =
                                Convert.ToDateTime(dtCartHistoryInformation.Rows[0]["DateTime"]);
                            DateTime dateTimeCurrent = DateTime.Now;

                            TimeSpan tsTimeSpanInDays = dateTimeCurrent - dateTimeStored;

                            numberOfDaysOut = tsTimeSpanInDays.Days;

                            //dtCartHistoryInformation.Rows[0]["Event"] = "";
                        }
                        else
                        {
                            numberOfDaysOut = -1;
                            //dtCartHistoryInformation.Rows[0]["Event"] = "";
                        }


                        //foreach (DataRow r in dtCartHistoryInformation.Rows)
                        //{
                        //    if (Convert.ToString(r["Event"]) == "Outgoing Clean")
                        //    {
                        //        r["Event"] = "Clean Shipping";
                        //    }
                        //    else
                        //    {
                        //        r["Event"] = "Soil Receiving";
                        //    }

                        //}


                        this.dsCartHistoryInformation = new System.Data.DataSet();
                        this.dsCartHistoryInformation.Tables.Add(this.dtCartHistoryInformation);

                        this.OpenReportViewer(Enums.ReportNameEnum.CartHistory
                            , this.dsCartHistoryInformation, numberOfDaysOut);
                    }
                    else
                    {
                        this.DisplayMessage("Records not found for specified date range.");
                    }
                }
                else
                {
                    this.DisplayMessage("Cart Does not Exist");
                }
            }
            else
            {
                this.DisplayMessage("Records not found for specified date range.");
            }
        }

        private DataTable GetCartHistoryInformationWithoutEntity(DateTime dateTime1, DateTime dateTime2, int p)
        {

            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("RptCartHistorySelectNew05Dec", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = dateTime1;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = dateTime2;
                cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = p;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        /// <summary>
        /// Function will perform  settings for the form when the form
        /// first time gets loaded. Also fills customer combo box.
        /// Created By  : Suvarna S.    Date : 04-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            //this.dtpFromDate.Value = DateTime.Now.Date.AddDays(-7);

            this.dtpFromDate.Value = new DateTime(2021, 09, 13);


            BL.Cart.FillCartIDCombobox(this.cboCart, true, SelectAllEnum.Select);

            this.cboCart.Select();
        }

        #endregion Functions

        #region Events

        private void CartHistoryReportForm_Load(object sender, EventArgs e)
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

        private void CartHistoryReportForm_KeyDown(object sender, KeyEventArgs e)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                //Added wait cursor for halting the user till the 
                //report is completely generated, by Ravi K on 19th Sep 2013.
                this.Cursor = Cursors.WaitCursor;
                this.OnOKClick();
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

        private void cboCart_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.btnOK.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboCart_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCart.SelectedIndex > 0)
                {
                    if (this.cboCart.Text.Trim() != "<" + Enums.SelectAllEnum.Select + ">")
                    {
                        this.cartID = VC.ToInt32(this.cboCart.Text.Trim());
                        this.btnOK.PerformClick();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}