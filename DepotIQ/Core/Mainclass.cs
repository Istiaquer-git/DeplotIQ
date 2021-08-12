using System.Data.SqlClient;
using System.Windows.Forms;
using DepotIQ.Core;

namespace DepotIQ
{
    public static class Mainclass
    {
        private static SqlConnection _connection;
        private static readonly object _connectionLock = new object();

        public static SqlConnection con
        {
            get
            {
                if (_connection == null)
                {
                    lock (_connectionLock)
                    {
                        if (_connection == null)
                        {
                            var connectionManager = DatabaseConnectionManager.Instance;
                            _connection = connectionManager.GetConnection();
                        }
                    }
                }
                return _connection;
            }
        }

        public static void showMsg(string message, string caption, string type)
        {
            FormHelper.ShowMessage(message, caption, type);
        }

        public static void showWindow(Form openForm, Form parentMDI)
        {
            FormHelper.ShowWindow(openForm, parentMDI);
        }

        public static void showWindow(Form openForm, Form closeForm, Form parentMDI)
        {
            FormHelper.ShowWindow(openForm, closeForm, parentMDI);
        }
    }
}

