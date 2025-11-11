using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using TenderCareSystem.Classes;
using System.Diagnostics;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SerialCommunicationFrom.cs - File name : This class file is the code behind file 
    /// for SerialCommunicationFrom, which is used to display the info received and sent
    /// from the weighing equipment.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 08-September-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class SerialCommunicationFrom : Form
    {
        #region Variables

        //private SerialPort objSerialPort = new SerialPort();
        private SerialPort serialPortRFID = new SerialPort();
        private SerialPort serialPortScale = new SerialPort();

        private string menuName = string.Empty;

        #endregion Variables

        #region Delegates

        delegate void InfoMessageDel(String info);

        #endregion Delegates

        #region Constructors

        public SerialCommunicationFrom()
        {
            InitializeComponent();
        }

        public SerialCommunicationFrom(string caption)
        {
            InitializeComponent();
            this.menuName = caption;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function will assign data obtained for cart id to textbox using delegate pointer.
        /// Created By  : Suvarna S.    Date : 08-September-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="info">Info received</param>
        public void InfoMessageCartID(string info)
        {
            if (txtCartID.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageCartID);
                txtCartID.Invoke(method, new object[] { info });
            }

            txtCartID.Text = info;
        }

        /// <summary>
        /// Function converts provided text to binary format.
        /// Created By  : Suvarna S.    Date : 08-September-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="text">text to convert</param>
        /// <returns>string</returns>
        private string TextToBinary(string text)
        {
            // The encoding.
            ASCIIEncoding ascii = new ASCIIEncoding();

            // A Unicode string with two characters outside the ASCII code range.
            String unicodeString = text;

            // Save positions of the special characters for later reference.
            int indexOfPi = unicodeString.IndexOf('\u03a0');
            int indexOfSigma = unicodeString.IndexOf('\u03a3');

            // Encode string.
            Byte[] encodedBytes = ascii.GetBytes(unicodeString);

            string strReturnBinary = string.Empty;

            foreach (Byte b in encodedBytes)
            {
                if (string.IsNullOrEmpty(strReturnBinary))
                {
                    strReturnBinary = Convert.ToString(b);
                }
                else
                {
                    strReturnBinary = strReturnBinary + "-" + Convert.ToString(b);
                }
            }

            return strReturnBinary;
        }

        /// <summary>
        /// Function converts buffer data from binary to text.
        /// Created By  : Suvarna S.    Date : 08-September-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="text">text to convert</param>
        /// <returns>string</returns>
        private string BinaryToText(string text)
        {
            // The encoding.
            ASCIIEncoding ascii = new ASCIIEncoding();

            // A Unicode string with two characters outside the ASCII code range.
            String unicodeString = text;

            // Save positions of the special characters for later reference.
            int indexOfPi = unicodeString.IndexOf('\u03a0');
            int indexOfSigma = unicodeString.IndexOf('\u03a3');

            // Encode string.
            Byte[] encodedBytes = ascii.GetBytes(unicodeString);

            String decodedString = ascii.GetString(encodedBytes);

            return decodedString;
        }

        /// <summary>
        /// Function will assign data obtained for cart weight to textbox using delegate pointer.
        /// Created By  : Suvarna S.    Date : 08-September-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="info">Info received</param>
        public void InfoMessageCartWeight(string info)
        {
            if (this.txtASCIIValueReceiving.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageCartWeight);
                this.txtASCIIValueReceiving.Invoke(method, new object[] { info });
            }

            this.txtASCIIValueReceiving.Text = info;
        }

        /// <summary>
        /// Function will process buffer data.
        /// This buffer data then will be sent to 
        /// TextToBinary() and BinaryToText() functions for conversion.
        /// Created By  : Suvarna S.    Date : 08-September-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="bBuffer">buffer data to process</param>
        private void ProcessBuffer(List<byte> bBuffer)
        {
            string bufferTextToBinary = string.Empty;
            string bufferBinaryToText = string.Empty;

            foreach (byte b in bBuffer)
            {
                bufferTextToBinary = bufferTextToBinary + b;
                bufferBinaryToText = bufferBinaryToText + "" + Convert.ToChar(b);
            }

            this.txtASCIIValueReceiving.Text = this.TextToBinary(bufferTextToBinary);
            this.txtCharValueReceiving.Text = this.BinaryToText(bufferBinaryToText);
        }

        /// <summary>
        /// Function will open serial port and read cart id
        /// Created By  : Suvarna S.    Date : 08-September-2011
        /// Modified By : Ravi K        Date : 08th Aug 2013
        /// Mod Reason  : Disposed the SerialPortRFID Object
        ///               to avoid slowing down of application.
        /// </summary>
        private void OnReadCartIDClick()
        {
            SerialPort serialPortRFID = new SerialPort();
            try
            {
                this.txtCartID.Text = string.Empty;

                // Check if port is not null and not opened
                if (serialPortRFID != null)
                {
                    if (serialPortRFID.IsOpen)
                    {
                        serialPortRFID.Close();
                    }
                }

                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                if (!string.IsNullOrEmpty(port))
                {
                    // Open port
                    serialPortRFID = new SerialPort(port, 9600, Parity.None, 8, StopBits.One);

                    //this.objSerialPort.Open();

                    //string data = this.objSerialPort.ReadLine();                   

                    //InfoMessageCartID(data);

                    //this.objSerialPort.Close();
                    serialPortRFID.Handshake = Handshake.None;
                    Thread.Sleep(100);

                    if (!serialPortRFID.IsOpen)
                    {
                        serialPortRFID.Open();

                        //string data = serialPortRFID.ReadLine();

                        //InfoMessageCartID(data);

                        //serialPortRFID.Close();
                    }
                    else
                    {
                        serialPortRFID.Close();

                        serialPortRFID.Open();
                    }


                    string data = serialPortRFID.ReadLine();

                    InfoMessageCartID(data);

                    //serialPortRFID.Close();
                }
            }
            catch (System.IO.IOException ioex)
            {
                MessageBox.Show(ioex.Message.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                if (serialPortRFID != null)
                {
                    serialPortRFID.Close();
                    serialPortRFID.Dispose();
                    GC.Collect();
                }
            }
        }

        /// <summary>
        /// Function will open serial port and read cart weight
        /// Created By  : Suvarna S.    Date : 08-September-2011
        /// Modified By : Ravi K        Date : 08th Aug 2013
        /// Mod Reason  : Disposed the SerialPortScale Object
        ///               to avoid slowing down of application.
        /// </summary>
        private void OnReadCartWeightClick()
        {
            this.txtASCIIValueSending.Text = string.Empty;
            this.txtCharValueSending.Text = string.Empty;
            this.txtASCIIValueReceiving.Text = string.Empty;
            this.txtCharValueReceiving.Text = string.Empty;

            try
            {
                if (serialPortScale != null)
                {
                    if (serialPortScale.IsOpen)
                    {
                        serialPortScale.Close();
                    }
                }

                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

                if (!string.IsNullOrEmpty(port))
                {
                    serialPortScale = new SerialPort(port, 9600, Parity.None, 8);

                    serialPortScale.Open();
                    string data = string.Empty;
                    object obj = new object();
                    serialPortScale.Write("P");

                    this.txtASCIIValueSending.Text = this.TextToBinary("P");
                    this.txtCharValueSending.Text = this.BinaryToText("P");

                    Thread.Sleep(50);

                    data = serialPortScale.ReadExisting();

                    if (!string.IsNullOrEmpty(data))
                    {
                        string data1 = data.Substring(1, 9) + "Lbs";
                        InfoMessageCartWeight(data1);
                    }

                    List<byte> bBuffer = new List<byte>();
                    string sBuffer = String.Empty;

                    serialPortScale.Write("P");

                    Thread.Sleep(50);

                    while (serialPortScale.BytesToRead > 0)

                        bBuffer.Add((byte)serialPortScale.ReadByte());

                    ProcessBuffer(bBuffer);
                }
                else
                {
                    MessageBox.Show("Please enter port name in System Settings.");
                }
            }
            catch (System.IO.IOException ioex)
            {
                MessageBox.Show(ioex.Message.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                if (serialPortScale != null)
                {
                    serialPortScale.Close();
                    serialPortScale.Dispose();
                    GC.Collect();
                }
            }
        }

        #endregion Functions

        #region Events

        private void btnReadCartWeight_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnReadCartWeightClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnReadCartID_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnReadCartIDClick();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                MessageBox.Show(ex.ToString());
            }
        }

        private void SerialCommunicationFrom_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);

                string rfidPortName = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);
                string scalePortName = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

                this.grpScaleData.Text = this.grpScaleData.Text + " - " + scalePortName;
                this.grpRFIDData.Text = this.grpRFIDData.Text + " - " + rfidPortName;

                foreach (string s in SerialPort.GetPortNames())
                {
                    this.lblAvailablePorts.Text = this.lblAvailablePorts.Text + "  " + s;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void SerialCommunicationFrom_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Events
    }
}

