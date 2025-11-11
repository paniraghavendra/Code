using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using TenderCareSystem.BL;

namespace TenderCareSystem.Forms
{
    public partial class PrinterSelectionForm : Form
    {
        #region Variables

        public string PrinterName
        {
            get
            {
                return this.printerName;
            }
            set
            {
                this.printerName = value;
            }
        }
        private string printerName;

        #endregion Variables

        #region FormLifeCycle
        public PrinterSelectionForm()
        {
            InitializeComponent();
        }
        #endregion FormLifeCycle

        /// <summary>
        /// Written By: Ravi K    Date: 06th Jun 2013
        /// Remarks: To show the Dilog box with the list of printers 
        ///          connected to the system.
        /// </summary>
        /// <param name="strPrinterName"></param>
        /// <param name="printerType"></param>
        /// <returns></returns>
        public string ShowDialog(string strPrinterName, PrinterTypeEnum printerType)
        {
            //Get all printer list 
            this.GetAllAvailablePrinters(printerType);

            if (VC.ToInt32(this.lstPrinters.Items.Count) > 0)
            {
                //Select Default entry 
                this.lstPrinters.SelectedIndex = 0;

                for (int intIndex = 0; intIndex < this.lstPrinters.Items.Count; intIndex++)
                {
                    if (strPrinterName != String.Empty && VC.ToString(this.lstPrinters.Items[intIndex]) == strPrinterName)
                    {
                        this.lstPrinters.SelectedItem = strPrinterName;
                        break;
                    }
                }
            }

            this.ShowDialog();
            return this.PrinterName;
        }

        /// <summary>
        /// Written By: Ravi K  Date: 06th Jun 2013
        /// Remarks: Function gets the online printers
        ///          and picks up the selected printer
        /// </summary>
        /// <param name="strPrinterName"></param>
        /// <returns></returns>
        public string ShowDialog(string strPrinterName)
        {
            this.GetAvailablePrinters();
            if (this.lstPrinters.Items.Count > 0)
            {
                if (strPrinterName != String.Empty)
                {
                    this.lstPrinters.SelectedItem = strPrinterName;
                }
                else
                {
                    this.lstPrinters.SelectedIndex = 0;
                }
                strPrinterName = VC.ToString(this.lstPrinters.SelectedItem);
            }
            this.ShowDialog();
            return this.PrinterName;
        }
        /// <summary>
        /// Written By: Ravi K    Date: 06th Jun 2013
        /// Remarks: Function searches and fetches all the printers
        ///          available.
        /// </summary>
        /// <param name="printerType"></param>
        private void GetAllAvailablePrinters(PrinterTypeEnum printerType)
        {
            int printableWidth;
            printableWidth = 0;

            switch (printerType)
            {
                case PrinterTypeEnum.Receipt:
                    printableWidth = 290;
                    lblAvblPrintersCaption.Text = lblAvblPrintersCaption.Text + "Receipt";
                    break;
                case PrinterTypeEnum.A4:
                    printableWidth = 825;
                    lblAvblPrintersCaption.Text = lblAvblPrintersCaption.Text + "Sheet";
                    break;
            }

            //Clear all Printers from list
            lstPrinters.Items.Clear();

            foreach (String printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                PrintDialog printReceipt = new PrintDialog();
                printReceipt.PrinterSettings.PrinterName = printer;
                
                if (IsValueInRange(printableWidth, 25, 
                    printReceipt.PrinterSettings.DefaultPageSettings.PrintableArea.Width))
                {
                    lstPrinters.Items.Add(printer.ToString());
                }
            }
        }

        /// <summary>
        /// Written By: Ravi k      Date: 06th Jun 2013
        /// Remarks: gets only the printers that are avbl. online
        /// </summary>
        private void GetAvailablePrinters()
        {
            foreach (String printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                lstPrinters.Items.Add(printer.ToString());
                PrintDialog printReceipt = new PrintDialog();
                printReceipt.PrinterSettings.PrinterName = printer;
            }
        }
        /// <summary>
        /// Written By: Ravi K    Date: 06th Jun 2013
        /// </summary>
        /// <param name="approxMean"></param>
        /// <param name="margin"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool IsValueInRange(float approxMean, float margin, float value)
        {

            return true;
            //if (value <= approxMean + margin && value >= approxMean - margin)
            //{
            //    return true;
            //}
            //else
            //{
            //    return false;
            //}
        }

        /// <summary>
        /// Written By: Ravi K      Date:06th Jun 2013
        /// Remarks:    Validates if any printers are connected and
        ///             fetches the name of the printer.
        /// </summary>
        private void SelectPrinter()
        {
            if (VC.ToInt32(this.lstPrinters.Items.Count) > 0)
            {
                this.PrinterName = VC.ToString(lstPrinters.SelectedItem);
            }
        }

        #region List Box Related Events

        private void lstPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.SelectPrinter();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void lstPrinters_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                this.SelectPrinter();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                this.SelectPrinter();
                this.DialogResult = DialogResult.OK;
                this.Close();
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
                this.DialogResult = DialogResult.Cancel;
                this.PrinterName = String.Empty;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion

        #region Form Events

        private void PrinterSelectionForm_Load(object sender, EventArgs e)
        {
            
        }
        

        private void PrinterSelectionForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion Form Events

    }
}
