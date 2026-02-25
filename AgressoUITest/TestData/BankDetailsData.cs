using AgressoUITest.Config;
using OpenQA.Selenium.DevTools.V113.FedCm;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebUIFramework.Json;
using WebUIFramework.Utils;

namespace AgressoUITest.TestData
{
    public class BankDetailsData
    {
        public string Description { get; set; }
        public string BankAccountNumber { get; set; }
        public string SortCode { get; set; }
        public string BlankBankAccountNumber { get; set; }
        public string BlankSortCode { get; set; }
        public string AbortComment { get; set; }
        public string FormId { get; set; }

        public BankDetailsData BankDetailsDataModel
        {
            get
            {
                string filePath = Path.Combine(ConfigManager.GetCurrentlyExecutingDirectory() + "TestData\\" + ApplicationConfiguration.Client, "BankDetails.Json");
                return JsonConvertor.Deserialize<BankDetailsData>(File.ReadAllText(filePath));
            }
            set { }
        }
    }
}