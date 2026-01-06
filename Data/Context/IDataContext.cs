using System;
using System.Data;
using System.Data.Common;
using System.Text;
namespace HelperData.Context
{
    public interface IDataContext
    {
        bool ActiveShutDown { get; set; }
        int CommandTimeOut { get; set; }
        string ConnectionString { get; set; }
        string CustomProperty { get; set; }
        DbProviderFactory DataFactory { get; set; }
        TimeSpan? InactiveTime { get; set; }
        DateTime? IncativityTime { get; set; }
        bool IsAlertShutDown { get; set; }
        bool IsCountCancel { get; set; }
        bool IsDone { get; set; }
        int TimeOutActivity { get; set; }

        void BeginTransaction();
        void BeginTransaction(int? commandTimeOut);
        void BulkCopy(DataTable dt);
        void CloseConection(bool killConnection = false, string programName = null);
        void CloseDataReader(IDataReader dr);
        void CommitTransaction();
        void CreateTableFromDataTable(DataTable dt);
        DataSet ExecuteDataSet(DbCommand command);
        DataSet ExecuteDataSet(DbCommand command, string tableName);
        DataTable ExecuteDataTable(string commandText);
        DataTable ExecuteDataTable(DbCommand command);
        DataTable ExecuteDataTable(string commandText, CommandType cmdType);
        DataTable ExecuteDataTable(string commandText, string tableName);
        DataTable ExecuteDataTable(DbCommand command, string tableName);
        DataTable ExecuteDataTable(string commandText, CommandType cmdType, string tableName);
        int ExecuteNonQuery(StringBuilder commandText);
        int ExecuteNonQuery(DbCommand command);
        IDataReader ExecuteReader(string commandText);
        IDataReader ExecuteReader(DbCommand command);
        IDataReader ExecuteReader(string commandText, CommandType cmdType);
        object ExecuteScalar(string commandText);
        object ExecuteScalar(DbCommand command);
        object ExecuteScalar(string commandText, CommandType cmdType);
        bool Exists(string commandText);
        bool Exists(DbCommand command);
        bool ExistsTable(string tableName);
        void FillDataTable(DataTable table, DbCommand command);
        DbConnection GetConnection();
        string GetCurrentUserFromDataBase();
        DateTime GetDate();
        DataTable GetDBProcesses(string loginName);
        DataTable GetDBProcesses(string loginName, string hostname, string dataBase);
        DataTable GetFieldDependencies(string tableName, string fieldName, bool fullSearch);
        string GetLastCommandText();
        int GetLastId();
        object GetParameterValue(ref DbCommand command, string parameter);
        string[] GetPKFieldsNames(string tableName);
        DbCommand GetSqlStringCommand(StringBuilder commandText);
        DbCommand GetSqlStringCommand(string commandText);
        DbCommand GetSqlStringCommand(StringBuilder commandText, int commandTimeout);
        DbCommand GetSqlStringCommand(string commandText, int commandTimeout);
        DbCommand GetStoredProcCommand(string commandText);
        DbCommand GetStoredProcCommand(string commandText, int commandTimeout);
        DbCommand GetTableDirectCommand(string commandText);
        DbCommand GetTableDirectCommand(string commandText, int commandTimeout);
        DbTransaction GetTransaction();
        DataTable GetUserTablesDataTable();
        void OpenConnection();
        void ResetCommandTimeOut();
        void ResetDeadlockPriority();
        void RollBackTransaction();
        void SetDeadlockPriority(int priority);
    }
}