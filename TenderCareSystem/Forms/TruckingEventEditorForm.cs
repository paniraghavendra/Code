using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class TruckingEventEditorForm : Form
    {

        #region Private variables
        int custId;
        int custDivId;
        int driverId;
        int TruckNumber;
        int dtTimeHrs;
        int dtTimeMins;
        int helperId;
        int missionTypeId;
        DateTime DepertureDate; 
        string note = string.Empty;
        TruckEventTypesEnum truckEventenum = TruckEventTypesEnum.check_in;
        string menuName = string.Empty;

        #endregion
        
        public TruckingEventEditorForm()
        {
            InitializeComponent();
        }

        public TruckingEventEditorForm(string menuname)
        {
            InitializeComponent();
        }
        public TruckingEventEditorForm(string menuname, TruckEventTypesEnum truckeventType)
        {
            InitializeComponent();
            truckEventenum = truckeventType;
            this.menuName = menuname;
            //this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }
        private void TruckingEventEditorForm_Load(object sender, EventArgs e)
        {
            this.FillComboTruckNumber();
            this.FillComboes();
            DateTime now = DateTime.Now;

            //set H dropdown.

            this.cboDepartureTimeHrs.SelectedItem = now.Hour.ToString("D2");

            //Round minutes to nearest current value.
            int roundedMins = (int)(Math.Round(now.Minute / 15.0) * 15) % 60;
            this.cboDepartureTimeMins.SelectedItem = roundedMins.ToString("D2");


            if (truckEventenum == TruckEventTypesEnum.check_in)
            {
                this.lblTime.Text = "Check-In Time";
                this.customLabel8.Text = "Check-In Date";
                this.Text = Classes.Common.FormCaption(this.menuName + "\\" + "Check-In Truck");
            }
            else if (truckEventenum == TruckEventTypesEnum.check_out)
            {
                this.lblTime.Text = "Check-Out Time";
                this.customLabel8.Text = "Check-Out Date";
                this.Text = Classes.Common.FormCaption(this.menuName + "\\" + "Check-Out Truck");
            }
            else
            {
                this.lblTime.Text = "Check-In Time";
                this.customLabel8.Text = "Check-In Date";
                this.Text = Classes.Common.FormCaption(this.menuName + "\\" + "Check-In Truck");
            }
        }

        private void FillComboTruckNumber()
        {
            string sApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            using (StreamReader sr = File.OpenText(sApplicationPath + "\\Truck Numbers.txt"))
            {
                cboTruckNumber.Items.Add("<Select>");
                string s = String.Empty;
                while ((s = sr.ReadLine()) != null)
                {
                    cboTruckNumber.Items.Add(s);
                }
            }
            if (cboTruckNumber.Items.Count > 0)
                cboTruckNumber.SelectedIndex = 0;
        }

        /// <summary>
        /// Function fills comboboxes and sets selected indexes for them
        /// Created By  : Umesh W.    Date : 12-Feb-2025
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillComboes()
        {
            // Set combobox selected indexes for predefined comboes
            this.cboDepartureTimeHrs.SelectedIndex = 0;
            this.cboDepartureTimeMins.SelectedIndex = 0;

            // Fill comboboes programatically
            FillCustomerComboboxWithTenderCare(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);
            BL.User.FillUserComboboxForHelper(this.cboHelper, true, Enums.SelectAllEnum.Select);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, Enums.SelectAllEnum.Select, 0);

            LoadMissionTypesComboBox();

        }

        public static CustomControls.CustomComboBox FillCustomerComboboxWithTenderCare(
          CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = BL.Customer.CustomerSelect();

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                DataTable dtCustomer = new DataTable();
                dtCustomer.Columns.Add("ID");
                dtCustomer.Columns.Add("DeliverToName");

                int i = 1;
                foreach (Entities.Customer value in objCustomer)
                {
                    if ((value.DeliverToName != null) &&
                        (value.DeliverToName.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtCustomer.NewRow();

                        dtRow["ID"] = value.ID;
                        dtRow["DeliverToName"] = value.DeliverToName;
                        dtCustomer.Rows.Add(dtRow);

                        i++;
                    }
                }

                if (needFirstRecord)
                {

                    DataRow row = dtCustomer.NewRow();

                    row["ID"] = 0;
                    row["DeliverToName"] = "<" + VC.ToString(val) + ">";

                    dtCustomer.Rows.InsertAt(row, 0);

                    //DataRow row = dtCustomer.NewRow();

                    //row["ID"] = 0;
                    //row["DeliverToName"] = "<" + VC.ToString(val) + ">";

                    //dtCustomer.Rows.InsertAt(row, 0);




                    DataRow row1 = dtCustomer.NewRow();

                   

                    row1["ID"] = 997;
                    row1["DeliverToName"] = "<TCL Chicago>";

                    dtCustomer.Rows.InsertAt(row1, 1);


                    row1 = dtCustomer.NewRow();

                    row1["ID"] = 998;
                    row1["DeliverToName"] = "<TCL Northfield>";

                    dtCustomer.Rows.InsertAt(row1, 2);


                    row1 = dtCustomer.NewRow();

                    row1["ID"] = 999;
                    row1["DeliverToName"] = "<ExternalLocation>";

                    dtCustomer.Rows.InsertAt(row1, 3);


                }

                if ((dtCustomer != null) && (dtCustomer.Rows.Count > 0))
                {
                    cbox.DataSource = dtCustomer;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "DeliverToName";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }
            }

            return cbox;
        }

        // Load enum values into ComboBox
        private void LoadMissionTypesComboBox()
        {
            var missionTypes = Enum.GetValues(typeof(Enums.TruckEventMissionTypesEnum))
         .Cast<Enums.TruckEventMissionTypesEnum>()
         .Select(e => new { ID = (int)e, Name = GetEnumDescription(e) })
         .ToList();

            // Insert "<Select Type>" at the first position
            missionTypes.Insert(0, new { ID = 0, Name = "<Select Event Type>" });

            cbo_missiontypes.DataSource = missionTypes;
            cbo_missiontypes.DisplayMember = "Name";  // Show description in ComboBox
            cbo_missiontypes.ValueMember = "ID";  // Store numeric ID as value
        }

        // Method to get the description or fallback to the name
        private string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));

            if (attribute != null)
            {
                return attribute.Description;  // Return the friendly name if available
            }
            else
            {
                return value.ToString();  // Otherwise, return the enum name
            }
        }

    
         /// <summary>
        /// Function validates form input
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateData()
        {
            if (this.driverId <= 0)
            {
                Common.ShowMessage("Please select a driver.");
                this.cboDriver.Select();
                return false;
            }

            if (this.cboTruckNumber.SelectedIndex <= 0 ||
                string.IsNullOrEmpty(this.cboTruckNumber.GetItemText(this.cboTruckNumber.SelectedItem)))
            {
                Common.ShowMessage("Please select or enter a Truck Number.");
                this.cboTruckNumber.Select();
                return false;
            }

            if (this.dtTimeHrs < 0)
            {
                Common.ShowMessage("Please select Time Hrs.");
                this.cboDepartureTimeHrs.Select();
                return false;
            }

            if (this.custId <= 0)
            {
                Common.ShowMessage("Please select a Destination.");
                this.cboCustomer.Select();
                return false;

            }

            if (this.missionTypeId <= 0)
            {
                Common.ShowMessage("Please select a Mission Type.");
                this.cbo_missiontypes.Select();
                return false;
            }

            return true;
        }



        private void SetValues()
        {
            this.custId = VC.ToInt32(this.cboCustomer.SelectedValue);
            this.custDivId = VC.ToInt32(this.cboDivision.SelectedValue);
            
            this.TruckNumber = Convert.ToString(this.cboTruckNumber.SelectedItem) == "<Select>"
            ? 0
            : VC.ToInt32(Convert.ToString(this.cboTruckNumber.SelectedItem));

            this.driverId = VC.ToInt32(this.cboDriver.SelectedValue);
            this.helperId = VC.ToInt32(this.cboHelper.SelectedValue);
            this.missionTypeId = VC.ToInt32(this.cbo_missiontypes.SelectedValue);
            this.dtTimeHrs = VC.ToInt32(this.cboDepartureTimeHrs.SelectedItem);
            this.dtTimeMins = VC.ToInt32(this.cboDepartureTimeMins.SelectedItem);
            this.note = this.txtNoteField.Text;
            this.DepertureDate = this.customDateTimePicker1.Value;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.SetValues();

            if (ValidateData())
            {
                SaveData();
            }
        }


        private void SaveData()
        {

            BL.Common.InsertTruckingEventData(
                 this.custId,
                 this.custDivId,
                 this.driverId,
                 this.TruckNumber,
                 this.dtTimeHrs,
                 this.dtTimeMins,
                 this.DepertureDate,
                 this.helperId,
                 this.missionTypeId,
                 this.note,
                 (int)this.truckEventenum // Convert enum to int
             );
            MessageBox.Show("Event Saved successfully");

            this.ResetControls();

            this.Close();
        }

        private void ResetControls()
        {
            this.cbo_missiontypes.SelectedIndex = -1;
            this.cboCustomer.SelectedIndex = -1;
            this.cboDepartureTimeHrs.SelectedIndex = 0;
            this.cboDepartureTimeMins.SelectedIndex = 0;
            this.cboDivision.SelectedIndex = 0;
            this.cboDriver.SelectedIndex = 0;
            this.cboHelper.SelectedIndex = 0;
            this.cboTruckNumber.SelectedIndex = 0;
            this.txtNoteField.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetControls();
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(this.cboCustomer.SelectedValue.ToString()=="998")
            {

            }
        }
    }
}
