using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.Enums
{
    public enum MessageFormEnum
    {
        CartLocationIsOtherThanToWhichItWasLastSent = 1,
        CartDataIncomplete = 2,
        CartColorNotBeenAssignedToCustomer = 3,
        CartDoesNotExist = 4,
        GrossWtSameAsExisting = 5,
        AssignTransponderCode = 6,
        ManifestDeliveryDateTimeInvalid=7,
        HangerBarDoesNotExists =8
    }
}