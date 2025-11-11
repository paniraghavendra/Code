using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.BO
{
    public class DiscardTypeBO
    {
        private bool _abused;
        private bool _wearOut;
        private bool _rewash;
        private bool _labelMaintenance;
        private DateTime _discardTypeUpdateDatetime;

        public bool abused
        {
            set
            {
                this._abused = value;
            }
            get
            {
                return this._abused;
            }
        }

        public bool wearOut
        {
            set
            {
                this._wearOut = value;
            }
            get
            {
                return this._wearOut;
            }
        }
        public bool rewash
        {
            set
            {
                this._rewash = value;
            }
            get
            {
                return this._rewash;
            }
        }
        public bool labelMaintenance
        {
            set
            {
                this._labelMaintenance = value;
            }
            get
            {
                return this._labelMaintenance;
            }
        }

        public DateTime discardTypeUpdateDatetime
        {
            set
            {
                this._discardTypeUpdateDatetime = value;
            }
            get
            {
                return this._discardTypeUpdateDatetime;
            }
        }

    }
}
