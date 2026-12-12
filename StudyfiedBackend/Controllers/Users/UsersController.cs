using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Dtos;
using StudyfiedBackend.Controllers.FlashCards;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Users
{
    [Authorize]
    [Route("api/v1/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }

        [HttpGet("{id}")]
        public Task<BaseResponse<UserResponse>> getUserById(string id)
        {
            return _usersService.getUserById(id, UserId);
        }
    }
}
