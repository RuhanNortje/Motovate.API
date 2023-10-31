using System; 

namespace SWP_API.Shared.Attributes
{
    public class HelpAttribute : Attribute
    {
        public readonly string Example;
        public HelpAttribute(string example)
        {
            Example = example;
        }
    }
}
