using CodePulseAPI.Models.DTO;
using CodePulseAPI.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CodePulseAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ITokenRepository _tokenRepository;

    public AuthController(UserManager<IdentityUser> userManager,
        ITokenRepository tokenRepository)
    {
        this._userManager = userManager;
        this._tokenRepository = tokenRepository;
    }

    // POST: {APIBASEURL}/api/auth/login
    [HttpPost]
    [Route("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
    {

        //CHECK EMAIL
        var identityUser = await _userManager.FindByEmailAsync(request.Email);

        if (identityUser is not null) 
        {
            //CHECK PASSWORD
            var checkPasswordResult = await _userManager.CheckPasswordAsync(identityUser, request.Password);

            if (checkPasswordResult)
            {


                var roles = await _userManager.GetRolesAsync(identityUser);

                // CREATE A TOKEN AND RESPONSE
                var jwtToken = _tokenRepository.CreateJwtToken(identityUser, roles.ToList());


                var response = new LoginResponseDTO()
                {
                    Email = request.Email,
                    Roles = roles.ToList(),
                    Token = jwtToken
                };

                return Ok(response);
            }
        }

        ModelState.AddModelError("", "EMAIL OR PASSWORD INCORRECT");

        return ValidationProblem(ModelState);
    }


    // POST: {APIBASEURL}/api/auth/register
    [HttpPost]
    [Route("register")] 
    public async Task<IActionResult> Register([FromBody] RegisterRequestDTO request)
    {

        // CREATE IDENTITYUSER OBJECT

        var user = new IdentityUser
        {
            UserName = request.Email?.Trim(),
            Email = request.Email?.Trim()
        };

        // CREATE USER
        var identityResult = await _userManager.CreateAsync(user, request.Password);

        if (identityResult.Succeeded)
        {
            // ADD ROLE TO USER (READER)

            identityResult = await _userManager.AddToRoleAsync(user, "Reader");

            if (identityResult.Succeeded)
            {
                return Ok();
            }
            else
            {
                if (identityResult.Errors.Any())
                {
                    foreach (var error in identityResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
        }

        else
        {
            if (identityResult.Errors.Any())
            {
                foreach (var error in identityResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
        }

        return ValidationProblem(ModelState);
    }
}
