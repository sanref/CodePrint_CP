using System;
using System.Configuration;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data;
using System.Reflection;
using System.Xml.Serialization;

namespace Volartec.Framework.Data.Common
{
    /// <summary>
    /// Clase que provee de atributos propios
    /// </summary>    
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class CustomAttribute : System.Attribute
    {
        public enum CustomAttributeType
        {
            PresentationAttribute,
            RelationshipAttribute,
            CustomAttribute
        }
        
        private string value;
        private CustomAttributeType type;
        /// <summary>
        /// Constructor de la clase el cual recibe el valor del atributo personalizado
        /// </summary>
        /// <param name="data">Valor del atributo</param>
        public CustomAttribute(string value, CustomAttributeType type)
        {
            this.value = value;
            this.type = type;
        }
        public string Value
        {
            get { return this.value; }
            set { this.value = value; }
        }
        public CustomAttributeType Type
        {
            get { return this.type; }
            set { this.type = value; }
        }
    }
    
    /// <summary>
    /// Clase de ayuda para temas de serializacion, deserializacion y reflection
    /// </summary>
    public class SerializationHelper
    {
        /// <summary>
        /// Obtiene la cadena de conexion especificada en el archivo App.config
        /// </summary>
        /// <param name="pNombreConexion">Nombre de la conexion a ser devuelta</param>
        /// <returns></returns>
        public string DevolverConnectionString(string pNombreConexion)
        {
            ConnectionStringSettings settings;
            string tmp;
            /*
            Assembly pAsm = System.Reflection.Assembly.GetEntryAssembly();            
            string executablePath = pAsm.Location.Substring(0, pAsm.Location.LastIndexOf("\\"));
            string executableName = pAsm.Location.Substring(pAsm.Location.LastIndexOf("\\"), pAsm.Location.Length - pAsm.Location.LastIndexOf("\\"));
            string executableNameWithOutExe = executableName.Substring(1, executableName.Length - 5);

            AppDomain.CurrentDomain.SetupInformation.ConfigurationFile = executablePath + "\\" + executableNameWithOutExe + ".exe.config";*/

            settings = ConfigurationManager.ConnectionStrings[pNombreConexion];
            if (settings != null)
            {
                tmp = settings.ConnectionString;
            }
            else
            {
                tmp = "";
            }

            return tmp;
        }

        public static List<A> DictionaryToList<A>(System.Collections.Generic.Dictionary<int,A> pDictionary) 
        {
            try
            {
                System.Collections.Generic.List<A> oColRet = new System.Collections.Generic.List<A>();

                foreach (A oItem in pDictionary.Values)
                {
                    oColRet.Add(oItem);
                }                    
                return oColRet;
            }
            catch(Exception ex)
            {
                throw new Exception("Error Convirtiendo Diccionary a List", ex);
            }
        }
        /// <summary>
        /// Deserializa una cadena XML a un objeto del tipo que recibe en el parametro ObjectType
        /// </summary>
        /// <param name="ObjectType">Tipo de clase hacia la cual se debe deserializar</param>
        /// <param name="XMLString">Cadena de texto conteniendo la serializacion a ser persistida en el objeto</param>
        /// <returns>El objeto serializado</returns>
        public static Object DeserializeObject(Type ObjectType, String XMLString)
        {
            System.IO.StringReader oStringR = null;            
            
            XmlSerializer xserDocumentSerializer = new XmlSerializer(ObjectType);

            oStringR = new System.IO.StringReader(XMLString);
            object ObjectToLoad = xserDocumentSerializer.Deserialize(oStringR);
        
            if (oStringR != null) 
            {
                oStringR.Close();
            }            
            return ObjectToLoad;
        }

        /// <summary>
        /// Permite serializar un  objeto
        /// </summary>
        /// <param name="ObjectToSave">Objeto a serializar</param>
        /// <param name="XMLString">XML conteniendo el resultado de la serializacion</param>
        /// <param name="pExtraTypes">En el caso de ser necesario que el serializador deba conocer otros tipos ademas del enviado, se deberan
        /// agregar aqui</param>
        /// <returns>Devuelve verdadero si la serializacion finalizo con exito</returns>
        public static string SerializeObject(Object ObjectToSave)
        {
            string xmlObj = string.Empty;
            SerializationHelper.SerializeObject(ObjectToSave, ref xmlObj, null);
            return xmlObj;
        }

        public static bool SerializeObject(Object ObjectToSave, ref string XMLString, System.Type[] pExtraTypes)
        {
            bool success = false;
            System.IO.StringWriter oStringW;
            oStringW = new System.IO.StringWriter();
            try
            {
                System.Type ObjectType = ObjectToSave.GetType();
                XmlSerializer xmlSerializer;
                if (pExtraTypes == null)
                {
                    xmlSerializer = new XmlSerializer(ObjectType);
                }
                else
                {
                    xmlSerializer = new XmlSerializer(ObjectType, pExtraTypes);
                }

                xmlSerializer.Serialize(oStringW, ObjectToSave);

                XMLString = oStringW.ToString();
                success = true;
            }
            catch
            {
                XMLString = "";
                success = false;
            }
            finally
            {
                if (oStringW != null)
                {
                    oStringW.Close();
                }
            }
            return success;
        }            
    }
    
}


//get attribute values
/*
     clasePrueba cls = new clasePrueba();
            foreach (PropertyInfo prop in cls.GetType().GetProperties())
            {
                if (prop.GetCustomAttributes(true).Length > 0)
                {
                    MessageBox.Show(((CustomAttribute)prop.GetCustomAttributes(true).GetValue(0)).Value);
                    MessageBox.Show(((CustomAttribute)prop.GetCustomAttributes(true).GetValue(1)).Value);
                }
            }
     */