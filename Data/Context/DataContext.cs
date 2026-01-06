using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using HelperData.Common;

namespace HelperData.Context
{
    /// <summary>
    /// Clase encargada de la gestion de conexiones a la base de datos y manejo de transacciones
    /// </summary>
    public class DataContext : IDataContext
    {
        #region Attributes

        private DbTransaction _transaction;
        private DbConnection _connection;
        private DbProviderFactory _dataFactory;
        private string _connectionString;
        private string _providerName;
        private bool _isAlertShutDown;
        private bool _activeShutDown;
        private bool _isCountCancel;
        private bool _isDone;
        private DateTime? _incativityTime = null;
        private TimeSpan? _inactiveTime = null;
        private int _timeOutActivity = -100;
        /// <summary>
        /// Constante que establece un default command time out de 120 segundos.
        /// </summary>
        public const int DEF_COMMAND_TIMEOUT = 120;
        private int _commandTimeOut = DEF_COMMAND_TIMEOUT;

        private const int DEF_DEADLOCK_PRIORITY = 0;

        private string _lastCommandText = "";

        #endregion

        #region Properties

        public string ConnectionString
        {
            get { return _connectionString; }
            set { _connectionString = value; }
        }

        public DbProviderFactory DataFactory
        {
            get { return _dataFactory; }
            set { _dataFactory = value; }
        }

        public int CommandTimeOut
        {
            get { return _commandTimeOut; }
            set { _commandTimeOut = value; }
        }

        public bool ActiveShutDown
        {
            get { return _activeShutDown; }
            set { _activeShutDown = value; }
        }
        public bool IsAlertShutDown
        {
            get { return _isAlertShutDown; }
            set { _isAlertShutDown = value; }
        }

        public bool IsCountCancel
        {
            get { return _isCountCancel; }
            set { _isCountCancel = value; }
        }

        public bool IsDone
        {
            get { return _isDone; }
            set { _isDone = value; }
        }

        public DateTime? IncativityTime
        {
            get { return _incativityTime; }
            set { _incativityTime = value; }
        }
        public TimeSpan? InactiveTime
        {
            get { return _inactiveTime; }
            set { _inactiveTime = value; }
        }

        public int TimeOutActivity
        {
            get { return _timeOutActivity; }
            set { _timeOutActivity = value; }
        }

        public string CustomProperty
        {
            get;
            set;
        }

        #endregion

        #region Constructors

        public string GetLastCommandText()
        {
            return _lastCommandText;
        }

        /// <summary>
        /// Constructor de la clase
        /// </summary>
        public DataContext(string user, string pass, string connectionString, string providerName)
        {
            connectionString = connectionString + ";uid=" + user + ";password=" + pass;
            _dataFactory = DbProviderFactories.GetFactory(providerName);
            _providerName = providerName;
            _connectionString = connectionString;

            OpenConnection();
        }

        public DataContext()
        {
        }

        ~DataContext()
        {

            //Si se está destruyendo el DataContext con transacciones iniciadas, hacer rollback
            RollBackTransaction();
        }

        #endregion

        public DbConnection GetConnection()
        {
            return _connection;
        }

