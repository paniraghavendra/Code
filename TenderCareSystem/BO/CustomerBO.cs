using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.BO
{
    public class CustomerBO
    {
        public CustomerBO()
        {
            _boDivision = new DivisionBO();
            _boCart = new CartBO();
        }

        private int _customerID;
        private string _customerName;
        private DivisionBO _boDivision;
        private CartBO _boCart;

        public int customerID
        {
            set
            {
                this._customerID = value;
            }
            get
            {
                return this._customerID;
            }
        }

        public string customerName
        {
            set
            {
                this._customerName = value;
            }
            get
            {
                return this._customerName;
            }
        }

        public DivisionBO boDivision
        {
            set
            {
                this._boDivision = value;
            }
            get
            {
                return this._boDivision;
            }
        }

        public CartBO boCart
        {
            set
            {
                this._boCart = value;
            }

            get
            {
                return this._boCart;
            }

        }
    }
}
