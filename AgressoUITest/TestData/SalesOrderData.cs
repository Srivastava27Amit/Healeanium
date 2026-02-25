using AgressoUITest.Config;
using System.IO;
using WebUIFramework.Json;
using WebUIFramework.Utils;

namespace AgressoUITest.TestData
{
    public class SalesOrderData
    {
        
        public string Customer { get; set; }
        public string ExternalReference { get; set; }
        public string TaxCode { get; set; }
        public string IllegalTaxCode { get; set; }
        public string Price { get; set; }
        public string ProductCode { get; set; }
        public string SuccessMessage { get; set; }
        public string OrderNo { get; set; }

        public SalesOrderData SalesOrderModel(string clientType)
        {
            string filePath = Path.Combine(ConfigManager.GetCurrentlyExecutingDirectory() + "TestData\\" + clientType, "SalesOrder.Json");
                return JsonConvertor.Deserialize<SalesOrderData>(File.ReadAllText(filePath));
        }
    }
}
