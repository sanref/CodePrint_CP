using System;
using System.Data;

namespace HelperData.Common
{
    /// <summary>
    /// Clase de ayuda, que permite hacer el tratamiento de los valores nulos
    /// </summary>
    public static class NullHelper
    {
        /// <summary>
        /// Convierte un valor a su correspondiente en nulo en la base de datos, siempre y cuando el valor que
        /// llegue sea nulo utilizando alguna de las constantes propias de esta clase
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <returns></returns>
        public static object Object2DBNull(object vVar)
        {

            string cGetTipeName;

            if (vVar == null)
                return DBNull.Value;

            try
            {
                cGetTipeName = vVar.GetType().Name;
            }
            catch
            {
                cGetTipeName = "String";
            }

            switch (cGetTipeName)
            {
                case "Integer":
                case "Int32":
                    if ((int?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
                case "String":
                    if ((string)vVar == String.Empty || (string)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
                case "char":
                    if ((char?)vVar == ' ' || (char?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;

                case "TimeSpan":

                    if ((TimeSpan?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    else
                    {
                        TimeSpan auxOld = ((TimeSpan?)vVar).Value;
                        TimeSpan auxNew = new TimeSpan(auxOld.Hours, auxOld.Minutes, auxOld.Seconds);
                        return auxNew;
                    }

                case "DateTime":
                case "Date":
                    if ((DateTime?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
                case "Double":
                    if ((double?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
                case "Decimal":
                    if ((decimal?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
                case "Float":
                case "Single":
                    if ((float?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
                case "Byte":
                    if ((byte?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
                case "Short":
                case "Int16":
                    if ((short?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
                case "Int64":
                case "Long":
                    if ((long?)vVar == null)
                    {
                        return DBNull.Value;
                    }
                    break;
            }
            return vVar;
        }
        /// <summary>
        /// Convierte de un valor nulo que viene de la base de datos a un valor nulo segun alguna de
        /// las constantes propias de esta clase
        /// </summary>
        /// <param name="dataReader">DataReader donde se encuentra el valor</param>
        /// <param name="fieldName">Campo a validar</param>
        /// <param name="overridesNull">Si es verdadero, se se utilizara el valor especificado en pOverridesNullValue en vez
        /// de alguna de las constantes propias de esta clase
        /// </param>
        /// <param name="overridesNullValue">Valor a utilizar por reemplazo de alguna de las constantes propias de esta clase</param>
        /// <returns></returns>
        public static object DBNullToObject(IDataReader dataReader, String fieldName, bool overridesNull, object overridesNullValue)
        {
            object obj = dataReader[fieldName];

            if (obj == DBNull.Value)
                return ((overridesNull == false) ? null : overridesNullValue);
            else
                return obj;
        }

        public static object DBNullToObject(DataRow row, String fieldName, bool overridesNull, object overridesNullValue)
        {
            int pos = row.Table.Columns[fieldName].Ordinal;

            if (row.IsNull(pos))
                return ((overridesNull == false) ? null : overridesNullValue);
            else
                return row[pos];
        }

        public static object DBNullToObject(IDataReader dataReader, String fieldName, bool overridesNull, object overridesNullValue, bool checkColumn)
        {
            if (checkColumn && !DataHelper.ExistsColumn(dataReader, fieldName))
            {
                return null;
            }


            int pos = dataReader.GetOrdinal(fieldName);

            if (dataReader.IsDBNull(pos))
                return ((overridesNull == false) ? null : overridesNullValue);
            else
                return dataReader[pos];
        }

        public static object DBNullToObject(DataRow row, String fieldName, bool overridesNull, object overridesNullValue, bool checkColumn)
        {
            if (checkColumn && !DataHelper.ExistsColumn(row, fieldName))
            {
                return null;
            }

            int pos = row.Table.Columns[fieldName].Ordinal;

            if (row.IsNull(pos))
                return ((overridesNull == false) ? null : overridesNullValue);
            else
                return row[pos];
        }

        public static object DBNullToObject(object nullableObject)
        {
            if (nullableObject is DBNull)
            {
                return null;
            }
            else
            {
                return nullableObject;
            }
        }

        public static short? DBNullToInt16(IDataReader dataReader, int ordinal, bool overridesNull, short? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetInt16(ordinal);
        }

        public static int? DBNullToInt32(IDataReader dataReader, int ordinal, bool overridesNull, int? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetInt32(ordinal);
        }

        public static long? DBNullToInt64(IDataReader dataReader, int ordinal, bool overridesNull, long? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetInt64(ordinal);
        }

        public static double? DBNullToDouble(IDataReader dataReader, int ordinal, bool overridesNull, double? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetDouble(ordinal);
        }

        public static decimal? DBNullToDecimal(IDataReader dataReader, int ordinal, bool overridesNull, decimal? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetDecimal(ordinal);
        }

        public static float? DBNullToSingle(IDataReader dataReader, int ordinal, bool overridesNull, float? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetFloat(ordinal);
        }

        public static string DBNullToString(IDataReader dataReader, int ordinal, bool overridesNull, string overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetString(ordinal);
        }

        public static bool? DBNullToBoolean(IDataReader dataReader, int ordinal, bool overridesNull, bool? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetBoolean(ordinal);
        }

        public static char? DBNullToChar(IDataReader dataReader, int ordinal, bool overridesNull, char? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetChar(ordinal);
        }

        public static byte? DBNullToByte(IDataReader dataReader, int ordinal, bool overridesNull, byte? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetByte(ordinal);
        }

        public static DateTime? DBNullToDateTime(IDataReader dataReader, int ordinal, bool overridesNull, DateTime? overridesNullValue)
        {
            if (dataReader.IsDBNull(ordinal))
                return ((overridesNull) ? overridesNullValue : null);
            else
                return dataReader.GetDateTime(ordinal);
        }



        public static object NullToObject(object value, object valueIfNull)
        {
            if (value == null)
                return valueIfNull;

            if (value is DBNull)
                return valueIfNull;

            return value;
        }

        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static bool? NullToBoolean(Object vVar, bool? bDefault)
        {
            bool? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (bool?)Convert.ToBoolean(vVar);
                }
                return ret;
            }
            catch
            {
                if (vVar is Int32)
                {
                    return ((int)vVar == 1);
                }

                if (vVar is string)
                {
                    return string.Equals(vVar, "1");
                }

                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static String NullToString(Object vVar, String bDefault)
        {
            string ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = Convert.ToString(vVar);
                }
                return ret;
            }
            catch
            {
                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static int? NullToInteger(Object vVar, int? bDefault)
        {
            int? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (int?)Convert.ToInt32(vVar);
                }
                return ret;
            }
            catch
            {
                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static long? NullToLong(Object vVar, long? bDefault)
        {
            long? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (long?)Convert.ToInt64(vVar);
                }
                return ret;
            }
            catch
            {
                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static char? NullToChar(Object vVar, char? bDefault)
        {
            char? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (char?)Convert.ToChar(vVar);
                }
                return ret;
            }
            catch
            {
                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static byte? NullToByte(Object vVar, byte? bDefault)
        {
            byte? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (byte?)Convert.ToByte(vVar);
                }
                return ret;
            }
            catch
            {
                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static DateTime? NullToDate(Object vVar, DateTime? bDefault)
        {
            DateTime? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (DateTime?)vVar;
                }
                return ret;
            }
            catch
            {
                return bDefault;

            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static decimal? NullToDecimal(Object vVar, decimal? bDefault)
        {
            decimal? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (decimal?)Convert.ToDecimal(vVar);
                }
                return ret;
            }
            catch
            {
                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static double? NullToDouble(Object vVar, double? bDefault)
        {
            double? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (double?)Convert.ToDouble(vVar);
                }
                return ret;
            }
            catch
            {
                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static float? NullToSingle(Object vVar, float? bDefault)
        {
            float? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (float?)Convert.ToSingle(vVar);
                }
                return ret;
            }
            catch (Exception)
            {
                return bDefault;
            }
        }
        /// <summary>
        /// Valida si un valor es nulo, en caso de serlo devuelve lo especificado en bDefault
        /// </summary>
        /// <param name="vVar">Valor a validar por nulo</param>
        /// <param name="bDefault">Valor a devolver por nulo</param>
        /// <returns></returns>                      
        public static short? NullToShort(Object vVar, short? bDefault)
        {
            short? ret;
            try
            {
                if (vVar == null || vVar == DBNull.Value)
                {
                    ret = bDefault;
                }
                else
                {
                    ret = (short?)Convert.ToInt16(vVar);
                }
                return ret;
            }
            catch
            {
                return bDefault;
            }
        }

        public static double? NullDivide<N, D>(N numerator, D denominator, double? bDefault)
        {
            if (IsNullOrZero<D>(denominator))
                return bDefault;

            if (numerator == null)
                return bDefault;

            double? n = ((double?)Convert.ChangeType(numerator, typeof(double)));
            double? d = ((double?)Convert.ChangeType(denominator, typeof(double)));

            return n / d;
        }

        private static bool IsNullOrZero<T>(T denominator)
        {
            if (denominator != null)
                return ((double)Convert.ChangeType(denominator, typeof(double))) == 0;
            return true;
        }

        public static bool IsNullOrZero(short? value)
        {
            return (!value.HasValue || value.Value == 0);
        }
        public static bool IsNullOrZero(int? value)
        {
            return (!value.HasValue || value.Value == 0);
        }
        public static bool IsNullOrZero(long? value)
        {
            return (!value.HasValue || value.Value == 0);
        }
        public static bool IsNullOrZero(decimal? value)
        {
            return (!value.HasValue || value.Value == 0);
        }
        public static bool IsNullOrZero(float? value)
        {
            return (!value.HasValue || value.Value == 0);
        }
        public static bool IsNullOrZero(double? value)
        {
            return (!value.HasValue || value.Value == 0);
        }

        public static int? ZeroToNull(int? value)
        {
            if (value.HasValue && value.Value == 0)
                return null;
            else
                return value;
        }

        public static float? ZeroToNull(float? value)
        {
            if (value.HasValue && value.Value == 0)
                return null;
            else
                return value;
        }

        public static short NullToZero(short? value)
        {
            return NullToShort(value, 0).Value;
        }
        public static int NullToZero(int? value)
        {
            return NullToInteger(value, 0).Value;
        }
        public static long NullToZero(long? value)
        {
            return NullToLong(value, 0).Value;
        }
        public static decimal NullToZero(decimal? value)
        {
            return NullToDecimal(value, 0).Value;
        }
        public static float NullToZero(float? value)
        {
            return NullToSingle(value, 0).Value;
        }
        public static double NullToZero(double? value)
        {
            return NullToDouble(value, 0).Value;
        }


    }

}
