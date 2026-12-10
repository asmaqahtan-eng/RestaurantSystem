using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _passwordHasher;

    public AuthService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // 1) التحقق من عدم تكرار اسم المستخدم والبريد
        if (await _userRepository.UsernameExistsAsync(dto.Username))
            throw new InvalidOperationException("Username already exists.");

        if (await _userRepository.EmailExistsAsync(dto.Email))
            throw new InvalidOperationException("Email already exists.");

        // 2) جلب دور Employee الافتراضي
        var employeeRole = await _userRepository.GetRoleByNameAsync("Employee")
            ?? throw new InvalidOperationException("Default role 'Employee' was not found.");

        // 3) إنشاء المستخدم مع تشفير كلمة المرور
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            CreatedAt = DateTime.Now
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        // 4) ربط المستخدم بدور Employee
        user.UserRoles.Add(new UserRole
        {
            User = user,
            Role = employeeRole
        });

        // 5) الحفظ
        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();
        // إرجاع التوكن بعد نجاح التسجيل
        return GenerateToken(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        // 1) البحث عن المستخدم مع أدواره
        var user = await _userRepository.GetByUsernameAsync(dto.Username);

        // رسالة عامة لا تكشف هل الخطأ في الاسم أو كلمة المرور
        if (user is null)
            throw new InvalidOperationException("Invalid username or password.");

        // 2) مقارنة كلمة المرور الأصلية بالنسخة المشفّرة
        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

        if (verifyResult == PasswordVerificationResult.Failed)
            throw new InvalidOperationException("Invalid username or password.");

        // 3) توليد التوكن
        return GenerateToken(user);
    }

    // توليد توكن JWT للمستخدم مع أدواره
    private AuthResponseDto GenerateToken(User user)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = jwtSection["Key"]!;
        var expiresInMinutes = int.Parse(jwtSection["ExpiresInMinutes"]!);

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();

        // المعلومات التي تُضمَّن داخل التوكن
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new(JwtRegisteredClaimNames.Email, user.Email)
        };

        // كل دور يُضاف كـ Claim مستقل، وهذا ما سيقرأه نظام الصلاحيات لاحقاً
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(expiresInMinutes);

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            Username = user.Username,
            Roles = roles
        };
    }
}
