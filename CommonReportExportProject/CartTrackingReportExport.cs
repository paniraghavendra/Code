using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;

namespace CommonReportExportProject
{
    public class CartTrackingReportExport
    {
        //1.get the all customers list  -- NR
        //2.Get the cart tracking data for each customer
        //3.get the required fields to send in report
        //4.Bind the data into report
        //export the pdf files


        #region Private variables

        private DataSet dsCartTracking;
        private DataTable dtCartTrackingInformation;
        private DateTime fromDate;
        private DateTime toDate;
        private int customerID = 0;
        private string customerName = string.Empty;
        //private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        //private string caption;
        private ReportNameEnum reportNameEnum;
        private string customerAbbreviation;
        #endregion Private variables

        #region Public Variables
        internal ReportNameEnum ReportNameEnum
        {
            set
            {
                this.reportNameEnum = value;
            }
            get
            {
                return this.reportNameEnum;
            }
        }
        #endregion Public Variables

        public void GetCartTrackingReportData()
        {

                GetCartTrackingReportDataForAllCustomers();

        }

        public void GetCartTrackingReportDataForAllCustomers()
        {
            
                List<Entities.Customer> customers = new List<Entities.Customer>();
                customers = Customer.CustomerSelect();

                foreach (Entities.Customer value in customers)
                {

                    this.customerID = value.ID;
                    this.customerName = value.DeliverToName;
                    this.customerAbbreviation = Customer.GetCustomerAbbreviation(value.ID);

                    this.dtCartTrackingInformation =
                        CartTracking.GetCartTrackingWithAgingInformation(this.fromDate, this.toDate, value.ID);


                    if ((this.dtCartTrackingInformation != null) &&
                        (this.dtCartTrackingInformation.Rows.Count > 0))
                    {
                        this.dsCartTracking = new System.Data.DataSet();
                        this.dsCartTracking.Tables.Add(this.dtCartTrackingInformation);

                        if (this.dtCartTrackingInformation.Rows.Count > 0)
                        {
                            this.OpenReportViewerForAllCustomers(TenderCareSystem.Enums.ReportNameEnum.CartTracking, this.dsCartTracking);
                        }
                    }
                }            
        }
        /// <summary>
        /// Function opens report viewer and displays report into it
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewerForAllCustomers(TenderCareSystem.Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            //ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            //objReportViewerForm.ReportName = objRptName;
            //objReportViewerForm.DsReportData = dsReportDataset;
            //objReportViewerForm.ReportParameters =
            //    this.GetReportParameters(dsReportDataset.Tables[0].Rows.Count);


            //objReportViewerForm.CustomerID = this.customerID;
            //objReportViewerForm.CustomerName = this.customerName;


            //List<Entities.SelectSingleCustomersReports_Result> objReports = BL.Customer.SelectSingleCustomersReports(customerID);
            //var checkCTRReport = objReports.Where(x => x.ReportID == 6);

            //var item = (from items in objReports
            //            where items.ReportID == 6
            //            select items).FirstOrDefault();

            //bool isCTRReportEnabled = item.Rooms.Value;
            //objReportViewerForm.IsCTRReportEnabledForCustomer = isCTRReportEnabled;
            //objReportViewerForm.TopMost = true;
            //objReportViewerForm.Show();
            ////objReportViewerForm.PrintCartTrackingReportForAllCustomers();

            //objReportViewerForm.Close();

        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="cartCount">Parameter to send to report.</param>
        /// <returns>Report parameter list</returns>
        //private List<ReportParameter> GetReportParameters(int cartCount)
        //{
        //    // Set report parameters
        //    this.objReportParameterList =
        //        new List<Microsoft.Reporting.WinForms.ReportParameter>();
        //    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "FromDate", VC.ToString(this.fromDate.ToShortDateString())));
        //    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "ToDate", VC.ToString(this.toDate.ToShortDateString())));

        //    //Written the below if condition by Ravi K on 11th Dec 2013
        //    //to skip the parameters in CartLocationSummary report being 
        //    //considered for the cart tracking report.
        //    if (this.reportNameEnum != ReportNameEnum.CartTrackingByLocationSummary)
        //    {
        //        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //            "CartCount", VC.ToString(cartCount)));
        //        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "CustomerName", VC.ToString("")));
        //    }

        //    // Return report parametes list
        //    return this.objReportParameterList;
        //}

    }
}
