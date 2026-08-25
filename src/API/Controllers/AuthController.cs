using Infrastructure.Identity; using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;
[ApiController][Route("api/v1/auth")]
public class AuthController(AuthService auth):ControllerBase{
 [HttpPost("login")] public async Task<IActionResult> Login([FromBody]LoginRequest r,CancellationToken ct){var x=await auth.Login(r.Username,r.Password,ct);return x is null?Unauthorized(new{message="Invalid username or password"}):Ok(new{accessToken=x.Value.access,refreshToken=x.Value.refresh,userId=x.Value.id,role=x.Value.role});}
}
public record LoginRequest(string Username,string Password);