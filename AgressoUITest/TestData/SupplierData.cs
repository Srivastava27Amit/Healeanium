using AgressoUITest.Config;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebUIFramework.Json;
using WebUIFramework.Utils;

namespace AgressoUITest.TestData.EA
{
    public class SupplierData
    {
        public List<string> SupplierIDs { get; set; }
        public List<string> WarningSupplierIDs { get; set; }
        public SupplierData SupplierDataModel
        {
            get
            {
                string filePath = Path.Combine(ConfigManager.GetCurrentlyExecutingDirectory() + "TestData\\" + ApplicationConfiguration.Client, "Supplier.Json");
                var supplierData = JsonConvertor.Deserialize<SupplierData>(File.ReadAllText(filePath));
                Random random = new Random();
                int randomIndex = random.Next(supplierData.SupplierIDs.Count);
                string randomSupplierID = supplierData.SupplierIDs[randomIndex];
                supplierData.SupplierIDs = new List<string> { randomSupplierID };
                return supplierData;
            }
        }
    }
}

