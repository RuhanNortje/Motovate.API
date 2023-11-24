using System;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Net.Mail;
using SWP_API.Shared.Handlers;
using System.IO;
using System.Text;
using SWP_API.EmailHub.RequestObject; 
using SWP_API.EmailHub.ResponseObjects;
using System.Threading.Tasks;
using SWP_API.Models;
using SWP_API.Shared.RequestObjects;
using System.Data.Entity.Validation;
using SWP_API.BL;
using SWP_API.EmailClients.Smtp.APIClasses.RequestObjects;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.DAL;
using SWP_API.EmailClients.Smtp;
using SWP_API.Shared.Interfaces;
using System.Collections.Generic;
using System.Net; 

namespace SWP_API.EmailHub
{
    public class EmailHub : IMailClient<EmailRequest, EmailResponse, GetAppointmentsBetweenTwoDatesRequest, GetAppointmentsBetweenTwoDatesResponse, GetAppointmentsForADayRequest, GetAppointmentsForADayResponse, CreateAppointmentRequest, CreateAppointmentResponse>
    {
        private Shared.Utilities.WcfProxy Proxy { get; } = new Shared.Utilities.WcfProxy();
        private int IdUser { get; }
        private UserDto User { get; }
        private DealerDto Dealer { get; }

        public string Subject { get; set; }
        public string Body { get; set; }
        public List<string> ToRecipients { get; set; }
        public List<string> CcRecipients { get; set; }
        public List<string> BccRecipients { get; set; }
        public bool HasAttachment { get; set; }
        public List<string> Attachments { get; set; }
        //public string FileName { get; set; }
        public bool ShouldSend { get; set; }
        public bool SendReadReceipt { get; set; }

        public EmailHub(int idUser)
        {
            IdUser = idUser;
        }


        public string GenerateICSInvitation(CreateICSRequest request)
        {

            StringBuilder str = new StringBuilder();
            str.AppendLine("BEGIN:VCALENDAR");
            str.AppendLine("PRODID:-//Schedule a Meeting");
            str.AppendLine("VERSION:2.0");
            str.AppendLine("METHOD:REQUEST");
            str.AppendLine("BEGIN:VEVENT");
            str.AppendLine(string.Format("DTSTART:{0:yyyyMMddTHHmmssZ}", request.StartDateTime.ToUniversalTime()));
            str.AppendLine(string.Format("DTSTAMP:{0:yyyyMMddTHHmmssZ}", DateTime.UtcNow));
            str.AppendLine(string.Format("DTEND:{0:yyyyMMddTHHmmssZ}", request.EndDateTime.ToUniversalTime()));
            str.AppendLine(string.Format("LOCATION:{0}", request.Location));
            str.AppendLine(string.Format("UID:{0}", Guid.NewGuid()));
            str.AppendLine(string.Format("DESCRIPTION:{0}", request.Body));
            str.AppendLine(string.Format("X-ALT-DESC;FMTTYPE=text/html:{0}", request.Body));
            str.AppendLine(string.Format("SUMMARY:{0}", request.Subject));
            str.AppendLine(string.Format("ORGANIZER:MAILTO:{0}", new MailAddress(request.From)));

            MailAddress toAddress = new MailAddress(request.To);
            str.AppendLine(string.Format("ATTENDEE;CN=\"{0}\";RSVP=TRUE:mailto:{1}", toAddress.DisplayName, toAddress.Address));

            str.AppendLine("BEGIN:VALARM");
            str.AppendLine("TRIGGER:-PT15M");
            str.AppendLine("ACTION:DISPLAY");
            str.AppendLine("DESCRIPTION:Reminder");
            str.AppendLine("END:VALARM");
            str.AppendLine("END:VEVENT");
            str.AppendLine("END:VCALENDAR");

            System.Net.Mime.ContentType contype = new System.Net.Mime.ContentType("text/calendar");
            contype.Parameters.Add("method", "REQUEST");
            contype.Parameters.Add("name", "Meeting.ics");

            // EDIT: Use the correct method to create an attachment from in-memory data:
            // msg.Attachments.Add(new Attachment(str.ToString(), contype));
            Attachment attachment = Attachment.CreateAttachmentFromString(str.ToString(), contype);
            try
            {
                string FileSaveLocation = $@"{request.FilePath}/{request.PreferredFileName}.ics";
                using (var fileStream = System.IO.File.Create(FileSaveLocation))
                {
                    attachment.ContentStream.Seek(0, SeekOrigin.Begin);
                    attachment.ContentStream.CopyTo(fileStream);
                }
                return FileSaveLocation;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return "";
            }
        }

