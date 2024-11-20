using ExpertPdf.HtmlToPdf;
using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Models.RequestObjects;
using SWP_API.Models.ResponseObjects;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Xsl;

namespace SWP_API.BL.Features
{
    public class PdfGenerator
    {
        #region (Building Helpers)
        private static void PrepXmlNode(XmlDocument xmlDocument, XmlElement element, string name, string value)
        {
            element.AppendChild(CreateXmlElement(xmlDocument, name, value));
        }
        private static string FilterParameter(IEnumerable<ParameterDto> parameters, string category, string code)
        {
            return parameters.FirstOrDefault(p => p.CATEGORY == category && p.CODE == code)?.PARAM_VALUE;
        }
        private static string FilterParameterWithDealerID(IEnumerable<ParameterDto> parameters, string category, string code, int DealerID)
        {
            return parameters.FirstOrDefault(p => p.CATEGORY == category && p.CODE == code && p.DEALER_ID == DealerID)?.PARAM_VALUE;
        }
        private static string AddAllTheDecimals(IEnumerable<decimal> decimals, string CurrencySymbol)
        {
            return decimals.Sum().ConvertDecimalToCurrencyString(CurrencySymbol ?? "");
        }
        private static XmlElement CreateXmlElement(XmlDocument xmlDocument, string name, string value)
        {
            var xmlNode = xmlDocument.CreateElement(name);
            if (!string.IsNullOrEmpty(value))
            {
                xmlNode.AppendChild(xmlDocument.CreateTextNode(value));
            }
            return xmlNode;
        }
        private static XmlElement CreateNewDocumentNode(XmlDocument xmlDocument, string name)
        {
            var element = xmlDocument.CreateElement(name);
            xmlDocument.DocumentElement?.AppendChild(element);
            return element;
        }
        private static void PrepXmlAttribute(XmlDocument xmlDocument, XmlElement element, string name, string value)
        {
            element.Attributes.Append(CreateXmlAttribute(xmlDocument, name, value));
        }

