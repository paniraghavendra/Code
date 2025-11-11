using Entities;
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

namespace TenderCareSystem.Forms
{
    public partial class CharacteristicsForm : Form
    {
        DataTable dtContacts = new DataTable();
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        public CharacteristicsForm()
        {
            InitializeComponent();
        }

        public CharacteristicsForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }

        private void CharacteristicsForm_Load(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);


        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                // Get the selected customer ID
                int customerId = Convert.ToInt32(this.cboCustomer.SelectedValue);

                // Fetch customer characteristics
                DataTable dtCharacteristics = BL.Customer.GetCustomerCharacteristicsData(customerId);

                if (dtCharacteristics.Rows.Count > 0)
                {
                    DataRow customerData = dtCharacteristics.Rows[0];
                    this.lblHotelName.Text = customerData["DeliverToName"] != null ? customerData["DeliverToName"].ToString() : "N/A";
                    this.lblHotelAddress.Text = customerData["AddLine1"] != null ? customerData["AddLine1"].ToString() : "N/A";
                    this.lblRoomQty.Text = customerData["RoomsQty"] != null ? customerData["RoomsQty"].ToString() : "0";
                    this.label7.Text = customerData["City"].ToString() + ", " + customerData["State"].ToString() + ", " + customerData["ZipCode"].ToString();
                }

                // Fetch customer divisions
                List<CustomerwiseDivision> objCustwiseDiv = BL.Customer.CustomerwiseDivisionSelect(customerId);
                DataTable dtCustwiseDiv = Classes.Common.ListToDataTable(objCustwiseDiv);

                // Map division IDs to names
                Dictionary<string, string> divisionMap = new Dictionary<string, string>
                   {
                       { "1", "Rooms" },
                       { "2", "F&&B" },
                       { "3", "Spa" }
                   };

                // Build enabled cost center string
                string enabledCostCenters = string.Join(", ",
             dtCustwiseDiv.AsEnumerable()
                 .Where(dr => dr["IsSelected"] != DBNull.Value && dr["IsSelected"].ToString() == "True" &&
                              dr["CustomerDivisionID"] != DBNull.Value &&
                              divisionMap.ContainsKey(dr["CustomerDivisionID"].ToString()))
                 .Select(dr => divisionMap[dr["CustomerDivisionID"].ToString()]));

                // Update the cost center label
                this.lblCostCenter.Text = enabledCostCenters;

                // Fetch linen arrival condition
                int linenArrivalCondition = BL.Customer.GetLinenArrivalConditionByCustomerId(customerId);
                Enums.SoilLinenArrivalConditionEnum condition = (Enums.SoilLinenArrivalConditionEnum)linenArrivalCondition;

                if (condition == Enums.SoilLinenArrivalConditionEnum.FullySorted)
                {
                    this.lblSoiledLinenCondition.Text = "Fully Sorted";
                }
                else if (condition == Enums.SoilLinenArrivalConditionEnum.HalfSorted)
                {
                    this.lblSoiledLinenCondition.Text = "Half Sorted";
                }
                else if (condition == Enums.SoilLinenArrivalConditionEnum.UnSorted)
                {
                    this.lblSoiledLinenCondition.Text = "Un-Sorted";
                }
                else
                {
                    this.lblSoiledLinenCondition.Text = "Unknown";
                }

                // Fetch customer contacts and bind to DataGridView
                this.dtContacts = BL.Customer.GetCustomerContactListInCharacteristics(customerId);
                dataGridView1.DataSource = dtContacts;
                this.setGrid();
            }
            catch (Exception ex)
            {
                // Display a user-friendly error message
                Classes.Common.DisplayError(ex);
            }
        }


        private void setGrid()
        {
            dataGridView1.Columns["SeqNo"].Width = ((dataGridView1.Width * 15) / 100);
            dataGridView1.Columns["JobTitle"].Width = ((dataGridView1.Width * 25) / 100);
            dataGridView1.Columns["Contact"].Width = ((dataGridView1.Width * 25) / 100);
            dataGridView1.Columns["PhoneNo"].Width = ((dataGridView1.Width * 25) / 100);
            dataGridView1.Columns["Division"].Width = ((dataGridView1.Width * 10) / 100);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int customerId = Convert.ToInt32(this.cboCustomer.SelectedValue);
            this.dtContacts = BL.Customer.GetCustomerContactListInCharacteristics(customerId);

            DataSet dsDiscardItemList = new System.Data.DataSet();
            dsDiscardItemList.Tables.Add(this.dtContacts);

            this.OpenReportViewer(Enums.ReportNameEnum.CustomerCharacteristics
                , dsDiscardItemList);

        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.CustomerID = 0;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset);
            //objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerName", this.lblHotelName.Text));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Address", this.lblHotelAddress.Text));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                 "AddressLine2", this.label7.Text));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "EnabledCostCenter", this.lblCostCenter.Text));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "RoomQty", this.lblRoomQty.Text));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ArrivalCondition", this.lblSoiledLinenCondition.Text));
            // Return report parametes list
            return this.objReportParameterList;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
