using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// OutgoingCleanDisplayForm.cs - File name : This class file is the code behind file 
    /// for OutgoingCleanForm, which is used to display the details of Outgoing Clean for
    /// selected cart id
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 13-Apr-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class OutgoingCleanDisplayForm : Form
    {
        #region Variables

        private int customerID;
        private int cartID;
        private int divisionID;
        private string caption = string.Empty;
        private bool callingFlag;
        private string outgoingCleanNumber = string.Empty;
        private int weighMasterID = 0;
        private int discardTypeID = 0;
        #endregion Variables

        #region Constructors

        public OutgoingCleanDisplayForm()
        {
            InitializeComponent();
        }

        public OutgoingCleanDisplayForm(int custID, int crtID, string outCleanNumber, int divID, string cap, bool flag, int wmID)
        {
            InitializeComponent();
            this.customerID = custID;
            this.cartID = crtID;
            this.divisionID = divID;
            this.caption = cap;
            this.callingFlag = flag;
            this.outgoingCleanNumber = outCleanNumber;
            this.weighMasterID = wmID;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 13-Apr-2011
        /// Modified By : Ravi K        Date : 10th Jan 2013
        /// Remarks     : Commented the PrintonSeparatePage as per the 
        ///               Removed field in the related SQL Objects
        /// Modified By : Ravi K        Date : 10th Jan 2014
        /// Mod Reason  : Added Discard Type Columns Display settings
        /// </summary>
        private void Setgrid()
        {
            this.dgvOCItemList.Columns["NetWeight"].ValueType = typeof(System.Int32);
            this.dgvOCItemList.Columns["NetWeight"].DefaultCellStyle.Format = "#,#";

            this.dgvOCItemList.Columns["GrossWeight"].Visible = false;
            this.dgvOCItemList.Columns["IsDeleted"].Visible = false;
            this.dgvOCItemList.Columns["TareWeight"].Visible = false;
            this.dgvOCItemList.Columns["Color"].Visible = false;
            this.dgvOCItemList.Columns["Division"].Visible = false;
            this.dgvOCItemList.Columns["SubtotalID"].Visible = false;
            this.dgvOCItemList.Columns["SubtotalAmount"].Visible = false;
            this.dgvOCItemList.Columns["DeliverToName"].Visible = false;
            this.dgvOCItemList.Columns["BillingMethod"].Visible = false;
            this.dgvOCItemList.Columns["CostPerPoundInDollar"].Visible = false;
            this.dgvOCItemList.Columns["CustomerID"].Visible = false;
            this.dgvOCItemList.Columns["ID"].Visible = false;
            this.dgvOCItemList.Columns["LinenTypeID"].Visible = false;
            this.dgvOCItemList.Columns["OutgoingCleanNumber"].Visible = false;
            this.dgvOCItemList.Columns["HumanReadableCartID"].Visible = false;
            this.dgvOCItemList.Columns["MachineReadableCartID"].Visible = false;
            this.dgvOCItemList.Columns["LinenItemID"].Visible = false;
            this.dgvOCItemList.Columns["Abbreviation"].Visible = false;
            this.dgvOCItemList.Columns["CustomerDivisionID"].Visible = false;
            this.dgvOCItemList.Columns["IsTinyWt"].Visible = false;
            this.dgvOCItemList.Columns["SuppressAllWtInfoOnDMReprort"].Visible = false;
            this.dgvOCItemList.Columns["IsSingleItem"].Visible = false;
            this.dgvOCItemList.Columns["AvgCleanPcWeight"].Visible = false;
            this.dgvOCItemList.Columns["EntityState"].Visible = false;
            this.dgvOCItemList.Columns["EntityKey"].Visible = false;
            this.dgvOCItemList.Columns["PercentageCalculation"].Visible = false;
            this.dgvOCItemList.Columns["PhysicalCountEntryMode"].Visible = false;
            this.dgvOCItemList.Columns.Add(new DataGridViewImageColumn()
            {
                Image = Properties.Resources.edit,
                Name = "Edit",
                HeaderText = "Edit",

            });

            this.dgvOCItemList.Columns["Name"].HeaderText = "Linen Item";
           

            //Added Yogesh Gugale 24-June-2019 if number appears in thousnads, it should be in comma separated.
            this.dgvOCItemList.Columns["Quanity"].ValueType = typeof(Int32);
            this.dgvOCItemList.Columns["Quanity"].DefaultCellStyle.Format = "#,#";
            this.dgvOCItemList.Columns["Quanity"].HeaderText = "Estimated Qty.";
            this.dgvOCItemList.Columns["Quanity"].DefaultCellStyle.Alignment =
   DataGridViewContentAlignment.MiddleRight;

            this.dgvOCItemList.Columns["NetWeight"].HeaderText = "Actual\nNet Wt.";
            this.dgvOCItemList.Columns["CalculatedWt"].HeaderText = "Calculated Net Wt.";
            this.dgvOCItemList.Columns["Percentage"].HeaderText = "Percent Difference";
            this.dgvOCItemList.Columns["PhysicalCount"].HeaderText = "Physical\nCount";

            //Added Yogesh Gugale 24-June-2019 if number appears in thousnads, it should be in comma separated.
            this.dgvOCItemList.Columns["PhysicalCount"].DefaultCellStyle.Format = "#,#";

            this.dgvOCItemList.Columns["GrossWeight"].HeaderText = "Gross Wt.";
            this.dgvOCItemList.Columns["DiscardType"].HeaderText = "Discard\nType";
            this.dgvOCItemList.Columns["DiscardDescription"].HeaderText = "Note";

            this.dgvOCItemList.Columns["Edit"].DisplayIndex = 0;
            this.dgvOCItemList.Columns["Name"].DisplayIndex = 1;
            this.dgvOCItemList.Columns["Quanity"].DisplayIndex = 3;
            //Added the below Physical Count column by Ravi K on 18th Dec 2013
            this.dgvOCItemList.Columns["PhysicalCount"].DisplayIndex = 4;
            this.dgvOCItemList.Columns["NetWeight"].DisplayIndex = 6;
            this.dgvOCItemList.Columns["CalculatedWt"].DisplayIndex = 5;
            this.dgvOCItemList.Columns["Percentage"].DisplayIndex = 8;
            this.dgvOCItemList.Columns["GrossWeight"].DisplayIndex = 7;
            this.dgvOCItemList.Columns["DiscardType"].DisplayIndex = 2;


           
            this.dgvOCItemList.Columns["NetWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["CalculatedWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["Percentage"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            //Added the below Physical Count column by Ravi K on 18th Dec 2013
            this.dgvOCItemList.Columns["PhysicalCount"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["GrossWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["DiscardType"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.dgvOCItemList.Columns["Quanity"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["NetWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["CalculatedWt"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["Percentage"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            //Added the below Physical Count column by Ravi K on 18th Dec 2013
            this.dgvOCItemList.Columns["PhysicalCount"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["GrossWeight"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvOCItemList.Columns["DiscardType"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            //Added by Ravi K on 17th Dec 2013 to Display the Headings in Italicized, Bold Fonts
            //this.dgvOCItemList.Columns["Quanity"].HeaderCell.Style.Font = 
            //    new Font("Arial Narrow", 9F, FontStyle.Bold);
            //this.dgvOCItemList.Columns["NetWeight"].HeaderCell.Style.Font =
            //  new Font("Arial Narrow", 9F, FontStyle.Bold);
            this.dgvOCItemList.Columns["Name"].Width = ((this.dgvOCItemList.Width * 22) / 100);
            this.dgvOCItemList.Columns["Quanity"].Width = ((this.dgvOCItemList.Width * 14) / 100);
            this.dgvOCItemList.Columns["NetWeight"].Width = ((this.dgvOCItemList.Width * 10) / 100);
            this.dgvOCItemList.Columns["CalculatedWt"].Width = ((this.dgvOCItemList.Width * 14) / 100);
            this.dgvOCItemList.Columns["Percentage"].Width = ((this.dgvOCItemList.Width * 14) / 100);
            //Added the below Physical Count column by Ravi K on 18th Dec 2013
            this.dgvOCItemList.Columns["PhysicalCount"].Width = ((this.dgvOCItemList.Width * 12) / 100);
            this.dgvOCItemList.Columns["GrossWeight"].Width = ((this.dgvOCItemList.Width * 10) / 100);
            this.dgvOCItemList.Columns["DiscardType"].Width = ((this.dgvOCItemList.Width * 14) / 100);

            this.dgvOCItemList.Columns["PhysicalCount"].DefaultCellStyle.ForeColor = Color.Blue;
            //Added by Ravi K on 7th Jan 2014 as per the tasks skyped by Richard
            this.dgvOCItemList.Columns["Physicalcount"].DividerWidth = 2;

            foreach (DataGridViewRow row in this.dgvOCItemList.Rows)
            {
                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["PercentageCalculation"].Value)))
                {
                    double percentageCalculation = Convert.ToDouble(row.Cells["PercentageCalculation"].Value);

                    if (percentageCalculation < 0)
                    {
                        percentageCalculation = percentageCalculation * -1;
                    }

                    if ((Convert.ToDouble(percentageCalculation) >= 0)
                        && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(2.5)))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.DarkGreen;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                    else if ((Convert.ToDouble(percentageCalculation) > Convert.ToDouble(2.5))
                        && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(5)))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.Blue;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                    else if (Convert.ToDouble(percentageCalculation) > Convert.ToDouble(5))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.DarkRed;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                }

                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["BillingMethod"].Value)))
                {
                    if (Convert.ToInt32(row.Cells["BillingMethod"].Value) == 1)
                    {
                        row.Cells["Quanity"].Style.ForeColor = Color.Blue;
                    }
                }
            }
        }

        /// <summary>
        /// Function gets the data from database for provided cart, customer and division
        /// and sets in the controls.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 13-Apr-2011
        /// Modified By : Ravi K        Date : 10th Jan 2014
        /// Remarks     : Added Switch case and an additional column to Display the
        ///               Discard Type of Wear out or Abused.
        /// </summary>
        private void OnFormLoad()
        {
            // Set caption
            this.Text = this.caption + " - " + this.Text;

            List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();

            bool flag = BL.OutgoingClean.IsOutgoingCleanManifetsed(this.outgoingCleanNumber);
            if (flag)
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectForManifested(
                this.outgoingCleanNumber);
  
            }
            else
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelect(
                        this.customerID, this.cartID, this.divisionID);

            }




            if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
            {
                if (!string.IsNullOrEmpty(VC.ToString(objOutgoingClean[0].DateTimeProcessed)))
                {
                    this.lblDateAndTimeProcessedValue.Text =
                        VC.ToString(Convert.ToDateTime(objOutgoingClean[0].DateTimeProcessed).ToString("MM/dd/yyyy HH:mm"));
                }

                if (!string.IsNullOrEmpty(VC.ToString(VC.ToInt32(objOutgoingClean[0].UserID))))
                {
                    if (this.weighMasterID == 0)
                    {
                        this.lblUsernameValue.Text = BL.User.GetUsername(VC.ToInt32(objOutgoingClean[0].UserID));
                    }
                    else
                    {
                        this.lblUsernameValue.Text = BL.User.GetUsername(this.weighMasterID);
                    }
                }

                if (!string.IsNullOrEmpty(VC.ToString(objOutgoingClean[0].LinenTypeID)))
                {
                    switch (Convert.ToInt32(objOutgoingClean[0].LinenTypeID))
                    {
                        case 1:
                            this.lblTypeValue.Text = string.Empty;
                            break;

                        case 2:
                            this.lblTypeValue.Text =
                                Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                            break;

                        case 3:
                            this.lblTypeValue.Text =
                                Convert.ToString(Enums.LinenTypeEnum.Inventory);
                            break;
                        case 4:
                            this.lblTypeValue.Text =
                               Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.SoilCounts));
                            break;
                        case 5:
                            this.lblTypeValue.Text =
                                Convert.ToString(Enums.LinenTypeEnum.Hypoallergenic);
                            break;
                        //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
                        //confirmation to avoid Discards in the LinenType List.
                        //case 4:
                        //    this.lblTypeValue.Text =
                        //        Convert.ToString(Enums.LinenTypeEnum.Discards);
                        //    break;

                        default:
                            this.lblTypeValue.Text =
                                string.Empty;
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(VC.ToString(objOutgoingClean[0].CustomerID)))
                {
                    this.lblCustomerValue.Text =
                        BL.Customer.GetCustomerName(VC.ToInt32(objOutgoingClean[0].CustomerID));
                }

                if (!string.IsNullOrEmpty(VC.ToString(objOutgoingClean[0].CustomerDivisionID)))
                {
                    this.lblDivisionValue.Text = VC.ToString(
                        BL.CustomerDivision.GetCustomerDivision(
                        VC.ToInt32(objOutgoingClean[0].CustomerDivisionID))).Replace("&", "&&");
                }

                if (!string.IsNullOrEmpty(VC.ToString(objOutgoingClean[0].HumanReadableCartID)))
                {
                    this.lblCartIDValue.Text = VC.ToString(VC.ToInt32(objOutgoingClean[0].HumanReadableCartID));

                    string colorRGB = BL.Cart.GetRGBCartColor(VC.ToInt32(objOutgoingClean[0].HumanReadableCartID));

                    if (!string.IsNullOrEmpty(colorRGB))
                    {
                        this.lblCartColorValue.BackColor = System.Drawing.ColorTranslator.FromHtml(
                              Classes.Common.ToHexColor(colorRGB));

                        System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                          Classes.Common.ToHexColor(colorRGB)));

                        Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);
                        this.lblCartColorValue.ForeColor = clrContras;
                    }
                }

                if (!string.IsNullOrEmpty(VC.ToString(objOutgoingClean[0].CartColor)))
                {
                    this.lblCartColorValue.Text = objOutgoingClean[0].CartColor;
                }

                if (VC.ToInt32(objOutgoingClean[0].GrossWeight) != 0)
                {
                    this.lblGrossWtValue.Text = string.Format("{0:0,0}", VC.ToInt32(objOutgoingClean[0].GrossWeight));
                }
                else
                {
                    this.lblGrossWtValue.Text = string.Empty;
                }

                if (VC.ToInt32(objOutgoingClean[0].TareWeight) != 0)
                {
                    this.lblTareWtValue.Text = string.Format("{0:0,0}", VC.ToInt32(objOutgoingClean[0].TareWeight));
                }
                else
                {
                    this.lblTareWtValue.Text = string.Empty;
                }

                if (VC.ToInt32(objOutgoingClean[0].NetWeight) != 0)
                {
                    this.lblNetWtNumber.Text = string.Format("{0:0,0}", VC.ToInt32(objOutgoingClean[0].NetWeight));
                }
                else
                {
                    this.lblNetWtNumber.Text = string.Empty;
                }


                this.lblHangerBarcode.Text = BL.Manifest.GetHangerBarFromOutgoingCleanNumber(this.outgoingCleanNumber);

                // Fill grid
                List<Entities.OutgoingCleanLinenItemsWithName> objOutgoingCleanLinenItem =
                    new List<Entities.OutgoingCleanLinenItemsWithName>();
                objOutgoingCleanLinenItem = BL.OutgoingClean.OutgoingCleanLinenItemsWithNameSelect(
                    VC.ToString(objOutgoingClean[0].OutgoingCleanNumber));

                DataTable dtOutgoingCleanlinenItems =
                    Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

                dtOutgoingCleanlinenItems.Columns.Add("CalculatedWt");
                dtOutgoingCleanlinenItems.Columns.Add("Percentage");
                dtOutgoingCleanlinenItems.Columns.Add("PercentageCalculation");
                dtOutgoingCleanlinenItems.Columns.Add("DiscardType");


                //Added by Umesh on 15/09/2023
                dtOutgoingCleanlinenItems.Columns.Add("DiscardDescription");

                if ((dtOutgoingCleanlinenItems != null) && (dtOutgoingCleanlinenItems.Rows.Count > 0))
                {
                    
                    decimal calculatedWt = 0;

                    foreach (DataRow dRow in dtOutgoingCleanlinenItems.Rows)
                    {

                        string discardItemDescription = Convert.ToString(BL.OutgoingClean.GetDiscardItemDescription(Convert.ToString(dRow["Id"])));

                        if (discardItemDescription.Length > 32)
                        {
                            discardItemDescription = discardItemDescription.Substring(0, 32);
                        }

                        dRow["DiscardDescription"] = discardItemDescription;


                        if ((!string.IsNullOrEmpty(Convert.ToString(dRow["Quanity"])))
                                && (!string.IsNullOrEmpty(Convert.ToString(dRow["AvgCleanPcWeight"]))))
                        {
                            string qty = string.Empty;

                            if (Convert.ToInt32(dRow["BillingMethod"]) == 0 && (Convert.ToDecimal(dRow["PhysicalCount"]) == 0))
                            {
                                //Added in above if condition by Yogesh 6-June-2019 YDiscard && (Convert.ToDecimal(dRow["PhysicalCount"]) == 0)
                                
                                    if ((!string.IsNullOrEmpty(Convert.ToString(dRow["NetWeight"])))
                                        && (Convert.ToDecimal(dRow["NetWeight"]) != 0))
                                    {
                                        if (Convert.ToDecimal(dRow["AvgCleanPcWeight"]) != 0)
                                        {
                                            //Implemented Conversion for qty by Ravi K to display "-" in the place of 0 for Qty.
                                            //on 30th Dec 2013.
                                            //Added by Umesh for testing
                                            //MessageBox.Show("Testing...");
                                            qty = Convert.ToString(Convert.ToInt32(Convert.ToDecimal(dRow["NetWeight"]) /
                                                Convert.ToDecimal(dRow["AvgCleanPcWeight"])));
                                            //MessageBox.Show("Testing...1");
                                        }
                                    }
                                
                            }
                            else
                            {
                                //Written the below if condition by Ravi K on 26th Dec 2013
                                //to avoid Displaying Quantity Column When Physical Count 
                                //ecists.
                                if (Convert.ToDecimal(dRow["PhysicalCount"]) == 0)
                                {
                                    qty = Convert.ToString(dRow["Quanity"]);
                                }
                                else
                                {
                                    qty = "-";
                                }
                            }

                            //MessageBox.Show("Testing...11");

                            decimal grossWeight = 0;
                            decimal netWt = 0;
                            grossWeight = Convert.ToDecimal(dRow["GrossWeight"]);
                            dRow["Quanity"] = qty; // string.Format("{0:#,###,###.##}", qty);
                            dRow["GrossWeight"] = grossWeight; // string.Format("{0:##,###,###.##}", grossWeight);
                            decimal avgClPcWt = Convert.ToDecimal(dRow["AvgCleanPcWeight"]);
                            if(!string.IsNullOrEmpty(dRow["NetWeight"].ToString())){
                                 netWt = Convert.ToDecimal(dRow["NetWeight"]);
                            }
                            else
                            {
                                netWt = 0;
                            }

                            if (netWt == 0)
                            {
                                if (qty == "-")
                                {

                                }
                                else
                                {
                                    calculatedWt = calculatedWt +
                                    (Convert.ToInt32(qty) * avgClPcWt);
                                }
                                
                            }

                            //Added below if condition by Ravi K on Dec 2013 to avoid calculation and display Estimated Qty as "-"
                            //when the Qty is zero.
                            if (qty != "-" && qty != "")
                            {

                                if (Convert.ToInt32(qty) > 0)
                                {
                                    //written by Ravi K on 27th Dec 2013 to avoid the calculation
                                    //for the calculated net wt value when the item is billed by wt.
                                    decimal percentage = 0;

                                    if ((Convert.ToInt32(dRow["BillingMethod"]) != 0))
                                    {
                                        dRow["CalculatedWt"] = Math.Round((Convert.ToInt32(qty) * avgClPcWt), 1);
                                        //Written by Ravi K on 27th Dec 2013 to avoid percentage calculation for 
                                        //items billed by wt.
                                        if (netWt > 0)
                                        {
                                            percentage = Math.Round((((Convert.ToInt32(qty) * avgClPcWt) / netWt) - 1) * 100, 1);
                                        }
                                        else
                                        {
                                            percentage = Math.Round((Convert.ToDecimal(0) * 100), 1);
                                        }
                                    }
                                    else
                                    {
                                        dRow["CalculatedWt"] = "-";
                                        percentage = 0;
                                    }

                                    //Commented by Ravi K on 27th De c as the calculation must be avoided 
                                    //for items billed by wt.
                                    //if (netWt > 0)
                                    //{
                                    //    percentage = Math.Round((((qty * avgClPcWt) / netWt) - 1) * 100, 1);
                                    //}
                                    //else
                                    //{
                                    //    percentage = Math.Round((Convert.ToDecimal(0) * 100), 1);
                                    //}
                                    //written by Ravi K on 3rd Jan 2014 to avoid the display of percentage Diff.
                                    //when Percentage is zero.
                                    if (percentage == 0)
                                    {
                                        dRow["Percentage"] = string.Empty;
                                    }
                                    else if (percentage < 0)
                                    {
                                        dRow["Percentage"] = Convert.ToString(percentage) + "%";
                                        dRow["PercentageCalculation"] = Convert.ToString(percentage);
                                    }
                                    else
                                    {
                                        if (netWt > 0)
                                        {
                                            dRow["Percentage"] = "+" + Convert.ToString(percentage) + "%";
                                            dRow["PercentageCalculation"] = Convert.ToString(percentage);

                                            if (!Convert.ToString(dRow["Percentage"]).Contains('.'))
                                            {
                                                dRow["Percentage"] = "+0." + Convert.ToString(percentage) + "%";
                                            }
                                        }
                                    }
                                }
                            }
                            //written by Ravi K on 24th Dec 2013 to calculate th values for Calculated Net weight
                            //and %diff values in cart details.
                            //start 24th Dec 2013
                            else if (!String.IsNullOrEmpty(VC.ToString(dRow["PhysicalCount"])))
                            {
                                dRow["CalculatedWt"] = Math.Round((Convert.ToDecimal(dRow["PhysicalCount"]) * avgClPcWt), 1);
                                decimal percentage = 0;

                                if (netWt > 0 && avgClPcWt > 0)
                                {
                                    percentage = Math.Round(((netWt / (Convert.ToDecimal(dRow["PhysicalCount"]) * avgClPcWt)) - 1) * 100, 1);
                                }
                                else
                                {
                                    percentage = Math.Round((Convert.ToDecimal(0) * 100), 1);
                                }

                                //written by Ravi K on 3rd Jan 2014 to avoid the display of percentage Diff.
                                //when Percentage is zero.
                                if (percentage == 0)
                                {
                                    dRow["Percentage"] = string.Empty;
                                }
                                else if (percentage < 0)
                                {
                                    dRow["Percentage"] = Convert.ToString(percentage) + "%";
                                    dRow["PercentageCalculation"] = Convert.ToString(percentage);
                                }
                                else
                                {
                                    if (netWt > 0)
                                    {
                                        dRow["Percentage"] = "+" + Convert.ToString(percentage) + "%";
                                        dRow["PercentageCalculation"] = Convert.ToString(percentage);

                                        if (!Convert.ToString(dRow["Percentage"]).Contains('.'))
                                        {
                                            dRow["Percentage"] = "+" + Convert.ToString(percentage) + "%";
                                        }
                                    }
                                }
                            }
                            //End 24th Dec 2013                            
                        }
                        else
                        {
                            //decimal netWt = Convert.ToDecimal(dRow["NetWeight"]);
                            decimal netWt = dRow["NetWeight"] != DBNull.Value ? Convert.ToDecimal(dRow["NetWeight"]) : 0.0m;
                            //Added by Ravi K on 29th Aug 2013 as there was attempt to divide by zero Exception 
                            //when the cart is drilled down for cart details. Add an if condition for calculating
                            //the percentage only if the netwt is greater than zero.
                            decimal percentage = 0.00M;
                            //Added by Ravi K on 12th Dec 2013 to avoid the attempt to Divideby Zero Error
                            if ((netWt > 0) && (calculatedWt != 0))
                            {
                                //changed the calculation from calculated wt /netwt to netwt/calculated wt. 
                                //as per the skype convo. on 15th Nov 2013 with Richard.
                                percentage = Math.Round(((netWt / calculatedWt) - 1) * 100, 1);

                                //percentage = Math.Round(((calculatedWt / netWt) - 1) * 100, 1);
                            }

                            dRow["CalculatedWt"] = Math.Round(calculatedWt, 0);

                            //written by Ravi K on 3rd Jan 2014 to avoid the display of percentage Diff.
                            //when Percentage is zero.
                            if (percentage == 0)
                            {
                                dRow["Percentage"] = string.Empty;
                            }
                            else if (percentage < 0)
                            {
                                dRow["Percentage"] = Convert.ToString(percentage) + "%";
                                dRow["PercentageCalculation"] = Convert.ToString(percentage);
                            }
                            else
                            {
                                dRow["Percentage"] = "+" + Convert.ToString(percentage) + "%";
                                dRow["PercentageCalculation"] = Convert.ToString(percentage);
                            }

                            if (Convert.ToString(dRow["Name"]) == "      Combined Net Wt.")
                            {
                                dRow["Quanity"] = string.Empty;
                            }
                            else
                            {
                                //int qty = VC.ToInt32(dRow["Quanity"]);
                                int qty = dRow["Quanity"] != DBNull.Value ? Convert.ToInt32(dRow["Quanity"]) : 0;

                                dRow["Quanity"] = qty; //string.Format("{0:#,###,###.##}", qty); 
                            }
                            
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["NetWeight"])))
                        {
                            decimal netWt = Convert.ToDecimal(dRow["NetWeight"]);

                            if (netWt > 0)
                            {
                                dRow["NetWeight"] = Math.Round(netWt, 0);
                            }
                            else
                            {
                                dRow["NetWeight"] = string.Empty;
                            }
                        }

                        //Included by Ravi K on 10th Jan 2014 to display the Discard Type.
                        if (!string.IsNullOrEmpty(VC.ToString(dRow["PhysicalCountEntryMode"])))
                        {
                            this.discardTypeID = VC.ToInt32(dRow["PhysicalCountEntryMode"]);
                        }

                        switch (this.discardTypeID)
                        {
                            case 1:
                                dRow["DiscardType"] = Enums.DiscardsEnum.WearOut;
                                //dRow["Name"] = BL.Common.GetLinenItemNameFromDiscardType(this.discardTypeID);
                                break;

                            case 2:
                                dRow["DiscardType"] = Enums.DiscardsEnum.Abused;
                                //dRow["Name"] = BL.Common.GetLinenItemNameFromDiscardType(this.discardTypeID);
                                break;

                            case 3:
                                dRow["DiscardType"] = "-";
                                break;

                            case 4:
                                dRow["DiscardType"] = Enums.DiscardsEnum.LaundryDamage;
                                break;

                            case 5:
                                dRow["DiscardType"] = Enums.DiscardsEnum.HotelDamage;
                                break;

                            case 6:
                                dRow["DiscardType"] = Enums.DiscardsEnum.GuestProperty;
                                dRow["Name"] = BL.Common.GetLinenItemNameFromDiscardType(this.discardTypeID);
                                break;

                            case 7:
                                dRow["DiscardType"] = Enums.DiscardsEnum.HotelProperty;
                                dRow["Name"] = BL.Common.GetLinenItemNameFromDiscardType(this.discardTypeID);
                                break;

                            case 8:
                                dRow["DiscardType"] = Enums.DiscardsEnum.Trash;
                                dRow["Name"] = BL.Common.GetLinenItemNameFromDiscardType(this.discardTypeID);
                                break;

                            case 9:
                                dRow["DiscardType"] = Enums.DiscardsEnum.Discard;
                                dRow["Name"] = BL.Common.GetLinenItemNameFromDiscardType(this.discardTypeID);
                                break;

                            default:
                                break;
                        }

                    }

                    this.lblEmptyCart.Visible = false;

                    //MessageBox.Show("Testing...3");
                    foreach (DataRow dtRow in dtOutgoingCleanlinenItems.Rows)
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(dtRow["BillingMethod"])))
                        {
                            //Assigned 0 to Billing Method as the billing method is null leading to
                            //DBNull exception while assigning the datatable as data source to the Grid
                            //by Ravi K on 29th Aug 2013.
                            dtRow["BillingMethod"] = "0";
                            dtRow["CalculatedWt"] = "0";//string.Empty;
                            dtRow["Percentage"] = "0";// string.Empty;
                        }
                        //if (!dtRow["Quanity"].ToString().Contains(',') && !dtRow["Quanity"].ToString().Contains('-'))
                        //dtRow["Quanity"] = string.Format("{0:0,0}", VC.ToInt32(dtRow["Quanity"]));

                        //if (!dtRow["PhysicalCount"].ToString().Contains(',') && !dtRow["PhysicalCount"].ToString().Contains('-'))
                        //dtRow["PhysicalCount"] = string.Format("{0:0,0}", VC.ToInt32(dtRow["PhysicalCount"]));
                    }




                    this.dgvOCItemList.DataSource = dtOutgoingCleanlinenItems;

                    this.Setgrid();
                }
                else
                {
                    this.lblEmptyCart.Visible = true;
                    this.dgvOCItemList.DataSource = null;
                }
            }
        }

        /// <summary>
        /// Function makes label visible/invisible as per requirement.
        /// Created By  : Suvarna S.    Date : 03-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void LabelsVisible(bool visibleFalg)
        {
            this.lblAvgCleanPCWt.Visible = visibleFalg;
            this.lblAvgCleanPCWtValue.Visible = visibleFalg;
            this.lblBillingMethod.Visible = visibleFalg;
            this.lblBillingMethodValue.Visible = visibleFalg;
            this.lblPrice.Visible = visibleFalg;
            this.lblPriceValue.Visible = visibleFalg;
        }

        /// <summary>
        /// Function displays selected items info next to it.
        /// Created By  : Suvarna S.    Date : 03-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void DisplayCartDetails()
        {
            if (this.dgvOCItemList.SelectedRows.Count > 0)
            {
                if ((!string.IsNullOrEmpty(Convert.ToString(this.dgvOCItemList.SelectedRows[0].Cells["LinenItemID"].Value)))
                    && (VC.ToInt32(this.dgvOCItemList.SelectedRows[0].Cells["LinenItemID"].Value) != 0))
                {
                    this.LabelsVisible(true);

                    this.lblAvgCleanPCWtValue.Text =
                       VC.ToString(VC.ToDecimal(Decimal.Round(VC.ToDecimal(dgvOCItemList.SelectedRows[0].Cells["AvgCleanPcWeight"].Value), 3)));

                    int billingMethod = VC.ToInt32(
                        this.dgvOCItemList.SelectedRows[0].Cells["BillingMethod"].Value);

                    if (billingMethod == 0)
                    {
                        this.lblBillingMethodValue.Text = VC.ToString(Enums.BillingMethodEnum.Weight);
                    }
                    else
                    {
                        this.lblBillingMethodValue.Text = VC.ToString(Enums.BillingMethodEnum.Count);
                    }

                    this.lblPriceValue.Text =
                       VC.ToString(this.dgvOCItemList.SelectedRows[0].Cells["CostPerPoundInDollar"].Value);
                }
                else
                {
                    this.LabelsVisible(false);
                }
            }
        }

        #endregion Functions

        #region Events

        private void OutgoingCleanDisplayForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void OutgoingCleanDisplayForm_KeyDown(object sender, KeyEventArgs e)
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
                Common.DisplayError(ex);
            }
        }

        private void dgvOCItemList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                this.DisplayCartDetails();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dgvOCItemList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 35 && e.RowIndex > -1)
            {
                int OutgoingCleanLinenItemsID = Convert.ToInt32(dgvOCItemList.SelectedRows[0].Cells["ID"].Value);
                int LinenItemID = Convert.ToInt32(dgvOCItemList.SelectedRows[0].Cells["LinenItemID"].Value);
                string DiscartType = dgvOCItemList.SelectedRows[0].Cells["DiscardType"].Value.ToString();
                string EstimatedQuantity = dgvOCItemList.SelectedRows[0].Cells["Quanity"].Value.ToString();
                string PhysicalCount = dgvOCItemList.SelectedRows[0].Cells["PhysicalCount"].Value.ToString();
                string CalculatedNetWt = dgvOCItemList.SelectedRows[0].Cells["CalculatedWt"].Value.ToString();
                string ActualNetWt = dgvOCItemList.SelectedRows[0].Cells["NetWeight"].Value.ToString();
                var FormObj =
                new OutgoingCleanDisplayFormDetails_LinenUpdate
                    (OutgoingCleanLinenItemsID, LinenItemID, customerID, divisionID, cartID, DiscartType, EstimatedQuantity, PhysicalCount, CalculatedNetWt, ActualNetWt, caption, outgoingCleanNumber, weighMasterID, this);

                FormObj.ShowDialog();
            }
        }
        #endregion Events

    }
}