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
    /// CustomerUserFirstNameLookupTextBox control is inherited from base control 
    /// CustomBaseLookupTextBox for filter functionality    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 01/18/2011(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class CustomerUserFirstNameLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public CustomerUserFirstNameLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<CustomerUserFirstNameSelect> CustomerUserFirstNameSelect()
        {            
            ConnectionString objCon = new ConnectionString();
            ObjectResult<CustomerUserFirstNameSelect> Result = 
                objCon.objTenderCareSystemContainer.LookupCustomerUserFirstNameSelect(this.Text.Trim());
            return Result.ToList<CustomerUserFirstNameSelect>();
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
                List<CustomerUserFirstNameSelect> objCustomerUserFirstNameSelect = new List<CustomerUserFirstNameSelect>();
                objCustomerUserFirstNameSelect = CustomerUserFirstNameSelect();

                DataTable dt = Classes.Common.ListToDataTable(objCustomerUserFirstNameSelect);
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