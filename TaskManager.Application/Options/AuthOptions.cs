namespace TaskManager.Application.Options;

public class AuthOptions
{
    public required string Secret { get; set; }
    public int Expire { get; set; }
    public required string Audience { get; set; }
    public required string Issuer { get; set; }
    public required string TokenValidityInMinutes {get; set;}
}