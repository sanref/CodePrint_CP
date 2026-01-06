using System.Text;
using System.Data;
using System.Data.Common;
using Volartec.Framework.Data.Context;
using Volartec.Framework.Common;
using System.Collections.Generic;

namespace Volartec.Framework.Data.Common
{
    /// <summary>
    /// Clase para tener acceso a funciones de lectura de datos de la base de datos de Auditoría
    /// </summary> 
    public class AuditLogHelper
    {
        public static DataTable GetAuditFields(string connectionStringName, string tableName, string mainFieldName, int ID, LoginInfo loginInfo)
        {
            string _tableName = tableName;

            DataContext _dc = DataContextProvider.GetDataContext(loginInfo, connectionStringName);

            StringBuilder sql = new StringBuilder();
            sql.AppendFormat("Select * ");
            sql.AppendFormat(" From {0} ", _tableName);
            sql.AppendFormat(" Where {0} =@ID ", mainFieldName);

            DbCommand command = _dc.GetSqlStringCommand(sql.ToString());
            DataHelper.AddInParameter(command, "@ID", DbType.Int32, ID);
            return _dc.ExecuteDataTable(command);

        }

        public static DataTable GetAuditTableFields(string connectionStringName, string tableName, LoginInfo loginInfo)
        {
            string _tableName = tableName;

            DataContext _dc = DataContextProvider.GetDataContext(loginInfo, connectionStringName);

            StringBuilder sql = new StringBuilder();
            sql.AppendFormat("Select * ");
            sql.AppendFormat(" From TablasAuditoria ");
            sql.AppendFormat(" Where NombreTabla =@TableName ", _tableName);

            DbCommand command = _dc.GetSqlStringCommand(sql.ToString());
            DataHelper.AddInParameter(command, "@TableName", DbType.String, _tableName);
            return _dc.ExecuteDataTable(command);

        }

        public static DataTable GetAuditLogInfo(string connectionStringName, string tableName, string mainFieldName, int ID, int Top, string fieldOrder, LoginInfo loginInfo, bool includeHistoric = false)
        {
            StringBuilder sql = new StringBuilder();
            string _tableName = "audit" + tableName;
            DataTable historicAudit;
            DataContext _dc = DataContextProvider.GetDataContext(loginInfo, connectionStringName);

            if (includeHistoric)
            {
                StringBuilder select = new StringBuilder(); ;
                historicAudit = GetHistoricAuditDataBaseNames(_dc, connectionStringName);

                List<string> auditColumns = DataHelper.DataColumToList<string>(GetAuditLogInfoGetColumns(_tableName, connectionStringName, _dc), "ColumnName");

                sql.Append(" Select ");
                auditColumns.ForEach(row => sql.Append(row + ","));
                sql.Remove(sql.Length - 1, 1);
                sql.AppendFormat(" From {0}..{1} ", connectionStringName, _tableName);
                sql.AppendFormat(" Where {0} =@ID ", mainFieldName);
                foreach (DataRow row in historicAudit.Rows)
                {
                    List<string> historicColumns = DataHelper.DataColumToList<string>(GetAuditLogInfoGetColumns(_tableName, row[0].ToString(), _dc), "ColumnName");

                    sql.Append(" UNION  Select ");

                    foreach (string column in auditColumns)
                    {
                        if (historicColumns.Exists(x => x == column))
                            select.Append(column + ",");
                        else
                            select.Append("null,");
                    }

                    select.Remove(select.Length - 1, 1);
                    sql.Append(select);
                    sql.AppendFormat(" From {0}..{1} ", row[0], _tableName);
                    sql.AppendFormat(" Where {0} =@ID ", mainFieldName);
                    select = new StringBuilder();
                }
            }
            else
            {
                if (Top == 0)
                    sql.AppendFormat("Select * ");
                else
                    sql.AppendFormat("Select Top {0} * ", Top);

                sql.AppendFormat(" From {0} ", _tableName);
                sql.AppendFormat(" Where {0} = @ID ", mainFieldName);
            }


            sql.AppendFormat(" Order By {0} ", fieldOrder);

            DbCommand command = _dc.GetSqlStringCommand(sql.ToString());
            DataHelper.AddInParameter(command, "@ID", DbType.Int32, ID);
            return _dc.ExecuteDataTable(command);
        }

        private static DataTable GetAuditLogInfoGetColumns(string tableName, string dataBaseName, DataContext dc)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" DECLARE @statement NVARCHAR(max)  ");
            sql.AppendFormat(" SET @statement = '{0}' + N'..sp_executesql N''  ", dataBaseName);
            sql.Append(" SELECT ''''['''' + [column].COLUMN_NAME + '''']'''' AS [ColumnName] ");
            sql.Append(" FROM INFORMATION_SCHEMA.TABLES[table]  ");
            sql.Append(" INNER JOIN INFORMATION_SCHEMA.COLUMNS[column] ON[table].TABLE_NAME = [column].TABLE_NAME  ");
            sql.AppendFormat(" WHERE[table].TABLE_TYPE = ''''BASE TABLE'''' AND[table].TABLE_NAME <> ''''sysdiagrams'''' AND[table].TABLE_NAME = ''''' + '{0}' + '''''  ", tableName);
            sql.Append(" ORDER BY[table].TABLE_NAME ASC,[column].ORDINAL_POSITION ASC ''' ");
            sql.Append(" EXEC sp_executesql @statement ");

            DbCommand command = dc.GetSqlStringCommand(sql.ToString());
            return dc.ExecuteDataTable(command);
        }

        private static DataTable GetHistoricAuditDataBaseNames(DataContext dc, string connectionStringName)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendFormat("SELECT name FROM sys.databases WHERE name like '{0}_Historic%' ", connectionStringName);
            DbCommand command = dc.GetSqlStringCommand(sql.ToString());
            return dc.ExecuteDataTable(command);
        }

    }
}
