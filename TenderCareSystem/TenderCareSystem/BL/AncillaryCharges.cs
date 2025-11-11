using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class AncillaryCharges
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM for ancillary charges
        /// Created By  : Suvarna S.    Date : 12-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        /// <returns>List entity</returns>         
        public static List<Entities.AncillaryCharge> AncillaryChargesSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryCharge> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesSelect();

            return objResult.ToList<Entities.AncillaryCharge>();
        }

        /// <summary>
        /// Function gets data form EDM for ancillary charges for single id
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>      
        /// <param name="id"> For filtering single record from database</param>
        /// <returns>List entity</returns>         
        public static List<Entities.AncillaryCharge> AncillaryChargesSelectSingle(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryCharge> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesSelectSingle(id);

            return objResult.ToList<Entities.AncillaryCharge>();
        }

        /// <summary>
        /// Function gets data form EDM for single ancillary charge by its name
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>      
        /// <param name="description"> For filtering single record from database</param>
        /// <returns>List entity</returns>         
        public static List<Entities.AncillaryCharge> 
            AncillaryChargesSelectSingleByName(string description)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryCharge> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesSelectSingleByName(description);

            return objResult.ToList<Entities.AncillaryCharge>();
        }

        /// <summary>
        /// Function Inserts record in Ancillary Charges table
        /// Created By  : Suvarna S.    Date : 05-Dec-2011
        /// Modified By : Suvarna S.    Date : 12-Dec-2011
        /// Mod Reason  : Changes in table structure and function parameters,
        /// </summary>
        /// <param name="objAncillaryCharge">To insert into database</param>
        /// <returns>Last inserted Ancillary Charge ID</returns>
        public static int AncillaryChargesInsert(Entities.AncillaryCharge objAncillaryCharge)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesInsert(
                  objAncillaryCharge.Description, objAncillaryCharge.Unit
                , objAncillaryCharge.DecimalPlaces, objAncillaryCharge.MinValue
                , objAncillaryCharge.MaxValue
                , objAncillaryCharge.CreatedBy, DateTime.Now);

            objAncillaryCharge.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(objAncillaryCharge.ID);
        }

        /// <summary>
        /// Function updates record in Ancillary Charges table
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objAncillaryCharge">To update into database</param>
        /// <param name="id"> For filtering single record from database</param>
        public static void AncillaryChargesUpdate(Entities.AncillaryCharge objAncillaryCharge, int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesUpdate(
                id, objAncillaryCharge.Description, objAncillaryCharge.Unit
                , objAncillaryCharge.DecimalPlaces, objAncillaryCharge.MinValue
                , objAncillaryCharge.MaxValue, objAncillaryCharge.ModifiedBy
                , objAncillaryCharge.ModifiedDate);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.AncillaryCharges
                , VC.ToString(objAncillaryCharge.ID), "");
        }

        /// <summary>
        /// Function will delete Ancillary Charges for provided id
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="id">For deleting</param>
        public static void AncillaryChargesDelete(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesDelete(
                id);
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <param name="id">For filter</param>
        /// <param name="flag">To update to true / false</param>
        public static void AncillaryChargesUpdateLockedFlag(int id, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.AncillaryChargesUpdateLockedFlag(id, flag);
        }

        #endregion Functions

        #region Ancillary Charges Applier

        /// <summary>
        /// Function gets data form EDM for ancillary charges applier
        /// Created By  : Suvarna S.    Date : 19-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        /// <returns>List entity</returns>         
        public static List<Entities.vwAncillaryChargesApplier> vwAncillaryChargesApplierSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwAncillaryChargesApplier> objResult =
                objCon.objTenderCareSystemContainer.vwAncillaryChargesApplierSelect();

            return objResult.ToList<Entities.vwAncillaryChargesApplier>();
        }

        /// <summary>
        /// Function Inserts record in Ancillary Charges Applier table
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objAncillaryCharges">To insert into database</param>
        /// <returns>Last inserted Equipment ID</returns>
        public static int AncillaryChargesApplierInsert(
            Entities.AncillaryChargesApplier objAncillaryCharges)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesApplierInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesApplierInsert(
                objAncillaryCharges.ManifestNumber, objAncillaryCharges.AncillaryChargeID
                , objAncillaryCharges.Quantity, objAncillaryCharges.CreatedBy
                , objAncillaryCharges.CreatedDate);

            objAncillaryCharges.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(objAncillaryCharges.ID);
        }

        /// <summary>
        /// Function gets data form EDM for Ancillary Charges Applier
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>    
        /// <param name="manifestNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwAncillaryChargesApplierSelection> 
            AncillaryChargesApplierSelect(string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwAncillaryChargesApplierSelection> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesApplierSelect(manifestNumber);

            return objResult.ToList<Entities.vwAncillaryChargesApplierSelection>();
        }

        /// <summary>
        /// Function will delete records from Ancillary Charges Applier for manifest number provided
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>    
        /// <param name="manifestNumber">For filter</param>
        /// <returns>List delete result</returns>         
        public static List<Entities.AncillaryChargesApplierDelete_Result>
            AncillaryChargesApplierDelete(string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesApplierDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesApplierDelete(manifestNumber);

            return objResult.ToList<Entities.AncillaryChargesApplierDelete_Result>();
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void AncillaryChargesUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.AncillaryChargesUnlockAllTransactions();
        }

        #endregion Ancillary Charges Applier

        #region Ancillary Charges Customerwise

        /// <summary>
        /// Function Inserts record in Ancillary Charges Customerwise table
        /// Created By  : Suvarna S.    Date : 17-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objAncillaryChargesCustomerwise">To insert into database</param>
        /// <returns>Last inserted Ancillary Charge ID</returns>
        public static int AncillaryChargesCustomerwiseInsert(
            Entities.AncillaryChargesCustomerwise objAncillaryChargesCustomerwise)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesCustomerwiseInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesCustomerwiseInsert(
                  objAncillaryChargesCustomerwise.CustomerID, objAncillaryChargesCustomerwise.AncillaryChargeID
                , objAncillaryChargesCustomerwise.AncillaryCharge, objAncillaryChargesCustomerwise.CreatedBy
                , DateTime.Now);

            objAncillaryChargesCustomerwise.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(objAncillaryChargesCustomerwise.ID);
        }

        /// <summary>
        /// Function updates record in Ancillary Charges Customerwise table
        /// Created By  : Suvarna S.    Date : 17-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objAncillaryChargesCustomerwise">To update into database</param>
        /// <param name="id"> For filtering single record from database</param>
        public static void AncillaryChargesCustomerwiseUpdate(
            Entities.AncillaryChargesCustomerwise objAncillaryChargesCustomerwise)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesCustomerwiseUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesCustomerwiseUpdate(
                  objAncillaryChargesCustomerwise.CustomerID
                , objAncillaryChargesCustomerwise.AncillaryChargeID
                , objAncillaryChargesCustomerwise.AncillaryCharge
                , objAncillaryChargesCustomerwise.ModifiedBy
                , DateTime.Now);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.AncillaryCharges
                , VC.ToString(objAncillaryChargesCustomerwise.ID), "");
        }

        /// <summary>
        /// Function will delete Customerwise Ancillary Charges for provided id
        /// Created By  : Suvarna S.    Date : 17-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="customerID">For deleting</param>
        /// <param name="ancillaryChargeID">For deleting</param>
        public static void AncillaryChargesCustomerwiseDelete(
            int customerID, int ancillaryChargeID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesCustomerwiseDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesCustomerwiseDelete(
                customerID, ancillaryChargeID);
        }

        /// <summary>
        /// Function gets data form EDM for ancillary charges customerwise
        /// Created By  : Suvarna S.    Date : 17-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        /// <returns>List entity</returns>         
        public static List<Entities.vwAncillaryChargesCustomerwise>
            AncillaryChargesCustomerwiseSelect(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwAncillaryChargesCustomerwise> objResult =
                objCon.objTenderCareSystemContainer.vwAncillaryChargesCustomerwiseSelect(customerID);

            return objResult.ToList<Entities.vwAncillaryChargesCustomerwise>();
        }

        /// <summary>
        /// Function gets data form EDM for ancillary charges for single customer 
        /// Created By  : Suvarna S.    Date : 17-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>      
        /// <param name="customerID">For filter</param>
        /// <param name="ancillaryChargeID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.AncillaryChargesCustomerwise>
            AncillaryChargesCustomerwiseSelectSingle(int customerID, int ancillaryChargeID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.AncillaryChargesCustomerwise> objResult =
                objCon.objTenderCareSystemContainer.AncillaryChargesCustomerwiseSelectSingle(
                customerID, ancillaryChargeID);

            return objResult.ToList<Entities.AncillaryChargesCustomerwise>();
        }

        #endregion Ancillary Charges Customerwise
    }
}