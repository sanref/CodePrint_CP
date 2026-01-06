using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Text;
using Volartec.Framework.Data.Context;
using System.Collections;
using System.Text.RegularExpressions;
using System.Diagnostics;
using HelperData.Context;
using HelperData.Util;

namespace HelperData.Common
{

    /// <summary>
    /// Clase de ayuda para tener acceso a funciones comunes con datos
    /// </summary>    
    public class DataHelper
    {
        public const string SQL_SERVER_SET_DATEFORMAT = "MDY";
        public const string DATETIME_FORMAT = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// Enumeracion de estados posibles de una entidad
        /// </summary>
        public enum enmEntityState
        {
            esAdded,
            esChanged,
            esDeleted,
            esUnchanged
        }

        public enum enmSqlException
        {
            ForeingKeyViolation = 547,
            InvalidDatabase = 4060,
            LoginFailed = 18456,
            UI_PK_Const_Violation = 2627,
            UI_Const_Violation = 2601
        }

        public static string GetConnectionString(string connectionStringName, out string providerName)
        {
            System.Configuration.ConnectionStringSettings settings;
            string _conection = string.Empty;
            providerName = string.Empty;

            if (Debugger.IsAttached && File.Exists(@"..\..\AppDev.config"))
            {

                ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                configFileMap.ExeConfigFilename = @"..\..\AppDev.config";
                Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                ConnectionStringsSection section = (ConnectionStringsSection)config.GetSection("connectionStrings");

                settings = section.ConnectionStrings[connectionStringName];
            }
            else
                settings = ConfigurationManager.ConnectionStrings[connectionStringName];

            if (settings != null)
            {
                _conection = settings.ConnectionString;
                providerName = settings.ProviderName;
            }

            return _conection;
        }

        /// <summary>
        /// Agrega un nuevo parametro a un comando SQL
        /// </summary>
        /// <param name="command">Comando SQL al cual se le agregara el parametro</param>
        /// <param name="parameterName">Nombre del parametro a agregar</param>
        /// <param name="dbType">Tipo de parametro a ser agragado</param>
        /// <param name="value">Valor del parametro</param>
        /// <returns>Parametro del tipo System.Data.Common.DbParameter</returns>
        public static DbParameter AddInParameter(DbCommand command, string parameterName, DbType dbType, object value)
        {
            DbParameter parameter = command.CreateParameter();
            parameter.DbType = dbType;
            parameter.ParameterName = parameterName;

            if (dbType == DbType.Time)
            {
                DateTime newValue = Convert.ToDateTime(((TimeSpan)value).ToString());
                parameter.Value = NullHelper.Object2DBNull(newValue);
            }
            else
            {
                parameter.Value = NullHelper.Object2DBNull(value);
            }

            command.Parameters.Add(parameter);

            return parameter;
        }

        public static DbParameter AddOutParameter(DbCommand command, string parameterName, DbType dbType)
        {
            return AddOutParameter(command, parameterName, dbType, 0);
        }

        public static DbParameter AddOutParameter(DbCommand command, string parameterName, DbType dbType, int size)
        {
            DbParameter parameter = null;

            foreach (DbParameter p in command.Parameters)
            {
                if (string.Equals(p.ParameterName, parameterName, StringComparison.InvariantCultureIgnoreCase))
                {
                    parameter = p;
                    break;
                }
            }

            if (parameter == null)
            {
                parameter = command.CreateParameter();
                parameter.DbType = dbType;
                parameter.ParameterName = parameterName;
                parameter.Direction = ParameterDirection.Output;
                if (size > 0)
                    parameter.Size = size;

                command.Parameters.Add(parameter);
            }
            else
            {
                if (parameter.Direction == ParameterDirection.Input)
                    parameter.Direction = ParameterDirection.InputOutput;
                else
                    parameter.Direction = ParameterDirection.Output;
            }

            return parameter;
        }

        
        /// <summary>
        /// Funcion que permite generar un esquema a partir de un Data Table
        /// </summary>
        /// <param name="dt">Data Table a partir del cual generar el esquema</param>
        /// <param name="toFile">Indica si el resultado de la generación será guardado en un archivo</param>
        /// <param name="path">Paso del archivo donde se guardara el resultado de la generacion del esquema, si el
        /// parámetro toFile es falso, el valor de este parametro no será tomado en cuenta
        /// </param>
        /// <returns>Cadena de texto conteniendo el esquema generado</returns>
        public string GenerateSchemaFromDataTable(DataTable dt, bool toFile, string path)
        {
            StringBuilder builder = new StringBuilder();
            StringWriter writer = new StringWriter(builder);
            string xmlRet;
            try
            {
                if (toFile)
                {
                    dt.WriteXmlSchema(path);
                }
                dt.WriteXmlSchema(writer);
                xmlRet = writer.ToString();
            }
            catch
            {
                xmlRet = "";
            }
            finally
            {
                builder = null;
                writer = null;
            }
            return xmlRet;
        }