        private static XmlAttribute CreateXmlAttribute(XmlDocument xmlDocument, string name, string value)
        {
            var result = xmlDocument.CreateAttribute(name);
            result.Value = value ?? "";
            return result;
        }
        #endregion
        public async Task<XmlDocument> CreateXmlDocumentForAutoQuoteCreate(QuoteDto quoteDto, DealerDto dealerDto, ContactDto contactDto, UserDto userDto, string FullXmlCreationPath)
        {

            using (var lookupLogic = new LookupLogic())
            using (var dealerLogic = new DealerLogic())
            using (var contactLogic = new ContactLogic())
            using (var userLogic = new UserLogic())
            using (var paramLogic = new ParameterLogic())
            {
                var parameters = await paramLogic.GetAllByDealerId(quoteDto.DEALER_ID);
                var lookups = await lookupLogic.GetByDealerId(quoteDto.DEALER_ID);
                var xmlDocument = new XmlDocument();
                xmlDocument.AppendChild(xmlDocument.CreateXmlDeclaration("1.0", "utf-8", null));

                var xmlRoot = xmlDocument.CreateElement("QUOTE");
                xmlDocument.AppendChild(xmlRoot);


                PrepXmlNode(xmlDocument, xmlRoot, "CURRENT_DATE", DateTime.Now.ToShortDateString());

                // Begin: populate the Proposal node with the details relating to the proposal
                PrepXmlNode(xmlDocument, xmlRoot, "CURRENT_DATE_LONG", DateTime.Now.ToLongDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "CURRENT_TIME", DateTime.Now.ToString("h:mm:ss tt"));

                PrepXmlNode(xmlDocument, xmlRoot, "QUANTITY", "1");
                PrepXmlNode(xmlDocument, xmlRoot, "CURRENT", "1");
                PrepXmlNode(xmlDocument, xmlRoot, "FINAL_YN", "1");

                PrepXmlNode(xmlDocument, xmlRoot, "Is_IX_Quote", quoteDto.IsIXQuote == true ? "Y" : "N");
                PrepXmlNode(xmlDocument, xmlRoot, "DEALER_ID", quoteDto.DEALER_ID.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "QUOTE_NO", quoteDto.QUOTE_NO.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "BRAND", quoteDto.BRAND);
                PrepXmlNode(xmlDocument, xmlRoot, "MODEL_CODE", quoteDto.MODEL_CODE);
                PrepXmlNode(xmlDocument, xmlRoot, "MODEL_DESC", quoteDto.MODEL_DESC);
                PrepXmlNode(xmlDocument, xmlRoot, "CREATED_BY", quoteDto.CREATED_BY);
                PrepXmlNode(xmlDocument, xmlRoot, "DATE_CREATED", quoteDto.DATE_CREATED.ToShortDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "UPDATED_BY", quoteDto.UPDATED_BY);
                PrepXmlNode(xmlDocument, xmlRoot, "DATE_UPDATED", quoteDto.DATE_UPDATED?.ToShortDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "CAR_DELIVERED_WHEN", quoteDto.CAR_DELIVERED_WHEN?.ToShortDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "OTP_SIGNED_WHEN", quoteDto.OTP_SIGNED_WHEN?.ToShortDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "PRICE_DATE", quoteDto.PRICE_DATE.ToShortDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "DATE_REG", quoteDto.DATE_REG?.ToShortDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "BODY_CODE", quoteDto.BODY_CODE);
                PrepXmlNode(xmlDocument, xmlRoot, "VIN_NO", quoteDto.VIN_NO);
                PrepXmlNode(xmlDocument, xmlRoot, "MILEAGE", quoteDto.MILEAGE);
                PrepXmlNode(xmlDocument, xmlRoot, "ENGINE_NO", quoteDto.ENGINE_NO);
                PrepXmlNode(xmlDocument, xmlRoot, "FIRST_REG_DATE", quoteDto.FIRST_REG_DATE?.ToShortDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "EXT_LAC_DESC", quoteDto.EXT_LAC_DESC);
                PrepXmlNode(xmlDocument, xmlRoot, "EXT_COLOUR_CODE", quoteDto.EXT_COLOUR_CODE);
                PrepXmlNode(xmlDocument, xmlRoot, "EXT_COLOUR_DESC", quoteDto.EXT_COLOUR_DESC);
                PrepXmlNode(xmlDocument, xmlRoot, "INT_TRIM_CODE", quoteDto.INT_TRIM_CODE);
                PrepXmlNode(xmlDocument, xmlRoot, "INT_TRIM_DESC", quoteDto.INT_TRIM_DESC);
                PrepXmlNode(xmlDocument, xmlRoot, "INT_TRIMTYPE_DESC", quoteDto.INT_TRIMTYPE_DESC);
                PrepXmlNode(xmlDocument, xmlRoot, "REG_NO", quoteDto.REG_NO);
                PrepXmlNode(xmlDocument, xmlRoot, "DISPLAY_MODEL_YEAR", quoteDto.DISPLAY_MODEL_YEAR.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "EXT_PICNAME", quoteDto.EXT_PICNAME);
                PrepXmlNode(xmlDocument, xmlRoot, "INT_PICNAME", quoteDto.INT_PICNAME);
                PrepXmlNode(xmlDocument, xmlRoot, "CUSTOMER_ORDER_NUMBER", quoteDto.CUSTOMER_ORDER_NUMBER);

                PrepXmlNode(xmlDocument, xmlRoot, "ORDER_TYPE", lookups.FirstOrDefault(p => p.ID == quoteDto.PRICE_CATEGORY_ID)?.DESCRIPTION);
                PrepXmlNode(xmlDocument, xmlRoot, "FREEDOM_OF_CHOICE", quoteDto.FREEDOM_OF_CHOICE);
                PrepXmlNode(xmlDocument, xmlRoot, "REG_AUTHORITY", quoteDto.REG_AUTHORITY);

                PrepXmlNode(xmlDocument, xmlRoot, "SALES_TYPE", quoteDto.SALES_TYPE);
                PrepXmlNode(xmlDocument, xmlRoot, "SERIES_CODE", quoteDto.SERIES_CODE);
                PrepXmlNode(xmlDocument, xmlRoot, "SERIES_DESC", quoteDto.SERIES_DESC);
                PrepXmlNode(xmlDocument, xmlRoot, "USER_NOTES", $@"{quoteDto.USER_NOTES?.Trim()}");
                PrepXmlNode(xmlDocument, xmlRoot, "NOTE_TOP", quoteDto.NOTE_TOP_YN);
                PrepXmlNode(xmlDocument, xmlRoot, "VALID_UNTIL", quoteDto.VALID_UNTIL.ToShortDateString());

                PrepXmlNode(xmlDocument, xmlRoot, "SELL_TO_COMPANY_YN", quoteDto.COMPANY_NO > 0 ? "Y" : "N");
                PrepXmlNode(xmlDocument, xmlRoot, "ID_ATTACHED", quoteDto.CONN_DRIVE_ATTACHED_IDNUM);
                PrepXmlNode(xmlDocument, xmlRoot, "LOCAL_PRICE_EXCL", quoteDto.LOCAL_PRICE_EXCL.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "LOCAL_VAT_AMOUNT", quoteDto.LOCAL_VAT_AMOUNT.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "LOCAL_PRICE", quoteDto.LOCAL_PRICE.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "STOCK_NO", quoteDto.STOCK_NO);
                PrepXmlNode(xmlDocument, xmlRoot, "PNA_OPTIONS", quoteDto.PNA_OPTIONS.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "SCHEME", quoteDto.SCHEME.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "CPS", quoteDto.CPS.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "BANK_INSURANCE", quoteDto.BANK_INSURANCE.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "AD_COVER", quoteDto.AD_COVER.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "MOTOR_CLUB", quoteDto.MOTOR_CLUB.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "OTHER_ACCESSORIES", quoteDto.OTHER_ACCESSORIES.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "SHOW_THANK_YOU_MSG", quoteDto.SHOW_THANK_YOU_MSG);
                PrepXmlNode(xmlDocument, xmlRoot, "LOCAL_PRINCIPAL_DEBT", quoteDto.LOCAL_PRINCIPAL_DEBT.ToString());
                PrepXmlNode(xmlDocument, xmlRoot, "MM_CODE", quoteDto.MM_CODE);
                PrepXmlNode(xmlDocument, xmlRoot, "CONDITION", quoteDto.CONDITION);
                PrepXmlNode(xmlDocument, xmlRoot, "MC_MECH_CHECK_NO", quoteDto.MC_MECH_CHECK_NO);
                PrepXmlNode(xmlDocument, xmlRoot, "MC_POLICY_SALES_DATE",
                    quoteDto.MC_POLICY_SALES_DATE?.ToShortDateString());
                PrepXmlNode(xmlDocument, xmlRoot, "MC_POLICY_NO", quoteDto.MC_POLICY_NO);
                PrepXmlNode(xmlDocument, xmlRoot, "MC_WARRANTY_EXTENSION", quoteDto.MC_WARRANTY_EXTENSION);
                PrepXmlNode(xmlDocument, xmlRoot, "MANUF_JOB_NO", quoteDto.MANUF_JOB_NO);
                PrepXmlNode(xmlDocument, xmlRoot, "FLEET_CODE", quoteDto.FLEET_CODE);


                // End: populate the Proposal node with the details relating to the proposal

                // Begin: add the header info
                var headerElement = CreateNewDocumentNode(xmlDocument, "HEADER");
                PrepXmlNode(xmlDocument, headerElement, "HEADING", "QUOTATION");
                // End: add the header info


                // Begin: add the costs details
                var costElement = CreateNewDocumentNode(xmlDocument, "COSTS");

                PrepXmlNode(xmlDocument, costElement, "ADMIN_FEE", quoteDto.SUNDRIES.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "CO2_TAX", quoteDto.CO2_TAX?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));


                PrepXmlNode(xmlDocument, costElement, "DISCOUNT",
                    "-" + quoteDto.DISCOUNT_AMOUNT.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "EXTENDED_WARRANTY",
                    quoteDto.EXTENDED_WARRANTY?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));

