using System;
using System.Collections.Generic;
using System.Text;
using Volartec.Framework.Common.Util;
using Volartec.Framework.Data.Context;
using System.Data;
using System.Data.Common;

namespace Volartec.Framework.Data.Common
{
    public class SqlHelper
    {
        public static IEnumerable<string> GetSelectFields(string sql)
        {
            sql = StringHelper.CleanStringControlChars(sql);
            List<string> fields = new List<string>();
            string select = GetClause(sql, SqlClause.Select, false);

            if (ExistsTop(select))
                select = RemoveTopClause(select);

            string aux = select;

            aux = aux.Replace("''", "XX");
            aux = aux.Replace("'''", "XXX");

            aux = StringHelper.ReplaceString(aux, '(', ')', 'X');
            aux = StringHelper.ReplaceString(aux, '\'', '\'', 'X');

            int countLenght = 0;
            string[] fullFields = aux.Split(new string[] { "," }, StringSplitOptions.None);
            for (int i = 0; i < fullFields.Length; i++)
            {
                string field = select.Substring(countLenght, fullFields[i].Length);
                countLenght += fullFields[i].Length + 1;
                string[] fieldAndAlias = field.ToUpper().Split(new string[] { "AS" }, StringSplitOptions.None);
                fields.Add(fieldAndAlias[0].Trim());
            }

            return fields;
        }

        public static string RemoveTopClause(string sql)
        {
            sql = StringHelper.CleanStringControlChars(sql);
            StringBuilder result = new StringBuilder();
            string[] sqlAux = sql.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            bool existsTop = false;

            for (int i = 0; i < sqlAux.Length; i++)
            {
                switch (sqlAux[i].ToLower().Trim())
                {
                    case "top":
                        existsTop = true;
                        break;

                    case "percent":
                        //no concatenar
                        break;

                    default:
                        long auxNumber;
                        if (existsTop && long.TryParse(sqlAux[i].ToLower().Trim(), out auxNumber))
                        {
                            //no concatena y cualquier número que siga en otras iteraciones no sera de un top
                            existsTop = false;
                            break;
                        }
                        result.Append(" ");
                        result.Append(sqlAux[i]);

                        break;
                }
            }
            return result.ToString();
        }

        public static bool ExistsTop(string select)
        {
            return select.ToLower().Contains(" top ");
        }

        /// <summary>
        /// Encontrar y devolver una cláusula desde una sentencia SQL. No se incluye la cláusula en el resultado.
        /// </summary>
        /// <param name="sql">La sentencia SQL</param>
        /// <param name="clause">La cláusula deseada</param>
        /// <returns>La cadena SQL que representa la cláusula deseada, sin incluir la cláusula en el resultado</returns>
        public static string GetClause(string sql, SqlClause clause)
        {
            return GetClause(sql, clause, false);
        }

        /// <summary>
        /// Encontrar y devolver una cláusula desde una sentencia SQL
        /// </summary>
        /// <param name="sql">La sentencia SQL</param>
        /// <param name="clause">La cláusula deseada</param>
        /// <param name="includeClause">Indica si se debe incluir la cláusula en el resultado</param>
        /// <returns>La cadena SQL que representa la cláusula deseada</returns>
        public static string GetClause(string sql, SqlClause clause, bool includeClause)
        {
            sql = StringHelper.CleanStringControlChars(sql);
            string[] clauseNames = new string[] { "Select", "From", "Where", "Group By", "Having", "Order By" };

            string strSql = RemoveParenthesis(sql);
            string sqlAux = strSql;
            string result = string.Empty;
            int clauseIndex = (int)clause;
            string clauseName = clauseNames[clauseIndex];

            sqlAux = StringHelper.ReplaceString(sqlAux, '[', ']', 'X');
            sqlAux = StringHelper.ReplaceString(sqlAux, '(', ')', 'X');
            sqlAux = StringHelper.ReplaceString(sqlAux, '\'', '\'', 'X');

            int clausePosition = sqlAux.IndexOf(clauseName, StringComparison.InvariantCultureIgnoreCase);
            if (clausePosition >= 0)
                result = strSql.Substring(clausePosition + (includeClause ? 0 : clauseName.Length)).Trim();

            for (int i = clauseIndex + 1; i < clauseNames.Length; i++)
            {
                clauseName = clauseNames[i];
                sqlAux = result;
                sqlAux = StringHelper.ReplaceString(sqlAux, '[', ']', 'X');
                sqlAux = StringHelper.ReplaceString(sqlAux, '(', ')', 'X');
                sqlAux = StringHelper.ReplaceString(sqlAux, '\'', '\'', 'X');
                clausePosition = sqlAux.IndexOf(clauseName, StringComparison.InvariantCultureIgnoreCase);
                if (clausePosition >= 0)
                    result = result.Substring(0, clausePosition).Trim();
            }

            return result;
        }

        private static string RemoveParenthesis(string sql)
        {
            sql = StringHelper.CleanStringControlChars(sql);
            if (!string.IsNullOrEmpty(sql))
            {
                if (sql.StartsWith("(") && sql.EndsWith(")"))
                {
                    sql = sql.Substring(1);
                    sql = sql.Substring(0, sql.Length - 1);
                }
            }
            return sql;
        }

