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
    /// IncomingSoilChangeDivisionForm.cs - File name : This class file is the code behind file 
    /// for IncomingSoilChangeDivisionForm, which is used to change the division 
    /// for carts mistakly processed under different division.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12-April-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason :
    /// </history>
    
    public partial class IncomingSoilChangeDivisionForm : Form
    {
        #region Private Variables

        private int customerDivisionID = 0;
        private string customerDivision = string.Empty;
        private int customerID = 0;

        #endregion Private Variables

        #region Public Properties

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

        public int CustomerDivisionID
        {
            set
            {
                this.customerDivisionID = value;
            }
            get
            {
                return this.customerDivisionID;
            }
        }

        public string CustomerDivision
        {
            set
            {
                this.customerDivision = value;
            }
            get
            {
                return this.customerDivision;
            }
        }

        #endregion Public Properties

        #region Constructors

        public IncomingSoilChangeDivisionForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function fills drodown box when form loads and sets its selected value.
        /// Created By  : Suvarna S.    Date : 12-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            try
            {
                //this.cboDivision = BL.CustomerDivision.FillDivisionCombobox(
                //    this.cboDivision, true, Enums.SelectAllEnum.Select);

                //this.cboDivision.SelectedValue = this.customerDivisionID;

                List<Entities.CustomerwiseDivision> objCustomerDivision = new List<Entities.CustomerwiseDivision>();
                objCustomerDivision = BL.Customer.CustomerwiseDivisionSelectForSelected(
                    this.customerID);

                if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
                {
                    DataTable dtCustDiv = Classes.Common.ListToDataTable(objCustomerDivision);
                    dtCustDiv.Columns.Add("Division");

                    foreach (DataRow dtRow in dtCustDiv.Rows)
                    {
                        dtRow["Division"] = BL.CustomerDivision.GetCustomerDivision(
                            Convert.ToInt32(dtRow["CustomerDivisionID"]));
                    }

                    DataRow row = dtCustDiv.NewRow();

                    row["CustomerDivisionID"] = 0;
                    row["Division"] = "<Select>";

                    dtCustDiv.Rows.InsertAt(row, 0);

                    if ((dtCustDiv != null) && (dtCustDiv.Rows.Count > 0))
                    {
                        cboDivision.DataSource = dtCustDiv;
                        cboDivision.DisplayMember = "Division";
                        cboDivision.ValueMember = "CustomerDivisionID";

                        if (cboDivision.Items.Count > 0)
                        {
                            cboDivision.SelectedIndex = 0;
                        }
                    }

                    this.cboDivision.SelectedValue = this.customerDivisionID;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function sets values for properties after the selection of value is committed.
        /// Created By  : Suvarna S.    Date : 12-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCboDivisionSelectionChangeCommitted()
        {
            try
            {
                if (this.cboDivision.SelectedIndex != 0)
                {
                    this.customerDivisionID = Convert.ToInt32(this.cboDivision.SelectedValue);
                    this.customerDivision = this.cboDivision.Text.Trim();

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Events

        private void IncomingSoilChangeDivisionForm_Load(object sender, EventArgs e)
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

        private void cboDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.OnCboDivisionSelectionChangeCommitted();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}