using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Dtos;

namespace StudyfiedBackend.Controllers.Users
{
    public interface IUsersService
    {
        public Task<BaseResponse<UserResponse>> getUserById(string id, string userId);
    }
}