                PrepXmlNode(xmlDocument, costElement, "FAP", quoteDto.FAP?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "FINANCE_REBATE",
                    quoteDto.FINANCE_REBATE?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "FLEET_REBATE",
                    quoteDto.FLEET_REBATE?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "LICENCE_AND_REG_FEE",
                    quoteDto.LICENCE_AND_REG_FEE.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "LICENCE_AND_REG_COST",
                    "-" + quoteDto.LICENCE_AND_REG_COST?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "ON_THE_ROAD_FEE",
                    quoteDto.ON_THE_ROAD_FEE?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "PDI_COST",
                    "-" + quoteDto.PDI_COST?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "PDI_FEE",
                    quoteDto.PRE_DELIVERY_FEE?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "VEHICLE_PRICE",
                    quoteDto.VEHICLE_PRICE.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "FINANCIAL_SERVICE_PROVIDER_FEE",
                    quoteDto.FINANCE_SERVICE_PROV_FEE?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "TOTAL_PROFIT_ON_VAPS",
                    quoteDto.VAP_OPTIONS.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "VEHICLE_COST",
                    "-" + quoteDto.VEHICLE_COST?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, costElement, "TOTAL_ADMIN", AddAllTheDecimals(new List<decimal>
                {
                    quoteDto.SUNDRIES,
                    quoteDto.PRE_DELIVERY_FEE ?? 0,
                    quoteDto.LICENCE_AND_REG_FEE,
                    quoteDto.ON_THE_ROAD_FEE ?? 0,
                    quoteDto.FINANCE_SERVICE_PROV_FEE ?? 0
                }, dealerDto.CURRENCY_SYMBOL));


                // Begin: add the finance details
                var financeElement = CreateNewDocumentNode(xmlDocument, "FINANCE");

                //todo: redo all of these lookupsets ef-ups
                PrepXmlNode(xmlDocument, financeElement, "BANK_NAME", quoteDto.BANK_NAME);
                PrepXmlNode(xmlDocument, financeElement, "BRANCH_NAME", quoteDto.BRANCH_NAME);
                PrepXmlNode(xmlDocument, financeElement, "BRANCH_CODE", quoteDto.BRANCH_CODE);
                PrepXmlNode(xmlDocument, financeElement, "BRANCH_ADDRESS", quoteDto.BRANCH_ADDRESS);
                PrepXmlNode(xmlDocument, financeElement, "BRANCH_CONTACT_PERSON", quoteDto.BRANCH_CONTACT_PERSON);
                PrepXmlNode(xmlDocument, financeElement, "BRANCH_CONTACT_TELNO", quoteDto.BRANCH_CONTACT_TELNO);
                PrepXmlNode(xmlDocument, financeElement, "BRANCH_CONTACT_FAX", quoteDto.BRANCH_CONTACT_FAX);
                PrepXmlNode(xmlDocument, financeElement, "BRANCH_CLNT_ACCOUNT_NO", quoteDto.BRANCH_CLNT_ACCOUNT_NO);
                PrepXmlNode(xmlDocument, financeElement, "BRANCH_VAT_REG", quoteDto.BRANCH_VAT_REG);

                var MinusDiscount = quoteDto.DISCOUNT_AMOUNT;
                MinusDiscount = MinusDiscount * -1;
                //just check here stock sellingprice vs baseprice
                PrepXmlNode(xmlDocument, financeElement, "VEHICLE_PRICE", AddAllTheDecimals(new List<decimal>
                {
                 quoteDto.VEHICLE_PRICE,
                 MinusDiscount,
                    quoteDto.EXT_COLOUR_PRICE,
                    quoteDto.INT_TRIM_PRICE,
                }, dealerDto.CURRENCY_SYMBOL));
                //PrepXmlNode(xmlDocument, financeElement, "VEHICLE_PRICE",
                //        quoteDto.VEHICLE_PRICE.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                //todo: this may be wrong
                PrepXmlNode(xmlDocument, financeElement, "BASE_PRICE",
                    quoteDto.VEHICLE_PRICE.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "VEHICLE_COST",
                    quoteDto.VEHICLE_COST?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "TOTAL_VAT_AMOUNT",
                    quoteDto.TOTAL_VAT_AMOUNT.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                //just check here again
                PrepXmlNode(xmlDocument, financeElement, "TOTAL_AMOUNT_VATABLE",
                    (quoteDto.TOTAL_VEHICLE_COST - quoteDto.LICENCE_AND_REG_COST ?? 0).ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "TOTAL_VEHICLE_COST_EX_TAX",
                    quoteDto.TOTAL_VEHICLE_COST_EX_TAX.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "TOTAL_VEHICLE_COST",
                    quoteDto.TOTAL_VEHICLE_COST.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "CO2_TAX", quoteDto.CO2_TAX?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "TOTAL_EXTRAS", AddAllTheDecimals(new List<decimal>
                {
                    //quoteDto.EXT_COLOUR_PRICE,
                    //quoteDto.INT_TRIM_PRICE,
                    quoteDto.MANUF_FITTED_OPTIONS,
                    quoteDto.DEALER_ADDED_OPTIONS,
                    quoteDto.VAP_OPTIONS
                }, dealerDto.CURRENCY_SYMBOL));
                PrepXmlNode(xmlDocument, financeElement, "EXT_COLOUR_PRICE",
                    quoteDto.EXT_COLOUR_PRICE.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "INT_TRIM_PRICE",
                    quoteDto.INT_TRIM_PRICE.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "MANUF_FITTED_OPTIONS",
                    quoteDto.MANUF_FITTED_OPTIONS.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "DEALER_ADDED_OPTIONS",
                    quoteDto.DEALER_ADDED_OPTIONS.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "VAP_OPTIONS",
                    quoteDto.VAP_OPTIONS.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "TOTAL_TRADEIN",
                    quoteDto.TRADEIN_TOTALOFFERED?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "REFUNDED",
                    quoteDto.TRADEIN_REFUND?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));

                var totalDeductions = quoteDto.TRADEIN_EQUITY + quoteDto.EXTRA_CASH_DEPOSIT + quoteDto.DEPOSIT_AMOUNT +
                                      quoteDto.FUTURE_DEPOSIT_AMOUNT +
                                      (FilterParameter(parameters, "QUOTES", "DISCOUNT_BEFORE_TAX") != "Y"
                                          ? quoteDto.DISCOUNT_AMOUNT
                                          : 0);
                PrepXmlNode(xmlDocument, financeElement, "TOTAL_DEDUCTIONS",
                    (totalDeductions).ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));

