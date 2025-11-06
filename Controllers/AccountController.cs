using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeVerification.Controllers
{
    public class AccountController : Controller
    {
        private readonly FirestoreDb _firestore;

        public AccountController(FirestoreDb firestore)
        {
            _firestore = firestore;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [Route("Account/TokenSignIn")]
        public async Task<IActionResult> TokenSignIn([FromBody] TokenRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.IdToken))
                return BadRequest(new { message = "Missing token" });

            try
            {
                // Verify Firebase ID token
                var decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(request.IdToken);
                var uid = decodedToken.Uid;
                var email = decodedToken.Claims.ContainsKey("email") ? decodedToken.Claims["email"].ToString() : null;

                // Look up the user in Firestore Users collection by uid
                var docRef = _firestore.Collection("users").Document(uid);
                var snapshot = await docRef.GetSnapshotAsync();

                string role = "Employee"; // default role
                string userName = email ?? "User";

                if (snapshot.Exists)
                {
                    var dict = snapshot.ToDictionary();
                    if (dict.ContainsKey("role"))
                        role = dict["role"]?.ToString() ?? "Employee";

                    if (dict.ContainsKey("userName"))
                        userName = dict["userName"]?.ToString() ?? userName;

                    if (dict.ContainsKey("email"))
                        email = dict["email"]?.ToString() ?? email;
                }
                else
                {
                    // Optionally: create a minimal user document with default role
                    var userObj = new Dictionary<string, object>
                    {
                        { "uid", uid },
                        { "email", email ?? "" },
                        { "userName", userName },
                        { "role", role },
                        { "createdAt", Timestamp.GetCurrentTimestamp() }
                    };
                    await _firestore.Collection("users").Document(uid).SetAsync(userObj);
                }

                // Create claims and sign-in with cookie
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, uid),
                    new Claim(ClaimTypes.Email, email ?? ""),
                    new Claim(ClaimTypes.Name, userName ?? ""),
                    new Claim(ClaimTypes.Role, role)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

                // Decide redirect based on role
                var redirectUrl = role == "Admin" ? Url.Action("Dashboard", "Admin") ?? "/Admin/Dashboard"
                                                   : Url.Action("Dashboard", "Employee") ?? "/Employee/Dashboard";

                return Ok(new { success = true, redirectUrl });
            }
            catch (FirebaseAuthException ex)
            {
                return Unauthorized(new { message = "Invalid token", details = ex.Message });
            }
            catch (Exception ex)
            {
                // log exception as needed
                return StatusCode(500, new { message = "Server error", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }

    // simple DTO
    public class TokenRequest
    {
        public string IdToken { get; set; } = string.Empty;
    }
}
