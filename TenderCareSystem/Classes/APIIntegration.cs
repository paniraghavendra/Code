using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using TenderCareSystem.BO;

namespace TenderCareSystem.Classes
{
    public class APIIntegration
    {

        public static async Task<string> PostURI(APICallModel objModel)
        {
            string response = string.Empty;          

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            using (var client = new HttpClient())
            {
                string output = JsonConvert.SerializeObject(objModel);
                var content = new StringContent(output, Encoding.UTF8, "application/json");
                client.BaseAddress = new Uri("https://techdispatch-staging.kutirmobility.com/");

                var byteArray = Encoding.ASCII.GetBytes("admin@clariontech.example.com:clariontech");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));           
                client.DefaultRequestHeaders.Accept.Add(
                   new MediaTypeWithQualityHeaderValue("application/json"));
                try
                {
                    HttpResponseMessage result = await client.PostAsync("api/public/import_work_order", content);

                    if (result.IsSuccessStatusCode)
                    {
                        response = result.StatusCode.ToString();
                    }
                }
                catch (Exception ex)
                {
                    ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
            }
            return response;
        }
    }
}
