using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class OtherItemsEditorForm : Form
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

        public OtherItemsEditorForm()
        {
            InitializeComponent();
        }

        public OtherItemsEditorForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            //this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }

        private void OtherItemsEditorForm_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {
            this.Text = Classes.Common.FormCaption(this.caption);

            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, Enums.SelectAllEnum.Select, 0);

            this.cboLinenItems.SelectedIndex = -1;
            this.cboCustomer.SelectedIndex = 0;
            this.cboDivision.SelectedIndex = 0;




            //this.rdo_Missfolds.Checked = true;

            //Handling the radio uttons dynamically based on menu selection

            if (this.OtherLinenTypeEnum == Enums.OtherLinenTypeEnum.Discards)
            {
                this.rdo_Missfolds.Visible = false;
                this.rdo_Stains.Visible = false;
                this.lblNoteFieldForDiscards.Visible = true;
                this.txtNoteFieldForDiscards.Visible = true;
                this.lblMandatoryNote.Visible = true;
                this.rdo_Discards.Checked = true;
                this.rdo_NewLinen.Visible = false;
                this.Text = this.Text + "\\Discards Data Entry";
            }
            else if (this.OtherLinenTypeEnum == Enums.OtherLinenTypeEnum.CustomerDiscards)
            {
                this.rdo_Missfolds.Visible = false;
                this.rdo_Stains.Visible = false;
                this.lblNoteFieldForDiscards.Visible = true;
                this.txtNoteFieldForDiscards.Visible = true;
                this.lblMandatoryNote.Visible = true;
                this.rdo_Discards.Checked = true;
                this.rdo_NewLinen.Visible = false;
                this.Text = this.Text + "\\Customer Discards Data Entry";
            }
            else if (this.otherLinenTypeName == Enums.OtherLinenTypeEnum.NewLinen)
            {
                this.rdo_Missfolds.Visible = false;
                this.rdo_Stains.Visible = false;
                this.lblNoteFieldForDiscards.Visible = true;
                this.lblMandatoryNote.Visible = true;
                this.rdo_Discards.Visible = false;
                this.rdo_NewLinen.Visible = true;
                this.rdo_NewLinen.Checked = true;
                this.Text = this.Text +  "\\New Linen";

            }
            else
            {
                this.rdo_Discards.Visible = false;
                this.lblNoteFieldForDiscards.Visible = false;
                this.txtNoteFieldForDiscards.Visible = false;
                this.lblMandatoryNote.Visible = false;
                this.rdo_Missfolds.Checked = true;
                this.rdo_NewLinen.Visible = false;
                this.Text = this.Text + "\\Rewash Data Entry By Item";
            }

            UpdateRadioButtons();

        }

        private void AdjustRadioButtonPositions()
        {
            // Get the list of visible radio buttons
            List<RadioButton> visibleRadioButtons = new List<RadioButton>();

            if (rdo_Missfolds.Visible)
            {
                visibleRadioButtons.Add(rdo_Missfolds);
            }
            if (rdo_Stains.Visible)
            {
                visibleRadioButtons.Add(rdo_Stains);
            }
            if (rdo_Discards.Visible)
            {
                visibleRadioButtons.Add(rdo_Discards);
            }
            if (rdo_NewLinen.Visible)
            {
                visibleRadioButtons.Add(rdo_NewLinen);
            }

            if (visibleRadioButtons.Count == 0) return; // No buttons to adjust

            int groupBoxWidth = groupBox_TransactionType.Width;
            int groupBoxHeight = groupBox_TransactionType.Height;

            if (visibleRadioButtons.Count == 1)
            {
                // Center a single button
                RadioButton rb = visibleRadioButtons[0];
                rb.Location = new Point((groupBoxWidth - rb.Width) / 2, (groupBoxHeight - rb.Height) / 2);
            }
            else if (visibleRadioButtons.Count == 2)
            {
                // Position two buttons side by side near the center
                int totalWidth = visibleRadioButtons[0].Width + visibleRadioButtons[1].Width + 10; // Add spacing between buttons
                int startingX = (groupBoxWidth - totalWidth) / 2; // Start position to center both buttons
                int centerY = (groupBoxHeight - visibleRadioButtons[0].Height) / 2; // Vertically center

                // Position the buttons horizontally
                visibleRadioButtons[0].Location = new Point(startingX, centerY);
                visibleRadioButtons[1].Location = new Point(startingX + visibleRadioButtons[0].Width + 10, centerY); // Add spacing
            }
            else
            {
                // Default: Vertically align multiple buttons (3 or more)
                int totalHeight = visibleRadioButtons.Sum(rb => rb.Height) + (visibleRadioButtons.Count - 1) * 5;
                int startingY = (groupBoxHeight - totalHeight) / 2;

                foreach (RadioButton rb in visibleRadioButtons)
                {
                    rb.Location = new Point((groupBoxWidth - rb.Width) / 2, startingY);
                    startingY += rb.Height + 5; // Add vertical spacing
                }
            }
        }

        private void UpdateRadioButtons()
        {
            if (this.OtherLinenTypeEnum == Enums.OtherLinenTypeEnum.Discards)
            {
                this.rdo_Missfolds.Visible = false;
                this.rdo_Stains.Visible = false;
                this.rdo_NewLinen.Visible = false;
            }
            else if (this.OtherLinenTypeEnum == Enums.OtherLinenTypeEnum.CustomerDiscards)
            {
                this.rdo_Missfolds.Visible = false;
                this.rdo_Stains.Visible = false;
                this.rdo_NewLinen.Visible = false;
            }
            else if (this.otherLinenTypeName == Enums.OtherLinenTypeEnum.NewLinen)
            {
                this.rdo_Missfolds.Visible = false;
                this.rdo_Stains.Visible = false;
                this.rdo_Discards.Visible = false;
            }
            else
            {
                this.rdo_Discards.Visible = false;
                this.rdo_NewLinen.Visible = false;
            }

            // Adjust positions dynamically after updating visibility
            AdjustRadioButtonPositions();
        }


        private void fillLinenItemList()
        {
            // Create a list to hold linen items
            List<Entities.LinenItemsExpectedWithName> objList =
                BL.LinenItemsExpected.LinenItemsExpectedSelectForCustomer(this.custId, this.custDivId);


    

            // Convert the list to a DataTable
            DataTable dtList = Classes.Common.ListToDataTable(objList);
            if (dtList != null && dtList.Rows.Count>0)
            {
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

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and control keys (like Backspace)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Suppress the key press
            }
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            //this.custId = Convert.ToInt32(this.cboCustomer.SelectedValue);
            //this.custDivId = Convert.ToInt32(this.cboDivision.SelectedValue);
        }

        private void cboDivision_SelectedIndexChanged(object sender, EventArgs e)
        {
            //this.custId = Convert.ToInt32(this.cboCustomer.SelectedValue);
            //this.custDivId = Convert.ToInt32(this.cboDivision.SelectedValue);
        }

        private void cboLinenItems_Click(object sender, EventArgs e)
        {
            //fillLinenItemList();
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

            if (this.otherLinenTypeName == Enums.OtherLinenTypeEnum.Discards || this.otherLinenTypeName == Enums.OtherLinenTypeEnum.NewLinen || this.otherLinenTypeName == Enums.OtherLinenTypeEnum.CustomerDiscards)
            {
                if (txtNoteFieldForDiscards.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Please enter Note", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNoteFieldForDiscards.Focus();
                    return false;
                }
            }
            //if (Convert.ToInt32(txtQuantity.Text.ToString()) <= 0)
            //{
            //    MessageBox.Show("Please enter a valid Quantity greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtQuantity.Focus();
            //    return false;
            //}
        
            return true; // All validations passed
        }

        private int CalculateWeight(decimal acpw, int qty)
        {
            return Convert.ToInt32(acpw * qty);
        }

        private void btnAddItemToRow_Click(object sender, EventArgs e)
        {
            if (validateDataAddRow())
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
                // Logic to add the item to the row

                // Retrieve ACPW and Category once
                decimal acpwValue = BL.LinenItem.GetLinenItemACPWFromLinenId(linenItemId);
                string linenCategory = BL.LinenItem.GetLinenItemCategoryFromLinenId(linenItemId);

                // Calculate weight
                int weight = this.CalculateWeight(acpwValue, qty);

                // Logic to add the item to the DataGridView
                int newRowIndex = dgvLinenItems.Rows.Add(); // Add a new row and get its index
                DataGridViewRow newRow = dgvLinenItems.Rows[newRowIndex];



                // Populate the new row with data
                newRow.Cells["LinenItem"].Value = this.cboLinenItems.Text;
                newRow.Cells["ItemId"].Value = linenItemId;
                newRow.Cells["LinenItemCategory"].Value = linenCategory;
                newRow.Cells["ACPW"].Value = acpwValue;
                newRow.Cells["Quantity"].Value = qty;
                newRow.Cells["Weight"].Value = weight;

                // Optionally clear/reset fields after adding
                clearFields();

                this.cboDivision.Enabled = false;
                this.cboCustomer.Enabled = false;
                this.dtpSelectedDate.Enabled = false;
            }
            else
            {
                // Validation failed, return early
                return;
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

        private void cboLinenItems_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // Ensure the selected item exists and retrieve its data
            //if (cboLinenItems.SelectedItem != null)
            //{
            //    // Cast the selected item to a DataRowView if the DataSource is a DataTable
            //    DataRowView selectedRow = cboLinenItems.SelectedItem as DataRowView;

            //    if (selectedRow != null)
            //    {
            //        // Extract the value of the LinenItemCategory column
            //        this.LinenItemCategoryName = selectedRow["LinenItemCategory"].ToString();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Unable to retrieve the Linen Item Category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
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

            if (this.rdo_Discards.Visible && string.IsNullOrWhiteSpace(this.txtNoteFieldForDiscards.Text))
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

                if (this.OtherLinenTypeEnum == Enums.OtherLinenTypeEnum.CustomerDiscards)
                {
                    this.transactionTypeId = 7;
                }
                else if(rdo_Missfolds.Checked){
                    this.transactionTypeId =1;
                }
                else if(rdo_Stains.Checked){
                    this.transactionTypeId =2;
                }
                else if(rdo_Discards.Checked){
                    this.transactionTypeId =3;
                }
                else if (rdo_NewLinen.Checked)
                {
                    this.transactionTypeId = 4;
                }


                //Get header data and insert

                String OtherLinenItemNumber = BL.OutgoingClean.GetMaxOtherItemLinenNumber();

                DateTime selectedDate = this.dtpSelectedDate.Value;

                BL.OutgoingClean.InsertOtherLinenItemHeader(OtherLinenItemNumber, this.transactionTypeId, selectedDate, this.custId, this.custDivId, this.txtNoteFieldForDiscards.Text);

                // Insert details for each row in the DataGridView
                foreach (DataGridViewRow row in dgvLinenItems.Rows)
                {
                    if (row.Cells["ItemId"].Value != null && row.Cells["Quantity"].Value != null)
                    {
                        int itemId = Convert.ToInt32(row.Cells["ItemId"].Value);
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal netWeight = Convert.ToDecimal(row.Cells["Weight"].Value);

                        BL.OutgoingClean.InsertOtherLinenItemDetail(OtherLinenItemNumber, itemId, quantity, netWeight);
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
            this.dgvLinenItems.Rows.Clear();

            //this.custId = 0;
            //this.custDivId = 0;
            this.transactionTypeId = 0;

            this.cboCustomer.Enabled = true;
            this.cboDivision.Enabled = true;
            this.dtpSelectedDate.Enabled = true;

            if (this.otherLinenTypeName == Enums.OtherLinenTypeEnum.Discards || this.otherLinenTypeName == Enums.OtherLinenTypeEnum.NewLinen || this.otherLinenTypeName == Enums.OtherLinenTypeEnum.CustomerDiscards)
            {
                txtNoteFieldForDiscards.Text = "";
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            //ClearFields();
            cboCustomer.SelectedIndex = -1;
            cboDivision.SelectedIndex = -1;
            cboLinenItems.SelectedIndex = -1;
            txtQuantity.Clear();
            this.dgvLinenItems.Rows.Clear();

            if (this.otherLinenTypeName == Enums.OtherLinenTypeEnum.Discards || this.otherLinenTypeName == Enums.OtherLinenTypeEnum.NewLinen || this.otherLinenTypeName == Enums.OtherLinenTypeEnum.CustomerDiscards)
            {
                txtNoteFieldForDiscards.Text = "";
            }

            this.custId = 0;
            this.custDivId = 0;
            this.transactionTypeId = 0;
            this.cboCustomer.Enabled = true;
            this.cboDivision.Enabled = true;
            this.dtpSelectedDate.Enabled = true;
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            // Validate the current text in the TextBox
            //if (!IsNumeric(txtQuantity.Text))
            //{
            //    MessageBox.Show("Only numeric values are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtQuantity.Text = ""; // Clear invalid input
            //}
        }

        private bool IsNumeric(string text)
        {
            int result;
            return int.TryParse(text, out result);
        }

        private void txtQuantity_DragDrop(object sender, DragEventArgs e)
        {
            //e.Effect = DragDropEffects.None; // Prevent drag-and-drop into the TextBox

        }

        private void txtQuantity_DragEnter(object sender, DragEventArgs e)
        {
            //e.Effect = DragDropEffects.None; // Prevent drag-and-drop into the TextBox

        }

        private void txtQuantity_KeyDown(object sender, KeyEventArgs e)
        {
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

     



        //this.objOutgoingClean.OutgoingCleanNumber = BL.OutgoingClean.GetNextOutgoingCleanNumber();
    }
}