        public object GetParameterValue(ref DbCommand command, string parameter)
        {
            try
            {
                return command.Parameters[parameter].Value;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Retorna el commandtimeout de la conexión al valor por defecto (30 seg)
        /// </summary>
        public void ResetCommandTimeOut()
        {
            _commandTimeOut = DEF_COMMAND_TIMEOUT;
        }

        /// <summary>
        /// Allows to specifiy the relative importance that the current session continue processing if it is deadlocked with another session.
        /// </summary>
        /// <param name="priority">Is an integer value range (-10 to 10) to provide 21 levels of deadlock priority. It specifies that the current session will be the deadlock victim if other sessions in the deadlock chain are running at a higher deadlock priority value, but will not be the deadlock victim if the other sessions are running at a deadlock priority value lower than the value of the current session. It also specifies that the current session is eligible to be the deadlock victim if another session is running with a deadlock priority value that is the same as the current session.</param>
        public void SetDeadlockPriority(int priority)
        {
            if (priority > 10 || priority < -10)
                throw new ArgumentOutOfRangeException("priority", priority, "Invalid priority value. The allowed range is -10 to 10.");

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("SET DEADLOCK_PRIORITY {0}", priority);
            ExecuteNonQuery(sb);
        }

        /// <summary>
        /// Reset the deadlock priority value to NORMAL (0) for the current session.
        /// </summary>
        public void ResetDeadlockPriority()
        {
            SetDeadlockPriority(DEF_DEADLOCK_PRIORITY);
        }

        /// <summary>
        /// Devuelve un comando segun el texto del mismo.
        /// </summary>
        /// <param name="commandText">Texto del comando, con lo que se llena la propiedad CommandText</param>
        /// <returns>Comando creado</returns>
        public DbCommand GetSqlStringCommand(string commandText)
        {
            return GetSqlStringCommand(commandText, _commandTimeOut);
        }
        public DbCommand GetSqlStringCommand(string commandText, int commandTimeout)
        {
            DbCommand command = _connection.CreateCommand();
            command.CommandTimeout = commandTimeout;
            command.CommandType = CommandType.Text;
            command.CommandText = commandText;

            return command;
        }

        private DbCommand GetSqlStringCommandWithNoLock(string commandText)
        {
            return GetSqlStringCommandWithNoLock(commandText, _commandTimeOut);
        }

        private DbCommand GetSqlStringCommandWithNoLock(string commandText, int commandTimeout)
        {
            StringBuilder sb = new StringBuilder();
            DbCommand command = _connection.CreateCommand();
            command.CommandTimeout = commandTimeout;
            command.CommandType = CommandType.Text;

            sb.Append(" SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED ");
            sb.Append(commandText);
            sb.Append(" SET TRANSACTION ISOLATION LEVEL READ COMMITTED ");

            command.CommandText = sb.ToString();

            return command;
        }

        public DbCommand GetTableDirectCommand(string commandText)
        {
            return GetTableDirectCommand(commandText, _commandTimeOut);
        }

        public DbCommand GetTableDirectCommand(string commandText, int commandTimeout)
        {
            DbCommand command = _connection.CreateCommand();
            command.CommandTimeout = commandTimeout;
            command.CommandType = CommandType.TableDirect;
            command.CommandText = commandText;

            return command;
        }

        public DbCommand GetSqlStringCommand(StringBuilder commandText)
        {
            return GetSqlStringCommand(commandText.ToString());
        }
        public DbCommand GetSqlStringCommand(StringBuilder commandText, int commandTimeout)
        {
            return GetSqlStringCommand(commandText.ToString(), commandTimeout);
        }

        /// <summary>
        /// Devuelve un comando segun el texto del mismo.
        /// </summary>
        /// <param name="commandText">Texto del comando, con lo que se llena la propiedad CommandText</param>
        /// <returns>Comando creado</returns>
        public DbCommand GetStoredProcCommand(string commandText)
        {
            return GetStoredProcCommand(commandText, _commandTimeOut);
        }
        public DbCommand GetStoredProcCommand(string commandText, int commandTimeout)
        {
            DbCommand command = _connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandTimeout = commandTimeout;
            command.CommandText = commandText;

            return command;
        }

        /// <summary>
        /// Ejecuta una sentencia SQL y devuelve un DataTable
        /// </summary>
        /// <param name="commandText">Sentencia SQL a ejecutar</param>
        /// <returns>DataTable llenado</returns>
        public DataTable ExecuteDataTable(string commandText)
        {
            DataTable table = new DataTable();
            if (!(_connection == null || _connection.State == ConnectionState.Closed))
            {
                _lastCommandText = commandText;

                DbCommand command = GetSqlStringCommand(commandText);
                command.Connection = _connection;

                if (_transaction != null)
                    command.Transaction = _transaction;

                DbDataAdapter da = _dataFactory.CreateDataAdapter();
                da.SelectCommand = command;
                da.Fill(table);

            }

            return table;
        }

        public DataTable ExecuteDataTableWithNoLock(string commandText)
        {
            try
            {
                DataTable table = new DataTable();
                if (!(_connection == null || _connection.State == ConnectionState.Closed))
                {
                    _lastCommandText = commandText;

                    DbCommand command = GetSqlStringCommandWithNoLock(commandText);
                    command.Connection = _connection;

                    if (_transaction != null)
                        command.Transaction = _transaction;

                    DbDataAdapter da = _dataFactory.CreateDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(table);
                }

                return table;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                SetTransactionIsolationLevelCommitted();
            }

        }

        public DataTable ExecuteDataTable(string commandText, string tableName)
        {
            _lastCommandText = commandText;
            DbCommand command = GetSqlStringCommand(commandText);
            return ExecuteDataSet(command, tableName).Tables[0];
        }

        /// <summary>
        /// Ejecuta una sentencia SQL y devuelve un DataTable
        /// </summary>
        /// <param name="commandText">Sentencia SQL a ejecutar o nombre del procedimiento almacenado</param>
        /// <param name="cmdType"></param>
        /// <returns>DataTable llenado</returns>
        public DataTable ExecuteDataTable(string commandText, CommandType cmdType)
        {
            DbCommand command = GetDbCommand(commandText, cmdType);

            _lastCommandText = command.CommandText;

            return ExecuteDataSet(command).Tables[0];
        }

        public DataTable ExecuteDataTable(string commandText, CommandType cmdType, string tableName)
        {
            DbCommand command = GetDbCommand(commandText, cmdType);

            _lastCommandText = command.CommandText;

            return ExecuteDataSet(command, tableName).Tables[0];
        }

        private DbCommand GetDbCommand(string commandText, CommandType cmdType)
        {
            DbCommand command = null;
            switch (cmdType)
            {
                case CommandType.StoredProcedure:
                    command = GetStoredProcCommand(commandText);
                    break;
                case CommandType.TableDirect:
                    command = GetTableDirectCommand(commandText);
                    break;
                default:
                    command = GetSqlStringCommand(commandText);
                    break;
            }
            return command;
        }

        /// <summary>
        /// Ejecuta una sentencia SQL y devuelve un DataSet
        /// </summary>
        /// <param name="command"></param>
        /// <returns>DataSet llenado</returns>
        public DataSet ExecuteDataSet(DbCommand command)
        {
            return ExecuteDataSet(command, string.Empty);
        }
        public DataSet ExecuteDataSet(DbCommand command, string tableName)
        {
            DataSet ds = new DataSet();
            if (!(_connection == null || _connection.State == ConnectionState.Closed))
            {
                command.Connection = _connection;

                _lastCommandText = GetLastCommandText(command);

                if (_transaction != null)
                    command.Transaction = _transaction;
                DbDataAdapter da = _dataFactory.CreateDataAdapter();
                da.SelectCommand = command;


                if (string.IsNullOrEmpty(tableName))
                    da.Fill(ds);
                else
                    da.Fill(ds, tableName);
            }

            return ds;
        }

        public void FillDataTable(DataTable table, DbCommand command)
        {
            if (!(_connection == null || _connection.State == ConnectionState.Closed))
            {
                command.Connection = _connection;
                _lastCommandText = GetLastCommandText(command);

                if (_transaction != null)
                    command.Transaction = _transaction;
                DbDataAdapter da = _dataFactory.CreateDataAdapter();
                da.SelectCommand = command;
                da.Fill(table);
            }

        }

        /// <summary>
        /// Ejecuta una sentencia SQL y devuelve un DataTable
        /// </summary>
        /// <param name="command">Comando ya creado, el cual sera ejecutado para la creacion del DataTable</param>
        /// <returns>DataTable llenado</returns>
        public DataTable ExecuteDataTable(DbCommand command)
        {
            _lastCommandText = GetLastCommandText(command);
            return ExecuteDataSet(command).Tables[0];
        }
        public DataTable ExecuteDataTableWithNoLock(DbCommand command)
        {
            try
            {
                command = GetDbCommandWithNoLock(command);
                _lastCommandText = GetLastCommandText(command);
                return ExecuteDataSet(command).Tables[0];
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                SetTransactionIsolationLevelCommitted();
            }

        }

        public void SetTransactionIsolationLevelCommitted()
        {
            DbCommand command = _connection.CreateCommand();
            command.CommandType = CommandType.Text;
            command.CommandText = " SET TRANSACTION ISOLATION LEVEL READ COMMITTED ";
            command.ExecuteNonQuery();
        }
        public void SetTransactionIsolationLevelUncommitted()
        {
            DbCommand command = _connection.CreateCommand();
            command.CommandType = CommandType.Text;
            command.CommandText = " SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED ";
            command.ExecuteNonQuery();
        }

        private DbCommand GetDbCommandWithNoLock(DbCommand command)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append(" SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED ");
            commandText.Append(command.CommandText.ToString());
            commandText.Append(" SET TRANSACTION ISOLATION LEVEL READ COMMITTED ");
            command.CommandText = commandText.ToString();
            return command;
        }
        public DataTable ExecuteDataTable(DbCommand command, string tableName)
        {
            _lastCommandText = GetLastCommandText(command);
            return ExecuteDataSet(command, tableName).Tables[0];
        }

