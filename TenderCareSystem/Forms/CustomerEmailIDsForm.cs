using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CustomerEmailIDsForm.cs - File name : This class file is the code behind file 
    /// for CustomerEmailIDsForm, 
    /// which is used to add, edit email ids for customer.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 05-Jan-2012
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class CustomerEmailIDForm : Form
    {
        #region Private variables

        private int customerID = 0;
        private int customerDivisionID = 0;
        private Enums.OperationEnum operation;
        private DataTable dtEmailIDs;
        private string customerName = string.Empty;
        private string customerDivisionName = string.Empty;


        #endregion Private variables

        #region Public properties

        public int CustomerID
        {
            set
            {
                this.customerID = value;
            }
            get
            {
                return this.customerID;
            }
        }

        public int CustomerDivisionID
        {
            set
            {
                this.customerDivisionID = value;
            }
            get
            {
                return this.customerDivisionID;
            }
        }

        public string CustomerName
        {
            set
            {
                this.customerName = value;
            }
            get
            {
                return this.customerName;
            }
        }

        public string CustomerDivisionName
        {
            set
            {
                this.customerDivisionName = value;
            }
            get
            {
                return this.customerDivisionName;
            }
        }
        public DataTable DtEmailIDs
        {
            set
            {
                this.dtEmailIDs = value;
            }
            get
            {
                return this.dtEmailIDs;
            }
        }

        #endregion Public properties

        #region Constructors

        public CustomerEmailIDForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function will perform grid settings.
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="selectedIndex">Preserved selected index to set it back</param>
        private void SetGrid(int selectedIndex)
        {
            if (dgvEmailIDList.Rows.Count > 0)
            {
                dgvEmailIDList.Columns["ID"].DisplayIndex = 0;
                dgvEmailIDList.Columns["Name"].DisplayIndex = 1;
                dgvEmailIDList.Columns["EmailID"].DisplayIndex = 2;
                dgvEmailIDList.Columns["JobTitle"].DisplayIndex = 3;
                dgvEmailIDList.Columns["PhoneNo"].DisplayIndex = 4;
                dgvEmailIDList.Columns["PhoneType"].DisplayIndex = 5;
                dgvEmailIDList.Columns["Delete"].DisplayIndex = 6;

                //dgvEmailIDList.Columns["ID"].Width = ((dgvEmailIDList.Width * 4) / 100);
                dgvEmailIDList.Columns["Name"].Width = ((dgvEmailIDList.Width * 20) / 100);
                dgvEmailIDList.Columns["EmailID"].Width = ((dgvEmailIDList.Width * 20) / 100);
                dgvEmailIDList.Columns["JobTitle"].Width = ((dgvEmailIDList.Width * 25) / 100);
                dgvEmailIDList.Columns["PhoneNo"].Width = ((dgvEmailIDList.Width * 15) / 100);
                dgvEmailIDList.Columns["PhoneType"].Width = ((dgvEmailIDList.Width * 10) / 100);
                dgvEmailIDList.Columns["Delete"].Width = ((dgvEmailIDList.Width * 10) / 100);

                dgvEmailIDList.Columns["ID"].Visible = false;

                dgvEmailIDList.Rows[selectedIndex].Cells["EmailID"].Selected = true;
            }
            else
            {
                dgvEmailIDList.Columns["Delete"].Visible = false;
            }
        }


        private void InitializeColumns()
        {
            dgvEmailIDList.Columns.Clear(); // Clear existing columns if any

            dgvEmailIDList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID",
                HeaderText = "ID"
            });

            dgvEmailIDList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Name"
            });

            dgvEmailIDList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EmailID",
                HeaderText = "Email ID"
            });

            dgvEmailIDList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "JobTitle",
                HeaderText = "Job Title"
            });

            dgvEmailIDList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PhoneNo",
                HeaderText = "Phone Number"
            });

            dgvEmailIDList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PhoneType",
                HeaderText = "Type"
            });

            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn
            {
                Name = "Delete",
                HeaderText = "",
                Image = Properties.Resources.delete, // Replace with your image resource
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 50,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            };

            dgvEmailIDList.Columns.Add(imageColumn);
        }

        /// <summary>
        /// Function will get data from data base and fill grid.
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            InitializeColumns();
            List<Entities.CustomerEmail> objCustomerEmail = new List<Entities.CustomerEmail>();
            objCustomerEmail = BL.Customer.CustomerEmailSelect(this.customerID, this.customerDivisionID);

            if ((objCustomerEmail != null) && (objCustomerEmail.Count > 0))
            {
                DataTable dtDivwiseEmails = Classes.Common.ListToDataTable(objCustomerEmail);

                //Added by Umesh for adding the username and job title column
                dtDivwiseEmails = BL.Customer.CustomerEmailSelectWithoutEntity(this.customerID, this.customerDivisionID);


                //dtDivwiseEmails.Columns.Add("Name");
                //dtDivwiseEmails.Columns.Add("JobTitle");

                DataTable dtEmailIdExtraFields = new DataTable();

                if ((dtDivwiseEmails != null) && (dtDivwiseEmails.Rows.Count > 0))
                {
                   try
                      {
                          dgvEmailIDList.AutoGenerateColumns = false;
                          InitializeColumns();

                          foreach (DataRow dtRow in dtDivwiseEmails.Rows)
                          {
                              try
                              {
                                  int rowIndex = dgvEmailIDList.Rows.Add();
                                  dgvEmailIDList.Rows[rowIndex].Cells["ID"].Value = dtRow["ID"];
                                  dgvEmailIDList.Rows[rowIndex].Cells["Name"].Value = dtRow["UserName"];
                                  dgvEmailIDList.Rows[rowIndex].Cells["EmailID"].Value = dtRow["EmailID"];
                                  dgvEmailIDList.Rows[rowIndex].Cells["JobTitle"].Value = dtRow["JobTitle"];
                                  dgvEmailIDList.Rows[rowIndex].Cells["PhoneNo"].Value = dtRow["PhoneNo"];
                                  //dgvEmailIDList.Rows[rowIndex].Cells["PhoneType"].Value = dtRow["PhoneNumberTypeId"];
                                  dgvEmailIDList.Rows[rowIndex].Cells["Delete"].Value = Properties.Resources.delete; // Set the image for the last column

                                  object phoneTypeValue = dtRow["PhoneNumberTypeId"];
                                  string phoneTypeName = string.Empty;
                                  if (phoneTypeValue != null && phoneTypeValue != DBNull.Value)
                                  {
                                      int phoneTypeId = 0;

                                      // Attempt to parse the value as an integer
                                      if (int.TryParse(phoneTypeValue.ToString(), out phoneTypeId))
                                      {
                                          // Check if the ID corresponds to a valid enum value
                                          if (Enum.IsDefined(typeof(Enums.PhoneNumberTypeEnum), phoneTypeId))
                                          {
                                              // Assign the enum's string name to the DataGridView cell
                                              dgvEmailIDList.Rows[rowIndex].Cells["PhoneType"].Value = ((Enums.PhoneNumberTypeEnum)phoneTypeId).ToString();
                                              phoneTypeName = ((Enums.PhoneNumberTypeEnum)phoneTypeId).ToString();
                                          }
                                          else
                                          {
                                              // Handle invalid ID
                                              dgvEmailIDList.Rows[rowIndex].Cells["PhoneType"].Value = "Unknown";
                                          }
                                      }
                                      else
                                      {
                                          // Handle non-integer PhoneType
                                          dgvEmailIDList.Rows[rowIndex].Cells["PhoneType"].Value = "Unknown";
                                      }
                                  }
                                  else
                                  {
                                      // Handle null or DBNull.PhoneType
                                      dgvEmailIDList.Rows[rowIndex].Cells["PhoneType"].Value = "Unknown";
                                  }

                                  DataRow dRow = this.dtEmailIDs.NewRow();

                                  dRow["ID"] = dtRow["ID"];
                                  dRow["EmailID"] = dtRow["EmailID"];
                                  dRow["User_Name"] = dtRow["UserName"];
                                  dRow["JobTitle"] = dtRow["JobTitle"];
                                  dRow["PhoneNo"] = dtRow["PhoneNo"];
                                  dRow["PhoneType"] = dtRow["PhoneNumberTypeId"];
                                  this.dtEmailIDs.Rows.Add(dRow);

                              }
                              catch (Exception ex)
                              {
                                  MessageBox.Show("Error adding row: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                  throw ex;
                              }



                          }
                      }
                      catch (Exception ex)
                      {
                          MessageBox.Show("Error processing data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                          throw ex;
                      }


                        //dtEmailIdExtraFields = BL.Customer.GetEmailIdsExtraFields(dtRow["EmailID"].ToString(), dtRow["CustomerID"].ToString(), dtRow["CustomerDivisionID"].ToString());
                        //dtRow["Name"] = dtEmailIdExtraFields.Rows[0]["Name"];
                        //dtRow["JobTitle"] = dtEmailIdExtraFields.Rows[0]["JobTitle"] ;
                        
                        //DataRow dtRowExtra = dtEmailIdExtraFields.NewRow();

                        //this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1].
                        //  Cells["ID"].Value = dtRow["ID"];
                        //this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1].
                        //    Cells["EmailID"].Value = dtRow["EmailID"];
                        //this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1].
                        //    Cells["User_Name"].Value = dtRow["UserName"];
                        //this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1].
                        //    Cells["JobTitle"].Value = dtRow["JobTitle"];

                        //DataRow dRow = this.dtEmailIDs.NewRow();

                        //dRow["ID"] = dtRow["ID"];
                        //dRow["EmailID"] = dtRow["EmailID"];
                        //dRow["User_Name"] = dtRow["UserName"];
                        //dRow["JobTitle"] = dtRow["JobTitle"];

                        //this.dtEmailIDs.Rows.Add(dRow);
                    //}

                    this.SetGrid(0);
                }
            }
        }


        //private string GetCustomerEmailsExtraFieldsWithoutEntity(string ID)
        //{

        //    DataTable dt = new DataTable();

        //    string InitialCatalog = "Initial Catalog=" + ConfigurationManager.AppSettings["InitialCatalog"];
        //    string DataSource = "Data Source=" + ConfigurationManager.AppSettings["DataSource"];
        //    string UserID = "User ID=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["UserID"]));
        //    string Password = "Password=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["Password"]));

        //    string ClientConnectionString = DataSource + ";" + InitialCatalog + ";" + UserID + ";" + Password;
        //    SqlConnection con = new SqlConnection(ClientConnectionString);
        //    using (SqlCommand cmd = new SqlCommand("GetCustomerExtraFields", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.Add("@ID", SqlDbType.VarChar).Value = ID;
        //        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
        //        {
        //            sda.Fill(dt);
        //        }

        //        return dt.Rows[0]["ModifiedOn"].ToString();
        //    }
        //}

        /// <summary>
        /// Function will perform form load settings.
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {

            lblCustomerName.Text = this.customerName + " - ";
            if (this.customerDivisionName == "F&B")
            {
                lblCustomerName.Text = lblCustomerName.Text + "F&&B";
            }
            else
            {
                lblCustomerName.Text = lblCustomerName.Text + this.customerDivisionName;
            }

            //this.dgvEmailIDList.Columns.Add("ID", string.Empty);    
            //this.dgvEmailIDList.Columns.Add("Name", string.Empty);
            //this.dgvEmailIDList.Columns.Add("JobTitle", string.Empty);
            //this.dgvEmailIDList.Columns.Add("EmailID", string.Empty);

            
            this.dtEmailIDs = new DataTable();
            this.dtEmailIDs.Columns.Add("ID");
            this.dtEmailIDs.Columns.Add("User_Name");
            this.dtEmailIDs.Columns.Add("JobTitle");
            this.dtEmailIDs.Columns.Add("PhoneNo");
            this.dtEmailIDs.Columns.Add("PhoneType");
            this.dtEmailIDs.Columns.Add("EmailID");

            this.FillGrid();

            this.EnableControls(false);
        }

        /// <summary>
        /// Function will enable disable controls as per the provided flag.
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="enabilityFlag">To make controls visible true/false</param>
        private void EnableControls(bool enabilityFlag)
        {
            if (enabilityFlag)
            {
                this.txtDivisionEmail1.Enabled = true;
                this.txtEmailIdUserName.Enabled = true;
                this.txtEmailIdJobTitle.Enabled = true;
                this.txtMaskedPhoneNumber.Enabled = true;
                this.txtPhoneNumberExtension.Enabled = true;
                this.cboPhoneType.Enabled = true;
                this.btnOK.Enabled = true;
                this.btnAdd.Enabled = false;
                this.btnEdit.Enabled = false;
                this.btnSave.Enabled = false;
            }
            else
            {
                this.txtDivisionEmail1.Enabled = false;
                this.txtEmailIdUserName.Enabled = false;
                this.txtEmailIdJobTitle.Enabled = false;
                this.txtMaskedPhoneNumber.Enabled = false;
                this.txtPhoneNumberExtension.Enabled = false;
                this.cboPhoneType.Enabled = false;
                this.btnOK.Enabled = false;
                this.btnAdd.Enabled = true;
                this.btnSave.Enabled = true;

                if (this.dgvEmailIDList.Rows.Count > 0)
                {
                    this.btnEdit.Enabled = true;
                }
                else
                {
                    this.btnEdit.Enabled = false;
                }

                this.btnAdd.Select();
            }
        }

        /// <summary>
        /// Function will check for duplicate email id during add
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckDuplicate()
        {
            bool isduplicate = false;

            if (this.operation == Enums.OperationEnum.Create)
            {
                if (this.dgvEmailIDList.Rows.Count > 0)
                {
                    foreach (DataGridViewRow dgvRow in this.dgvEmailIDList.Rows)
                    {
                        if (this.txtDivisionEmail1.Text.Trim() == 
                            Convert.ToString(dgvRow.Cells["EmailID"].Value))
                        {
                            isduplicate = true;
                        }
                    }
                }
            }

            return isduplicate;
        }

        /// <summary>
        /// Function will validate email id entered.
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool IsValidFields()
        {
            return IsFieldsAreValid();
           
        }


        private bool IsFieldsAreValid()
        {
            bool validateFlag = true;

            // Validate User Name
            if (string.IsNullOrEmpty(txtEmailIdUserName.Text.Trim()))
            {
                errorProvider.SetError(txtEmailIdUserName, "Please enter User name");
                if (validateFlag) txtEmailIdUserName.Focus(); // Set focus only on the first error
                validateFlag = false;
            }
            else
            {
                errorProvider.SetError(txtEmailIdUserName, string.Empty); // Clear error if valid
            }

            // Validate Job Title
            if (string.IsNullOrEmpty(txtEmailIdJobTitle.Text.Trim()))
            {
                errorProvider.SetError(txtEmailIdJobTitle, "Please enter Job title");
                if (validateFlag) txtEmailIdJobTitle.Focus();
                validateFlag = false;
            }
            else
            {
                errorProvider.SetError(txtEmailIdJobTitle, string.Empty);
            }


            if (!txtMaskedPhoneNumber.MaskCompleted)
            {
                errorProvider.SetError(txtMaskedPhoneNumber, "Please enter a valid phone number");
                validateFlag = false;
            }
            else
            {
                errorProvider.SetError(txtMaskedPhoneNumber, string.Empty);
            }

            //// Validate Phone Number
            //if (string.IsNullOrEmpty(txtPhoneNumber.Text.Trim()))
            //{
            //    errorProvider.SetError(txtPhoneNumber, "Please enter Phone number");
            //    if (validateFlag) txtPhoneNumber.Focus();
            //    validateFlag = false;
            //}
            //else
            //{
            //    string phonePattern = @"^(312|773|872)\d{7}$";   // Chicago area codes
            //    if (!System.Text.RegularExpressions.Regex.IsMatch(txtPhoneNumber.Text.Trim(), phonePattern))
            //    {
            //        errorProvider.SetError(txtPhoneNumber, "Invalid phone number format. Use 321XXXXXXX");
            //        if (validateFlag) txtPhoneNumber.Focus();
            //        validateFlag = false;
            //    }
            //    else
            //    {
            //        errorProvider.SetError(txtPhoneNumber, string.Empty);
            //    }
            //}

            // Validate Email
            if (!string.IsNullOrEmpty(txtDivisionEmail1.Text.Trim()) &&
                !Classes.Common.IsEmailValid(txtDivisionEmail1.Text.Trim()))
            {
                errorProvider.SetError(txtDivisionEmail1, "Invalid email format");
                if (validateFlag) txtDivisionEmail1.Focus();
                validateFlag = false;
            }
            else
            {
                errorProvider.SetError(txtDivisionEmail1, string.Empty);
            }

            if (this.cboPhoneType.SelectedValue == "")
            {
                errorProvider.SetError(this.cboPhoneType, "Please select Phone number type");
                if (validateFlag) txtDivisionEmail1.Focus();
                validateFlag = false;
            }


            return validateFlag;


        }


       private string GeneratePhoneNumber(string phoneNumber, string extension)
        {
           
            // Remove any non-numeric characters
            string normalizedPhoneNumber = new string(phoneNumber.Where(char.IsDigit).ToArray());
        
            // Validate phone number length (10 digits required)
            if (normalizedPhoneNumber.Length != 10)
            {
                throw new FormatException("Phone number must be 10 digits long.");
            }
        
          
            // Format phone number as (XXX) XXX-XXXX
            string formattedPhoneNumber = string.Format("({0}) {1}-{2}",
                normalizedPhoneNumber.Substring(0, 3), // Area code
                normalizedPhoneNumber.Substring(3, 3), // Central office code
                normalizedPhoneNumber.Substring(6));   // Line number
        
            // Add extension if provided
            if (!string.IsNullOrEmpty(extension))
            {
                formattedPhoneNumber += "  "+extension;
            }
        
            return formattedPhoneNumber;
        }

        /// <summary>
        /// Function will insert email ids for customer division
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {



            // Check for not null/ empty textbox
            if (!string.IsNullOrEmpty(this.txtDivisionEmail1.Text.Trim()))
            {
                // Check for email validity
                if (this.IsValidFields())
                {
                    // Check for email duplicate
                    if (!this.CheckDuplicate())
                    {
                        string phoneNumber = txtMaskedPhoneNumber.Text; // Includes formatting, e.g., "(123) 456-7890"
                        string rawPhoneNumber = txtMaskedPhoneNumber.Text.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                        string PhoneType = this.cboPhoneType.SelectedItem.ToString();
                        //string Phone_Number = GeneratePhoneNumber(this.txtPhoneNumber.Text, this.txtPhoneNumberExtension.Text);
                        int selectedIndex = 0;

                        if (this.operation == Enums.OperationEnum.Create)
                        {
                            // Add new row if in create mode
                            this.dgvEmailIDList.Rows.Add();
                            this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1]
                               .Cells["ID"].Value = this.txtID.Text;
                            this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1]
                                .Cells["EmailID"].Value = this.txtDivisionEmail1.Text;
                            this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1]
                                .Cells["Name"].Value = this.txtEmailIdUserName.Text;
                            this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1]
                                .Cells["JobTitle"].Value = this.txtEmailIdJobTitle.Text;
                            this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1]
                                .Cells["PhoneNo"].Value = phoneNumber;
                            this.dgvEmailIDList.Rows[this.dgvEmailIDList.Rows.Count - 1]
                                .Cells["PhoneType"].Value = PhoneType;

                            
                            selectedIndex = this.dgvEmailIDList.Rows.Count - 1;

                            DataRow dRow = this.dtEmailIDs.NewRow();

                            dRow["ID"] = this.txtID.Text.Trim();
                            dRow["EmailID"] = this.txtDivisionEmail1.Text.Trim();
                            dRow["User_Name"] = this.txtEmailIdUserName.Text.Trim();
                            dRow["JobTitle"] = this.txtEmailIdJobTitle.Text.Trim();
                            dRow["PhoneNo"] = phoneNumber;
                            dRow["PhoneType"] = PhoneType;
                            this.dtEmailIDs.Rows.Add(dRow);
                        }
                        else
                        {
                            if (this.dgvEmailIDList.SelectedRows.Count > 0)
                            {
                                // Update existing row in edit mode.
                                selectedIndex = this.dgvEmailIDList.SelectedRows[0].Index;
                                this.dgvEmailIDList.SelectedRows[0].Cells["ID"].Value =
                                this.txtID.Text;
                                this.dgvEmailIDList.SelectedRows[0].Cells["EmailID"].Value = 
                                    this.txtDivisionEmail1.Text;
                                this.dgvEmailIDList.SelectedRows[0].Cells["Name"].Value =
                                    this.txtEmailIdUserName.Text;
                                this.dgvEmailIDList.SelectedRows[0].Cells["JobTitle"].Value =
                                    this.txtEmailIdJobTitle.Text;
                                this.dgvEmailIDList.SelectedRows[0].Cells["PhoneNo"].Value =
                                    phoneNumber;
                                this.dgvEmailIDList.SelectedRows[0].Cells["PhoneType"].Value =
                                    PhoneType;

                                DataRow dRow = this.dtEmailIDs.Rows[selectedIndex];

                                dRow["ID"] = this.txtID.Text.Trim();
                                dRow["EmailID"] = this.txtDivisionEmail1.Text.Trim();
                                dRow["User_Name"] = this.txtEmailIdUserName.Text.Trim();
                                dRow["JobTitle"] = this.txtEmailIdJobTitle.Text.Trim();
                                dRow["PhoneNo"] = phoneNumber;
                                dRow["PhoneType"] = PhoneType;
                                this.dtEmailIDs.AcceptChanges();
                            }
                        }

                        // Perform setting grid.
                        this.SetGrid(selectedIndex);

                        this.EnableControls(false);

                        if (this.operation == Enums.OperationEnum.Create)
                        {
                            this.btnAdd.Select();
                        }
                        else
                        {
                            this.dgvEmailIDList.Select();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Email ID already added.");
                        this.txtDivisionEmail1.Select();
                    }
                }
                //else
                //{
                //    MessageBox.Show("Please enter valid Email ID.");
                //    this.txtDivisionEmail1.Select();
                //}
            }
            else
            {
                MessageBox.Show("Please enter Email ID.");
                this.txtDivisionEmail1.Select();
            }
        }

        /// <summary>
        /// Function will perform edit setttings
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnEditClick()
        {
            this.operation = Enums.OperationEnum.Edit;
            this.EnableControls(true);

            if (this.dgvEmailIDList.SelectedRows.Count > 0)
            {
                this.txtID.Text = Convert.ToString
                   (this.dgvEmailIDList.SelectedRows[0].Cells["ID"].Value);
                this.txtDivisionEmail1.Text = Convert.ToString
                    (this.dgvEmailIDList.SelectedRows[0].Cells["EmailID"].Value);
                this.txtEmailIdUserName.Text = Convert.ToString
                    (this.dgvEmailIDList.SelectedRows[0].Cells["Name"].Value);
                this.txtEmailIdJobTitle.Text = Convert.ToString
                    (this.dgvEmailIDList.SelectedRows[0].Cells["JobTitle"].Value);
                this.txtMaskedPhoneNumber.Text = Convert.ToString
                    (this.dgvEmailIDList.SelectedRows[0].Cells["PhoneNo"].Value);
                this.cboPhoneType.SelectedItem = Convert.ToString
                    (this.dgvEmailIDList.SelectedRows[0].Cells["PhoneType"].Value);

                this.txtDivisionEmail1.Select();
            }
        }

        /// <summary>
        /// Function will perform add setttings
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnAddClick()
        {
            this.operation = Enums.OperationEnum.Create;
            this.EnableControls(true);
            int NewContactId = BL.Customer.GetNewCustomerContactID() + 1 ;
            this.txtID.Text = NewContactId.ToString();
            this.txtDivisionEmail1.Text = string.Empty;
            this.txtEmailIdUserName.Text = string.Empty;
            this.txtEmailIdJobTitle.Text = string.Empty;
            this.txtMaskedPhoneNumber.Text = string.Empty;
            this.cboPhoneType.SelectedIndex = 0;
            this.txtDivisionEmail1.Select();
        }

        /// <summary>
        /// Function will insert email ids into database
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        //private void CustomerEmailInsert()
        //{
        //    //commeneted by Umesh on 15/06/2023
        //    //BL.Customer.CustomerEmailContactsDelete(this.customerID, this.customerDivisionID);

        //    foreach (DataRow dtRow in this.dtEmailIDs.Rows)
        //    {

        //        //BL.Customer.CustomerEmailInsert(this.customerID
        //        //    , this.customerDivisionID, Convert.ToString(dtRow["EmailID"]));

        //        //BL.Customer.UpdateExtraEmailFieldsWithoutEntity(Convert.ToString(dtRow["Name"]), Convert.ToString(dtRow["JobTitle"]), this.customerID, this.customerDivisionID, Convert.ToString(dtRow["EmailID"]));

        //        BL.Customer.CustomerEmailInsertUpdate(Convert.ToInt32(dtRow["ID"].ToString()), Convert.ToString(dtRow["User_Name"]), Convert.ToString(dtRow["JobTitle"]), this.customerID, this.customerDivisionID, Convert.ToString(dtRow["EmailID"]), Convert.ToString(dtRow["PhoneNo"]));

        //        //BL.Common.CustomerContactsMailFormInsertdata()
        //    }
        //}
        private void CustomerEmailInsert()
        {
            if (this.dtEmailIDs == null || this.dtEmailIDs.Rows.Count == 0)
            {
                // Log or handle the scenario where there are no email IDs to process
                return;
            }

            foreach (DataRow dtRow in this.dtEmailIDs.Rows)
            {
                try
                {
                    // Extract and validate data
                    int id = 0;
                    if (dtRow["ID"] != DBNull.Value)
                    {
                        int.TryParse(dtRow["ID"].ToString(), out id);
                    }

                    string userName = dtRow["User_Name"] != DBNull.Value ? dtRow["User_Name"].ToString() : string.Empty;
                    string jobTitle = dtRow["JobTitle"] != DBNull.Value ? dtRow["JobTitle"].ToString() : string.Empty;
                    string emailID = dtRow["EmailID"] != DBNull.Value ? dtRow["EmailID"].ToString() : string.Empty;
                    string phoneNo = dtRow["PhoneNo"] != DBNull.Value ? dtRow["PhoneNo"].ToString() : string.Empty;
                    string phoneTypeStr = dtRow["PhoneType"] != DBNull.Value ? dtRow["PhoneType"].ToString() : string.Empty;
                    int phoneTypeId = 0;
                    Enums.PhoneNumberTypeEnum phoneType;

                    if (Enum.TryParse(phoneTypeStr, true, out phoneType)) // Case-insensitive parsing
                    {
                        phoneTypeId = (int)phoneType; // Get the enum ID (integer value)
                    }
                    else
                    {
                        // Handle invalid or missing phone type
                        Console.WriteLine("Invalid phone type: " + phoneTypeStr);
                    }


                    // Call the CustomerEmailInsertUpdate method
                    BL.Customer.CustomerEmailInsertUpdate(
                        id,
                        userName,
                        jobTitle,
                        this.customerID,
                        this.customerDivisionID,
                        emailID,
                        phoneNo,
                        phoneTypeId
                    );
                }
                catch (Exception ex)
                {
                    // Log the exception or handle it as needed
                    Console.WriteLine("Error processing row: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Function will perform save click
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSaveClick()
        {
            this.CustomerEmailInsert();
            this.Close();
        }

        /// <summary>
        /// Function will delete email ids from grid
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DeleteEmailFromList()
        {
            if (this.dgvEmailIDList.SelectedRows.Count > 0)
            {
                int index = this.dgvEmailIDList.SelectedRows[0].Index;

                //Umesh : Added on 15/06/2023 for deleting the record from the email list table and report configuration table

                DataGridViewRow row = this.dgvEmailIDList.Rows[index];

                int contactId = Convert.ToInt32(row.Cells[0].Value.ToString());

                //Umesh : Added on 15/06/2023 for deleting the record from the email list table and report 		configuration table

                BL.Customer.CustomerEmailDeleteWithoutEntity(contactId);

                this.dgvEmailIDList.Rows.RemoveAt(index);

                this.dtEmailIDs.Rows.RemoveAt(index);

            }
        }

        #endregion Functions

        #region Form Events 

        private void CustomerEmailIDsForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CustomerEmailIDsForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnAddClick();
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
                this.OnEditClick();
                this.cmdOpenEmailByContactsForm.Enabled = false;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvEmailIDList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.operation != Enums.OperationEnum.Create)
                {
                    if (this.dgvEmailIDList.SelectedRows.Count > 0)
                    {
                        this.txtID.Text =
                            Convert.ToString(this.dgvEmailIDList.SelectedRows[0].
                            Cells["ID"].Value);
                        this.txtDivisionEmail1.Text =
                            Convert.ToString(this.dgvEmailIDList.SelectedRows[0].
                            Cells["EmailID"].Value);
                        this.txtEmailIdUserName.Text =
                            Convert.ToString(this.dgvEmailIDList.SelectedRows[0].
                            Cells["Name"].Value);
                        this.txtEmailIdJobTitle.Text =
                            Convert.ToString(this.dgvEmailIDList.SelectedRows[0].
                            Cells["JobTitle"].Value);
                        this.txtMaskedPhoneNumber.Text =
                            Convert.ToString(this.dgvEmailIDList.SelectedRows[0].
                            Cells["PhoneNo"].Value);
                        this.cboPhoneType.SelectedItem=
                            Convert.ToString(this.dgvEmailIDList.SelectedRows[0].
                            Cells["PhoneType"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOKClick();
                this.cmdOpenEmailByContactsForm.Enabled = false;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSaveClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvEmailIDList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 6)
                    {
                        this.DeleteEmailFromList();
                        this.EnableControls(false);
                        this.cmdOpenEmailByContactsForm.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvEmailIDList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgvEmailIDList.Rows.Count > 0)
                {
                    this.btnEdit.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cmdOpenEmailByContactsForm_Click(object sender, EventArgs e)
        {
            CustomerContactMailsForm objCustomerContactMailsForm = new CustomerContactMailsForm(this.CustomerID, this.CustomerDivisionID);
            objCustomerContactMailsForm.CustomerID = this.CustomerID;
            objCustomerContactMailsForm.CustomerDivisionID = this.CustomerDivisionID;
            objCustomerContactMailsForm.ShowDialog();
        }

        #endregion Form Events


        private void btnReportConfigurationForSrManagement_Click(object sender, EventArgs e)
        {
            CustomerContactMailsForm objCustomerContactMailsForm = new CustomerContactMailsForm(this.CustomerID, this.CustomerDivisionID);
            objCustomerContactMailsForm.CustomerID = this.CustomerID;
            objCustomerContactMailsForm.CustomerDivisionID = this.CustomerDivisionID;
            objCustomerContactMailsForm.ShowDialog();
        }

        private void btnCancelContact_Click(object sender, EventArgs e)
        {
            this.EnableControls(false);
        }

        private void txtMaskedPhoneNumber_Validating(object sender, CancelEventArgs e)
        {
            if (!txtMaskedPhoneNumber.MaskCompleted)
            {
                MessageBox.Show("Please enter a valid phone number.", "Validation Error");
                e.Cancel = true; // Prevents the user from leaving the field
            }
        }

        private void dgvEmailIDList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    
    }
}