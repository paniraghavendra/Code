using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportAutomationScheduler
{

      public enum OperationEnum
      {
            Create = 1,
            Edit = 2,
            Delete = 3,
            View = 4,
            EditAccessPrivileges = 5,
            Update = 6,
            Print = 7,
            Login = 8,
            LogOut = 9,
            Continue = 10,
            CartIsEmpty = 11,
            //Added By Ravi Date:21st Feb 2013
            Refresh = 12,
            PendingEmail = 13,
            SendEmail = 14,
            EmailSent = 15,
            SendingFailed = 16,
            Cancelled = 17, //Cancelled=17 by Yogesh
            //Added by Ravi K Date:19th Dec 2013 to distinguish the
            //OutgoingCleanItemQuantity form and utilize for acquiring
            //Physical count thru user input.
            ObtainPhysicalCount = 18,
            ObtainQuantity = 19
    }
    
}