        public void CloseDataReader(IDataReader dr)
        {
            if (dr != null)
                if (!dr.IsClosed)
                    dr.Close();
        }

        /// <summary>
        /// Devuelve un SQL DataReader a partir de un comando
        /// </summary>
        /// <param name="command">Comando ya creado, el cual sera ejecutado para la creacion del SQL DataReader</param>
        /// <returns>SQL DataReader llenado</returns>
        public IDataReader ExecuteReader(DbCommand command)
        {
            DbDataReader dr = null;
            if (!(_connection == null || _connection.State == ConnectionState.Closed))
            {
                command.Connection = _connection;

                _lastCommandText = GetLastCommandText(command);

                if (_transaction != null)
                    command.Transaction = _transaction;
                dr = command.ExecuteReader();
            }

            return dr;
        }

        /// <summary>
        /// Devuelve un SQL DataReader a partir de un comando
        /// </summary>
        /// <param name="commandText">Texto sql a ser ejecutado o nombre del procedimiento almacenado</param>
        /// <param name="cmdType"></param>
        /// <returns>SQL DataReader llenado</returns>
        public IDataReader ExecuteReader(string commandText, CommandType cmdType)
        {
            DbCommand command = GetDbCommand(commandText, cmdType);

            _lastCommandText = command.CommandText;

            return ExecuteReader(command);
        }

