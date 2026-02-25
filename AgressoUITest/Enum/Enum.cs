using NUnit.Framework;
using WebUIFramework.Utils;

namespace AgressoUITest.Enum
{
    public enum WorkFlowStatus
    {
        Finished,
        Rejected
    }

    public enum SimpleSalesOrders
    {
        [StringValue("Simple sales orders")]
        SimpleSalesOrders,
    }

    public enum ExpenseData
    {
        Claim,
        AmountCurr,
        Amount,
        ExpenseCategory,
        ExpenseCategoryDescription,
        WorflowStatus,
        TransactionNumber,
    }

    public enum RequisitionCategory
    {
        [StringValue("price")]
        Price,

        [StringValue("price and Costc")]
        PriceAndCostc
    }

    public enum PurshaseOrderStatus
    {
        Ordered,
    }

    public enum ClientType
    {
        EA,
        EH,
        ET
    }

    public enum JobStatus
    {
        Active,
        Parked
    }
    
    public enum Task
    {
        Expense,
        Requisition,
        SalesOrder,
    }

    public enum Menu
    {
        Expense,
        Procurement,
        CustomerAndSalesOrder,
        Forms,
        Common,
        YourEmployment,
        SystemAdministration
    }

    public enum WorkFlowSteps
    {
        [StringValue("Approve sales order")]
        ApproveSalesOrder,

        [StringValue("Approve/Reject Overspend against Budget")]
        ApproveRejectOverspendAgainstBudget,

        [StringValue("Workflow in progress")]
        WorkFlowInProgress,

        [StringValue("AP Mgr Expenses supplier Bank Details Approval")]
        APMgrExpSupplierBankDetailsApproval,

        [StringValue("Bank details amendment rejected")]
        BankDetailsAmendmentRejected,

        [StringValue("New User Approval")]
        NewUserApproval,

        [StringValue("Delay to check Receipt attached")]
        DelayToCheckReceiptAttached,

        [StringValue("Attach Missing Receipt")]
        AttachMissingReceipt,

        [StringValue("Approved")]
        Approved
    }

    public enum Tasks
    {
        [StringValue("Attach Missing Receipt TransNo: ")]
        AttachMissingReceiptTransNo,

        [StringValue("Add Missing Requisition Attachment OrderNo: ")]
        AttachMissingRequisitionAttachmentOrderNo,
    }

    public enum MapImages
    {
        [StringValue("Active.svg")]
        Active,

        [StringValue("PausedBeforeNextMap.svg")]
        PausedTask,

        [StringValue("Finished.svg")]
        Finished,

        [StringValue("UserStep.svg")]
        UserStep
    }

    public enum BankDetails
    {
        BlankBankAccountNumber,
        BlankSortCode,
        BlankBankAccountNumberAndSortCode,
        FiveDigitSortCode,
        ValidDetails,
        SevenDigitBankAccountNumber,

        [StringValue("Invalid UK Bank details supplied")]
        InvalidUKBankDetailsSupplied,

        InvalidInput,
    }

    public enum UploadedFile
    {
        [StringValue("MAXFILE")]
        MaxFile,

        [StringValue("ALLOWEDFILE")]
        AllowedFile,
    }

    public enum ElementAttribute
    {
        [StringValue("title")]
        Title,

        [StringValue("value")]
        Value,

        [StringValue("readonly")]
        ReadOnly
    }

    public enum SalesOrders
    {
        [StringValue("Illegal tax code Previous value reapplied.")]
        IllegalTaxCodeMessage,

        [StringValue("Tax code: Illegal tax code")]
        IllegalTaxCodeIsNotCorrect,
    }

    public enum FileType
    {
        Doc,
        Pdf,
        Img
    }
}