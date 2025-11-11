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
    /// CartMachineRedableCartIDLookupTextBox control is inherited from base control CustomBaseLookupTextBox
    /// for user filter functionality    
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

    public partial class CartMachineRedableCartIDLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public CartMachineRedableCartIDLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<CartMachineRedableCartIDSelect> CartMachineRedableCartIDSelect()
        {
            ObjectResult<CartMachineRedableCartIDSelect> Result;           
            ConnectionString objCon = new ConnectionString();
            Result = objCon.objTenderCareSystemContainer.LookupCartMachineRedableCartIDSelect(this.Text);
            return Result.ToList<CartMachineRedableCartIDSelect>();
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
                List<Entities.CartMachineRedableCartIDSelect> objCartMachineRedableCartIDSelect = 
                    new List<CartMachineRedableCartIDSelect>();
                objCartMachineRedableCartIDSelect = CartMachineRedableCartIDSelect();

                DataTable dt = Classes.Common.ListToDataTable(objCartMachineRedableCartIDSelect);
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