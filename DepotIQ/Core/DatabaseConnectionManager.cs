using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace DepotIQ.Core
{
    public sealed class DatabaseConnectionManager : IDisposable
    {
        private static DatabaseConnectionManager _instance;
        private static readonly object _lock = new object();
        private string _connectionString;
        private bool _disposed = false;

        private DatabaseConnectionManager()
        {
            _connectionString = LoadConnectionString();
        }

        public static DatabaseConnectionManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DatabaseConnectionManager();
                        }
                    }
                }
                return _instance;
            }
        }

        public SqlConnection GetConnection()
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("Connection string is not configured.");
            }
            return new SqlConnection(_connectionString);
        }

        public void RefreshConnectionString()
        {
            _connectionString = LoadConnectionString();
        }

        private string LoadConnectionString()
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "connect");
                if (File.Exists(path))
                {
                    return File.ReadAllText(path);
                }

                var connStr = ConfigurationManager.ConnectionStrings["DepotIQ.Properties.Settings.imsDbConnectionString"];
                return connStr?.ConnectionString;
            }
            catch
            {
                return null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _instance = null;
                _disposed = true;
            }
        }
    }
}

