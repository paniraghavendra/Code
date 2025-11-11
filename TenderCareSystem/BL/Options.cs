using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using Entities;

namespace TenderCareSystem.BL
{
    public class Options
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 16-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="optionName">For filter</param>
        /// <param name="userID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.Option> SelectOption(string optionName, int userID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.Option> objResult =
                objCon.objTenderCareSystemContainer.OptionsSelect(optionName, userID);
            return objResult.ToList<Entities.Option>();
        }

        /// <summary>
        /// Function gets location of cart ie. plant or customer
        /// Created By  : Suvarna S.    Date : 16-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="optionName">For filter</param>
        /// <param name="userID">For filter</param>
        /// <returns>string</returns>
        public static string GetOptionValue(string optionName, int userID)
        {           
            List<Entities.Option> objOption = new List<Entities.Option>();
            objOption = BL.Options.SelectOption(optionName, userID);

            string strOptionValue = string.Empty;

            if ((objOption != null) && (objOption.Count != 0))
            {
                Entities.Option objOptionSingle = objOption.Find(
                            delegate(Entities.Option opt)
                            {
                                return opt.UserID == userID
                                    && opt.OptionName == optionName
                                    ;
                            }
                            );

                if (objOptionSingle != null)
                {
                    strOptionValue = objOptionSingle.OptionValue.ToString();
                }                
            }

            return strOptionValue;
        }

        /// <summary>
        /// Function gets location of cart ie. plant or customer
        /// Created By  : Suvarna S.    Date : 16-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="optionName">For filter</param>
        /// <param name="optionValue">For filter</param>
        /// <param name="userID">For filter</param>
        /// <returns></returns>
        public static void SetOptionValue(string optionName, string optionValue, int userID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<OptionsInsert_Result> objResult =
            objCon.objTenderCareSystemContainer.OptionsInsert(optionName
            , optionValue, userID);            
        }

        #endregion Functions
    }
}