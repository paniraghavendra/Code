using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public static class CartMaintenance
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>  
        /// <returns>List entity</returns>
        public static List<Entities.CartMaintenance> CartMaintenanceSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.CartMaintenance> objResult = 
                objCon.objTenderCareSystemContainer.CartMaintenanceSelect();
            return objResult.ToList<Entities.CartMaintenance>();
        }

        /// <summary>
        /// Function checks for cart existance
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cartId">For filter</param>
        /// <returns>bool</returns>
        public static bool CheckMachineRedableIDExists(string cartId)
        {
            List<Entities.CartMaintenance> objCartMaintenance = new List<Entities.CartMaintenance>();
            objCartMaintenance = CartMaintenanceSelect();

            bool doesExists = false;

            if ((objCartMaintenance != null) && (objCartMaintenance.Count > 0))
            {
                Entities.CartMaintenance objCartSingle = objCartMaintenance.Find(
                           delegate(Entities.CartMaintenance crt)
                           {
                               return crt.MachineRedableCartID == cartId && crt.IsDeleted == false;
                           }
                           );

                if (objCartSingle != null)
                {
                    doesExists = true;
                }
                else
                {
                    doesExists = false;
                }
            }

            return doesExists;
        }

        /// <summary>
        /// Function checks for cart existance
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cartId">For filter</param>
        /// <returns>bool</returns>
        public static bool CheckHumanRedableIDExists(int cartId)
        {
            List<Entities.CartMaintenance> objCartMaintenance = new List<Entities.CartMaintenance>();
            objCartMaintenance = CartMaintenanceSelect();

            bool doesExists = false;

            if ((objCartMaintenance != null) && (objCartMaintenance.Count > 0))
            {
                Entities.CartMaintenance objCartSingle = objCartMaintenance.Find(
                          delegate(Entities.CartMaintenance crt)
                          {
                              return crt.HumanRedableCartID == cartId && crt.IsDeleted == false;
                          }
                          );

                if (objCartSingle != null)
                {
                    doesExists = true;
                }
                else
                {
                    doesExists = false;
                }
            }

            return doesExists;
        }

        /// <summary>
        /// Function checks for cart existance
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cartId">For filter</param>
        /// <returns></returns>
        public static bool CheckActivity(int cartId)
        {
            List<Entities.CartMaintenance> objCartMaintenance = new List<Entities.CartMaintenance>();
            objCartMaintenance = CartMaintenanceSelect();

            bool isActivity = true;

            if ((objCartMaintenance != null) && (objCartMaintenance.Count > 0))
            {
                Entities.CartMaintenance objCartSingle = objCartMaintenance.Find(
                          delegate(Entities.CartMaintenance crt)
                          {
                              return crt.HumanRedableCartID == cartId && crt.IsDeleted == false;
                          }
                          );

                if (objCartSingle != null)
                {
                    if (
                        (Convert.ToInt32(objCartSingle.Activity) == 0 && Convert.ToInt32(objCartSingle.IsDeleted) == 0)
                        || (Convert.ToInt32(objCartSingle.Activity) == 1 && Convert.ToInt32(objCartSingle.IsDeleted) == 1)
                        )
                    {
                        isActivity = true;
                    }
                    else
                    {
                        isActivity = false;
                    }
                }
                else
                {
                    isActivity = false;
                }
            }

            return isActivity;
        }        

        #endregion Functions
    }
}