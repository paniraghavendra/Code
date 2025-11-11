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
    /// CustomerDeliverToNameLookupTextBox control is 
    /// inherited from base control CustomBaseLookupTextBox
    /// for filter functionality    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 01/17/2011(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class CustomerDeliverToNameLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public CustomerDeliverToNameLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<CustomerDeliverToNameSelect> CustomerDeliverToNameSelect()
        {
            ObjectResult<CustomerDeliverToNameSelect> Result;            
            ConnectionString objCon = new ConnectionString();
            Result = objCon.objTenderCareSystemContainer.LookupCustomerDeliverToNameSelect(this.Text);
            return Result.ToList<CustomerDeliverToNameSelect>();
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
                List<CustomerDeliverToNameSelect> objCustomerDeliverToNameSelect = new List<CustomerDeliverToNameSelect>();
                objCustomerDeliverToNameSelect = CustomerDeliverToNameSelect();

                DataTable dt = Classes.Common.ListToDataTable(objCustomerDeliverToNameSelect);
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