                //financeElement.AppendChild(xmlDocument.CreateElement("TOTAL_DEDUCTIONS").AppendChild(xmlDocument.CreateTextNode((quoteDto.tradeinEquity + quoteDto.extraCashDeposit + quoteDto.depositAmount + quoteDto.futureDepositAmount +
                //(FilterParameter(parameters,"QUOTES").ToList()?
                //.FirstOrDefault(p => p.code == "LIC_VAT_YN")?
                //.paramValue == "Y" ? quoteDto.discountAmount : 0) - (quoteDto.tradeinEquity < 0 ? quoteDto.tradeinEquity : 0)).ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""))));
                PrepXmlNode(xmlDocument, financeElement, "TRADEIN_EQUITY",
                    quoteDto.TRADEIN_EQUITY.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "EXTRA_CASH_DEPOSIT",
                    quoteDto.EXTRA_CASH_DEPOSIT.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "DEPOSIT_AMOUNT",
                    quoteDto.DEPOSIT_AMOUNT.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "FUTURE_DEPOSIT_AMOUNT",
                    quoteDto.FUTURE_DEPOSIT_AMOUNT.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "DISCOUNT_AMOUNT",
                    quoteDto.DISCOUNT_AMOUNT.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "RESIDUAL_AMOUNT",
                    quoteDto.RESIDUAL_AMOUNT.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "FACTORY_ASSISTANCE",
                    quoteDto.FACTORY_ASSISTANCE?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "DEPOSIT_PERC", quoteDto.DEPOSIT_PERC.ToString());
                PrepXmlNode(xmlDocument, financeElement, "FUTURE_DEPOSIT_PERC", quoteDto.FUTURE_DEPOSIT_PERC.ToString());
                PrepXmlNode(xmlDocument, financeElement, "DISCOUNT_PERC", quoteDto.DISCOUNT_PERC.ToString());
                PrepXmlNode(xmlDocument, financeElement, "RESIDUAL_PERC", quoteDto.RESIDUAL_PERC.ToString());
                PrepXmlNode(xmlDocument, financeElement, "PRICE_GROUP",
                    lookups.FirstOrDefault(p => p.ID == quoteDto.PRICE_CATEGORY_ID)?.DESCRIPTION);
                PrepXmlNode(xmlDocument, financeElement, "FINANCE_METHOD", quoteDto.FINANCE_METHOD);
                PrepXmlNode(xmlDocument, financeElement, "FINANCE_AMOUNT",
                    quoteDto.BALANCE_PAYABLE?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "INTEREST_RATE", quoteDto.INTEREST_RATE.ToString());
                PrepXmlNode(xmlDocument, financeElement, "PAY_IN_ADVANCE", quoteDto.PAY_IN_ADVANCE_YN);
                PrepXmlNode(xmlDocument, financeElement, "INSTALLMENT_MONTHS_1",
                    (quoteDto.INSTALLMENT_MONTHS_1 - (quoteDto.RESIDUAL_AMOUNT > 0 ? 1 : 0)).ToString());
                PrepXmlNode(xmlDocument, financeElement, "INSTALLMENT_1",
                    quoteDto.INSTALLMENT_1?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "INSTALLMENT_MONTHS_2",
                    (quoteDto.INSTALLMENT_MONTHS_2 - (quoteDto.RESIDUAL_AMOUNT > 0 ? 1 : 0)).ToString());
                PrepXmlNode(xmlDocument, financeElement, "INSTALLMENT_2",
                    quoteDto.INSTALLMENT_2?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "INSTALLMENT_MONTHS_3",
                    (quoteDto.INSTALLMENT_MONTHS_3 - (quoteDto.RESIDUAL_AMOUNT > 0 ? 1 : 0)).ToString());
                PrepXmlNode(xmlDocument, financeElement, "INSTALLMENT_3",
                    quoteDto.INSTALLMENT_3?.ConvertDecimalToCurrencyString(dealerDto.CURRENCY_SYMBOL ?? ""));
                PrepXmlNode(xmlDocument, financeElement, "INVOICE_NO", quoteDto.INVOICE_NO);
                // End: add the finance details



