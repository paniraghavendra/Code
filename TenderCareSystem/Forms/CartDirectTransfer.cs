using Entities;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
namespace TenderCareSystem.Forms
{
    public partial class CartDirectTransfer : Form
    {
        #region private variable declaration

        private string menuName = string.Empty;
        private int humanReadableCartID;
        private int currentLocation;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objPickupReportParameterList;
        private int driverId;
        private int fromCustomerId;
        private int toCustomerId;
        private string TransferDate = string.Empty;
        private string TransferID;
        private int WeighmasterID;
        private string PlantName = string.Empty;
        private int TruckNumber;

        private string DeliveryTimeHH = string.Empty;
        private string DeliveryTimeMM = string.Empty;
        private string PickUpTimeHH = string.Empty;
        private string PickUpTimeMM = string.Empty;

        private string pickupDate;
        private string deliverydate;

    
        #endregion

        public CartDirectTransfer()
        {
            InitializeComponent();
        }

        public CartDirectTransfer(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        #region Events

        private void txtCartIds_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtCartIds_KeyPress(object sender, KeyPressEventArgs e)
        {
            //try
            //{
            //    if (ValidateData())
            //    {
            //        if (e.KeyChar == 13)
            //        {
            //            //string inputCartId = txtCartIds.Text.Trim();
            //            if (!String.IsNullOrEmpty(inputCartId))
            //            {
            //                listBoxCartIds.Items.Add(inputCartId);
            //                //txtCartIds.Clear();
            //            }
            //        }
            //    }              
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        private void cmdAddCarts_Click(object sender, EventArgs e)
        {
            //string inputCartId = txtCartIds.Text.Trim();

            //if (!String.IsNullOrEmpty(inputCartId))
            //{
            //    listBoxCartIds.Items.Add(inputCartId);
            //    txtCartIds.Clear();
            //}
        }
        private void txtCartID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                e.Handled = true;


            //this.InsertEventlog("txtCartID_KeyPress");
        }

        private void txtCartID_Enter(object sender, EventArgs e)
        {
            //commented by Umesh on 03/10/2023 as per Richard, remove the password verification
            //if (Convert.ToInt32(this.humanReadableCartID) > 0)
            //{
            //    this.isBagButtonClicked = false;
            //}
            //if (this.isBagButtonClicked)
            //{
            //}
            //else
            //{
            //    PasscodeVerify passcode = new PasscodeVerify();
            //    passcode.ShowDialog();
            //    if (passcode.isVerify)
            //        txtCartID.Focus();
            //    //else
            //    //    txtBarcode11Value.Focus();
            //}
        }

        private void CartManulaTransferLogForm_Load(object sender, EventArgs e)
        {
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

            FillComboes();
            this.FillComboTruckNumber();
            this.cboTruckNumber.SelectedIndex = 0;
            this.warningLabel.Text = "*Please fill all mandatory fields before selecting cart ID#'s";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                this.Dispose();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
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


                if (SaveCartManualTransfer())
                {
                    this.Close();
                }


            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCartIds_Click(object sender, EventArgs e)
        {

        }

        private void cartHumanRedableCartIDLookupTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            //try
            //{
            //    if (ValidateData())
            //    {
            //        if (e.KeyChar == 13)
            //        {
            //            string inputCartId = txtHumanReadableCartIDLookup.Text.Trim();
            //            if (!String.IsNullOrEmpty(inputCartId))
            //            {
            //                listBoxCartIds.Items.Add(inputCartId);
            //                txtHumanReadableCartIDLookup.Clear();
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        private void cartHumanRedableCartIDLookupTextBox1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void cartHumanRedableCartIDLookupTextBox1_Enter(object sender, EventArgs e)
        {
            //try
            //{
            //    if (ValidateData())
            //    {
            //        string inputCartId = txtHumanReadableCartIDLookup.Text.Trim();
            //        if (!String.IsNullOrEmpty(inputCartId))
            //        {
            //            listBoxCartIds.Items.Add(inputCartId);
            //            txtHumanReadableCartIDLookup.Clear();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        private void cartHumanRedableCartIDLookupTextBox1_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                bool isValid = true;
                txtHumanReadableCartIDLookup.Text = VC.ToString(e.Row[1]);
                txtHumanReadableCartIDLookup.Focus();

                string inputCartId = txtHumanReadableCartIDLookup.Text.Trim();

                if (CheckAvailabilityOfCart(inputCartId))
                {
                    if (ValidateData())
                    {

                        if (!String.IsNullOrEmpty(inputCartId))
                        {
                            if (listBoxCartIds.Items.Count > 0)
                            {
                                foreach (var cartId in listBoxCartIds.Items)
                                {
                                    int selectedItemId = VC.ToInt32(cartId.ToString());

                                    if (selectedItemId == VC.ToInt32(inputCartId))
                                    {
                                        isValid = false;
                                        Common.ShowMessage("This cart id is already selected");
                                    }

                                }

                                if (isValid)
                                {
                                    listBoxCartIds.Items.Add(inputCartId);
                                    txtHumanReadableCartIDLookup.Clear();
                                }
                            }
                            else
                            {
                                listBoxCartIds.Items.Add(inputCartId);
                                txtHumanReadableCartIDLookup.Clear();
                            }



                        }

                    }
                    else
                    {
                        this.warningLabel.Text = "*Please fill all mandatory fields before selecting cart ID#'s";
                        warningLabel.Visible = true;
                    }
                }
                else
                {
                    if (MessageBox.Show(txtHumanReadableCartIDLookup.Text + " #cart id is not available at " + cboFromCustomer.Text + ", you want to transfer?",
                                    "Cart location Check"
                                               , MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        if (ValidateData())
                        {

                            if (!String.IsNullOrEmpty(inputCartId))
                            {
                                if (listBoxCartIds.Items.Count > 0)
                                {
                                    foreach (var cartId in listBoxCartIds.Items)
                                    {
                                        int selectedItemId = VC.ToInt32(cartId.ToString());

                                        if (selectedItemId == VC.ToInt32(inputCartId))
                                        {
                                            isValid = false;
                                            Common.ShowMessage("This cart id is already selected");
                                        }

                                    }

                                    if (isValid)
                                    {
                                        listBoxCartIds.Items.Add(inputCartId);
                                        txtHumanReadableCartIDLookup.Clear();
                                    }
                                }
                                else
                                {
                                    listBoxCartIds.Items.Add(inputCartId);
                                    txtHumanReadableCartIDLookup.Clear();
                                }



                            }

                        }
                        else
                        {
                            this.warningLabel.Text = "*Please fill all mandatory fields before selecting cart ID#'s";
                            warningLabel.Visible = true;
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion              

        #region Functions

        private void SetValues()
        {

            this.humanReadableCartID = 0;           
            this.driverId = Convert.ToInt32(cboDriver.SelectedValue);
            this.fromCustomerId = Convert.ToInt32(cboFromCustomer.SelectedValue);
            this.toCustomerId = Convert.ToInt32(cboToCustomer.SelectedValue);
            this.pickupDate = dtpPickupDate.Text + " " + CboPickupHH.Text + ":" + CboPickupMM.Text;
            this.deliverydate = dtpDeliveryDate.Text + " " + CboDeliveryHH.Text + ":" + CboDeliveryMM.Text;
            //this.TransferTimeHH = cboDeliveryTimeHrs.Text;
            //this.TransferTimeMM = cboDeliveryTimeMins.Text;
            this.TransferID = BL.CartLocation.GetNextDirectTransferNumber();
            this.WeighmasterID = Convert.ToInt32(cboWeightmaster.SelectedValue);
            this.TruckNumber = Convert.ToInt32(cboTruckNumber.Text);
            this.DeliveryTimeHH = CboDeliveryHH.Text;
            this.DeliveryTimeMM = CboDeliveryMM.Text;
            this.PickUpTimeHH = CboPickupHH.Text;
            this.PickUpTimeMM = CboPickupMM.Text;

            if (System.IO.File.Exists("C:\\tcis\\ThisPc.txt"))
            {
                PlantName = File.ReadLines("C:\\tcis\\ThisPc.txt").ElementAtOrDefault(0);
            }
            this.currentLocation = BL.PlantMaster.GetPlantIdFromPlantName(PlantName);

        }

        //Added by Yogesh Gugale 12-April-2019 As per Richard inputs, want to change the existing truck number
        //Create a note pad file so in future, he can changed the truck numbers.
        private void FillComboTruckNumber()
        {
            string sApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            using (StreamReader sr = File.OpenText(sApplicationPath + "\\Truck Numbers.txt"))
            {
                cboTruckNumber.Items.Add("<Select>");
                string s = String.Empty;
                while ((s = sr.ReadLine()) != null)
                {
                    cboTruckNumber.Items.Add(s);
                }
            }
            if (cboTruckNumber.Items.Count > 0)
                cboTruckNumber.SelectedIndex = 0;
            //cboTruckNumber.SelectedIndex = -1;
        }

        private bool SaveCartManualTransfer()
        {
            bool isTrue = false;

            try
            {
                if (!ValidateData())
                {
                    return false;
                }

                if (this.listBoxCartIds.Items.Count < 1)
                {
                    Common.ShowMessage("Please select carts to process");
                    this.txtHumanReadableCartIDLookup.Select();
                    isTrue = false;
                }
                else
                {
                    SetValues();

                    if (DirectTransferCartInsert())
                    {
                        foreach (var cartId in listBoxCartIds.Items)
                        {
                            int selectedItemId = VC.ToInt32(cartId.ToString());
                            if (selectedItemId > 0)
                            {
                                Entities.CartLocation objCartLocation = CreateCartLocation(selectedItemId);
                                CartLocationInsert(objCartLocation);
                                DirectTransferCartIdsInsert(objCartLocation.TransferID, selectedItemId);
                            }
                        }

                        PrintDMReceipt(TransferID);
                        PrintPUReceipt(TransferID);

                        isTrue = true;

                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

            return isTrue;
        }

        private bool DirectTransferCartInsert()
        {
            return BL.CartLocation.DirectTransfersCartInsert(
                this.TransferID,
                this.humanReadableCartID,
                1,
                this.toCustomerId,
                this.fromCustomerId,
                DateTime.Now.Date,
                Convert.ToInt32(CboDeliveryHH.Text.Trim()),
                Convert.ToInt32(string.IsNullOrEmpty(CboDeliveryHH.Text) ? "0" : CboDeliveryMM.Text),
                string.Empty,
                "Direct Transfer",
                TenderCareInformationSystemForm.UserID,
                this.WeighmasterID,
                VC.ToInt32(cboDriver.SelectedValue),
                this.TruckNumber,
                this.DeliveryTimeHH,
                this.DeliveryTimeMM,
                this.PickUpTimeHH,
                this.PickUpTimeMM,
                this.pickupDate,
                this.deliverydate
            );
        }

        private Entities.CartLocation CreateCartLocation(int selectedItemId)
        {
            Entities.CartLocation objCartLocation = new Entities.CartLocation
            {
                MachineRedableCartID = " ",
                HumanRedableCartID = selectedItemId,
                Location = 1,
                CustomerIDTo = toCustomerId,
                CustomerIDFrom = fromCustomerId,
                Date = DateTime.Now.Date,
                TimeHrs = CboDeliveryHH.Text.Trim(),
                TimeMins = string.IsNullOrEmpty(CboDeliveryMM.Text) ? "00" : CboDeliveryMM.Text.Trim(),
                TimeAmPm = null,
                TransferID = TransferID.Trim(),
                UserID = TenderCareInformationSystemForm.UserID,
                WeighmasterID = WeighmasterID,
                DriverID = VC.ToInt32(cboDriver.SelectedValue)
            };

            return objCartLocation;
        }

        private void CartLocationInsert(Entities.CartLocation objCartLocation)
        {
            BL.CartLocation.CartLocationInsert(objCartLocation, Convert.ToString(Classes.Common.SplitString(Convert.ToString(Enums.FixedValuesEnum.ManualTransfer))));
        }

        private void DirectTransferCartIdsInsert(string transferId, int selectedItemId)
        {
            BL.CartLocation.DirectTransferCartIdsInsert(transferId, selectedItemId);
        }

        private bool CheckAvailabilityOfCart(string inputCartId)
        {
            bool isTrue = false;

            string custId = BL.CartLocation.GetRecentLocationOfCartWithCustId(Convert.ToInt32(inputCartId));

            if (Convert.ToInt32(cboFromCustomer.SelectedValue) == Convert.ToInt32(custId))
            {
                isTrue = true;
            }
            else
            {
                isTrue = false;
            }

            return isTrue;

        }

        private void resetControls()
        {
            txtHumanReadableCartIDLookup.Text = "";
            listBoxCartIds.Items.Clear();
        }
        private DataTable GetDirectTransferDataForDM(string DirectTransferNumber)
        {

            DataTable dt = BL.CartLocation.GetDirectTransferDataForDM(DirectTransferNumber);

            dt.Columns.Add("OutgoingCleanNumber", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Quanity", typeof(string));
            dt.Columns.Add("NetWeight", typeof(string));
            dt.Columns.Add("GrossWeight", typeof(string));
            dt.Columns.Add("Abbreviation", typeof(string));
            dt.Columns.Add("CustomerDivisionID", typeof(string));
            dt.Columns.Add("Division", typeof(string));
            dt.Columns.Add("SubtotalID", typeof(string));
            dt.Columns.Add("SubtotalAmount", typeof(string));
            dt.Columns.Add("IsSingleItem", typeof(string));
            dt.Columns.Add("BillingMethod", typeof(string));
            dt.Columns.Add("CostPerPoundInDollar", typeof(string));
            dt.Columns.Add("SuppressAllWtInfoOnDMReprort", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(string));
            dt.Columns.Add("LinenTypeID", typeof(string));
            dt.Columns.Add("AvgCleanPcWeight", typeof(string));

            foreach (DataRow dr in dt.Rows)
            {
                dr["OutgoingCleanNumber"] = "OC - 000000";
                dr["Name"] = ">>>Empty Cart<<<";
                dr["Quanity"] = "0";
                dr["NetWeight"] = "0.00";
                dr["GrossWeight"] = "0.00";
                dr["Abbreviation"] = "";
                dr["CustomerDivisionID"] = "1";
                dr["Division"] = "Rooms";
                dr["SubtotalID"] = "0";
                dr["SubtotalAmount"] = "0.00";
                dr["IsSingleItem"] = "1";
                dr["BillingMethod"] = "0";
                dr["CostPerPoundInDollar"] = "0.0000";
                dr["SuppressAllWtInfoOnDMReprort"] = "0";
                dr["IsDeleted"] = "0";
                dr["LinenTypeID"] = "0";
                dr["AvgCleanPcWeight"] = "0";

            }




            return dt;
        }

        private DataTable GetDirectTransferDataForSummaryDM(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("LinenItemID", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Quanity", typeof(string));
            dt.Columns.Add("OutgoingCleanNumber", typeof(string));
            dt.Columns.Add("CustomerDivisionID", typeof(string));
            dt.Columns.Add("Division", typeof(string));
            dt.Columns.Add("LinenItemCategoryID", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("IsSingleItem", typeof(string));

            return dt;
        }

        private string GetDivs(DataTable dtDivs)
        {
            string ids = string.Empty;

            foreach (DataRow dtRow in dtDivs.Rows)
            {
                if (string.IsNullOrEmpty(ids))
                {
                    ids = VC.ToString(dtRow["CustomerDivisionID"]);
                }
                else
                {
                    ids = ids + "','" + VC.ToString(dtRow["CustomerDivisionID"]);
                }
            }

            return ids;
        }


        private List<ReportParameter> GetReportParameters(string manifestNumber
    , int loadedCount, int emptyCount, int divisionCount)
        {
            // Set report parameters
            List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();


            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerName", this.cboToCustomer.Text));


            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "DeliveryNumber", manifestNumber));

            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "DeliveryDate", VC.ToString(this.dtpDeliveryDate.Value)));

            //objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
            //    "DeliveryTime", cboDeliveryTimeHrs.Text.Trim() + ":" +
            //        cboDeliveryTimeMins.Text.Trim()));


            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "DriverName", this.cboDriver.Text.Trim()));

            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "WeighmasterName", this.cboWeightmaster.Text.Trim()));



            // Return report parametes list
            return objReportParameterList;
        }


        private void ProcessReports(bool suppressAllWtInfoOnDMReprort, DataTable dtReportData, DataTable dtItemSummary, string DirectTransferNumber)
        {



            if ((dtReportData != null) && (dtReportData.Rows.Count > 0))
            {
                DataView dvFilter = dtReportData.DefaultView;
                DataTable dtCombined = dvFilter.ToTable();

                string combinedDivs = this.GetDivs(dtCombined);



                DataView dvDivsNotIn = dtReportData.DefaultView;
                //dvDivsNotIn.RowFilter = "CustomerDivisionID NOT IN ('" + combinedDivs + "')";
                DataTable dtDivsNotIn = dvDivsNotIn.ToTable();

                DataView dvRoomFilter = dtDivsNotIn.DefaultView;
                dvRoomFilter.RowFilter = "CustomerDivisionID = 1";
                DataTable dtRooms = dvRoomFilter.ToTable();

                DataView dvRoomFilterItems = dtItemSummary.DefaultView;
                dvRoomFilterItems.RowFilter = "CustomerDivisionID = 1";
                DataTable dtRoomsItems = dvRoomFilterItems.ToTable();

                DataView dvFAndBFilter = dtDivsNotIn.DefaultView;
                dvFAndBFilter.RowFilter = "CustomerDivisionID = 2";
                DataTable dtFAndB = dvFAndBFilter.ToTable();

                DataView dvFAndBFilterItems = dtItemSummary.DefaultView;
                dvFAndBFilterItems.RowFilter = "CustomerDivisionID = 2";
                DataTable dtFAndBItems = dvFAndBFilterItems.ToTable();

                DataView dvSpaFilter = dtDivsNotIn.DefaultView;
                dvSpaFilter.RowFilter = "CustomerDivisionID = 3";
                DataTable dtSpa = dvSpaFilter.ToTable();

                DataView dvSpaFilterItems = dtItemSummary.DefaultView;
                dvSpaFilterItems.RowFilter = "CustomerDivisionID = 3";
                DataTable dtSpaItems = dvSpaFilterItems.ToTable();


                try
                {
                    #region roomsDivision
                    if (dtRooms.Rows.Count > 0)
                    {

                        double TotalNetWtForDMFileName = 0;

                        ReportViewerForm objReportViewerForm = new ReportViewerForm(1);
                        objReportViewerForm.DirectTransferNumber = DirectTransferNumber;
                        objReportViewerForm.ReportName = Enums.ReportNameEnum.DirectTransferDM;


                        // Add datatables in dataset
                        DataSet dsReportData = new DataSet();
                        dsReportData.Tables.Add(dtRooms);
                        dsReportData.Tables.Add(dtRoomsItems);

                        DataView view = new DataView(dtRooms);
                        DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                        int divisionCount = distinctValues.Rows.Count;

                        int emptyCount = 0;
                        int loadedCount = 0;

                        int preserverdCartID = 0;

                        //TotalNetWtForDMFileName = 0;
                        foreach (DataRow dtRow in dtRooms.Rows)
                        {
                            if (preserverdCartID != Convert.ToInt32(dtRow["HumanReadableCartID"]))
                            {
                                if ((dtRow["Name"].ToString() == ">>>Empty Cart<<<")
                                    && (dtRow["CustomerDivisionID"].ToString() == "1"))
                                {
                                    emptyCount = emptyCount + 1;
                                }
                                else if ((dtRow["Name"].ToString() != ">>>Empty Cart<<<")
                                    && (dtRow["CustomerDivisionID"].ToString() == "1"))
                                {

                                    loadedCount = loadedCount + 1;
                                }
                            }
                            preserverdCartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);

                            if (dtRow["NetWeight"].ToString() != "")
                            {
                                TotalNetWtForDMFileName = TotalNetWtForDMFileName + Convert.ToDouble(dtRow["NetWeight"]);
                            }

                            //var test = Convert.ToDouble(dtRow["NetWeight"]);
                            //342
                        }

                        objReportViewerForm.DsReportData = dsReportData;

                        objReportViewerForm.CustomerName = this.cboToCustomer.Text;
                        objReportViewerForm.CustomerID = this.toCustomerId;
                        objReportViewerForm.customerCode = objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(this.toCustomerId);
                        objReportViewerForm.DivisionID = 1;//Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        objReportViewerForm.WeighmasterID = this.WeighmasterID;
                        objReportViewerForm.DriverID = this.driverId;
                        objReportViewerForm.LoadedCarts = loadedCount;
                        objReportViewerForm.EmptyCarts = emptyCount;
                        objReportViewerForm.Text = this.cboToCustomer.Text + " " +
                                        objReportViewerForm.DMNumber;
                        objReportViewerForm.DeliveryDateTime = Convert.ToDateTime(this.TransferDate);
                        //objReportViewerForm.Hrs = this.cboDeliveryTimeHrs.Text.Trim();
                        //objReportViewerForm.Mins = this.cboDeliveryTimeMins.Text.Trim();
                        //objReportViewerForm.AmPm = this.cboDeliveryTimeAmPm.Text.Trim();


                        DataView dataView = new DataView(dtRooms);

                        DataTable distinctTable = dataView.ToTable(true, "HumanReadableCartID");

                        var result = from row in distinctTable.AsEnumerable()
                                     where row.Field<int>("HumanReadableCartID") < 0
                                     select row;



                        objReportViewerForm.ReportParameters = this.GetReportParameters(
                            objReportViewerForm.DirectTransferNumber, loadedCount, emptyCount, divisionCount);
                        objReportViewerForm.Show();

                        objReportViewerForm.createPDFandSendEmail();
                        //objReportViewerForm.Close();


                    }
                    #endregion roomsDivision



                }
                catch (Exception ex)
                {
                    Classes.Common.DisplayError(ex);
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
            }
        }

        private void PrintDMReceipt(string DirectTransferNumber)
        {

            DataTable dtIncomingSoil = GetDirectTransferReceiptData(DirectTransferNumber, ReportNameEnum.DirectTransferDM);
            dtIncomingSoil.Columns.Add("TruckNumber");
            //string colorvisual = string.Empty;
            foreach (DataRow dtRow in dtIncomingSoil.Rows)
            {

                dtRow["PickupDate"] = this.deliverydate;
                dtRow["PickupTime"] = this.DeliveryTimeHH + ":" + this.DeliveryTimeMM;
                dtRow["TruckNumber"] = this.cboTruckNumber.Text;
                string color = dtRow["color"].ToString();
                if (color == "")
                {
                    dtRow["Color"] = "White";
                    dtRow["MachineReadableCartId"] = "#FFFFFF";
                }
                else
                {
                    var colorvisual = getColorVisual(color);
                    var colorValues = colorvisual.Split(',');
                    Color myColor = Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
                    string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                    dtRow["MachineReadableCartId"] = "#" + hex;
                }

                //string truckNumber = "";
                //dtRow["TruckNumber"] = truckNumber;
            }

            if ((dtIncomingSoil != null) && (dtIncomingSoil.Rows.Count > 0))
            {
                //Below Code Written By Ravi K to split and display the Driver name and WeighMaster Name in short Form
                //as requested by Richard on 11th Mar 2013
                string DriverName = string.Empty;
                string WeighMasterName = string.Empty;

                //int incomingSoilRowCount = 0;

                DataSet dsIncomingSoil = new System.Data.DataSet();
                dsIncomingSoil.Tables.Add(dtIncomingSoil);

                this.OpenReportViewerForDirectReceipt(dtIncomingSoil, DirectTransferNumber, ReportNameEnum.DirectTransferDM);
            }
            else
            {
            }

            //bool suppressAllWtInfoOnDMReprort = true;
            ////    BL.Customer.doesSuppressAllWtInfoOnDMReprort(this.customerID);

            //DataTable dtReportData = new DataTable();
            //DataTable dtItemSummary = new DataTable();

            //if (suppressAllWtInfoOnDMReprort)
            //{
            //    dtReportData = this.GetDirectTransferDataForDM(DirectTransferNumber);
            //    //DataView dvFilter = dtReportData.DefaultView;
            //    //dvFilter.RowFilter = "Name = '>>>Empty Cart<<<' OR LinenItemID <> 0";
            //    //dtReportData = dvFilter.ToTable();

            //    dtItemSummary = this.GetDirectTransferDataForSummaryDM(DirectTransferNumber);
            //    this.ProcessReports(suppressAllWtInfoOnDMReprort, dtReportData, dtItemSummary,DirectTransferNumber);
            //}
            //else
            //{
            //    dtReportData = this.GetReportDataSetForNewDM(outGoingCleanIDs);
            //    //dtReportData.Columns.Add("ColorVisual",typeof(string));
            //    string colorvisual = string.Empty;
            //    foreach (DataRow dtRow in dtReportData.Rows)
            //    {
            //        string color = dtRow["Color"].ToString();
            //        if (color == "")
            //        {
            //            colorvisual = "Black";
            //            dtRow["Color"] = "White";
            //            dtRow["MachineReadableCartId"] = "#FFFFFF";
            //        }
            //        else
            //        {
            //            colorvisual = getColorVisual(color);
            //            var colorValues = colorvisual.Split(',');
            //            Color myColor = Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
            //            string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
            //            dtRow["MachineReadableCartId"] = "#" + hex;
            //        }
            //    }

            //    dtItemSummary = BL.Manifest.RptDMReportItemSummarySelect(outGoingCleanIDs);

            //    for (int index = 0; index <= dtReportData.Rows.Count - 1; index++)
            //    {
            //        DataRow row = dtReportData.Rows[index];

            //        if (Convert.ToString(row["Name"]) == "      Combined Net Wt.")
            //        {
            //            if (Convert.ToInt32(dtReportData.Rows[index - 1]["BillingMethod"]) == 1)
            //            {
            //                dtReportData.Rows.Remove(row);
            //            }
            //        }
            //    }

            //    this.ProcessReports(suppressAllWtInfoOnDMReprort, dtReportData, dtItemSummary);
            //}


        }

        private void SaveCartLocationError()
        {
            StringBuilder sb = new StringBuilder();

            string ErrorLogFilePath = Application.StartupPath + "/" + "CartLocationError";

            ErrorLogFilePath = ErrorLogFilePath + ".txt";

            //sb.Append(DateTime.Now.ToString() + " , " + TenderCareInformationSystemForm.UserName + " , During manual transfer, cart ID# " + txtCartID.Text + ", current location was " + cboFromCustomer.Text + Environment.NewLine);

            File.AppendAllText(ErrorLogFilePath, Convert.ToString(sb));
        }


        private void FillComboes()
        {
            // Set combobox selected indexes for predefined comboes
            this.CboPickupMM.SelectedIndex = 0;
            this.CboDeliveryMM.SelectedIndex = 0;

            // Fill comboboes programatically
            BL.Customer.FillCustomerCombobox(this.cboFromCustomer, true, Enums.SelectAllEnum.Select);
            BL.Customer.FillCustomerCombobox(this.cboToCustomer, true, Enums.SelectAllEnum.Select);
            BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);

            //Hour selector should be defaulted to 2 hours ago
            this.CboPickupHH.SelectedIndex = CboPickupHH.FindString(DateTime.Now.AddHours(-2).Hour.ToString("D2"));
            this.CboDeliveryHH.SelectedIndex = CboDeliveryHH.FindString(DateTime.Now.AddHours(-2).Hour.ToString("D2"));

            BL.User.FillUserComboboxForWM(this.cboWeightmaster, true, Enums.SelectAllEnum.Select);
            this.cboWeightmaster.SelectedValue = TenderCareInformationSystemForm.UserID;

        }

        private bool ValidateData()
        {
            try
            {
                bool validFlag = true;

                if (validFlag)
                {
                    if (VC.ToInt32(this.CboPickupHH.SelectedIndex) < 0)
                    {
                        Common.ShowMessage("Please select Pick-up HH");
                        this.CboPickupHH.Select();
                        validFlag = false;
                    }
                }
                if (validFlag)
                {
                    if (VC.ToInt32(this.CboPickupMM.SelectedIndex) < 0)
                    {
                        Common.ShowMessage("Please select Pick-up MM");
                        this.CboPickupMM.Select();
                        validFlag = false;
                    }
                }
                if (validFlag)
                {
                    if (VC.ToInt32(this.CboDeliveryHH.SelectedIndex) < 0)
                    {
                        Common.ShowMessage("Please select Delivery HH");
                        this.CboDeliveryHH.Select();
                        validFlag = false;
                    }
                }
                if (validFlag)
                {
                    if (VC.ToInt32(this.CboDeliveryMM.SelectedIndex) < 0)
                    {
                        Common.ShowMessage("Please select Delivery MM");
                        this.CboDeliveryMM.Select();
                        validFlag = false;
                    }
                }
                if (validFlag)
                {
                    if (VC.ToInt32(this.cboFromCustomer.SelectedValue) <= 0)
                    {
                        Common.ShowMessage("Please select From customer");
                        this.cboFromCustomer.Select();
                        validFlag = false;
                    }
                }
                if (validFlag)
                {
                    if (VC.ToInt32(this.cboToCustomer.SelectedValue) <= 0)
                    {
                        Common.ShowMessage("Please select To customer");
                        this.cboToCustomer.Select();
                        validFlag = false;
                    }
                }

                if (validFlag)
                {
                    if (VC.ToInt32(this.cboDriver.SelectedValue) <= 0)
                    {
                        Common.ShowMessage("Please select Driver");
                        this.cboDriver.Select();
                        validFlag = false;
                    }
                }
                if (validFlag)
                {
                    if (VC.ToInt32(this.cboWeightmaster.SelectedValue) <= 0)
                    {
                        Common.ShowMessage("Please select Weightmaster");
                        this.cboWeightmaster.Select();
                        validFlag = false;
                    }
                }
                if (validFlag)
                {
                    if (VC.ToInt32(this.cboTruckNumber.SelectedIndex) <= 0)
                    {
                        Common.ShowMessage("Please select Truck Number");
                        this.cboTruckNumber.Select();
                        validFlag = false;
                    }
                }

                if (!validFlag)
                {
                    this.warningLabel.Text = "*Please fill all mandatory fields before selecting cart ID#'s";
                    this.warningLabel.Visible = true;
                }

                return validFlag;



            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        private void OpenReportViewerForDirectReceipt(DataTable dtIncomingsoil, string DirectTransferNumber, ReportNameEnum reportName)
        {
            if ((dtIncomingsoil.Rows.Count > 0) || (dtIncomingsoil != null))
            {


                DataTable dtPickupReportData = dtIncomingsoil;
                DataView dvDivsNotIn = dtPickupReportData.DefaultView;
                DataTable dtDivsNotIn = dvDivsNotIn.ToTable();

                DataView dvRoomFilter = dtDivsNotIn.DefaultView;
                dvRoomFilter.RowFilter = "CustomerDivisionID = 1";
                DataTable dtRooms = dvRoomFilter.ToTable();

                DataView dvFAndBFilter = dtDivsNotIn.DefaultView;
                dvFAndBFilter.RowFilter = "CustomerDivisionID = 2";
                DataTable dtFAndB = dvFAndBFilter.ToTable();

                DataView dvSpaFilter = dtDivsNotIn.DefaultView;
                dvSpaFilter.RowFilter = "CustomerDivisionID = 3";
                DataTable dtSpa = dvSpaFilter.ToTable();

                if (dtRooms.Rows.Count > 0)
                {
                    ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                    // Add datatables in dataset
                    DataSet dsPickupReport = new DataSet();
                    dsPickupReport.Tables.Add(dtRooms);

                    DataView view = new DataView(dtRooms);
                    DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                    int divisionCount = distinctValues.Rows.Count;

                    int loadedCount = 0;

                    int preserverdCartID = 0;

                    foreach (DataRow dtRow in dtRooms.Rows)
                    {
                        if (preserverdCartID != Convert.ToInt32(dtRow["HumanReadableCartID"]))
                        {
                            if (dtRow["CustomerDivisionID"].ToString() == "1")
                            {
                                loadedCount = loadedCount + 1;
                            }
                        }
                        preserverdCartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);
                    }

                    objReportViewerForm.DsReportData = dsPickupReport;
                    objReportViewerForm.ReportName = reportName;
                    objReportViewerForm.DirectTransferNumber = DirectTransferNumber;
                    objReportViewerForm.DivisionID = 1;
                    objReportViewerForm.WeighmasterID = VC.ToInt32(this.cboWeightmaster.SelectedValue);
                    objReportViewerForm.DriverID = VC.ToInt32(this.cboDriver.SelectedValue);
                    if (reportName == ReportNameEnum.DirectTransferDM)
                    {
                        objReportViewerForm.CustomerID = this.toCustomerId;

                        objReportViewerForm.Text = this.cboToCustomer.Text + " " + DirectTransferNumber;
                        objReportViewerForm.PickUpTime = this.DeliveryTimeHH + ":" + this.DeliveryTimeMM;
                        objReportViewerForm.CustomerName = this.cboToCustomer.Text;
                        objReportViewerForm.PickUpDate = Convert.ToDateTime(this.deliverydate);
                        objReportViewerForm.PickUpDateTime = Convert.ToDateTime(this.deliverydate);

                    }
                    else
                    {
                        objReportViewerForm.CustomerID = this.fromCustomerId;
                        objReportViewerForm.Text = this.cboFromCustomer.Text + " " + DirectTransferNumber;
                        objReportViewerForm.PickUpTime = this.PickUpTimeHH + ":" + this.PickUpTimeMM;
                        objReportViewerForm.CustomerName = this.cboFromCustomer.Text;
                        objReportViewerForm.PickUpDate = Convert.ToDateTime(this.pickupDate);
                        objReportViewerForm.PickUpDateTime = Convert.ToDateTime(this.pickupDate);

                    }
                    objReportViewerForm.LoadedCarts = loadedCount;
                    objReportViewerForm.ReportParameters = this.GetReportParameters(loadedCount, DirectTransferNumber);
                    //Commented by Ravi K on 17th Jun 2013 as per the discussion with Richard
                    objReportViewerForm.Show();
                    //objReportViewerForm.Hide();
                    objReportViewerForm.createPDFandSendEmail();
                    //objReportViewerForm.Close();

                }

            }
        }

        private List<ReportParameter> GetReportParameters(int loadedCount, string DirectTransferNumber)
        {
            // Set report parameters
            this.objPickupReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();

            this.objPickupReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "IncomingSoilNumber", VC.ToString(DirectTransferNumber)));

            objPickupReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "LoadedCount", loadedCount.ToString()));
            // Return report parametes list
            return this.objPickupReportParameterList;
        }

       
        private DataTable GetDirectTransferReceiptData(string DirectTransferNumber, ReportNameEnum reportName)
        {

            DataTable dt = new DataTable();


            if (reportName == ReportNameEnum.DirectTransferDM)
            {
                dt = BL.CartLocation.GetDirectTransferReceiptData(DirectTransferNumber);
            }
            else
            {
                dt = BL.CartLocation.GetDirectTransferReceiptDataForPU(DirectTransferNumber);
            }

            dt.Columns.Add("DateTimeProcessed", typeof(string));
            dt.Columns.Add("ProcessedDate", typeof(string));
            dt.Columns.Add("PickupDateTime", typeof(string));
            dt.Columns.Add("ProcessedTime", typeof(string));
            dt.Columns.Add("PickupDate", typeof(string));
            dt.Columns.Add("PickupTime", typeof(string));
            dt.Columns.Add("GrossWeight", typeof(string));
            dt.Columns.Add("NetWeight", typeof(string));
            dt.Columns.Add("WeighmasterID", typeof(string));
            dt.Columns.Add("WeighmasterName", typeof(string));
            dt.Columns.Add("DriverID", typeof(string));
            dt.Columns.Add("DriverName", typeof(string));
            dt.Columns.Add("CustomerDivisionID", typeof(string));
            dt.Columns.Add("Division", typeof(string));
            dt.Columns.Add("CartsLeftBehind", typeof(string));
            dt.Columns.Add("RoomC", typeof(string));
            dt.Columns.Add("FAndBC", typeof(string));
            dt.Columns.Add("SpaC", typeof(string));
            dt.Columns.Add("LinenTypeID", typeof(string));
            dt.Columns.Add("CartCount", typeof(string));
            dt.Columns.Add("Regular", typeof(string));
            dt.Columns.Add("New", typeof(string));
            dt.Columns.Add("Inventory", typeof(string));
            dt.Columns.Add("Discards", typeof(string));
            dt.Columns.Add("SRTNumber", typeof(string));


            foreach (DataRow dr in dt.Rows)
            {
                dr["DateTimeProcessed"] = this.TransferDate;
                dr["ProcessedDate"] = this.TransferDate;
                dr["PickupDateTime"] = "";
                dr["ProcessedTime"] = "";
                dr["PickupDate"] = this.TransferDate;
                dr["PickupTime"] = "";
                dr["GrossWeight"] = "0";
                dr["NetWeight"] = "0";
                dr["WeighmasterID"] = this.WeighmasterID;
                dr["WeighmasterName"] = this.cboWeightmaster.Text;
                dr["DriverID"] = this.driverId;
                dr["DriverName"] = this.cboDriver.Text;
                dr["CustomerDivisionID"] = "1";
                dr["Division"] = "Rooms";
                dr["CartsLeftBehind"] = "0";
                dr["RoomC"] = "0";
                dr["FAndBC"] = "0";
                dr["SpaC"] = "0";
                dr["LinenTypeID"] = "0";
                dr["CartCount"] = "0";
                dr["Regular"] = "0";
                dr["New"] = "0";
                dr["Inventory"] = "0";
                dr["Discards"] = "0";
                dr["SRTNumber"] = "SRT000000";

            }

            return dt;

        }

        internal static string getColorVisual(string color)
        {
            DataTable dt = new DataTable();
            string colorvisual = string.Empty;

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CartColorSelectSingleByName", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Color", SqlDbType.VarChar).Value = color;
                //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                colorvisual = dt.Rows[0]["ColorVisual"].ToString();
            }
            else
            {
                colorvisual = "255,255,255";
            }


