using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using DepotIQ.Core;
using DepotIQ.Data.Repositories;

namespace DepotIQ.Data.Repositories.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly DatabaseConnectionManager _connectionManager;

        public UserRepository()
        {
            _connectionManager = DatabaseConnectionManager.Instance;
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("st_GetUserDetails", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@User", SqlDbType.NVarChar) { Value = username });
                        command.Parameters.Add(new SqlParameter("@pass", SqlDbType.NVarChar) { Value = password });

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            return reader.HasRows;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"ValidateUserAsync failed for username: {username}");
                throw;
            }
        }

        public async Task<List<UserDto>> GetUsersAsync(string searchTerm = null)
        {
            var users = new List<UserDto>();
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    string procedureName = string.IsNullOrWhiteSpace(searchTerm) ? "st_GetUsersData" : "GetUserDataLike";
                    using (var command = new SqlCommand(procedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        if (!string.IsNullOrWhiteSpace(searchTerm))
                        {
                            command.Parameters.Add(new SqlParameter("@searchVal", SqlDbType.NVarChar) { Value = searchTerm });
                        }

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                users.Add(new UserDto
                                {
                                    Id = reader.GetInt32("ID"),
                                    Name = reader.GetString("Name"),
                                    Username = reader.GetString("Username"),
                                    Email = reader.GetString("Email"),
                                    Password = reader.GetString("Password"),
                                    Status = reader.GetString("Status")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"GetUsersAsync failed with searchTerm: {searchTerm}");
                throw;
            }
            return users;
        }

        public async Task<int> CreateUserAsync(string name, string username, string email, string password, short status)
        {
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("st_insertUser", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar) { Value = name });
                        command.Parameters.Add(new SqlParameter("@username", SqlDbType.NVarChar) { Value = username });
                        command.Parameters.Add(new SqlParameter("@email", SqlDbType.NVarChar) { Value = email });
                        command.Parameters.Add(new SqlParameter("@pwd", SqlDbType.NVarChar) { Value = password });
                        command.Parameters.Add(new SqlParameter("@sts", SqlDbType.SmallInt) { Value = status });

                        await command.ExecuteNonQueryAsync();
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"CreateUserAsync failed for username: {username}");
                throw;
            }
        }

        public async Task<bool> UpdateUserAsync(int id, string name, string username, string email, string password, short status)
        {
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("st_updateUser", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = id });
                        command.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar) { Value = name });
                        command.Parameters.Add(new SqlParameter("@username", SqlDbType.NVarChar) { Value = username });
                        command.Parameters.Add(new SqlParameter("@email", SqlDbType.NVarChar) { Value = email });
                        command.Parameters.Add(new SqlParameter("@pwd", SqlDbType.NVarChar) { Value = password });
                        command.Parameters.Add(new SqlParameter("@Sts", SqlDbType.SmallInt) { Value = status });

                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"UpdateUserAsync failed for id: {id}");
                throw;
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("st_deleteUser", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = id });
                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"DeleteUserAsync failed for id: {id}");
                throw;
            }
        }
    }
}