        /// <summary>
        /// Devuelve un SQL DataReader a partir de un comando
        /// </summary>
        /// <param name="commandText">Texto sql a ser ejecutado</param>
        /// <returns>SQL DataReader llenado</returns>
        public IDataReader ExecuteReader(string commandText)
        {
            DbCommand command = GetSqlStringCommand(commandText);

            _lastCommandText = command.CommandText;

            return ExecuteReader(command);
        }

        /// <summary>
        /// Devuelve Verdadero si la ejecución de commandText arroja al menos un registro como resultado
        /// Devuelve Falso si la ejecución de commandText no arroja ningún registro como resultado
        /// </summary>
        /// <param name="commandText">comando SQL que será ejecutado para obtener algún resultado</param>
        /// <returns>bool True or False</returns>
        public bool Exists(string commandText)
        {
            DbCommand command = GetSqlStringCommand(commandText);

            _lastCommandText = command.CommandText;

            return Exists(command);
        }

        public bool Exists(DbCommand command)
        {
            _lastCommandText = GetLastCommandText(command);

            IDataReader dr = null;
            try
            {
                dr = ExecuteReader(command);
                bool exists;
                if (dr.Read())
                {
                    exists = true;
                }
                else
                {
                    exists = false;
                }

                dr.Close();

                return exists;

            }
            catch
            {
                if (dr != null && !dr.IsClosed)
                    dr.Close();

                throw;
            }
        }

