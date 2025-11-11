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
    public partial class OutgoingCleanUpdateGrossWeight : Form
    {

        private string caption = string.Empty;
        private string incomingSoilNumber = string.Empty;
        private string deliverToName = string.Empty;
        private string weighmasterName = string.Empty;
        private string driverName = string.Empty;
        private string dateTimeProcessed = string.Empty;
        private string pickupDateTime = string.Empty;
        public bool isCheck = false;
        private string ID = string.Empty;
        private string customerId = string.Empty;

        public string IncomingSoilNumber
        {
            set
            {
                this.incomingSoilNumber = value;
            }
            get
            {
                return this.incomingSoilNumber;
            }
        }

        public OutgoingCleanUpdateGrossWeight()
        {
            InitializeComponent();

        }

        public OutgoingCleanUpdateGrossWeight(string ID,string inSoilNumber, string custName, string wmName
                            , string drvrName, string dtProcessed, string dtPickedup, string customerId)
        {
            InitializeComponent();
            this.ID = ID;
            this.incomingSoilNumber = inSoilNumber;
            this.deliverToName = custName;
            this.weighmasterName = wmName;
            this.driverName = drvrName;
            this.dateTimeProcessed = dtProcessed;
            this.pickupDateTime = dtPickedup;
            this.customerId = customerId;
        }

        private DataTable dtVwIncomingSoilDetail;

        
        private void OutgoingCleanUpdateGrossWeight_Load(object sender, EventArgs e)
        {
            //this.incomingSoilNumber = "PU - 182245";
            DataTable dtIncomingSoilHeader =
                BL.IncomingSoil.vwIncomingSoilHeaderSelect(this.incomingSoilNumber);
            DataTable dtIncomingSoilDetail =
                BL.IncomingSoil.vwIncomingSoilDetailSelect(this.incomingSoilNumber);

            if ((dtIncomingSoilHeader != null) && (dtIncomingSoilHeader.Rows.Count > 0))
            {
                //this.lblIncomingSoilNumberValue.Text = this.incomingSoilNumber;
                //this.lblCustomerValue.Text = this.deliverToName;
                //this.lblWeighmasterValue.Text = this.weighmasterName;
                //this.lblDriverValue.Text = this.driverName;
                //this.lblDateTimeProcessedValue.Text = //this.dateTimeProcessed;
                //    Convert.ToDateTime(this.dateTimeProcessed).ToString("MM/dd/yyyy H:mm");
                //this.lblDateTimePickedupValue.Text = //this.pickupDateTime;
                //    Convert.ToDateTime(this.pickupDateTime).ToString("MM/dd/yyyy H:mm");

                this.AddColumnsToDataTable();

                // Fill grid
                if ((dtIncomingSoilDetail != null) && (dtIncomingSoilDetail.Rows.Count > 0))
                {
                    //this.dgvGrossWtCarts.DataSource = dtIncomingSoilDetail;                    
                    //this.Setgrid();

                    int count = dtIncomingSoilDetail.Rows.Count;

                  
                    this.dgvGrossWtCarts.Columns.Add("ID", "ID");
                    this.dgvGrossWtCarts.Columns.Add("IncomingSoilNumber", "IncomingSoilNumber");
                    this.dgvGrossWtCarts.Columns.Add("LinenTypeID", "LinenTypeID");
                    this.dgvGrossWtCarts.Columns.Add("LinenType", "Type");
                    this.dgvGrossWtCarts.Columns.Add("CustomerDivisionID", "CustomerDivisionID");
                    this.dgvGrossWtCarts.Columns.Add("Division", "Division");
                    this.dgvGrossWtCarts.Columns.Add("HumanReadableCartID", "Cart ID#");
                    this.dgvGrossWtCarts.Columns.Add("MachineReadableCartID", "MachineReadableCartID");
                    this.dgvGrossWtCarts.Columns.Add("Color", "Color");
                    this.dgvGrossWtCarts.Columns.Add("ColorVisual", "ColorVisual");
                    this.dgvGrossWtCarts.Columns.Add("GrossWeight", "Gross Wt.");
                    this.dgvGrossWtCarts.Columns.Add("TareWeight", "Tare Wt.");
                    this.dgvGrossWtCarts.Columns.Add("NetWeight", "Net Wt.");
                    this.dgvGrossWtCarts.Columns.Add("UserID", "UserID");
                    this.dgvGrossWtCarts.Columns.Add("IsSoiledIn", "IsSoiledIn");
                    this.dgvGrossWtCarts.Columns.Add("IsDeleted", "IsDeleted");
                    this.dgvGrossWtCarts.Columns.Add("IsCartManualyEntered", "IsCartManualyEntered");

                    int j = 0;

                    foreach (DataRow dtRowTemp in dtIncomingSoilDetail.Rows)
                    {
                        this.dgvGrossWtCarts.Rows.Add();

                        this.dgvGrossWtCarts.Rows[j].Cells["ID"].Value = dtRowTemp["ID"]; ;
                        this.dgvGrossWtCarts.Rows[j].Cells["IncomingSoilNumber"].Value = dtRowTemp["IncomingSoilNumber"];
                        this.dgvGrossWtCarts.Rows[j].Cells["LinenTypeID"].Value = dtRowTemp["LinenTypeID"];

                        switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
                        {
                            case 1:
                                this.dgvGrossWtCarts.Rows[j].Cells["LinenType"].Value = string.Empty;
                                break;

                            case 2:
                                this.dgvGrossWtCarts.Rows[j].Cells["LinenType"].Value =
                                    Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                                break;

                            case 3:
                                this.dgvGrossWtCarts.Rows[j].Cells["LinenType"].Value =
                                    Convert.ToString(Enums.LinenTypeEnum.Inventory);
                                break;

                            //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
                            //confirmation to avoid Discards in the LinenType List.
                            //case 4:
                            //    this.dgvGrossWtCarts.Rows[j].Cells["LinenType"].Value =
                            //        Convert.ToString(Enums.LinenTypeEnum.Discards);
                            //    break;

                            default:
                                this.dgvGrossWtCarts.Rows[j].Cells["LinenType"].Value = string.Empty;
                                break;
                        }

                        this.dgvGrossWtCarts.Rows[j].Cells["CustomerDivisionID"].Value = dtRowTemp["CustomerDivisionID"];
                        this.dgvGrossWtCarts.Rows[j].Cells["Division"].Value = dtRowTemp["Division"];
                        this.dgvGrossWtCarts.Rows[j].Cells["HumanReadableCartID"].Value = dtRowTemp["HumanReadableCartID"];
                        this.dgvGrossWtCarts.Rows[j].Cells["MachineReadableCartID"].Value = dtRowTemp["MachineReadableCartID"];
                        this.dgvGrossWtCarts.Rows[j].Cells["Color"].Value = dtRowTemp["Color"];
                        this.dgvGrossWtCarts.Rows[j].Cells["ColorVisual"].Value = dtRowTemp["ColorVisual"];

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRowTemp["GrossWeight"])))
                        {
                            this.dgvGrossWtCarts.Rows[j].Cells["GrossWeight"].Value = Convert.ToDecimal(dtRowTemp["GrossWeight"]);
                        }
                        else
                        {
                            this.dgvGrossWtCarts.Rows[j].Cells["GrossWeight"].Value = "0";
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRowTemp["TareWeight"])))
                        {
                            this.dgvGrossWtCarts.Rows[j].Cells["TareWeight"].Value = Convert.ToDecimal(dtRowTemp["TareWeight"]);
                        }
                        else
                        {
                            this.dgvGrossWtCarts.Rows[j].Cells["TareWeight"].Value = "0";
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRowTemp["NetWeight"])))
                        {
                            this.dgvGrossWtCarts.Rows[j].Cells["NetWeight"].Value = Convert.ToDecimal(dtRowTemp["NetWeight"]);
                        }
                        else
                        {
                            this.dgvGrossWtCarts.Rows[j].Cells["NetWeight"].Value = "0";
                        }

                        this.dgvGrossWtCarts.Rows[j].Cells["UserID"].Value = dtRowTemp["UserID"];
                        this.dgvGrossWtCarts.Rows[j].Cells["IsSoiledIn"].Value = dtRowTemp["IsSoiledIn"];
                        this.dgvGrossWtCarts.Rows[j].Cells["IsDeleted"].Value = dtRowTemp["IsDeleted"];
                        this.dgvGrossWtCarts.Rows[j].Cells["IsCartManualyEntered"].Value = dtRowTemp["IsCartManualyEntered"];

                        this.dgvGrossWtCarts.Rows[j].Cells["GrossWeight"].ReadOnly = false;
                        j++;

                        count = count - 1;
                    }

                    this.Setgrid();
                }
                else
                {
                    this.dgvGrossWtCarts.DataSource = null;
                }

                this.SetTotalLabels();

            }
            isCheck = true;

            //UpdateSoilReceivingGrossWeight();
        }

        private void UpdateSoilReceivingGrossWeight()
        {
            bool isValid = false;
            int currentIndex = 0;
            foreach (DataGridViewRow row in dgvGrossWtCarts.Rows)
            {
                string grossVal = row.Cells["GrossWeight"].Value.ToString();
                string TareWtVal = row.Cells["TareWeight"].Value.ToString();
                int ID = Int32.Parse(row.Cells["ID"].Value.ToString());
                int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByIncomingSoilNumber(row.Cells["IncomingSoilNumber"].Value.ToString());
                int index = row.Index + 1;
                currentIndex = index;
                if (Classes.VC.ToDecimal(grossVal) > MaxCartWt)
                {
                    MessageBox.Show("Gross Weight cannot be greater than maximum cart weight!!!" + "Please check line number: " + index);
                    isValid = false;
                }
                //else if (isValid)
                //{
                //    isValid = CheckGrossValue(grossVal, TareWtVal, MaxCartWt, index);
                //}
                else
                {
                    isValid = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, index);
                }
                //if (isValid)
                //{
                //    isValid = CheckGrossValue(grossVal, TareWtVal, MaxCartWt, index);
                //}
                //if (isValid)
                //{
                //    isValid = CheckGrossValue(grossVal, TareWtVal, MaxCartWt, index);
                //}
                if (!isValid)
                {
                    break;
                }
            }
            //foreach (DataGridViewRow row in dgvGrossWtCarts.Rows){
            //    //var grossWt = row.Cells["GrossWeight"].Value;
            //    //string test = grossWt.ToString();
            //    //decimal testgross = Decimal.Parse(test);
            //    string grossVal = row.Cells["GrossWeight"].Value.ToString();
            //    //decimal testgross = Decimal.Parse(test);
            //    string TareWtVal = row.Cells["TareWeight"].Value.ToString();
            //    int ID = Int32.Parse(row.Cells["ID"].Value.ToString());
               
            //    int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByIncomingSoilNumber(row.Cells["IncomingSoilNumber"].Value.ToString());
            //    int index = row.Index;
            //    if (Classes.VC.ToDecimal(grossVal) > MaxCartWt)
            //    {
            //        MessageBox.Show("Gross Weight cannot be greater than maximum cart weight!!!" + "Please check line number: " + index);
            //    }
            //    else
            //    {
            //        isValid = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, index);
            //    }
                if (isValid)
                {
                    foreach (DataGridViewRow row in dgvGrossWtCarts.Rows)
                    {
                        string grossVal = row.Cells["GrossWeight"].Value.ToString();
                        string TareWtVal = row.Cells["TareWeight"].Value.ToString();
                        //string NetWtVal = row.Cells[""].Value.ToString();
                        int ID = Int32.Parse(row.Cells["ID"].Value.ToString());
                        //int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByIncomingSoilNumber(row.Cells["IncomingSoilNumber"].Value.ToString());
                        int index = row.Index;                        
                        //BL.IncomingSoil.IncomingSoilDetailGrossWtUpdate(ID, row.Cells["IncomingSoilNumber"].Value.ToString(), Classes.VC.ToDecimal(grossVal));
                    }

                    MessageBox.Show("Gross Weight updated successfully!!!");
                    this.Close();

                    //Form frm = Application.OpenForms["IncomingSoilDisplayForm"]; //it should works
                    //frm.Load();
                    ////frm.Close();
                    

                    //IncomingSoilDisplayForm objIncomingSoilDisplayForm =
                    //          new IncomingSoilDisplayForm(this.Text, incomingSoilNumber
                    //              , this.deliverToName, this.weighmasterName
                    //              , this.driverName, this.dateTimeProcessed, this.pickupDateTime);
                    //frm.Show();
                    //IncomingSoilDisplayForm frm = (IncomingSoilDisplayForm)this.MdiParent;
                    //DataGridView dt = (DataGridView)frm.Controls["dataGridView1"];
                    //dt.Rows[0].Cells[0].Value = textBox1.Text;

                    //02/08/2022
                    //IncomingSoilDisplayForm objIncomingSoilDisplayForm =
                    //          new IncomingSoilDisplayForm(this.Text, incomingSoilNumber
                    //              , this.deliverToName, this.weighmasterName
                    //              , this.driverName, this.dateTimeProcessed, this.pickupDateTime);
                }
                else
                {

                }
            //}
           
            //IncomingSoilDisplayForm objIncomingSoilDisplayForm =
            //          new IncomingSoilDisplayForm(this.Text, incomingSoilNumber
            //              , this.deliverToName, this.weighmasterName
            //              , this.driverName, this.dateTimeProcessed, this.pickupDateTime);

            //objIncomingSoilDisplayForm.Close();
            //objIncomingSoilDisplayForm.ShowDialog();
            //MessageBox.Show("Gross Weight Updated Successfully!!!");

        }
        private void SetTotalLabels()
        {
            int gorssTotal = 0;
            int tareTotal = 0;
            int netTotal = 0;

            if (this.dgvGrossWtCarts.Rows.Count > 0)
            {
                foreach (DataGridViewRow dgvRow in this.dgvGrossWtCarts.Rows)
                {
                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["GrossWeight"].Value)))
                    {
                        gorssTotal = gorssTotal + VC.ToInt32(dgvRow.Cells["GrossWeight"].Value);
                    }
                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["TareWeight"].Value)))
                    {
                        tareTotal = tareTotal + VC.ToInt32(dgvRow.Cells["TareWeight"].Value);
                    }
                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["NetWeight"].Value)))
                    {
                        netTotal = netTotal + VC.ToInt32(dgvRow.Cells["NetWeight"].Value);
                    }
                }
            }
            //this.lblGrossTotal.Text = string.Format("{0:#,#}", gorssTotal);
            //this.lblTareTotal.Text = string.Format("{0:#,#}", tareTotal);
            //this.lblNetTotal.Text = string.Format("{0:#,#}", netTotal);
        }
        private void AddColumnsToDataTable()
        {
            this.dtVwIncomingSoilDetail = new DataTable();
            this.dtVwIncomingSoilDetail.Columns.Add("ID", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("IncomingSoilNumber");
            this.dtVwIncomingSoilDetail.Columns.Add("LinenTypeID");
            this.dtVwIncomingSoilDetail.Columns.Add("LinenType");
            this.dtVwIncomingSoilDetail.Columns.Add("CustomerDivisionID");
            this.dtVwIncomingSoilDetail.Columns.Add("Division");
            this.dtVwIncomingSoilDetail.Columns.Add("HumanReadableCartID");
            this.dtVwIncomingSoilDetail.Columns.Add("MachineReadableCartID");
            this.dtVwIncomingSoilDetail.Columns.Add("Color");
            this.dtVwIncomingSoilDetail.Columns.Add("ColorVisual");
            this.dtVwIncomingSoilDetail.Columns.Add("GrossWeight", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("TareWeight", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("NetWeight", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("UserID");
            this.dtVwIncomingSoilDetail.Columns.Add("IsSoiledIn", typeof(System.Boolean));
            this.dtVwIncomingSoilDetail.Columns.Add("IsDeleted", typeof(System.Boolean));
            this.dtVwIncomingSoilDetail.Columns.Add("IsCartManualyEntered", typeof(System.Boolean));
        }

        private void Setgrid()
        {
            this.dgvGrossWtCarts.Columns["ID"].Visible = false;
            this.dgvGrossWtCarts.Columns["LinenTypeID"].Visible = false;
            this.dgvGrossWtCarts.Columns["ColorVisual"].Visible = false;
            this.dgvGrossWtCarts.Columns["CustomerDivisionID"].Visible = false;
            this.dgvGrossWtCarts.Columns["IncomingSoilNumber"].Visible = false;
            this.dgvGrossWtCarts.Columns["MachineReadableCartID"].Visible = false;
            this.dgvGrossWtCarts.Columns["UserID"].Visible = false;
            this.dgvGrossWtCarts.Columns["IsSoiledIn"].Visible = false;
            this.dgvGrossWtCarts.Columns["IsDeleted"].Visible = false;
            this.dgvGrossWtCarts.Columns["IsCartManualyEntered"].Visible = false;

            this.dgvGrossWtCarts.Columns["LinenType"].HeaderText = "Type";
            this.dgvGrossWtCarts.Columns["Division"].HeaderText = "Cost Center";
            this.dgvGrossWtCarts.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
            this.dgvGrossWtCarts.Columns["Color"].HeaderText = "Color";
            this.dgvGrossWtCarts.Columns["GrossWeight"].HeaderText = "Gross Wt.";
            this.dgvGrossWtCarts.Columns["TareWeight"].HeaderText = "Tare Wt.";
            this.dgvGrossWtCarts.Columns["NetWeight"].HeaderText = "Net Wt.";

            this.dgvGrossWtCarts.Columns["LinenType"].DisplayIndex = 1;
            this.dgvGrossWtCarts.Columns["Division"].DisplayIndex = 2;
            this.dgvGrossWtCarts.Columns["HumanReadableCartID"].DisplayIndex = 3;
            this.dgvGrossWtCarts.Columns["Color"].DisplayIndex = 4;
            this.dgvGrossWtCarts.Columns["GrossWeight"].DisplayIndex = 5;
            this.dgvGrossWtCarts.Columns["TareWeight"].DisplayIndex = 6;
            this.dgvGrossWtCarts.Columns["NetWeight"].DisplayIndex = 7;

            this.dgvGrossWtCarts.Columns["GrossWeight"].ValueType = typeof(Int32);
            this.dgvGrossWtCarts.Columns["GrossWeight"].DefaultCellStyle.Format = "#,#";
            this.dgvGrossWtCarts.Columns["TareWeight"].ValueType = typeof(Int32);
            this.dgvGrossWtCarts.Columns["TareWeight"].DefaultCellStyle.Format = "#,#";
            this.dgvGrossWtCarts.Columns["NetWeight"].ValueType = typeof(Int32);
            this.dgvGrossWtCarts.Columns["NetWeight"].DefaultCellStyle.Format = "#,#";

            //Added by Umesh on 23/07/2022
            this.dgvGrossWtCarts.Columns["GrossWeight"].ReadOnly = false;


            this.dgvGrossWtCarts.Columns["HumanReadableCartID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvGrossWtCarts.Columns["GrossWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvGrossWtCarts.Columns["TareWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvGrossWtCarts.Columns["NetWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvGrossWtCarts.Columns["HumanReadableCartID"].HeaderCell.Style.Alignment =
              DataGridViewContentAlignment.MiddleRight;
            this.dgvGrossWtCarts.Columns["GrossWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvGrossWtCarts.Columns["TareWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvGrossWtCarts.Columns["NetWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            this.dgvGrossWtCarts.Columns["LinenType"].Width = ((this.dgvGrossWtCarts.Width * 14) / 100);
            this.dgvGrossWtCarts.Columns["Division"].Width = ((this.dgvGrossWtCarts.Width * 12) / 100);
            this.dgvGrossWtCarts.Columns["HumanReadableCartID"].Width = ((this.dgvGrossWtCarts.Width * 10) / 100);
            this.dgvGrossWtCarts.Columns["Color"].Width = ((this.dgvGrossWtCarts.Width * 14) / 100);
            this.dgvGrossWtCarts.Columns["GrossWeight"].Width = ((this.dgvGrossWtCarts.Width * 15) / 100);
            this.dgvGrossWtCarts.Columns["TareWeight"].Width = ((this.dgvGrossWtCarts.Width * 15) / 100);
            this.dgvGrossWtCarts.Columns["NetWeight"].Width = ((this.dgvGrossWtCarts.Width * 15) / 100);

            foreach (DataGridViewColumn dc in dgvGrossWtCarts.Columns)
            {
                if (dc.Index.Equals(10))
                {
                    dc.ReadOnly = false;
                }
                else
                {
                    dc.ReadOnly = true;
                }
            }

            foreach (DataGridViewRow row in this.dgvGrossWtCarts.Rows)
            {
                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["ColorVisual"].Value)))
                {
                    row.Cells["Color"].Style.BackColor = System.Drawing.ColorTranslator.FromHtml(
                                    Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value)));

                    System.Drawing.Color clrContras =
                        System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                        Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value))));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
                        Color.White : Color.Black);

                    row.Cells["Color"].Style.ForeColor = foreColor;

                }

                /*if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["MachineReadableCartID"].Value)))
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                    }
                    else
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                    }
                }*/

                if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                {
                    row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                }
                else
                {
                    row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                }

            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                this.EditClick();

                //UpdateSoilReceivingGrossWeight();
            }
            catch (Exception ex)
            {                
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvGrossWtCarts_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {

                //bool isValid = false;

                //foreach (DataGridViewRow row in dgvGrossWtCarts.Rows)
                //{
                //    string grossVal = row.Cells["GrossWeight"].Value.ToString();
                //    string TareWtVal = row.Cells["TareWeight"].Value.ToString();
                //    int ID = Int32.Parse(row.Cells["ID"].Value.ToString());
                //    int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByIncomingSoilNumber(row.Cells["IncomingSoilNumber"].Value.ToString());
                //    int index = row.Index + 1;

                //    if (Classes.VC.ToDecimal(grossVal) > MaxCartWt)
                //    {
                //        MessageBox.Show("Gross Weight cannot be greater than maximum cart weight!!!" + "Please check line number: " + index);
                //    }
                //    else
                //    {
                //        isValid = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, index);
                //    }
                //}


                //this.lblNetNumber.Text = Convert.ToString(
                //        Convert.ToDecimal(tempGrWt) - Convert.ToDecimal(this.lblTareNumber.Text));
                //this.lblGrossNumber.Text = Convert.ToString(tempGrWt);


                // if (e.RowIndex >= 0)
                //{
                //    DataGridViewRow row = dgvGrossWtCarts.Rows[e.RowIndex];
                //    string grossVal = row.Cells["GrossWeight"].Value.ToString();
                //    string TareWtVal = row.Cells["TareWeight"].Value.ToString();
                //    int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByIncomingSoilNumber(row.Cells["IncomingSoilNumber"].Value.ToString());
                //    int index = e.RowIndex + 1;
                //    if (Classes.VC.ToDecimal(grossVal) > MaxCartWt)
                //    {
                //        MessageBox.Show("Gross Weight cannot be greater than maximum cart weight!!!" + "Please check line number: " + index);
                //    }
                //    else
                //    {
                //        ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, index);
                //    }
                //}
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private bool ValidateGrossValue(string grossVal, string TareWtVal, int MaxCartWt, int index)
        {
            bool validateFlag = true;
            if ((string.IsNullOrEmpty(grossVal)) ||
                    (Classes.VC.ToDecimal(grossVal) == 0))
            {
                MessageBox.Show("Gross weight cannot be empty!!!" + "Please check line number: " + index);
                validateFlag = false;
            }
            if (((VC.ToDecimal(grossVal) - VC.ToDecimal(TareWtVal)) <= -10))
            {
                MessageBox.Show("Gross Weight cannot be Less than the \nTare Weight beyond 10 Lbs, \n to Consider a Cart as Empty!!!"+ "Please check line number: "+index);
                validateFlag = false;
            }
            return validateFlag;
        }

        private void dgvGrossWtCarts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            string calculatedNetValue = "0";
            bool isValidEntry = false;
            try
            {
                //commented by Umesh
                if (isCheck)
                {
                    if (dgvGrossWtCarts.Rows.Count > 0)
                    {
                        if (e.RowIndex >= 0)
                        {
                            DataGridViewRow row = dgvGrossWtCarts.Rows[e.RowIndex];
                            if (row.Cells[10].Value != null && row.Cells[11].Value != null)
                            {
                                string grossVal = row.Cells["GrossWeight"].Value.ToString();
                                string TareWtVal = row.Cells["TareWeight"].Value.ToString();
                                int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByIncomingSoilNumber(row.Cells["IncomingSoilNumber"].Value.ToString());
                                int index = e.RowIndex + 1;
                                if (Classes.VC.ToDecimal(grossVal) > MaxCartWt)
                                {
                                    MessageBox.Show("Gross Weight cannot be greater than maximum cart weight!!!" + "Please check line number: " + index);
                                }
                                else
                                {
                                    isValidEntry = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, index);
                                }
                                if (isValidEntry)
                                {
                                    calculatedNetValue = (Classes.VC.ToDecimal(grossVal) - Classes.VC.ToDecimal(TareWtVal)).ToString();
                                    row.Cells["NetWeight"].Value = calculatedNetValue;
                                }
                                else
                                {
                                   dgvGrossWtCarts.CurrentCell = dgvGrossWtCarts.Rows[e.RowIndex].Cells[10];
                                   dgvGrossWtCarts.BeginEdit(true);
                                }

                            }
                        }
                    }
                }
                //if (dgvGrossWtCarts.Rows.Count > 0)
                //{
                //    if (e.RowIndex >= 0)
                //    {                       
                //        DataGridViewRow row = dgvGrossWtCarts.Rows[e.RowIndex];
                //        if (row.Cells[10].Value != null && row.Cells[11].Value != null)
                //        {
                //            string grossVal = row.Cells["GrossWeight"].Value.ToString();
                //            string TareWtVal = row.Cells["TareWeight"].Value.ToString();
                //             int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByIncomingSoilNumber(row.Cells["IncomingSoilNumber"].Value.ToString());
                //             int index = e.RowIndex + 1;
                //             if (Classes.VC.ToDecimal(grossVal) > MaxCartWt)
                //             {
                //                 MessageBox.Show("Gross Weight cannot be greater than maximum cart weight!!!" + "Please check line number: " + index);
                //             }
                //             else
                //             {
                //                 ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, e.RowIndex);
                //             }
                //         }
                //    }
                //}

            }
            catch (Exception ex)
            {                
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvGrossWtCarts_Leave(object sender, EventArgs e)
        {
            try
            {
                //bool isValid = false;

                //foreach (DataGridViewRow row in dgvGrossWtCarts.Rows)
                //{
                //    string grossVal = row.Cells["GrossWeight"].Value.ToString();
                //    string TareWtVal = row.Cells["TareWeight"].Value.ToString();
                //    int ID = Int32.Parse(row.Cells["ID"].Value.ToString());
                //    int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByIncomingSoilNumber(row.Cells["IncomingSoilNumber"].Value.ToString());
                //    int index = row.Index;

                //    if (Classes.VC.ToDecimal(grossVal) > MaxCartWt)
                //    {
                //        MessageBox.Show("Gross Weight cannot be greater than maximum cart weight!!!" + "Please check line number: " + index);
                //    }
                //    else
                //    {
                //        isValid = ValidateGrossValue(grossVal, TareWtVal, MaxCartWt, index);
                //    }
                //}

            }
            catch (Exception ex)
            {
                
                Classes.Common.DisplayError(ex);
            }
        }
        private bool CheckGrossValue(string grossVal, string TareWtVal, int MaxCartWt, int index)
        {
            bool validateFlag = true;
            if ((string.IsNullOrEmpty(grossVal)) ||
                    (Classes.VC.ToDecimal(grossVal) == 0))
            {
                //MessageBox.Show("Gross weight cannot be empty!!!" + "Please check line number: " + index);
                validateFlag = false;
            }
            if (((VC.ToDecimal(grossVal) - VC.ToDecimal(TareWtVal)) <= -10))
            {
                //MessageBox.Show("Gross Weight cannot be Less than the \nTare Weight beyond 10 Lbs, \n to Consider a Cart as Empty!!!" + "Please check line number: " + index);
                validateFlag = false;
            }
            return validateFlag;
        }

        private void customButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvGrossWtCarts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //this.EditClick();
            }
            catch (Exception ex)
            {
                
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function will open a form to edit details of selected incomingsoilnumber
        /// Created By  : Umesh W.    Date : 02-August-2022
        /// Modifies By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void EditClick()
        {


            //IncomingSoilUpdateGrossWeightOfCart objForm = new IncomingSoilUpdateGrossWeightOfCart();
            //objForm.Show();

            if (this.dgvGrossWtCarts.Rows.Count > 0)
            {
                if (this.dgvGrossWtCarts.SelectedRows.Count > 0)
                {
                    string iD =
                                VC.ToString(
                                this.dgvGrossWtCarts.SelectedRows[0].Cells["ID"].Value);
                    string incomingSoilNumber =
                                VC.ToString(
                                this.dgvGrossWtCarts.SelectedRows[0].Cells["IncomingSoilNumber"].Value);                   
                    //string customerName =
                    //            VC.ToString(this.dgvGrossWtCarts.SelectedRows[0].Cells["DeliverToName"].Value);
                    //string weighmasterName =
                    //           VC.ToString(this.dgvGrossWtCarts.SelectedRows[0].Cells["WeighmasterName"].Value);
                    //string driverName =
                    //           VC.ToString(this.dgvGrossWtCarts.SelectedRows[0].Cells["DriverName"].Value);
                    //string datetimeProcessed =
                    //           VC.ToString(this.dgvGrossWtCarts.SelectedRows[0].Cells["DateTimeProcessed"].Value);
                    //string datetimePickedup =
                    //           VC.ToString(
                    //           this.dgvGrossWtCarts.SelectedRows[0].Cells["PickupDetailsDisplay"].Value);
                    string grossWt = VC.ToString(
                               this.dgvGrossWtCarts.SelectedRows[0].Cells["GrossWeight"].Value);
                    string netWt = VC.ToString(
                               this.dgvGrossWtCarts.SelectedRows[0].Cells["NetWeight"].Value);
                    string tareWt = VC.ToString(
                               this.dgvGrossWtCarts.SelectedRows[0].Cells["TareWeight"].Value);
                    string customerId = this.customerId;
                    string CustomerDivisionID =
                                VC.ToString(
                                this.dgvGrossWtCarts.SelectedRows[0].Cells["CustomerDivisionID"].Value);
                    int LinenTypeId = Convert.ToInt32(this.dgvGrossWtCarts.SelectedRows[0].Cells["LinenTypeId"].Value);

                    IncomingSoilUpdateGrossWeightOfCart objIncomingSoilUpdateGrossWeightOfCart  =
                        new IncomingSoilUpdateGrossWeightOfCart(iD,incomingSoilNumber
                            , grossWt, netWt, tareWt, customerId, CustomerDivisionID, LinenTypeId);
                    objIncomingSoilUpdateGrossWeightOfCart.ShowDialog();
                }
            }
        }

        private void dgvGrossWtCarts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
