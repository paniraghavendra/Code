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
    /// UtilityNameLookupTextBox control is inherited from base control CustomBaseLookupTextBox
    /// for user filter functionality    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 10-Jan-2012
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason : --
    /// </history>

    public partial class UtilityNameLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public UtilityNameLookupTextBox()
        {
            InitializeComponent();
        }

        public UtilityNameLookupTextBox(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        #endregion Construtors

        private int suppliesOrUtilities = 0;

        public int SuppliesOrUtilities
        {
            set
            {
                this.suppliesOrUtilities = value;
            }
            get
            {
                return this.suppliesOrUtilities;
            }
        }

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<vwUtilityNameSelect> UtilityNameSelect(int suppliesOrUtilities)
        {
            TenderCareSystem.Forms.UtilitiesListForm obj = new Forms.UtilitiesListForm();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<vwUtilityNameSelect> Result =
                objCon.objTenderCareSystemContainer.LookupUtilityNameSelect(this.Text.Trim(), suppliesOrUtilities);
            return Result.ToList<vwUtilityNameSelect>();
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
                List<vwUtilityNameSelect> objUsernameSelect = new List<vwUtilityNameSelect>();
                objUsernameSelect = UtilityNameSelect(suppliesOrUtilities);

                DataTable dt = Classes.Common.ListToDataTable(objUsernameSelect);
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