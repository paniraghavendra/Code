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
    /// UsernameLookupTextBox control is inherited from base control CustomBaseLookupTextBox
    /// for user filter functionality    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 01/06/2011(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>
    
    public partial class UserUsernameLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public UserUsernameLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<UserUsernameSelect> UsernameSelect()
        {
            TenderCareSystem.Forms.UserListForm obj = new Forms.UserListForm();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<UserUsernameSelect> Result = 
                objCon.objTenderCareSystemContainer.LookupUserUsernameSelect(this.Text.Trim());
            return Result.ToList<UserUsernameSelect>();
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
                List<UserUsernameSelect> objUsernameSelect = new List<UserUsernameSelect>();
                objUsernameSelect = UsernameSelect();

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