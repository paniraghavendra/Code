using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;
using CustomControls;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Classes;

namespace TenderCareSystem.LookupControls
{
    /// <summary>
    /// CustomerDivisionLookupTextBox control is inherited from base control CustomBaseLookupTextBox
    /// for filter functionality    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 02/18/2011(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class CustomerDivisionLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public CustomerDivisionLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<CustomerDivisionName> CustomerDivisionNameSelect()
        {
            TenderCareSystem.Forms.UserListForm obj = new Forms.UserListForm();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<CustomerDivisionName> Result = objCon.objTenderCareSystemContainer.LookupCustomerDivisionSelect(this.Text.Trim());
            return Result.ToList<CustomerDivisionName>();
        }

        #endregion Functions

        #region Events overriden

        public override void OnCriteriaChanged()
        {
            if (this.DesignMode)
            {
                return;
            }
            try
            {
                List<CustomerDivisionName> objCustomerDivisionNameSelect = new List<CustomerDivisionName>();
                objCustomerDivisionNameSelect = CustomerDivisionNameSelect();

                DataTable dt = Classes.Common.ListToDataTable(objCustomerDivisionNameSelect);
                dgvLookup.DataSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events overriden
    }
}