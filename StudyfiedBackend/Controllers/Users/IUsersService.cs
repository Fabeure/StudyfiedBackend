using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Dtos;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Users
{
    public interface IUsersService
    {
        public Task<BaseResponse<UserResponse>> getUserById(string id, string userId);
    }
}