        public bool ExistsTable(string tableName)
        {

            StringBuilder commandText = new StringBuilder();
            if (tableName.Contains("#"))
            {
                //Es una tabla temporal
                commandText.AppendFormat("select * from [tempdb].dbo.sysobjects where id = object_id(N'[tempdb].{0}')", tableName);
            }
            else
            {
                commandText.AppendFormat("select * from sysobjects where id = object_id(N'{0}') and OBJECTPROPERTY(id, N'IsUserTable') = 1", tableName);
            }

            DbCommand command = GetSqlStringCommand(commandText);
            return Exists(command);
        }


        /// <summary>
        /// Ejecuta un comando de manera escalar, es decir, devuelve solo la primer celda de una tabla
        /// </summary>
        /// <param name="command">Comando ya creado, el cual sera ejecutado para la devolucion del escalar</param>
        /// <returns></returns>
        public object ExecuteScalar(DbCommand command)
        {
            if (!(_connection == null || _connection.State == ConnectionState.Closed))
            {

                command.Connection = _connection;

                _lastCommandText = GetLastCommandText(command);

                if (_transaction != null)
                    command.Transaction = _transaction;

                return command.ExecuteScalar();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Ejecuta un comando de manera escalar, es decir, devuelve solo la primer celda de una tabla
        /// </summary>
        /// <param name="commandText">Sentencia SQL a ejecutar</param>
        /// <param name="cmdType"></param>
        /// <returns></returns>
        public object ExecuteScalar(string commandText, CommandType cmdType)
        {
            DbCommand command = null;
            if (cmdType == CommandType.Text)
            {
                command = GetSqlStringCommand(commandText);
            }
            else if (cmdType == CommandType.StoredProcedure)
            {
                command = GetStoredProcCommand(commandText);
            }

            _lastCommandText = command.CommandText;

            return ExecuteScalar(command);
        }

        /// <summary>
        /// Ejecuta un comando de manera escalar, es decir, devuelve solo la primer celda de una tabla
        /// </summary>
        /// <param name="commandText">Sentencia SQL a ejecutar</param>
        /// <returns></returns>
        public object ExecuteScalar(string commandText)
        {
            DbCommand command = GetSqlStringCommand(commandText);

            _lastCommandText = command.CommandText;

            return ExecuteScalar(command);
        }

        public object ExecuteScalarWithNoLock(string commandText)
        {
            try
            {
                DbCommand command = GetSqlStringCommandWithNoLock(commandText);

                _lastCommandText = command.CommandText;

                return ExecuteScalar(command);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                SetTransactionIsolationLevelCommitted();
            }
        }

        /// <summary>
        /// Ejecuta un comando que no necesita devolver ningun registro, por ejemplo, INSERT, DELETE y UPDATE
        /// </summary>
        /// <param name="command">Comando ya creado, el cual sera ejecutado</param>
        public int ExecuteNonQuery(DbCommand command)
        {
            int ret = 0;
            if (!(_connection == null || _connection.State == ConnectionState.Closed))
            {
                command.Connection = _connection;

                _lastCommandText = GetLastCommandText(command);

                if (_transaction != null)
                    command.Transaction = _transaction;
                ret = command.ExecuteNonQuery();
            }

            return ret;
        }
        public int ExecuteNonQuery(StringBuilder commandText)
        {
            DbCommand command = this.GetSqlStringCommand(commandText.ToString());

            return this.ExecuteNonQuery(command);
        }

        public void BeginTransaction(int? commandTimeOut)
        {
            if (commandTimeOut.HasValue)
                _commandTimeOut = commandTimeOut.Value;

            BeginTransaction();
        }
        public void BeginTransaction()
        {
            OpenConnection();

            if (_transaction == null)
                _transaction = _connection.BeginTransaction();

        }

        public void OpenConnection()
        {
            if (_connection == null)
            {
                _connection = _dataFactory.CreateConnection();
                _connection.ConnectionString = _connectionString;
            }
            try
            {
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
            }
            catch (Exception ex)
            {
                _connection.Dispose();
                _connection = null;

                throw new Exception(ex.Message);
            }
        }


        public void CloseConection(bool killConnection = false, string programName = null)
        {
            if (_connection != null && _connection.State == ConnectionState.Open)
            {
                try
                {
                    _connection.Close();
                }
                finally
                {
                    _connection.Dispose();
                    _connection = null;
                }
            }
        }

        public DbTransaction GetTransaction()
        {
            return _transaction;
        }

        public void CommitTransaction()
        {
            _commandTimeOut = DataContext.DEF_COMMAND_TIMEOUT;
            if (_transaction != null)
                _transaction.Commit();

            _transaction = null;

        }


        public void RollBackTransaction()
        {
            _commandTimeOut = DataContext.DEF_COMMAND_TIMEOUT;

            try
            {
                if (_transaction != null)
                    _transaction.Rollback();
            }
            finally
            {

                if (_transaction != null)
                {
                    _transaction.Dispose();
                    _transaction = null;
                }
            }
        }

        /// <summary>
        /// Retorna el ultimo ID generado. ATENCION! Esta funcion devuelve el ultimo Id generado por la instruccion,
        /// si existe algun trigger de negocio que inserta datos en otra tabla, devolverá el ID generado por el trigger.
        /// </summary>
        /// <returns></returns>
        public int GetLastId()
        {
            IDataReader dr = null;

            try
            {
                int id = 0;
                dr = ExecuteReader("SELECT @@IDENTITY AS [SCOPE_IDENTITY]", CommandType.Text);
                while (dr.Read())
                {
                    id = (int)Convert.ToInt64(dr[0]);
                }
                dr.Close();
                return id;

            }
            catch
            {
                if (dr != null && !dr.IsClosed)
                    dr.Close();
                throw;
            }
        }

        /// <summary>
        /// Get a Semicolon separated fields names that are part of a PK of the table
        /// described by tableName
        /// </summary>
        /// <param name="tableName">The name of the Table that return the PK fields names</param>
        /// <returns></returns>
        public string[] GetPKFieldsNames(string tableName)
        {
            string pkFieldsNames = "";
            StringBuilder commandText = new StringBuilder();
            commandText.Append("select cct.COLUMN_NAME ");
            commandText.Append("from INFORMATION_SCHEMA.TABLE_CONSTRAINTS ct ");
            commandText.Append("inner join INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE cct on ct.CONSTRAINT_NAME = cct.CONSTRAINT_NAME ");
            commandText.AppendFormat("where ct.TABLE_NAME='{0}' and ct.CONSTRAINT_TYPE='PRIMARY KEY' ", tableName);

            DataTable table = ExecuteDataTable(commandText.ToString());
            pkFieldsNames = DataHelper.GetDataTableToString(table, "COLUMN_NAME", ";");
            return pkFieldsNames.Split(';');
        }

        public DataTable GetFieldDependencies(string tableName, string fieldName, bool fullSearch)
        {
            StringBuilder commandText = new StringBuilder();

            commandText.Append("Select (sysusers.name + '.' + tablasF.name) as tabla, Camposf.name as campo ");
            commandText.Append(" from syscolumns");
            commandText.Append(" inner join sysreferences on syscolumns.colid=sysreferences.rkey1 and syscolumns.id=sysreferences.rkeyid");
            commandText.Append(" inner join sysobjects on syscolumns.id=sysobjects.id");
            commandText.Append(" inner join sysobjects tablasF on sysreferences.fkeyid=TablasF.id");
            commandText.Append(" inner join syscolumns CamposF on sysreferences.fkey1=CamposF.colid and sysreferences.fkeyid=CamposF.id");
            commandText.Append(" inner join sysusers on tablasF.uid=sysusers.uid");
            commandText.AppendFormat(" where syscolumns.name='{0}'", fieldName);

            if (fullSearch)
            {
                commandText.Append(" union");
                commandText.Append(" Select (sysusers.name + '.' + sysobjects.name) as Tabla, syscolumns.name as campo ");
                commandText.Append(" from sysobjects");
                commandText.Append(" inner join syscolumns on sysobjects.id=syscolumns.id");
                commandText.Append(" inner join sysusers on sysobjects.uid=sysusers.uid");
                commandText.AppendFormat(" where syscolumns.name like N'%{0}%' and not sysobjects.name='{1}'", fieldName, tableName);
                commandText.Append(" and sysobjects.xtype='U'");
            }
            commandText.Append(" order by tabla");

            return this.ExecuteDataTable(commandText.ToString());

        }
        public DateTime GetDate()
        {
            StringBuilder commandText = new StringBuilder();

            commandText.Append("select GetDate()");
            DbCommand command = GetSqlStringCommand(commandText.ToString());
            return Convert.ToDateTime(ExecuteScalar(command));
        }

        public DataTable GetUserTablesDataTable()
        {
            StringBuilder commandText = new StringBuilder();

            commandText.Append("SELECT name ");
            commandText.Append("FROM sys.objects ");
            commandText.Append("WHERE (type = 'U') ");
            commandText.Append("ORDER BY name");

            DbCommand command = GetSqlStringCommand(commandText.ToString());

            return ExecuteDataTable(command);
        }

        public DataTable GetDBProcesses(string loginName)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append(" Select spid ");
            commandText.Append(" from master.dbo.sysprocesses sysp ");
            commandText.AppendFormat(" where loginame = '{0}' ", loginName);

            DbCommand command = this.GetSqlStringCommand(commandText);
            return this.ExecuteDataTable(command);

        }

