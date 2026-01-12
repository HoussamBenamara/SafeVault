using NUnit.Framework;
using SafeVault.Web.Data;
using SafeVault.Web.Models;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestAuth
    {
        private UserRepository repo;

        [SetUp]
        public void Setup()
        {
            repo = new UserRepository("YourConnectionStringHere");
        }

        [Test]
        public void TestInvalidLogin()
        {
            var user = repo.AuthenticateUser("fakeUser", "wrongPassword");
            Assert.That(user, Is.Null, "Invalid login should return null");
        }


        [Test]
        public void TestValidLogin()
        {
            var user = repo.AuthenticateUser("testUser", "SecurePass123!");
            Assert.That(user, Is.Not.Null, "Valid login should succeed");
        }


        [Test]
        public void TestAdminAccess()
        {
            repo.RegisterUser("adminUser", "admin@example.com", "AdminPass!", "admin");
            var user = repo.AuthenticateUser("adminUser", "AdminPass!");
            Assert.That(user!.Role, Is.EqualTo("admin"), "Admin user should have admin role");
        }

        [Test]
        public void TestUnauthorizedAccess()
        {
            repo.RegisterUser("normalUser", "user@example.com", "UserPass!", "user");
            var user = repo.AuthenticateUser("normalUser", "UserPass!");
            Assert.That(user!.Role, Is.Not.EqualTo("admin"), "Normal user should not access admin features");
        }
    }
}
