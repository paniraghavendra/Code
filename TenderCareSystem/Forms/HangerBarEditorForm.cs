using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class HangerBarEditorForm : Form
    {

        #region private variables

        private int Id;
        private string barcode =  string.Empty;
        private int style;
        private bool status;
        private string length =  string.Empty;
        private string diameter =string.Empty;
        private int hangerWeight=0;
        private bool padded;
        private string createdDate;
        private string modifiedDate;
        private int currrentLocation;
        private OperationEnum operation;
        private DialogResult drResult;
        private string scannedItemBarcode;
        private static SerialPort serialPort;
        #endregion


        #region public variables 

        public DialogResult DrResult
        {
            set
            {
                drResult = value;
            }
            get
            {
                return drResult;
            }
        }
        public int ID
        {
            set
            {
                Id = value;
            }
            get
            {
                return this.Id;
            }
        }

        public string HangerBarcode
        {
            set
            {
                barcode = value;
            }
            get
            {
                return this.barcode;
            }
        }
        #endregion
        public HangerBarEditorForm()
        {
            InitializeComponent();
        }

        public HangerBarEditorForm(OperationEnum operation,string menuname)
        {
            InitializeComponent();
            // TODO: Complete member initialization
            this.operation = operation;
            //this.formLoad();
            //FillStyleList();
            //BL.Customer.FillCustomerCombobox(this.cboLocation, true, SelectAllEnum.Plant);
            this.Text = menuname +"\\"+ this.Text + "["+ operation.ToString() + "]";
          

        }

        private void HangerBarEditorForm_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {
            FillStyleList();
            BL.Customer.FillCustomerCombobox(this.cboLocation, true, SelectAllEnum.Plant);

            if (this.operation == OperationEnum.Edit)
            {
                DataTable dt = BL.Cart.GetSelectedHangerBarDetails(this.HangerBarcode);
                if (dt.Rows.Count > 0)
                {
                    txtLength.Text = dt.Rows[0]["Length"].ToString();
                    txtDiameter.Text = dt.Rows[0]["diameter"].ToString();
                    cboStyle.SelectedIndex = VC.ToInt32(dt.Rows[0]["style"].ToString());
                    textHangerWeight.Text = dt.Rows[0]["HangerWeight"].ToString();
                    textHangerBarcode.Text = dt.Rows[0]["HangerBarcode"].ToString();
                    dtpCreated.Text = dt.Rows[0]["Created"].ToString();
                    dtpCreated.Text = dt.Rows[0]["Modified"].ToString();
                    cboLocation.SelectedValue = VC.ToInt32(dt.Rows[0]["CurrentLocation"].ToString());
                    var t = dt.Rows[0]["Padded"].ToString();
                    var t2 = dt.Rows[0]["Status"].ToString();

                    if (t == "True")
                    {
                        this.rdoPaddedYes.Checked = true;
                    }
                    else
                    {
                        this.rdoPaddedNo.Checked = true;
                    }
                    if (t2 == "True")
                    {
                        this.rdo_Yes_HangerStatus.Checked = true;
                    }
                    else
                    {
                        this.rdo_No_HangerStatus.Checked = true;
                    }

                    this.textHangerBarcode.Enabled = false;
                }

            }
            else if (this.operation == OperationEnum.View)
            {
                DataTable dt = BL.Cart.GetSelectedHangerBarDetails(this.HangerBarcode);
                if (dt.Rows.Count > 0)
                {
                    txtLength.Text = dt.Rows[0]["Length"].ToString();
                    txtDiameter.Text = dt.Rows[0]["diameter"].ToString();
                    cboStyle.SelectedIndex = VC.ToInt32(dt.Rows[0]["style"].ToString());
                    textHangerWeight.Text = dt.Rows[0]["HangerWeight"].ToString();
                    textHangerBarcode.Text = dt.Rows[0]["HangerBarcode"].ToString();
                    dtpCreated.Text = dt.Rows[0]["Created"].ToString();
                    dtpCreated.Text = dt.Rows[0]["Modified"].ToString();
                    cboLocation.SelectedValue = VC.ToInt32(dt.Rows[0]["CurrentLocation"].ToString());
                    var t = dt.Rows[0]["Padded"].ToString();
                    var t2 = dt.Rows[0]["Status"].ToString();

                    if (t == "True")
                    {
                        this.rdoPaddedYes.Checked = true;
                    }
                    else
                    {
                        this.rdoPaddedNo.Checked = true;
                    }
                    if (t2 == "True")
                    {
                        this.rdo_Yes_HangerStatus.Checked = true;
                    }
                    else
                    {
                        this.rdo_No_HangerStatus.Checked = true;
                    }

                    this.textHangerBarcode.Enabled = false;
                }
                this.txtDiameter.Enabled = false;
                this.txtLength.Enabled = false;
                this.textHangerBarcode.Enabled = false;
                this.dtpCreated.Enabled = false;
                this.dtpModified.Enabled = false;
                this.cboStyle.Enabled = false;
                this.cboLocation.Enabled = false;
                this.btnOK.Enabled = false;
                this.textHangerWeight.Enabled = false;
            }
            else
            {
                if (this.HangerBarcode != "")
                {
                    textHangerBarcode.Text = this.HangerBarcode;
                }

                //We need to select the default values for any type of entries. currently we are not allowing to edit the entry so commenting this if condition

                //if (this.operation == OperationEnum.Create)
                //{

                //FillStyleList();
                BL.Customer.FillCustomerCombobox(this.cboLocation, true, SelectAllEnum.Plant);
                DataTable dt = BL.Cart.GetLastHangerBarDetails();
                if (dt.Rows.Count > 0)
                {

                    txtLength.Text = dt.Rows[0]["Length"].ToString();
                    txtDiameter.Text = dt.Rows[0]["diameter"].ToString();
                    cboStyle.SelectedIndex = VC.ToInt32(dt.Rows[0]["style"].ToString());
                    textHangerWeight.Text = dt.Rows[0]["HangerWeight"].ToString();
                }

                //cboLocation.SelectedIndex = 0;
                //}


            }
        }

        private void FillStyleList()
        {
            List <string> stylesList = new List<string>();
            string sApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            //string sApplicationPath = "D:\\TCIS Major";
            if (System.IO.File.Exists(sApplicationPath + "\\Styles.txt"))
            {
                stylesList = File.ReadLines(sApplicationPath + "\\Styles.txt").ToList();
            }


            stylesList.Insert(0, "Please select style");
            cboStyle.DataSource = stylesList;
            //cboStyle.Items.Insert(0, "Please select style");

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (validateData())
            {
                this.SetData();
                this.saveData();
            }
        }

        private bool isValidHangerBarcode()
        {
            Regex scanCode = new Regex(@"^([B]{1}\s?(\d{4})\s?)$");
            if (scanCode.IsMatch(this.textHangerBarcode.Text))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool validateData()
        {
            try
            {
                
                bool validateFlag = true;
                errorProvider.Clear();


                if (((this.textHangerBarcode.Text != " ") || string.IsNullOrEmpty(this.textHangerBarcode.Text))
                  && (!(this.textHangerBarcode.Text.Length < 5)))
                {
                    Regex scanCode = new Regex(@"^([B]{1}\s?(\d{4})\s?)$");
                    if (scanCode.IsMatch(this.textHangerBarcode.Text))
                    {
                        this.scannedItemBarcode = this.textHangerBarcode.Text;
                    }
                    else
                    {
                        MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.textHangerBarcode.Text = string.Empty;
                        errorProvider.SetError(this.textHangerBarcode,
                   "Please enter a Valid Barcode Value");
                        this.textHangerBarcode.Select();
                    }
                }

                if (string.IsNullOrEmpty(this.txtLength.Text.Trim()) || Convert.ToDecimal(this.txtLength.Text) <= 0)
                {
                    errorProvider.SetError(this.txtLength,
                        "Please enter length ");
                    this.txtLength.Select();
                    validateFlag = false;
                }

                if (string.IsNullOrEmpty(this.txtDiameter.Text.Trim()) || Convert.ToDecimal(this.txtLength.Text) <= 0)
                {
                    errorProvider.SetError(this.txtDiameter,
                        "Please enter diameter ");
                    this.txtDiameter.Select();
                    validateFlag = false;
                }

                if (((this.cboStyle.SelectedIndex == 0) || (this.cboStyle.SelectedIndex == -1))
                        && ((string.IsNullOrEmpty(this.cboStyle.Text.Trim()))))
                       
                {
                    errorProvider.SetError(this.cboStyle, "Please select Style");
                    this.cboStyle.Select();
                    validateFlag = false;
                }

                if (((this.cboLocation.SelectedIndex == 0) || (this.cboLocation.SelectedIndex == -1))
                                   && ((string.IsNullOrEmpty(this.cboLocation.Text.Trim()))))
                {
                    errorProvider.SetError(this.cboLocation, "Please select current location");
                    this.cboLocation.Select();
                    validateFlag = false;
                }

                if (VC.ToInt32(textHangerWeight.Text) == 0 || string.IsNullOrEmpty(textHangerBarcode.Text.ToString()))
                {
                    errorProvider.SetError(this.textHangerWeight, "Please enter hanger weight");
                    this.textHangerWeight.Select();
                    validateFlag = false;
                }
                             
                return validateFlag;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }
       
        private void SetData()
        {
            try
            {
                this.barcode = textHangerBarcode.Text;
                this.style = cboStyle.SelectedIndex;
                this.status = this.rdo_Yes_HangerStatus.Checked;
                this.padded = this.rdoPaddedYes.Checked;
                this.length = txtLength.Text;
                this.diameter = txtDiameter.Text;
                this.createdDate = this.dtpCreated.Text;
                this.modifiedDate = this.dtpModified.Text;
                this.currrentLocation = VC.ToInt32(cboLocation.SelectedValue.ToString());
                this.hangerWeight = VC.ToInt32(textHangerWeight.Text);
                
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void saveData()
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("InsertHangerBar", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MachineRedableCartID", SqlDbType.VarChar).Value = this.barcode;
                    cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = 0;
                    cmd.Parameters.Add("@Style", SqlDbType.VarChar).Value = this.style;
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = this.status;
                    cmd.Parameters.Add("@Length", SqlDbType.VarChar).Value = this.length;
                    cmd.Parameters.Add("@Diameter", SqlDbType.VarChar).Value = this.diameter;
                    cmd.Parameters.Add("@Padded", SqlDbType.VarChar).Value = this.padded;
                    cmd.Parameters.Add("@Created", SqlDbType.DateTime).Value = Convert.ToDateTime(this.createdDate);
                    cmd.Parameters.Add("@Modified", SqlDbType.DateTime).Value = Convert.ToDateTime(this.modifiedDate);
                    cmd.Parameters.Add("@CurrentLocation", SqlDbType.VarChar).Value = this.currrentLocation;
                    cmd.Parameters.Add("@HangerWeight", SqlDbType.VarChar).Value = this.hangerWeight;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }


                this.Close();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

        }
        private void grpCartDetails_Enter(object sender, EventArgs e)
        {

        }

        private void customTextbox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            if (((this.textHangerBarcode.Text != " ") || string.IsNullOrEmpty(this.textHangerBarcode.Text))
                  && (!(this.textHangerBarcode.Text.Length < 5)))
            {
                Regex scanCode = new Regex(@"^([B]{1}\s?(\d{4})\s?)$");
                if (scanCode.IsMatch(this.textHangerBarcode.Text))
                {
                    this.scannedItemBarcode = this.textHangerBarcode.Text;
                }
                else
                {
                    MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.textHangerBarcode.Text = string.Empty;
                    errorProvider.SetError(this.textHangerBarcode,
               "Please enter a Valid Barcode Value");
                    this.textHangerBarcode.Select();
                }
            }
        }


        private void onClickRFIDTransponder()
        {
            try
            {
                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                if (!string.IsNullOrEmpty(port))
                {
                    serialPort = new SerialPort(port, 9600, Parity.None, 8);

                    serialPort.Open();

                    string data = serialPort.ReadLine();

                    this.InsertEventlog(data);

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

                    if (isCodeValid)
                    {
                        InfoMessageCartID(data);

                        this.btnRFIDTransponder.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        this.btnRFIDTransponder.Select();
                    }
                    this.InsertEventlog(data);
                }
                else
                {
                    MessageBox.Show("Please specify port name in System Settings.");
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
                ////this.txtReadRFIDTransponder.Select();
            }
            finally
            {
                if (serialPort != null)
                {
                    serialPort.Close();
                }
            }

        }

        private void InsertEventlog(string id)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Hanger Bar";
            objEventLog.OperationType = Convert.ToString(this.operation);
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = id + " " +
                " Cart ID# - " + this.textHangerBarcode.Text.Trim() + " " +
                " Machine readable Cart ID#" + this.barcode + " " +
                " If, upon trying to save the record, and TCIS is complaining that " + this.barcode +
                " is already assigned to some other cart.  Why couldn't it just find that cart a minute ago?";

            BL.EventLog.EventLogInsert(objEventLog);
        }


        public void InfoMessageCartID(String info)
        {
            //if (txtReadRFIDTransponder.InvokeRequired)
            //{
            //    string data = serialPort.ReadLine();

            //    InfoMessageDel method = new InfoMessageDel(InfoMessageCartID);
            //    txtReadRFIDTransponder.Invoke(method, new object[] { info });
            //}

            //txtReadRFIDTransponder.Text = info;

            //this.btnRFIDTransponder.Select();
        }

        private void txtBarcode_Leave(object sender, EventArgs e)
        {
            bool barcodeExists = false;

            barcodeExists = BL.Cart.CheckHangerIdIdIsExists(
                    this.textHangerBarcode.Text.Trim());


            if (barcodeExists)
            {


                if (this.operation == OperationEnum.Create)
                {
                    MessageBox.Show(" Hanger Barcode code already " +
                        "assigned to another Hanger.");
                    this.textHangerBarcode.Text = string.Empty;
                }
            }                            



        }

        private void textHangerBarcode_Leave(object sender, EventArgs e)
        {
            bool barcodeExists = false;

            barcodeExists = BL.Cart.CheckHangerIdIdIsExists(
                    this.textHangerBarcode.Text.Trim());


            if (barcodeExists)
            {
                    MessageBox.Show(" Hanger Barcode code already " +
                        "assigned to another Hanger.");
                    this.textHangerBarcode.Text = string.Empty;
                
            }
            else
            {
                if (((this.textHangerBarcode.Text != " ") || string.IsNullOrEmpty(this.textHangerBarcode.Text))
                  && (!(this.textHangerBarcode.Text.Length < 5)))
                {
                    bool isValid = isValidHangerBarcode();
                    if(!isValid)                    
                    {
                        MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.textHangerBarcode.Text = string.Empty;
                        errorProvider.SetError(this.textHangerBarcode,
                   "Please enter a Valid Barcode Value");
                        this.textHangerBarcode.Select();
                    }
                }
            }      
        }

        private void textHangerBarcode_Leave_1(object sender, EventArgs e)
        {
            bool barcodeExists = false;

            barcodeExists = BL.Cart.CheckHangerIdIdIsExists(
                    this.textHangerBarcode.Text.Trim());


            if (barcodeExists)
            {
                MessageBox.Show(" Hanger Barcode code already " +
                    "assigned to another Hanger.");
                this.textHangerBarcode.Text = string.Empty;

            }
            else
            {
                if (((this.textHangerBarcode.Text != " ") || string.IsNullOrEmpty(this.textHangerBarcode.Text))
                  && (!(this.textHangerBarcode.Text.Length < 5)))
                {
                    bool isValid = isValidHangerBarcode();
                    if (!isValid)
                    {
                        MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.textHangerBarcode.Text = string.Empty;
                        errorProvider.SetError(this.textHangerBarcode,
                   "Please enter a Valid Barcode Value");
                        this.textHangerBarcode.Select();
                    }
                }
            }   
        }
    }
}
