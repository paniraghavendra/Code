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
    public partial class NewLinenEditorForm : Form
    {

        //private int custId;
        //private int divisionId;
        //private int palletType;
        //private DialogResult drResult;


        private DataTable dtDatatable = new DataTable();

        public NewLinenEditorForm()
        {
            InitializeComponent();
        }  

        public NewLinenEditorForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }


        private void NewLinenEditorForm_Load(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(
                this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.CustomerDivision.FillDivisionCombobox(
                this.cboDivision, true, Enums.SelectAllEnum.Select);
        }

        private void btnAddCarton_Click(object sender, EventArgs e)
        {
            NewLinenItemDialogForm objDialog = new NewLinenItemDialogForm
            {
                CostCenter = Convert.ToInt32(this.cboDivision.SelectedValue),
                CustId = Convert.ToInt32(this.cboCustomer.SelectedValue)
            };

            DialogResult drResult = objDialog.ShowDialog();

            // Check the dialog result
            if (drResult == DialogResult.OK)
            {
                // Retrieve the data from the dialog form after it is closed
                int costCenter = objDialog.CostCenter;
                int custId = objDialog.CustId;
                int quantity = objDialog.Quantity;
                int grosswt = objDialog.GrossWt;
                int netWt = objDialog.NetWt;
                int manufacturerId = objDialog.ManufacturerId;
                string linenItem = objDialog.LinenItemId;
                string linenitemcategory = objDialog.LinenItemCategoryId;
                string cartontype = objDialog.CartonType;
                string cartonId = objDialog.CartonId;

                dgvNewLinenItems.Rows.Add(cartontype, grosswt, linenitemcategory, linenItem);
            }

            //if (objDialog.ShowDialog() == DialogResult.OK)
            //{
            //    // Retrieve the data from the dialog form after it is closed
            //    int costCenter = objDialog.CostCenter;
            //    int custId = objDialog.CustId;
                
            //    int quantity = objDialog.Quantity;
            //    int grosswt = objDialog.GrossWt;
            //    int netWt = objDialog.NetWt;
            //    int manufacturerId = objDialog.ManufacturerId;
            //    int linenItem = objDialog.LinenItemId;
            //    int linenitemcategory = objDialog.LinenItemCategoryId;
            //    string cartontype = objDialog.CartonType;
            //    string cartonId = objDialog.CartonId;
            //    // Perform the required operations with the retrieved data

            //    this.drResult = objDialog.DrResult;

            //    dgvNewLinenItems.Rows.Add(cartontype, grosswt, linenitemcategory, linenItem);
            //}            
            //else
            //{
            //    MessageBox.Show("Operation was canceled.");
            //}
        }



    }
}
