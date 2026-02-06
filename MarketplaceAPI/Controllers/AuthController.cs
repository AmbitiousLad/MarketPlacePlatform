using Microsoft.AspNetCore.Mvc;
using MarketplaceAPI.DTOs;
using MarketplaceAPI.Models;
using MarketplaceAPI.Repositories.Interfaces;
using MarketplaceAPI.Services.Interfaces;
using MarketplaceAPI.Filters;
using MarketplaceAPI.Data;
using BCrypt.Net;

namespace MarketplaceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;
        private readonly ApplicationDbContext _context;

        public AuthController(
            IUserRepository userRepository,
            IJwtService jwtService,
            ILogger<AuthController> logger,
            ApplicationDbContext context)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _logger = logger;
            _context = context;
        }

        /// <summary>
        /// Register a new user (Buyer or Seller)
        /// </summary>
        [HttpPost("register")]
        [ValidateModel]
        public async Task<ActionResult<LoginResponseDto>> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                // Check if email already exists
                if (await _userRepository.EmailExistsAsync(registerDto.Email))
                {
                    return BadRequest(new { success = false, message = "Email already registered" });
                }

                // Determine role based on user type
                var roleId = registerDto.UserType.ToLower() == "seller" ? 2 : 3;

                // Hash password
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

                // Create user
                var user = new User
                {
                    Email = registerDto.Email,
                    PasswordHash = passwordHash,
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    PhoneNumber = registerDto.PhoneNumber,
                    RoleId = roleId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createdUser = await _userRepository.AddAsync(user);

                // Create Buyer or Seller profile
                if (registerDto.UserType.ToLower() == "seller")
                {
                    var seller = new Seller
                    {
                        UserId = createdUser.UserId,
                        BusinessName = $"{registerDto.FirstName} {registerDto.LastName}'s Store",
                        IsVerified = false
                    };
                    _context.Sellers.Add(seller);
                }
                else
                {
                    var buyer = new Buyer
                    {
                        UserId = createdUser.UserId
                    };
                    _context.Buyers.Add(buyer);
                    await _context.SaveChangesAsync();

                    // Create cart for buyer
                    var cart = new Cart
                    {
                        BuyerId = buyer.BuyerId
                    };
                    _context.Carts.Add(cart);
                }

                await _context.SaveChangesAsync();

                // Get updated user with role
                var userWithRole = await _userRepository.GetByIdAsync(createdUser.UserId);
                var token = _jwtService.GenerateToken(userWithRole!);

                _logger.LogInformation("User registered successfully: {Email}", registerDto.Email);

                return Ok(new
                {
                    success = true,
                    message = "Registration successful",
                    data = new LoginResponseDto
                    {
                        Token = token,
                        Email = userWithRole!.Email,
                        FirstName = userWithRole.FirstName,
                        LastName = userWithRole.LastName,
                        Role = userWithRole.Role.RoleName,
                        UserId = userWithRole.UserId
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                return StatusCode(500, new { success = false, message = "An error occurred during registration" });
            }
        }

        /// <summary>
        /// Login with email and password
        /// </summary>
        [HttpPost("login")]
        [ValidateModel]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(loginDto.Email);

                if (user == null)
                {
                    return Unauthorized(new { success = false, message = "Invalid email or password" });
                }

                if (!user.IsActive)
                {
                    return Unauthorized(new { success = false, message = "Account is inactive" });
                }

                // Verify password
                if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                {
                    return Unauthorized(new { success = false, message = "Invalid email or password" });
                }

                var token = _jwtService.GenerateToken(user);

                _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);

                return Ok(new
                {
                    success = true,
                    message = "Login successful",
                    data = new LoginResponseDto
                    {
                        Token = token,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Role = user.Role.RoleName,
                        UserId = user.UserId
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return StatusCode(500, new { success = false, message = "An error occurred during login" });
            }
        }
    }
}