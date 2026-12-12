using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Dtos;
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

        public async Task<BaseResponse<UserResponse>> getUserById(string id, string userId)
        {
            ApplicationUser user = await _userRepository.GetByIdAsync(id);

            if (user != null && user.Id.ToString() == userId)
            {
                return new BaseResponse<UserResponse>(ResultCodeEnum.Success, new UserResponse { Id = user.Id.ToString(), Name = user.Name, Email = user.Email ?? "" }, $"Succesfully fetched user {user.Id}");
            }
            return new BaseResponse<UserResponse>(ResultCodeEnum.NotFound, null, $"No user with id {id} found");
        }
    }
}
