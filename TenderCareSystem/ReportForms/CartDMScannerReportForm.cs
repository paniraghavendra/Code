using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// CartDMScannerReportForm.cs - File name : This class file is the code behind file 
    /// for CartDMScannerReportForm, which is used 
    /// to select report options for gettings cart references on DM's
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 01-Feb-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class CartDMScannerReportForm : Form
    {
        #region Private variables

        private DateTime fromDate;
        private DateTime toDate;
        private int cartID = 0;
        private int tareWeight = 0;
        private string cartColor = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        #endregion Private variables

        #region Constructors

        public CartDMScannerReportForm()
        {
            InitializeComponent();
        }

        public CartDMScannerReportForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);

        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets values to variables.
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;

            if (this.cboCart.SelectedIndex != 0)
            {
                this.cartID = Convert.ToInt32(this.cboCart.Text.Trim());
                this.cartColor = BL.Cart.GetCartColor(Convert.ToInt32(this.cboCart.Text.Trim()));
                this.tareWeight = BL.Cart.GetCartTareWt(Convert.ToInt32(this.cboCart.Text.Trim()));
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
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", Convert.ToString(this.toDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CartID", Convert.ToString(this.cartID)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TareWeight", Convert.ToString(this.tareWeight)));
            
            if (!string.IsNullOrEmpty(this.cartColor))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Color", Convert.ToString(this.cartColor)));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                      "Color", ""));
            }

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset);
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function genereates datatable structure as per report requirement
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtCartReferences">Datatable to add columns</param>
        /// <returns>DataTable structure to send it to report</returns>
        private DataTable GenerateDataTableStructure(DataTable dtCartReferences)
        {
            dtCartReferences.Columns.Add("ID");
            dtCartReferences.Columns.Add("ManifestNumber");
            dtCartReferences.Columns.Add("DateTime");
            dtCartReferences.Columns.Add("AmPm");
            dtCartReferences.Columns.Add("CustomerID");
            dtCartReferences.Columns.Add("Customer");
            dtCartReferences.Columns.Add("WeighMasterID");
            dtCartReferences.Columns.Add("WeighMaster");
            dtCartReferences.Columns.Add("DriverID");
            dtCartReferences.Columns.Add("Driver");
            dtCartReferences.Columns.Add("Notes");
            dtCartReferences.Columns.Add("CustomerDivisionID");
            dtCartReferences.Columns.Add("Division");
            dtCartReferences.Columns.Add("CartID");
            dtCartReferences.Columns.Add("GrossWeight");
            dtCartReferences.Columns.Add("TareWeight");
            dtCartReferences.Columns.Add("NetWeight");
            dtCartReferences.Columns.Add("OutgoingCleanNumber");

            return dtCartReferences;
        }

        /// <summary>
        /// Function will generate dataset for report Cart DM scanner Report
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            if (this.cboCart.Text != "<" + Convert.ToString(Enums.SelectAllEnum.Select) + ">")
            {
                this.SetValues();

                if (this.fromDate > this.toDate)
                {
                    MessageBox.Show("From date can not be greater than to date.");
                    return;
                }

                // Get manifests within daterange for cart selected
                List<Entities.vwCartDMReference> objCartDMReference = 
                    BL.SingleReports.CartDMReferencesSelect(
                    this.fromDate, this.toDate, this.cartID);

                DataTable dtCartDMReference = Classes.Common.ListToDataTable(objCartDMReference);

                // Generate datatable to send it to report
                DataTable dtCartReferences = new DataTable();
                dtCartReferences = this.GenerateDataTableStructure(dtCartReferences);

                if ((dtCartDMReference != null) &&
                    (dtCartDMReference.Rows.Count > 0))
                {
                    foreach (DataRow dtRow in dtCartDMReference.Rows)
                    {
                        DataRow dRow = dtCartReferences.NewRow();

                        dRow["ID"] = dtRow["ID"];
                        dRow["ManifestNumber"] = dtRow["ManifestNumber"];
                        dRow["DateTime"] = dtRow["DateTime"];
                        dRow["AmPm"] = dtRow["AmPm"];
                        dRow["CustomerID"] = dtRow["CustomerID"];
                        dRow["Customer"] = dtRow["Customer"];
                        dRow["WeighMasterID"] = dtRow["WeighMasterID"];
                        dRow["WeighMaster"] = dtRow["WeighMaster"];
                        dRow["DriverID"] = dtRow["DriverID"];
                        dRow["Driver"] = dtRow["Driver"];
                        dRow["Notes"] = dtRow["Notes"];
                        dRow["CustomerDivisionID"] = dtRow["CustomerDivisionID"];
                        dRow["Division"] = dtRow["Division"];
                        dRow["CartID"] = dtRow["CartID"];
                        dRow["GrossWeight"] = dtRow["GrossWeight"];
                        dRow["TareWeight"] = dtRow["TareWeight"];
                        dRow["NetWeight"] = dtRow["NetWeight"];
                        dRow["OutgoingCleanNumber"] = dtRow["OutgoingCleanNumber"];

                        dtCartReferences.Rows.Add(dRow);
                    }

                    // Generate dataset to send to report
                    DataSet dsCartReferences = new DataSet();
                    dsCartReferences.Tables.Add(dtCartReferences);

                    // Call report viewer form
                    this.OpenReportViewer(Enums.ReportNameEnum.CardDMReferences, dsCartReferences);
                }
                else
                {
                    Classes.Common.ShowMessage("No records to print.");
                }
            }
            else
            {
                Classes.Common.ShowMessage("Please select Cart ID.");
            }
        }

        /// <summary>
        /// Function will perform settings for the form when the form
        /// first time gets loaded. Also fills cart combo box.
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.dtpFromDate.Value = DateTime.Now.Date.AddDays(-7);

            BL.Cart.FillCartIDCombobox(this.cboCart, true, SelectAllEnum.Select);

            this.cboCart.Select();
        }

        #endregion Functions

        #region Events

        private void CartDMScannerReportForm_Load(object sender, EventArgs e)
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
                this.OnOKClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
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

        private void CartDMScannerReportForm_KeyDown(object sender, KeyEventArgs e)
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

        private void cboCart_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCart.SelectedIndex > 0)
                {
                    if (this.cboCart.Text.Trim() != "<" + Enums.SelectAllEnum.Select + ">")
                    {
                        this.cartID = Convert.ToInt32(this.cboCart.Text.Trim());
                        this.btnOK.PerformClick();
                    }
                }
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
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}