        /// <summary>
        /// Funcion que permite generar un esquema a partir de un Data Set
        /// </summary>
        /// <param name="ds">Data Set a partir del cual generar el esquema</param>
        /// <param name="toFile">Indica si el resultado de la generación será guardado en un archivo</param>
        /// <param name="path">Paso del archivo donde se guardara el resultado de la generacion del esquema, si el
        /// parámetro toFile es falso, el valor de este parametro no será tomado en cuenta</param>
        /// <returns>Cadena de texto conteniendo el esquema generado</returns>
        public string GenerateSchemaFromDataSet(DataSet ds, bool toFile, string path)
        {
            StringBuilder builder = new StringBuilder();
            StringWriter writer = new StringWriter(builder);
            string xmlRet = "";
            try
            {
                if (toFile)
                {
                    ds.WriteXmlSchema(path);
                }
                ds.WriteXmlSchema(writer);
                xmlRet = writer.ToString();
            }
            catch
            {
                xmlRet = "";
            }
            finally
            {
                builder = null;
                writer = null;
            }
            return xmlRet;
        }

        public static DataTable GenerateDataTableFromArray(string[] columnNames, Type[] columnTypes, object[,] data)
        {
            if (columnNames.Length != columnTypes.Length)
            {
                throw new DataException("'columnNames' and 'columnTypes' arrays must have the same length");
            }

            if (columnNames.Length != (data.GetUpperBound(1) + 1))
            {
                throw new DataException("The 'data' parameter must have the same column count as the 'columnNames' array length");
            }

            DataTable dt = new DataTable();

            for (int columnIndex = 0; columnIndex < columnNames.Length; columnIndex++)
            {
                dt.Columns.Add(columnNames[columnIndex], columnTypes[columnIndex]);
            }

            for (int rowIndex = 0; rowIndex <= data.GetUpperBound(0); rowIndex++)
            {
                object[] values = new object[data.GetUpperBound(1) + 1];

                for (int colIndex = 0; colIndex <= data.GetUpperBound(1); colIndex++)
                {
                    values[colIndex] = data[rowIndex, colIndex];
                }

                dt.Rows.Add(values);
            }

            return dt.Copy();
        }

        /// <summary>
        /// Permite convertir un Enum en un DataTable, las columnas son:
        /// Value: valor asignado al item
        /// Name: nombre de item de la enumeracion
        /// Description: en caso de haber una descripcion, esta sera agregada a esta columna
        /// </summary>
        /// <param name="pEnum"></param>
        /// <returns>Data table generado con los valores de la enumeración</returns>
        public static DataTable GenerateDataTableFromEnum(Type pEnum)
        {
            DataTable myDataTable = new DataTable(pEnum.Name);
            DataColumn myDataColumn;
            DataRow myDataRow;
            try
            {
                myDataColumn = new DataColumn("Value", typeof(int));
                myDataTable.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn("Name", typeof(String));
                myDataTable.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn("Description", typeof(String));
                myDataTable.Columns.Add(myDataColumn);

                //establecemos la clave primaria
                DataColumn[] mColPK = new DataColumn[1];
                mColPK[0] = myDataTable.Columns[0];
                myDataTable.PrimaryKey = mColPK;
            }
            catch (Exception ex)
            {
                throw new Exception("Error Generando Estructura de DataTable desde Enum", ex);
            }

            try
            {
                int mValor = -1000000;
                String mNombre = "";
                String mDesc = "";

                foreach (FieldInfo oField in pEnum.GetFields())
                {
                    if (mValor != -1000000)
                    {
                        myDataRow = myDataTable.NewRow();
                        mValor = (int)(oField.GetValue(pEnum));

                        mNombre = oField.Name;

                        if (oField.GetCustomAttributes(true).Length > 0)
                        {
                            mDesc = ((DescriptionAttribute)oField.GetCustomAttributes(true).GetValue(0)).Description;
                        }
                        else
                        {
                            mDesc = mNombre;
                        }

                        myDataRow["Value"] = mValor;
                        myDataRow["Name"] = mNombre;
                        myDataRow["Description"] = mDesc;

                        myDataTable.Rows.Add(myDataRow);
                    }
                    else
                    {
                        mValor = 0;
                    }
                }
                return myDataTable;
            }
            catch (Exception ex)
            {
                throw new Exception("Error Insertando Datos desde el Enum al DataTable", ex);
            }
        }

