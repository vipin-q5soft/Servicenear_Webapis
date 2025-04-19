using Business.Shared.Security;
using Business.Shared.Serialization;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Agreement.Kdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Configuration.Internal;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Servicenear.Data.Infrastructure
{
    public abstract class ConnectionBase /*: IDbConnection*/
    {
        readonly string injectedConnectionString;
        public ConnectionBase(string connectionString)
        {
            this.injectedConnectionString = connectionString;
        }

        //protected ConnectionBase(IDbConnection connection)
        //{
        //    Connection = connection;
        //}

        protected ConnectionBase(IConfiguration config)
        {
            this.injectedConnectionString = config.GetConnectionString("AppConnection");
        }

        private IDbConnection Connection { get; set; }

        // Verbose but necessary implementation of IDbConnection:
        //#region "IDbConnection implementation"

        //public string ConnectionString
        //{
        //    get
        //    {
        //        return Connection.ConnectionString;
        //    }

        //    set
        //    {
        //        Connection.ConnectionString = value;
        //    }
        //}

        //public int ConnectionTimeout
        //{
        //    get
        //    {
        //        return Connection.ConnectionTimeout;
        //    }
        //}

        //public string Database
        //{
        //    get
        //    {
        //        return Connection.Database;
        //    }
        //}

        //public ConnectionState State
        //{
        //    get
        //    {
        //        return Connection.State;
        //    }
        //}

        //public IDbTransaction BeginTransaction()
        //{
        //    return Connection.BeginTransaction();
        //}

        //public IDbTransaction BeginTransaction(IsolationLevel isolationLevel)
        //{
        //    return Connection.BeginTransaction(isolationLevel);
        //}

        //public void ChangeDatabase(string databaseName)
        //{
        //    Connection.ChangeDatabase(databaseName);
        //}

        //public void Close()
        //{
        //    Connection.Close();
        //}

        //public IDbCommand CreateCommand()
        //{
        //    return Connection.CreateCommand();
        //}

        //public void Dispose()
        //{
        //    Connection.Dispose();
        //}

        //public void Open()
        //{
        //    Connection.Open();
        //}

        //#endregion

        protected IDbConnection GetSqlConnection(string connectionString)
        {
            if (String.IsNullOrEmpty(connectionString))
                throw new ArgumentNullException("conneciton string is null or empty");

            return new SqlConnection(connectionString);

        }
        protected IDbConnection GetMySqlConnection(string connectionString)
        {
            if (String.IsNullOrEmpty(connectionString))
                throw new ArgumentNullException("conneciton string is null or empty");

            return new MySqlConnection(connectionString);

        }

        //protected void CreateConnection()
        //{
        //    //var connStr = _configuration.GetConnectionString("AppConnection");

        //}
        /// <summary>
        /// Returns SQL Connection
        /// </summary>
        /// <returns></returns>
        protected IDbConnection GetConnection()
        {
            if (Connection == null)
            {
                return GetSqlConnection(this.injectedConnectionString);
            }
            else if (Connection.State == ConnectionState.Closed)
            {
                return GetSqlConnection(Connection.ConnectionString);
            }
            else
            {
                if (Connection == null)
                    throw new ArgumentNullException("conneciton unable to inject");

                return Connection;

            }
        }

        /// <summary>
        /// Returns MySQL Connection
        /// </summary>
        /// <returns></returns>
        protected IDbConnection MySqlGetConnection()
        {
            if (Connection == null)
            {
                return GetMySqlConnection(this.injectedConnectionString);
            }
            else if (Connection.State == ConnectionState.Closed)
            {
                return GetMySqlConnection(Connection.ConnectionString);
            }
            else
            {
                if (Connection == null)
                    throw new ArgumentNullException("conneciton unable to inject");

                return Connection;

            }
        }

    }
}
