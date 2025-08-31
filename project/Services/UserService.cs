using MyProject.Models; // for AuthResult & User
using MyProject.Repositories; // for IUserRepository

namespace MyProject.Services
{
    public interface IUserService
    {
        Task<AuthResult> LoginAsync(string username, string password);
        Task<AuthResult> SignupAsync(string username, string password);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IJwtTokenService _jwtService;

        public UserService(IUserRepository repo, IJwtTokenService jwtService)
        {
            _repo = repo;
            _jwtService = jwtService;
        }

        public async Task<AuthResult> SignupAsync(string username, string password)
        {
            if (await _repo.ExistsAsync(username))
                return new AuthResult(false, "User already exists");

            var user = new User { Name = username, PasswordHash = password };

            await _repo.AddAsync(user);
            return new AuthResult(true, "Signup successful");
        }

        public async Task<AuthResult> LoginAsync(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);

            if (user is null || user.PasswordHash != password)
                return new AuthResult(false, "Invalid credentials");

            var token = _jwtService.GenerateToken(user);

            return new AuthResult(true, "Login successful", token);
        }
    }
}
