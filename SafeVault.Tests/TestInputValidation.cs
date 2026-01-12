using NUnit.Framework;
using SafeVault.Web.Data;
using SafeVault.Web.Helpers;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestInputValidation
    {
        [Test]
        public void TestForSQLInjection()
        {
            var repo = new UserRepository("YourConnectionStringHere");
            var user = repo.AuthenticateUser("admin' OR 1=1 --", "password");
            Assert.That(user, Is.Null, "SQL Injection attempt should fail");
        }

        [Test]
        public void TestForXSS()
        {
            string maliciousInput = "<script>alert('XSS');</script>";
            bool isValid = ValidationHelpers.IsValidXSSInput(maliciousInput);
            Assert.That(isValid, Is.False, "XSS input should be rejected");
        }


    }
}
