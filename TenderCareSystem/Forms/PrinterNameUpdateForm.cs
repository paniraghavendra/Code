using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    public partial class PrinterNameUpdateForm : Form
    {
        private int Id { get; set; }
        private string ComputerName { get; set; }
        private string SystemPrinterName { get; set; }

        public PrinterNameUpdateForm()
        {
            InitializeComponent();
        }
        public PrinterNameUpdateForm(int Id,string ComputerName,string SystemPrinterName)
        {
            InitializeComponent();
            this.Id = Id;
            this.ComputerName = ComputerName;
            this.SystemPrinterName = SystemPrinterName;
        }
        private void PrinterNameUpdateForm_Load(object sender, EventArgs e)
        {
            this.SystemPrinterNameLbl.Text= SystemPrinterName;
            this.ComputerNameLbl.Text = ComputerName;
        }

        private void ClosePrinterUpdateFormBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SavePrinterNameBtn_Click(object sender, EventArgs e)
        {

        }
    }
}
