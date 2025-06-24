using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using JWTWebAPI.Models;
using JWTWebAPI.Common; // Added for Result pattern

namespace JWTWebAPI.Controllers
{
    [RoutePrefix("api/authentication")]
    public class LoginController : ApiController
    {

        [HttpGet]
        [Route("reponse")]
        public string Demo()
        {
            string message = "success";
            return message;
        }

        private Result<string, ErrorResponse> TryAuthenticateUser(LoginRequest loginRequest)
        {
            if (loginRequest == null)
            {
                return Result.Fail<string, ErrorResponse>(new ErrorResponse("Login request cannot be null.", "InvalidInput"));
            }

            // Normalize username for comparison if needed, though here it's already done before calling
            // For this example, password check is simplified
            bool isUsernamePasswordValid = loginRequest.Password == "admin";

            if (isUsernamePasswordValid)
            {
                string token = createToken(loginRequest.Username);
                return Result.Ok<string, ErrorResponse>(token);
            }
            else
            {
                return Result.Fail<string, ErrorResponse>(new ErrorResponse("Invalid username or password.", "Unauthorized"));
            }
        }

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Authenticate([FromBody] LoginRequest login)
        {
            // It's good practice to handle null input at the beginning of the public method as well.
            if (login == null)
            {
                return Content(HttpStatusCode.BadRequest, new ErrorResponse("Login request cannot be null.", "InvalidInput"));
            }

            // Normalize username before passing to the authentication logic
            LoginRequest normalizedLoginRequest = new LoginRequest
            {
                Username = login.Username?.ToLower(), // Ensure Username is not null before calling ToLower
                Password = login.Password
            };

            var authenticationResult = TryAuthenticateUser(normalizedLoginRequest);

            if (authenticationResult.IsSuccess)
            {
                return Ok(authenticationResult.Value); // Returns 200 OK with the token
            }
            else
            {
                // Map the ErrorResponse to an appropriate IHttpActionResult
                // For "Unauthorized" error code, return 401. Otherwise, could be 400 or 500.
                if (authenticationResult.Error.ErrorCode == "Unauthorized")
                {
                    return Content(HttpStatusCode.Unauthorized, authenticationResult.Error);
                }
                // Handle other potential errors, e.g., bad input not caught by initial check
                if (authenticationResult.Error.ErrorCode == "InvalidInput")
                {
                     return Content(HttpStatusCode.BadRequest, authenticationResult.Error);
                }

                // Generic fallback, though specific error mapping is better
                return Content(HttpStatusCode.InternalServerError, authenticationResult.Error);
            }
        }

        private string createToken(string username)
        {
            //Set issued at date
            DateTime issuedAt = DateTime.UtcNow;
            //set the time when it expires
            DateTime expires = DateTime.UtcNow.AddDays(7);

            //http://stackoverflow.com/questions/18223868/how-to-encrypt-jwt-security-token
            var tokenHandler = new JwtSecurityTokenHandler();

            //create a identity and add claims to the user which we want to log in
            ClaimsIdentity claimsIdentity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, username)
            });

            const string sec = "401b09eab3c013d4ca54922bb802bec8fd5318192b0a75f201d8b3727429090fb337591abd3e44453b954555b7a0812e1081c39b740293f765eae731f5a65ed1";
            var now = DateTime.UtcNow;
            var securityKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.Default.GetBytes(sec));
            var signingCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(securityKey, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature);


            //create the jwt
            var token =
                (JwtSecurityToken)
                    tokenHandler.CreateJwtSecurityToken(issuer: "http://localhost:50066/", audience: "http://localhost:50066/",
                        subject: claimsIdentity, notBefore: issuedAt, expires: expires, signingCredentials: signingCredentials);
            var tokenString = tokenHandler.WriteToken(token);

            return tokenString;
        }
    }
}
