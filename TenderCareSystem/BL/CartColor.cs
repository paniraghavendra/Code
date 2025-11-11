using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.Classes;
using System.Data.Objects;
using System.Data;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class CartColor
    {
        #region Functions

        ///// <summary>
        ///// Function gets data form EDM
        ///// Created By  : Suvarna S.    Date : 12-Sept-2011
        ///// Modified By :               Date : 
        ///// Mod Reason  : 
        ///// </summary>        
        ///// <returns>List entity</returns>
        //private static List<Entities.vwCartColor> vwCartColorSelect()
        //{
        //    ConnectionString objCon = new ConnectionString();
        //    ObjectResult<Entities.vwCartColor> objResult 
        //        = objCon.objTenderCareSystemContainer.vwCartColorSelect();
        //    return objResult.ToList<Entities.vwCartColor>();
        //}

        ///// <summary>
        ///// Function converts list to datatable
        ///// Created By  : Suvarna S.    Date : 12-Sept-2011
        ///// Modified By :               Date : 
        ///// Mod Reason  : 
        ///// </summary>        
        ///// <returns>List entity</returns>
        //public static DataTable CartColorSelect()
        //{
        //    List<Entities.vwCartColor> objCartColor = new List<Entities.vwCartColor>();
        //    objCartColor = vwCartColorSelect();

        //    DataTable dtCartColor = new DataTable();
        //    dtCartColor = Classes.Common.ListToDataTable(objCartColor);

        //    return dtCartColor;
        //}

        ///// <summary>
        ///// Function gets data form EDM
        ///// Created By  : Suvarna S.    Date : 12-Sept-2011
        ///// Modified By :               Date : 
        ///// Mod Reason  : 
        ///// </summary>        
        ///// <returns>List entity</returns>
        //private static List<Entities.vwCartColor> vwCartColorSingleSelect(string color)
        //{
        //    ConnectionString objCon = new ConnectionString();
        //    ObjectResult<Entities.vwCartColor> objResult
        //        = objCon.objTenderCareSystemContainer.vwCartColorSingleSelect(color);
        //    return objResult.ToList<Entities.vwCartColor>();
        //}

        ///// <summary>
        ///// Function converts list to datatable
        ///// Created By  : Suvarna S.    Date : 12-Sept-2011
        ///// Modified By :               Date : 
        ///// Mod Reason  : 
        ///// </summary>        
        ///// <returns>List entity</returns>
        //public static DataTable CartColorSingleSelect(string color)
        //{
        //    List<Entities.vwCartColor> objCartColor = new List<Entities.vwCartColor>();
        //    objCartColor = vwCartColorSingleSelect(color);

        //    DataTable dtCartColor = new DataTable();
        //    dtCartColor = Classes.Common.ListToDataTable(objCartColor);

        //    return dtCartColor;
        //}

        ///// <summary>
        ///// Function Inserts recored in CartColor table
        ///// Created By  : Suvarna S.    Date : 12-Sept-2011
        ///// Modified By :               Date :
        ///// Mod Reason  : 
        ///// </summary>   
        ///// <param name="cartLocation">An entity object to insert into database</param>
        ///// <returns>Last inserted Cart color ID</returns>  
        ///// </summary>
        //public static int CartColorInsertUpdate(Entities.CartColor objCartColor)
        //{
        //    ConnectionString objCon = new ConnectionString();

        //    ObjectResult<Entities.CartColorInsertUpdate_Result> objResult =
        //        objCon.objTenderCareSystemContainer.CartColorInsertUpdate(
        //        objCartColor.CustomerID, objCartColor.Color, objCartColor.IsSelected);

        //    objCartColor.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

        //    BL.EventLog.LogEntryForCreate(TransactionTypeEnum.CartLocation, VC.ToString(objCartColor.ID));

        //    return VC.ToInt32(objCartColor.ID);
        //}

        ///// <summary>
        ///// Function Updates recored in CartColor table
        ///// Created By  : Suvarna S.    Date : 12-Sept-2011
        ///// Modified By :               Date :
        ///// Mod Reason  : 
        ///// </summary>   
        ///// <param name="cartLocation">An entity object to insert into database</param>
        ///// <returns>Last updated Cart color ID</returns>  
        ///// </summary>
        //public static int CartColorUpdate(Entities.CartColor objCartColor)
        //{
        //    ConnectionString objCon = new ConnectionString();

        //    ObjectResult<Entities.CartColorUpdate_Result> objResult =
        //        objCon.objTenderCareSystemContainer.CartColorUpdate(
        //        objCartColor.CustomerID, objCartColor.Color, objCartColor.IsSelected);

        //    objCartColor.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

        //    BL.EventLog.LogEntryForUpdate(TransactionTypeEnum.CartLocation, VC.ToString(objCartColor.ID));

        //    return VC.ToInt32(objCartColor.ID);
        //}

        ///// <summary>
        ///// Function gets data form EDM
        ///// Created By  : Suvarna S.    Date : 12-Sept-2011
        ///// Modified By :               Date : 
        ///// Mod Reason  : 
        ///// </summary>        
        ///// <returns>List entity</returns>
        //private static List<Entities.CartColor> CartColorSelect(Entities.CartColor objCartColor)
        //{
        //    ConnectionString objCon = new ConnectionString();
        //    ObjectResult<Entities.CartColor> objResult
        //        = objCon.objTenderCareSystemContainer.CartColorSelect(
        //        objCartColor.CustomerID, objCartColor.Color);
        //    return objResult.ToList<Entities.CartColor>();
        //}

        ///// <summary>
        ///// Function checks for cart existance
        ///// Created By  : Suvarna S.    Date :
        ///// Modified By : Suvarna S.    Date : 16-Apr-2011
        ///// Mod Reason  : To check objects for null
        ///// </summary>
        ///// <param name="cartId">for filter</param>
        ///// <returns>bool</returns>
        //public static bool DoesCartColorExistsForCusotmer(Entities.CartColor objCartColor)
        //{
        //    List<Entities.CartColor> objCart = new List<Entities.CartColor>();
        //    objCart = CartColorSelect(objCartColor);

        //    bool doesExists = false;

        //    if ((objCart != null) && (objCart.Count > 0))
        //    {
        //        doesExists = true;
        //    }
        //    else
        //    {
        //        doesExists = false;
        //    }

        //    return doesExists;
        //}
        
        #endregion Functions
    }
}