                // Begin: add the dealer information to the XML
                var dealerElement = CreateNewDocumentNode(xmlDocument, "DEALER");
                var newDealerParams = parameters;
                //This is for franchise dealers only
                string AllQUoteForSpecificDealer = FilterParameterWithDealerID(parameters, "QUOTES", "Allow_Quote_For_Specific_Dealer", dealerDto.DEALER_ID) ?? "N";
                {
                    var oldDealer = (await dealerLogic.GetByIdAsync(new Shared.RequestObjects.GetByIdRequest<DealerDto>(quoteDto.DEALER_ID))).Item;
                    if (AllQUoteForSpecificDealer == "Y" && quoteDto.Quoted_DealerID > 0)
                    {
                        dealerDto = (await dealerLogic.GetByIdAsync(new Shared.RequestObjects.GetByIdRequest<DealerDto>(quoteDto.Quoted_DealerID))).Item;
                        newDealerParams = await paramLogic.GetAllByDealerId((int)quoteDto.Quoted_DealerID);
                        if (dealerDto?.DEALER_ID == 0)
                        {
                            dealerDto = oldDealer;
                        }
                    }
                }
                PrepXmlNode(xmlDocument, dealerElement, "DEALER_CODE", dealerDto.DEALER_CODE.ToString());
                PrepXmlNode(xmlDocument, dealerElement, "DEALER_NAME", dealerDto.DEALER_NAME);
                PrepXmlNode(xmlDocument, dealerElement, "VAT_REG", dealerDto.VAT_REG);
                PrepXmlNode(xmlDocument, dealerElement, "FSP_NO", dealerDto.FSP_NO);
                PrepXmlNode(xmlDocument, dealerElement, "CURRENCY_SYMBOL", dealerDto.CURRENCY_SYMBOL);
                PrepXmlNode(xmlDocument, dealerElement, "CURRENCY_POSITION", dealerDto.CURRENCY_POSITION);
                PrepXmlNode(xmlDocument, dealerElement, "EXCHANGE_RATE", dealerDto.EXCHANGE_RATE.ToString());
                PrepXmlNode(xmlDocument, dealerElement, "LOCAL_TAX_RATE", dealerDto.LOCAL_TAX_RATE.ToString());
                PrepXmlNode(xmlDocument, dealerElement, "EMAIL", dealerDto.EMAIL);
                PrepXmlNode(xmlDocument, dealerElement, "TEL1_NUMBER", dealerDto.TEL1_NUMBER);
                PrepXmlNode(xmlDocument, dealerElement, "TEL1_CODE", dealerDto.TEL1_CODE);
                PrepXmlNode(xmlDocument, dealerElement, "TEL2_NUMBER", dealerDto.TEL2_NUMBER);
                PrepXmlNode(xmlDocument, dealerElement, "TEL2_CODE", dealerDto.TEL2_CODE);
                PrepXmlNode(xmlDocument, dealerElement, "FAX_NUMBER", dealerDto.FAX_NUMBER);
                PrepXmlNode(xmlDocument, dealerElement, "FAX_CODE", dealerDto.FAX_CODE);
                PrepXmlNode(xmlDocument, dealerElement, "URL", "");
                PrepXmlNode(xmlDocument, dealerElement, "PHYS_ADDRESS_LINE_1", dealerDto.PHYS_ADDRESS_LINE_1);
                PrepXmlNode(xmlDocument, dealerElement, "PHYS_ADDRESS_LINE_2", dealerDto.PHYS_ADDRESS_LINE_2);
                PrepXmlNode(xmlDocument, dealerElement, "PHYS_ADDRESS_LINE_3", dealerDto.PHYS_ADDRESS_LINE_3);
                PrepXmlNode(xmlDocument, dealerElement, "PHYS_CODE", dealerDto.PHYS_CODE);
                PrepXmlNode(xmlDocument, dealerElement, "PHYS_CITY", dealerDto.PHYS_CITY);
                PrepXmlNode(xmlDocument, dealerElement, "PHYS_PROVINCE", dealerDto.PHYS_PROVINCE);
                PrepXmlNode(xmlDocument, dealerElement, "POST_ADDRESS_LINE_1", dealerDto.POST_ADDRESS_LINE_1);
                PrepXmlNode(xmlDocument, dealerElement, "POST_ADDRESS_LINE_2", dealerDto.POST_ADDRESS_LINE_2);
                PrepXmlNode(xmlDocument, dealerElement, "POST_ADDRESS_LINE_3", dealerDto.POST_ADDRESS_LINE_3);
                PrepXmlNode(xmlDocument, dealerElement, "POST_ADDRESS_CITY", dealerDto.POST_CITY);
                PrepXmlNode(xmlDocument, dealerElement, "POST_CODE", dealerDto.POST_CODE);
                PrepXmlNode(xmlDocument, dealerElement, "COMP_REGISTRATION", dealerDto.COMP_REGISTRATION);
                PrepXmlNode(xmlDocument, dealerElement, "LOCAL_TAX_TYPE", dealerDto.LOCAL_TAX_TYPE);

