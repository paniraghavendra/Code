using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Text;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public static class PlantMaster
    {
        internal static int GetPlantIdFromPlantName(string PlantName)
        {

            string value = string.Empty;
            int plantId = 0;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.GetPlantIdSelectFromPlantName_Result> objResult =
                    objCon.objTenderCareSystemContainer.GetPlantIdSelectFromPlantName(PlantName);

            List<Entities.GetPlantIdSelectFromPlantName_Result> objPorts = new List<Entities.GetPlantIdSelectFromPlantName_Result>();
            objPorts = objResult.ToList<Entities.GetPlantIdSelectFromPlantName_Result>();

            if ((objPorts != null) && (objPorts.Count > 0))
            {
                value = Convert.ToString(objPorts[0].PlantValue);
            }

            if (objPorts != null)
            {
                plantId = Int32.Parse(value);
            }


            return plantId;
        }
    }
}