        public static StringBuilder GetFieldDependencies(string tableName, string fieldName)
        {
            return GetFieldDependencies(tableName, fieldName, false);
        }
        public static StringBuilder GetFieldDependencies(string tableName, string fieldName, bool fullSearch)
        {
            StringBuilder commandText = new StringBuilder();

            commandText.Append("Select (sysusers.name + '.' + tablasF.name) as tabla, Camposf.name as campo ");
            commandText.Append(" from syscolumns");
            commandText.Append(" inner join sysreferences on syscolumns.colid=sysreferences.rkey1 and syscolumns.id=sysreferences.rkeyid");
            commandText.Append(" inner join sysobjects on syscolumns.id=sysobjects.id");
            commandText.Append(" inner join sysobjects tablasF on sysreferences.fkeyid=TablasF.id");
            commandText.Append(" inner join syscolumns CamposF on sysreferences.fkey1=CamposF.colid and sysreferences.fkeyid=CamposF.id");
            commandText.Append(" inner join sysusers on tablasF.uid=sysusers.uid");
            commandText.AppendFormat(" where syscolumns.name=N'{0}'", fieldName);

            if (fullSearch)
            {
                commandText.Append(" union");
                commandText.Append(" Select (sysusers.name + '.' + sysobjects.name) as Tabla, syscolumns.name as campo ");
                commandText.Append(" from sysobjects");
                commandText.Append(" inner join syscolumns on sysobjects.id=syscolumns.id");
                commandText.Append(" inner join sysusers on sysobjects.uid=sysusers.uid");
                commandText.AppendFormat(" where syscolumns.name like N'%{0}%' and not sysobjects.name=N'{1}'", fieldName, tableName);
                commandText.Append(" and sysobjects.xtype='U'");
            }
            commandText.Append(" order by tabla");
            return commandText;
        }

        public static StringBuilder GetSqlFieldsFromTable(string tableName)
        {
            return GetSqlFieldsFromTable(tableName, false);
        }

        public static StringBuilder GetSqlFieldsFromTable(string tableName, bool excludedIdentity)
        {
            StringBuilder commandText = new StringBuilder();

            commandText.Append("SELECT syscolumns.Name ");
            commandText.Append("from syscolumns ");
            commandText.Append("inner join sysobjects on sysobjects.Id=syscolumns.ID ");
            commandText.AppendFormat("where sysobjects.name=N'{0}'", tableName);
            if (excludedIdentity)
                commandText.Append("and dbo.syscolumns.Status & 128 <> 128 ");
            commandText.Append("order by colid ");

            return commandText;
        }

        public static StringBuilder GetSqlRelationshipFromTable(string pkFieldName)
        {
            return GetSqlRelationshipFromTable(pkFieldName, false);
        }
        public static StringBuilder GetSqlRelationshipFromTable(string pkFieldName, bool includeColumnName)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append("Select tablasF.name as Tabla");
            if (includeColumnName)
            {
                commandText.Append(", CamposF.name as ColumnName ");
            }
            commandText.Append(" from syscolumns inner join sysreferences on syscolumns.colid=sysreferences.rkey1 and syscolumns.id=sysreferences.rkeyid");
            commandText.Append(" inner join sysobjects on syscolumns.id=sysobjects.id");
            commandText.Append(" inner join sysobjects tablasF on sysreferences.fkeyid=TablasF.id");
            commandText.Append(" inner join syscolumns CamposF on sysreferences.fkey1=CamposF.colid and sysreferences.fkeyid=CamposF.id");
            commandText.Append(" inner join sysusers on tablasF.uid=sysusers.uid");
            commandText.AppendFormat(" where upper(syscolumns.name)=upper(N'{0}') and fkey1=2", pkFieldName);
            return commandText;
        }

        public static string GetPrimaryKeyNameFromTable(DataContext dc, string tableName)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append(" SELECT dbo.syscolumns.name AS ColumnaIdNombre, dbo.syscolumns.status, dbo.sysobjects.name AS Tabla ");
            commandText.Append(" FROM dbo.syscolumns INNER JOIN dbo.sysobjects ON dbo.syscolumns.id = dbo.sysobjects.id ");
            commandText.Append(" Where (dbo.syscolumns.Status & 128 = 128 and dbo.sysobjects.name=@TableName)");

            DbCommand command = dc.GetSqlStringCommand(commandText);
            DataHelper.AddInParameter(command, "@TableName", DbType.String, tableName);
            DataTable table = dc.ExecuteDataTable(command);

