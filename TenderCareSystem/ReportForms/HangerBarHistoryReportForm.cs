using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class HangerBarHistoryReportForm : Form
    {
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        DataTable dtHangerHistoryInformation = new DataTable();
        DataSet dsHangerHistoryInformation =new DataSet();
        private DateTime fromDate;
        private DateTime toDate;
        private int cartID = 0;
        private int tareWeight = 0;
        private string cartColor = string.Empty;
        public HangerBarHistoryReportForm()
        {
            InitializeComponent();
        }

        public HangerBarHistoryReportForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);

        }

        private void HangerBarHistoryReportForm_Load(object sender, EventArgs e)
        {
            this.dtpFromDate.Value = new DateTime(2021, 09, 13);
            BL.Cart.FillHangerIDCombobox(this.cboCart, true, SelectAllEnum.Select);
            this.cboCart.Select();
        }

        private DataTable GetHangerHistoryInformationWithoutEntity(DateTime dateTime1, DateTime dateTime2, string p)
        {

            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("RptHangerBarHistorySelect_New", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = dateTime1;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = dateTime2;
                cmd.Parameters.Add("@HangerID", SqlDbType.VarChar).Value = p;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            var SelectedHangerId = this.cboCart.Text.ToString().ToUpper();

            dtHangerHistoryInformation = this.GetHangerHistoryInformationWithoutEntity(this.dtpFromDate.Value, this.dtpToDate.Value, SelectedHangerId);

               if ((this.dtHangerHistoryInformation != null) &&
                        (this.dtHangerHistoryInformation.Rows.Count > 0))
                    {
                        for (int index = 0; index < dtHangerHistoryInformation.Rows.Count; index++)
                        {
                            var customerName = dtHangerHistoryInformation.Rows[index]["CustomerNameTo"].ToString();
                            if (string.IsNullOrEmpty(customerName))
                            {
                                dtHangerHistoryInformation.Rows[index]["CustomerNameTo"] = "Plant";
                            }

                            if ((index + 1) < dtHangerHistoryInformation.Rows.Count)
                            {
                                dtHangerHistoryInformation.Rows[index]["NextOCDate"]
                                    = dtHangerHistoryInformation.Rows[index + 1]["Date"];
                                dtHangerHistoryInformation.Rows[index]["NextISDate"]
                                    = dtHangerHistoryInformation.Rows[index + 1]["Date"];

                                DateTime dt1 =
                                    Convert.ToDateTime(dtHangerHistoryInformation.Rows[index]["Date"]);
                                DateTime dt2 =
                                    Convert.ToDateTime(dtHangerHistoryInformation.Rows[index + 1]["Date"]);
                                TimeSpan ts = dt1 - dt2;
                                int days = ts.Days;

                                dtHangerHistoryInformation.Rows[index]["OCDayDiff"] = days;
                                dtHangerHistoryInformation.Rows[index]["ISDayDiff"] = days;
                            }
                            else
                            {
                                dtHangerHistoryInformation.Rows[index]["OCDayDiff"] = 0;
                                dtHangerHistoryInformation.Rows[index]["ISDayDiff"] = 0;
                            }

                            if (dtHangerHistoryInformation.Rows[index]["Event"].ToString() == "Incoming Soil")
                            {
                                dtHangerHistoryInformation.Rows[index]["Event"] = "Soil Receiving";
                            }
                            else if (dtHangerHistoryInformation.Rows[index]["Event"].ToString() == "HB Processed")
                            {
                                dtHangerHistoryInformation.Rows[index]["Event"] = "HB Processed";
                            }
                            else
                            {
                                dtHangerHistoryInformation.Rows[index]["Event"] = "Clean Shipping";
                            }
                        }


                        int numberOfDaysOut = 0;

                        if (Convert.ToString(dtHangerHistoryInformation.Rows[0]["Event"]) == "Clean Shipping")

                        //if (Convert.ToString(dtCartHistoryInformation.Rows[0]["Event"]) ==
                        //    Classes.Common.SplitString(
                        //    Convert.ToString(FixedValuesEnum.OutgoingClean)))
                        {
                            DateTime dateTimeStored =
                                Convert.ToDateTime(dtHangerHistoryInformation.Rows[0]["DateTime"]);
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


                        this.dsHangerHistoryInformation = new System.Data.DataSet();
                        this.dsHangerHistoryInformation.Tables.Add(this.dtHangerHistoryInformation);

                        this.OpenReportViewer(Enums.ReportNameEnum.HangerHistory
                            , this.dsHangerHistoryInformation, numberOfDaysOut);
                    }
                    else
                    {
                        this.DisplayMessage("Records not found for specified date range.");
                    }
            
             }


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

           private void DisplayMessage(string message)
           {
               Classes.Common.ShowMessage(message);
           }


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
        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset, int numberOfDaysOut)
        {
            var SelectedHangerId = this.cboCart.Text.ToString().ToUpper();
            DataTable dtHBDetails = BL.Cart.GetSelectedHangerBarDetails(SelectedHangerId);
            var HBCurrentLocation = Convert.ToInt32(dtHBDetails.Rows[0]["CurrentLocation"].ToString());
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.dtpFromDate.Value)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.dtpToDate.Value)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CartID", SelectedHangerId));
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

            if (HBCurrentLocation == 0)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboCart_Enter(object sender, EventArgs e)
        {
            //var SelectedHangerId = this.cboCart.Text.ToString().ToUpper();

            //if (this.cboCart.SelectedIndex == 0)
            //{

            //}
            //else
            //{
            //    dtHangerHistoryInformation = this.GetHangerHistoryInformationWithoutEntity(this.dtpFromDate.Value, this.dtpToDate.Value, SelectedHangerId);

            //    if ((this.dtHangerHistoryInformation != null) &&
            //             (this.dtHangerHistoryInformation.Rows.Count > 0))
            //    {
            //        for (int index = 0; index < dtHangerHistoryInformation.Rows.Count; index++)
            //        {
            //            if ((index + 1) < dtHangerHistoryInformation.Rows.Count)
            //            {
            //                dtHangerHistoryInformation.Rows[index]["NextOCDate"]
            //                    = dtHangerHistoryInformation.Rows[index + 1]["Date"];
            //                dtHangerHistoryInformation.Rows[index]["NextISDate"]
            //                    = dtHangerHistoryInformation.Rows[index + 1]["Date"];

            //                DateTime dt1 =
            //                    Convert.ToDateTime(dtHangerHistoryInformation.Rows[index]["Date"]);
            //                DateTime dt2 =
            //                    Convert.ToDateTime(dtHangerHistoryInformation.Rows[index + 1]["Date"]);
            //                TimeSpan ts = dt1 - dt2;
            //                int days = ts.Days;

            //                dtHangerHistoryInformation.Rows[index]["OCDayDiff"] = days;
            //                dtHangerHistoryInformation.Rows[index]["ISDayDiff"] = days;
            //            }
            //            else
            //            {
            //                dtHangerHistoryInformation.Rows[index]["OCDayDiff"] = 0;
            //                dtHangerHistoryInformation.Rows[index]["ISDayDiff"] = 0;
            //            }

            //            if (dtHangerHistoryInformation.Rows[index]["Event"].ToString() == "Incoming Soil")
            //            {
            //                dtHangerHistoryInformation.Rows[index]["Event"] = "Soil Receiving";
            //            }
            //            else if (dtHangerHistoryInformation.Rows[index]["Event"].ToString() == "HB Processed")
            //            {
            //                dtHangerHistoryInformation.Rows[index]["Event"] = "HB Processed";
            //            }
            //            else
            //            {
            //                dtHangerHistoryInformation.Rows[index]["Event"] = "Clean Shipping";
            //            }
            //        }


            //        int numberOfDaysOut = 0;

            //        if (Convert.ToString(dtHangerHistoryInformation.Rows[0]["Event"]) == "Clean Shipping")

            //        //if (Convert.ToString(dtCartHistoryInformation.Rows[0]["Event"]) ==
            //        //    Classes.Common.SplitString(
            //        //    Convert.ToString(FixedValuesEnum.OutgoingClean)))
            //        {
            //            DateTime dateTimeStored =
            //                Convert.ToDateTime(dtHangerHistoryInformation.Rows[0]["DateTime"]);
            //            DateTime dateTimeCurrent = DateTime.Now;

            //            TimeSpan tsTimeSpanInDays = dateTimeCurrent - dateTimeStored;

            //            numberOfDaysOut = tsTimeSpanInDays.Days;

            //            //dtCartHistoryInformation.Rows[0]["Event"] = "";
            //        }
            //        else
            //        {
            //            numberOfDaysOut = -1;
            //            //dtCartHistoryInformation.Rows[0]["Event"] = "";
            //        }


            //        //foreach (DataRow r in dtCartHistoryInformation.Rows)
            //        //{
            //        //    if (Convert.ToString(r["Event"]) == "Outgoing Clean")
            //        //    {
            //        //        r["Event"] = "Clean Shipping";
            //        //    }
            //        //    else
            //        //    {
            //        //        r["Event"] = "Soil Receiving";
            //        //    }

            //        //}


            //        this.dsHangerHistoryInformation = new System.Data.DataSet();
            //        this.dsHangerHistoryInformation.Tables.Add(this.dtHangerHistoryInformation);

            //        this.OpenReportViewer(Enums.ReportNameEnum.HangerHistory
            //            , this.dsHangerHistoryInformation, numberOfDaysOut);
            //    }
            //    else
            //    {
            //        this.DisplayMessage("Records not found for specified date range.");
            //    }
            //}
            
        }

        private void cboCart_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                var SelectedHangerId = this.cboCart.Text.ToString().ToUpper();

                dtHangerHistoryInformation = this.GetHangerHistoryInformationWithoutEntity(this.dtpFromDate.Value, this.dtpToDate.Value, SelectedHangerId);

                if ((this.dtHangerHistoryInformation != null) &&
                         (this.dtHangerHistoryInformation.Rows.Count > 0))
                {
                    for (int index = 0; index < dtHangerHistoryInformation.Rows.Count; index++)
                    {
                        if ((index + 1) < dtHangerHistoryInformation.Rows.Count)
                        {
                            dtHangerHistoryInformation.Rows[index]["NextOCDate"]
                                = dtHangerHistoryInformation.Rows[index + 1]["Date"];
                            dtHangerHistoryInformation.Rows[index]["NextISDate"]
                                = dtHangerHistoryInformation.Rows[index + 1]["Date"];

                            DateTime dt1 =
                                Convert.ToDateTime(dtHangerHistoryInformation.Rows[index]["Date"]);
                            DateTime dt2 =
                                Convert.ToDateTime(dtHangerHistoryInformation.Rows[index + 1]["Date"]);
                            TimeSpan ts = dt1 - dt2;
                            int days = ts.Days;

                            dtHangerHistoryInformation.Rows[index]["OCDayDiff"] = days;
                            dtHangerHistoryInformation.Rows[index]["ISDayDiff"] = days;
                        }
                        else
                        {
                            dtHangerHistoryInformation.Rows[index]["OCDayDiff"] = 0;
                            dtHangerHistoryInformation.Rows[index]["ISDayDiff"] = 0;
                        }

                        if (dtHangerHistoryInformation.Rows[index]["Event"].ToString() == "Incoming Soil")
                        {
                            dtHangerHistoryInformation.Rows[index]["Event"] = "Soil Receiving";
                        }
                        else if (dtHangerHistoryInformation.Rows[index]["Event"].ToString() == "HB Processed")
                        {
                            dtHangerHistoryInformation.Rows[index]["Event"] = "HB Processed";
                        }
                        else
                        {
                            dtHangerHistoryInformation.Rows[index]["Event"] = "Clean Shipping";
                        }
                    }


                    int numberOfDaysOut = 0;

                    if (Convert.ToString(dtHangerHistoryInformation.Rows[0]["Event"]) == "Clean Shipping")

                    //if (Convert.ToString(dtCartHistoryInformation.Rows[0]["Event"]) ==
                    //    Classes.Common.SplitString(
                    //    Convert.ToString(FixedValuesEnum.OutgoingClean)))
                    {
                        DateTime dateTimeStored =
                            Convert.ToDateTime(dtHangerHistoryInformation.Rows[0]["DateTime"]);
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


                    this.dsHangerHistoryInformation = new System.Data.DataSet();
                    this.dsHangerHistoryInformation.Tables.Add(this.dtHangerHistoryInformation);

                    this.OpenReportViewer(Enums.ReportNameEnum.HangerHistory
                        , this.dsHangerHistoryInformation, numberOfDaysOut);
                }
                else
                {
                    this.DisplayMessage("Records not found for specified date range.");
                }
            }
        }

        private void cboCart_TextChanged(object sender, EventArgs e)
        {
            // Temporarily remove the event handler to prevent recursion
            cboCart.TextChanged -= cboCart_TextChanged;

            // Convert the entire text to uppercase
            int selectionStart = cboCart.SelectionStart;
            cboCart.Text = cboCart.Text.ToUpper();

            // Restore the cursor position
            cboCart.SelectionStart = selectionStart;
            cboCart.SelectionLength = 0;

            // Reattach the event handler
            cboCart.TextChanged += cboCart_TextChanged;
        }

        //private void txtHangerBarIDLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        //{
        //    try
        //    {
        //        //if ((enterFlag) && (downFlag))
        //        //{
        //        //    dgvCartList.Focus();
        //            txtHangerBarIDLookup.Text = VC.ToString(e.Row[1]);
        //            //enterFlag = false;
        //            //downFlag = false;
        //            txtHangerBarIDLookup.Focus();
        //        //}
        //        //FillGrid("HumanRedableCartID", false);
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}
    

        }
    }