        public DataTable GetDBProcesses(string loginName, string programName)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append(" Select spid ");
            commandText.Append(" from master.dbo.sysprocesses sysp ");
            commandText.AppendFormat(" where loginame = '{0}' ", loginName);

            if (!string.IsNullOrEmpty(programName))
                commandText.AppendFormat(" AND program_name = '{0}' ", programName);
            DbCommand command = this.GetSqlStringCommand(commandText);
            return this.ExecuteDataTable(command);

        }

        public DataTable GetDBProcesses(string loginName, string hostname, string dataBase)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append("Select sysp.spid,sysp.hostname as PC ,sysp.loginame as [User],sysdb.name as BD ");
            commandText.Append(" from  master.dbo.sysprocesses sysp ");
            commandText.Append(" inner join master.dbo.sysdatabases sysdb on sysdb.dbid=sysp.dbid ");
            commandText.AppendFormat(" where upper(sysdb.name)=upper('{0}') ", dataBase);
            commandText.AppendFormat(" and upper(sysp.hostname)=upper('{0}') ", hostname);
            commandText.AppendFormat(" and upper(sysp.loginame)=upper('{0}') ", loginName);
            commandText.Append(" order by 2,3,1 ");

            DbCommand command = this.GetSqlStringCommand(commandText);
            return this.ExecuteDataTable(command);

        }


