using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.DataLayer;
using StudyfiedBackend.DataLayer.Repositories.GenericMongoRepository;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Users
{
    public class UsersService : IUsersService
    {
        private readonly IMongoRepository<ApplicationUser> _userRepository;

        public UsersService(IMongoContext context) { 
            _userRepository = context.GetRepository<ApplicationUser>();
        }

        public async Task<BaseResponse<ApplicationUser>> getUserById(string id, string userId)
        {
            ApplicationUser user = await _userRepository.GetByIdAsync(id);

            if (user != null && user.Id.ToString() == userId)
            {
                return new BaseResponse<ApplicationUser>(ResultCodeEnum.Success, user, $"Succesfully fetched user {user.Id}");
            }
            return new BaseResponse<ApplicationUser>(ResultCodeEnum.NotFound, null, $"No user with id {id} found");
        }
    }
}
