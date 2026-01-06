using HelperData.Common;
using HelperData.Context;
using System.Collections.Generic;

namespace Data.DataContextProvider
{
    public class DataContextProvider
    {
        private static Dictionary<string, DataContext> _contexts = new Dictionary<string, DataContext>();

        public static DataContext GetDataContext(string user, string pass, string StringConnectionName)
        {

            string providerName = "System.Data.SqlClient";
            string connectionString = string.Empty;

            if (!string.IsNullOrEmpty(StringConnectionName))
                connectionString = DataHelper.GetConnectionString(StringConnectionName, out providerName);


            DataContext newContext = new DataContext(user, pass, connectionString, providerName);
            //if (_contexts.ContainsKey(login.UserName))
            //    _contexts.Remove(login.UserName);

            //_contexts.Add(login.UserName, newContext);

            return newContext;

        }
        public static DataContext GetDataContext(string user, string pass, string connectionStringName, bool mfileConn = false)
        {
            string providerName;
            string connectionString;
            connectionString = DataHelper.GetConnectionString(connectionStringName, out providerName);

            DataContext newContext = null;

            if (!string.IsNullOrEmpty(connectionString))
            {
                newContext = new DataContext(user, pass, connectionString, providerName);
            }
            return newContext;

        }

        public static void ClearContexts()
        {
            _contexts.Clear();
        }
    }
}