        public void CreateTableFromDataTable(DataTable dt)
        {
            //Create the Destination Table based upon the structure of the DataTable
            string sql = string.Empty;
            string retValue = string.Empty;
            StringBuilder sbu;

            if (string.IsNullOrEmpty(dt.TableName)) throw new Exception("The DataTable has no name");

            if (typeof(SqlConnection).IsAssignableFrom(_connection.GetType()))
            {
                sbu = new StringBuilder(string.Format("IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].{0}') AND type in (N'U')) DROP TABLE [dbo].{0} ", dt.TableName));
                sbu.Append("Create Table " + dt.TableName + " (");

                string dataType = string.Empty;

                foreach (DataColumn column in dt.Columns)
                {
                    switch (column.DataType.Name)
                    {
                        case "String":
                            dataType = " nvarchar(MAX) ";
                            break;
                        case "DateTime":
                            dataType = " nvarchar(MAX) ";
                            break;
                        case "Boolean":
                            dataType = " nvarchar(MAX) ";
                            break;
                        case "Int32":
                            dataType = " int ";
                            break;
                        case "Byte[]":
                            dataType = " varbinary(8000) ";
                            break;
                        default:
                            dataType = " nvarchar(MAX) ";
                            break;
                    }
                    string columnName = column.ColumnName.ToString();
                    columnName = columnName.ToUpper();
                    columnName = column.ColumnName.ToString().Replace(" ", "_").Replace("-", "_").Replace("#", "_");
                    sbu.Append("[" + columnName + "]" + dataType + " null, ");
                }

                sbu.Remove(sbu.Length - 2, 2);
                sbu.Append(")");
                sql = sbu.ToString();
                sql = sql.Replace("/", "_").Replace("\\", "_");

                BeginTransaction();
                ExecuteNonQuery(GetSqlStringCommand(sql));
                CommitTransaction();
                BulkCopy(dt);
            }
            else
            {
                throw new NotImplementedException(string.Format("The method 'CreateTableFromDataTable' is not implemented for the provider {0}.", _providerName));
            }
        }

