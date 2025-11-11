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
    /// CustomerUserEmailLookupTextBox control is inherited from base control 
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

    public partial class CustomerUserEmailLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public CustomerUserEmailLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<CustomerUserEmailSelect> CustomerUserEmailSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<CustomerUserEmailSelect> Result 
                = objCon.objTenderCareSystemContainer.LookupCustomerUserEmailSelect(this.Text.Trim());
            return Result.ToList<CustomerUserEmailSelect>();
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
                List<CustomerUserEmailSelect> objCustomerUserEmailSelect = 
                    new List<CustomerUserEmailSelect>();
                objCustomerUserEmailSelect = CustomerUserEmailSelect();

                DataTable dt = Classes.Common.ListToDataTable(objCustomerUserEmailSelect);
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