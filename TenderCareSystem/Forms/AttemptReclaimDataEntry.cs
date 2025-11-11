using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class AttemptReclaimDataEntry : Form
    {
        #region variable declaration

        private string caption = string.Empty;
        private int custId;
        private int custDivId;
        //private int LinenItemId;
        //private string LinenItemCategoryName;
        private int transactionTypeId;
        OtherLinenTypeEnum otherLinenTypeName = new OtherLinenTypeEnum();
        #endregion

        public OtherLinenTypeEnum OtherLinenTypeEnum
        {
            set
            {
                this.otherLinenTypeName = value;
            }
            get
            {
                return this.otherLinenTypeName;
            }
        }


        public AttemptReclaimDataEntry(string menuname)
        {

            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
            InitializeComponent();
        }

        public AttemptReclaimDataEntry() 
        {
            InitializeComponent();
        }

        private void AttemptReclaimDataEntry_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {

            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, Enums.SelectAllEnum.Select, 0);

            this.cboLinenItems.SelectedIndex = -1;
            this.cboCustomer.SelectedIndex = 0;
            this.cboDivision.SelectedIndex = 0;

        }

        private void fillLinenItemList()
        {
            // Create a list to hold linen items
            List<Entities.LinenItemsExpectedWithName> objList =
                BL.LinenItemsExpected.LinenItemsExpectedSelectForCustomer(this.custId, this.custDivId);

            // Convert the list to a DataTable
            DataTable dtList = Classes.Common.ListToDataTable(objList);

            if (dtList.Rows[0]["Name"].ToString() == ".")
            {
                dtList.Rows.RemoveAt(0);
                // Bind the DataTable to the ComboBox
                cboLinenItems.DataSource = dtList;
                cboLinenItems.DisplayMember = "Name"; // Column name to display
                cboLinenItems.ValueMember = "ID";     // Assuming there's an "Id" column for the value

            }
            else
            {
                // Bind the DataTable to the ComboBox
                cboLinenItems.DataSource = dtList;
                cboLinenItems.DisplayMember = "Name"; // Column name to display
                cboLinenItems.ValueMember = "ID";     // Assuming there's an "Id" column for the value


            }

            // Optional: Set a default selection (if needed)
            if (cboLinenItems.Items.Count > 0)
            {
                cboLinenItems.SelectedIndex = 0; // Select the first item by default
            }
            else
            {
                cboLinenItems.SelectedIndex = -1; // Clear selection if no items exist
            }
        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.custId = Convert.ToInt32(this.cboCustomer.SelectedValue);
            this.custDivId = Convert.ToInt32(this.cboDivision.SelectedValue);

            if (this.custId > 0 && this.custDivId > 0)
            {
                fillLinenItemList();
            }
            this.dgvLinenItems.Rows.Clear();
        }

        private void txtQuantity_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and control keys (like Backspace)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Suppress the key press
            }
        }

        private void cboDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.custId = Convert.ToInt32(this.cboCustomer.SelectedValue);
            this.custDivId = Convert.ToInt32(this.cboDivision.SelectedValue);

            if (this.custId > 0 && this.custDivId > 0)
            {
                fillLinenItemList();
            }
            this.dgvLinenItems.Rows.Clear();
        }

        private bool validateDataAddRow()
        {
            // Validate Customer selection
            if (cboCustomer.SelectedIndex < 1)
            {
                MessageBox.Show("Please select a Customer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCustomer.Focus();
                return false;
            }

            // Validate Division (Cost Center) selection
            if (cboDivision.SelectedIndex < 1)
            {
                MessageBox.Show("Please select a Cost Center.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDivision.Focus();
                return false;
            }

            // Validate Linen Items selection
            if (cboLinenItems.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Linen Item.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLinenItems.Focus();
                return false;
            }

            // Validate Quantity input

            int quantity;
            try
            {
                quantity = Convert.ToInt32(txtQuantity.Text.Trim());
                if (quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid Quantity greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return false;
                }
            }
            catch
            {
                MessageBox.Show("Please enter a valid numeric Quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            //if (Convert.ToInt32(txtQuantity.Text.Trim()) <= 0)
            //{
            //    MessageBox.Show("Please enter a valid Quantity greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtQuantity.Focus();
            //    return false;
            //}


            // validate Note field

            if (txtNoteFieldForDiscards.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please enter Note", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoteFieldForDiscards.Focus();
                return false;
            }

            return true; // All validations passed
        }

        private int CalculateWeight(decimal acpw, int qty)
        {
            return Convert.ToInt32(acpw * qty);
        }

        private void btnAddItemToRow_Click(object sender, EventArgs e)
        {


            if (!validateDataAddRow())
            {
                // Provide feedback if validation fails
                //MessageBox.Show("Please ensure all fields are filled in correctly.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Retrieve selected Linen Item ID
                int linenItemId;
                if (!int.TryParse(Convert.ToString(this.cboLinenItems.SelectedValue), out linenItemId))
                {
                    MessageBox.Show("Invalid Linen Item selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Retrieve quantity
                int qty;
                if (!int.TryParse(this.txtQuantity.Text.Trim(), out qty) || qty <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity greater than 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Retrieve ACPW and Category once
                decimal acpwValue = BL.LinenItem.GetLinenItemACPWFromLinenId(linenItemId);
                string linenCategory = BL.LinenItem.GetLinenItemCategoryFromLinenId(linenItemId);

                // Calculate weight
                int weight = this.CalculateWeight(acpwValue, qty);

                // Add new row to DataGridView
                int newRowIndex = dgvLinenItems.Rows.Add();
                DataGridViewRow newRow = dgvLinenItems.Rows[newRowIndex];

                // Populate row with data
                newRow.Cells["LinenItem"].Value = this.cboLinenItems.Text;
                newRow.Cells["ItemId"].Value = linenItemId;
                newRow.Cells["LinenItemCategory"].Value = linenCategory;
                newRow.Cells["ACPW"].Value = acpwValue;
                newRow.Cells["Quantity"].Value = qty;
                newRow.Cells["Weight"].Value = weight;

                // Clear fields for the next entry
                clearFields();

                // Optionally, disable fields only after the first item is added
                this.cboDivision.Enabled = false;
                this.cboCustomer.Enabled = false;
                this.dtpSelectedDate.Enabled = false;
            }
            catch (Exception ex)
            {
                // Handle unexpected errors gracefully
                MessageBox.Show("An error occurred while adding the item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearFields()
        {
            //cboCustomer.SelectedIndex = -1;
            //cboDivision.SelectedIndex = -1;
            cboLinenItems.SelectedIndex = -1;
            txtQuantity.Clear();
            cboLinenItems.Focus();
        }

        private bool ValidateSaveData()
        {
            // Validate Customer selection
            if (cboCustomer.SelectedIndex < 1)
            {
                MessageBox.Show("Please select a Customer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCustomer.Focus();
                return false;
            }

            // Validate Division (Cost Center) selection
            if (cboDivision.SelectedIndex < 1)
            {
                MessageBox.Show("Please select a Cost Center.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDivision.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(this.txtNoteFieldForDiscards.Text))
            {
                MessageBox.Show(
                    "Please enter a Note.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtNoteFieldForDiscards.Focus();
                return false;
            }
            if (this.dgvLinenItems.RowCount == 0) // If no rows exist
            {
                MessageBox.Show("Please add items.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false; // Validation failed
            }
            else
            {
                return true;
            }


        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            if (ValidateSaveData())
            {

                this.transactionTypeId = 6;

                //Get header data and insert

                String OtherLinenItemNumber = BL.OutgoingClean.GetMaxAttemptReclaimNumber();

                DateTime selectedDate = this.dtpSelectedDate.Value;

                BL.OutgoingClean.InsertAttemptReclaimHeader(OtherLinenItemNumber, this.transactionTypeId, selectedDate, this.custId, this.custDivId, this.txtNoteFieldForDiscards.Text);

                // Insert details for each row in the DataGridView
                foreach (DataGridViewRow row in dgvLinenItems.Rows)
                {
                    if (row.Cells["ItemId"].Value != null && row.Cells["Quantity"].Value != null)
                    {
                        int itemId = Convert.ToInt32(row.Cells["ItemId"].Value);
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal weight = Convert.ToDecimal(row.Cells["Weight"].Value);
                        BL.OutgoingClean.InsertAttemptReclaimDetail(OtherLinenItemNumber, itemId, quantity, weight);
                    }
                }

                MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
            }

        }


        private void ClearFields()
        {
            //cboCustomer.SelectedIndex = -1;
            //cboDivision.SelectedIndex = -1;
            cboLinenItems.SelectedIndex = -1;
            txtQuantity.Clear();
            //Un commneted by Umesh on 15/04/2025 users are saving the same entry twice
            this.dgvLinenItems.Rows.Clear();

            this.custId = 0;
            this.custDivId = 0;
            this.transactionTypeId = 0;

            this.cboCustomer.Enabled = true;
            this.cboDivision.Enabled = true;
            this.dtpSelectedDate.Enabled = true;
            this.dtpSelectedDate.Enabled = true;

            this.txtNoteFieldForDiscards.Text = "";
        }

        private bool IsNumeric(string text)
        {
            int result;
            return int.TryParse(text, out result);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            this.cboCustomer.Enabled = true;
            this.cboDivision.Enabled = true;
            this.dtpSelectedDate.Enabled = true;
            this.dtpSelectedDate.Enabled = true;
        }

        private void dgvLinenItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 6) // Ensure a valid row index and delete column click
                {
                    if (MessageBox.Show("Delete this Item?", "Delete Item",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DeleteItemFromGrid(e.RowIndex); // Use e.RowIndex directly
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void DeleteItemFromGrid(int index)
        {
            if (index >= 0 && index < this.dgvLinenItems.Rows.Count) // Ensure valid index
            {
                this.dgvLinenItems.Rows.RemoveAt(index);
            }
        }


    }
}
