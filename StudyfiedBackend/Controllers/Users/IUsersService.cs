using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Users
{
    public interface IUsersService
    {
        public Task<BaseResponse<ApplicationUser>> getUserById(string id, string userId);
    }
}
