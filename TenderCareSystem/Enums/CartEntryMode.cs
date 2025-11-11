using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.Enums
{
    public enum CartEntryModeEnum
    {
        RFID = 2,
        BARCODE = 3,
        SCALE = 1,
        SheetPrinter = 4,
        TicketPrinter = 5,
        Manual = 6,
    }
}
