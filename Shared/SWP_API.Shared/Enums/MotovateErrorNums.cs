using SWP_API.Shared.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SWP_API.Shared.Enums
{
    [Help(@"string contactAction = ContactActionsEnum.Description();"), DataContract(Namespace = "MotovateOnTheMove.Shared.CodeLibrary.Enums", Name = "MotovateErrorsEnum")]
    public enum MotovateErrorsEnum
    {
        #region quote
        [Description("Cannot find quote for id."), FriendlyErrorMessage("Cannot find a quote for this Id."), EnumMember(Value = "QuoteDoesNotExist")]
        QuoteDoesNotExist = 5,
        [Description("Exception Thrown."), FriendlyErrorMessage("An exception was encountered during this request. The Error has been logged and forwarded to the developers for attention."), EnumMember(Value = "ExceptionEncountered")]
        ExceptionEncountered = 6,
        [Description("Data Entity Validation Exception."), FriendlyErrorMessage("An attempt was made to save invalid data. The Error has been logged and forwarded to the developers for attention."), EnumMember(Value = "DataValidationException")]
        DataValidationException = 7,
        [Description("Quote was already submitted to F and I."), FriendlyErrorMessage("This Quote was already submitted to F and I and cannot be processed."), EnumMember(Value = "QuotePreviouslySubmittedToFAndI")]
        QuotePreviouslySubmittedToFAndI = 8,
        [Description("There is not an active finance person at the dealership."), FriendlyErrorMessage("We were unable to find an active F and I person at your dealership, in the database."), EnumMember(Value = "NoFinancePersonAtDealership")]
        NoFinancePersonAtDealership = 9,
        [Description("OTP has already been signed"), FriendlyErrorMessage("This OTP has already been signed."), EnumMember(Value = "OtpHasAlreadyBeenSigned")]
        OtpHasAlreadyBeenSigned = 10,
        [Description("Vehicle not in stock"), FriendlyErrorMessage("This vehicle {0} has not been marked as arrived at the dealership or has already previously been delivered as New."), EnumMember(Value = "VehicleNotInStock")]
        VehicleNotInStock = 11,
        [Description("DLRAAC Date Not Valid"), FriendlyErrorMessage("DLRAAC Date in MTV Stock table is not valid."), EnumMember(Value = "DlraacDateNotValid")]
        DlraacDateNotValid = 12,
        [Description("The retail submitter could not submit due to validation errors."), FriendlyErrorMessage("The retail submitter encountered errors, please correct these before submitting again."), EnumMember(Value = "RetailSubmitterValidationErrors")]
        RetailSubmitterValidationErrors = 13,
        [Description("The OTP cannot be submitted due to missing fields."), FriendlyErrorMessage("The OTP cannot be submitted due to missing fields.  Please provide the missing information and submit again."), EnumMember(Value = "OtpCannotBeSubmittedDueToMissingFields")]
        OtpCannotBeSubmittedDueToMissingFields = 14,
        #endregion Quote

        #region Email
        [Description("HasHostedExchangeYN Param Missing"), FriendlyErrorMessage("HasHostedExchangeYN parameter is missing in database."), EnumMember(Value = "HasHostedExchangeYnParamMissing")]
        HasHostedExchangeYnParamMissing = 57,
        [Description("Smtp Url Param Missing"), FriendlyErrorMessage("SMTP Host Name parameter is missing in database."), EnumMember(Value = "SmtpUrlParamMissing")]
        SmtpUrlParamMissing = 58,
        [Description("Smtp Port Param Missing"), FriendlyErrorMessage("SMTP Port parameter is missing in database."), EnumMember(Value = "SmtpPortParamMissing")]
        SmtpPortParamMissing = 59,
        [Description("Smtp Relay Sender Param Missing"), FriendlyErrorMessage("SMTP Relay Sender username and password parameter is missing in database."), EnumMember(Value = "SmtpRelaySenderParamMissing")]
        SmtpRelaySenderParamMissing = 80,
        [Description("Smtp Relay Sender Address Param Missing"), FriendlyErrorMessage("SMTP Relay Sender Address parameter is missing in database."), EnumMember(Value = "SmtpRelaySenderAddressParamMissing")]
        SmtpRelaySenderAddressParamMissing = 81,
        [Description("Smtp Relay Host Param Missing"), FriendlyErrorMessage("SMTP Relay Sender Host parameter is missing in database."), EnumMember(Value = "SmtpRelaySenderHostParamMissing")]
        SmtpRelaySenderHostParamMissing = 82,
        [Description("Smtp Relay Port Param Missing"), FriendlyErrorMessage("SMTP Relay Sender Port parameter is missing in database."), EnumMember(Value = "SmtpRelaySenderPortParamMissing")]
        SmtpRelaySenderPortParamMissing = 83,
        [Description("Smtp SSL Param Missing"), FriendlyErrorMessage("SMTP SSL parameter is missing in database."), EnumMember(Value = "SmtpSSLParamMissing")]
        SmtpSSLParamMissing = 86,
        #endregion

    }
    public enum LeadStatusEnum
    {
        Unallocated = 0,
        Allocated = 1,
        Contacted = 2,
        Converted = 3,
        Cancelled = 4,
    }
    public enum UserRoles
    {
        CRMCOR = 1,
        DEAPRI = 2,
        FNIMEM = 3,
        SALEXE = 4,
        SALMAN = 5,
        STOCON = 6,
    }
    public enum UserDepartment
    {
        Used = 1,
        New = 2,
        ALL = 3
    }
    public enum IDTypes
    {
        [Description("RSA ID No.")]
        IL = 1,
        [Description("Passport")]
        P = 2,
        [Description("Non-RSA ID")]
        IF = 3,

    }
    public enum TitleEnums
    {
        Mr = 0,
        Mej = 1,
        Mnr = 2,
        Mrs = 3,
        Miss = 4,
        Mev = 5,
        Dr = 6,
        Eerw = 7,
        Prof = 8,
        Hon = 9,
        Me = 10,
        Rev = 11,
        Adv = 12,
        Bp = 13,
        Amb = 14,
        AO = 15,
        Brig = 16,
        Capt = 17,
        Col = 18,
        Lt = 19,
        Ds = 20,
        Sgt = 21,
        Supt = 22,
        Unk = 23,
        Comm = 24,
        Ms = 25,
    }
    public enum PricingCategoryEnum
    {
        Retail = 272,
        CO2Excluded = 23243
    }
    public enum OrderTypeEnum
    {
        NEW = 1,
        DEMO = 2,
        USED = 3,
        MASTERCARS = 4,
        PREOWNED = 5
    }
    public enum QuoteStatusEnum
    {
        [Description("DRAFT"), EnumMember(Value = "Draft")]
        Draft = 0,
        [Description("QUOTE SAVED"), EnumMember(Value = "QuoteSaved")]
        QuoteSaved = 1,
        [Description("QUOTE PRINTED"), EnumMember(Value = "QuotePrinted")]
        QuotePrinted = 2,
        [Description("FIN MANAGER APPROVAL"), EnumMember(Value = "FAndIApprovalRequired")]
        FAndIApprovalRequired = 3,
        [Description("APPLIED FOR FINANCE"), EnumMember(Value = "AppliedForFinance")]
        AppliedForFinance = 4,
        [Description("OTP PRINTED"), EnumMember(Value = "OtpPrinted")]
        OtpPrinted = 5,
        [Description("OTP SIGNED"), EnumMember(Value = "OtpSigned")]
        OtpSigned = 6,
        [Description("INVOICED"), EnumMember(Value = "Invoiced")]
        Invoiced = 7,
        [Description("DELIVERED"), EnumMember(Value = "VehicleDelivered")]
        VehicleDelivered = 8,
        [Description("ACTUALLY DELIVERED"), EnumMember(Value = "ActuallyDelivered")]
        ActuallyDelivered = 9,
        [Description("CANCELLED"), EnumMember(Value = "DealCancelled")]
        DealCancelled = 10,
        [Description("OTP ACCEPTED"), EnumMember(Value = "OtpAccepted")]
        OtpAccepted = 11,
        [Description("SENT FOR INVOICING"), EnumMember(Value = "SentForInvoicing")]
        SentForInvoicing = 12,
        [Description("SEND FOR INVOICING REJECTED"), EnumMember(Value = "SendForInvoicingRejected")]
        SendForInvoicingRejected = 13,
        [Description("SEND FOR INVOICING APPROVED"), EnumMember(Value = "SendForInvoicingApproved")]
        SendForInvoicingApproved = 14
    }
    public enum DocumentTypeEnum
    {
        [Description("Quote"), EnumMember(Value = "Quote")]
        Quote = 0,
        [Description("Offer to Purchase"),EnumMember(Value = "Otp")]
        Otp = 1
    }
}
