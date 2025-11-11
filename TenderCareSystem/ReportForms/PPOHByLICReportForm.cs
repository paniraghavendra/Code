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
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class PPOHByLICReportForm : Form
    {
        private DateTime selectedDate;
        private DateTime toDate;
        //private DateTime NextDate;
        private List<Entities.LinenItemCategory> objFilteredListItemCategories = new List<Entities.LinenItemCategory>();

        public PPOHByLICReportForm()
        {
            InitializeComponent();
        }

        public PPOHByLICReportForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.selectedDate = this.dtpSelectDate.Value;
            this.toDate = this.dtpToDate.Value;

            #region DataTable definition

            DataTable dtFinalDataRooms = new DataTable();
            DataTable dtFinalDataFandB = new DataTable();
            DataTable dtFinalDataSpa = new DataTable();

            dtFinalDataRooms.Columns.Add("CustomerDivisionID");
            dtFinalDataRooms.Columns.Add("Division");
            dtFinalDataRooms.Columns.Add("NetWeight");
            dtFinalDataRooms.Columns.Add("LinenItemCategoryID");
            dtFinalDataRooms.Columns.Add("LinenItemCategory");


            dtFinalDataFandB.Columns.Add("CustomerDivisionID");
            dtFinalDataFandB.Columns.Add("Division");
            dtFinalDataFandB.Columns.Add("NetWeight");
            dtFinalDataFandB.Columns.Add("LinenItemCategoryID");
            dtFinalDataFandB.Columns.Add("LinenItemCategory");


            dtFinalDataSpa.Columns.Add("CustomerDivisionID");
            dtFinalDataSpa.Columns.Add("Division");
            dtFinalDataSpa.Columns.Add("NetWeight");
            dtFinalDataSpa.Columns.Add("LinenItemCategoryID");
            dtFinalDataSpa.Columns.Add("LinenItemCategory");


            #endregion


            #region prepare data for report

            TimeSpan newTime = new TimeSpan(05, 0, 0);
            DateTime selectedFromDate = this.selectedDate.Date + newTime;
            DateTime selectedToDate = this.toDate.Date + newTime;
            //currentDateTime = currentDateTime.Date + newTime;

            //string datetime1 = this.previousDate.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
            //string datetime2 = this.previousDate.ToString("MM/dd/yyyy  HH:mm:ss");

            //string datetime1 = previousDate.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
            //string datetime2 = previousDate.ToString("MM/dd/yyyy  HH:mm:ss");

            DateTime dtLastDay = DateTime.Now.AddDays(-15);

            //this.selectedDate = this.dtpSelectDate.Value;

            //this.NextDate = this.selectedDate.AddDays(1);

            //dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnPByLICForActual(this.selectedDate.Date + newTime, this.selectedDate, 0, 0, 0, 0, 1);

            DataTable dtProductionStatisticsFromCleanShipping = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnPByLICNew(selectedFromDate, selectedToDate, 0, 0, 0, 0, 1);

            // Select specific columns comment
            //new
            string[] selectedColumns = { "CustomerDivisionID", "Division", "NetWeight", "LinenItemCategoryID", "LinenItemCategory","PlantId" };
            //
            //List<string> selectedLIC = new List<string>();
            string[] selectedLIC = { };
            foreach (DataRowView selectedItem in chkListLinenItemCategory.CheckedItems)
            {
                Array.Resize(ref selectedLIC, selectedLIC.Length + 1);
                selectedLIC[selectedLIC.Length - 1] = selectedItem["ID"].ToString();
                //selectedLIC.Add(selectedItem["ID"].ToString());
            }

            string selectedplants = string.Empty;

            if (chkPlant2.Checked && chkPlant3.Checked)
            {
                selectedplants = "'2','3'";
            }
            else if (chkPlant2.Checked)
            {
                selectedplants = "2";
            }
            else if (chkPlant3.Checked)
            {
                selectedplants = "3";
            }

            //if (chkListPlants.CheckedItems.Count > 0)
            //{
            //    for (int x = 0; x < chkListPlants.CheckedItems.Count; x++)
            //    {
            //        selectedPlant[x] = chkListPlants.CheckedItems[x].ToString();
            //    }
            //}

            //foreach (DataRow selectedItem in chkListPlants.CheckedItems)
            //{
            //    Array.Resize(ref selectedPlant, selectedPlant.Length + 1);
            //    selectedPlant[selectedPlant.Length - 1] = selectedItem["ID"].ToString();
            //}

            string filterExpression = "LinenItemCategoryID IN ('" + string.Join("','", selectedLIC) + "') AND PlantID IN (" +selectedplants +")";

            //string[] filterValues = { "Item A", "Item B" };

            //// Create the filter expression
            //string filterExpression = "Name IN ('" + string.Join("','", filterValues) + "')";

            //// Filter the DataTable based on multiple values in the "Name" column
            //DataRow[] filteredRows = dataTable.Select(filterExpression);


            // Create a new DataTable with selected columns
            DataTable dtPPOHByLIC = dtProductionStatisticsFromCleanShipping.DefaultView.ToTable(false, selectedColumns);
            DataRow[] rowsAllData = dtPPOHByLIC.Select(filterExpression);


            DataTable dtPPOHByLICAllData = dtPPOHByLIC.Clone();

            foreach (DataRow row in rowsAllData)
            {
                dtPPOHByLICAllData.ImportRow(row);
            }

            //// Create three new DataTable instances
            DataTable dtRooms = dtPPOHByLICAllData.Clone();
            DataTable dtFandB = dtPPOHByLICAllData.Clone();
            DataTable dtSpa = dtPPOHByLICAllData.Clone();


            //// Define the filter values
            int[] filterValues = { };



            //foreach (Entities.LinenItemCategory selectedItem in objFilteredListItemCategories)
            //{
            //    Array.Resize(ref filterValues, filterValues.Length + 1);
            //    filterValues[filterValues.Length - 1] = selectedItem.ID;                
            //}

            //// Filter the DataTable based on multiple values in the "ID" column
            //DataRow[] filteredRows = dataTable.Select($"ID IN ({string.Join(",", filterValues)})");


            // Apply filters and copy rows to new DataTables
            DataRow[] rows1 = dtPPOHByLICAllData.Select("CustomerDivisionID = 1");
            DataRow[] rows2 = dtPPOHByLICAllData.Select("CustomerDivisionID = 2");
            DataRow[] rows3 = dtPPOHByLICAllData.Select("CustomerDivisionID = 3");

             //AND LinenItemCategoryID IN ({string.Join(", ", filterValues)})
             //AND LinenItemCategoryID IN ({string.Join(", ", filterValues)})
             //AND LinenItemCategoryID IN ({string.Join(", ", filterValues)})



            foreach (DataRow row in rows1)
            {
                dtRooms.ImportRow(row);
            }

            foreach (DataRow row in rows2)
            {
                dtFandB.ImportRow(row);
            }

            foreach (DataRow row in rows3)
            {
                dtSpa.ImportRow(row);
            }


            DataSet dsPPOHByLIC = new System.Data.DataSet();
            dsPPOHByLIC.Tables.Add(dtRooms);           
            dsPPOHByLIC.Tables.Add(dtFandB);
            dsPPOHByLIC.Tables.Add(dtSpa);

            #endregion

            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.DsReportData = dsPPOHByLIC;
            objReportViewerForm.ReportName = ReportNameEnum.PPOHByLIC;
            objReportViewerForm.Show();

        }

        private void PPOHByLICReportForm_Load(object sender, EventArgs e)
        {
            this.fillCheckBoxLists();
        }
        private void fillCheckBoxLists()
        {

            BL.CustomerDivision.FillCustomerDivisionList(chkListCostCenter);
            //FillPlantList(chkListPlants);
        }

       


        //public static CustomControls.CustomCheckedListBox FillPlantList(
        //   CustomControls.CustomCheckedListBox lst)
        //{
        //    List<Entities.PlantMasters> objCustomerDivision = new List<Entities.PlantMasters>();

        //    objCustomerDivision.Add(new Entities.PlantMasters { ID =2, PlantName = "Plant 2- Chicago"});
        //    objCustomerDivision.Add(new Entities.PlantMasters { ID =3, PlantName = "Plant 3- Northfield" });

        //    if ((objCustomerDivision != null) && (objCustomerDivision.Count != 0))
        //    {
        //        lst.DataSource = objCustomerDivision;
        //        lst.ValueMember = "ID";
        //        lst.DisplayMember = "PlantName";
        //    }

        //    return lst;
        //}

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void chkListCostCenter_ItemCheck(object sender, ItemCheckEventArgs e)
        {

            this.combineCheckBoxList();
        }

        private void combineCheckBoxList()
        {

            List<int> selectedCostCenter = new List<int> ();
            foreach (Entities.CustomerDivision selectedItem in chkListCostCenter.CheckedItems)
            {
                selectedCostCenter.Add(selectedItem.ID);
            }

            List<Entities.LinenItemCategory> objListItemCategories = BL.LinenItemCategory.LinenItemCategorySelectForCustomerDivision(0);



            if (chkListCostCenter.CheckedItems.Count > 0)
            {
                this.objFilteredListItemCategories = objListItemCategories.Where(ListItem => selectedCostCenter.Contains(ListItem.CustomerDivisionID)).ToList();

                DataTable dtCategory = new DataTable();
                dtCategory.Columns.Add("ID");
                dtCategory.Columns.Add("Category");

                if ((this.objFilteredListItemCategories != null) && (this.objFilteredListItemCategories.Count > 0))
                {
                    var objLinenItemCategoryGroupBby = this.objFilteredListItemCategories.GroupBy(
                        c => c.Name.Trim(), (key, group) => group.First()).ToArray();

                    if (objLinenItemCategoryGroupBby != null)
                    {
                        foreach (Entities.LinenItemCategory value in objLinenItemCategoryGroupBby)
                        {
                            if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                            {
                                DataRow dtRow = dtCategory.NewRow();

                                dtRow["ID"] = value.ID;
                                dtRow["Category"] = value.Name;
                                dtCategory.Rows.Add(dtRow);
                            }
                        }

                        DataView dtView = dtCategory.DefaultView;
                        dtView.Sort = "Category";
                        dtCategory = dtView.ToTable();
                    }
                }



                if ((dtCategory != null) && (dtCategory.Rows.Count > 0))
                {
                    chkListLinenItemCategory.DataSource = dtCategory;
                    chkListLinenItemCategory.ValueMember = "ID";
                    chkListLinenItemCategory.DisplayMember = "Category";

                    if (chkListLinenItemCategory.Items.Count > 0)
                    {
                        chkListLinenItemCategory.SelectedIndex = 0;
                    }
                }


            }
            else
            {
                
            }
          






            //List<Entities.LinenItemCategory> objFilteredListItemCategories = objListItemCategories.Where(item => item.CustomerDivisionID ==2 || item.CustomerDivisionID ==2).ToList();
                

            //BL.LinenItemCategory.FillLinenItemCategoryList(chkListLinenItemCategory, false, Enums.SelectAllEnum.All, 0);
            //foreach (Entities.LinenItemCategory value in chkListRooms.Items)
            //{
            //    chkListLinenItemCategory.Items.Add(value.Name);
            //}

            //foreach (Entities.LinenItemCategory value in chkListRooms.Items)
            //{
            //    chkListLinenItemCategory.Items.Add(value.Name);
            //}

            //foreach (Entities.LinenItemCategory value in chkListRooms.Items)
            //{
            //    chkListLinenItemCategory.Items.Add(value.Name);
            //}
        }

        private void chkListCostCenter_SelectedIndexChanged(object sender, EventArgs e)
        {

            this.combineCheckBoxList();

        }

        private void chkListCostCenter_Click(object sender, EventArgs e)
        {
            this.combineCheckBoxList();
        }

        private void chkListCostCenter_SelectedValueChanged(object sender, EventArgs e)
        {
            this.combineCheckBoxList();
        }

      
    }
}
