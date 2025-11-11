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
    public partial class NewLinenItemDialogForm : Form
    {

        private int custId;
        private int costcentreId;
        private DialogResult drResult;

        private int manufacturerId = 0;
        private string cartonId;
        private string cartonType = string.Empty;
        private int Qty = 0;
        private int grossWt = 0;
        private string linenItemCategoryId = string.Empty;
        private string linenItemId = string.Empty;
        private int netWt = 0;


        public DialogResult DrResult
        {
            set
            {
                this.drResult = value;
            }
            get
            {
                return this.drResult;
            }
        }

        public int NetWt
        {
            get
            {
                return this.netWt;
            }
            set
            {
                this.netWt = value;
            }
        }
        public string LinenItemId
        {
            get
            {
                return this.linenItemId;
            }
            set
            {
                this.linenItemId = value;
            }
        }

        public string LinenItemCategoryId
        {
            get
            {
                return this.linenItemCategoryId;
            }
            set
            {
                this.linenItemCategoryId = value;
            }
        }
        public int GrossWt
        {
            get
            {
                return this.grossWt;
            }
            set
            {
                this.grossWt = value;
            }
        }
        public int Quantity
        {
            get
            {
                return this.Qty;
            }
            set
            {
                this.Qty = value;
            }
        }

        public string CartonType
        {
            get
            {
                return this.cartonType;
            }
            set
            {
                this.cartonType = value;
            }
        }
        public string CartonId
        {
            get
            {
                return this.cartonId;
            }
            set
            {
                this.cartonId = value;
            }
        }
        public int ManufacturerId
        {
            get
            {
                return this.manufacturerId;
            }
            set
            {
                this.manufacturerId = value;
            }
        }

        public int CustId
        {
            get
            {
                return this.custId;
            }
            set
            {
                this.custId = value;
            }
        }

        public int CostCenter
        {
            get
            {
                return this.costcentreId;
            }
            set
            {
                this.costcentreId = value;
            }
        }
        public NewLinenItemDialogForm()
        {
            InitializeComponent();
        }

        public NewLinenItemDialogForm(int costCenter, int custId)
        {
            InitializeComponent();
            this.costcentreId = costCenter;
            this.custId = custId;
        }

        private void setValues()
        {

            this.manufacturerId = Convert.ToInt32(this.cbo_manufacturer.SelectedIndex);
            this.cartonId = txtCartonId.Text;
            this.cartonType = this.cboCartonType.Text;
            this.Qty = Convert.ToInt32(txtQty.Text);
            this.grossWt = Convert.ToInt32(txtgrossWt.Text);
            this.netWt = Convert.ToInt32(txtNetWeight.Text);
            this.linenItemCategoryId = this.cboLinenItemCategory.Text;
            this.linenItemId = this.cboLinenItem.Text;

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void NewLinenItemDialogForm_Load(object sender, EventArgs e)
        {   
            
            BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                       , true, Enums.SelectAllEnum.All
                       , Convert.ToInt32(this.costcentreId));

            int linenItemCategoryId = Convert.ToInt32(this.cboLinenItemCategory.SelectedValue);
            BL.LinenItem.FillLinenItemComboboxForSelected(
                        this.cboLinenItem, true, Enums.SelectAllEnum.All
                        , this.custId, this.costcentreId, linenItemCategoryId, 1);
        }

        private bool ValidateForm()
        {
            bool flag = true;
            if (Convert.ToInt32(cbo_manufacturer.SelectedValue) == -1)
            {
                MessageBox.Show("Please select manufacturer");
                return false ;
            }
            if (Convert.ToInt32(cboCartonType.SelectedValue) == -1)
            {
                MessageBox.Show("Please select carton type");
                return false; 
            }
            if (Convert.ToInt32(cboLinenItem.SelectedValue) == -1)
            {
                MessageBox.Show("Please select Linen item");
                return false;
            }
            if (Convert.ToInt32(cboLinenItemCategory.SelectedValue) == 0)
            {
                MessageBox.Show("Please select Linen item category");
                return false;
            }

            if (txtgrossWt.Text == "")
            {
                MessageBox.Show("Please enter gross weight");
                return false;

            }

            if (txtNetWeight.Text == "")
            {
                MessageBox.Show("Please enter net weight");
                return false;

            }
            if (txtQty.Text == "")
            {
                MessageBox.Show("Please enter Quantity");
                return false;

            }
            return flag;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {

            //if (ValidateForm())
            //{
            //    setValues();

            //    this.drResult = DialogResult.OK;
            //    MessageBox.Show("Carton added successfully");

            //    this.Close();
            //}

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                setValues();

                this.DialogResult = DialogResult.OK;
                //MessageBox.Show("Carton added successfully");

                this.Close();
            }
        }
    }
}
