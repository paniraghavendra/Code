using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using System.IO;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// Created By: Ravi K  Date: 28th May 2013
    /// Remarks: this file fetches the records from the Cart Table and 
    ///          writes the cart details of all the available carts to 
    ///          Audit Log for future references.
    /// </summary>
    public partial class CartAuditLog : Form
    {
        public CartAuditLog()
        {
            InitializeComponent();
        }

        public CartAuditLog(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);

        }

        private void CartAuditLog_Load(object sender, EventArgs e)
        {
            this.Visible = false;
            WriteXponderDetailstoFile();
        }

        #region Methods
        /// <summary>
        /// Created By: Ravi K  Date:27th May 2013
        /// Remarks:   the Machinereadable CartId's avbl. in the 
        ///            database and those beign used in IL Module 
        ///            will be written to text file for identification 
        ///            of tangled xponder codes.
        /// Modified By: Ravi K  Date:03rd June 2013
        /// Remarks:   Changed the format for the Xponder for those
        ///            carts which donot have an xponder code aasociated.
        /// </summary>
        private void WriteXponderDetailstoFile()
        {
            string dirPath = Application.StartupPath;
            string xPonderDetailsFilePath = dirPath + "\\XponderData.txt";

            System.IO.StreamWriter objXponderDataWriter;

            if (!File.Exists(xPonderDetailsFilePath))
            {
                objXponderDataWriter = new System.IO.StreamWriter(xPonderDetailsFilePath, true);
            }
            else
            {
                objXponderDataWriter = File.AppendText(xPonderDetailsFilePath);
 
            }

            DataTable dtAuditLogCartDetails= BL.Cart.GetCartDataforAuditLog();

            try
            {
                if ((dtAuditLogCartDetails.Rows.Count > 0) || (dtAuditLogCartDetails != null))
                {

                    string textDetails = string.Empty;
                    
                    foreach (DataRow dtAuditLogEntry in dtAuditLogCartDetails.Rows)
                    {
                        
                        string[] arrayData = new string[10];
                        arrayData[0] = dtAuditLogEntry["ID"].ToString();
                        arrayData[1] = dtAuditLogEntry["HumanRedableCartID"].ToString();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtAuditLogEntry["MachineRedableCartID"])))
                        {
                            arrayData[2] = dtAuditLogEntry["MachineRedableCartID"].ToString();
                        }
                        else
                        {
                            arrayData[2] = "**********";
                        }
                        
                        
                        arrayData[3] = TenderCareInformationSystemForm.UserName;
                        
                        
                        arrayData[4] = DateTime.Now.ToString("yyyy/MM/dd H:mm");
                        
                        if (VC.ToInt32(dtAuditLogEntry["CurrentLocation"]) == 1)
                        {
                            arrayData[5] = CartLocationEnum.Plant.ToString();
                        }
                        else
                        {
                            arrayData[5] = CartLocationEnum.Customer.ToString();
                        }

                        arrayData[6] = dtAuditLogEntry["IsMaintenanceHold"].ToString();
                        arrayData[7] = dtAuditLogEntry["CartColor"].ToString();

                        for (int arrayCount = 0; arrayCount < 8; arrayCount++)
                        {
                            textDetails = textDetails + "=" + arrayData[arrayCount];
                            objXponderDataWriter.Write(arrayData[arrayCount] + "       ");
                            
                            if (arrayCount == 7)
                            {
                                objXponderDataWriter.WriteLine("\n");
                            }
                        }
                    }

                    lblCartAuditLogMessage.Visible = true;
                    lblCartAuditLogMessage.Text = "Cart Audit Log Successfully \n Written to Text File.";
                    objXponderDataWriter.Close();

                }
                else
                {
                    Classes.Common.ShowMessage("No Carts are Identified");

                }

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                objXponderDataWriter.Dispose();
            }
        }
        #endregion Methods
    }
}