        public static DataTable GetNewDataTableRow(DataTable table, DataRow row)
        {
            DataTable tableAux = table.Clone();
            tableAux.Rows.Clear();
            tableAux.Rows.Add(row.ItemArray);
            return tableAux;
        }

        public static string GetDataViewToString(DataView dataView, string fieldName)
        {
            return GetDataViewToString(dataView, fieldName, ";");
        }

        public static string GetDataViewToString(DataView dataView, string fieldName, string delimiter)
        {
            string stringValue = "";
            for (int i = 0; i < dataView.Count; i++)
            {
                stringValue += dataView[i][fieldName].ToString() + delimiter;
            }

            if (!string.IsNullOrEmpty(stringValue))
            {
                stringValue = stringValue.Substring(0, stringValue.Length - delimiter.Length);
            }
            return stringValue;

        }
        public static string GetDataTableToString(DataTable table, string fieldName)
        {
            return GetDataTableToString(table, fieldName, ";");
        }
        public static string GetDataTableToString(DataTable table, string fieldName, string delimiter)
        {
            string stringValue = "";
            foreach (DataRow row in table.Rows)
            {
                stringValue += row[fieldName].ToString() + delimiter;
            }

            if (!string.IsNullOrEmpty(stringValue))
            {
                stringValue = stringValue.Substring(0, stringValue.Length - delimiter.Length);
            }
            return stringValue;
        }

        public static string GetDataTableToString(DataTable table, string fieldName, string delimiter, bool allowDuplicates)
        {
            if (allowDuplicates)
                return GetDataTableToString(table, fieldName, delimiter);

            string stringValue = string.Empty;
            Dictionary<string, string> values = new Dictionary<string, string>();

            foreach (DataRow row in table.Rows)
            {
                string v = NullHelper.NullToString(row[fieldName], null);
                if (!string.IsNullOrEmpty(v) && !values.ContainsKey(v.Trim().ToLower()))
                {
                    if (!string.IsNullOrEmpty(stringValue))
                        stringValue += delimiter;

                    stringValue += v;
                    values.Add(v.Trim().ToLower(), v);
                }
            }
            return stringValue;
        }

        public static bool ExistsColumn(DataRow dr, string columnName)
        {
            return dr.Table.Columns.IndexOf(columnName) > -1;
        }

        public static bool ExistsColumn(IDataReader dr, string columnName)
        {
            try
            {
                dr.GetOrdinal(columnName);
            }
            catch (IndexOutOfRangeException)
            {

                return false;
            }

            return true;
        }

        public static bool ExistsField(DataContext context, string tableName, string fieldName)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append("Select c.name ");
            commandText.Append("From sys.columns c ");
            commandText.Append("Inner Join sys.tables t on t.object_id=c.object_id ");
            commandText.Append("Where t.name = @TableName ");
            commandText.Append("And c.name = @FieldName");

            DbCommand command = context.GetSqlStringCommand(commandText);
            AddInParameter(command, "@TableName", DbType.String, tableName);
            AddInParameter(command, "@FieldName", DbType.String, fieldName);

            return context.Exists(command);
        }

