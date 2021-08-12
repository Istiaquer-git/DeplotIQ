using System;

namespace DepotIQ.Core
{
    public class UserContext
    {
        private static UserContext _instance;
        private static readonly object _lock = new object();

        public int UserId { get; private set; }
        public string Name { get; private set; }
        public string Username { get; private set; }
        public bool IsAuthenticated { get; private set; }

        public static UserContext Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new UserContext();
                        }
                    }
                }
                return _instance;
            }
        }

        public void SetUser(int userId, string name, string username)
        {
            UserId = userId;
            Name = name;
            Username = username;
            IsAuthenticated = true;
        }

        public void Clear()
        {
            UserId = 0;
            Name = null;
            Username = null;
            IsAuthenticated = false;
        }
    }
}

