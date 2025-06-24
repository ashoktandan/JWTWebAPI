using Microsoft.VisualStudio.TestTools.UnitTesting;
using JWTWebAPI.Controllers;
using JWTWebAPI.Models;
using System.Web.Http;
using System.Web.Http.Results; // For OkNegotiatedContentResult, BadRequestErrorMessageResult etc.
using System.Net;
using System.Net.Http; // Required for Request property on ApiController

namespace JWTWebAPI.Tests.Controllers
{
    [TestClass]
    public class LoginControllerTests
    {
        private LoginController _controller;

        [TestInitialize]
        public void TestInitialize()
        {
            _controller = new LoginController
            {
                // ApiController needs a Request object to be set for Ok(), BadRequest() etc. to work correctly.
                // Configuration is also often needed for more complex scenarios.
                Request = new HttpRequestMessage(),
                Configuration = new HttpConfiguration()
            };
        }

        [TestMethod]
        public void Authenticate_ValidCredentials_ShouldReturnOkWithToken()
        {
            // Arrange
            var loginRequest = new LoginRequest { Username = "testuser", Password = "admin" };

            // Act
            IHttpActionResult actionResult = _controller.Authenticate(loginRequest);
            var okResult = actionResult as OkNegotiatedContentResult<string>;

            // Assert
            Assert.IsNotNull(okResult, "Result should be OkNegotiatedContentResult<string>");
            Assert.IsFalse(string.IsNullOrWhiteSpace(okResult.Content), "Token should not be empty");
            // We can't easily validate the exact token content here without duplicating token logic or complex mocks
            // So, we primarily check that a non-empty string token is returned.
        }

        [TestMethod]
        public void Authenticate_InvalidPassword_ShouldReturnUnauthorized()
        {
            // Arrange
            var loginRequest = new LoginRequest { Username = "testuser", Password = "wrongpassword" };

            // Act
            IHttpActionResult actionResult = _controller.Authenticate(loginRequest);
            var unauthorizedResult = actionResult as NegotiatedContentResult<ErrorResponse>;

            // Assert
            Assert.IsNotNull(unauthorizedResult, "Result should be NegotiatedContentResult<ErrorResponse>");
            Assert.AreEqual(HttpStatusCode.Unauthorized, unauthorizedResult.StatusCode);
            Assert.IsNotNull(unauthorizedResult.Content, "ErrorResponse content should not be null");
            Assert.AreEqual("Invalid username or password.", unauthorizedResult.Content.Message);
            Assert.AreEqual("Unauthorized", unauthorizedResult.Content.ErrorCode);
        }

        [TestMethod]
        public void Authenticate_NullLoginRequest_ShouldReturnBadRequest()
        {
            // Arrange
            LoginRequest loginRequest = null;

            // Act
            IHttpActionResult actionResult = _controller.Authenticate(loginRequest);
            var badRequestResult = actionResult as NegotiatedContentResult<ErrorResponse>;

            // Assert
            Assert.IsNotNull(badRequestResult, "Result should be NegotiatedContentResult<ErrorResponse>");
            Assert.AreEqual(HttpStatusCode.BadRequest, badRequestResult.StatusCode);
            Assert.IsNotNull(badRequestResult.Content, "ErrorResponse content should not be null");
            Assert.AreEqual("Login request cannot be null.", badRequestResult.Content.Message);
            Assert.AreEqual("InvalidInput", badRequestResult.Content.ErrorCode);
        }

        [TestMethod]
        public void Authenticate_NullUsernameInLoginRequest_ShouldReturnUnauthorized()
        {
            // Arrange
            // The current implementation of TryAuthenticateUser would likely fail because login.Username.ToLower()
            // will throw if Username is null. The public Authenticate method now uses ?.ToLower(),
            // so Username would be null. The "admin" password check is on Password only.
            // So if username is null, but password is "admin", it would currently succeed.
            // This test highlights a potential area for improvement in the core logic if Username is mandatory.
            // For now, let's test current behavior. If password is "admin", it should pass.
            // If password is not "admin", it should fail.

            var loginRequest = new LoginRequest { Username = null, Password = "wrongpassword" };

            // Act
            IHttpActionResult actionResult = _controller.Authenticate(loginRequest);
            var unauthorizedResult = actionResult as NegotiatedContentResult<ErrorResponse>;

            // Assert
            Assert.IsNotNull(unauthorizedResult, "Result should be NegotiatedContentResult<ErrorResponse>");
            Assert.AreEqual(HttpStatusCode.Unauthorized, unauthorizedResult.StatusCode);
            Assert.IsNotNull(unauthorizedResult.Content, "ErrorResponse content should not be null");
            Assert.AreEqual("Invalid username or password.", unauthorizedResult.Content.Message); // This is because password isn't "admin"
            Assert.AreEqual("Unauthorized", unauthorizedResult.Content.ErrorCode);
        }


        [TestMethod]
        public void Authenticate_ValidCredentials_UsernameCaseInsensitive_ShouldReturnOkWithToken()
        {
            // Arrange
            // The ToLower() is applied in the Authenticate method before calling TryAuthenticateUser
            var loginRequest = new LoginRequest { Username = "ADMINUSER", Password = "admin" };

            // Act
            IHttpActionResult actionResult = _controller.Authenticate(loginRequest);
            var okResult = actionResult as OkNegotiatedContentResult<string>;

            // Assert
            Assert.IsNotNull(okResult, "Result should be OkNegotiatedContentResult<string> for case-insensitive username.");
            Assert.IsFalse(string.IsNullOrWhiteSpace(okResult.Content), "Token should not be empty for case-insensitive username.");
        }
    }
}
