using RestaurantSystem.Core.Dtos;

namespace RestaurantSystem.Core.Interfaces;

public interface IAuthService
{
    // تسجيل مستخدم جديد وإرجاع التوكن
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    // تسجيل الدخول والتحقق من البيانات وإرجاع التوكن
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}