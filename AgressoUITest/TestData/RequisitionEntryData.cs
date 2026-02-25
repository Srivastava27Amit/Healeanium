using AgressoUITest.Config;
using System.IO;
using WebUIFramework.Json;
using WebUIFramework.Utils;

namespace AgressoUITest.TestData
{
    public class RequisitionEntryData
    {
        public string RequisitionNumber { get; set; }
        public string Supplier { get; set; }
        public string YourReference { get; set; }
        public string MessageToSupplier { get; set; }
        public string Email { get; set; }
        public string Price { get; set; }
        public string ProductCode { get; set; }
        public string Project { get; set; }
        public string DeliveryAddress { get; set; }
        public string SuccessMessage { get; set; }

        private bool _IsManipulateRequisitionLine = false;

        public string JobId { get; set; }
        public string PO01OriginalJob { get; set; }
        public string PO19OriginalJob { get; set; }
        public string PO01AutomationJob { get; set; }
        public string PO19AutomationJob { get; set; }
        public string ScheduleId { get; set; }
        public string Client { get; set; }
        public bool IsDocumentAttached { get; set; } = true;
        public string ChangedProductCode { get; set; }

        public bool IsManipulateRequisitionLine
        {
            get { return _IsManipulateRequisitionLine; }
            set { _IsManipulateRequisitionLine = value; }
        }

        public RequisitionEntryData RequisitionEntryModel(string clientType)
        {
            string filePath = Path.Combine(ConfigManager.GetCurrentlyExecutingDirectory() + "TestData\\" + clientType, "RequisitionEntry.Json");
            return JsonConvertor.Deserialize<RequisitionEntryData>(File.ReadAllText(filePath));
        }
    }
}