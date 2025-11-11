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
    /// AncillaryChargesListForApplierForm.cs - File name : This class file is the code behind file 
    /// for AncillaryChargesListForApplierForm, 
    /// which is used to select ancillary charge that can be applied to DM while generating invoice.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 20-Dec-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class AncillaryChargesListForApplierForm : Form
    {
        #region Variables

        private int ancillaryChargeID = 0;
        private string ancillaryChargeName = string.Empty;
        private int quantity = 0;
        private string deliveryManifestNumber = string.Empty;

        #endregion Variables

        #region Public properties

        public int AncillaryChargeID
        {
            set
            {
                this.ancillaryChargeID = value;
            }
            get
            {
                return this.ancillaryChargeID;
            }
        }

        public string AncillaryChargeName
        {
            set
            {
                this.ancillaryChargeName = value;
            }
            get
            {
                return this.ancillaryChargeName;
            }
        }

        public int Quantity
        {
            set
            {
                this.quantity = value;
            }
            get
            {
                return this.quantity;
            }
        }

        public string DeliveryManifestNumber
        {
            set
            {
                this.deliveryManifestNumber = value;
            }
            get
            {
                return this.deliveryManifestNumber;
            }
        }

        #endregion Public properties

        #region Constructors

        public AncillaryChargesListForApplierForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does datagridview settings, when there are ancillary charges added to DM already.
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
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

            this.dgvAncillaryChargesList.Columns["Description"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvAncillaryChargesList.Columns["Unit"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["Quantity"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvAncillaryChargesList.Columns["Description"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            this.dgvAncillaryChargesList.Columns["Unit"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["Quantity"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvAncillaryChargesList.Columns["Description"].DisplayIndex = 0;
            this.dgvAncillaryChargesList.Columns["Unit"].DisplayIndex = 1;
            this.dgvAncillaryChargesList.Columns["Quantity"].DisplayIndex = 2;
            this.dgvAncillaryChargesList.Columns["ID"].DisplayIndex = 3;

            this.dgvAncillaryChargesList.Columns["Description"].Width = 
                ((this.dgvAncillaryChargesList.Width * 37) / 100);
            this.dgvAncillaryChargesList.Columns["Unit"].Width =
               ((this.dgvAncillaryChargesList.Width * 20) / 100);
            this.dgvAncillaryChargesList.Columns["Quantity"].Width =
                ((this.dgvAncillaryChargesList.Width * 20) / 100);
        }

        /// <summary>
        /// Function gets data from database and fills grid.
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            // If ancillary charges are already applied to DM.
            List<Entities.vwAncillaryChargesApplierSelection> objAncillaryChargesApplier =
                new List<Entities.vwAncillaryChargesApplierSelection>();
            objAncillaryChargesApplier = BL.AncillaryCharges.AncillaryChargesApplierSelect(
                this.deliveryManifestNumber);

            DataTable dtAncillaryCharge = new DataTable();

            this.dgvAncillaryChargesList.Rows.Clear();

            if ((objAncillaryChargesApplier != null) && (objAncillaryChargesApplier.Count > 0))
            {
                dtAncillaryCharge = Classes.Common.ListToDataTable(objAncillaryChargesApplier);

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

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Unit"])))
                        {
                            this.dgvAncillaryChargesList.Rows[counter].Cells["Unit"].Value =
                                Convert.ToString(dtRow["Unit"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Quantity"])))
                        {
                            this.dgvAncillaryChargesList.Rows[counter].Cells["Quantity"].Value =
                                Convert.ToString(dtRow["Quantity"]);
                        }
                        else
                        {
                            this.dgvAncillaryChargesList.Rows[counter].Cells["Quantity"].Value = 0;
                        }

                        counter++;
                    }
                   
                    this.SetGrid();
                }
            }
        }

        /// <summary>
        /// Function will save ancillary charges against the DM selected into database.
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void ApplyCharges()
        {
            if (this.dgvAncillaryChargesList.Rows.Count > 0)
            {
                // Delete all charges for selected delivery manifest
                BL.AncillaryCharges.AncillaryChargesApplierDelete(this.deliveryManifestNumber);

                // Add all charges which are applied to database for selected delivery manifest.
                foreach (DataGridViewRow dgvRow in this.dgvAncillaryChargesList.Rows)
                {
                    Entities.AncillaryChargesApplier objAncillaryChargesApplier =
                            new Entities.AncillaryChargesApplier();
                    objAncillaryChargesApplier.ManifestNumber = this.deliveryManifestNumber;

                    if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["ID"].Value)))
                    {
                        objAncillaryChargesApplier.AncillaryChargeID =
                            Convert.ToInt32(dgvRow.Cells["ID"].Value);
                    }
                    else
                    {
                        objAncillaryChargesApplier.AncillaryChargeID = 0;
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["Quantity"].Value)))
                    {
                        objAncillaryChargesApplier.Quantity =
                            Convert.ToString(dgvRow.Cells["Quantity"].Value);
                    }
                    else
                    {
                        objAncillaryChargesApplier.Quantity = "0";
                    }

                    objAncillaryChargesApplier.CreatedBy = TenderCareInformationSystemForm.UserID;
                    objAncillaryChargesApplier.CreatedDate = DateTime.Now;

                    BL.AncillaryCharges.AncillaryChargesApplierInsert(objAncillaryChargesApplier);
                }
            }
            else
            {
                BL.AncillaryCharges.AncillaryChargesApplierDelete(this.deliveryManifestNumber);
            }

            this.Close();
        }

        /// <summary>
        /// Function does validation of quantity entered,
        /// checkes for whether the entered quanity is in its limit mentioned in defination.
        /// Created By  : Suvarna S.    Date : 04-January-2011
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
            }
        }

        /// <summary>
        /// Function deletes Ancillary charges applied to DM
        /// Created By  : Suvarna S.    Date : 04-January-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnQuantityLeave()
        {
            // Check min and max limit for the value entered
            if (this.dgvAncillaryChargesList.SelectedRows.Count > 0)
            {
                List<Entities.AncillaryCharge> objAncillaryChargeDetails =
                BL.AncillaryCharges.AncillaryChargesSelectSingleByName(Convert.ToString(
                this.dgvAncillaryChargesList.SelectedRows[0].Cells["Description"].Value));

                double min = 0;
                double max = 0;

                if ((objAncillaryChargeDetails != null) && (objAncillaryChargeDetails.Count > 0))
                {
                    min = Convert.ToDouble(objAncillaryChargeDetails[0].MinValue);
                    max = Convert.ToDouble(objAncillaryChargeDetails[0].MaxValue);

                    if (!string.IsNullOrEmpty(this.txtQuantity.Text.Trim()))
                    {
                        if (Convert.ToDouble(this.txtQuantity.Text.Trim()) < min)
                        {
                            MessageBox.Show("Quanity is not in limits defined.");
                            this.txtQuantity.Text = string.Empty;
                            this.txtQuantity.Focus();
                        }
                        else
                        {
                            if (Convert.ToDouble(this.txtQuantity.Text.Trim()) > max)
                            {
                                MessageBox.Show("Quanity is not in limits defined.");
                                this.txtQuantity.Text = string.Empty;
                                this.txtQuantity.Focus();
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Function gets decimal places for selected charge from database on displays in the textbox.
        /// Created By  : Suvarna S.    Date : 04-January-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnDataGridViewSelectionChanged()
        {
            if (this.dgvAncillaryChargesList.SelectedRows.Count > 0)
            {
                List<Entities.AncillaryCharge> objAncillaryChargeDetails =
                BL.AncillaryCharges.AncillaryChargesSelectSingleByName(Convert.ToString(
                this.dgvAncillaryChargesList.SelectedRows[0].Cells["Description"].Value));

                if ((objAncillaryChargeDetails != null) && (objAncillaryChargeDetails.Count > 0))
                {
                    this.txtQuantity.DecimalAfter = objAncillaryChargeDetails[0].DecimalPlaces;

                    this.txtQuantity.Text = Convert.ToString(
                        this.dgvAncillaryChargesList.SelectedRows[0].Cells["Quantity"].Value);
                }
            }
        }

        /// <summary>
        /// Function adds columns in datagridview and fills grid on formload
        /// Created By  : Suvarna S.    Date : 04-January-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFromLoad()
        {
            this.dgvAncillaryChargesList.Columns.Add("ID", "ID");
            this.dgvAncillaryChargesList.Columns.Add("Description", "Description");
            this.dgvAncillaryChargesList.Columns.Add("Unit", "Unit");
            this.dgvAncillaryChargesList.Columns.Add("Quantity", "Quantity");

            this.FillGrid();
        }

        #endregion Functions

        #region Events

        private void AncillaryChargesListForApplierForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFromLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.dgvAncillaryChargesList.SelectedRows[0].Cells["Quantity"].Value = 
                    this.txtQuantity.Text;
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
                this.ApplyCharges();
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

        private void AncillaryChargesListForApplierForm_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvAncillaryChargesList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                this.OnDataGridViewSelectionChanged();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtQuantity_Leave(object sender, EventArgs e)
        {
            try
            {
                this.OnQuantityLeave();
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

        #endregion Events
    }
}