                if (FilterParameterWithDealerID(newDealerParams, "QUOTES", "USE_BRAND_AS_LOGO", dealerDto.DEALER_ID) == "Y")
                {
                    PrepXmlNode(xmlDocument, dealerElement, "IMG_SRC",
                   $@"BrandLogos/{quoteDto.BRAND.ToUpper()}.jpg");
                }
                else
                {
                    PrepXmlNode(xmlDocument, dealerElement, "IMG_SRC",
                        $@"Logos/{(FilterParameterWithDealerID(newDealerParams, "QUOTES", "LOGO", dealerDto.DEALER_ID) ??
                                 "default.png")}");
                }
                PrepXmlNode(xmlDocument, dealerElement, "LOCAL_PROCESS_INDICATOR", dealerDto.LOCAL_PROCESS_INDICATOR);
                PrepXmlNode(xmlDocument, dealerElement, "COMMERCIAL_YN", dealerDto.COMMERCIAL_YN);
                PrepXmlNode(xmlDocument, dealerElement, "SHOW_MONTHLY_INSTALLMENTS",
                    dealerDto.SHOW_MONTHLY_INSTALLMENTS_YN);
                // End: add the dealer information to the XML

                // Begin: add the user information to the XML
                var userElement = CreateNewDocumentNode(xmlDocument, "USER");


                PrepXmlNode(xmlDocument, userElement, "FIRST_NAME", userDto.FIRST_NAME);
                PrepXmlNode(xmlDocument, userElement, "LAST_NAME", userDto.LAST_NAME);
                PrepXmlNode(xmlDocument, userElement, "CELLPHONE", userDto.CELLPHONE);
                PrepXmlNode(xmlDocument, userElement, "WORK_TEL", userDto.TELWD_CODE + userDto.TELWD_NUMBER);
                PrepXmlNode(xmlDocument, userElement, "EMAIL", userDto.EMAIL_ADDRESS);
                PrepXmlNode(xmlDocument, userElement, "EMPLOYEE_CODE", userDto.EMPLOYEE_CODE ?? "N/A");
                PrepXmlNode(xmlDocument, userElement, "SALES_TYPE", userDto.SALES_DEPARTMENT);
                PrepXmlNode(xmlDocument, userElement, "ROLE_CODE", userDto.ROLE_CODE ?? "N/A");
                PrepXmlNode(xmlDocument, userElement, "DP_YN", userDto.ROLE_CODE?.ToUpper() == "DEAPRI" ? "Y" : "N");
                PrepXmlNode(xmlDocument, userElement, "SALES_MANAGER_YN",
                    userDto.ROLE_CODE?.ToUpper() == "SALMAN" ? "Y" : "N");
                // End: add the user information to the XML

                // Begin: add the contact / driver details
                var clientDriverElement = CreateNewDocumentNode(xmlDocument, "CLIENT_DRIVER");

                var clientElement = CreateXmlElement(xmlDocument, "CLIENT", null);
                var driverElement = CreateXmlElement(xmlDocument, "DRIVER", null);

                clientDriverElement.AppendChild(clientElement);
                clientDriverElement.AppendChild(driverElement);

                PrepXmlNode(xmlDocument, clientDriverElement, "CLIENT_IS_COMPANY", quoteDto.COMPANY_NO > 0 ? "Y" : "N");

                //if (company != null)
                //{
                //    // company information
                //    PrepXmlNode(xmlDocument, clientElement, "COMPANY_NAME", company.COMPANY_NAME);
                //    PrepXmlNode(xmlDocument, clientElement, "REGISTRATION_NO", company.REGISTRATION_NO);
                //    PrepXmlNode(xmlDocument, clientElement, "COUNTRY", company.COUNTRY);
                //    PrepXmlNode(xmlDocument, clientElement, "FAX_CODE", company.FAX_CODE);
                //    PrepXmlNode(xmlDocument, clientElement, "FAX", company.FAX);
                //    PrepXmlNode(xmlDocument, clientElement, "POSTAL_ADDRESS_1", company.POSTAL_ADDRESS_1);
                //    PrepXmlNode(xmlDocument, clientElement, "POSTAL_ADDRESS_2", company.POSTAL_ADDRESS_2);
                //    PrepXmlNode(xmlDocument, clientElement, "POSTAL_SUBURB", company.POSTAL_SUBURB);
                //    PrepXmlNode(xmlDocument, clientElement, "POSTAL_CODE", company.POSTAL_CODE);
                //    PrepXmlNode(xmlDocument, clientElement, "STREET_ADDRESS_1", company.STREET_ADDRESS_1);
                //    PrepXmlNode(xmlDocument, clientElement, "STREET_ADDRESS_2", company.STREET_ADDRESS_2);
                //    PrepXmlNode(xmlDocument, clientElement, "SUBURB", company.SUBURB);
                //    PrepXmlNode(xmlDocument, clientElement, "CITY", company.CITY);
                //    PrepXmlNode(xmlDocument, clientElement, "STREET_CODE", company.STREET_CODE);
                //    PrepXmlNode(xmlDocument, clientElement, "TELW_CODE", company.TELW_CODE);
                //    PrepXmlNode(xmlDocument, clientElement, "TELW", company.TELW);
                //    PrepXmlNode(xmlDocument, clientElement, "STATE", company.STATE);
                //    PrepXmlNode(xmlDocument, clientElement, "VAT_NUMBER", company.VAT_NUMBER);
                //    if (company.FLEET_CO_YN == "Y")
                //    {
                //        PrepXmlNode(xmlDocument, clientElement, "FLEET_CODE", company.FLEET_CODE);
                //    }
                //}
                //else
                //{
                if (contactDto != null)
                {
                    PrepXmlNode(xmlDocument, clientElement, "TITLE", contactDto.TITLE);
                    //PrepXmlNode(xmlDocument, clientElement, "TITLE", contactDto.TITLE);
                    PrepXmlNode(xmlDocument, clientElement, "FIRST_NAME", contactDto.FIRST_NAME);
                    PrepXmlNode(xmlDocument, clientElement, "LAST_NAME", contactDto.LAST_NAME);
                    PrepXmlNode(xmlDocument, clientElement, "ID_NUMBER", contactDto.ID_NUMBER);
                    PrepXmlNode(xmlDocument, clientElement, "ID_TYPE", contactDto.ID_TYPE?.Trim());
                    PrepXmlNode(xmlDocument, clientElement, "GENDER", contactDto.GENDER);
                    PrepXmlNode(xmlDocument, clientElement, "EMAIL", contactDto.EMAIL);
                    PrepXmlNode(xmlDocument, clientElement, "TELH_CODE", contactDto.TELH_CODE);
                    PrepXmlNode(xmlDocument, clientElement, "TELH", contactDto.TELH);
                    PrepXmlNode(xmlDocument, clientElement, "TELW_CODE", contactDto.TELW_CODE);
                    PrepXmlNode(xmlDocument, clientElement, "TELW", contactDto.TELW);

                    if (contactDto.MOBILE?.Length == 10)
                    {
                        contactDto.MOBILE_CODE = contactDto.MOBILE.Substring(0, 3);
                        contactDto.MOBILE = contactDto.MOBILE.Substring(3);
                    }

                    PrepXmlNode(xmlDocument, clientElement, "MOBILE_CODE", contactDto.MOBILE_CODE);
                    PrepXmlNode(xmlDocument, clientElement, "MOBILE", contactDto.MOBILE);
                    PrepXmlNode(xmlDocument, clientElement, "FULL_MOBILE", contactDto.MOBILE_CODE + contactDto.MOBILE);
                    PrepXmlNode(xmlDocument, clientElement, "FAX_CODE", contactDto.FAX_CODE);
                    PrepXmlNode(xmlDocument, clientElement, "FAX", contactDto.FAX);
                    PrepXmlNode(xmlDocument, clientElement, "PREF_PHONE", contactDto.PREF_PHONE);
                    PrepXmlNode(xmlDocument, clientElement, "POSTAL_ADDRESS_1", contactDto.POSTAL_ADDRESS_1);
                    PrepXmlNode(xmlDocument, clientElement, "POSTAL_ADDRESS_2", contactDto.POSTAL_ADDRESS_2);
                    PrepXmlNode(xmlDocument, clientElement, "POSTAL_SUBURB", contactDto.POSTAL_SUBURB);
                    PrepXmlNode(xmlDocument, clientElement, "POSTAL_CODE", contactDto.POSTAL_CODE);
                    PrepXmlNode(xmlDocument, clientElement, "STREET_ADDRESS_1", contactDto.STREET_ADDRESS_1);
                    PrepXmlNode(xmlDocument, clientElement, "STREET_ADDRESS_2", contactDto.STREET_ADDRESS_2);
                    PrepXmlNode(xmlDocument, clientElement, "SUBURB", contactDto.SUBURB);
                    PrepXmlNode(xmlDocument, clientElement, "CITY", contactDto.CITY);
                    PrepXmlNode(xmlDocument, clientElement, "STREET_CODE", contactDto.STREET_CODE);
                    PrepXmlNode(xmlDocument, clientElement, "COUNTRY", contactDto.COUNTRY);
                    PrepXmlNode(xmlDocument, clientElement, "STATE", contactDto.STATE);
                    PrepXmlNode(xmlDocument, clientElement, "BIRTHDATE", contactDto.BIRTHDATE?.ToShortDateString());
                    PrepXmlNode(xmlDocument, clientElement, "PREF_LANGUAGE",
                        lookups.FirstOrDefault(p => p.ID == contactDto.PREF_LANGUAGE_ID)?.DESCRIPTION);
                    PrepXmlNode(xmlDocument, clientElement, "PROFESSION",
                        lookups.FirstOrDefault(p => p.ID == contactDto.PROFESSION_ID)?.DESCRIPTION);
                    PrepXmlNode(xmlDocument, clientElement, "SALUTATION",
                        contactDto.SALUTATION != null && !contactDto.SALUTATION.Trim().Equals("")
                            ? contactDto.SALUTATION
                            : contactDto.FIRST_NAME);
                    PrepXmlNode(xmlDocument, clientElement, "FUTURE_COM_YN", contactDto.FUTURE_COM_YN);
                    PrepXmlNode(xmlDocument, clientElement, "INTERNET_ACCESS", contactDto.INTERNET_ACCESS);
                    PrepXmlNode(xmlDocument, clientElement, "EMPLOYER", contactDto.EMPLOYER);
                    PrepXmlNode(xmlDocument, clientElement, "HOBBY", contactDto.HOBBY);
                }
                //}



                // End: add the contact / driver details

                //-->[Sales Manager Details]
                if (userDto.REPORTS_TO_ID.HasValue)
                {
                    var manager = (await userLogic.GetByIdAsync(new Shared.RequestObjects.GetByIdRequest<UserDto>(userDto.REPORTS_TO_ID.Value))).Item;
                    if (manager != null)
                    {
                        var salesManagerElement = CreateNewDocumentNode(xmlDocument, "SALESMANAGER");

                        var nameElement =
                            CreateXmlElement(xmlDocument, "NAME", $@"{manager.FIRST_NAME} {manager.LAST_NAME}");
                        var mobileElement = CreateXmlElement(xmlDocument, "MOBILE", $@"{manager.CELLPHONE}");
                        var RoleCode = CreateXmlElement(xmlDocument, "ROLE_CODE", $@"{manager.ROLE_CODE}");

                        salesManagerElement.AppendChild(nameElement);
                        salesManagerElement.AppendChild(mobileElement);
                        salesManagerElement.AppendChild(RoleCode);
                    }
                }
                //-->[End:Sales Manager Details]
                XmlTextWriter xmlTextWriter = null;
                try
                {
                    xmlTextWriter =
                        new XmlTextWriter(Path.Combine(FullXmlCreationPath, $@"QuoteXml_QID{quoteDto.ID}.xml"),
                                System.Text.Encoding.UTF8)
                        { Formatting = Formatting.Indented, Indentation = 4 };
                    xmlDocument.Save(xmlTextWriter);
                    xmlTextWriter.Flush();
                    xmlTextWriter.Close();
                }
                finally
                {
                    xmlTextWriter.Dispose();
                }

                return xmlDocument;
            }
        }

        [XmlRoot("bookingDetails")]
        [Serializable]
        public class BodayDetails
        {
            public string Customer { get; set; }
            [XmlElement("Reference")]
            public string BookingReference { get; set; }
            [XmlElement("Date")]
            public string BookingDate { get; set; }
            [XmlElement("Time")]
            public string BookingTime { get; set; }
            [XmlElement("Model")]
            public string Vehicle { get; set; }
            [XmlElement("Dealer")]
            public string DealerName { get; set; }
            [XmlElement("Phone")]
            public string DealerContactInfo { get; set; }
            [XmlElement("email")]
            public string DealerEmail { get; set; }
        }
        public async Task<HTMLResponse> CreateHTMLDocumentAndReturnFileName(HTMLRequest request)
        {
            var response = new HTMLResponse
            {
                IsSuccess = false,
            };
            try
            {
                //Get the template to use for test drive booking
                ParameterLogic parameterLogic = new ParameterLogic();
                string xslName = (await parameterLogic.GetByCategoryCodeAndDealerId("SYSTEM", "TestDrive_Confirm_Template_Name", request.DealerDto.DEALER_ID, true))?.PARAM_VALUE ?? "DefaultTestDriveConfirm";

                if (xslName != "DefaultTestDriveConfirm")
                {
                    switch (request.DealerDto.BRAND.ToUpper())
                    {
                        case "AUDI":
                            xslName = "AUDI_" + xslName;
                            break;
                        case "VW":
                            xslName = "VW_" + xslName;
                            break;
                        case "COMMERCIAL":
                            xslName = "COMMERCIAL_" + xslName;
                            break;
                    }
                }

                BodayDetails bodyDetails = new BodayDetails();
                bodyDetails.Customer = request.bookingDto.CONTACT;
                bodyDetails.BookingReference = request.bookingDto.ID.ToString();
                bodyDetails.BookingDate = request.bookingDto.START_DATE.Date.ToShortDateString();
                bodyDetails.BookingTime = request.bookingDto.START_DATE.TimeOfDay.ToString();
                bodyDetails.Vehicle = $@"{request.bookingDto.BRAND} {request.bookingDto.MODEL_DESC}";
                bodyDetails.DealerName = request.DealerDto.DEALER_NAME;
                bodyDetails.DealerContactInfo = request.DealerDto.TEL1_NUMBER;
                bodyDetails.DealerEmail = request.DealerDto.EMAIL;


                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(XmlUtility.SerializeObject(bodyDetails));


                // Begin: Merge the xsl and xml into html
                var xslFileName = Path.Combine(request.DealDocumentationPath, "XSL", $@"{xslName}.xsl");

                var xslCompiledTransform = new XslCompiledTransform();
                xslCompiledTransform.Load(xslFileName);
                var fileName = Path.Combine(request.DealDocumentationPath, $@"TestDrive_Confirm_{request.bookingDto.ID}.html");
                var xmlTextWriter = new XmlTextWriter(fileName, System.Text.Encoding.UTF8);
                xslCompiledTransform.Transform(xmlDocument, xmlTextWriter);
                xmlTextWriter.Flush();
                xmlTextWriter.Close();
                // End: Merge the xsl and xml into html

                var utf = new UTF8Encoding();
                var fileSize = new FileInfo(fileName).Length;
                var fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                byte[] htmlByteArray;
                using (BinaryReader binaryReader = new BinaryReader(fileStream))
                {
                    htmlByteArray = binaryReader.ReadBytes((int)fileSize);
                }
                string html = utf.GetString(htmlByteArray);
                //html = html.Replace("[header]", headerString);

                var newByteArray = Encoding.UTF8.GetBytes(html);
                var stream = new MemoryStream(newByteArray);
                var htmlFileName = $@"Merged_TestDrive_Confirm_{request.bookingDto.ID}.html";
                var htmlFileWithPath = Path.Combine(request.DealDocumentationPath, htmlFileName);
                fileStream = File.Create(htmlFileWithPath, (int)stream.Length);
                var bytesInStream = new byte[stream.Length];
                stream.Read(bytesInStream, 0, bytesInStream.Length);
                // Use write method to write to the file specified above
                fileStream.Write(bytesInStream, 0, bytesInStream.Length);
                fileStream.Flush();
                fileStream.Close();
                stream.Flush();
                stream.Close();


                // End: Add Header


                response.IsSuccess = true;
                response.Filename = htmlFileName;
                response.HTMLBody = File.ReadAllText(htmlFileWithPath);

                return response;

            }
            catch (System.Exception ex)
            {
                ErrorHandler.LogException(ex);
                return response;
            }
        }



        public PdfResopnse CreatePdfDocumentAndReturnFileName(PdfRequest request)
        {
            var response = new PdfResopnse
            {
                DocumentTypeShortDescription = request.DocumentTypeShortDescription,
                DocumentTypeId = request.DocumentTypeId,
                QuoteId = request.quoteDto.ID
            };
            try
            {
                QuoteDto quoteDto = request.quoteDto;
                var documentDescription = request.DocumentTypeShortDescription;
                var xslName = request.XslName;
                var xmlDocument = request.xmlForDocument;

                // Begin: Merge the xsl and xml into html
                var xslFileName = Path.Combine(request.DealDocumentationPath, "XSL", $@"{xslName}.xsl");

                var xslCompiledTransform = new XslCompiledTransform();
                xslCompiledTransform.Load(xslFileName);
                var fileName = Path.Combine(request.DealDocumentationPath, $@"{documentDescription}_QuoteId_{quoteDto.ID}.html");
                var xmlTextWriter = new XmlTextWriter(fileName, System.Text.Encoding.UTF8);
                xslCompiledTransform.Transform(xmlDocument, xmlTextWriter);
                xmlTextWriter.Flush();
                xmlTextWriter.Close();
                // End: Merge the xsl and xml into html


                var utf = new UTF8Encoding();
                var fileSize = new FileInfo(fileName).Length;
                var fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                byte[] htmlByteArray;
                using (BinaryReader binaryReader = new BinaryReader(fileStream))
                {
                    htmlByteArray = binaryReader.ReadBytes((int)fileSize);
                }
                string html = utf.GetString(htmlByteArray);
                //html = html.Replace("[header]", headerString);

                var newByteArray = Encoding.UTF8.GetBytes(html);
                var stream = new MemoryStream(newByteArray);
                var htmlFileName = $@"Merged{documentDescription}_QuoteId_{quoteDto.ID}.html";
                var htmlFileWithPath = Path.Combine(request.DealDocumentationPath, htmlFileName);
                fileStream = File.Create(htmlFileWithPath, (int)stream.Length);
                var bytesInStream = new byte[stream.Length];
                stream.Read(bytesInStream, 0, bytesInStream.Length);
                // Use write method to write to the file specified above
                fileStream.Write(bytesInStream, 0, bytesInStream.Length);
                fileStream.Flush();
                fileStream.Close();
                stream.Flush();
                stream.Close();


                // End: Add Header

                // Begin: Convert to pdf
                var pdfConverter = new PdfConverter { LicenseKey = "wOvy4Pjg8fHy4Pnu8ODz8e7x8u75+fn5" };
                pdfConverter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;

                //check the id here
                var pdfFileName = $@"{documentDescription}_QuoteId_{quoteDto.ID}.pdf";
                var pdfFileNameWithPath = Path.Combine(request.DealDocumentationPath, $@"{documentDescription}_QuoteId_{quoteDto.ID}.pdf");
                pdfConverter.SavePdfFromHtmlFileToFile(htmlFileWithPath, pdfFileNameWithPath);


                //keep this here to dispose the object
                pdfConverter = null;

                //This will lock the execution until the file is ready
                var isReady = false;
                var sw = new Stopwatch();
                sw.Start();
                while (sw.Elapsed.TotalMinutes < 1)
                {
                    while (!IsFileReady(pdfFileNameWithPath)) { }
                    isReady = true;
                    break;
                }
                sw.Stop();
                if (isReady)
                {
 
                    response.Filename = pdfFileName;
                    response.PhysicalDocument = File.ReadAllBytes(pdfFileNameWithPath);
                    response.IsSuccess = true;
                    return response;
                }
                else
                {

                    response.IsSuccess = false;
                    response.FriendlyErrorMessage = "The service is experiencing high server load and was unable to return the document within an allocated time.  Please try again.";
                    return response;
                }
            }
            catch (System.Exception ex)
            {
                ErrorHandler.LogException(ex);
                return response;
            }
        }
        public static bool IsFileReady(string filename)
        {
            // If the file can be opened for exclusive access it means that the file
            // is no longer locked by another process.
            try
            {
                if(File.Exists(filename))
                {
                    FileInfo info = new FileInfo(filename);
                    if (info.Length == 0)
                        return false;
                    else
                    {
                        using (FileStream inputStream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.None))
                            return inputStream.Length > 0;
                    }
                }
                else
                {
                    return false;
                }
             
            }
            catch (System.Exception)
            {
                return false;
            }
        }
    }
}
