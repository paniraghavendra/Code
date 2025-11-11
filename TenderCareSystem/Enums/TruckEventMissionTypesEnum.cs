using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenderCareSystem.Enums
{
    public enum TruckEventMissionTypesEnum
    {

        [Description("Empty Carts")]
        Empty_Carts =1,

        [Description("Shuttle Carts")]
        Shuttle_Carts =2,

        [Description("Wrong Delivery")]
        Wrong_Delivery =3,

        [Description("Truck Broken Down")]
        Truck_Broken_Down =4,

        [Description("Penske")]
        Penske =5,

        [Description("Drycleaner")]
        Drycleaner =6,

        [Description("Sams Club")]
        Sams_Club=7,

        [Description("Other Vendor")]
        Other_Vendor=8,

        [Description("Empty Truck")]
        Empty_Truck=9

    }
}
