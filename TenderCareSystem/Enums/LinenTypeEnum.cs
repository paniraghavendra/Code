using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.Enums
{
    public enum LinenTypeEnum
    {
        Circulating = 1, //Added by yogesh 7-May-2019 Instead of Regular use Circulating 
        NewLinen = 2,
        Inventory = 3,
        // Added by Yogewsh Gugale 17-June-2019 as per discussion Richard, added below two new linen type
        SoilCounts = 4,
        Hypoallergenic = 5,
        Discontinued =6,
        Reclaimed =7,
        Quality = 8,
        Not_Our_Linen = 9,
        Discards =10,
        Stained =11,
        Audit =12

         
        //Commented by Ravi K on 05th Sep 2013 as per 
        //the skype discussion with Richard.
        //Discards = 4
    }
}