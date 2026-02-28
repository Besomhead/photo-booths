namespace PhotoBooths.DTO
{
    public class AuthResponse
    {
        public required UserDto User { get; set; }
        public required string Token { get; set; }
        public required string RefreshToken { get; set; }
    }
}