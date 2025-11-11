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
    public partial class ChemicalsForm : Form
    {

        string chemicalName = string.Empty;
        int typeId =0;
        decimal cost =0;
        
        public ChemicalsForm()
        {
            InitializeComponent();
            formLoad();
        }

        private void formLoad()
        {
            this.cboChemicalType.SelectedIndex = 0;
            this.cboUnitType.SelectedIndex = 0;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(ValidateDataBeforeSave()){
            this.chemicalName = this.txtChemicalName.Text.Trim();
            this.typeId = this.cboChemicalType.SelectedIndex;
            this.cost = Convert.ToDecimal(this.txtChemicalCost.Text);

            BL.UtilityItem.InsertUpdateChemicals(chemicalName,this.typeId,this.cost);


                ClearFields();

            }
            
        }

        private bool ValidateDataBeforeSave()
        {
            if (this.cboChemicalType.SelectedIndex == 0)
            {
                MessageBox.Show("Please select chemical type");
                return false;
            }

            if (String.IsNullOrEmpty(this.txtChemicalName.Text))
            {
                MessageBox.Show("Please enter Chemical name");
                return false;
            }

            if (this.cboUnitType.SelectedIndex == 0)
            {
                MessageBox.Show("Please select Unit");
                return false;
            }

            if (Convert.ToDecimal(this.txtChemicalCost.Text) <= 0)
            {
                MessageBox.Show("Please enter cost");
            }

            return true;

            

        }


        private void ClearFields()
        {
            this.cboChemicalType.SelectedIndex = -1;
            this.cboUnitType.SelectedIndex = -1;
            this.txtChemicalName.Text = "";
            this.txtChemicalCost.Text = "0";
        }
    }
}