            if (table.Rows.Count > 0)
            {
                return table.Rows[0]["ColumnaIdNombre"].ToString();
            }
            else
            {
                return string.Empty;
            }
        }

        public static string GetStringFromSQL(DataContext dc, string commandText)
        {
            return GetStringFromSQL(dc, commandText, "; ");
        }
        public static string GetStringFromSQL(DataContext dc, string commandText, string delimiter)
        {
            DataTable table = null;
            if (StringHelper.ContainsString(commandText, ' ', "SELECT"))
                table = dc.ExecuteDataTable(commandText);
            else
                table = dc.ExecuteDataTable(commandText, CommandType.StoredProcedure);

            return GetStringFromRecordset(table, delimiter);

        }

        public static string GetStringFromRecordset(DataTable table, string delimiter)
        {
            StringBuilder rowString = new StringBuilder();
            if (table != null)
            {
                foreach (DataRow row in table.Rows)
                {
                    if (delimiter != Environment.NewLine)
                        rowString.Append(row[0].ToString() + delimiter);
                    else
                    {
                        rowString.Append(row[0].ToString());
                        rowString.AppendLine();
                    }
                }
            }
            if (rowString.Length > 0 && delimiter != Environment.NewLine)
            {
                // eliminar el delimitador final
                rowString = StringHelper.Remove(rowString, delimiter.Length);
            }
            return rowString.ToString();
        }

        /// <summary>
        /// Devuelve un diccionario de todos los pares (NombreColumna, Campo) desde un select
        /// </summary>
        public static Dictionary<string, string> GetSelectFieldsDictionary(string sql)
        {
            sql = StringHelper.CleanStringControlChars(sql);
            Dictionary<string, string> fields = new Dictionary<string, string>();
            string select = SqlHelper.GetClause(sql, SqlClause.Select, false);

            if (ExistsTop(select))
                select = RemoveTopClause(select);

            string aux = select;

            aux = aux.Replace("''", "XX");
            aux = aux.Replace("'''", "XXX");

            aux = StringHelper.ReplaceString(aux, '(', ')', 'X');
            aux = StringHelper.ReplaceString(aux, '\'', '\'', 'X');

            int countLenght = 0;
            string[] fullFields = aux.Split(new string[] { "," }, StringSplitOptions.None);
            for (int i = 0; i < fullFields.Length; i++)
            {
                string field = select.Substring(countLenght, fullFields[i].Length);
                countLenght += fullFields[i].Length + 1;

                string value = field;
                string key = field;

                int asIndex = field.ToUpper().LastIndexOf("AS");

                if (asIndex >= 0)
                {
                    value = field.Substring(0, asIndex - 1).Trim();
                    key = field.Substring(asIndex + 2).Trim();
                }

                fields.Add(key, value);
            }

            return fields;
        }


        /// <summary>
        /// Encuentra y devuelve el nombre de una Expresion
        /// </summary>
        public static string GetExpressionName(string expression)
        {
            string expressionName;

            expressionName = GetExpressionName(expression, "<=");
            if (expressionName != string.Empty)
                return expressionName;
            else
                expressionName = GetExpressionName(expression, ">=");

            if (expressionName != string.Empty)
                return expressionName;
            else
                expressionName = GetExpressionName(expression, "=");

            if (expressionName != string.Empty)
                return expressionName;
            else
                expressionName = GetExpressionName(expression, "<");

            if (expressionName != string.Empty)
                return expressionName;
            else
                expressionName = GetExpressionName(expression, ">");

            if (expressionName != string.Empty)
                return expressionName;
            else
                expressionName = GetExpressionName(expression, "Like");

            if (expressionName != string.Empty)
                return expressionName;
            else
                expressionName = GetExpressionName(expression, " in (");

            if (expressionName != string.Empty)
                return expressionName;
            else
                expressionName = GetExpressionName(expression, "  in(");

            if (expressionName != string.Empty)
                return expressionName;
            else
                expressionName = GetExpressionName(expression, "  in(");

            return expressionName;
        }

        private static string GetExpressionName(string expression, string operatorSymbol)
        {
            string field;
            int operatorPosition;

            operatorPosition = expression.IndexOf(operatorSymbol, 1);
            if (operatorPosition > 0)
            {
                field = expression.Substring(0, operatorPosition);
                return field.Trim();
            }
            else return string.Empty;
        }

        /// <summary>
        /// Returns a Root/Hierarchy ID Relationship table using recursion
        /// </summary>
        /// <param name="tableViewName">The table/View name</param>
        /// <param name="pkName">The pk column name</param>
        /// <param name="parentFkName">The parent column name foreing to the same table</param>
        /// <returns></returns>
        public static StringBuilder GetHierarchyPartCommandText(string tableViewName, string pkName, string parentFkName)
        {
            StringBuilder commandText = new StringBuilder();

            commandText.Append("WITH H AS (");
            commandText.Append($" SELECT T.{pkName} AS ID, T.{parentFkName} as ParentID, T.{pkName} AS RootID, 1 AS [LEVEL] ");
            commandText.Append($" FROM {tableViewName} T ");
            commandText.Append(" UNION ALL ");
            commandText.Append($" SELECT TH.{pkName}, TH.{parentFkName}, H.RootID, H.[LEVEL] + 1 AS [LEVEL] ");
            commandText.Append($" FROM {tableViewName} TH ");
            commandText.Append($" INNER JOIN H ON H.ID = TH.{parentFkName} ");
            commandText.Append(")");

            return commandText;
        }
    }

    public enum SqlClause
    {
        Select = 0,
        From = 1,
        Where = 2,
        GroupBy = 3,
        Having = 4,
        OrderBy = 5
    }
}
