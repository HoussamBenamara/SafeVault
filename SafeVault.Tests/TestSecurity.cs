using NUnit.Framework;
using SafeVault.Web.Data;
using SafeVault.Web.Helpers;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestSecurity
    {
        private UserRepository repo;

        [SetUp]
        public void Setup()
        {
            repo = new UserRepository("YourConnectionStringHere");
        }

        [Test]
        public void TestSqlInjectionBlocked()
        {
            var user = repo.AuthenticateUser("admin' OR 1=1 --", "password");
            Assert.That(user, Is.Null, "SQL Injection attempt should fail");
        }

        [Test]
        public void TestXssSanitization()
        {
            string malicious = "<script>alert('XSS');</script>";
            string safeOutput = XssHelpers.Sanitize(malicious);
            Assert.That(safeOutput, Does.Not.Contain("<script>"), "XSS should be sanitized");
        }
    }
}
