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
    /// AncillaryChargesCustomerwiseForm.cs - File name : This class file is the code behind file 
    /// for AncillaryChargesCustomerwiseForm, which is used to define customerwise ancillary charges.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 17-Feb-2012
    /// Modified By     : Suvarna S.
    /// Modified Date   : 20-Feb-2012
    /// Modified Reason : Continued working
    /// </history>

    public partial class AncillaryChargesCustomerwiseForm : Form
    {
        #region Variables

        private int customerID = 0;
        
        #endregion Variables

        #region Constructors

        public AncillaryChargesCustomerwiseForm()
        {
            InitializeComponent();
        }

        public AncillaryChargesCustomerwiseForm(int custID)
        {
            InitializeComponent();
            this.customerID = custID;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does datagridview settings.
        /// Created By  : Suvarna S.    Date : 17-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            if (this.dgvAncillaryChargesList.Rows.Count > 0)
            {
                this.dgvAncillaryChargesList.Columns["Delete"].Visible = true;
            }
            else
            {
                this.dgvAncillaryChargesList.Columns["Delete"].Visible = false;
            }

            this.dgvAncillaryChargesList.Columns["ID"].Visible = false;
            this.dgvAncillaryChargesList.Columns["Unit"].Visible = false;

            this.dgvAncillaryChargesList.Columns["Description"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvAncillaryChargesList.Columns["Unit"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["Charge"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvAncillaryChargesList.Columns["Description"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            this.dgvAncillaryChargesList.Columns["Unit"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["Charge"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvAncillaryChargesList.Columns["Description"].DisplayIndex = 0;
            this.dgvAncillaryChargesList.Columns["Unit"].DisplayIndex = 1;
            this.dgvAncillaryChargesList.Columns["Charge"].DisplayIndex = 2;
            this.dgvAncillaryChargesList.Columns["ID"].DisplayIndex = 3;

            this.dgvAncillaryChargesList.Columns["Description"].Width =
                ((this.dgvAncillaryChargesList.Width * 57) / 100);
            this.dgvAncillaryChargesList.Columns["Charge"].Width =
                ((this.dgvAncillaryChargesList.Width * 20) / 100);
        }

        /// <summary>
        /// Function gets data from database and fills grid.
        /// Created By  : Suvarna S.    Date : 17-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            // If ancillary charges are already applied to DM.
            List<Entities.vwAncillaryChargesCustomerwise> objAncillaryCharge =
                new List<Entities.vwAncillaryChargesCustomerwise>();
            objAncillaryCharge = 
                BL.AncillaryCharges.AncillaryChargesCustomerwiseSelect(this.customerID);

            DataTable dtAncillaryCharge = new DataTable();

            this.dgvAncillaryChargesList.Rows.Clear();

            // If the values are applied fill grid with those values.
            if ((objAncillaryCharge != null) && (objAncillaryCharge.Count > 0))
            {
                dtAncillaryCharge = Classes.Common.ListToDataTable(objAncillaryCharge);

                if ((dtAncillaryCharge != null) && (dtAncillaryCharge.Rows.Count > 0))
                {
                    int counter = 0;

                    foreach (DataRow dtRow in dtAncillaryCharge.Rows)
                    {
                        this.dgvAncillaryChargesList.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                        {
                            this.dgvAncillaryChargesList.Rows[counter].Cells["ID"].Value =
                                Convert.ToString(dtRow["AncillaryChargeID"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Description"])))
                        {
                            this.dgvAncillaryChargesList.Rows[counter].Cells["Description"].Value =
                                Convert.ToString(dtRow["Description"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AncillaryCharge"])))
                        {
                            this.dgvAncillaryChargesList.Rows[counter].Cells["Charge"].Value =
                                Convert.ToString(dtRow["AncillaryCharge"]);
                        }
                        else
                        {
                            this.dgvAncillaryChargesList.Rows[counter].Cells["Charge"].Value = 0;
                        }

                        counter++;
                    }

                    // Perform set grid.
                    this.SetGrid();
                }
            }
        }

        /// <summary>
        /// Function adds columns in datagridview and fills grid on formload
        /// Created By  : Suvarna S.    Date : 17-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            // Add columns to datagridview.
            this.dgvAncillaryChargesList.Columns.Add("ID", "ID");
            this.dgvAncillaryChargesList.Columns.Add("Description", "Description");
            this.dgvAncillaryChargesList.Columns.Add("Unit", "Unit");
            this.dgvAncillaryChargesList.Columns.Add("Charge", "Charge");

            // Fill datagridview.
            this.FillGrid();
        }

        /// <summary>
        /// Function will save ancillary charges against the customer selected into database.
        /// Created By  : Suvarna S.    Date : 17-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            // Loop through each row of datagridview
            foreach (DataGridViewRow dgvRow in this.dgvAncillaryChargesList.Rows)
            {
                List<Entities.AncillaryChargesCustomerwise> objAncillaryCharges =
                    new List<Entities.AncillaryChargesCustomerwise>();

                objAncillaryCharges = BL.AncillaryCharges.AncillaryChargesCustomerwiseSelectSingle(
                    this.customerID, Convert.ToInt32(dgvRow.Cells["ID"].Value));

                Entities.AncillaryChargesCustomerwise objAncillaryChargesCustomerwise =
                        new Entities.AncillaryChargesCustomerwise();
                objAncillaryChargesCustomerwise.CustomerID = this.customerID;
                objAncillaryChargesCustomerwise.AncillaryChargeID = 
                    Convert.ToInt32(dgvRow.Cells["ID"].Value);
                objAncillaryChargesCustomerwise.AncillaryCharge = 
                    Convert.ToString(dgvRow.Cells["Charge"].Value);
                objAncillaryChargesCustomerwise.CreatedBy = TenderCareInformationSystemForm.UserID;

                // If charge is already applied update id else insert it.
                if ((objAncillaryCharges != null) && (objAncillaryCharges.Count > 0))
                {
                    BL.AncillaryCharges.AncillaryChargesCustomerwiseUpdate(
                        objAncillaryChargesCustomerwise);
                }
                else
                {
                    BL.AncillaryCharges.AncillaryChargesCustomerwiseInsert(
                        objAncillaryChargesCustomerwise);
                }
            }

            this.Close();
        }

        /// <summary>
        /// Function will delete selected ancillary change for current customer.
        /// Created By  : Suvarna S.    Date : 17-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DeleteAncillaryCharge()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(
                this.dgvAncillaryChargesList.SelectedRows[0].Cells["ID"].Value)))
            {
                int index = this.dgvAncillaryChargesList.SelectedRows[0].Index;

                int id = Convert.ToInt32(
                                this.dgvAncillaryChargesList.SelectedRows[0].Cells["ID"].Value);

                // Delete record from datagridview.
                if (this.dgvAncillaryChargesList.Rows.Count > 0)
                {
                    this.dgvAncillaryChargesList.Rows.RemoveAt(index);
                }

                if (index != 0)
                {
                    if (this.dgvAncillaryChargesList.Rows.Count > index)
                    {
                        this.dgvAncillaryChargesList.Rows[index - 1].Selected = true;
                    }
                    else if (this.dgvAncillaryChargesList.Rows.Count > 0)
                    {
                        this.dgvAncillaryChargesList.Rows
                            [this.dgvAncillaryChargesList.Rows.Count - 1].Selected = true;
                    }
                }
                else
                {
                    if (this.dgvAncillaryChargesList.Rows.Count > 0)
                    {
                        this.dgvAncillaryChargesList.Rows[0].Selected = true;
                    }
                }

                // Delete ancillary charge entry from database as well
                BL.AncillaryCharges.AncillaryChargesCustomerwiseDelete(this.customerID, id);
            }
        }

        #endregion Functions

        #region Events

        private void AncillaryChargesCustomerwiseForm_Load(object sender, EventArgs e)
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

        private void AncillaryChargesCustomerwiseForm_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvAncillaryChargesList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        this.DeleteAncillaryCharge();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCharge_TextChanged(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    this.dgvAncillaryChargesList.SelectedRows[0].Cells["Charge"].Value =
                        this.txtCharge.Text;
                }
                catch (Exception ex)
                {
                    Classes.Common.DisplayError(ex);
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