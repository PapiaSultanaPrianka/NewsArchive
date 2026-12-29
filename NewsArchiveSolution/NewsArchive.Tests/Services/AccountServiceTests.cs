using System.Security.Cryptography;
using BLL;
using BLL.DTOs;
using BLL.Security;
using BLL.Services;
using DAL.EF.Tables;
using DAL.Interfaces;
using NewsArchive.Tests.Support;

namespace NewsArchive.Tests.Services
{
    public class AccountServiceTests
    {
        private const string Password = "Test@Pass123";
        private readonly FakeFactory data = new();

        private AuthService Auth => new(data.Instance, TestServices.Mapper);

        private UserService Users => new(data.Instance, TestServices.Mapper);

        private void Store(string hash)
        {
            var user = new User { UserId = 4, Name = "Reader", Email = "r@site.test", PasswordHash = hash, RoleId = AppRoles.Reader };
            data.Users.On("GetByEmail", a => (string?)a[0] == user.Email ? user : null).On("Get", a => (int)a[0]! == 4 ? user : null);
        }

        [Fact]
        public void Only_the_right_password_signs_in()
        {
            Store(PasswordHasher.Hash(Password));

            Assert.Equal("Reader", Auth.Authenticate(" r@site.test ", Password)!.RoleName);
            Assert.Null(Auth.Authenticate("r@site.test", "Wrong@Pass1"));
            Assert.Null(Auth.Authenticate("nobody@site.test", Password));
            Assert.Null(Auth.Authenticate("", ""));
            Assert.Equal(0, data.Users.CountOf("UpdatePasswordHash"));
        }

        [Fact]
        public void An_account_found_under_another_spelling_does_not_sign_in()
        {
            var user = new User { UserId = 4, Name = "Reader", Email = "r@site.test", PasswordHash = PasswordHasher.Hash(Password), RoleId = AppRoles.Reader };
            data.Users.On("GetByEmail", _ => user);

            Assert.NotNull(Auth.Authenticate(" R@Site.test ", Password));
            Assert.Null(Auth.Authenticate("\uFF52@site.test", Password));
        }

        [Fact]
        public void A_hash_with_fewer_rounds_is_upgraded_at_sign_in()
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var key = Rfc2898DeriveBytes.Pbkdf2(Password, salt, 1000, HashAlgorithmName.SHA256, 32);
            Store($"PBKDF2$1000${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}");

            Assert.NotNull(Auth.Authenticate("r@site.test", Password));

            var upgrade = Assert.Single(data.Users.Calls, c => c.Method == "UpdatePasswordHash");
            Assert.True(PasswordHasher.Verify(Password, (string)upgrade.Args[1]!, out _));
        }

        [Fact]
        public void The_current_password_is_checked_and_weak_new_ones_are_refused()
        {
            Store(PasswordHasher.Hash(Password));
            data.Users.On("UpdatePasswordHash", _ => true);

            Assert.True(Auth.VerifyPassword(4, Password));
            Assert.False(Auth.VerifyPassword(4, "Wrong@Pass1"));
            Assert.False(Auth.VerifyPassword(5, Password));
            Assert.False(Auth.ChangePassword(4, "short"));
            Assert.True(Auth.ChangePassword(4, "Brand@New99"));
        }

        [Fact]
        public void A_new_account_needs_a_known_role_and_stores_only_a_hash()
        {
            data.Users.On("Create", _ => true).On("Update", _ => true);
            UserDTO Form(int role) => new() { Name = " Nadia ", Email = " n@site.test ", PasswordHash = Password, RoleId = role };

            Assert.False(Users.Create(Form(9)));
            Assert.True(Users.Create(Form(AppRoles.Reader)));
            Assert.False(Users.Update(4, "Nadia", 9));
            Assert.True(Users.Update(4, "Nadia", AppRoles.Author));

            var saved = (User)Assert.Single(data.Users.Calls, c => c.Method == "Create").Args[0]!;
            Assert.Equal("Nadia", saved.Name);
            Assert.Equal("n@site.test", saved.Email);
            Assert.NotEqual(Password, saved.PasswordHash);
        }

        [Fact]
        public void User_data_never_carries_the_password_hash()
        {
            Store(PasswordHasher.Hash(Password));

            Assert.Null(Users.Get(4)!.PasswordHash);
        }

        [Fact]
        public void Search_finds_a_bangla_name_in_either_spelling()
        {
            const string oneLetter = "নাদি\u09DFা";
            const string twoLetters = "নাদি\u09AF\u09BCা";
            data.Users.On("Get", _ => new List<User> { new() { UserId = 1, Name = oneLetter, Email = "a@site.test" }, new() { UserId = 2, Name = twoLetters, Email = "b@site.test" }, new() { UserId = 3, Name = "Rahim", Email = "c@site.test" } });

            Assert.Equal(2, Users.Search(oneLetter).Count);
            Assert.Equal(2, Users.Search(" " + twoLetters + " ").Count);
            Assert.Equal(3, Assert.Single(Users.Search("RAHIM")).UserId);
            Assert.Equal(3, Users.Search(" ").Count);
        }
    }
}
