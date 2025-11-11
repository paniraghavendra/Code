using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Http;
using System.Net.Http.Headers;
using TenderCareSystem.BO;
using System.Threading.Tasks;
//using System.Net.Http.Headers;
using System.Security.Authentication;
//using System.Text;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TenderCareSystem.Forms
{
    public partial class APITestForm : Form
    {

        private string address1;
        private string city;
        private string state;
        private string zip_code;
        private string county;
        private string phone;
        private string alt_phone;
        private string work_order_number;
        private string work_order_type;
        private string requested_timestamp;
        private string due_timestamp = string.Empty;
        private string name;
        private string description;
        private string hazards;
        private string assign_to_user_email;
        private List<string> delivery_barcodes ;
        private List<string> pickup_barcodes { get; set; }
        private List<Delivery_barcodes> delivery_barcodes_list = new List<Delivery_barcodes>();
        static HttpClient client = new HttpClient();

        public APITestForm()
        {
            InitializeComponent();
        }

        public APITestForm(string ManifestNumber, string requestedTimeStamp, string customerName)
        {
            InitializeComponent();
            this.work_order_number = ManifestNumber;
            this.requested_timestamp = requestedTimeStamp;
            this.name = customerName;
        }

        public async void APITestForm_Load(object sender, EventArgs e)
        {
            string response = await PostURI();
            if (response != null)
            {
                this.Close();
            }
        }


        public async Task<string> PostURI()
        {

            GetDataForAPICall(this.work_order_number);


            string cartsids = GetCartBarcodesFromManifestNumber(this.work_order_number);
            string response = string.Empty;
            //string postData = "{\"work_order_number\":\"DM-258000\",\"work_order_type\":\"STOP\",\"requested_timestamp\":\"2023-06-21T11:44Z\",\"due_timestamp\":\"2023-06-26T11:48Z\",\"address1\":\"410N.WabashSt.\",\"city\":\"Chicago\",\"state\":\"IL\",\"zip_code\":\"60611-3507\",\"county\":\"Chicago\",\"name\":\"TtumpInt'lHotel&Tower\",\"phone\":\"(402)315-9986\",\"alt_phone\":\"\",\"description\":\"STOPstpstop(281)573-9580\",\"hazards\":\"BADDOGONPREMISES\",\"delivery_barcodes\":[\"4610011707957\",\"4610011707940\"],\"pickup_barcodes\":[\"4610011707957\",\"4607065734114\"]}";

            var RequestObj = new APICallModel
            {
                work_order_number = this.work_order_number,
                work_order_type = this.work_order_type,
                requested_timestamp = this.requested_timestamp,
                due_timestamp = Classes.Common.ToUniversalIso8601(DateTime.Now),
                address1 = this.address1,
                city = this.city,
                state = this.state,
                zip_code = this.zip_code,
                county = this.county,
                name = this.name,
                phone = this.phone,
                alt_phone = this.alt_phone,
                description = this.description,
                hazards = this.hazards,
                delivery_barcodes = this.delivery_barcodes,
                pickup_barcodes = this.pickup_barcodes,
                assign_to_user_email = this.assign_to_user_email
            };

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            using (var client = new HttpClient())
            {

                string output = JsonConvert.SerializeObject(RequestObj);
                var content = new StringContent(output, Encoding.UTF8, "application/json");
                client.BaseAddress = new Uri("https://techdispatch-staging.kutirmobility.com/");
                //client.BaseAddress = new Uri("https://techdispatch.kutirmobility.com");


                //var byteArray = Encoding.ASCII.GetBytes("admin@clariontech.example.com:clariontech");
                var byteArray = Encoding.ASCII.GetBytes("tcis-integration@tendercarelaundry.com:Det1waeGeesei5Ix");

                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));


                client.DefaultRequestHeaders.Accept.Add(
                   new MediaTypeWithQualityHeaderValue("application/json"));

                try
                {
                    HttpResponseMessage result = await client.PostAsync("api/public/import_work_order", content);

                    if (result.IsSuccessStatusCode)
                    {
                        string apiResponse = await result.Content.ReadAsStringAsync();
                        response = result.StatusCode.ToString();
                    }
                }
                catch (Exception ex)
                {

                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
            }
            return response;
        }


        //public  async Task<string> PostURI()
        //{
        //    //Added by Umesh on 21/06/2023 for API integration

        //    //this.work_order_number = "DM-267195";
        //    GetDataForAPICall(this.work_order_number);

        //    string  cartsids = GetCartBarcodesFromManifestNumber(this.work_order_number);

        //    //this.delivery_barcodes_list = GetCartBarcodesFromManifestNumberNew(this.work_order_number);

        //    //List<Delivery_barcodes> filteredList = delivery_barcodes_list
        //    //.Where(Delivery_barcodes => !string.IsNullOrEmpty(Delivery_barcodes.barcode))
        //    //.ToList();

        //    //// Convert the filtered list of model objects to a JArray
        //    JArray jsonArrayT = new JArray(this.delivery_barcodes_list.Select(Delivery_barcodes =>
        //        new JObject
        //    {
        //        {"barcode", Delivery_barcodes.barcode},
        //        {"label", Delivery_barcodes.label}
        //    }
        //    ));


        //    JArray removedOuterBraces = new JArray(jsonArrayT.Children());
        //    Delivery_barcodes[] modelArray = delivery_barcodes_list.ToArray();

        //    //string testJson = jsonArrayT.ToString();

        //    //Delivery_barcodes[] modelObjectsArray = this.delivery_barcodes_list.ToArray();

        //    //JArray jsonArray = JArray.FromObject(delivery_barcodes_list);

        //    ////JsonArray jsonArray = JArray.FromObject(delivery_barcodes_list);

        //    ////string jsonArray = JsonConvert.SerializeObject(this.delivery_barcodes_list);

        //    //string JsonResult = jsonArray.ToString(Formatting.None);
        //    string response = string.Empty;
        //    //string postData = "{\"work_order_number\":\"DM-258000\",\"work_order_type\":\"STOP\",\"requested_timestamp\":\"2023-06-21T11:44Z\",\"due_timestamp\":\"2023-06-26T11:48Z\",\"address1\":\"410N.WabashSt.\",\"city\":\"Chicago\",\"state\":\"IL\",\"zip_code\":\"60611-3507\",\"county\":\"Chicago\",\"name\":\"TtumpInt'lHotel&Tower\",\"phone\":\"(402)315-9986\",\"alt_phone\":\"\",\"description\":\"STOPstpstop(281)573-9580\",\"hazards\":\"BADDOGONPREMISES\",\"delivery_barcodes\":[\"4610011707957\",\"4610011707940\"],\"pickup_barcodes\":[\"4610011707957\",\"4607065734114\"]}";


        //    //var postData = new APICallModel
        //    //{
        //    //    work_order_number = "DM-258811",
        //    //    work_order_type = "STOP",
        //    //    requested_timestamp = "2023-06-13T11:44Z",
        //    //    due_timestamp = "2023-06-14T11:48Z",
        //    //    address1 = "4637 Millbrook Terrace",
        //    //    city = "ELKHORN",
        //    //    state = "NE",
        //    //    zip_code = "68022-2486",
        //    //    county = "Douglas",
        //    //    name = "Landers Lalah C",
        //    //    phone = "(402) 315-9986",
        //    //    alt_phone = "",
        //    //    description = "STOP stp stop (281) 573-9580",
        //    //    hazards = "BAD DOG ON PREMISES",
        //    //    delivery_barcodes = modelArray,
        //    //    pickup_barcodes = null
        //    //};

        //    var RequestObj = new APICallModel
        //    {
        //        work_order_number = this.work_order_number,
        //        work_order_type = this.work_order_type,
        //        requested_timestamp = this.requested_timestamp,
        //        due_timestamp = Classes.Common.ToUniversalIso8601(DateTime.Now),
        //        address1 = this.address1,
        //        city = this.city,
        //        state = this.state,
        //        zip_code = this.zip_code,
        //        county = this.county,
        //        name = this.name,
        //        phone = this.phone,
        //        alt_phone = this.alt_phone,
        //        description = this.description,
        //        hazards = this.hazards,
        //        delivery_barcodes = modelArray,
        //        pickup_barcodes = this.pickup_barcodes,
        //        assign_to_user_email = this.assign_to_user_email
        //    };

        //    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

        //    using (var client = new HttpClient())
        //    {
        //        //var handler = new HttpClientHandler()
        //        //{
        //        //    SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls11 | SslProtocols.Tls
        //        //};

        //        //var client1 = new HttpClient(handler);

        //        string output = JsonConvert.SerializeObject(RequestObj);
        //        var content = new StringContent(output, Encoding.UTF8, "application/json");
        //        client.BaseAddress = new Uri("https://techdispatch-staging.kutirmobility.com/");
        //        //client.BaseAddress = new Uri("https://techdispatch.kutirmobility.com");


        //        var byteArray = Encoding.ASCII.GetBytes("admin@clariontech.example.com:clariontech");
        //        //var byteArray = Encoding.ASCII.GetBytes("tcis-integration@tendercarelaundry.com:Det1waeGeesei5Ix");                

        //        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                

        //        //var json = JsonSerializer.Serialize(RequestObj);
        //        // Add an Accept header for JSON format.
        //        //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Authorization", "Basic YWRtaW5AY2xhcmlvbnRlY2guZXhhbXBsZS5jb206Y2xhcmlvbnRlY2g=");
        //        client.DefaultRequestHeaders.Accept.Add(
        //           new MediaTypeWithQualityHeaderValue("application/json"));

        //        try
        //        {
        //            HttpResponseMessage result = await client.PostAsync("api/public/import_work_order", content);

        //            if (result.IsSuccessStatusCode)
        //            {
        //                string apiResponse = await result.Content.ReadAsStringAsync();
        //                response = result.StatusCode.ToString();
        //            }
        //        }
        //        catch (Exception ex)
        //        {

        //            Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //        }
        //    }
        //    return response;
        //}


        private void GetDataForAPICall(string manifestnumber) {
            this.work_order_type = "STOP";
            this.due_timestamp = "";
            this.county = "";
            this.description = "";
            this.hazards = "";
            this.delivery_barcodes = null;
            this.pickup_barcodes = null;
            this.assign_to_user_email = "";

            try
            {
                DataTable dt = new DataTable();
                dt = BL.Manifest.GetManifestDetailsForAPICall(this.work_order_number);

                if (dt.Rows.Count > 0)
                {
                    this.address1 = dt.Rows[0]["address1"].ToString();
                    this.city = dt.Rows[0]["city"].ToString();
                    this.state = dt.Rows[0]["state"].ToString();
                    this.zip_code = dt.Rows[0]["zip_code"].ToString();
                    this.phone = dt.Rows[0]["phone"].ToString();
                    this.alt_phone = dt.Rows[0]["alt_phone"].ToString();
                    if (string.IsNullOrEmpty(dt.Rows[0]["assign_to_user_email"].ToString()))
                    {
                        this.assign_to_user_email = "";
                    }
                    else
                    {
                        this.assign_to_user_email = dt.Rows[0]["assign_to_user_email"].ToString();
                    }

                }

                //CreateRequestDataString();
                //CallAPIWithRequestedData();




            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        
        }

        public string GetCartBarcodesFromManifestNumber(string manifestnumber)
        {
            string test = "";
            DataTable dt = new DataTable();
            dt = BL.Manifest.GetCartBarcodesFromManifestNumber(this.work_order_number);



            delivery_barcodes = new List<string>();
            this.delivery_barcodes_list = new List<Delivery_barcodes>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                   
                    if (string.IsNullOrEmpty(r["MachineRedableCartID"].ToString()))
                    {
                        test = test + "[" + r["HumanRedableCartID"].ToString() + "],";
                        delivery_barcodes.Add(r["HumanRedableCartID"].ToString());
                    }
                    else
                    {
                        test = test + "[" + r["MachineRedableCartID"].ToString() + "],";
                        delivery_barcodes.Add(r["MachineRedableCartID"].ToString());
                    }

                     var reqObj = new Delivery_barcodes
                        {

                            label =  r["HumanRedableCartID"].ToString() ,
                            barcode = "000000000000"
                        };
                     this.delivery_barcodes_list.Add(reqObj);

                }

                test = test.Remove(test.Length - 1);


            }

            return test;

        }

        public string GetCartBarcodesFromManifestNumberNew2(string manifestnumber)
        {
            string test = "";
            DataTable dt = new DataTable();
            dt = BL.Manifest.GetCartBarcodesFromManifestNumber(this.work_order_number);



            delivery_barcodes = new List<string>();

            if (dt.Rows.Count > 0)
            {
                test = "[";
                foreach (DataRow r in dt.Rows)
                {
                    string HumanId = r["HumanRedableCartID"].ToString();
                    string MachineId = r["MachineRedableCartID"].ToString();


                    if (string.IsNullOrEmpty(r["MachineRedableCartID"].ToString()))
                    {
                        var reqObj = new Delivery_barcodes
                        {

                            label = HumanId,
                            barcode = MachineId
                        };

                        test = test + "[" + r["HumanRedableCartID"].ToString() + "],";
                        delivery_barcodes.Add(r["HumanRedableCartID"].ToString());
                    }
                    else
                    {


                        test = test + "[" + r["MachineRedableCartID"].ToString() + "],";
                        delivery_barcodes.Add(r["MachineRedableCartID"].ToString());
                    }
                    var reqObjt = new Delivery_barcodes
                    {

                        label = HumanId,
                        barcode = MachineId
                    };

                    test = test + "[" + reqObjt.ToString() ;


                }

                test = test.Remove(test.Length - 1);


            }

            return test;

        }


        public List<Delivery_barcodes> GetCartBarcodesFromManifestNumberNew(string manifestnumber)
        {


        //    List<Dictionary<string, string>> modelDataList = new List<Dictionary<string, string>>
        //{
        //    new Dictionary<string, string> { { "Attribute1", "value1a" }, { "Attribute2", "value1b" } },
        //    new Dictionary<string, string> { { "Attribute1", "value2a" }, { "Attribute2", "value2b" } },
        //    new Dictionary<string, string> { { "Attribute1", "value3a" }, { "Attribute2", "value3b" } }
        //};


            var delivery_barcode_obj_list = new List<Delivery_barcodes>();
            DataTable dt = new DataTable();
            dt = BL.Manifest.GetCartBarcodesFromManifestNumber(this.work_order_number);

            if (dt.Rows.Count > 0)
            {

                //List<List<string>> modelDataList = new List<List<string>>
                //{
                //    new List<string> { "value1a", "value1b" },
                //    new List<string> { "value2a", "value2b" },
                //    new List<string> { "value3a", "value3b" }
                //};

                foreach (DataRow r in dt.Rows)
                {
                    string HumanId = r["HumanRedableCartID"].ToString();
                    string MachineId = r["MachineRedableCartID"].ToString();

                    if (string.IsNullOrEmpty(HumanId))
                    {
                        HumanId = "00000";
                    }
                    if (string.IsNullOrEmpty(MachineId))
                    {
                        MachineId = "000000000000";
                    }
                    var reqObj =  new Delivery_barcodes{

                        label = HumanId,
                        barcode = MachineId
                    };

                    delivery_barcode_obj_list.Add(reqObj);

                }

            }


            return delivery_barcode_obj_list;

        }



        public async Task<HttpResponseMessage> CallAPI()
        {
            HttpClient client = new HttpClient();
            string requestData = "{\"work_order_number\":\"DM-258758\",\"work_order_type\":\"STOP\",\"requested_timestamp\":\"2023-06-21T11:44Z\",\"due_timestamp\":\"2023-06-26T11:48Z\",\"address1\":\"410N.WabashSt.\",\"city\":\"Chicago\",\"state\":\"IL\",\"zip_code\":\"60611-3507\",\"county\":\"Chicago\",\"name\":\"TtumpInt'lHotel&Tower\",\"phone\":\"(402)315-9986\",\"alt_phone\":\"\",\"description\":\"STOPstpstop(281)573-9580\",\"hazards\":\"BADDOGONPREMISES\",\"delivery_barcodes\":[\"4610011707957\",\"4610011707940\"],\"pickup_barcodes\":[\"4610011707957\",\"4607065734114\"]}";
            var postData = new APICallModel
            {
                work_order_number = "DM-258810",
                work_order_type = "STOP",
                requested_timestamp = "2023-06-13T11:44Z",
                due_timestamp = "2023-06-14T11:48Z",
                address1 = "4637 Millbrook Terrace",
                city = "ELKHORN",
                state = "NE",
                zip_code = "68022-2486",
                county = "Douglas",
                name = "Landers Lalah C",
                phone = "(402) 315-9986",
                alt_phone = "",
                description = "STOP stp stop (281) 573-9580",
                hazards = "BAD DOG ON PREMISES",
                delivery_barcodes = null,
                pickup_barcodes = null
            };

            //var json = JsonSerializer.Serialize(weatherForecast);
            //commented by Umesh for testing
            //var content = new StringContent(postData.ToString(), Encoding.UTF8, "application/json");    

            var content = new StringContent(requestData, Encoding.UTF8, "application/json");
            client.BaseAddress = new Uri("https://techdispatch-staging.kutirmobility.com/");

            // Add an Accept header for JSON format.
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Authorization", "Basic YWRtaW5AY2xhcmlvbnRlY2guZXhhbXBsZS5jb206Y2xhcmlvbnRlY2g=");
            client.DefaultRequestHeaders.Accept.Add(
               new MediaTypeWithQualityHeaderValue("application/json"));

            // Get data response
            //var uri = new Uri("https://techdispatch-staging.kutirmobility.com/api/public/import_work_order");


            try
            {
                HttpResponseMessage response = await client.PostAsync("api/public/import_work_order", content);
                //string test = await response.Content.ReadAsStringAsync().Result;
                return response;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }            
        }

        //static async Task<string> PostURI()
        //{
        //    string response = string.Empty;
        //    string postData = "{\"work_order_number\":\"DM-258754\",\"work_order_type\":\"STOP\",\"requested_timestamp\":\"2023-06-21T11:44Z\",\"due_timestamp\":\"2023-06-26T11:48Z\",\"address1\":\"410N.WabashSt.\",\"city\":\"Chicago\",\"state\":\"IL\",\"zip_code\":\"60611-3507\",\"county\":\"Chicago\",\"name\":\"TtumpInt'lHotel&Tower\",\"phone\":\"(402)315-9986\",\"alt_phone\":\"\",\"description\":\"STOPstpstop(281)573-9580\",\"hazards\":\"BADDOGONPREMISES\",\"delivery_barcodes\":[\"4610011707957\",\"4610011707940\"],\"pickup_barcodes\":[\"4610011707957\",\"4607065734114\"]}";


        //    using (var client = new HttpClient())
        //    {

        //        var content = new StringContent(postData, Encoding.UTF8, "application/json");
        //        client.BaseAddress = new Uri("https://techdispatch-staging.kutirmobility.com/");

        //        // Add an Accept header for JSON format.
        //        //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Authorization", "Basic YWRtaW5AY2xhcmlvbnRlY2guZXhhbXBsZS5jb206Y2xhcmlvbnRlY2g=");

        //        var byteArray = Encoding.ASCII.GetBytes("admin@clariontech.example.com:clariontech");

        //        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));


        //        client.DefaultRequestHeaders.Accept.Add(
        //           new MediaTypeWithQualityHeaderValue("application/json"));

        //        try
        //        {
        //            HttpResponseMessage result = await client.PostAsync("api/public/import_work_order", content);

        //            if (result.IsSuccessStatusCode)
        //            {
        //                response = result.StatusCode.ToString();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
                    
        //            Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //        }
              
                
        //    }
        //    return response;
        //}
        //static async Task<string> PostURI()
        //{
        //    string response = string.Empty;
        //    string postData = "{\"work_order_number\":\"DM-258758\",\"work_order_type\":\"STOP\",\"requested_timestamp\":\"2023-06-21T11:44Z\",\"due_timestamp\":\"2023-06-26T11:48Z\",\"address1\":\"410N.WabashSt.\",\"city\":\"Chicago\",\"state\":\"IL\",\"zip_code\":\"60611-3507\",\"county\":\"Chicago\",\"name\":\"TtumpInt'lHotel&Tower\",\"phone\":\"(402)315-9986\",\"alt_phone\":\"\",\"description\":\"STOPstpstop(281)573-9580\",\"hazards\":\"BADDOGONPREMISES\",\"delivery_barcodes\":[\"4610011707957\",\"4610011707940\"],\"pickup_barcodes\":[\"4610011707957\",\"4607065734114\"]}";


        //    using (var client = new HttpClient())
        //    {
        //        //var handler = new HttpClientHandler()
        //        //{
        //        //    SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls11 | SslProtocols.Tls
        //        //};

        //        //var client1 = new HttpClient(handler);

        //        var content = new StringContent(postData, Encoding.UTF8, "application/json");
        //        client.BaseAddress = new Uri("https://techdispatch-staging.kutirmobility.com/");


        //        var byteArray = Encoding.ASCII.GetBytes("admin@clariontech.example.com:clariontech");

        //        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));


        //        // Add an Accept header for JSON format.
        //        //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Authorization", "Basic YWRtaW5AY2xhcmlvbnRlY2guZXhhbXBsZS5jb206Y2xhcmlvbnRlY2g=");
        //        client.DefaultRequestHeaders.Accept.Add(
        //           new MediaTypeWithQualityHeaderValue("application/json"));

        //        try
        //        {
        //            HttpResponseMessage result = await client.PostAsync("api/public/import_work_order", content);

        //            if (result.IsSuccessStatusCode)
        //            {
        //                response = result.StatusCode.ToString();
        //            }
        //        }
        //        catch (Exception ex)
        //        {

        //            Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //        }


        //    }
        //    return response;
        //}

              //public static string Method(string path)
              //{
              //    using (var client = new HttpClient())
              //    {
              //        var response = client.GetAsync(path).GetAwaiter().GetResult();
              //        if (response.IsSuccessStatusCode)
              //        {
              //            var responseContent = response.Content;
              //            return responseContent.ReadAsStringAsync().GetAwaiter().GetResult();
              //        }
              //    }
              //}               
        }

    }



                


