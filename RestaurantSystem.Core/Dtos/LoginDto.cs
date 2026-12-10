namespace RestaurantSystem.Core.Dtos;

public class LoginDto
{
    public string Username { get; set; } = string.Empty;

    // كلمة المرور الأصلية، تُقارن بالنسخة المشفّرة في الـ Service
    public string Password { get; set; } = string.Empty;
}