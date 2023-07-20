using System;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;
using Serialize.Linq.Nodes;

namespace SWP_API.Shared.RequestObjects
{
    [DataContract]
    public class SearchFirstRequest<TDto> : RequestBase where TDto : class, new()
    {
        [DataMember]
        public ExpressionNode Predicate { get; set; }
        [DataMember]
        public RequestBase RequestBase { get; set; }

        
        public SearchFirstRequest(ExpressionNode predicate)
        {
            Predicate = predicate;
            RequestBase = base.GetBase();
        }
        
    }
}
