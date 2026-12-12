using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Controllers.FlashCards;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Users
{
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }

        [HttpGet("getUserById")]
        public Task<BaseResponse<ApplicationUser>> getUserById(string id)
        {
            return _usersService.getUserById(id, UserId);
        }
    }
}
