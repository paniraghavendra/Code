using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace CustomControls
{
    public class LookupRecordSelectedEventArgs : EventArgs
    {
        public object ID
        {
            get
            {
                return _ID;
            }
            set
            {
                _ID = value;
            }
        }
        public object _ID;

        public DataRow Row
        {
            get
            {
                return _Row;
            }
            set
            {
                _Row = value;
            }
        }
        public DataRow _Row;

        public LookupRecordSelectedEventArgs(object SelectedValue, DataRow SelectedRow)
        {
            this.ID = SelectedValue;
            this.Row = SelectedRow;
        }
    }
}
