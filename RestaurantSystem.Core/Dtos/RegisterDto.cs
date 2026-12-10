namespace RestaurantSystem.Core.Dtos;

public class RegisterDto
{
    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // كلمة المرور الأصلية، تُشفّر في الـ Service ولا تُحفظ كما هي
    public string Password { get; set; } = string.Empty;
}
