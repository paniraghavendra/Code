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
    /// HumanRedableCartIDLookupTextBox control is inherited from base control CustomBaseLookupTextBox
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

    public partial class CartHumanRedableCartIDLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public CartHumanRedableCartIDLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<CartHumanRedableCartIDSelect> CartHumanRedableCartIDSelect()
        {
            ObjectResult<CartHumanRedableCartIDSelect> Result;            
            ConnectionString objCon = new ConnectionString();
            Result = objCon.objTenderCareSystemContainer.LookupCartHumanRedableCartIDSelect(this.Text);
            return Result.ToList<CartHumanRedableCartIDSelect>();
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
                List<CartHumanRedableCartIDSelect> objCartHumanRedableCartIDSelect = new List<Entities.CartHumanRedableCartIDSelect>();
                objCartHumanRedableCartIDSelect = CartHumanRedableCartIDSelect();

                DataTable dt = Classes.Common.ListToDataTable(objCartHumanRedableCartIDSelect);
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