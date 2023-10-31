using SWP_API.EmailClients.Smtp.APIClasses.RequestObjects;
using SWP_API.EmailClients.Smtp.APIClasses.ResponseObjects;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Interfaces;
using SWP_API.Shared.Extensions;

namespace SWP_API.EmailClients.Smtp
{

    public class SmtpSubmitter : ApiBase, IMailClient<SendSmtpEmailRequest, SendSmtpEmailResponse, GetSmtpAppointmentsBetweenTwoDatesRequest, GetSmtpAppointmentsBetweenTwoDatesResponse, GetSmtpAppointmentsForADayRequest, GetSmtpAppointmentsForADayResponse, CreateSmtpAppointmentRequest, CreateSmtpAppointmentResponse>
    {

        public string Subject { get; set; }
        public string Body { get; set; }
        public List<string> ToRecipients { get; set; }
        public List<string> CcRecipients { get; set; }
        public List<string> BccRecipients { get; set; }
        public bool HasAttachment { get; set; }
        public string DocumentName { get; set; }
        public List<string> Attachments { get; set; }
        public bool ShouldSend { get; set; }
        public bool SendReadReceipt { get; set; }
        public NetworkCredential credentials { get; set; }



        public SendSmtpEmailResponse SendEmail(SendSmtpEmailRequest request)
        {
            var response = new SendSmtpEmailResponse();
            try
            {
                Subject = request.Subject;
                Body = request.Body;
                ToRecipients = request.ToRecipients;
                CcRecipients = request.CcRecipients;
                BccRecipients = request.BccRecipients;
                HasAttachment = request.HasAttachment;
                //DocumentName = request.DocumentName;
                Attachments = request.Attachments;
                ShouldSend = request.ShouldSend;
                System.Net.ServicePointManager.ServerCertificateValidationCallback =
                    ((sender, certificate, chain, sslPolicyErrors) => true);

                var message = new MailMessage
                {
                    From = request.SenderRelayAddress != null ? new MailAddress(request.SenderRelayAddress) : new MailAddress(request.LoginName),
                    Subject = request.Subject,
                    IsBodyHtml = true,
                    Body = request.Body,
                    Sender = request.SenderRelayAddress != null ? new MailAddress(request.SenderRelayAddress) : null,
                    ReplyTo = new MailAddress(request.LoginName),
                };
                foreach (var recipient in ToRecipients)
                {
                    message.To.Add(recipient);
                }
                if (request.HasAttachment)
                {
                    foreach (var attachment in Attachments)
                    {
                        message.Attachments.Add(new Attachment(attachment));
                    }
                }

                if (request.CcRecipients.Count > 0)
                {
                    foreach (var requestCcRecipient in request.CcRecipients)
                    {
                        message.CC.Add(requestCcRecipient);
                    }
                }

                //-->[read receipts]
                if (request.SendReadReceipt)
                {
                    message.DeliveryNotificationOptions = DeliveryNotificationOptions.OnSuccess;
                    message.Headers.Add("Disposition-Notification-To", request.LoginName);
                }

                if (request.UseSenderRelay)
                {
                    credentials = new NetworkCredential(request.Username, request.Password);
                }
                else
                {
                    credentials = new NetworkCredential(request.LoginName, request.Password);
                }
                var client = new SmtpClient
                {
                    EnableSsl = request.EnableSsl,
                    UseDefaultCredentials = !request.RequiresAuthentication,
                    Credentials = request.RequiresAuthentication ? credentials : null,
                    Host = request.Host,

                    Port = request.Port.ToInt(),
                    //UseDefaultCredentials = false
                };

                client.Send(message);
                response.IsSuccess = true;
                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.IsSuccess = false;
                response.LocalErrorCode = (int)MotovateErrorsEnum.ExceptionEncountered;
                response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage() + $@" {ex.Message}";
                return response;
            }
        }

        public GetSmtpAppointmentsBetweenTwoDatesResponse GetAppointmentsForPeriod(GetSmtpAppointmentsBetweenTwoDatesRequest request)
        {
            throw new NotImplementedException();
        }

        public GetSmtpAppointmentsForADayResponse GetAppointmentsForADay(GetSmtpAppointmentsForADayRequest request)
        {
            throw new NotImplementedException();
        }

        public CreateSmtpAppointmentResponse CreateAppointment(CreateSmtpAppointmentRequest request)
        {
            throw new NotImplementedException();
        }

        public SmtpSubmitter(string virtualDirectory) : base(virtualDirectory)
        {
        }
    }    


}
