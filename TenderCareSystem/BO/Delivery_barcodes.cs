using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenderCareSystem.BO
{
    public class Delivery_barcodes
    {
        public string  barcode { get; set; }
        public string  label { get; set; }

        public Delivery_barcodes()
        {

        }
         public Delivery_barcodes(string Barcode,string  Label){
            barcode = Barcode;
            label = Label;
        }
    }
   
}
