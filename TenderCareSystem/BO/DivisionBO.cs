using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.BO
{
    public class DivisionBO
    {
        private int _divisionID;
        private string _divisionName;

        public int divisionID
        {
            set
            {
                this._divisionID = value;
            }
            get
            {
                return this._divisionID;
            }
        }

        public string divisionName
        {
            set
            {
                this._divisionName = value;
            }
            get
            {
                return this._divisionName;
            }
        }
    }
}
