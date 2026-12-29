using BLL.Security;

namespace NewsArchive.Tests.Security
{
    public class PasswordTests
    {
        [Fact]
        public void Hash_verifies_and_never_contains_the_password()
        {
            var hash = PasswordHasher.Hash("Meridian@2026");
            Assert.StartsWith("PBKDF2$100000$", hash);
            Assert.DoesNotContain("Meridian", hash);
            Assert.True(PasswordHasher.Verify("Meridian@2026", hash, out var upgrade));
            Assert.False(upgrade);
            Assert.False(PasswordHasher.Verify("meridian@2026", hash, out _));
        }

        [Fact]
        public void Same_password_gets_a_different_salt()
        {
            Assert.NotEqual(PasswordHasher.Hash("Secret123"), PasswordHasher.Hash("Secret123"));
        }

        [Fact]
        public void An_md5_hash_is_never_accepted()
        {
            var md5 = Convert.ToHexString(System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes("Meridian@2026"))).ToLowerInvariant();
            Assert.False(PasswordHasher.Verify("Meridian@2026", md5, out _));
        }

        [Fact]
        public void Broken_hashes_are_rejected()
        {
            Assert.False(PasswordHasher.Verify("x", "PBKDF2$100000$not-base64$zzz", out _));
            Assert.False(PasswordHasher.Verify("x", "", out _));
        }

        [Theory]
        [InlineData("short1", false)]
        [InlineData("onlyletters", false)]
        [InlineData("12345678", false)]
        [InlineData("Meridian2026", true)]
        public void Strong_password_rule(string password, bool ok)
        {
            Assert.Equal(ok, System.Text.RegularExpressions.Regex.IsMatch(password, PasswordHasher.StrongPasswordPattern));
        }
    }
}
