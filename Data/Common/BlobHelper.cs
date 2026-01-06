using System;
using System.Data;
using System.Data.Common;

namespace Volartec.Framework.Data.Common
{
    /// <summary>
    /// Clase encargada de proveer funciones de ayuda para el uso de campos de tipo BLOB.
    /// </summary>
    public static class BlobHelper
    {
        /// <summary>
        /// Obtiene el contenido de un campo blob de una base de datos en forma de un string
        /// codificado en base64. Si el campo es nulo, se devuelve una cadena nula
        /// </summary>
        /// <param name="dataReader">DataReader del cual se va a leer el valor</param>
        /// <param name="fieldName">Nombre del campo a leer</param>
        /// <returns>Contenido del campo codificado como una cadena en base 64 o null en el caso 
        /// de ser nulo su valor.</returns>
        public static string GetBlobData(IDataReader dataReader, string fieldName)
        {
            return GetBlobData(dataReader, fieldName, false);
        }

        public static string GetBlobData(IDataReader dataReader, string fieldName, bool checkColumn)
        {
            string result = null; 
            
            if (checkColumn && !DataHelper.ExistsColumn(dataReader, fieldName))
                return null;
            
            int fieldIndex = dataReader.GetOrdinal(fieldName);
            //Si el campo no es nulo, devuelvo el contenido del blob como un string codificado en base64
            if (!dataReader.IsDBNull(fieldIndex))
            {
                long blobLength = dataReader.GetBytes(fieldIndex, 0, null, 0, int.MaxValue);
                Byte[] buffer = new byte[blobLength];
                dataReader.GetBytes(fieldIndex, 0, buffer, 0, buffer.Length);
                result = Convert.ToBase64String(buffer);
            }
            return result;
        }
        /// <summary>
        /// Obtiene el contenido de un campo blob de una base de datos en forma de un string
        /// codificado en base64. Si el campo es nulo, se devuelve una cadena nula
        /// </summary>
        /// <param name="dataRow">DataRow del cual se va a leer el valor</param>
        /// <param name="fieldName">Nombre del campo a leer</param>
        /// <returns>Contenido del campo codificado como una cadena en base 64 o null en el caso 
        /// de ser nulo su valor.</returns>
        public static string GetBlobData(DataRow dataRow, string fieldName)
        {
            return GetBlobData(dataRow, fieldName, false);
        }
        public static string GetBlobData(DataRow dataRow, string fieldName, bool checkColumn)
        {
            string result = null;

            if (checkColumn && !DataHelper.ExistsColumn(dataRow, fieldName))
                return null;
            
            //Si el campo no es nulo, devuelvo el contenido del blob como un string codificado en base64
            if (dataRow[fieldName] != DBNull.Value)
            {
                Byte[] buffer = (Byte[])dataRow[fieldName];
                result = Convert.ToBase64String(buffer);
            }
            return result;
        }

        /// <summary>
        /// Asigna el contenido de un campo blob. Recibe una cadena de caracteres codificada en 
        /// base64 con el contenido a guardar en el campo y 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="data"></param>
        /// <param name="parameterName"></param>
        public static void SetBlobData(DbCommand command, string data, string parameterName)
        {
            object parameterValue = null;
            DbParameter oParam = command.CreateParameter();
            oParam.DbType = DbType.Binary;
            oParam.ParameterName = parameterName;
            if (!String.IsNullOrEmpty(data))
            {
                Byte[] binaryData = Convert.FromBase64String(data);
                parameterValue = binaryData;
                oParam.Size = binaryData.Length;
            }
            oParam.Value = parameterValue;
            command.Parameters.Add(oParam);
        }
    }
}
