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
    /// UserLookupTextBox control is inherited from base control CustomBaseLookupTextBox
    /// for filter functionality    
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
    
    public partial class UserNameLookupTextBox : CustomBaseLookupTextBox
    {
        #region Construtors

        public UserNameLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<UserNameSelect> NameSelect()
        {
            TenderCareSystem.Forms.UserListForm obj = new Forms.UserListForm();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<UserNameSelect> Result = objCon.objTenderCareSystemContainer.LookupUserNameSelect(this.Text.Trim());
            return Result.ToList<UserNameSelect>();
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
                List<UserNameSelect> objNameSelect = new List<UserNameSelect>();
                objNameSelect = NameSelect();

                DataTable dt = Classes.Common.ListToDataTable(objNameSelect);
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