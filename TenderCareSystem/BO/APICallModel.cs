using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;

namespace TenderCareSystem.BO
{
    public class APICallModel
    {
        public string work_order_number { get; set; }
        public string work_order_type { get; set; }
        public string requested_timestamp { get; set; }
        public string due_timestamp { get; set; }
        public string address1 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string zip_code { get; set; }
        public string county { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string alt_phone { get; set; }
        public string description { get; set; }
        public string hazards { get; set; }
        //public List<Delivery_barcodes> delivery_barcodes { get; set; }
        //public Delivery_barcodes[] delivery_barcodes { get; set; }
        //public JArray delivery_barcodes { get; set; }
        //public string delivery_barcodes { get; set; }
        public List<string> delivery_barcodes { get; set; }
        public List<string> pickup_barcodes { get; set; }
        public string assign_to_user_email { get; set; }
    }
}
