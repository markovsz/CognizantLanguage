namespace Application.DTOs.Incoming;

public class AuthTokensPairIncomingDto
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}
