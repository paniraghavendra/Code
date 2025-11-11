using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class Vehicle
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM for Vehicle
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        /// <returns>List entity</returns>         
        private static List<Entities.Vehicle> VehicleSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Vehicle> objResult =
                objCon.objTenderCareSystemContainer.VehicleSelect();

            return objResult.ToList<Entities.Vehicle>();
        }

        /// <summary>
        /// Function gets data form EDM for Vehicle for single id
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>      
        /// <param name="id"> For filtering single record from database</param>
        /// <returns>List entity</returns>         
        private static List<Entities.Vehicle> VehicleSelectSingle(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Vehicle> objResult =
                objCon.objTenderCareSystemContainer.VehicleSelectSingle(id);

            return objResult.ToList<Entities.Vehicle>();
        }

        /// <summary>
        /// Function Inserts record in Vehicle table
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objVehicle">To insert into database</param>
        /// <returns>Last inserted Vehicle ID</returns>
        public static int VehicleInsert(Entities.Vehicle objVehicle)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.VehicleInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.VehicleInsert(objVehicle.Make
                , objVehicle.Model, objVehicle.Style, objVehicle.Color
                , objVehicle.Doors, objVehicle.LicensePlate, objVehicle.State
                , objVehicle.Driver, objVehicle.PhoneNumber1, objVehicle.PhoneNumber2
                , objVehicle.PhoneNumber3, objVehicle.PhoneNumber4
                , objVehicle.PhoneNumber5, objVehicle.IsLocked
                , objVehicle.IsDeleted, objVehicle.CreatedBy, objVehicle.CreatedDate
                , objVehicle.AdditionalInfo1, objVehicle.AdditionalInfo2
                , objVehicle.AdditionalInfo3, objVehicle.AdditionalInfo4
                , objVehicle.AdditionalInfo5);

            objVehicle.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(objVehicle.ID);
        }

        /// <summary>
        /// Function updates record in Vehicle table
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objVehicle">To update into database</param>
        /// <returns>Last updated Vehicle ID</returns>
        public static int VehicleUpdate(Entities.Vehicle objVehicle)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.VehicleUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.VehicleUpdate(objVehicle.ID
                    , objVehicle.Make
                    , objVehicle.Model, objVehicle.Style, objVehicle.Color
                    , objVehicle.Doors, objVehicle.LicensePlate, objVehicle.State
                    , objVehicle.Driver, objVehicle.PhoneNumber1, objVehicle.PhoneNumber2
                    , objVehicle.PhoneNumber3, objVehicle.PhoneNumber4
                    , objVehicle.PhoneNumber5, objVehicle.IsLocked
                    , objVehicle.IsDeleted, objVehicle.ModifiedBy, objVehicle.ModifiedDate
                    , objVehicle.AdditionalInfo1, objVehicle.AdditionalInfo2
                    , objVehicle.AdditionalInfo3, objVehicle.AdditionalInfo4
                    , objVehicle.AdditionalInfo5);

            objVehicle.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.AncillaryCharges
                , VC.ToString(objVehicle.ID), "");

            return VC.ToInt32(objVehicle.ID);
        }

        /// <summary>
        /// Function will delete Vehicle data for provided id
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="id">For deleting</param>
        public static void VehicleDelete(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.VehicleDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.VehicleDelete(id);
        }

        /// <summary>
        /// Function gets Vehicle information from EDM.
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        public static DataTable VehicleData()
        {
            DataTable dtVehicle = new DataTable();

            List<Entities.Vehicle> objVehicle  =
                new List<Entities.Vehicle>();
            objVehicle = VehicleSelect();

            if (objVehicle != null)
            {
                dtVehicle = Classes.Common.ListToDataTable(objVehicle);
            }

            return dtVehicle;
        }

        /// <summary>
        /// Function gets Vehicle information from EDM.
        /// for provided ID and stores it in datatable
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="id">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable VehicleDataSingle(int id)
        {
            DataTable dtVehicle = new DataTable();

            List<Entities.Vehicle> objVehicle =
                new List<Entities.Vehicle>();
            objVehicle = VehicleSelectSingle(id);

            if (objVehicle != null)
            {
                dtVehicle = Classes.Common.ListToDataTable(objVehicle);
            }

            return dtVehicle;
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="vehicleID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void VehicleUpdateLockedFlag(int vehicleID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.VehicleUpdateLockedFlag(
                vehicleID, flag);
        }

        /// <summary>
        /// Function gets data form EDM for vwVehicle
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        /// <returns>List entity</returns>         
        private static List<Entities.vwVehicle> VehicleVewSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwVehicle> objResult =
                objCon.objTenderCareSystemContainer.vwVehicleSelect();

            return objResult.ToList<Entities.vwVehicle>();
        }

        /// <summary>
        /// Function gets Vehicle information from EDM for vwVehicle.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        public static DataTable VehicleViewData()
        {
            DataTable dtVehicle = new DataTable();

            List<Entities.vwVehicle> objVehicle =
                new List<Entities.vwVehicle>();
            objVehicle = VehicleVewSelect();

            if (objVehicle != null)
            {
                dtVehicle = Classes.Common.ListToDataTable(objVehicle);
            }

            return dtVehicle;
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void VehicleUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.VehicleUnlockAllTransactions();
        }

        #endregion Functions
    }
}