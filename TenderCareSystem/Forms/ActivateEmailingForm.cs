using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using Entities;
using System.Data.Objects;

namespace TenderCareSystem
{
    public partial class ActivateEmailingForm : Form
    {
        #region Private Variables

        //private string menuName;
        private string caption = string.Empty;
        //private OperationEnum operation;
        private int selectedIndex;
        private int id=0;
        private int customerID;
        private bool EmailReport = false;
        private int reportID;

        #endregion Private Variables

        public int CustomerID
        {
            set
            {
                this.customerID = value;
            }
            get
            {
                return this.customerID;
            }
        }

        public int ReportID
        {
            set
            {
                this.reportID = value;
            }
            get
            {
                return this.reportID;
            }
        }

        #region Constructors
        public ActivateEmailingForm()
        {
            InitializeComponent();
        }

        public ActivateEmailingForm(string menuName)
        {
            // TODO: Complete member initialization
            InitializeComponent();
            this.caption = menuName;
        }

        #endregion Constructors

        #region Events

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCustomer.SelectedIndex != 0)
                {
                    this.FillGrid(Convert.ToInt32(this.cboCustomer.SelectedValue));
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void ActivateEmailingForm_Load(object sender, EventArgs e)
        {
            this.Text = Classes.Common.FormCaption(this.caption + "\\" + this.Text);
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateReportEmailing();
                Common.ConfirmMessageOK("Customer Emailing Feature is Updated for Reports");
            }
            catch (Exception ex)
            {
                Common.ConfirmMessageRetryCancel(ex.Message);
            }
        }

        #endregion Events

        #region Methods
        /// <summary>
        /// Function fills datagridview
        /// Created By  : Ravi K.    Date : 15th March 2013
        /// Modified By :     Date : 
        /// Mod Reason  : 
        /// </summary>
        private void FillGrid(int customerID)
        {
            if (dgvReportsList.Columns.Count == 1)
            {
                dgvReportsList.Columns.Add("ID", "ID");
                //dgvReportsList.Columns.Add("MailingStatus", "Report Email Status");
                dgvReportsList.Columns.Add("CustomerID", "Customer ID");
                dgvReportsList.Columns.Add("ReportName", "Report Name");

                this.dgvReportsList.ColumnHeadersDefaultCellStyle.Font =
                    new Font(this.dgvReportsList.ColumnHeadersDefaultCellStyle.Font, FontStyle.Italic);
            }

            List<SelectSingleCustomersReports_Result> objReports = new List<SelectSingleCustomersReports_Result>();
            objReports = BL.Customer.SelectSingleCustomersReports(customerID);

            DataTable dtReports = Classes.Common.ListToDataTable(objReports);
            int totalRowCount = dtReports.Rows.Count;

            int filteredRowCount = dtReports.Rows.Count;

            if (filteredRowCount > 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
            }
            else if (filteredRowCount == 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " row out of " + totalRowCount;
            }
            else
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
            }

            tlpRowLable.Size = lblRowsOutOf.Size;
            tlpRowLable.Location = new Point(200, -4);

            dgvReportsList.Rows.Clear();
            int count = dtReports.Rows.Count;

            int j = 0;

            foreach (DataRow row in dtReports.Rows)
            {
                dgvReportsList.Rows.Add();

                if (VC.ToString(row["ID"]) != null)
                {
                    dgvReportsList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                    if (Convert.ToInt32(row["ID"]) == id)
                    {
                        selectedIndex = Convert.ToInt32(dgvReportsList.Rows[j].Index);
                    }
                }

                if (VC.ToString(row["CustomerID"]) != null)
                {
                    dgvReportsList.Rows[j].Cells["CustomerID"].Value = VC.ToString(row["CustomerID"]);
                }

                if (VC.ToString(row["ReportName"]) != null)
                {
                    dgvReportsList.Rows[j].Cells["ReportName"].Value = VC.ToString(row["ReportName"]);
                }

                if (row["MailingStatus"] != null)
                {
                    switch (Convert.ToBoolean(row["MailingStatus"]))
                    {
                        case true:
                            dgvReportsList.Rows[j].Cells["chkMailStatus"].Value = CheckState.Checked;
                            //VC.ToBoolean(StatusEnum.Active);
                            break;

                        default:
                            dgvReportsList.Rows[j].Cells["chkMailStatus"].Value = CheckState.Unchecked;
                            break;
                    }
                }
                j++;
            }

            SetGrid();
        }

        /// <summary>
        /// Created By: Ravi        Date: 15th March 2013
        /// Remarks: To Set the fetched values to the Grid.
        /// </summary>
        private void SetGrid()
        {
            dgvReportsList.Columns["ID"].Visible = false;
            dgvReportsList.Columns["CustomerID"].Visible = false;

            dgvReportsList.Columns["ReportName"].Width = ((dgvReportsList.Width * 16) / 100);
            dgvReportsList.Columns["chkMailStatus"].Width = ((dgvReportsList.Width * 20) / 100);

        }

        /// <summary>
        /// Function sets datagridview columns valuetype and text alignment.
        /// Created By  : Ravi K.    Date : 15th March 2013
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetColumnDefaultValuesAndTextAlignment()
        {
            this.dgvReportsList.Columns["MailingStatus"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvReportsList.Columns["CustomerID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvReportsList.Columns["ReportName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvReportsList.Columns["MailingStatus"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvReportsList.Columns["CustomerID"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvReportsList.Columns["ReportName"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function sets datagridview columns and text alignment.
        /// Created By  : Ravi K.    Date : 15th March 2013
        /// Modified By :            Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetGridInCreateMode()
        {
            this.SetColumnDefaultValuesAndTextAlignment();
        }

        /// <summary>
        /// Function fills datagridview
        /// Created By  : Ravi K.    Date : 19th March 2013
        /// Modified By :            Date : 
        /// Mod Reason  : 
        /// </summary>
        private void UpdateReportEmailing()
        {
            if (this.cboCustomer.SelectedIndex != 0)
            {
                int i = 0;
                foreach (DataGridViewRow dgvRow in this.dgvReportsList.Rows)
                {
                    if (dgvRow.Cells[0].Selected)
                    {
                        if (dgvRow.Cells[0].Value != null)
                        {
                            this.CustomerID =Convert.ToInt32(this.cboCustomer.SelectedValue.ToString());
                            this.EmailReport = Convert.ToBoolean(dgvRow.Cells[0].Value);
                            this.ReportID = Convert.ToInt32(dgvRow.Cells[1].Value.ToString());

                            if (this.EmailReport)
                            {
                                BL.Customer.UpdateCustomerEmailReportStatus(this.CustomerID, this.EmailReport, this.ReportID);
                            }
                            else
                            {
                                BL.Customer.UpdateCustomerEmailReportStatus(this.CustomerID, this.EmailReport, this.ReportID);
                            }
                            i = i + 1;
                        }
                    }
                }
            }
            else
            {
                Common.ConfirmMessageRetryCancel("Please Select a Valid Customer");
            }
        }
        #endregion Methods
    }
}