//if (response.IsSuccessStatusCode)
//{
//    // Parse the response body
//    //var dataObjects = response.Content
//    //               .ReadAsAsync<IEnumerable<DataObject>>().Result;  
//    //foreach (var d in dataObjects)
//    //{
//    //    Console.WriteLine("{0}", d.Name);
//    //}
//}
//else
//{
//    Console.WriteLine("{0} ({1})", (int)response.StatusCode,
//                  response.ReasonPhrase);
//}


//HttpClient httpClient = new HttpClient();
//string apiUrl = "https://api.example.com/endpoint";

//String result = "";
//try
//{
//    // Prepare the request data
//    string requestData = "{\"work_order_number\":\"DM-258758\",\"work_order_type\":\"STOP\",\"requested_timestamp\":\"2023-06-21T11:44Z\",\"due_timestamp\":\"2023-06-26T11:48Z\",\"address1\":\"410N.WabashSt.\",\"city\":\"Chicago\",\"state\":\"IL\",\"zip_code\":\"60611-3507\",\"county\":\"Chicago\",\"name\":\"TtumpInt'lHotel&Tower\",\"phone\":\"(402)315-9986\",\"alt_phone\":\"\",\"description\":\"STOPstpstop(281)573-9580\",\"hazards\":\"BADDOGONPREMISES\",\"delivery_barcodes\":[\"4610011707957\",\"4610011707940\"],\"pickup_barcodes\":[\"4610011707957\",\"4607065734114\"]}";
//    //DM-258758
//    HttpContent content = new StringContent(requestData, Encoding.UTF8, "application/json");


//    httpClient.BaseAddress = new Uri(string.Format("{0}/{1}", "https://techdispatch-staging.kutirmobility.com/", "api/public/import_work_order"));
//    // Send the POST request

//    HttpResponseMessage response;
//    if (string.IsNullOrEmpty(requestData))
//    {
//        response = httpClient.GetAsync("").Result;  // Blocking call! Program will wait here until a response is received or a timeout occurs.
//    }
//    else
//    {
//        try
//        {
//            response = httpClient.GetAsync(requestData).Result;  // Blocking call! Program will wait here until a response is received or a timeout occurs.

//        }
//        catch (Exception ex)
//        {

//            Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
//        }
//    }

//    if (response.IsSuccessStatusCode)
//    {
//        // Parse the response body.
//        result = response.Content.ReadAsStringAsync().Result;  //Make sure to add a reference to System.Net.Http.Formatting.dll
//    }
//    //HttpResponseMessage response  = httpClient.GetAsync(requestData).Result;
//    //HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);
//    response.EnsureSuccessStatusCode(); // Throws an exception if the HTTP status is an error

//    //string responseBody = await response.Content.ReadAsStringAsync();
//}
//catch (HttpRequestException ex)
//{

//}

//httpClient.Dispose();