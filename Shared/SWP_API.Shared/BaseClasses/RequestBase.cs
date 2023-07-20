using System;
using System.Runtime.Serialization;
using SWP_API.Shared.Interfaces;


namespace SWP_API.Shared.BaseClasses
{
    [Serializable]
    [DataContract(IsReference = true, Namespace = "MotovateOnTheMove.Models.BaseObjects", Name = "RequestBase")]
    [KnownType(typeof(RequestBase))]
    public class RequestBase : IReceiver
    {
        [DataMember] public string SenderComputerIp { get; set; }
        [DataMember] public string SentFromUrl { get; set; }
        [DataMember] public string UserAgent { get; set; }
        [DataMember] public string Browser { get; set; }
        [DataMember] public string BrowserVersion { get; set; }

        //-->[sender]
        [DataMember] public int LocalIdUser { get; set; }
        [DataMember] public string LocalUsername { get; set; }
        [DataMember] public string LocalPassword { get; set; }
        [DataMember] public string UserEmailAddress { get; set; }
        [DataMember] public string UserMailPassword { get; set; }
        [DataMember] public int? IdWorkingAs { get; set; }
        [DataMember] public string WorkingAsUsername { get; set; }
        [DataMember] public int LocalIdDealer { get; set; }
        [DataMember] public int LocalDealerCode { get; set; }
        [DataMember] public string LocalDealerName { get; set; }
        [DataMember] public DateTime RequestDateTime { get; set; }

        //-->[Destination]
        [DataMember]
        public string Protocol { get; set; }
        [DataMember]
        public string Host { get; set; }
        [DataMember]
        public string Port { get; set; }
        [DataMember]
        public string Ip { get; set; }
        [DataMember]
        public string Username { get; set; }
        [DataMember]
        public string Password { get; set; }
        [DataMember]
        public string HttpVerb { get; set; }

        //-->[Relay Sender](Impersonation)
        [DataMember]
        public bool UseSenderRelay { get; set; }
        [DataMember]
        public string SenderRelayAddress { get; set; }

        public RequestBase GetBase()
        {
            return (RequestBase)this;
        }

        public RequestBase()
        {
            try
            {
                
            }
            catch (Exception)
            {
                WorkingAsUsername = "Windows Service";
                Username = "Windows Service";
            }

        }

    }
}