        public void BulkCopy(DataTable dt)
        {
            if (string.IsNullOrEmpty(dt.TableName))
                throw new Exception("The DataTable has no name");

            if (_transaction != null)
                throw new Exception("BulkCopy requires a Data Context without transactions started.");

            if (dt.Rows.Count > 0)
            {
                if (typeof(SqlConnection).IsAssignableFrom(_connection.GetType()))
                {
                    using (SqlBulkCopy sqlcpy = new SqlBulkCopy((SqlConnection)_connection, SqlBulkCopyOptions.Default, (SqlTransaction)_transaction))
                    {
                        sqlcpy.DestinationTableName = dt.TableName;  //copy the datatable to the sql table
                        sqlcpy.WriteToServer(dt);
                    }
                }
                else
                {
                    throw new NotImplementedException(string.Format("The method 'BulkCopy' is not implemented for the provider {0}.", _providerName));
                }
            }
        }

        private string GetLastCommandText(DbCommand command)
        {
            string lastCommand = command.CommandText;
            StringBuilder commandParameters = new StringBuilder();

            if (command.Parameters != null && command.Parameters.Count > 0)
            {
                foreach (DbParameter param in command.Parameters)
                {
                    if (commandParameters.Length > 0)
                        commandParameters.Append(", ");

                    commandParameters.AppendFormat("{0}={1}", param.ParameterName, param.Value);
                }

                lastCommand += " --(" + commandParameters.ToString() + ")";
            }

            return lastCommand;
        }

        public string GetCurrentUserFromDataBase()
        {
            IDataReader dr = null;

            try
            {
                string currentUser = string.Empty;
                dr = ExecuteReader("Select CURRENT_USER AS [Current_User]", CommandType.Text);
                while (dr.Read())
                {
                    currentUser = dr[0].ToString();
                }
                dr.Close();
                return currentUser;

            }
            catch
            {
                if (dr != null && !dr.IsClosed)
                    dr.Close();
                throw;
            }
        }
    }
}