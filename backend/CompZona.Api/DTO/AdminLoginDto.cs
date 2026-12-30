namespace CompZona.Api.DTO;

public sealed class AdminLoginDto
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public sealed class AdminLoginResponseDto
{
    public string Token { get; set; } = "";
    public string Username { get; set; } = "";
    public DateTime ExpiresAtUtc { get; set; }
}