        public async Task<EmailResponse> SendEmail(EmailRequest request)
        {
            

            try
            {
                var response = new EmailResponse();
                using (var userlogic = new UserLogic())
                using (var dealerLogic = new DealerLogic())
                using (var paramlogic = new ParameterLogic())
                {
                    var useRelayParam = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "USE_SENDER_RELAY", request.LocalIdDealer, false);
                 
                    var user = await userlogic.GetByUserIDandDealerID("fduplessis", request.dealerID);
                    var dealer = await dealerLogic.GetByDealerID(new DealerDto { DEALER_ID = request.dealerID });

                    ParameterDto RelayUsername = null;
                    ParameterDto RelayPassword = null;
                    ParameterDto RelayAddress = null;
                    ParameterDto RelayPort = null;
                    ParameterDto RelayHost = null;

                    if (useRelayParam != null && useRelayParam.PARAM_VALUE == "Y")
                    {
                        RelayUsername = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "SENDER_RELAY_USERNAME", request.LocalIdDealer, false);
                        RelayPassword = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "SENDER_RELAY_PASSWORD", request.LocalIdDealer, false);
                        RelayAddress = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "SENDER_RELAY_ADDRESS", request.LocalIdDealer, false);
                        RelayPort = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "SENDER_RELAY_PORT", request.LocalIdDealer, false);
                        RelayHost = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "SENDER_RELAY_HOST", request.LocalIdDealer, false);


                        if (RelayUsername == null & RelayUsername.PARAM_VALUE == "" & RelayPassword == null & RelayPassword.PARAM_VALUE == "")
                        {
                            response.IsSuccess = false;
                            response.FriendlyErrorMessage = EnumExtensions.FriendlyErrorMessage(MotovateErrorsEnum.SmtpRelaySenderParamMissing);
                            response.LocalErrorCode = (int)MotovateErrorsEnum.SmtpRelaySenderParamMissing;
                            return response;
                        }

                        if (RelayAddress == null & RelayAddress.PARAM_VALUE == "")
                        {
                            response.IsSuccess = false;
                            response.FriendlyErrorMessage = EnumExtensions.FriendlyErrorMessage(MotovateErrorsEnum.SmtpRelaySenderAddressParamMissing);
                            response.LocalErrorCode = (int)MotovateErrorsEnum.SmtpRelaySenderAddressParamMissing;
                            return response;
                        }

                        if (RelayHost == null & RelayHost.PARAM_VALUE == "" & RelayPort == null & RelayPort.PARAM_VALUE == "")
                        {
                            response.IsSuccess = false;
                            response.FriendlyErrorMessage = EnumExtensions.FriendlyErrorMessage(MotovateErrorsEnum.SmtpRelaySenderHostParamMissing);
                            response.LocalErrorCode = (int)MotovateErrorsEnum.SmtpRelaySenderHostParamMissing;
                            return response;
                        }

                        if (RelayPort == null & RelayPort.PARAM_VALUE == "")
                        {
                            response.IsSuccess = false;
                            response.FriendlyErrorMessage = EnumExtensions.FriendlyErrorMessage(MotovateErrorsEnum.SmtpRelaySenderPortParamMissing);
                            response.LocalErrorCode = (int)MotovateErrorsEnum.SmtpRelaySenderPortParamMissing;
                            return response;
                        }

                    }

                    var enableSSL = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "EnableSSL",
                                        request.LocalIdDealer, false);
                    if (enableSSL == null)
                    {
                        response.IsSuccess = false;
                        response.FriendlyErrorMessage = EnumExtensions.FriendlyErrorMessage(MotovateErrorsEnum.SmtpSSLParamMissing);
                        response.LocalErrorCode = (int)MotovateErrorsEnum.SmtpSSLParamMissing;
                        return response;
                    }

                    var hostParam = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "SmtpUrl",
                        request.LocalIdDealer, false);
                    if (hostParam == null)
                    {
                        response.IsSuccess = false;
                        response.FriendlyErrorMessage = EnumExtensions.FriendlyErrorMessage(MotovateErrorsEnum.SmtpUrlParamMissing);
                        response.LocalErrorCode = (int)MotovateErrorsEnum.SmtpUrlParamMissing;
                        return response;
                    }
                    var portParam = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "SmtpPort",
                        request.LocalIdDealer, false);
                    if (portParam == null)
                    {
                        response.IsSuccess = false;
                        response.FriendlyErrorMessage = EnumExtensions.FriendlyErrorMessage(MotovateErrorsEnum.SmtpPortParamMissing);
                        response.LocalErrorCode = (int)MotovateErrorsEnum.SmtpPortParamMissing;
                        return response;
                    }

                    var authenticationParam = await paramlogic.GetByCategoryCodeAndDealerId("SMTP", "SmtpServerRequiresAuthentication",
                        request.LocalIdDealer, false);


                    if (request.RequiresAPIBase)
                    {
                        var smtpMailClient = new SmtpSubmitter("Smtp");
                        var smtpResponse = smtpMailClient.SendEmail(new SendSmtpEmailRequest
                        {
                            Subject = request.Subject,
                            Body = request.Body,
                            ToRecipients = request.ToRecipients,
                            CcRecipients = request.CcRecipients,
                            BccRecipients = request.BccRecipients,
                            HasAttachment = request.HasAttachment,
                            Attachments = request.Attachments,
                            ShouldSend = request.ShouldSend,
                            SendReadReceipt = request.SendReadReceipt,
                            Ip = hostParam.PARAM_VALUE,
                            LoginName = RelayUsername.PARAM_VALUE, //user.EMAIL_ADDRESS,
                            Password = RelayPassword.PARAM_VALUE,//request.LocalPassword,
                            Username = RelayUsername.PARAM_VALUE,
                            Host = useRelayParam?.PARAM_VALUE == "Y" ? RelayHost.PARAM_VALUE : hostParam.PARAM_VALUE,
                            Protocol = "https",
                            Port = useRelayParam?.PARAM_VALUE == "Y" ? RelayPort.PARAM_VALUE : portParam.PARAM_VALUE,
                            LocalDealerName = dealer.DEALER_NAME,
                            UseSenderRelay = useRelayParam?.PARAM_VALUE == "Y" ? true : false,
                            SenderRelayAddress = RelayAddress?.PARAM_VALUE,
                            RequiresAuthentication = authenticationParam.PARAM_VALUE == "Y" ? true : false,
                            EnableSsl = enableSSL?.PARAM_VALUE == "Y" ? true : false,
                        });
                        response.IsSuccess = smtpResponse.IsSuccess;
                        response.LocalErrorCode = smtpResponse.LocalErrorCode;
                        response.FriendlyErrorMessage = smtpResponse.FriendlyErrorMessage;

                    }
                }

                return response;
            }
            catch (DbEntityValidationException dbx)
            {
                var ErrorMessage = dbx.EntityValidationErrors
                                   .SelectMany(x => x.ValidationErrors)
                                   .Select(x => x.ErrorMessage);

                var fullErrorMessage = string.Join(";", ErrorMessage);

                var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                throw new Exception(exceptionMessage);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return new EmailResponse() { IsSuccess = false };
            }


        }

        EmailResponse IMailClient<EmailRequest, EmailResponse, GetAppointmentsBetweenTwoDatesRequest, GetAppointmentsBetweenTwoDatesResponse, GetAppointmentsForADayRequest, GetAppointmentsForADayResponse, CreateAppointmentRequest, CreateAppointmentResponse>.SendEmail(EmailRequest request)
        {
            throw new NotImplementedException();
        }

        public GetAppointmentsBetweenTwoDatesResponse GetAppointmentsForPeriod(GetAppointmentsBetweenTwoDatesRequest request)
        {
            throw new NotImplementedException();
        }

        public GetAppointmentsForADayResponse GetAppointmentsForADay(GetAppointmentsForADayRequest request)
        {
            throw new NotImplementedException();
        }

        public CreateAppointmentResponse CreateAppointment(CreateAppointmentRequest request)
        {
            throw new NotImplementedException();
        }
    }
}