using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.BO
{
    public class CartBO
    {
        private int _humanReadableCartID;
        private string _machineReadableCartID = string.Empty;

        public int humanReadableCartID
        {
            set
            {
                this._humanReadableCartID = value;
            }
            get
            {
                return this._humanReadableCartID;
            }
        }

        public string machineReadableCartID
        {
            set
            {
                this._machineReadableCartID = value;
            }

            get
            {
                return this._machineReadableCartID;
            }
        }
    }
}
