using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using System.Diagnostics;
using System.IO.Ports;
using System.Threading;
using Entities;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CartPackersManifestedForm.cs - File name : This class file is the code behind file 
    /// for CartPackersManifestedForm, which is used to perform Outgoing Clean
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 31-Oct-2012
    /// Modified By     : Suvarna S.
    /// Modified Date   : 01-Nov-2012
    /// Modified Reason : Continued working.
    /// </history>
    
    public partial class CartPackersManifestedForm : Form
    {
        #region Variables

        private string menuName = string.Empty;
        private long idleCounter = 0;
        private bool messageFlag = false;
        private bool readingRFID = false;
        private string rfidPort = string.Empty;
        private BackgroundWorker bwReadRFID;
        private bool isCartManuanlyEntered = true;
        private bool isWeightManualyEntered = false;
        private bool readingWeight = false;
        private int grossWeight = 0;
        private SerialPort serialPortScale = new SerialPort();
        private string rfidData = string.Empty;
        private SerialPort serialPortRFID = new SerialPort();
        private BackgroundWorker bwReadScaleWt;
        private int latestGrWt = 0;
        private bool isOpened = false;
        private int customerID = 0;
        private int divisionID = 0;
        private string divisionName = string.Empty;
        private string outgoingCleanNumber = string.Empty;
        private int emptyCarts = 0;
        private int loadedCarts = 0;

        #endregion Variables

        #region Constructors

        public CartPackersManifestedForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Commented By Ravi K     Date: 18th Dec 2012
        /// Comments: to test the removal of New Login Required Functionality as this is aggravating the 
        /// user from using the system due to repetitive login requests whenever the application is 
        /// idle for more than 10 mins.
        ///           Retained the functionality as it might be required in future
        /// </summary>
        /// <param name="e"></param>
        public CartPackersManifestedForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
            
            //Classes.ApplicationIdleTimer.ApplicationIdle += new ApplicationIdleTimer.ApplicationIdleEventHandler(this.App_Idle);
            //Application.Idle += new System.EventHandler(this.Idle_Count);
            //this.timerApplicationTimeOut.Start();
        }

        /// <summary>
        /// Commented By Ravi K     Date: 18th Dec 2012
        /// Comments: to test the removal of New Login Required Functionality as this is aggravating the 
        /// user from using the system due to repetitive login requests whenever the application is 
        /// idle for more than 10 mins.
        /// Retained the functionality as it might be required in future
        /// </summary>
        /// <param name="e"></param>
        //private void Idle_Count(object sender, System.EventArgs e)
        //{
        //    idleCounter++;
        //}

        /// <summary>
        /// Commented By Ravi K     Date: 18th Dec 2012
        /// Comments: to test the removal of New Login Required Functionality as this is aggravating the 
        /// user from using the system due to repetitive login requests whenever the application is 
        /// idle for more than 10 mins.
        /// Retained the functionality as it might be required in future
        /// </summary>
        /// <param name="e"></param>
        //////private void App_Idle(ApplicationIdleTimer.ApplicationIdleEventArgs e)
        //////{
        //////    if (e.IdleDuration.TotalMinutes > 10)
        //////    {
        //////        if (!messageFlag)
        //////        {
        //////            messageFlag = true;
        //////            MessageBox.Show("New login required");

        //////            foreach (Process p in System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
        //////            {
        //////                try
        //////                {
        //////                    p.Kill();
        //////                }
        //////                catch (Win32Exception winException)
        //////                {
        //////                    // process was terminating or can't be terminated - deal with it
        //////                }
        //////                catch (InvalidOperationException invalidException)
        //////                {
        //////                    // process has already exited - might be able to let this one go
        //////                }
        //////            }

        //////            Application.Restart();
        //////        }
        //////    }
        //////}

        #endregion Constructors

        #region General Funcations

        public void ResolveCodeSmellIssue()
        {
            if (this.idleCounter == 0 || this.messageFlag || this.latestGrWt == 0 || this.divisionID == 0)
            {

            }
        }

        /// <summary>
        /// Function disable controls initally when the form is loaded into memory.
        /// Created By  : Suvarna S.    Date : 05-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void EnableDisableButtonControls(bool enabilityFlag)
        {
            
        }

        /// <summary>
        /// Function gets outgoing clean details from the database for selected customer.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 29-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns> Function makes changes in datatable as per client requirement 
        /// and returns datatable modified
        /// </returns>
        private DataTable DeliveryManifest(bool allCustomers)
        {
            this.emptyCarts = 0;
            this.loadedCarts = 0;

            List<Entities.OutgoingCleanView> objOutgoingClean = new List<Entities.OutgoingCleanView>();

            if (!allCustomers)
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectAllForCustomer(this.customerID);
            }
            else
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectAllForCustomer(0);
            }

            DataTable dtOC = new DataTable();

            if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
            {
                dtOC = Classes.Common.ListToDataTable(objOutgoingClean);
                dtOC.Columns.Add("No", typeof(System.Int32));
                dtOC.Columns.Add("Items");
                dtOC.Columns.Add("BillingMethod");
                dtOC.Columns.Add("Qty");

                int number = 1;
                if ((dtOC != null) && (dtOC.Rows.Count > 0))
                {
                    foreach (DataRow dtRowOC in dtOC.Rows)
                    {
                        if (string.IsNullOrEmpty((dtRowOC["CartColor"]).ToString()))
                        {
                            dtRowOC["CartColor"] =
                                BL.Cart.GetCartColor(VC.ToInt32(dtRowOC["HumanReadableCartID"]));
                        }

                        if (string.IsNullOrEmpty((dtRowOC["BillingMethod"]).ToString()))
                        {
                            dtRowOC["BillingMethod"] = BL.LinenItemsExpected.GetBillingMethod(
                                this.customerID, VC.ToInt32(dtRowOC["OutgoingCleanID"]));
                        }

                        dtRowOC["No"] = number;
                        List<Entities.OutgoingCleanLinenItemsWithName> objOutgoingCleanLinenItem
                            = new List<Entities.OutgoingCleanLinenItemsWithName>();
                        objOutgoingCleanLinenItem =
                            BL.OutgoingClean.OutgoingCleanLinenItemsWithNameSelect(
                            VC.ToString(dtRowOC["OutgoingCleanNumber"]));

                        if (objOutgoingCleanLinenItem != null)
                        {
                            DataTable dtItems =
                                Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

                            DataView dvFilter = dtItems.DefaultView;
                            dvFilter.RowFilter = "LinenItemID <> 0";
                            dtItems = dvFilter.ToTable();

                            dtItems.DefaultView.ToTable(true, "LinenItemID");

                            if ((dtItems != null) && (dtItems.Rows.Count > 0))
                            {
                                foreach (DataRow dtRowItem in dtItems.Rows)
                                {
                                    string[] itemCodes = VC.ToString(dtRowOC["Items"]).Trim().Split(' ');

                                    if (!itemCodes.Contains(VC.ToString(dtRowItem["Abbreviation"])))
                                    {
                                        dtRowOC["Items"] = dtRowOC["Items"] + " " + dtRowItem["Abbreviation"];
                                        dtRowOC["Qty"] = dtRowItem["Quanity"];
                                    }
                                }

                                this.loadedCarts = this.loadedCarts + 1;
                            }
                            else
                            {
                                dtRowOC["Items"] = ">>>Empty Cart<<<";
                                this.emptyCarts = this.emptyCarts + 1;
                            }
                        }

                        number++;
                    }
                }
            }

            return dtOC;
        }

        /// <summary>
        /// Function opens select form to select division
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectCustomerClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                , this.menuName, 1);
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.customerID = objSelectForm.ValueMember;
                this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");

                this.GetPendingManifestCartsForCustomerAndDivision(false);

                if (this.dgvPendingManifest.Rows.Count > 0)
                {
                    this.btnCreateDM.Enabled = true;
                }
            }
        }       

        /// <summary>
        /// Function does necessary grid settings.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// Mod Reason  :
        /// </summary>
        private void SetPendingManifestGrid(int cartID)
        {
            int processedCount = 0;
            int nonProcessedCount = 0;

            foreach (DataGridViewRow row in this.dgvPendingManifest.Rows)
            {
                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["ColorVisual"].Value)))
                {
                    row.Cells["CartColor"].Style.BackColor = System.Drawing.ColorTranslator.FromHtml(
                               Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value)));

                    System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                          Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value))));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);

                    row.Cells["CartColor"].Style.ForeColor = foreColor;
                }

                if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                {
                    string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(row.Cells["HumanReadableCartID"].Value));

                    if (!string.IsNullOrEmpty(machID))
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                    }
                    else
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                    }
                }

                row.Cells["DeliverToName"].Style.BackColor = Color.Purple;
                row.Cells["HumanReadableCartID"].Style.BackColor = Color.Purple;
                row.Cells["Division"].Style.BackColor = Color.Purple;
                row.Cells["Items"].Style.BackColor = Color.Purple;
                row.Cells["No"].Style.BackColor = Color.Purple;
                row.Cells["CartColor"].Style.BackColor = Color.Purple;
                row.Cells["NWt"].Style.BackColor = Color.Purple;
                row.Cells["GWt"].Style.BackColor = Color.Purple;
                row.Cells["TWt"].Style.BackColor = Color.Purple;

                row.Cells["DeliverToName"].Style.ForeColor = Color.White;
                row.Cells["HumanReadableCartID"].Style.ForeColor = Color.White;
                row.Cells["Division"].Style.ForeColor = Color.White;
                row.Cells["Items"].Style.ForeColor = Color.White;
                row.Cells["No"].Style.ForeColor = Color.White;
                row.Cells["CartColor"].Style.ForeColor = Color.White;
                row.Cells["NWt"].Style.ForeColor = Color.White;
                row.Cells["GWt"].Style.ForeColor = Color.White;
                row.Cells["TWt"].Style.ForeColor = Color.White;

                if (Convert.ToInt32(row.Cells["Processed"].Value) == 1)
                {
                    row.Cells["DeliverToName"].Style.BackColor = Color.Green;
                    row.Cells["HumanReadableCartID"].Style.BackColor = Color.Green;
                    row.Cells["Division"].Style.BackColor = Color.Green;
                    row.Cells["Items"].Style.BackColor = Color.Green;
                    row.Cells["No"].Style.BackColor = Color.Green;
                    row.Cells["CartColor"].Style.BackColor = Color.Green;
                    row.Cells["NWt"].Style.BackColor = Color.Green;
                    row.Cells["GWt"].Style.BackColor = Color.Green;
                    row.Cells["TWt"].Style.BackColor = Color.Green;

                    processedCount++;
                }
                else
                {
                    nonProcessedCount++;
                }
            }

            this.SetVisibilityAndHeaderText();
            this.SetDisplayIndex();
            this.SetWidth();

            this.dgvPendingManifest.Columns["No"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["No"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvPendingManifest.Columns["HumanReadableCartID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            

            foreach (DataGridViewRow row in this.dgvPendingManifest.Rows)
            {
                if (row.Cells["Items"].Value.ToString() == ">>>Empty Cart<<<")
                {
                    row.Cells["Items"].Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                    Font fnt = new System.Drawing.Font("Sans Serif", 9);

                    row.Cells["Items"].Style.Font = fnt;
                }
            }

            this.dgvPendingManifest.Columns["NWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["NWt"].DefaultCellStyle.Format = "#,#";
            this.dgvPendingManifest.Columns["GWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["GWt"].DefaultCellStyle.Format = "#,#";
            this.dgvPendingManifest.Columns["TWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["TWt"].DefaultCellStyle.Format = "#,#";

            this.dgvPendingManifest.Columns["NWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["NWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["GWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["GWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["TWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["TWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.lblNotManifestedNumberOfCarts.Text = Convert.ToString(nonProcessedCount);
            this.lblManifestedNumberOfCarts.Text = Convert.ToString(processedCount);
        }

        /// <summary>
        /// Function sets visibility and header text of datagridview.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetVisibilityAndHeaderText()
        {
            if (this.dgvPendingManifest.Rows.Count > 0)
            {
                this.dgvPendingManifest.Columns["Delete"].Visible = true;
            }
            else
            {
                this.dgvPendingManifest.Columns["Delete"].Visible = false;
            }

            this.dgvPendingManifest.Columns["Processed"].Visible = false;
            this.dgvPendingManifest.Columns["ColorVisual"].Visible = false;
            this.dgvPendingManifest.Columns["OutgoingCleanID"].Visible = false;
            this.dgvPendingManifest.Columns["CustomerID"].Visible = false;
            this.dgvPendingManifest.Columns["IsCartManualyEntered"].Visible = false;
            this.dgvPendingManifest.Columns["DeliverToName"].HeaderText = "Customer";
            this.dgvPendingManifest.Columns["CustomerDivisionID"].Visible = false;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
            this.dgvPendingManifest.Columns["MachineReadableCartID"].Visible = false;
            this.dgvPendingManifest.Columns["CartsCompleted"].Visible = false;
            this.dgvPendingManifest.Columns["GrossWeight"].Visible = false;
            this.dgvPendingManifest.Columns["TareWeight"].Visible = false;
            this.dgvPendingManifest.Columns["NetWeight"].Visible = false;
            this.dgvPendingManifest.Columns["NWt"].HeaderText = "Net Wt.";
            this.dgvPendingManifest.Columns["GWt"].HeaderText = "Gross Wt.";
            this.dgvPendingManifest.Columns["TWt"].HeaderText = "Tare Wt.";
            this.dgvPendingManifest.Columns["Manifested"].Visible = false;
            this.dgvPendingManifest.Columns["IsDeleted"].Visible = false;
            this.dgvPendingManifest.Columns["UserID"].Visible = false;
            this.dgvPendingManifest.Columns["DateTimeProcessed"].Visible = false;
            this.dgvPendingManifest.Columns["EntityState"].Visible = false;
            this.dgvPendingManifest.Columns["EntityKey"].Visible = false;
            this.dgvPendingManifest.Columns["Items"].HeaderText = "Linen Item Code(s)";
            this.dgvPendingManifest.Columns["No"].HeaderText = "Seq.";
            this.dgvPendingManifest.Columns["BillingMethod"].Visible = false;
            this.dgvPendingManifest.Columns["Qty"].Visible = false;
            this.dgvPendingManifest.Columns["CartColor"].HeaderText = "Cart Color";
            this.dgvPendingManifest.Columns["OutgoingCleanNumber"].Visible = false;
        }

        /// <summary>
        /// Function set display index of datagridview columns.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetDisplayIndex()
        {
            this.dgvPendingManifest.Columns["No"].DisplayIndex = 0;
            this.dgvPendingManifest.Columns["DeliverToName"].DisplayIndex = 1;
            this.dgvPendingManifest.Columns["Division"].DisplayIndex = 2;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].DisplayIndex = 3;
            this.dgvPendingManifest.Columns["CartColor"].DisplayIndex = 4;
            this.dgvPendingManifest.Columns["Items"].DisplayIndex = 5;
            this.dgvPendingManifest.Columns["NWt"].DisplayIndex = 6;
            this.dgvPendingManifest.Columns["GWt"].DisplayIndex = 7;
            this.dgvPendingManifest.Columns["TWt"].DisplayIndex = 8;
            this.dgvPendingManifest.Columns["OutgoingCleanID"].DisplayIndex = 9;
            this.dgvPendingManifest.Columns["CustomerID"].DisplayIndex = 10;
            this.dgvPendingManifest.Columns["CustomerDivisionID"].DisplayIndex = 11;
            this.dgvPendingManifest.Columns["MachineReadableCartID"].DisplayIndex = 12;
            this.dgvPendingManifest.Columns["CartsCompleted"].DisplayIndex = 13;
            this.dgvPendingManifest.Columns["GrossWeight"].DisplayIndex = 14;
            this.dgvPendingManifest.Columns["TareWeight"].DisplayIndex = 15;
            this.dgvPendingManifest.Columns["NetWeight"].DisplayIndex = 16;
            this.dgvPendingManifest.Columns["Manifested"].DisplayIndex = 17;
            this.dgvPendingManifest.Columns["IsDeleted"].DisplayIndex = 18;
            this.dgvPendingManifest.Columns["UserID"].DisplayIndex = 19;
            this.dgvPendingManifest.Columns["DateTimeProcessed"].DisplayIndex = 20;
            this.dgvPendingManifest.Columns["EntityState"].DisplayIndex = 21;
            this.dgvPendingManifest.Columns["EntityKey"].DisplayIndex = 22;
        }

        /// <summary>
        /// Function sets width of datagridview columns.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetWidth()
        {
            this.dgvPendingManifest.Columns["DeliverToName"].Width =
                ((this.dgvPendingManifest.Width * 15) / 100);
            this.dgvPendingManifest.Columns["HumanReadableCartID"].Width =
                ((this.dgvPendingManifest.Width * 8) / 100);
            this.dgvPendingManifest.Columns["Division"].Width =
               ((this.dgvPendingManifest.Width * 9) / 100);
            this.dgvPendingManifest.Columns["Items"].Width =
                ((this.dgvPendingManifest.Width * 14) / 100);
            this.dgvPendingManifest.Columns["No"].Width =
                ((this.dgvPendingManifest.Width * 8) / 100);
            this.dgvPendingManifest.Columns["CartColor"].Width =
                ((this.dgvPendingManifest.Width * 9) / 100);
            this.dgvPendingManifest.Columns["NWt"].Width =
                ((this.dgvPendingManifest.Width * 9) / 100);
            this.dgvPendingManifest.Columns["GWt"].Width =
                ((this.dgvPendingManifest.Width * 9) / 100);
            this.dgvPendingManifest.Columns["TWt"].Width =
                ((this.dgvPendingManifest.Width * 9) / 100);
        }

        /// <summary>
        /// Function will get data from outgoing clean cart table
        /// for which manifest is pending.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetPendingManifestCartsForCustomerAndDivision(bool allCustomers)
        {
            DataTable dtOC = this.DeliveryManifest(allCustomers);
            dtOC.Columns.Add("NWt", typeof(decimal));
            dtOC.Columns.Add("GWt", typeof(decimal));
            dtOC.Columns.Add("TWt", typeof(decimal));
            dtOC.Columns.Add("Processed", typeof(Int16));

            if ((dtOC != null) && (dtOC.Rows.Count > 0))
            {
                foreach (DataRow dtRow in dtOC.Rows)
                {
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                    {
                        dtRow["NWt"] = Convert.ToDecimal(dtRow["NetWeight"]);
                    }
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["GrossWeight"])))
                    {
                        dtRow["GWt"] = Convert.ToDecimal(dtRow["GrossWeight"]);
                    }
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                    {
                        dtRow["TWt"] = Convert.ToDecimal(dtRow["TareWeight"]);
                    }
                    dtRow["Processed"] = 0;
                }

                DataView dvSort = dtOC.DefaultView;
                dvSort.Sort = "No DESC";
                dtOC = dvSort.ToTable();

                this.dgvPendingManifest.DataSource = null;
                this.dgvPendingManifest.DataSource = dtOC;
                this.SetPendingManifestGrid(0);

                if (this.dgvPendingManifest.Rows.Count > 0)
                {
                    this.btnCreateDM.Enabled = true;
                }
            }
            else
            {
                this.btnCreateDM.Enabled = false;
                this.dgvPendingManifest.DataSource = null;
                this.dgvPendingManifest.Columns["Delete"].Visible = false;
            }
        }

        /// <summary>
        /// Function will check whether the needs reasonability test or not.
        /// Created By  : Suvarna S.    Date : 18-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckReasonability()
        {
            bool requireReasonabilityTest = BL.Customer.DoesRequireReasonabilityTest(this.customerID);
            return requireReasonabilityTest;
        }

        /// <summary>
        /// Function checks whether the wt is reasonable if selected items billing method is count.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool IsWeightReasonable()
        {
            bool isReasonableFlag = true;

            //if (this.CheckReasonability())
            //{
            //    // Get reasonability test tolerance percentage from global settings.
            //    int reasonabilityPercentage = VC.ToInt32(
            //    BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance), false));

            //    decimal netItemWeight = 0;

            //    int scalledCount = 0;

            //    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
            //    {
            //        if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Scaled"].Value)))
            //        {
            //            if (dgvRow.Cells["Scaled"].Value.ToString() == "1")
            //            {
            //                scalledCount++;
            //            }
            //        }
            //    }

            //    if (this.dgvItemsList.SelectedRows.Count > 0)
            //    {
            //        if (VC.ToDecimal(this.grossWeight) != 0)
            //        {
            //            netItemWeight = this.grossWeight - this.preserveredGrossWt;
            //        }
            //        else
            //        {
            //            netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
            //        }

            //        decimal netItemWeightAc = 0;

            //        foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
            //        {
            //            if (string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Scaled"].Value)))
            //            {
            //                netItemWeightAc = netItemWeightAc + VC.ToDecimal(
            //                this.dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value);
            //            }
            //        }

            //        decimal netItemWeightTemp = this.quantity * avgClPcWeight;

            //        if (netItemWeight != netItemWeightTemp)
            //        {
            //            if (reasonabilityPercentage != 0)
            //            {
            //                decimal netWeightCriteria = ((netItemWeightTemp * reasonabilityPercentage) / 100);
            //                decimal minNetWeight = netItemWeightTemp - netWeightCriteria;
            //                decimal maxNetWeight = netItemWeightTemp + netWeightCriteria;

            //                if ((minNetWeight <= netItemWeight) && (netItemWeight <= maxNetWeight))
            //                {
            //                    isReasonableFlag = true;
            //                }
            //                else
            //                {
            //                    Classes.Common.ShowMessage("Weight is not reasonable");
            //                    this.btnScale.Select();
            //                    isReasonableFlag = false;
            //                }
            //            }
            //            else
            //            {
            //                this.drResult = MessageBox.Show("Selected customer has reasonability test enabled" +
            //                    " and Reasonability percentage are not defined in system settings for selected." +
            //                    " Do you want to continue?", "", MessageBoxButtons.YesNo);

            //                if (this.drResult == System.Windows.Forms.DialogResult.Yes)
            //                {
            //                    isReasonableFlag = true;
            //                }
            //                else
            //                {
            //                    isReasonableFlag = false;
            //                }
            //            }
            //        }
            //        else
            //        {
            //            isReasonableFlag = true;
            //        }
            //    }
            //    else
            //    {
            //        this.drResult = MessageBox.Show(
            //            "           This cart is being shipped empty", string.Empty
            //            , MessageBoxButtons.OKCancel);
            //        if (this.drResult == DialogResult.OK)
            //        {
            //            isReasonableFlag = true;
            //        }
            //        else
            //        {
            //            isReasonableFlag = false;
            //        }
            //    }
            //}

            return isReasonableFlag;
        }

        /// <summary>
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformAfterGettingRFIDCode(object sender, EventArgs e, bool flag)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.rfidData))
                {
                    int cartID = BL.Cart.GetHumanReadableCartIDFromMachineReadableCartID(this.rfidData);

                    this.grossWeight = this.GetScaleWeight();

                    foreach (DataGridViewRow dgvRow in this.dgvPendingManifest.Rows)
                    {
                        if (Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value) == cartID)
                        {
                            if (this.IsWeightReasonable())
                            {
                                dgvRow.Cells["NWt"].Value = this.grossWeight - Convert.ToInt32(dgvRow.Cells["TWt"].Value);
                                dgvRow.Cells["GWt"].Value = this.grossWeight;
                                dgvRow.Cells["No"].Value = 1;
                                dgvRow.Cells["Processed"].Value = 1;
                                //break;
                            }
                        }
                        else
                        {
                            dgvRow.Cells["No"].Value = Convert.ToInt32(dgvRow.Cells["No"].Value) + 1;
                        }
                    }

                    this.dgvPendingManifest.Sort(this.dgvPendingManifest.Columns["No"], ListSortDirection.Descending);
                    this.SetPendingManifestGrid(cartID);
                }

                this.RunScaleThread();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            //try
            //{
            //    if ((!string.IsNullOrEmpty(this.rfidData))
            //        && (this.rfidData != this.preservedRfidData))
            //    {
            //        int humanReadableCartID = 0;

            //        string data = this.rfidData.TrimEnd('\r');

            //        this.transponderCode = data;

            //        this.lblRFIDCode1.Text = data;

            //        bool isCodeValid = Classes.Common.IsTransponderCodeValid(data);

            //        if (isCodeValid)
            //        {
            //            if (BL.Cart.CheckMachineRedableIDExists(data))
            //            {
            //                humanReadableCartID =
            //                    BL.Cart.GetCartDetailsForMachineReadableCartID(data);
            //                //this.InsertEventRFIDThreadlog("3765 - RFID DATA = " + data + "Human readable = " + humanReadableCartID);
            //            }

            //            this.InfoMessageCartID(VC.ToString(humanReadableCartID));

            //            this.txtCartID.Focus();

            //            if ((humanReadableCartID != 0)
            //               && (humanReadableCartID != 10000))
            //            {
            //                this.cartTenThousand = false;
            //                this.isTransponderKnown = true;
            //                this.OnCartIDLeave();
            //            }
            //            else if (humanReadableCartID == 10000)
            //            {
            //                this.cartTenThousand = true;
            //                this.txtCartID.Focus();
            //                this.txtCartID.Select();
            //            }
            //            else
            //            {
            //                //this.InsertEventRFIDThreadlog("3765 - RFID DATA = " + data + " Human readable = " + humanReadableCartID);
            //                this.cartTenThousand = false;
            //                MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
            //                this.txtCartID.Text = string.Empty;
            //                this.txtCartID.ForeColor = Color.Black;
            //                this.isCartManuanlyEntered = true;
            //                this.txtCartID.Select();
            //                this.isTransponderKnown = false;
            //                this.rfidData = string.Empty;

            //                this.RunRFIDThread();
            //                //// Get port name
            //                //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
            //                //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
            //                //    , true);

            //                ////BackgroundWorker 
            //                //if (bwReadRFID != null)
            //                //{
            //                //    bwReadRFID.WorkerSupportsCancellation = true;
            //                //    bwReadRFID.CancelAsync();
            //                //    bwReadRFID.Dispose();
            //                //}

            //                //bwReadRFID = new BackgroundWorker();
            //                //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
            //                //bwReadRFID.RunWorkerCompleted +=
            //                //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
            //                //bwReadRFID.RunWorkerAsync();
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("Transponder code invalid. Try again.");
            //            this.btnSelectCartID.Select();

            //            this.RunRFIDThread();
            //            //// Get port name
            //            //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
            //            //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
            //            //    , true);

            //            ////BackgroundWorker 
            //            //if (bwReadRFID != null)
            //            //{
            //            //    bwReadRFID.WorkerSupportsCancellation = true;
            //            //    bwReadRFID.CancelAsync();
            //            //    bwReadRFID.Dispose();
            //            //}

            //            //bwReadRFID = new BackgroundWorker();
            //            //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
            //            //bwReadRFID.RunWorkerCompleted +=
            //            //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
            //            //bwReadRFID.RunWorkerAsync();
            //        }
            //    }
            //    else
            //    {
            //        if (!string.IsNullOrEmpty(this.preservedRfidData))
            //        {
            //            //cartAlreadyProcessed = true;  
            //            if (!string.IsNullOrEmpty(this.rfidData))
            //            {
            //                this.txtCartID.Text = Convert.ToString(
            //                    BL.Cart.GetCartDetailsForMachineReadableCartID(this.rfidData));
            //            }

            //            if (this.dgvPendingManifest.Rows.Count > 0)
            //            {
            //                if (Convert.ToString(this.dgvPendingManifest.Rows[0].Cells["MachineReadableCartID"].Value)
            //                    == this.rfidData)
            //                {
            //                    MessagePopup objMessagePopup = new MessagePopup();
            //                    objMessagePopup.MessageText = "This cart was the most recent one processed.";
            //                    objMessagePopup.TimerInterval = 7000;
            //                    objMessagePopup.ShowDialog();
            //                    this.VisibleCart(false, 0, false);
            //                    this.txtCartID.Text = string.Empty;
            //                    this.txtCartID.ForeColor = Color.Black;
            //                    this.lblRFIDCode1.Text = string.Empty;
            //                    //this.rfidData = string.Empty;
            //                    //this.OnCartIDClick(sender, e);

            //                    this.isCartManuanlyEntered = true;
            //                    this.rfidData = string.Empty;
            //                }

            //                this.RunRFIDThread();
            //                ////BackgroundWorker 
            //                //if (bwReadRFID != null)
            //                //{
            //                //    bwReadRFID.WorkerSupportsCancellation = true;
            //                //    bwReadRFID.CancelAsync();
            //                //    bwReadRFID.Dispose();
            //                //}

            //                //bwReadRFID = new BackgroundWorker();
            //                //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
            //                //bwReadRFID.RunWorkerCompleted +=
            //                //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
            //                //bwReadRFID.RunWorkerAsync();
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            //}
        }

        /// <summary>
        /// Function deletes data from OC and updates the datagridview
        /// Created By  : Suvarna S.    Date : 19-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnPendingManifestCellClick(int index)
        {
            if (!string.IsNullOrEmpty(VC.ToString(
                this.dgvPendingManifest.Rows[index].Cells["HumanReadableCartID"].Value)))
            {
                int cartID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["HumanReadableCartID"].Value);

                int custID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["CustomerID"].Value);

                int divID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["CustomerDivisionID"].Value);

                this.outgoingCleanNumber = BL.OutgoingClean.OutgoingCleanSelectID(
                    custID, cartID, divID);

                if (!string.IsNullOrEmpty(this.outgoingCleanNumber))
                {
                    BL.OutgoingClean.OutgoingCleanDelete(this.outgoingCleanNumber);
                    BL.OutgoingClean.OutgoingCleanLinenItemDelete(this.outgoingCleanNumber);

                    this.GetPendingManifestCartsForCustomerAndDivision(false);
                }
                else
                {
                    if (index != 0)
                    {
                        if (this.dgvPendingManifest.Rows.Count > 0)
                        {
                            this.dgvPendingManifest.Rows.RemoveAt(index);
                        }
                    }
                }

                if (index != 0)
                {
                    if (this.dgvPendingManifest.Rows.Count > index)
                    {
                        this.dgvPendingManifest.Rows[index - 1].Selected = true;
                    }
                    else if (this.dgvPendingManifest.Rows.Count > 0)
                    {
                        this.dgvPendingManifest.Rows[this.dgvPendingManifest.Rows.Count - 1].Selected = true;
                    }
                }
                else
                {
                    if (this.dgvPendingManifest.Rows.Count > 0)
                    {
                        this.dgvPendingManifest.Rows[0].Selected = true;
                    }
                }
            }
        }

        #endregion General Funcations

        #region Scale Functions

        private void CancelScaleWtThread()
        {
            if (bwReadScaleWt != null)
            {
                if (this.bwReadScaleWt.IsBusy)
                {
                    bwReadScaleWt.WorkerSupportsCancellation = true;
                    bwReadScaleWt.CancelAsync();
                    bwReadScaleWt.Dispose();
                }
            }
        }

        private void RunScaleThread()
        {
            if (bwReadScaleWt != null)
            {
                bwReadScaleWt.WorkerSupportsCancellation = true;
                bwReadScaleWt.CancelAsync();
                bwReadScaleWt.Dispose();
            }

            bwReadScaleWt = new BackgroundWorker();
            bwReadScaleWt.DoWork += new DoWorkEventHandler(bwReadScaleWt_DoWork);
            bwReadScaleWt.RunWorkerCompleted +=
                new RunWorkerCompletedEventHandler(bwReadScaleWt_RunWorkerCompleted);
            bwReadScaleWt.RunWorkerAsync();
        }

        void bwReadScaleWt_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                do
                {
                    this.grossWeight = this.GetScaleWeight();
                } while ((this.grossWeight != 0) 
                    && (this.isOpened));
                //latestGrWt = this.GetScaleWeight();

                //if (latestGrWt != 0)
                //{
                //    do
                //    {
                //        int wt = 0;

                //        if (!this.readingWeight)
                //        {
                //            wt = this.GetScaleWeight();
                //        }
                //        else
                //        {
                //            wt = this.grossWeight;
                //        }

                //        if ((!string.IsNullOrEmpty(Convert.ToString(wt)))
                //            && (Convert.ToString(wt) != "0"))
                //        {
                //            if (Convert.ToInt32(wt) < 25)
                //            {
                //                MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);
                //                break;
                //            }
                //            else
                //            {
                //                latestGrWt = Convert.ToInt32(wt);
                //            }
                //        }
                //        else
                //        {
                //            Thread.Sleep(2000);

                //            int wtNew = 0;

                //            if (!readingWeight)
                //            {
                //                wtNew = this.GetScaleWeight();
                //            }
                //            else
                //            {
                //                wtNew = this.grossWeight;
                //            }

                //            if (!readingWeight)
                //            {
                //                wtNew = this.GetScaleWeight();
                //            }
                //            else
                //            {
                //                wtNew = this.grossWeight;
                //            }

                //            if ((!string.IsNullOrEmpty(Convert.ToString(wtNew)))
                //                && (Convert.ToString(wtNew) != "0"))
                //            {
                //                if (Convert.ToInt32(wtNew) < 25)
                //                {
                //                    MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);
                //                    break;
                //                }
                //                else
                //                {
                //                    latestGrWt = Convert.ToInt32(wtNew);
                //                }
                //            }
                //            else
                //            {
                //                latestGrWt = -1;
                //            }
                //        }
                //    } while ((latestGrWt != 0) && (latestGrWt != -1));
                //}
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        void bwReadScaleWt_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                if (this.isOpened)
                {
                    this.RunRFIDThread();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function reads scale wt.
        /// Created By  : Suvarna S.    Date : 10-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private int GetScaleWeight()
        {
            try
            {
                this.readingWeight = true;
                this.grossWeight = 0;

                // Check if port is not null and not opened
                if (serialPortScale != null)
                {
                    if (serialPortScale.IsOpen)
                    {
                        serialPortScale.Close();
                    }
                }

                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

                if (!string.IsNullOrEmpty(port))
                {
                    // Open port
                    serialPortScale = new SerialPort(port, 9600, Parity.None, 8);
                    serialPortScale.Open();

                    // Fire print of equipment
                    serialPortScale.Write("P");

                    // Read data
                    Thread.Sleep(50);

                    string readData = serialPortScale.ReadExisting();

                    if (!string.IsNullOrEmpty(readData))
                    {
                        // Trim data
                        string dataTrimed = readData.Substring(1, 8);

                        //this.InfoMessageCartWeight(dataTrimed);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            finally
            {
                // Close port
                if (serialPortScale != null)
                {
                    serialPortScale.Close();
                }
            }

            this.readingWeight = false;
            return this.grossWeight;
        }

        #endregion Scale Functions

        #region RFID Functions

        /// <summary>
        /// Function will read RFID code for the transponder provided.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private string ReadRFID()
        {
            this.readingRFID = true;
            this.isCartManuanlyEntered = true;
            rfidData = "";
            // Start - While providing new build comment following code
            //this.isCartManuanlyEntered = false;
            //rfidData = "0103C5E19F";
            //rfidData = "0103C7E50C";
            //rfidData = "0104DB88D0";
            //rfidData = "0103963578";
            //rfidData = "0103C5D58C";
            //rfidData = "0103C5DE02";
            //rfidData = "0104DB3F92";
            //rfidData = "0104DB9815";
            //rfidData = "0103C5D475";
            //rfidData = "0103C5E19F";
            //rfidData = "0104DB6CD1";
            //rfidData = "0103C5E19F";
            //rfidData = "0104DB6CD1";
            //rfidData = "0103951FFF";
            //rfidData = "0103951FFE";
            //rfidData = "1300483462";
            // End - While providing new build comment following code
            if (!string.IsNullOrEmpty(rfidPort))
            {
                try
                {
                    if (serialPortRFID != null)
                    {
                        if (serialPortRFID.IsOpen)
                        {
                            serialPortRFID.Close();
                        }
                    }

                    serialPortRFID = new SerialPort(rfidPort, 9600, Parity.None, 8);

                    if (!serialPortRFID.IsOpen)
                    {
                        serialPortRFID.Open();
                        rfidData = serialPortRFID.ReadLine();
                    }
                    else
                    {
                        serialPortRFID.Close();
                        serialPortRFID.Open();
                        rfidData = serialPortRFID.ReadLine();
                    }

                    this.isCartManuanlyEntered = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
                finally
                {
                    serialPortRFID.Close();
                    serialPortRFID.Dispose();
                }
            }
            else
            {
                MessageBox.Show("Please provide port name to read RFID code");
            }

            this.readingRFID = false;

            return rfidData;
        }

        private void RunRFIDThread()
        {
            if (!this.readingRFID)
            {
                // Get port name
                this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                    , true);

                //BackgroundWorker 
                if (bwReadRFID != null)
                {
                    bwReadRFID.WorkerSupportsCancellation = true;
                    bwReadRFID.CancelAsync();
                    bwReadRFID.Dispose();
                }

                bwReadRFID = new BackgroundWorker();
                bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                bwReadRFID.RunWorkerCompleted +=
                    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                bwReadRFID.RunWorkerAsync();
            }
        }

        /// <summary>
        /// Generated new event to start reading RFID 
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        void bwReadRFID_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                if (this.isOpened)
                {
                    rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                            Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                    do
                    {
                        if (this.isCartManuanlyEntered)
                        {
                            if (!isWeightManualyEntered)
                            {
                                if (!readingWeight)
                                {
                                    this.grossWeight = this.GetScaleWeight();
                                }
                            }

                            if (this.grossWeight == 0)
                            {
                                this.rfidData = this.ReadRFID();
                            }
                        }
                        else
                        {
                            this.grossWeight = this.GetScaleWeight();

                            this.rfidData = this.ReadRFID();
                        }

                    } while
                        ((this.isOpened)
                        && (this.isCartManuanlyEntered)
                        && (string.IsNullOrEmpty(this.rfidData))
                        && (!this.readingRFID));
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Generated new event to stop RFID thread and perform next action
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        void bwReadRFID_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                this.CancelRFIDThread();
                this.CancelScaleWtThread();
                this.PerformAfterGettingRFIDCode(sender, e, true);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CancelRFIDThread()
        {
            if (bwReadRFID != null)
            {
                if (this.bwReadRFID.IsBusy)
                {
                    bwReadRFID.WorkerSupportsCancellation = true;
                    bwReadRFID.CancelAsync();
                    bwReadRFID.Dispose();
                }
            }
        }

        #endregion RFID Functions

        #region Events

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectCustomerClick();
                this.RunRFIDThread();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
       
        private void CartPackersManifestedForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.isOpened = true;
                this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
                this.btnSelectCustomer.Text = "&Select Customer";
                this.dgvPendingManifest.DataSource = null;
                this.btnCreateDM.Enabled = false;
                this.btnEditCartContents.Enabled = false;
                this.dgvPendingManifest.Columns["Delete"].Visible = false;
                this.GetPendingManifestCartsForCustomerAndDivision(true);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CartPackersManifestedForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.isOpened = false;
            this.CancelRFIDThread();
            this.CancelScaleWtThread();
        }

        private void dgvPendingManifest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        int index = this.dgvPendingManifest.SelectedRows[0].Index;

                        this.OnPendingManifestCellClick(index);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}