using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenderCareSystem.BO
{
    class IncomingSoilTempHeaderNew
    {

        public string  IncomingSoilNumber { get; set; }
        public int CustomerID { get; set; }
        public int WeighmasterID { get; set; }
        public int DriverID { get; set; }
        public string  DateTimeProcessed { get; set; }
        public string PickupDateTime { get; set; }
        public string  PickupDateTimeHrs { get; set; }
        public int PickupDateTimeMins { get; set; }
        public string  PickupDateTimeAmPm { get; set; }
        public int CartsLeftBehind { get; set; }
        public bool IsSoiledIn { get; set; }
        public bool IsDeleted { get; set; }
        public string SRTNumber { get; set; }
        public bool IsArchive { get; set; }
        public string ArchiveDate { get; set; }
        public int PlantId { get; set; }
        public string TruckId { get; set; }

    }
}
