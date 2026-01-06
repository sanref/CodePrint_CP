using System;
using System.Text;
using System.Data;
using System.Xml;
using System.Xml.Xsl;
using System.IO;

namespace Volartec.Framework.Common.Util
{
    public class XMLHelper
    {
        public static DbType ReadAttributeValue(XmlNode node, string attribute, DbType defaultValue)
        {
            for (int i = 0; i < node.Attributes.Count; i++)
            {
                if (string.Equals(node.Attributes[i].Name, attribute, StringComparison.InvariantCultureIgnoreCase))
                {
                    DbType value;

                    string strValue = node.Attributes[i].Value;

                    value = (DbType)Enum.Parse(typeof(DbType), strValue);

                    return value;
                }
            }
            return defaultValue;
        }

        public static string ReadAttributeValue(XmlNode node, string attribute, string defaultValue)
        {
            for (int i = 0; i < node.Attributes.Count; i++)
            {
                if (string.Equals(node.Attributes[i].Name, attribute, StringComparison.InvariantCultureIgnoreCase))
                {
                    return node.Attributes[i].Value;
                }
            }
            return defaultValue;
        }

        public static bool ReadAttributeValue(XmlNode node, string attribute, bool defaultValue)
        {
            return ReadAttributeValue<bool>(node, attribute, defaultValue);
        }

        public static int ReadAttributeValue(XmlNode node, string attribute, int defaultValue)
        {
            return ReadAttributeValue<int>(node, attribute, defaultValue);
        }

        public static T ReadAttributeValue<T>(XmlNode node, string attribute, T defaultValue) where T : IConvertible
        {
            for (int i = 0; i < node.Attributes.Count; i++)
            {
                if (string.Equals(node.Attributes[i].Name, attribute, StringComparison.InvariantCultureIgnoreCase))
                {
                    T value;

                    string strValue = node.Attributes[i].Value;

                    try
                    {
                        value = (T)Convert.ChangeType(strValue, typeof(T));
                    }
                    catch
                    {
                        value = defaultValue;
                    }
                    return value;
                }
            }
            return defaultValue;
        }

        public static void Validate(string xmlPath, string validatorPath, ValidationType validationType)
        {
            XmlReader reader = null;
            try
            {
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.Schemas.Add(null, validatorPath);
                settings.ValidationType = validationType;

                reader = XmlReader.Create(xmlPath, settings);
                XmlDocument document = new XmlDocument();
                document.Load(reader);
                reader.Close();
            }
            catch (Exception)
            {                
                reader.Close();
                throw;
            }          
        }

        public static bool ValidateFromStrings(string xml, string xsd, ValidationType validationType)
        {
            XmlReader reader = null;
            try
            {
                TextReader trXML = new StringReader(xml);
                XmlReader xrXML = XmlReader.Create(trXML);

                TextReader trXSD = new StringReader(xsd);
                XmlReader xrXSD = XmlReader.Create(trXSD);

                XmlReaderSettings settings = new XmlReaderSettings();
                settings.Schemas.Add(null, xrXSD);
                settings.ValidationType = validationType;

                reader = XmlReader.Create(xrXML, settings);
                XmlDocument document = new XmlDocument();
                document.Load(reader);
                reader.Close();
                xrXML.Close();
                xrXSD.Close();

                return true;
            }
            catch (Exception)
            {
                reader.Close();
                return false;
            }
        }

        public static void Transformate(XmlReader xmlInput, string transformationUri, StringBuilder xmlResult)
        {
            MemoryStream memoryStream = new MemoryStream();
            XslCompiledTransform transformtor = new XslCompiledTransform();
            transformtor.Load(transformationUri);
            XmlWriter writer = XmlWriter.Create(memoryStream, transformtor.OutputSettings);
            transformtor.Transform(xmlInput, writer);
            xmlResult.Append(Encoding.UTF8.GetString(memoryStream.ToArray()));
            writer.Flush();
            writer.Close();
        }

        public static void Transformate(string xmlUri, string transformationUri, StringBuilder xmlResult)
        {
            MemoryStream memoryStream = new MemoryStream();
            XslCompiledTransform transformtor = new XslCompiledTransform();            
            transformtor.Load(transformationUri);
            XmlWriter writer = XmlWriter.Create(memoryStream, transformtor.OutputSettings);
            transformtor.Transform(xmlUri, writer);
            xmlResult.Append(Encoding.UTF8.GetString(memoryStream.ToArray()));
            writer.Flush();
            writer.Close();
        }

        public static void Transformate(string xmlPath, string transformationSource, string outputFile)
        {
            XslCompiledTransform transformtor = new XslCompiledTransform();
            transformtor.Load(transformationSource);
            transformtor.Transform(xmlPath, outputFile);
        }
    }
}
