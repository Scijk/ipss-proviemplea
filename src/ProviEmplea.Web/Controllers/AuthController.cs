using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ProviEmplea.Web.Contracts;
using ProviEmplea.Web.Contracts.Auth;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Controllers;

[ApiController]
[Consumes("application/json")]
[Produces("application/json")]
[Route("api/v1/auth")]
public sealed class AuthController(AuthService authService, CompanyService companyService) : ControllerBase
{
    [HttpGet("register/empresa/catalogos")]
    public async Task<IActionResult> GetCompanyRegistrationCatalogs(CancellationToken cancellationToken)
    {
        var catalogs = await companyService.GetRegistrationCatalogsAsync(cancellationToken);
        return Ok(new ApiResponse<object>(
            true,
            "Catálogos para registro de empresas.",
            new
            {
                rubros = catalogs.Industries,
                tipos_empresa = catalogs.Types,
                comunas = catalogs.Communes
            }));
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginData>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await authService.LoginAsync(request, cancellationToken);
        if (user is null)
        {
            return Unauthorized(new ApiResponse<object>(
                false,
                "Correo o contraseña incorrectos",
                null));
        }

        if (!user.CanAccess)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new ApiResponse<object>(
                false,
                "La empresa aún no está aprobada y no puede iniciar sesión.",
                user.CompanyStatus));
        }

        var token = await authService.CreateTokenAsync(user.User, cancellationToken);
        return Ok(new ApiResponse<LoginData>(
            true,
            "Login exitoso",
            new LoginData(token, user.User)));
    }

    [HttpPost("register/talento")]
    [EnableRateLimiting("auth-write")]
    [ProducesResponseType(typeof(ApiResponse<RegisteredUser>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterTalent(
        [FromBody] RegisterTalentRequest request,
        CancellationToken cancellationToken)
    {
        var registered = await authService.RegisterTalentAsync(request, cancellationToken);
        if (registered is null)
        {
            return Conflict(new ApiResponse<object>(false, "El correo ya está registrado", null));
        }

        return StatusCode(StatusCodes.Status201Created, new ApiResponse<RegisteredUser>(
            true,
            "Registro exitoso. Tu cuenta será validada por el equipo municipal.",
            registered));
    }

    [HttpPost("register/empresa")]
    [EnableRateLimiting("auth-write")]
    [ProducesResponseType(typeof(ApiResponse<RegisteredUser>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterCompany(
        [FromBody] RegisterCompanyRequest request,
        CancellationToken cancellationToken)
    {
        RegisteredUser? registered;
        try
        {
            registered = await authService.RegisterCompanyAsync(request, cancellationToken);
        }
        catch (InvalidRegistrationReferenceException exception)
        {
            return BadRequest(new ApiResponse<object>(false, exception.Message, null));
        }

        if (registered is null)
        {
            return Conflict(new ApiResponse<object>(
                false,
                "El correo o RUT de empresa ya está registrado",
                null));
        }

        return StatusCode(StatusCodes.Status201Created, new ApiResponse<RegisteredUser>(
            true,
            "Solicitud de empresa registrada y pendiente de validación municipal.",
            registered));
    }
}
