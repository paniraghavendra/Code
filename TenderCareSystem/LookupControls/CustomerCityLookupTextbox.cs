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
    /// CustomerCityLookupTextbox control is 
    /// inherited from base control CustomBaseLookupTextBox
    /// for filter functionality    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 01/21/2011(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class CustomerCityLookupTextbox : CustomBaseLookupTextBox
    {
        #region Construtors

        public CustomerCityLookupTextbox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<CustomerCitySelect> CustomerCitySelect()
        {
            ObjectResult<CustomerCitySelect> Result;
            ConnectionString objCon = new ConnectionString();
            Result = objCon.objTenderCareSystemContainer.LookupCustomerCitySelect(this.Text);
            return Result.ToList<CustomerCitySelect>();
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
                List<CustomerCitySelect> objCustomerCitySelect = new List<CustomerCitySelect>();
                objCustomerCitySelect = CustomerCitySelect();

                DataTable dt = Classes.Common.ListToDataTable(objCustomerCitySelect);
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