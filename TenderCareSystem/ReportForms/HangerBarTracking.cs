using Microsoft.Reporting.WinForms;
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
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class HangerBarTracking : Form
    {
        private DateTime fromDate;
        private DateTime toDate;
        private int customerID = 0;
        private string customerName = string.Empty;
        private DataTable dtHangerTrackingInformation = new DataTable();

        public HangerBarTracking()
        {
            InitializeComponent();
            InitializeFormData();
        }

        public HangerBarTracking(string menuname)
        {
            InitializeComponent();
            InitializeFormData();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);

        }

        private void InitializeFormData()
        {
            this.dtpFromDate.Value = new DateTime(2021, 09, 13);
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
            FillGrid();
        }




        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                OnOKClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void HangerBarTracking_Load(object sender, EventArgs e)
        {
            this.dtpFromDate.Value = new DateTime(2021, 09, 13);
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
            this.cmbEvent.SelectedIndex = 0;
            this.FillGrid();
        }

        private void OnOKClick()
        {
            RetrieveFormValues();
            PopulateHangerTrackingInformation();
            //OpenReportViewer();
        }

        private void RetrieveFormValues()
        {
            fromDate = dtpFromDate.Value.Date;
            toDate = dtpToDate.Value.Date;
            customerName = cboCustomer.Text.Trim();
            customerID = VC.ToInt32(cboCustomer.SelectedValue);
        }

        private void PopulateHangerTrackingInformation()
        {
            // Retrieve initial data from BL.CartTracking.GetHangerTrackingData
            DataTable dtDgvData = BL.CartTracking.GetHangerTrackingData(fromDate, toDate, customerID);

            // Determine the customerNameFilter based on selected event
            string EventFilter = "";
            if (cmbEvent.SelectedItem != null)
            {
                string selectedEvent = cmbEvent.SelectedItem.ToString();
                if (selectedEvent == "Soil Receiving")
                {
                    EventFilter = "Soil Receiving";
                }
                else if (selectedEvent == "Clean Shipping")
                {
                    EventFilter = "Clean Shipping";
                }
            }

            // Filter dtDgvData based on customerNameFilter if it's not empty
            if (!string.IsNullOrEmpty(EventFilter))
            {
                // LINQ to DataTable query to filter rows
                var filteredRows = dtDgvData.AsEnumerable()
                                           .Where(row => row.Field<string>("Event") == EventFilter)
                                           .CopyToDataTable();

                // Assign the filtered DataTable back to dtDgvData
                dtDgvData = filteredRows;
            }

            // Bind the filtered DataTable to the DataGridView
            dgvData.DataSource = dtDgvData;

            // Perform additional grid settings
            SetGrid();
        }

        private void SetGrid()
        {

            dgvData.Columns["CustomerName"].HeaderText = "Customer Name";
            dgvData.Columns["HangerBarcode"].HeaderText = "Hanger Barcode";
            dgvData.Columns["CartID"].HeaderText = "Cart ID";
            dgvData.Columns["TransferID"].HeaderText = "Transfer ID";
            dgvData.Columns["Weightmaster"].HeaderText = "Weight master";
            dgvData.Columns["Location"].Visible = false;

            //dgvData.Columns["RowNumber"].DisplayIndex = 0;

            dgvData.Columns["Date"].Width = ((dgvData.Width * 12) / 100);
            dgvData.Columns["Event"].Width = ((dgvData.Width * 10) / 100);
            dgvData.Columns["CustomerName"].Width = ((dgvData.Width * 20) / 100);
            dgvData.Columns["TransferID"].Width = ((dgvData.Width * 10) / 100);
            dgvData.Columns["CartID"].Width = ((dgvData.Width * 6) / 100);
            dgvData.Columns["HangerBarcode"].Width = ((dgvData.Width * 10) / 100);
            dgvData.Columns["User"].Width = ((dgvData.Width * 10) / 100);
            dgvData.Columns["Weightmaster"].Width = ((dgvData.Width * 10) / 100);
            dgvData.Columns["Driver"].Width = ((dgvData.Width * 10) / 100);

        }

        private void OpenReportViewer()
        {
            DataSet dsHangerTrackingReport = new DataSet();
            dsHangerTrackingReport.Tables.Add(dtHangerTrackingInformation);

            ReportViewerForm reportViewerForm = new ReportViewerForm(0);
            reportViewerForm.DsReportData = dsHangerTrackingReport;
            reportViewerForm.ReportName = ReportNameEnum.HangerTracking;
            reportViewerForm.PickUpDate = DateTime.Now;
            reportViewerForm.ReportParameters = GetReportParameters();
            reportViewerForm.Show();
        }

        private List<ReportParameter> GetReportParameters()
        {
            List<ReportParameter> parameters = new List<ReportParameter>();

            parameters.Add(new ReportParameter("FromDate", fromDate.ToShortDateString()));
            parameters.Add(new ReportParameter("ToDate", toDate.ToShortDateString()));
            parameters.Add(new ReportParameter("CartCount", "0"));
            parameters.Add(new ReportParameter("CustomerName", customerName));

            return parameters;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FillGrid()
        {
            RetrieveFormValues();
            PopulateHangerTrackingInformation();
        }

        private void dgvData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //int cartID = 0;

            //    cartID = VC.ToInt32(
            //        this.dgvData.SelectedRows[0].Cells["CartID"].Value);


            //            OutgoingCleanDisplayForm objOutgoingCleanDisplayForm =
            //                new OutgoingCleanDisplayForm(this.customerID
            //                , VC.ToInt32(
            //                    this.dgvData.SelectedRows[0].Cells["CartID"].Value)
            //                , VC.ToString(
            //                this.dgvData.SelectedRows[0].Cells["OutgoingCleanNumber"].Value)
            //                , VC.ToInt32(dtRow[0]["CustomerDivisionID"]), this.Text, true
            //                , Convert.ToInt32(this.cboWeighMaster.SelectedValue));
            //            objOutgoingCleanDisplayForm.ShowDialog();
            //    }
            //}
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void customButton1_Click(object sender, EventArgs e)
        {
            dtHangerTrackingInformation = BL.CartTracking.GetHangerTrackingWithAgingInformation(fromDate, toDate, customerID);
            this.OpenReportViewer();
        }
    }
}