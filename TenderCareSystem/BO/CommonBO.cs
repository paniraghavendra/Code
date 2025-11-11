using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TenderCareSystem.BO
{
    public class CommonBO
    {
        private string _titleText;
        private int _driverID;
        private string _driverName;
        private string _menuName;
        private int _userID;
        private string _userName;
        private string _machineName;
        private int _status;

        public string titleText
        {
            set
            {
                this._titleText = value;
            }
            get
            {
                return this._titleText;
            }
        }

        public int driverID
        {
            set
            {
                this._driverID = value;
            }
            get
            {
                return this._driverID;
            }
        }

        public string driverName
        {
            set
            {
                this._driverName = value;
            }
            get
            {
                return this._driverName;
            }
        }

        public int userID
        {
            set
            {
                this._userID = value;
            }
            get
            {
                return this._userID;
            }
        }

        public string userName
        {
            set
            {
                this._userName = value;
            }
            get
            {
                return this._userName;
            }
        }

        public string menuName
        {
            set
            {
                this._menuName = value;
            }
            get
            {
                return this._menuName;
            }
        }

        public string machineName
        {
            set
            {
                this._machineName = value;
            }
            get
            {
                return this._machineName;
            }
        }

        public int status
        {
            set
            {
                this._status = value;
            }
            get
            {
                return this._status;
            }
        }
    }
}
