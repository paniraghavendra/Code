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
    /// AncillaryChargesApplierForm.cs - File name : fThis class file is the code behind file for 
    /// AncillaryChargesApplierForm, which is used to display list of DM's to apply ancillary charges.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 16-Dec-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class AncillaryChargesApplierForm : Form
    {
        #region Private variables

        private string caption = string.Empty;
        private bool handleFlag = false;
        private bool enterFlag = false;
        private bool downFlag = false;

        #endregion Private variables

        #region Constructors

        public AncillaryChargesApplierForm()
        {
            InitializeComponent();
        }

        public AncillaryChargesApplierForm(string menuCaption)
        {
            InitializeComponent();
            this.caption = menuCaption;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function generates filter string to fill list
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>filer string</returns>
        private string GetFilterString()
        {
            string filter = string.Empty;

            filter = "DateTimeDisplay >= #" + this.dtpDateFrom.Value.ToShortDateString() + "#" +
                   " AND DateTimeDisplay <= #" + this.dtpDateTo.Value.ToShortDateString() + "#";
            
            if (!string.IsNullOrEmpty(this.txtCustomerLookup.Text.Trim()))
            {
                filter = "CustomerName LIKE '%" +
                    this.txtCustomerLookup.Text.Trim().Replace("'", "''") + "%'";
            }

            if (!string.IsNullOrEmpty(this.txtCustomerDivisionLookup.Text.Trim()))
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND Division LIKE '%" +
                        this.txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'";
                }
                else
                {
                    filter = "Division LIKE '%" +
                        txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'";
                }
            }

            if (this.cboManifestNumberFrom.Text != "<" + Enums.SelectAllEnum.All + ">")
            {
                if ((this.cboManifestNumberFrom.Text.Trim() != "0") 
                    && (!string.IsNullOrEmpty(
                        this.cboManifestNumberFrom.Text.Trim().Substring(5, 6))))
                {
                    filter = filter + " AND IntManifestNumber <= '" + 
                        this.cboManifestNumberFrom.Text.Trim().Substring(5, 6) + "'";
                }
            }

            if (this.cboManifestNumberTo.Text != "<" + Enums.SelectAllEnum.All + ">")
            {
                if ((this.cboManifestNumberTo.Text.Trim() != "0") 
                    && (!string.IsNullOrEmpty(this.cboManifestNumberTo.Text.Trim().Substring(5, 6))))
                {
                    filter = filter + " AND IntManifestNumber >= '" + 
                        this.cboManifestNumberTo.Text.Trim().Substring(5, 6) + "'";
                }
            }

            return filter;
        }

        /// <summary>
        /// Function gets data from database and applies filter to it.
        /// Also displays row count on the label.
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable GetFilteredDatatable()
        {
            // Get data
            List<Entities.vwAncillaryChargesApplier> objAncillaryCharges =
                new List<Entities.vwAncillaryChargesApplier>();
            objAncillaryCharges = BL.AncillaryCharges.vwAncillaryChargesApplierSelect();

            DataTable dtAncillaryCharges = Classes.Common.ListToDataTable(objAncillaryCharges);

            // Get total row count
            double totalRowCount = dtAncillaryCharges.Rows.Count;

            DataView dvFilter = dtAncillaryCharges.DefaultView;

            // Create filter string
            string filter = this.GetFilterString();

            dvFilter.RowFilter = filter;
            dtAncillaryCharges = dvFilter.ToTable();

            // Display label for DataGridView showing number of records in DataGridView
            double filteredRowCount = dtAncillaryCharges.Rows.Count;

            double percentage = 0;

            if (totalRowCount > 0)
            {
                percentage = filteredRowCount / totalRowCount * 100;
                percentage = Math.Round(percentage);
            }

            // Display row count on lable
            if (filteredRowCount > 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " +
                    totalRowCount + " (" + percentage + "%)";
            }
            else if (filteredRowCount == 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + filteredRowCount + " row out of " +
                    totalRowCount + " (" + percentage + "%)";
            }
            else
            {
                this.lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " +
                    totalRowCount + " (" + percentage + "%)";
            }

            return dtAncillaryCharges;
        }

        /// <summary>
        /// Function gets datatable and fills datagridview by iterating it.
        /// Created By  : Suvarna S.    Date : 16-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            if (this.dgvDMList.Columns.Count > 0)
            {
                this.dgvDMList.Rows.Clear();

                DataTable dtAncillaryCharges = this.GetFilteredDatatable();

                if ((dtAncillaryCharges != null) 
                    && (dtAncillaryCharges.Rows.Count > 0))
                {
                    int j = 0;

                    // Iterate filtered datatable and fill datagridview.
                    foreach (DataRow dtRow in dtAncillaryCharges.Rows)
                    {
                        this.dgvDMList.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                        {
                            this.dgvDMList.Rows[j].Cells["ID"].Value = dtRow["ID"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestNumber"])))
                        {
                            this.dgvDMList.Rows[j].Cells["ManifestNumber"].Value = 
                                dtRow["ManifestNumber"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CustomerName"])))
                        {
                            this.dgvDMList.Rows[j].Cells["CustomerName"].Value = 
                                dtRow["CustomerName"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                        {
                            this.dgvDMList.Rows[j].Cells["Division"].Value = dtRow["Division"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DateTimeOrderBy"])))
                        {
                            this.dgvDMList.Rows[j].Cells["DateTimeOrderBy"].Value = 
                                dtRow["DateTimeOrderBy"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DateTimeDisplay"])))
                        {
                            this.dgvDMList.Rows[j].Cells["DateTimeDisplay"].Value = 
                                dtRow["DateTimeDisplay"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AmPm"])))
                        {
                            this.dgvDMList.Rows[j].Cells["AmPm"].Value = dtRow["AmPm"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RoomC"])))
                        {
                            this.dgvDMList.Rows[j].Cells["RoomC"].Value = dtRow["RoomC"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["FAndBCount"])))
                        {
                            this.dgvDMList.Rows[j].Cells["FAndBCount"].Value = dtRow["FAndBCount"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["SpaC"])))
                        {
                            this.dgvDMList.Rows[j].Cells["SpaC"].Value = dtRow["SpaC"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AcC"])))
                        {
                            this.dgvDMList.Rows[j].Cells["AcC"].Value = dtRow["AcC"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DriverName"])))
                        {
                            this.dgvDMList.Rows[j].Cells["DriverName"].Value = dtRow["DriverName"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["WeighmasterName"])))
                        {
                            this.dgvDMList.Rows[j].Cells["WeighmasterName"].Value = 
                                dtRow["WeighmasterName"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CustomerID"])))
                        {
                            this.dgvDMList.Rows[j].Cells["CustomerID"].Value = dtRow["CustomerID"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["WeighMasterID"])))
                        {
                            this.dgvDMList.Rows[j].Cells["WeighMasterID"].Value = 
                                dtRow["WeighMasterID"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DriverID"])))
                        {
                            this.dgvDMList.Rows[j].Cells["DriverID"].Value = dtRow["DriverID"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryMethod"])))
                        {
                            this.dgvDMList.Rows[j].Cells["DeliveryMethod"].Value = 
                                dtRow["DeliveryMethod"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CartsPickedup"])))
                        {
                            this.dgvDMList.Rows[j].Cells["CartsPickedup"].Value = 
                                dtRow["CartsPickedup"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Notes"])))
                        {
                            this.dgvDMList.Rows[j].Cells["Notes"].Value = dtRow["Notes"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["IsInvoiced"])))
                        {
                            this.dgvDMList.Rows[j].Cells["IsInvoiced"].Value = dtRow["IsInvoiced"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["InvoiceNumber"])))
                        {
                            this.dgvDMList.Rows[j].Cells["InvoiceNumber"].Value = 
                                dtRow["InvoiceNumber"];
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CustomerDivisionID"])))
                        {
                            this.dgvDMList.Rows[j].Cells["CustomerDivisionID"].Value = 
                                dtRow["CustomerDivisionID"];
                        }

                        j++;
                    }
                }

                this.SetGrid();
            }
        }

        /// <summary>
        /// Function sets colum visibility for datagridview.
        /// Created By  : Suvarna S.    Date : 16-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnVisibility()
        {
            this.dgvDMList.Columns["ID"].Visible = false;
            this.dgvDMList.Columns["DateTimeOrderBy"].Visible = false;
            this.dgvDMList.Columns["AmPm"].Visible = false;
            this.dgvDMList.Columns["CustomerID"].Visible = false;
            this.dgvDMList.Columns["WeighMasterID"].Visible = false;
            this.dgvDMList.Columns["DriverID"].Visible = false;
            this.dgvDMList.Columns["DeliveryMethod"].Visible = false;
            this.dgvDMList.Columns["CartsPickedup"].Visible = false;
            this.dgvDMList.Columns["Notes"].Visible = false;
            this.dgvDMList.Columns["IsInvoiced"].Visible = false;
            this.dgvDMList.Columns["InvoiceNumber"].Visible = false;
            this.dgvDMList.Columns["CustomerDivisionID"].Visible = false;
            this.dgvDMList.Columns["IntManifestNumber"].Visible = false;
        }

        /// <summary>
        /// Function does datagridview settings.
        /// Created By  : Suvarna S.    Date : 16-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.SetColumnVisibility();

            this.dgvDMList.Columns["RoomC"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["FAndBCount"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["SpaC"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["AcC"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            this.dgvDMList.Columns["RoomC"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["FAndBCount"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["SpaC"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["AcC"].HeaderCell.Style.Alignment =
              DataGridViewContentAlignment.MiddleRight;

            this.dgvDMList.Columns["ManifestNumber"].Width = ((this.dgvDMList.Width * 9) / 100);
            this.dgvDMList.Columns["CustomerName"].Width = ((this.dgvDMList.Width * 9) / 100);
            this.dgvDMList.Columns["Division"].Width = ((this.dgvDMList.Width * 8) / 100);
            this.dgvDMList.Columns["DateTimeDisplay"].Width = ((this.dgvDMList.Width * 13) / 100);
            this.dgvDMList.Columns["RoomC"].Width = ((this.dgvDMList.Width * 7) / 100);
            this.dgvDMList.Columns["FAndBCount"].Width = ((this.dgvDMList.Width * 7) / 100);
            this.dgvDMList.Columns["SpaC"].Width = ((this.dgvDMList.Width * 7) / 100);
            this.dgvDMList.Columns["AcC"].Width = ((this.dgvDMList.Width * 7) / 100);
            this.dgvDMList.Columns["DriverName"].Width = ((this.dgvDMList.Width * 15) / 100);
            this.dgvDMList.Columns["WeighmasterName"].Width = ((this.dgvDMList.Width * 16) / 100);
        }

        /// <summary>
        /// Function clear filters set.
        /// Created By  : Suvarna S.    Date : 16-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void ClearFilters()
        {
            this.txtCustomerLookup.Text = string.Empty;
            this.txtCustomerDivisionLookup.Text = string.Empty;
            this.cboManifestNumberFrom.Text = string.Empty;
            this.cboManifestNumberTo.Text = string.Empty;
            this.dtpDateFrom.Value = DateTime.Now;
            this.dtpDateTo.Value = DateTime.Now;

            this.FillGrid();
        }

        /// <summary>
        /// Function opens list of ancillary charges available to apply.
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool OpenAncillaryChargesApplierForm()
        {
            bool validateCharge = true;

            if (this.dgvDMList.SelectedRows.Count > 0)
            {
                string manifestNumber = Convert.ToString(
                    this.dgvDMList.SelectedRows[0].Cells["ManifestNumber"].Value);
                AncillaryChargesListForApplierForm objAncillaryChargesListForApplierForm =
                    new AncillaryChargesListForApplierForm();
                objAncillaryChargesListForApplierForm.DeliveryManifestNumber = manifestNumber;
                objAncillaryChargesListForApplierForm.ShowDialog();
            }

            return validateCharge;
        }

        /// <summary>
        /// Function does form level settings and fills grid.
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            List<Entities.vwMinDateFromManifestForNotYetInvoiced> objMinDate = 
                new List<Entities.vwMinDateFromManifestForNotYetInvoiced>();
            objMinDate = BL.Manifest.vwMinDateFromManifestForNotYetInvoicedSelect();

            if ((objMinDate != null) 
                && (objMinDate.Count > 0))
            {
                this.dtpDateFrom.Value = Convert.ToDateTime(objMinDate[0].DateTime);
            }
            else
            {
                this.dtpDateFrom.Value = DateTime.Now.Date.AddDays(-15);
            }

            BL.Manifest.FillManifestNumberCombobox(
                this.cboManifestNumberFrom, true, Enums.SelectAllEnum.All);
            BL.Manifest.FillManifestNumberCombobox(
                this.cboManifestNumberTo, true, Enums.SelectAllEnum.All);

            this.dgvDMList.Columns.Add("ID", "ID");
            this.dgvDMList.Columns.Add("ManifestNumber", "Delivery Manifest #");
            this.dgvDMList.Columns.Add("CustomerName", "Customer");
            this.dgvDMList.Columns.Add("Division", "Division");
            this.dgvDMList.Columns.Add("DateTimeOrderBy", "DateTime Order By");
            this.dgvDMList.Columns.Add("DateTimeDisplay", "DateTime Display");
            this.dgvDMList.Columns.Add("AmPm", "");
            this.dgvDMList.Columns.Add("RoomC", "Room");
            this.dgvDMList.Columns.Add("FAndBCount", "F & B");
            this.dgvDMList.Columns.Add("SpaC", "Spa");
            this.dgvDMList.Columns.Add("AcC", "Ancillary Charges");
            this.dgvDMList.Columns.Add("DriverName", "Driver");
            this.dgvDMList.Columns.Add("WeighmasterName", "Weighmaster");
            this.dgvDMList.Columns.Add("CustomerID", "CustomerID");
            this.dgvDMList.Columns.Add("WeighMasterID", "WeighMasterID");
            this.dgvDMList.Columns.Add("DriverID", "DriverID");
            this.dgvDMList.Columns.Add("DeliveryMethod", "DeliveryMethod");
            this.dgvDMList.Columns.Add("CartsPickedup", "CartsPickedup");
            this.dgvDMList.Columns.Add("Notes", "Notes");
            this.dgvDMList.Columns.Add("IsInvoiced", "IsInvoiced");
            this.dgvDMList.Columns.Add("InvoiceNumber", "InvoiceNumber");
            this.dgvDMList.Columns.Add("CustomerDivisionID", "CustomerDivisionID");
            this.dgvDMList.Columns.Add("IntManifestNumber", "IntManifestNumber");

            this.FillGrid();
        }

        #endregion Functions

        #region Events

        private void AncillaryChargesApplierForm_Load(object sender, EventArgs e)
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

        private void dgvDMList_KeyDown(object sender, KeyEventArgs e)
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

        private void txtCustomerLookup_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerLookup_Leave(object sender, EventArgs e)
        {
            try
            {
                this.txtCustomerDivisionLookup.Select();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvDMList.Focus();
                    this.txtCustomerLookup.Text = Convert.ToString(e.Row[1]);
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCustomerLookup.Focus();
                }

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void AncillaryChargesApplierForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        this.ClearFilters();
                        break;

                    case Keys.Escape:
                        if (
                            ((!string.IsNullOrEmpty(Convert.ToString(
                            (CustomControls.CustomBaseLookupTextBox)(txtCustomerLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCustomerLookup)).
                        IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(Convert.ToString(
                            (CustomControls.CustomBaseLookupTextBox)(
                            this.txtCustomerDivisionLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup)).
                        IsDropDownPopulated == false)
                            )
                        {
                            this.Close();
                        }
                        break;

                    case Keys.Down:
                        this.downFlag = true;
                        break;

                    case Keys.Enter:
                        this.enterFlag = true;
                        if (this.handleFlag)
                        {
                            this.FillGrid();
                        }
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_Leave(object sender, EventArgs e)
        {
            try
            {
                this.cboManifestNumberFrom.Focus();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvDMList.Focus();
                    this.txtCustomerDivisionLookup.Text = Convert.ToString(e.Row[1]);
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCustomerDivisionLookup.Focus();
                }

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dtpDateFrom_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dtpDateTo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dtpDateTo_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dtpDateTo_Leave(object sender, EventArgs e)
        {
            try
            {
                this.txtCustomerLookup.Select();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvDMList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                this.OpenAncillaryChargesApplierForm();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboManifestNumberFrom_Leave(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboManifestNumberTo_Leave(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboManifestNumberFrom_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboManifestNumberTo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events

        private void AncillaryChargesApplierForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }
    }
}