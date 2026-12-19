using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using StudyfiedBackend.DataLayer;
using StudyfiedBackend.DataLayer.Repositories.GenericMongoRepository;
using StudyfiedBackend.Dtos;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Authentication
{
    [ApiController]
    [Route("api/v1/authenticate")]
    public class AuthenticationController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly IMongoRepository<RefreshToken> _refreshTokens;

        private static readonly TimeSpan AccessTokenLifetime = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

        public AuthenticationController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration configuration, IMongoContext mongoContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _refreshTokens = mongoContext.GetRepository<RefreshToken>();
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await RegisterAsync(request);

            return result.Success ? Ok(result) : BadRequest(result.Message);

        }

        private async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var userExists = await _userManager.FindByEmailAsync(request.Email);
                if (userExists != null) return new RegisterResponse { Message = "User already exists", Success = false };

                // no user exists, we can proceed with user creation

                userExists = new ApplicationUser
                {
                    Name = request.FullName,
                    Email = request.Email,
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    UserName = request.Email,

                };
                var createUserResult = await _userManager.CreateAsync(userExists, request.Password);
                if (!createUserResult.Succeeded) return new RegisterResponse { Message = $"Create user failed {createUserResult?.Errors?.First()?.Description}", Success = false };
                // user created

                return new RegisterResponse
                {
                    Success = true,
                    Message = "User registered successfully"
                };

            }
            catch (Exception ex)
            {
                return new RegisterResponse { Message = ex.Message, Success = false };
            }
        }

        [HttpPost]
        [Route("login")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(LoginResponse))]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await LoginAsync(request);

            return result.Success ? Ok(result) : BadRequest(result.Message);
        }


        private async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(request.Email);
                if (user is null || user.Email is null || user.UserName is null)
                {
                    return new LoginResponse { Message = "Invalid email/password", Success = false };
                }

                var passwordCheck = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
                if (!passwordCheck.Succeeded)
                {
                    return new LoginResponse { Message = "Invalid email/password", Success = false };
                }

                return await IssueTokensAsync(user, "Login Successful");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new LoginResponse { Success = false, Message = ex.Message };
            }
        }

        // Single use: a refresh revokes the token and returns a new pair, same shape as login.
        [HttpPost]
        [Route("refresh")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(LoginResponse))]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var hash = HashRefreshToken(request.RefreshToken);
            var now = DateTime.UtcNow;
            var token = await _refreshTokens.FindOneAndUpdateAsync(
                Builders<RefreshToken>.Filter.Where(t => t.TokenHash == hash && !t.Revoked && t.ExpiresAt > now),
                Builders<RefreshToken>.Update.Set(t => t.Revoked, true));

            var user = token is null ? null : await _userManager.FindByIdAsync(token.UserId);
            if (user?.Email is null || user.UserName is null) return Unauthorized();

            return Ok(await IssueTokensAsync(user, "Token refreshed"));
        }

        // Same response whether or not the token exists, so it reveals nothing.
        [HttpPost]
        [Route("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
        {
            var hash = HashRefreshToken(request.RefreshToken);
            await _refreshTokens.FindOneAndUpdateAsync(
                Builders<RefreshToken>.Filter.Eq(t => t.TokenHash, hash),
                Builders<RefreshToken>.Update.Set(t => t.Revoked, true));
            return NoContent();
        }

        private async Task<LoginResponse> IssueTokensAsync(ApplicationUser user, string message)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration[ConfigKeys.JwtKey]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.Add(AccessTokenLifetime),
                signingCredentials: creds
                );

            var refreshToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            await _refreshTokens.CreateAsync(new RefreshToken
            {
                TokenHash = HashRefreshToken(refreshToken),
                UserId = user.Id.ToString(),
                ExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime),
            });

            return new LoginResponse
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                RefreshToken = refreshToken,
                Message = message,
                Email = user.Email!,
                Success = true,
                UserId = user.Id.ToString(),
                Name = user.Name,
            };
        }

        private static string HashRefreshToken(string refreshToken) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
    }
}
