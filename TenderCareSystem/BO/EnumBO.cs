using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BO
{
    public class EnumBO
    {
        private TrackedItemLocationEnum _trackedItemLocationEnum;
        private OperationEnum _operation;
        private TransactionTypeEnum _transactionTypeEnum;
        private CustomerSelectionCallEnum _customerCallSelectionEnum;
        private DiscardsEnum _discardsEnum;

        public TrackedItemLocationEnum trackedItemLocationEnum
        {
            set
            {
                this._trackedItemLocationEnum = value;
            }
            get
            {
                return this._trackedItemLocationEnum;
            }
        }

        public OperationEnum operation
        {
            set
            {
                this._operation = value;
            }
            get
            {
                return this._operation;
            }
        }

        public TransactionTypeEnum transactionTypeEnum
        {
            get
            {
                return this._transactionTypeEnum;
            }
            set
            {
                this._transactionTypeEnum = value;
            }
        }

        public CustomerSelectionCallEnum customerCallSelectionEnum
        {
            get
            {
                return this._customerCallSelectionEnum;
            }

            set 
            {
                this._customerCallSelectionEnum = value;
            }
        }

        //private Enums.DiscardsEnum _discardsEnum;

        public Enums.DiscardsEnum discardsEnum
        {
            set
            {
                this._discardsEnum = value;
            }
            get
            {
                return this._discardsEnum;
            }
        }
    }
}
