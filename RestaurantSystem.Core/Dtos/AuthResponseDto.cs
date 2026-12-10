namespace RestaurantSystem.Core.Dtos;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public string Username { get; set; } = string.Empty;

    // قائمة أسماء الأدوار مثل: Admin، Cashier
    public List<string> Roles { get; set; } = new();
}