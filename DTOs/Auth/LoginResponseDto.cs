using QueueLess.DTOs.Auth;

namespace QueueLess.DTOs
{
    public class LoginResponseDto
    {
        public string Token {get; set;} = string.Empty;

        public UserRegisterResponseDTO User {get; set;} = null!;
    }
}