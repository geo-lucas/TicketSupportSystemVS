using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketSupportSystem.Application.Auth.Commands.CambiarRolUsuario;
using TicketSupportSystem.Application.Auth.Commands.LoginUsuario;
using TicketSupportSystem.Application.Auth.Commands.RegistrarUsuario;
using TicketSupportSystem.Domain.Enums;

namespace TicketSupportSystem.WebAPI.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class AuthController : ControllerBase
	{
		private readonly IMediator _mediator;

		public AuthController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginUsuarioCommand command)
		{
			try
			{
				var result = await _mediator.Send(command);
				return Ok(result);
			}
			catch (Exception ex) {
				return Unauthorized(new { mensaje = ex.Message });
			}
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] RegistrarUsuarioCommand command)
		{
			try
			{
				var id = await _mediator.Send(command);
				return CreatedAtAction(nameof(Register), new { id }, new { usuarioID = id });
			}
			catch (Exception ex)
			{
				return BadRequest(new { mensaje = ex.Message });
			}
		}

		[HttpPut("CambiarRol")]
		public async Task<IActionResult> CambiarRol(int id, [FromBody] CambiarRolRequest request)
		{

			try
			{
				var cmd = new CambiarRolUsuarioCommand { UsuarioId = id, NuevoRol = request.NuevoRol };

				var result = await _mediator.Send(cmd);

				return Ok(result);

			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		public class CambiarRolRequest
		{ 
			public RolUsuario NuevoRol { get; set; }
		}

	}
}