            return colorvisual;
        }

        private void PrintPUReceipt(string DirectTransferNumber)
        {

            DataTable dtIncomingSoil = GetDirectTransferReceiptData(DirectTransferNumber, ReportNameEnum.DirectTransferPU);
            dtIncomingSoil.Columns.Add("TruckNumber");
            //string colorvisual = string.Empty;
            foreach (DataRow dtRow in dtIncomingSoil.Rows)
            {
                dtRow["PickupDate"] = this.pickupDate;
                dtRow["PickupTime"] = this.PickUpTimeHH + ":" + this.PickUpTimeMM;
                dtRow["TruckNumber"] = this.cboTruckNumber.Text;
                string color = dtRow["color"].ToString();
                if (color == "")
                {
                    dtRow["Color"] = "White";
                    dtRow["MachineReadableCartId"] = "#FFFFFF";
                }
                else
                {
                    var colorvisual = getColorVisual(color);
                    var colorValues = colorvisual.Split(',');
                    Color myColor = Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
                    string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                    dtRow["MachineReadableCartId"] = "#" + hex;
                }

                //string truckNumber = "";
                //dtRow["TruckNumber"] = truckNumber;
            }

            if ((dtIncomingSoil != null) && (dtIncomingSoil.Rows.Count > 0))
            {
                //Below Code Written By Ravi K to split and display the Driver name and WeighMaster Name in short Form
                //as requested by Richard on 11th Mar 2013
                string DriverName = string.Empty;
                string WeighMasterName = string.Empty;

                //int incomingSoilRowCount = 0;

                DataSet dsIncomingSoil = new System.Data.DataSet();
                dsIncomingSoil.Tables.Add(dtIncomingSoil);

                this.OpenReportViewerForDirectReceipt(dtIncomingSoil, DirectTransferNumber, ReportNameEnum.DirectTransferPU);
            }
            else
            {
            }
        }

