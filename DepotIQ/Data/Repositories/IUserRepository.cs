using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DepotIQ.Data.Repositories
{
    public interface IUserRepository
    {
        Task<bool> ValidateUserAsync(string username, string password);
        Task<List<UserDto>> GetUsersAsync(string searchTerm = null);
        Task<int> CreateUserAsync(string name, string username, string email, string password, short status);
        Task<bool> UpdateUserAsync(int id, string name, string username, string email, string password, short status);
        Task<bool> DeleteUserAsync(int id);
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Status { get; set; }
    }
}

