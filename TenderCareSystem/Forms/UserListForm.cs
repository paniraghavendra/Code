using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using System.Net;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UserListForm.cs - File name : This class file is the code behind file for 
    /// UserListForm, 
    /// which is used to display Users.
    /// This form will also allow user Create, Edit, Delete Users
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/24/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class UserListForm : BaseForm
    {
        #region Private variables

        private UserCreateEditDeleteForm objUserCreateEditDeleteForm;
        private OperationEnum operation;
        private int selectedIndex;
        private DialogResult drResult;        
        private bool handleFlag; 
        private bool enterFlag = false;
        private bool downFlag = false;
        private string name = string.Empty;
        private string username = string.Empty;
        private string menuName = string.Empty;
        private int id;
        private int rowIndex;
        private int status =1;

        #endregion Private variables

        #region Constructors

        public UserListForm()
        {
            InitializeComponent();           
        }

        public UserListForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        #endregion Constructors

        #region Public Properties

        public string Name1
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }

        public string Username
        {
            get
            {
                return username;
            }
            set
            {
                username = value;
            }
        }

        public int Status
        {
            get
            {
                return status;
            }
            set
            {
                status = value;
            }
        }
        #endregion Public Properties

        #region Functions

        /// <summary>
        /// Function opens UserCreateEditDeleteForm and updates grid after closing it.
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Ravi K        Date : 27th Dec 2012
        /// Mod Reason  :  Added Status Variable for retrieving 
        ///                the information of Inactive Users.
        /// </summary>
        private void OpenUserCreateEditDeleteForm()
        {
            objUserCreateEditDeleteForm = new UserCreateEditDeleteForm(operation, this.Text);
            objUserCreateEditDeleteForm.Id = id;
            objUserCreateEditDeleteForm.status = status;
            objUserCreateEditDeleteForm.EnableDisableInViewMode(OperationEnum.Edit);
            objUserCreateEditDeleteForm.ShowDialog();
            drResult = objUserCreateEditDeleteForm.DrResult;

            UpdateGrid(objUserCreateEditDeleteForm, id);
        }

        /// <summary>
        /// Functions calls UserCreateEditDeleteForm 
        /// for Create, update, view and delete functionality as per the operation provided
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {
            // Get id of selected record and set Id property of UserCreateEditDeleteForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            id = 0;
            if (dgvUsersList.SelectedRows.Count > 0)
            {
                id = Convert.ToInt32(dgvUsersList.SelectedRows[0].Cells["ID"].Value);
                selectedIndex = Convert.ToInt32(dgvUsersList.SelectedRows[0].Index);
            }

            switch (operation)
            {
                case OperationEnum.Create:
                    objUserCreateEditDeleteForm = new UserCreateEditDeleteForm(operation, this.Text);
                    objUserCreateEditDeleteForm.EnableDisableInViewMode(OperationEnum.Create);
                    objUserCreateEditDeleteForm.ShowDialog();
                    drResult = objUserCreateEditDeleteForm.DrResult;
                    id = objUserCreateEditDeleteForm.Id;

                    if (id != 0)
                    {
                        AddIntoGrid();
                    }
                    break;

                case OperationEnum.Edit:
                    if (dgvUsersList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.User, this.id))
                        {
                            if (TenderCareInformationSystemForm.UserID == 1)
                            {
                                this.OpenUserCreateEditDeleteForm();
                            }
                            else
                            {
                                if (id != 1)
                                {
                                    this.OpenUserCreateEditDeleteForm();
                                }
                                else
                                {
                                    Classes.Common.ShowMessage(Properties.Resources.AdminUserMessage);
                                }
                            }

                            // Reset transaction flag
                            BL.User.UserUpdateLockedFlag(this.id, false);
                        }
                    }
                    break;

                case OperationEnum.Delete:
                    if (dgvUsersList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.User, this.id))
                        {
                            if (id != 1)
                            {
                                if (id != TenderCareInformationSystemForm.UserID)
                                {
                                    drResult = Classes.Common.ConfirmMessageYesNo
                                        (Properties.Resources.DeleteMessage);
                                    if (drResult == System.Windows.Forms.DialogResult.Yes)
                                    {
                                        objUserCreateEditDeleteForm =
                                            new UserCreateEditDeleteForm();
                                        objUserCreateEditDeleteForm.Id = id;
                                        objUserCreateEditDeleteForm.UserDelete();
                                        objUserCreateEditDeleteForm.UserPermissionDelete();

                                        // Delete row from datagridview
                                        DeleteFromGrid();

                                        // Refresh label for DataGridView showing number of records in DataGridView            
                                        lblRowsOutOf.Text = "Displaying " + (dgvUsersList.Rows.Count) 
                                            + " rows out of " + (dgvUsersList.Rows.Count);
                                    }
                                }
                            }
                            else
                            {
                                Classes.Common.ShowMessage("You can not delete logged in user.");
                            }

                            // Reset transaction flag
                            BL.User.UserUpdateLockedFlag(this.id, false);
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage(Properties.Resources.AdminUserDeleteMessage);
                    }
                    break;  
              
                case OperationEnum.View:
                    if (dgvUsersList.Rows.Count > 0)
                    {
                        objUserCreateEditDeleteForm = new UserCreateEditDeleteForm(operation, this.Text);
                        objUserCreateEditDeleteForm.EnableDisableInViewMode(OperationEnum.View);
                        objUserCreateEditDeleteForm.Id = id;
                        objUserCreateEditDeleteForm.ShowDialog();
                    }
                    break;

                case OperationEnum.EditAccessPrivileges:
                    if (dgvUsersList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.User, this.id))
                        {
                            if (id != 1)
                            {
                                objUserCreateEditDeleteForm = new UserCreateEditDeleteForm(operation, this.Text);
                                objUserCreateEditDeleteForm.EnableDisableInViewMode(OperationEnum.EditAccessPrivileges);
                                objUserCreateEditDeleteForm.Id = id;
                                objUserCreateEditDeleteForm.ShowDialog();
                            }
                            else
                            {
                                Classes.Common.ShowMessage(Properties.Resources.AdminUserMessage);
                            }

                            // Reset transaction flag
                            BL.User.UserUpdateLockedFlag(this.id, false);
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage(Properties.Resources.AdminUserMessage);
                    }
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void AddIntoGrid()
        {
            ClearFilters();
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void UpdateGrid(UserCreateEditDeleteForm objUserCreateEditDelete, int idCol)
        {
            if (objUserCreateEditDelete.User != null)
            {
                DataGridViewRow dgvRow = dgvUsersList.Rows[selectedIndex];                

                dgvRow.Cells["ID"].Value = idCol;
                dgvRow.Cells["Name"].Value = objUserCreateEditDelete.User.Name;
                dgvRow.Cells["Username"].Value = objUserCreateEditDelete.User.Username;
                dgvRow.Cells["Password"].Value = objUserCreateEditDelete.User.Password;                

                switch (Convert.ToInt32(objUserCreateEditDelete.User.UserType))
                {
                   case 1:
                        dgvRow.Cells["UserType"].Value = VC.ToString(UserTypeEnum.Owner);
                        break;

                    case 2:
                        dgvRow.Cells["UserType"].Value = VC.ToString(UserTypeEnum.Supervisor);
                        break;

                    case 3:
                        dgvRow.Cells["UserType"].Value = 
                            Classes.Common.SplitString(VC.ToString(UserTypeEnum.CustomerRepresentative));
                        break;

                    case 4:
                        dgvRow.Cells["UserType"].Value = VC.ToString(UserTypeEnum.Weighmaster);
                        break;

                    case 5:
                        dgvRow.Cells["UserType"].Value = 
                            Classes.Common.SplitString(VC.ToString(UserTypeEnum.CartPacker));
                        break;

                    case 6:
                        dgvRow.Cells["UserType"].Value = 
                            Classes.Common.SplitString(VC.ToString(UserTypeEnum.CartFetcher));
                        break;

                    case 7:
                        dgvRow.Cells["UserType"].Value = Classes.Common.SplitString(VC.ToString(UserTypeEnum.TruckDriver));
                        break;

                    case 8:
                        dgvRow.Cells["UserType"].Value = Classes.Common.SplitString(VC.ToString(UserTypeEnum.User));
                        break;

                    case 9:
                        dgvRow.Cells["UserType"].Value = 
                            Classes.Common.SplitString(VC.ToString(UserTypeEnum.SystemSupport));
                        break;

                    case 10:
                        dgvRow.Cells["UserType"].Value = Classes.Common.SplitString(VC.ToString(UserTypeEnum.Developer));
                        break;

                    case 11:
                        dgvRow.Cells["UserType"].Value = Classes.Common.SplitString(VC.ToString(UserTypeEnum.Employee));
                        break;

                    case 12:
                        dgvRow.Cells["UserType"].Value = Classes.Common.SplitString(VC.ToString(UserTypeEnum.Vendor));
                        break;

                    case 13:
                        dgvRow.Cells["UserType"].Value =
                            Classes.Common.SplitString(VC.ToString(UserTypeEnum.Customer));
                        break;

                    case 14:
                        dgvRow.Cells["UserType"].Value = Classes.Common.SplitString(VC.ToString(UserTypeEnum.Misc));
                        break;

                    default:
                        break;
                }

                switch (Convert.ToInt32(objUserCreateEditDelete.User.Status))
                {
                    case 1:
                        dgvRow.Cells["Status"].Value = VC.ToString(StatusEnum.Active);
                        break;

                    case 2:
                        dgvRow.Cells["Status"].Value = 
                            Classes.Common.SplitString(VC.ToString(StatusEnum.Inactive));
                        break;

                    default:
                        break;
                }
                                
                dgvRow.Cells["Notes"].Value = objUserCreateEditDelete.User.Notes;

                SetGrid();
            }
        }

        /// <summary>
        /// Function deletes row from DataGridView
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void DeleteFromGrid()
        {
            dgvUsersList.Rows.RemoveAt(selectedIndex);
            SetGrid();
        }

        /// <summary>
        /// Function fills DataGridView.
        /// Modified By : Ravi K        Date:18th Dec 2012
        /// Reason: Added the Column ShortName to be filled while loading the values to the grid.
        /// Modified By : Ravi K        Date:10th Jan 2013
        /// Reason: Changed the Datetime format to 24 Hour Format as per Task #19
        /// </summary>
        private void FillGrid()        
        {
            List<User> objUser = new List<User>();
            objUser = BL.User.UserSelect(Status);

            DataTable dtUser = Classes.Common.ListToDataTable(objUser);

            dtUser.Columns.Add("SystemName", typeof(string));

            int totalRowCount = dtUser.Rows.Count;

            DataView dvFilter = dtUser.DefaultView;
            dvFilter.RowFilter = "Name LIKE '%" + txtUserLookup.Text.Trim().Replace("'", "''") +
                "%' AND Username LIKE '%" + txtUsernameLookup.Text.Trim().Replace("'", "''") + "%'";
            dtUser = dvFilter.ToTable();

            int filteredRowCount = dtUser.Rows.Count;
                        
            if (filteredRowCount > 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;            
            }
            else if (filteredRowCount == 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " row out of " + totalRowCount;
            }
            else
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
            }

            tlpRowLable.Size = lblRowsOutOf.Size;
            tlpRowLable.Location = new Point(630, 67);

            dgvUsersList.Rows.Clear();
            int count = dtUser.Rows.Count;

            int j = 0;

            foreach (DataRow row in dtUser.Rows)
            {
                dgvUsersList.Rows.Add();

                if (VC.ToString(row["ID"]) != null)
                {
                    dgvUsersList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                    if(Convert.ToInt32(row["ID"]) == id)
                    {                        
                        selectedIndex = Convert.ToInt32(dgvUsersList.Rows[j].Index);
                    }
                }

                if (VC.ToString(row["Name"]) != null)
                {
                    dgvUsersList.Rows[j].Cells["Name"].Value = VC.ToString(row["Name"]);
                }

                if (VC.ToString(row["Username"]) != null)
                {
                    dgvUsersList.Rows[j].Cells["Username"].Value = VC.ToString(row["Username"]);
                }
                                
                if (VC.ToString(row["Password"]) != null)
                {
                    dgvUsersList.Rows[j].Cells["Password"].Value = VC.ToString(row["Password"]);
                    dgvUsersList.Rows[j].Cells["PasswordStar"].Value = "********";
                }                
                
                if (VC.ToString(row["UserType"]) != null)
                {
                    switch (Convert.ToInt32(row["UserType"]))
                    {
                        case 1:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                VC.ToString(UserTypeEnum.Owner);
                            break;

                        case 2:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                VC.ToString(UserTypeEnum.Supervisor);
                            break;

                        case 3:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.CustomerRepresentative));
                            break;

                        case 4:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                VC.ToString(UserTypeEnum.Weighmaster);
                            break;

                        case 5:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.CartPacker));
                            break;

                        case 6:
                            dgvUsersList.Rows[j].Cells["UserType"].Value =
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.CartFetcher));
                            break;

                        case 7:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.TruckDriver));
                            break;

                        case 8:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.User));
                            break;

                        case 9:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.SystemSupport));
                            break;

                        case 10:
                            dgvUsersList.Rows[j].Cells["UserType"].Value = 
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.Developer));
                            break;

                        case 11:
                            dgvUsersList.Rows[j].Cells["UserType"].Value =
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.Employee));
                            break;

                        case 12:
                            dgvUsersList.Rows[j].Cells["UserType"].Value =
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.Vendor));
                            break;

                        case 13:
                            dgvUsersList.Rows[j].Cells["UserType"].Value =
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.Customer));
                            break;

                        case 14:
                            dgvUsersList.Rows[j].Cells["UserType"].Value =
                                Classes.Common.SplitString(VC.ToString(UserTypeEnum.Misc));
                            break;

                        default:
                            break;
                    }
                }

                if (row["Status"] != null)
                {
                    switch (Convert.ToInt32(row["Status"]))
                    {
                        case 1:
                            dgvUsersList.Rows[j].Cells["Status"].Value = 
                                VC.ToString(StatusEnum.Active);
                            break;

                        case 2:
                            dgvUsersList.Rows[j].Cells["Status"].Value = 
                                Classes.Common.SplitString(VC.ToString(StatusEnum.Inactive));
                            break;

                        default:
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["CreatedDate"])))
                {
                    dgvUsersList.Rows[j].Cells["CreatedDate"].Value = 
                        Convert.ToDateTime(row["CreatedDate"]).ToString("yyyy/MM/dd HH:mm tt");
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["LastLogin"])))
                {
                    dgvUsersList.Rows[j].Cells["LastLogin"].Value =
                        //Convert.ToString(row["LastLogin"]);
                        Convert.ToDateTime(row["LastLogin"]).ToString("yyyy/MM/dd H:mm");
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["IsDeleted"])))
                {
                    dgvUsersList.Rows[j].Cells["IsDeleted"].Value = 
                        VC.ToString(row["IsDeleted"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["LoggedOnSince"])))
                {
                    dgvUsersList.Rows[j].Cells["LoggedOnSince"].Value = 
                        //VC.ToString(row["LoggedOnSince"]);
                        Convert.ToDateTime(row["LoggedOnSince"]).ToString("yyyy/MM/dd H:mm");
                }

                //if (Convert.ToInt32(row["ID"]) != TenderCareInformationSystemForm.UserID)
                //{
                    if (!string.IsNullOrEmpty(VC.ToString(row["LoggedOut"])))
                    {
                        dgvUsersList.Rows[j].Cells["LoggedOut"].Value =
                            //VC.ToString(row["LoggedOut"]);
                            Convert.ToDateTime(row["LoggedOut"]).ToString("yyyy/MM/dd H:mm");
                    }
                //}
                //else
                //{
                //    dgvUsersList.Rows[j].Cells["LoggedOut"].Value = string.Empty;
                //}

                if (VC.ToString(row["AppVersion"]) != null)
                {
                    dgvUsersList.Rows[j].Cells["AppVersion"].Value = 
                        VC.ToString(row["AppVersion"]);
                }

                if (VC.ToString(row["ShortName"]) != null)
                {
                    dgvUsersList.Rows[j].Cells["ShortName"].Value = VC.ToString(row["ShortName"]);
                }


                //new column added by Umesh on 24 Dec for systemName

                string SystemName = BL.User.GetSystemNameFromUsers(VC.ToInt32(row["ID"]));

                dgvUsersList.Rows[j].Cells["SystemName"].Value = SystemName;

                j++;
            }

            SetGrid();
        }

        /// <summary>
        ///  Function does the settings for DataGridView
        /// </summary>
        private void SetGrid()
        {
            dgvUsersList.Columns["ID"].Visible = false;            
            dgvUsersList.Columns["Password"].Visible = false;
            dgvUsersList.Columns["Status"].Visible = false;
            dgvUsersList.Columns["CreatedDate"].Visible = false;
            dgvUsersList.Columns["IsDeleted"].Visible = false;
            dgvUsersList.Columns["ShortName"].Visible = false;

            //Added by Umesh on 09/01/2024 for hiding the notes column
            dgvUsersList.Columns["Notes"].Visible = false;

            dgvUsersList.Columns["Name"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvUsersList.Columns["Username"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvUsersList.Columns["Password"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvUsersList.Columns["PasswordStar"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvUsersList.Columns["UserType"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            //Commented by Umesh 09/01/2024 for hiding the Notes column
            //dgvUsersList.Columns["Notes"].DefaultCellStyle.Alignment =
            //    DataGridViewContentAlignment.MiddleLeft;
            dgvUsersList.Columns["LastLogin"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvUsersList.Columns["Name"].Width = ((dgvUsersList.Width * 15) / 100);
            dgvUsersList.Columns["Username"].Width = ((dgvUsersList.Width * 8) / 100);
            dgvUsersList.Columns["PasswordStar"].Width = ((dgvUsersList.Width * 8) / 100);
            dgvUsersList.Columns["UserType"].Width = ((dgvUsersList.Width * 8) / 100);
            //Commented by Umesh 09/01/2024 for hiding the Notes column
            //dgvUsersList.Columns["Notes"].Width = ((dgvUsersList.Width * 10) / 100);
            dgvUsersList.Columns["LastLogin"].Width = ((dgvUsersList.Width * 10) / 100);
            dgvUsersList.Columns["LoggedOnSince"].Width = ((dgvUsersList.Width * 10) / 100);
            dgvUsersList.Columns["LoggedOut"].Width = ((dgvUsersList.Width * 9) / 100);
            dgvUsersList.Columns["AppVersion"].Width = ((dgvUsersList.Width * 8) / 100);
            dgvUsersList.Columns["SystemName"].Width = ((dgvUsersList.Width * 12) / 100);


            this.dgvUsersList.Columns["Name"].DisplayIndex = 0;
            this.dgvUsersList.Columns["Username"].DisplayIndex = 1;
            this.dgvUsersList.Columns["PasswordStar"].DisplayIndex = 2;
            this.dgvUsersList.Columns["UserType"].DisplayIndex = 3;
            this.dgvUsersList.Columns["LastLogin"].DisplayIndex = 4;
            this.dgvUsersList.Columns["LoggedOnSince"].DisplayIndex = 5;
            this.dgvUsersList.Columns["LoggedOut"].DisplayIndex = 6;
            this.dgvUsersList.Columns["AppVersion"].DisplayIndex = 9;
            this.dgvUsersList.Columns["ShortName"].DisplayIndex = 7;
            this.dgvUsersList.Columns["SystemName"].DisplayIndex = 8;



            if (dgvUsersList.Rows.Count > 0)
            {
                switch (operation)
                {
                    case OperationEnum.Delete:
                        if ((selectedIndex != 0) &&
                            ((drResult == DialogResult.Cancel || drResult == DialogResult.No)))
                        {
                            dgvUsersList.Rows[selectedIndex].Selected = true;
                            dgvUsersList.Rows[selectedIndex].Cells["Name"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && ((drResult == DialogResult.Cancel ||
                            drResult == DialogResult.No)))
                        {
                            dgvUsersList.Rows[selectedIndex].Selected = true;
                            dgvUsersList.Rows[selectedIndex].Cells["Name"].Selected = true;
                        }
                        else if ((selectedIndex != 0) && (drResult == DialogResult.Yes))
                        {
                            dgvUsersList.Rows[selectedIndex - 1].Selected = true;
                            dgvUsersList.Rows[selectedIndex - 1].Cells["Name"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && (drResult == DialogResult.Yes))
                        {
                            dgvUsersList.Rows[selectedIndex].Selected = true;
                            dgvUsersList.Rows[selectedIndex].Cells["Name"].Selected = true;
                        }
                        break;

                    default:
                        dgvUsersList.Rows[selectedIndex].Selected = true;
                        dgvUsersList.Rows[selectedIndex].Cells["Name"].Selected = true;
                        break;
                }                
            }
        }        

        /// <summary>
        /// Funtion to clear filters.
        /// </summary>
        private void ClearFilters()
        {
            txtUserLookup.Text = string.Empty;
            txtUsernameLookup.Text = string.Empty;
            FillGrid();
        }

        /// <summary>
        /// Functon sets password to the column where user can see it actually instead of stars (*)
        /// Created By  : Suvarna S.    Date : 22-Mar-2011
        /// Modified By :               Date :
        /// </summary>
        private void OnReleavedPassword()
        {
            string password = VC.ToString(dgvUsersList.SelectedRows[0].Cells["Password"].Value);
            dgvUsersList.SelectedRows[0].Cells["PasswordStar"].Value = password;
        }

        /// <summary>
        /// Function gets user permissions for logged in user and sets rights
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// </summary>
        private void SetUserPermissions()
        {
            // Get user permissions
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions(
                TenderCareInformationSystemForm.UserID, 1);

            if ((dtUserPermissions != null) && (dtUserPermissions.Rows.Count > 0))
            {
                switch (Convert.ToInt32(dtUserPermissions.Rows[0]["RightID"]))
                {
                    case 1:
                        this.btnView.Enabled = true;
                        this.btnCreate.Enabled = false;
                        this.btnEdit.Enabled = false;
                        this.btnEditAccessPrivileges.Enabled = false;
                        this.btnDelete.Enabled = false;
                        this.btnClose.Enabled = true;
                        break;

                    case 2:
                        this.btnView.Enabled = false;
                        this.btnCreate.Enabled = true;
                        this.btnEdit.Enabled = true;
                        this.btnEditAccessPrivileges.Enabled = true;
                        this.btnDelete.Enabled = false;
                        this.btnClose.Enabled = true;
                        break;

                    case 3:
                        this.btnView.Enabled = true;
                        this.btnCreate.Enabled = true;
                        this.btnEdit.Enabled = true;
                        this.btnEditAccessPrivileges.Enabled = true;
                        this.btnDelete.Enabled = true;
                        this.btnClose.Enabled = true;
                        break;

                    default:
                        break;
                }
            }
            else
            {
                if (TenderCareInformationSystemForm.UserID != 1)
                {
                    this.btnView.Enabled = false;
                    this.btnCreate.Enabled = false;
                    this.btnEdit.Enabled = false;
                    this.btnEditAccessPrivileges.Enabled = false;
                    this.btnDelete.Enabled = false;
                    this.btnClose.Enabled = true;
                }
                else
                {
                    this.btnView.Enabled = true;
                    this.btnCreate.Enabled = true;
                    this.btnEdit.Enabled = true;
                    this.btnEditAccessPrivileges.Enabled = true;
                    this.btnDelete.Enabled = true;
                    this.btnClose.Enabled = true;
                }
            }
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill DataGridView
        /// Modified By: Ravi K     Date: 14th Feb 2013
        /// Remarks: Changed the Column Positions as well as
        ///          Renamed the Columns. Italicized the 
        ///          Column Headers.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>      
        private void OnFormLoad()
        {
            if (string.IsNullOrEmpty(this.Text))
            {
                string systemInfo = Classes.Common.getCurrentSystemInfoForScreenCaption();
                this.Text = Classes.Common.FormCaption(systemInfo + menuName + "\\" + Text);
            }
            else
            {
                string systemInfo = Classes.Common.getCurrentSystemInfoForScreenCaption();
                this.Text = Classes.Common.FormCaption(systemInfo + menuName + "\\" + Text);

            }
            this.SetUserPermissions();

            operation = OperationEnum.View;
            if (dgvUsersList.Columns.Count == 0)
            {
                dgvUsersList.Columns.Add("ID", "ID");
                dgvUsersList.Columns.Add("Name", "Name");
                dgvUsersList.Columns.Add("Username", "Username");
                dgvUsersList.Columns.Add("Password", "Password");
                dgvUsersList.Columns.Add("PasswordStar", "Password");
                dgvUsersList.Columns.Add("UserType", "User Type");
                dgvUsersList.Columns.Add("Status", "Status");
                dgvUsersList.Columns.Add("Notes", "Notes");
                dgvUsersList.Columns.Add("CreatedDate", "Created Date");
                dgvUsersList.Columns.Add("LastLogin", "Previous Login");
                dgvUsersList.Columns.Add("IsDeleted", "Is Deleted");

                dgvUsersList.Columns.Add("LoggedOut", "Previous Log Out");
                dgvUsersList.Columns.Add("LoggedOnSince", "Current Login");
                dgvUsersList.Columns.Add("AppVersion", "TCIS Version");
                dgvUsersList.Columns.Add("ShortName", "Short Name");
                dgvUsersList.Columns.Add("SystemName", "System Name");

                this.dgvUsersList.ColumnHeadersDefaultCellStyle.Font =
                    new Font(this.dgvUsersList.ColumnHeadersDefaultCellStyle.Font, FontStyle.Italic);
            }

            FillGrid();
        }

        /// <summary>
        /// Function unlock transactions in case they are locked due to unexpected situation.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void UnlockTransactions()
        {
            try
            {
                BL.User.UserUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Load and Button Click Functions

        #region Form Events

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.View;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }           
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Create;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }            
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Edit;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.User.UserUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Delete;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.User.UserUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void ManageUsersForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();                
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
                
        private void btnEditAccessPrivileges_Click(object sender, EventArgs e)
        {            
            try
            {
                operation = OperationEnum.EditAccessPrivileges;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.User.UserUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void dgvUsersList_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (handleFlag)
                {
                    handleFlag = false;
                    btnView.Focus();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        
        
        private void dgvUsersList_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    handleFlag = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
       
        private void UserListForm_KeyDown(object sender, KeyEventArgs e)        
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        ClearFilters();
                        break;

                    case Keys.Escape:
                        if (
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtUserLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtUserLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtUsernameLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtUsernameLookup)).IsDropDownPopulated == false)
                            )
                        {
                            this.Close();
                        }
                        break;

                    case Keys.Down:
                        downFlag = true;
                        break;

                    case Keys.Enter:
                        enterFlag = true;
                        if (handleFlag)
                        {
                            FillGrid();
                        }
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtUserLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvUsersList.Focus();
                    txtUserLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtUserLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtUsernameLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvUsersList.Focus();
                    txtUsernameLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtUsernameLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtUserLookup_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void dgvUsersList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {                
                if (e.RowIndex > -1)
                {
                    btnEdit.PerformClick();
                    //btnEdit_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void dgvUsersList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {                
                if (e.RowIndex != -1)
                {
                    dgvUsersList.Rows[e.RowIndex].Selected = true;
                    rowIndex = dgvUsersList.Rows[e.RowIndex].Index;
                    int index = dgvUsersList.Columns[e.ColumnIndex].Index;

                    if (TenderCareInformationSystemForm.UserType == 1)
                    {
                        if (index == 4)
                        {
                            OnReleavedPassword();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvUsersList_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    dgvUsersList.Rows[e.RowIndex].Selected = true;

                    int index = dgvUsersList.Columns[e.ColumnIndex].Index;
                    if (index == 4)
                    {
                        dgvUsersList.Rows[rowIndex].Cells["PasswordStar"].Value = "********";
                    }
                }
           }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private bool IdentifyNetworkType(string hostName)
        {
            IPAddress[] host = new IPAddress[10];
            IPAddress[] local;
            bool isLocal = false;

            host = Dns.GetHostAddresses(hostName);
            local = Dns.GetHostAddresses(Dns.GetHostName());

            foreach (IPAddress hostAddress in host)
            {
                if (IPAddress.IsLoopback(hostAddress))
                {
                    isLocal = true;
                    break;
                }
                else
                {
                    foreach (IPAddress localAddress in local)
                    {
                        if (hostAddress.Equals(localAddress))
                        {
                            isLocal = true;
                            break;
                        }
                    }

                    if (isLocal)
                    {
                        break;
                    }
                }
            }

            return isLocal;
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            try
            {
                this.UnlockTransactions();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Events

        private void customChkBoxUnHideInactiveUsers_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (customChkBoxUnHideInactiveUsers.Checked)
                {
                    status = 2;
                    //FillGrid();
                    OnFormLoad();
                }
                else
                {
                    status = 1;
                    //FillGrid(); 
                    OnFormLoad();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        private void cmdRefreshList_Click(object sender, EventArgs e)
        {
            FillGrid();

        }

    }
}