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
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DatabaseConnectionManager _connectionManager;

        public CategoryRepository()
        {
            _connectionManager = DatabaseConnectionManager.Instance;
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync(string searchTerm = null)
        {
            var categories = new List<CategoryDto>();
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    string procedureName = string.IsNullOrWhiteSpace(searchTerm) ? "st_GetCatData" : "st_GetCatDataLike";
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
                                categories.Add(new CategoryDto
                                {
                                    Id = reader.GetInt32("ID"),
                                    Name = reader.GetString("Name"),
                                    Status = reader.GetString("Status")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"GetCategoriesAsync failed with searchTerm: {searchTerm}");
                throw;
            }
            return categories;
        }

        public async Task<int> CreateCategoryAsync(string name, short status)
        {
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("st_insertCat", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar) { Value = name });
                        command.Parameters.Add(new SqlParameter("@Status", SqlDbType.SmallInt) { Value = status });

                        await command.ExecuteNonQueryAsync();
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"CreateCategoryAsync failed for name: {name}");
                throw;
            }
        }

        public async Task<bool> UpdateCategoryAsync(int id, string name, short status)
        {
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("st_updateCat", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = id });
                        command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar) { Value = name });
                        command.Parameters.Add(new SqlParameter("@Status", SqlDbType.SmallInt) { Value = status });

                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"UpdateCategoryAsync failed for id: {id}");
                throw;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            try
            {
                using (var connection = _connectionManager.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("st_DeleteCat", connection))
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
                Logger.LogError(ex, $"DeleteCategoryAsync failed for id: {id}");
                throw;
            }
        }
    }
}

