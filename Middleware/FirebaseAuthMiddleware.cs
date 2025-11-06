using FirebaseAdmin.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Text;

namespace EmployeeVerification.Middleware
{
    public class FirebaseAuthMiddleware
    {

        private readonly RequestDelegate _next;

        public FirebaseAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].ToString();

            // Check if the request has an Authorization header
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var idToken = authHeader.Substring("Bearer ".Length).Trim();
                try
                {
                    // Verify the token using Firebase Admin SDK
                    var decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(idToken);

                    // create ClaimsIdentity
                    var claims = new List<Claim>

                    {

                        new Claim(ClaimTypes.NameIdentifier, decoded.Uid),
                        new Claim(ClaimTypes.Name, decoded.Claims.ContainsKey("email") ? decoded.Claims["email"].ToString() : decoded.Uid)

                        //new Claim(ClaimTypes.NameIdentifier, decoded.Uid) };
                        //var identity = new ClaimsIdentity(claims, "firebase");
                        //context.User = new ClaimsPrincipal(identity);
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    // 3. Sign in via ASP.NET Core cookie (persistent for this session)
                    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    // also set context.User for this request
                    context.User = principal;
                }

                catch(Exception)
                {
                    context.Response.StatusCode = 401; // Unauthorized
                    await context.Response.WriteAsync("Invalid Firebase token");
                    return;
                }
            }

                   await _next(context);

        }
    }
}
