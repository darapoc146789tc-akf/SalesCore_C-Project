using SalesManager.Model;
using SalesManager.Repository;
using SalesManager.Util;

namespace SalesManager.Controller
{
    public class UserController
    {
        private readonly UserRepository _userRepository;

        public UserController() : this(new UserRepository())
        {
        }

        public UserController(UserRepository userRepository)
        {
            this._userRepository = userRepository;
        }

        public async Task<List<UserModel>> GetAllCashierAsync()
        {
            SessionUtil.Instance.RequireRole(Roles.Admin);
            return await _userRepository.GetAllCashierAsync();
        }

        public async Task<UserModel> AuthenticateAsync(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new MissingCredentialsException("Please enter both a username and password");
            }

            UserModel? matchedUser = await _userRepository.GetByUsernameAsync(username);
            if (matchedUser == null)
            {
                // Same message as a wrong password, so the login cannot be used to probe usernames.
                throw new InvalidCredentialsException("Invalid username or password.");
            }

            bool didpPasswordMatch = SecurityUtil.VerifyPassword(password, matchedUser.HashedPassword);
            if (didpPasswordMatch)
            {
                return matchedUser;
            }
            else
            {
                throw new InvalidCredentialsException("Invalid username or password.");
            }
        }
    }
}
