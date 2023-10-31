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
}