        #endregion

        #region optimised functions

        //private DataTable GetDirectTransferReceiptData(string directTransferNumber, ReportNameEnum reportType)
        //{
        //    var dt = reportType == ReportNameEnum.DirectTransferDM
        //        ? BL.CartLocation.GetDirectTransferReceiptData(directTransferNumber)
        //        : BL.CartLocation.GetDirectTransferReceiptDataForPU(directTransferNumber);

        //    // Add only necessary columns
        //    dt.Columns.AddRange(new[]
        //    {
        //        "DateTimeProcessed", "ProcessedDate", "PickupDateTime", "ProcessedTime", "PickupDate", "PickupTime",
        //        "GrossWeight", "NetWeight", "WeighmasterID", "WeighmasterName", "DriverID", "DriverName",
        //        "CustomerDivisionID", "Division", "CartsLeftBehind", "RoomC", "FAndBC", "SpaC", "LinenTypeID",
        //        "CartCount", "Regular", "New", "Inventory", "Discards", "SRTNumber"
        //    }.Select(colName => new DataColumn(colName, typeof(string))).ToArray());

        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        dr["DateTimeProcessed"] = TransferDate;
        //        dr["ProcessedDate"] = TransferDate;
        //        dr["PickupDate"] = TransferDate;
        //        dr["WeighmasterID"] = WeighmasterID;
        //        dr["WeighmasterName"] = cboWeightmaster.Text;
        //        dr["DriverID"] = driverId;
        //        dr["DriverName"] = cboDriver.Text;
        //        dr["CustomerDivisionID"] = "1";
        //        dr["Division"] = "Rooms";
        //        dr["CartsLeftBehind"] = "0";
        //        dr["RoomC"] = "0";
        //        dr["FAndBC"] = "0";
        //        dr["SpaC"] = "0";
        //        dr["LinenTypeID"] = "0";
        //        dr["CartCount"] = "0";
        //        dr["Regular"] = "0";
        //        dr["New"] = "0";
        //        dr["Inventory"] = "0";
        //        dr["Discards"] = "0";
        //        dr["SRTNumber"] = "SRT000000";
        //    }

        //    return dt;
        //}
        #endregion


    }
}