        public static bool ExistsDataBase(DataContext context, string dataBaseName)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append(" SELECT database_id FROM sys.databases WHERE NAME = @NameBD ");
            DbCommand command = context.GetSqlStringCommand(commandText.ToString());
            DataHelper.AddInParameter(command, "@NameBD", DbType.String, dataBaseName);
            return context.Exists(command);
        }

        public static bool ExistsSysUser(DataContext context, string login)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append("SELECT name ");
            commandText.Append("FROM sysusers ");
            commandText.Append("WHERE name=@Login");

            DbCommand command = context.GetSqlStringCommand(commandText.ToString());

            DataHelper.AddInParameter(command, "@Login", DbType.String, login);

            return context.Exists(command);
        }

        public static bool AllowAlphanumeric(string tableName, DataContext context)
        {
            string fieldName = "Numero";
            bool allowAlphanumeric = true;

            if (ExistsField(context, tableName, "Numero"))
            {
                fieldName = "Numero";
            }
            else if (ExistsField(context, tableName, "Number"))
            {
                fieldName = "Number";
            }

            StringBuilder commandText = new StringBuilder();
            commandText.AppendFormat(" Select {0}", fieldName);
            commandText.AppendFormat(" From {0}", tableName);
            commandText.Append(" where 1=2 ");

            DbCommand command = context.GetSqlStringCommand(commandText);
            DataTable table = context.ExecuteDataTable(command);

            foreach (DataColumn column in table.Columns)
            {
                switch (column.DataType.UnderlyingSystemType.ToString())
                {
                    case "System.SByte":
                    case "System.Byte":
                    case "System.Decimal":
                    case "System.Double":
                    case "System.Int16":
                    case "System.Int32":
                    case "System.Int64":
                    case "System.Single":
                    case "System.UInt16":
                    case "System.UInt32":
                    case "System.UInt64":
                        allowAlphanumeric = false;
                        break;
                    case "System.Char":
                    case "System.String":
                        allowAlphanumeric = true;
                        break;
                    default:
                        allowAlphanumeric = false;
                        break;
                }
            }

            return allowAlphanumeric;
        }

        public static DataTable GetDataTableFromExcelFile(string excelFile, StringBuilder commandText)
        {
            return GetDataTableFromExcelFile(excelFile, commandText.ToString());
        }

        public static DataTable GetDataTableFromExcelFile(string excelFile, string commandText)
        {
            string connectionString = " Provider=Microsoft.JET.OLEDB.4.0;Data Source=" + excelFile + ";Extended Properties =\"Excel 8.0;HDR=Yes;\";";
            OleDbConnection conn = new OleDbConnection(connectionString);
            conn.Open();
            OleDbDataAdapter dataAdapter = new OleDbDataAdapter(commandText, conn);
            DataTable table = new DataTable();
            dataAdapter.Fill(table);
            return table;
        }

        public static DataTable ConvertToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection properties =
               TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            //foreach (PropertyDescriptor prop in properties)
            //{
            //    if (!typeof(Volartec.Framework.Data.Entities.Entity).IsAssignableFrom(prop.PropertyType) &&
            //        !typeof(IList).IsAssignableFrom(prop.PropertyType))
            //        table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            //}
            //foreach (T item in data)
            //{
            //    DataRow row = table.NewRow();
            //    foreach (PropertyDescriptor prop in properties)
            //    {
            //        if (!typeof(Volartec.Framework.Data.Entities.Entity).IsAssignableFrom(prop.PropertyType) &&
            //            !typeof(IList).IsAssignableFrom(prop.PropertyType))
            //            row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
            //    }
            //    table.Rows.Add(row);
            //}
            return table;
        }

        public static DataTable GetRowsDataTable(int rowCount)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RowN", typeof(int));
            for (int i = 0; i < rowCount; i++)
                dt.Rows.Add(i + 1);
            return dt;
        }

        public static string PrepareInValuesForSql(string[] values)
        {
            string auxValues = string.Empty;

            foreach (string value in values)
                auxValues += PrepareInValuesForSql(value) + ",";

            return StringHelper.Remove(auxValues, 1);
        }

        public static string PrepareInValuesForSql(string values)
        {
            values = values.Replace("'", "''");
            values = values.Replace(";", "','");
            values = "N'" + values + "'";
            values = values.Replace(",", "',N'");
            return values.Trim();
        }

        public static string GetDataRowsToString(DataTable table, string delimiter, string lineSeparator)
        {
            return GetDataRowsToString(table, delimiter, lineSeparator, false);
        }

        public static string GetDataRowsToString(DataTable table, string delimiter, string lineSeparator, bool removeLineBreaks)
        {
            StringBuilder convertedRow = new StringBuilder();
            if (table != null && table.Rows.Count != 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    for (int i = 0; i < table.Columns.Count; i++)
                    {
                        if (removeLineBreaks)
                            //Expresion Regular: contempla NewLine y Carriage Return o solo New Line
                            convertedRow.Append(Regex.Replace(row[i].ToString(), @"\r\n?|\n", " ") + delimiter);
                        else
                            convertedRow.Append(row[i] + delimiter);
                    }

                    convertedRow.AppendLine(lineSeparator);
                }
            }
            return convertedRow.ToString();
        }

        public static string ConvertToHTML(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return string.Empty;

            StringBuilder builder = new StringBuilder();
            builder.Append("<table border='1' cellpadding='0' cellspacing='0' style='border-collapse: collapse; font-family: Verdana; font-size: 8pt' bordercolor='#111111' id='AutoNumber1' align='left'>");
            builder.Append("<tr align='left' valign='top'>");
            foreach (DataColumn c in dt.Columns)
            {
                builder.Append("<td bgcolor='#000000'><font color='#ffffff'>");
                builder.Append(c.ColumnName);
                builder.Append("</font></td>");
            }
            builder.Append("</tr>");
            foreach (DataRow r in dt.Rows)
            {
                builder.Append("<tr align='left' valign='top'>");
                foreach (DataColumn c in dt.Columns)
                {
                    builder.Append("<td align='left' valign='top'>");
                    builder.Append(r[c.ColumnName]);
                    builder.Append("</td>");
                }
                builder.Append("</tr>");
            }
            builder.Append("</table>");

            return builder.ToString();
        }

        public static string DataTable2String(DataTable dataTable, bool showTableName)
        {
            StringBuilder sb = new StringBuilder();
            if (dataTable != null)
            {
                string seperator = " | ";

                #region get min length for columns
                Hashtable hash = new Hashtable();
                foreach (DataColumn col in dataTable.Columns)
                    hash[col.ColumnName] = col.ColumnName.Length;
                foreach (DataRow row in dataTable.Rows)
                    for (int i = 0; i < row.ItemArray.Length; i++)
                        if (row[i] != null)
                            if ((row[i].ToString()).Length > (int)hash[dataTable.Columns[i].ColumnName])
                                hash[dataTable.Columns[i].ColumnName] = (row[i].ToString()).Length;
                int rowLength = (hash.Values.Count + 1) * seperator.Length;
                foreach (object o in hash.Values)
                    rowLength += (int)o;
                #endregion get min length for columns

                if (showTableName)
                {
                    sb.Append(new string('=', (rowLength - (" " + dataTable.TableName + " ").Length) / 2));
                    sb.Append(" " + dataTable.TableName + " ");
                    sb.AppendLine(new string('=', (rowLength - (" " + dataTable.TableName + " ").Length) / 2));
                }
                else
                    sb.AppendLine(new string('=', rowLength));

                #region write values
                foreach (DataColumn col in dataTable.Columns)
                    sb.Append(seperator + String.Format("{0,-" + hash[col.ColumnName] + "}", col.ColumnName));
                sb.AppendLine(seperator);
                sb.AppendLine(new string('-', rowLength));
                foreach (DataRow row in dataTable.Rows)
                {
                    for (int i = 0; i < row.ItemArray.Length; i++)
                    {
                        sb.Append(seperator + String.Format("{0," + hash[dataTable.Columns[i].ColumnName] + "}", row[i]));
                        if (i == row.ItemArray.Length - 1)
                            sb.AppendLine(seperator);
                    }
                }
                #endregion write values

                sb.AppendLine(new string('=', rowLength));
            }
            else
                sb.AppendLine("================ DataTable is NULL ================");

            return sb.ToString();
        }


        public static List<T> DataColumToList<T>(DataTable table, string columName)
        {

            List<T> list = new List<T>();
            try
            {
                if (table.Columns.Contains(columName) && table.Columns[columName].DataType == (Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T)))
                    foreach (DataRow row in table.Rows)
                    {
                        if (Convert.IsDBNull(row[columName]))
                            list.Add(default(T));
                        else
                            list.Add((T)row[columName]);
                    }
            }
            catch (Exception ex)
            {
                throw new Exception("DataHelper.DataColumToList(): Imposible assing null value to " + typeof(T).Name + Environment.NewLine + ex.Message, ex);
            }
            return list;
        }

        
    }
}