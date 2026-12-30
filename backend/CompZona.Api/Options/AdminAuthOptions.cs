namespace CompZona.Api.Options;

// Read only by the explicit one-time import-config command; never used for runtime sign-in.
public sealed class AdminAuthOptions
{
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}
