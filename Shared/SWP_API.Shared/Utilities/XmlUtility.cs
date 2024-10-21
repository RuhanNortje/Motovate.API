using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace SWP_API.Shared.Utilities
{
    public static class XmlUtility
    {
        public static string UnescapeXmlValue(string xmlString)
        {
            return string.IsNullOrWhiteSpace(xmlString)
                ? xmlString
                : xmlString.Replace("&apos;", "'").Replace("&quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<")
                    .Replace("&amp;", "and").Replace("&", " and ");
        }

        public static string EscapeXmlValue(string xmlString)
        {
            return string.IsNullOrWhiteSpace(xmlString)
                ? xmlString
                : xmlString.Replace("&", "&amp;").Replace("'", "&apos;").Replace("\"", "&quot;").Replace(">", "&gt;")
                    .Replace("<", "&lt;");
        }

        public static string EscapeSingleXmlChar(string xmlString, string stringToReplace, string replaceWith)
        {
            return string.IsNullOrWhiteSpace(xmlString)
                ? xmlString
                : xmlString.Replace(stringToReplace, replaceWith);
        }

        public static string SerializeObject<T>(T dataObject)
        {
            if (dataObject == null)
            {
                return string.Empty;
            }
            try
            {
                using (StringWriter stringWriter = new System.IO.StringWriter())
                {
                    var serializer = new XmlSerializer(typeof(T));
                    serializer.Serialize(stringWriter, dataObject);
                    return stringWriter.ToString();
                }
            }
            catch (Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return string.Empty;
            }
        }

        public static T DeserializeObject<T>(string xml)
            where T : new()
        {
            if (string.IsNullOrEmpty(xml))
            {
                return new T();
            }
            try
            {
                using (var stringReader = new StringReader(xml))
                {
                    var serializer = new XmlSerializer(typeof(T));
                    return (T)serializer.Deserialize(stringReader);
                }
            }
            catch (Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return new T();
            }
        }

        public static string CreateXMLSoapHeaders(string _soapenv)
        {
            try
            {
                string xml = "";
                xml += $@"<soapenv:Envelope xmlns:soapenv = ""{_soapenv}"">" + Environment.NewLine;

                xml += @"<soapenv:Header />" + Environment.NewLine;
                xml += @"<soapenv:Body>" + Environment.NewLine;

                return xml;
            }
            catch (Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return "";
            }
        }

        public static string AppendXMLSoapAction(string _encodingstyle, string _ActionBody)
        {
            try
            {
                string xml = "";
                //xml += $@"<{_Action}";

                //if (_encodingstyle != "")
                //{
                //    xml += $@"soapenv: encodingStyle = ""{_encodingstyle}"" > " + Environment.NewLine;
                //}
                //else
                //{
                //    xml += $@">" + Environment.NewLine;
                //}

                xml += _ActionBody + Environment.NewLine;
                //xml += $@"</{_Action}>" + Environment.NewLine;

                return xml;
            }
            catch (Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return "";
            }
        }

        public static string CloseXMLSoapHeaders()
        {
            try
            {
                string xml = "";
                xml += @"</soapenv:Body>" + Environment.NewLine;
                xml += $@"</soapenv:Envelope>";

                return xml;
            }
            catch (Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return "";
            }
        }
        public static string SerializeObjectToPlainXML<T>(T dataObject)
        {
            if (dataObject == null)
            {
                return string.Empty;
            }
            try
            {
                var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
                var serializer = new XmlSerializer(dataObject.GetType());
                var settings = new XmlWriterSettings();
                settings.Indent = true;
                settings.OmitXmlDeclaration = true;

                using (var stream = new StringWriter())
                using (var writer = XmlWriter.Create(stream, settings))
                {
                    serializer.Serialize(writer, dataObject, emptyNamespaces);
                    return stream.ToString();
                }
            }
            catch (Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return string.Empty;
            }
        }

    }
}
