using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace Volartec.Framework.Common.Util
{
    public class DataTableHelper
    {
        public static string FindKeyColumns(DataTable table, string searchContains)
        {
            foreach (DataColumn col in table.Columns)
            {
                if (col.ColumnName.Contains(searchContains))
                {
                    return col.ColumnName.ToString();
                }
            }
            return string.Empty;
        }

        public static DataTable DeleteDuplicates(DataTable table, params string[] columnsReturned)
        {
            DataView view = table.DefaultView;
            DataTable newTable = view.ToTable(true, columnsReturned);
            return newTable;
        }

        public static List<T> ConvertToList<T>(DataTable dt) where T : class
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }
        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        if (dr[column.ColumnName] is DBNull)
                            continue;
                        else if (dr[column.ColumnName] is byte)
                            pro.SetValue(obj, short.Parse(dr[column.ColumnName].ToString()));
                        else
                            pro.SetValue(obj, dr[column.ColumnName]);
                    else
                        continue;
                }
            }
            return obj;
        }
    }
}
