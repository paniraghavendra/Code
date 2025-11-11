using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public static class CleanOut
    {
        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna   Date : 03/03/2011
        /// Modified By : --        Date :
        /// </summary>   
        //public static List<Entities.CleanOut> CleanOutSelectSingle(int id, int itemID)
        //{
        //    ConnectionString con = new ConnectionString();
        //    ObjectResult<Entities.CleanOut> cleanOutResult = con.objTenderCareSystemContainer.CleanOutSelectSingle(id, itemID);
        //    return cleanOutResult.ToList<Entities.CleanOut>();
        //}

        ///// <summary>
        ///// Function checks for cart existance
        ///// Created By  : Suvarna   Date : 03/03/2011
        ///// Modified By : --        Date :
        ///// </summary>
        ///// <returns></returns>
        //public static bool CheckHumanRedableIDExists(int id, int itemID)
        //{
        //    List<Entities.CleanOut> objCleanOut = new List<Entities.CleanOut>();
        //    objCleanOut = CleanOutSelectSingle(id, itemID);

        //    if (objCleanOut != null && objCleanOut.Count != 0)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
    }
}
