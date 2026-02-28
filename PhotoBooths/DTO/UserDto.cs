namespace PhotoBooths.DTO
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public List<string> Roles { get; set; } = [];

        public UserDto(int userId,
                       string firstName,
                       string lastName,
                       string email,
                       string password,
                       string phoneNumber,
                       string address,
                       List<string> roles)
        {
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Password = password;
            PhoneNumber = phoneNumber;
            Address = address;
            Roles = roles;
        }
    }
}
